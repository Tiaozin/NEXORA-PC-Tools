using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace NEXUS_PC_Tools
{
    public partial class MainWindow : Window
    {
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private System.Windows.Forms.NotifyIcon? _trayIcon;
        private bool _carregandoConfig = false;
        private bool _encerrandoAplicacao = false;

        private void AplicarBarraTituloEscura()
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            int darkMode = 1;
            // Funciona no Windows 10 (build 19041+) e Windows 11
            if (DwmSetWindowAttribute(hwnd, 20, ref darkMode, sizeof(int)) != 0)
                DwmSetWindowAttribute(hwnd, 19, ref darkMode, sizeof(int));
        }

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            Closing += MainWindow_Closing;

            InicializarBandejaEMemoria();
            CarregarInterfaceConfiguracoes();

            // Se iniciou junto com o Windows (--minimized), esconde a janela direto
            if (Environment.GetCommandLineArgs().Contains("--minimized"))
            {
                WindowState = WindowState.Minimized;
                ShowInTaskbar = false;
                Hide();
                MemoriaRAM.ReduzirMemoriaEmSegundoPlano();
            }
        }

        private void MainWindow_Closing(object? sender, CancelEventArgs e)
        {
            if (!_encerrandoAplicacao && MemoriaRAM.Config.MinimizarParaBandeja)
            {
                e.Cancel = true;
                ShowInTaskbar = false;
                Hide();
                MemoriaRAM.ReduzirMemoriaEmSegundoPlano();
            }
            else if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            AplicarBarraTituloEscura();
            Log("Carregando informações do sistema...");

            var dados = await Task.Run(() => InformacoesPC.ObterDadosCompletos());
            string plano = await Task.Run(() => Energia.ObterPlanoAtual());
            bool ativado = await Task.Run(() => AtivacaoWindows.VerificarStatusWindows());

            TxtDispositivo.Text = dados.Dispositivo;
            TxtCpu.Text = dados.Cpu;
            TxtCpuDetalhes.Text = dados.CpuDetalhes;
            TxtGpu.Text = dados.Gpu;
            TxtGpuDetalhes.Text = dados.GpuDetalhes;
            TxtRam.Text = dados.Ram;
            TxtRamDetalhes.Text = dados.RamDetalhes;
            TxtPlacaMae.Text = dados.PlacaMae;
            TxtWindows.Text = $"{dados.Windows} ({dados.StatusAtivacao})";
            ListaDiscos.ItemsSource = dados.Discos;

            TxtPlanoAtual.Text = $"Plano atual: {plano}";
            TxtStatusAtivacao.Text = ativado ? "Status do Windows: Ativado ✓" : "Status do Windows: Não ativado";

            Log("Pronto.");
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not string tag) return;
            SelecionarAba(tag, btn);
        }

        private void SelecionarAba(string tag, Button? botaoAtivo = null)
        {
            PanelInfo.Visibility = tag == "Info" ? Visibility.Visible : Visibility.Collapsed;
            PanelAtivacao.Visibility = tag == "Ativacao" ? Visibility.Visible : Visibility.Collapsed;
            PanelProgramas.Visibility = tag == "Programas" ? Visibility.Visible : Visibility.Collapsed;
            PanelIsos.Visibility = tag == "Isos" ? Visibility.Visible : Visibility.Collapsed;
            PanelOtimizacao.Visibility = tag == "Otimizacao" ? Visibility.Visible : Visibility.Collapsed;
            PanelEnergia.Visibility = tag == "Energia" ? Visibility.Visible : Visibility.Collapsed;
            PanelDrivers.Visibility = tag == "Drivers" ? Visibility.Visible : Visibility.Collapsed;
            PanelLimpeza.Visibility = tag == "Limpeza" ? Visibility.Visible : Visibility.Collapsed;
            PanelMemoria.Visibility = tag == "Memoria" ? Visibility.Visible : Visibility.Collapsed;
            PanelConfig.Visibility = tag == "Config" ? Visibility.Visible : Visibility.Collapsed;

            var normalStyle = (Style)FindResource("MenuBtn");
            var activeStyle = (Style)FindResource("MenuBtnActive");

            foreach (var child in SidebarMenu.Children)
            {
                if (child is Button navBtn)
                {
                    bool ativo = botaoAtivo != null ? navBtn == botaoAtivo : (navBtn.Tag as string == tag);
                    navBtn.Style = ativo ? activeStyle : normalStyle;
                }
            }
        }

        private void Log(string msg)
        {
            Dispatcher.Invoke(() =>
            {
                TxtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
                TxtLog.ScrollToEnd();
            });
        }

        private void BtnLimparLog_Click(object sender, RoutedEventArgs e) => TxtLog.Clear();

        // --- BANDEJA DO SISTEMA E MEMÓRIA RAM ---
        private void InicializarBandejaEMemoria()
        {
            _trayIcon = new System.Windows.Forms.NotifyIcon
            {
                Icon = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!),
                Visible = true,
                Text = "NEXORA PC Tools"
            };

            var menu = new System.Windows.Forms.ContextMenuStrip();

            var itemAbrir = new System.Windows.Forms.ToolStripMenuItem("Abrir o NEXORA");
            itemAbrir.Font = new System.Drawing.Font(itemAbrir.Font, System.Drawing.FontStyle.Bold);
            itemAbrir.Click += (s, e) => RestaurarJanelaPrincipal();

            var itemConfig = new System.Windows.Forms.ToolStripMenuItem("Configurações");
            itemConfig.Click += (s, e) =>
            {
                RestaurarJanelaPrincipal();
                SelecionarAba("Config", BtnNavConfig);
            };

            var itemSair = new System.Windows.Forms.ToolStripMenuItem("Sair");
            itemSair.Click += (s, e) =>
            {
                _encerrandoAplicacao = true;
                if (_trayIcon != null)
                {
                    _trayIcon.Visible = false;
                    _trayIcon.Dispose();
                }
                Application.Current.Shutdown();
            };

            menu.Items.Add(itemAbrir);
            menu.Items.Add(itemConfig);
            menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
            menu.Items.Add(itemSair);

            _trayIcon.ContextMenuStrip = menu;
            _trayIcon.DoubleClick += (s, e) => RestaurarJanelaPrincipal();

            MemoriaRAM.AoAtualizarStatus += status =>
            {
                TxtRamResumo.Text = $"{status.UsadaGB:F1} GB / {status.TotalGB:F1} GB ({status.PorcentagemUso}% em uso)";
                TxtRamPercentualLivre.Text = $"Livre: {status.PorcentagemLivre}% • Paginação livre: {status.PaginacaoLivrePorcento}% • Cache livre: {status.CacheSistemaLivrePorcento}%";
                PbUsoRam.Value = status.PorcentagemUso;

                if (_trayIcon != null)
                {
                    // Limite máximo do NotifyIcon.Text no Windows Forms é 63 caracteres
                    string textoBandeja = $"RAM livre: {status.PorcentagemLivre}%\nPagin. livre: {status.PaginacaoLivrePorcento}%\nCache livre: {status.CacheSistemaLivrePorcento}%";
                    _trayIcon.Text = textoBandeja.Length > 63 ? textoBandeja[..63] : textoBandeja;
                }
            };

            MemoriaRAM.AoExecutarLimpezaAuto += (liberadoMB, motivo) =>
            {
                Dispatcher.Invoke(() =>
                {
                    Log($"Limpeza automática de RAM ({motivo}) — {liberadoMB} MB liberados.");
                    if (MemoriaRAM.Config.ExibirNotificacoes && _trayIcon != null)
                    {
                        _trayIcon.ShowBalloonTip(2500, "NEXORA — Memória RAM", $"Liberados {liberadoMB} MB ({motivo})", System.Windows.Forms.ToolTipIcon.Info);
                    }
                });
            };

            MemoriaRAM.IniciarMonitoramento();
        }

        private void RestaurarJanelaPrincipal()
        {
            ShowInTaskbar = true;
            Show();
            WindowState = WindowState.Normal;
            Activate();
        }

        private void CarregarInterfaceConfiguracoes()
        {
            _carregandoConfig = true;
            var cfg = MemoriaRAM.Config;

            ChkWorkingSet.IsChecked = cfg.LimparWorkingSet;
            ChkStandbyList.IsChecked = cfg.LimparStandbyList;
            ChkModifiedList.IsChecked = cfg.LimparModifiedList;
            ChkLowPriorityStandby.IsChecked = cfg.LimparLowPriorityStandby;

            ChkAutoPorcentagem.IsChecked = cfg.AutoLimparPorPorcentagem;
            SldLimitePorcentagem.Value = cfg.LimitePorcentagem;
            TxtLimitePorcentagem.Text = $"{cfg.LimitePorcentagem}%";

            ChkAutoTempo.IsChecked = cfg.AutoLimparPorTempo;
            TxtIntervaloMinutos.Text = cfg.IntervaloMinutos.ToString();

            ChkMinimizarBandeja.IsChecked = cfg.MinimizarParaBandeja;
            ChkExibirNotificacoes.IsChecked = cfg.ExibirNotificacoes;
            ChkIniciarComWindows.IsChecked = MemoriaRAM.EstaIniciandoComWindows();

            _carregandoConfig = false;
        }

        private void RamConfig_Changed(object sender, RoutedEventArgs e)
        {
            if (_carregandoConfig) return;

            var cfg = MemoriaRAM.Config;
            cfg.LimparWorkingSet = ChkWorkingSet.IsChecked == true;
            cfg.LimparStandbyList = ChkStandbyList.IsChecked == true;
            cfg.LimparModifiedList = ChkModifiedList.IsChecked == true;
            cfg.LimparLowPriorityStandby = ChkLowPriorityStandby.IsChecked == true;

            cfg.AutoLimparPorPorcentagem = ChkAutoPorcentagem.IsChecked == true;
            cfg.AutoLimparPorTempo = ChkAutoTempo.IsChecked == true;

            cfg.MinimizarParaBandeja = ChkMinimizarBandeja.IsChecked == true;
            cfg.ExibirNotificacoes = ChkExibirNotificacoes.IsChecked == true;

            MemoriaRAM.SalvarConfig();
        }

        private void SldLimitePorcentagem_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (TxtLimitePorcentagem == null) return;
            int valor = (int)e.NewValue;
            TxtLimitePorcentagem.Text = $"{valor}%";

            if (_carregandoConfig) return;
            MemoriaRAM.Config.LimitePorcentagem = valor;
            MemoriaRAM.SalvarConfig();
        }

        private void TxtIntervaloMinutos_LostFocus(object sender, RoutedEventArgs e)
        {
            if (_carregandoConfig) return;

            if (int.TryParse(TxtIntervaloMinutos.Text.Trim(), out int minutos) && minutos >= 1)
            {
                MemoriaRAM.Config.IntervaloMinutos = minutos;
                MemoriaRAM.SalvarConfig();
            }
            else
            {
                TxtIntervaloMinutos.Text = MemoriaRAM.Config.IntervaloMinutos.ToString();
            }
        }

        private async void ChkIniciarComWindows_Changed(object sender, RoutedEventArgs e)
        {
            if (_carregandoConfig) return;
            bool ativar = ChkIniciarComWindows.IsChecked == true;

            await Task.Run(() => MemoriaRAM.DefinirInicioComWindows(ativar));
            Log(ativar ? "✓ Inicialização com o Windows ativada (minimizado na bandeja)." : "Inicialização com o Windows desativada.");
        }

        private async void BtnLimparRamAgora_Click(object sender, RoutedEventArgs e)
        {
            BtnLimparRamAgora.IsEnabled = false;
            try
            {
                Log("Executando limpeza de memória RAM...");
                double liberadoMB = await Task.Run(() => MemoriaRAM.Limpar("Manual"));
                Log($"✓ Limpeza de RAM concluída — {liberadoMB} MB liberados.");
            }
            finally
            {
                BtnLimparRamAgora.IsEnabled = true;
            }
        }

        // --- ATIVAÇÃO ---
        private async void BtnAtivarWindows_Click(object sender, RoutedEventArgs e)
        {
            Log("Iniciando módulo de ativação...");
            await Task.Run(() => AtivacaoWindows.ExecutarAtivacao());
            bool ativado = await Task.Run(() => AtivacaoWindows.VerificarStatusWindows());
            TxtStatusAtivacao.Text = ativado ? "Status do Windows: Ativado ✓" : "Status do Windows: Não ativado";
        }

        // --- PROGRAMAS (WINGET) ---
        private IEnumerable<WrapPanel> ObterPaineisApps()
        {
            return new[] { WrapPopulares, WrapFerramentas, WrapJogos, WrapRuntimes, WrapDev };
        }

        private void BtnLimparSelecaoApps_Click(object sender, RoutedEventArgs e)
        {
            foreach (var panel in ObterPaineisApps())
            {
                foreach (var child in panel.Children)
                {
                    if (child is CheckBox cb)
                        cb.IsChecked = false;
                }
            }
            Log("Seleção de programas limpa.");
        }

        private async void BtnInstalarSelecionados_Click(object sender, RoutedEventArgs e)
        {
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var panel in ObterPaineisApps())
            {
                foreach (var child in panel.Children)
                {
                    if (child is CheckBox cb && cb.IsChecked == true && cb.Tag is string id)
                        ids.Add(id);
                }
            }

            if (ids.Count == 0)
            {
                Log("Marque pelo menos um programa nas abas acima.");
                return;
            }

            BtnInstalarApps.IsEnabled = false;
            BtnLimparApps.IsEnabled = false;
            BtnUpgradeApps.IsEnabled = false;
            string textoOriginal = BtnInstalarApps.Content.ToString()!;

            try
            {
                BtnInstalarApps.Content = "Verificando WinGet...";
                await ExecutarComandos.GarantirWingetInstalado(Log);

                int atual = 0;
                int total = ids.Count;

                foreach (string id in ids)
                {
                    atual++;
                    BtnInstalarApps.Content = $"Instalando ({atual}/{total})...";
                    Log($"[{atual}/{total}] Instalando {id} via WinGet...");

                    await Task.Run(() => ExecutarComandos.ExecutarWinget(
                        $"install -e --id {id} --source winget --silent --accept-package-agreements --accept-source-agreements", Log));
                }

                Log("✓ Instalação em lote concluída.");
            }
            finally
            {
                BtnInstalarApps.Content = textoOriginal;
                BtnInstalarApps.IsEnabled = true;
                BtnLimparApps.IsEnabled = true;
                BtnUpgradeApps.IsEnabled = true;
            }
        }

        private async void BtnWingetUpgradeAll_Click(object sender, RoutedEventArgs e)
        {
            await ExecutarComandos.GarantirWingetInstalado(Log);
            Log("Atualizando todos os programas via WinGet...");
            await Task.Run(() => ExecutarComandos.ExecutarWinget(
                "upgrade --all --silent --accept-package-agreements --accept-source-agreements", Log));
            Log("✓ Atualização concluída.");
        }

        private async void BtnWingetSearch_Click(object sender, RoutedEventArgs e)
        {
            string termo = TxtPacoteWinget.Text.Trim();
            if (string.IsNullOrEmpty(termo)) return;
            await ExecutarComandos.GarantirWingetInstalado(Log);
            Log($"Buscando '{termo}' no WinGet...");
            await Task.Run(() => ExecutarComandos.ExecutarWinget($@"search ""{termo}""", Log));
        }

        private async void BtnWingetInstallId_Click(object sender, RoutedEventArgs e)
        {
            string pacote = TxtPacoteWinget.Text.Trim();
            if (string.IsNullOrEmpty(pacote)) return;
            await ExecutarComandos.GarantirWingetInstalado(Log);
            Log($"Instalando '{pacote}'...");
            await Task.Run(() => ExecutarComandos.ExecutarWinget(
                $@"install ""{pacote}"" --silent --accept-package-agreements --accept-source-agreements", Log));
        }

        private async void BtnWingetUninstallId_Click(object sender, RoutedEventArgs e)
        {
            string pacote = TxtPacoteWinget.Text.Trim();
            if (string.IsNullOrEmpty(pacote)) return;
            await ExecutarComandos.GarantirWingetInstalado(Log);
            Log($"Desinstalando '{pacote}'...");
            await Task.Run(() => ExecutarComandos.ExecutarWinget($@"uninstall ""{pacote}"" --silent", Log));
        }

        // --- DOWNLOAD DE ISOS ---
        private void AbrirUrl(string url, string descricao)
        {
            Log($"Abrindo {descricao}...");
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void BtnFidoIso_Click(object sender, RoutedEventArgs e)
        {
            Log("Iniciando assistente Fido (Rufus) no PowerShell...");
            string comando = "irm https://raw.githubusercontent.com/pbatard/Fido/master/Fido.ps1 | iex";
            Process.Start(new ProcessStartInfo("powershell.exe", $"-NoProfile -ExecutionPolicy Bypass -Command \"{comando}\"")
            {
                UseShellExecute = true
            });
        }

        private void BtnIsoWin11_Click(object sender, RoutedEventArgs e) => AbrirUrl("https://massgrave.dev/windows_11_links", "página do Windows 11");
        private void BtnIsoWin10_Click(object sender, RoutedEventArgs e) => AbrirUrl("https://massgrave.dev/windows_10_links", "página do Windows 10");
        private void BtnMctWin11_Click(object sender, RoutedEventArgs e) => AbrirUrl("https://massgrave.dev/windows_ltsc_links", "download do Media Creation Tool (Win 11)");
        private void BtnMctWin10_Click(object sender, RoutedEventArgs e) => AbrirUrl("https://massgrave.dev/windows_ltsc_links", "download do Media Creation Tool (Win 10)");
        private void BtnIsoWin11Ltsc_Click(object sender, RoutedEventArgs e) => AbrirUrl("https://www.microsoft.com/en-us/evalcenter/evaluate-windows-11-enterprise", "Windows 11 LTSC");
        private void BtnIsoWin10Ltsc_Click(object sender, RoutedEventArgs e) => AbrirUrl("https://www.microsoft.com/en-us/evalcenter/evaluate-windows-10-enterprise", "Windows 10 LTSC");
        private void BtnIsoServer_Click(object sender, RoutedEventArgs e) => AbrirUrl("https://massgrave.dev/windows-server-links", "Windows Server");
        private void BtnBaixarRufus_Click(object sender, RoutedEventArgs e) => AbrirUrl("https://rufus.ie/pt_BR/", "site oficial do Rufus");
        private void BtnBaixarVentoy_Click(object sender, RoutedEventArgs e) => AbrirUrl("https://www.ventoy.net/en/download.html", "site oficial do Ventoy");

        // --- OTIMIZAÇÃO ---
        private async void BtnOtimizacaoCompleta_Click(object sender, RoutedEventArgs e)
        {
            bool spooler = ChkDesativarSpooler.IsChecked == true;
            await Task.Run(() => Otimizacao.OtimizacaoCompleta(spooler, Log));
        }

        private async void BtnRestaurarServicos_Click(object sender, RoutedEventArgs e)
        {
            await Task.Run(() => Otimizacao.RestaurarServicos(Log));
        }

        // --- ENERGIA ---
        private async void AlterarEnergia(Action<Action<string>> acao)
        {
            await Task.Run(() => acao(Log));
            string atual = await Task.Run(() => Energia.ObterPlanoAtual());
            TxtPlanoAtual.Text = $"Plano atual: {atual}";
        }

        private void BtnEnergiaMax_Click(object sender, RoutedEventArgs e) => AlterarEnergia(Energia.AtivarDesempenhoMaximo);
        private void BtnEnergiaAlto_Click(object sender, RoutedEventArgs e) => AlterarEnergia(Energia.AtivarAltoDesempenho);
        private void BtnEnergiaEquilibrado_Click(object sender, RoutedEventArgs e) => AlterarEnergia(Energia.AtivarEquilibrado);
        private void BtnEnergiaEconomia_Click(object sender, RoutedEventArgs e) => AlterarEnergia(Energia.AtivarEconomia);

        // --- DRIVERS ---
        private async void BtnVerificarDrivers_Click(object sender, RoutedEventArgs e) => await Task.Run(() => Drivers.VerificarDrivers(Log));
        private void BtnNvidia_Click(object sender, RoutedEventArgs e) => Drivers.InstalarNvidia(Log);
        private void BtnAmdGpu_Click(object sender, RoutedEventArgs e) => Drivers.InstalarAmdGpu(Log);
        private void BtnAmdCpu_Click(object sender, RoutedEventArgs e) => Drivers.InstalarAmdProcessador(Log);
        private void BtnWinUpdateDrivers_Click(object sender, RoutedEventArgs e) => Drivers.VerificarAtualizacoes(Log);

        // --- LIMPEZA ---
        private async void BtnLimparTudo_Click(object sender, RoutedEventArgs e) => await Task.Run(() => LimpezaSistema.Limpar(Log));
        private async void BtnLimparLixeira_Click(object sender, RoutedEventArgs e) => await Task.Run(() => LimpezaSistema.ExecutarLimparLixeira(Log));
        private async void BtnLimparTemp_Click(object sender, RoutedEventArgs e) => await Task.Run(() => LimpezaSistema.ExecutarLimparTemporarios(Log));
        private async void BtnLimparCleanmgr_Click(object sender, RoutedEventArgs e) => await Task.Run(() => LimpezaSistema.ExecutarLimparCleanmgr(Log));
        private async void BtnLimparDns_Click(object sender, RoutedEventArgs e) => await Task.Run(() => LimpezaSistema.ExecutarLimparDNS(Log));
        private async void BtnLimparWU_Click(object sender, RoutedEventArgs e) => await Task.Run(() => LimpezaSistema.ExecutarLimparDownloadsWindowsUpdate(Log));
        private async void BtnLimparDism_Click(object sender, RoutedEventArgs e) => await Task.Run(() => LimpezaSistema.ExecutarLimparComponentesWindows(Log));
        private async void BtnLimparDelivery_Click(object sender, RoutedEventArgs e) => await Task.Run(() => LimpezaSistema.ExecutarLimparDeliveryOptimization(Log));
        private async void BtnLimparMiniaturas_Click(object sender, RoutedEventArgs e) => await Task.Run(() => LimpezaSistema.ExecutarLimparMiniaturas(Log));
        private async void BtnLimparWer_Click(object sender, RoutedEventArgs e) => await Task.Run(() => LimpezaSistema.ExecutarLimparRelatoriosErros(Log));
    }
}