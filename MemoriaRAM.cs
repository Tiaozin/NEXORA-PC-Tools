using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Threading;

class StatusMemoria
{
    public double TotalGB { get; set; }
    public double UsadaGB { get; set; }
    public double LivreGB { get; set; }
    public int PorcentagemUso { get; set; }
    public int PorcentagemLivre { get; set; }
    public int PaginacaoLivrePorcento { get; set; }
    public int CacheSistemaLivrePorcento { get; set; }
}

class ConfiguracaoRAM
{
    public bool LimparWorkingSet { get; set; } = true;
    public bool LimparSystemFileCache { get; set; } = true;
    public bool LimparStandbyList { get; set; } = false;
    public bool LimparModifiedList { get; set; } = false;
    public bool LimparLowPriorityStandby { get; set; } = true;
    public bool LimparRegistryCache { get; set; } = true;
    public bool CombinarListasMemoria { get; set; } = true;
    public bool LimparModifiedFileCache { get; set; } = true;

    public bool AutoLimparPorPorcentagem { get; set; } = true;
    public int LimitePorcentagem { get; set; } = 70;

    public bool AutoLimparPorTempo { get; set; } = true;
    public int IntervaloMinutos { get; set; } = 5;

    public bool MinimizarParaBandeja { get; set; } = true;
    public bool ExibirNotificacoes { get; set; } = false;
}

class MemoriaRAM
{
    private static readonly string pastaNexora = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "NEXORA"
    );

    private static readonly string caminhoConfig = Path.Combine(pastaNexora, "config_ram.json");
    private const string NomeTarefaWindows = "NexoraPcTools_AutoStart";

    public static ConfiguracaoRAM Config { get; private set; } = CarregarConfig();

    private static DispatcherTimer? _timer;
    private static DateTime _ultimaLimpezaAuto = DateTime.MinValue;

    public static event Action<StatusMemoria>? AoAtualizarStatus;
    public static event Action<double, string>? AoExecutarLimpezaAuto;

    #region APIs Nativas do Windows

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateFile(string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool FlushFileBuffers(IntPtr hFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseHandle(IntPtr hObject);

    [DllImport("psapi.dll")]
    private static extern int EmptyWorkingSet(IntPtr hwProc);

    [DllImport("kernel32.dll")]
    private static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr dwMinimumWorkingSetSize, IntPtr dwMaximumWorkingSetSize);

    [DllImport("ntdll.dll")]
    private static extern uint NtSetSystemInformation(int InfoClass, IntPtr Info, int Length);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetSystemFileCacheSize(IntPtr MinimumFileCacheSize, IntPtr MaximumFileCacheSize, int Flags);

    [DllImport("psapi.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetPerformanceInfo(out PERFORMANCE_INFORMATION pPerformanceInformation, uint cb);

    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

    [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool LookupPrivilegeValue(string? lpSystemName, string lpName, out LUID lpLuid);

    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool AdjustTokenPrivileges(IntPtr TokenHandle, bool DisableAllPrivileges, ref TOKEN_PRIVILEGES NewState, uint BufferLength, IntPtr PreviousState, IntPtr ReturnLength);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PERFORMANCE_INFORMATION
    {
        public uint cb;
        public IntPtr CommitTotal;
        public IntPtr CommitLimit;
        public IntPtr CommitPeak;
        public IntPtr PhysicalTotal;
        public IntPtr PhysicalAvailable;
        public IntPtr SystemCache;
        public IntPtr KernelTotal;
        public IntPtr KernelPaged;
        public IntPtr KernelNonpaged;
        public IntPtr PageSize;
        public uint HandleCount;
        public uint ProcessCount;
        public uint ThreadCount;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MEMORY_COMBINE_INFORMATION_EX
    {
        public IntPtr Handle;
        public UIntPtr PagesCombined;
        public ulong Flags;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct LUID { public uint LowPart; public int HighPart; }

    [StructLayout(LayoutKind.Sequential)]
    private struct TOKEN_PRIVILEGES
    {
        public uint PrivilegeCount;
        public LUID Luid;
        public uint Attributes;
    }

    private const int SystemMemoryListInformation = 80;
    private const int MemoryFlushModifiedList = 3;
    private const int MemoryPurgeStandbyList = 4;
    private const int MemoryPurgeLowPriorityStandbyList = 5;
    private const int MemoryPurgeRegistryCache = 6;
    private const int SystemCombinePhysicalMemoryInformation = 130;

    #endregion

    public static StatusMemoria ObterStatus()
    {
        var mem = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX)) };
        GlobalMemoryStatusEx(ref mem);

        double total = mem.ullTotalPhys / (1024.0 * 1024.0 * 1024.0);
        double livre = mem.ullAvailPhys / (1024.0 * 1024.0 * 1024.0);
        double usada = total - livre;
        int usoPct = (int)mem.dwMemoryLoad;
        int livrePct = Math.Clamp(100 - usoPct, 0, 100);

        int paginacaoLivrePct = 0;
        if (mem.ullTotalPageFile > 0)
        {
            paginacaoLivrePct = (int)Math.Round(((double)mem.ullAvailPageFile / mem.ullTotalPageFile) * 100);
        }

        int cacheLivrePct = livrePct;
        var perf = new PERFORMANCE_INFORMATION { cb = (uint)Marshal.SizeOf(typeof(PERFORMANCE_INFORMATION)) };
        if (GetPerformanceInfo(out perf, perf.cb) && perf.PhysicalTotal.ToInt64() > 0)
        {
            long totalPaginas = perf.PhysicalTotal.ToInt64();
            long cachePaginas = perf.SystemCache.ToInt64();
            int cacheUsadoPct = (int)Math.Round(((double)cachePaginas / totalPaginas) * 100);
            cacheLivrePct = Math.Clamp(100 - cacheUsadoPct, 0, 100);
        }

        return new StatusMemoria
        {
            TotalGB = Math.Round(total, 2),
            LivreGB = Math.Round(livre, 2),
            UsadaGB = Math.Round(usada, 2),
            PorcentagemUso = usoPct,
            PorcentagemLivre = livrePct,
            PaginacaoLivrePorcento = Math.Clamp(paginacaoLivrePct, 0, 100),
            CacheSistemaLivrePorcento = cacheLivrePct
        };
    }

    private static bool _limpandoAgora = false;

    public static double Limpar(string motivo = "Manual")
    {
        if (_limpandoAgora) return 0;
        _limpandoAgora = true;

        try
        {
            var antes = ObterStatus();
            _ultimaLimpezaAuto = DateTime.Now;

            HabilitarPrivilegio("SeIncreaseQuotaPrivilege");
            HabilitarPrivilegio("SeProfileSingleProcessPrivilege");

            int meuPid = Environment.ProcessId;

            if (Config.LimparWorkingSet)
            {
                foreach (var processo in Process.GetProcesses())
                {
                    try
                    {
                        if (processo.Id != meuPid && !processo.HasExited)
                            EmptyWorkingSet(processo.Handle);
                    }
                    catch { }
                    finally
                    {
                        processo.Dispose();
                    }
                }
            }

            if (Config.LimparSystemFileCache)
            {
                SetSystemFileCacheSize(new IntPtr(-1), new IntPtr(-1), 0);
            }

            if (Config.LimparModifiedFileCache)
            {
                foreach (var drive in DriveInfo.GetDrives())
                {
                    if (drive.DriveType == DriveType.Fixed)
                    {
                        string volumePath = @"\\.\" + drive.Name.TrimEnd('\\');
                        IntPtr hVol = CreateFile(volumePath, 0x40000000, 0x00000001 | 0x00000002, IntPtr.Zero, 3, 0, IntPtr.Zero);
                        if (hVol != IntPtr.Zero && hVol != new IntPtr(-1))
                        {
                            FlushFileBuffers(hVol);
                            CloseHandle(hVol);
                        }
                    }
                }
            }

            if (Config.LimparModifiedList) LimparListaSistema(MemoryFlushModifiedList);
            if (Config.LimparLowPriorityStandby) LimparListaSistema(MemoryPurgeLowPriorityStandbyList);
            if (Config.LimparStandbyList) LimparListaSistema(MemoryPurgeStandbyList);
            if (Config.LimparRegistryCache) LimparListaSistema(MemoryPurgeRegistryCache);

            if (Config.CombinarListasMemoria)
            {
                IntPtr ptrCombine = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(MEMORY_COMBINE_INFORMATION_EX)));
                try
                {
                    NtSetSystemInformation(SystemCombinePhysicalMemoryInformation, ptrCombine, Marshal.SizeOf(typeof(MEMORY_COMBINE_INFORMATION_EX)));
                }
                catch { }
                finally
                {
                    Marshal.FreeHGlobal(ptrCombine);
                }
            }

            if (motivo != "Manual")
                ReduzirMemoriaEmSegundoPlano();

            var depois = ObterStatus();
            double liberadoMB = (depois.LivreGB - antes.LivreGB) * 1024.0;
            liberadoMB = liberadoMB > 0 ? Math.Round(liberadoMB, 0) : 0;

            if (motivo != "Manual")
                AoExecutarLimpezaAuto?.Invoke(liberadoMB, motivo);

            return liberadoMB;
        }
        finally
        {
            _limpandoAgora = false;
        }
    }

    public static void ReduzirMemoriaEmSegundoPlano()
    {
        try
        {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, true);
            GC.WaitForPendingFinalizers();
            GC.Collect();
            SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, new IntPtr(-1), new IntPtr(-1));
        }
        catch { }
    }

    public static void IniciarMonitoramento()
    {
        if (_timer != null) return;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _timer.Tick += (s, e) =>
        {
            var status = ObterStatus();
            AoAtualizarStatus?.Invoke(status);

            if (_limpandoAgora || (DateTime.Now - _ultimaLimpezaAuto).TotalSeconds < 60)
                return;

            if (Config.AutoLimparPorPorcentagem && status.PorcentagemUso >= Config.LimitePorcentagem)
            {
                string motivo = $"Uso atingiu {status.PorcentagemUso}%";
                System.Threading.Tasks.Task.Run(() => Limpar(motivo));
                return;
            }

            if (Config.AutoLimparPorTempo && (DateTime.Now - _ultimaLimpezaAuto).TotalMinutes >= Config.IntervaloMinutos)
            {
                string motivo = $"Agendado ({Config.IntervaloMinutos} min)";
                System.Threading.Tasks.Task.Run(() => Limpar(motivo));
            }
        };
        _timer.Start();
    }

    #region Configurações e Início com o Windows

    public static void SalvarConfig()
    {
        try
        {
            Directory.CreateDirectory(pastaNexora);
            string json = JsonSerializer.Serialize(Config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(caminhoConfig, json);
        }
        catch { }
    }

    private static ConfiguracaoRAM CarregarConfig()
    {
        try
        {
            if (File.Exists(caminhoConfig))
            {
                string json = File.ReadAllText(caminhoConfig);
                return JsonSerializer.Deserialize<ConfiguracaoRAM>(json) ?? new ConfiguracaoRAM();
            }
        }
        catch { }
        return new ConfiguracaoRAM();
    }

    public static bool EstaIniciandoComWindows()
    {
        var psi = new ProcessStartInfo
        {
            FileName = "schtasks.exe",
            Arguments = $"/Query /TN \"{NomeTarefaWindows}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        using var proc = Process.Start(psi);
        proc?.WaitForExit();
        return proc?.ExitCode == 0;
    }

    public static void DefinirInicioComWindows(bool ativar)
    {
        string argumentos = ativar
            ? $"/Create /TN \"{NomeTarefaWindows}\" /TR \"\\\"{Environment.ProcessPath}\\\" --minimized\" /SC ONLOGON /RL HIGHEST /F"
            : $"/Delete /TN \"{NomeTarefaWindows}\" /F";

        var psi = new ProcessStartInfo
        {
            FileName = "schtasks.exe",
            Arguments = argumentos,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using var proc = Process.Start(psi);
        proc?.WaitForExit();
    }

    #endregion

    private static void LimparListaSistema(int comando)
    {
        IntPtr ptr = Marshal.AllocHGlobal(sizeof(int));
        try
        {
            Marshal.WriteInt32(ptr, comando);
            NtSetSystemInformation(SystemMemoryListInformation, ptr, sizeof(int));
        }
        finally
        {
            Marshal.FreeHGlobal(ptr);
        }
    }

    private static void HabilitarPrivilegio(string nomePrivilegio)
    {
        if (OpenProcessToken(Process.GetCurrentProcess().Handle, 0x0020 | 0x0008, out IntPtr token))
        {
            if (LookupPrivilegeValue(null, nomePrivilegio, out LUID luid))
            {
                var tp = new TOKEN_PRIVILEGES
                {
                    PrivilegeCount = 1,
                    Luid = luid,
                    Attributes = 0x00000002
                };
                AdjustTokenPrivileges(token, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero);
            }
        }
    }
}