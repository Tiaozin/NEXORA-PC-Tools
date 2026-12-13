using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Vortice.DXGI;

public class DiscoInfo
{
    public string Resumo { get; set; } = "";
}

public class DadosPC
{
    public string Dispositivo { get; set; } = Environment.MachineName;
    public string PlacaMae { get; set; } = "Não encontrado";
    public string Cpu { get; set; } = "Não encontrado";
    public string CpuDetalhes { get; set; } = "";
    public string Gpu { get; set; } = "Não encontrado";
    public string GpuDetalhes { get; set; } = "";
    public string Ram { get; set; } = "Não encontrado";
    public string RamDetalhes { get; set; } = "";
    public string Windows { get; set; } = "Não encontrado";
    public string StatusAtivacao { get; set; } = "Não encontrado";
    public List<DiscoInfo> Discos { get; set; } = new();
}

class InformacoesPC
{
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetFirmwareType(out uint firmwareType);

    public static DadosPC ObterDadosCompletos()
    {
        var dados = new DadosPC();

        // 1. Placa-mãe + Versão da BIOS + Modo de Boot (UEFI/Legacy)
        string nomePlaca = "Não encontrado";
        using (var placaMae = new ManagementObjectSearcher("SELECT Manufacturer, Product FROM Win32_BaseBoard"))
        {
            foreach (ManagementObject placa in placaMae.Get())
            {
                string fab = placa["Manufacturer"]?.ToString()?.Trim() ?? "";
                string mod = placa["Product"]?.ToString()?.Trim() ?? "";
                nomePlaca = $"{fab} {mod}".Trim();
            }
        }

        string biosInfo = "";
        using (var bios = new ManagementObjectSearcher("SELECT SMBIOSBIOSVersion FROM Win32_BIOS"))
        {
            foreach (ManagementObject b in bios.Get())
            {
                string ver = b["SMBIOSBIOSVersion"]?.ToString()?.Trim() ?? "";
                if (!string.IsNullOrEmpty(ver))
                    biosInfo = $" • BIOS {ver}";
            }
        }

        string modoBoot = ObterModoBoot();
        dados.PlacaMae = $"{nomePlaca}{biosInfo} ({modoBoot})";

        // 2. Processador (usando MaxClockSpeed para mostrar o clock base real)
        using (var processador = new ManagementObjectSearcher("SELECT Name, MaxClockSpeed, NumberOfCores, NumberOfLogicalProcessors FROM Win32_Processor"))
        {
            foreach (ManagementObject cpu in processador.Get())
            {
                dados.Cpu = cpu["Name"]?.ToString()?.Trim() ?? "Não encontrado";
                double clock = Convert.ToDouble(cpu["MaxClockSpeed"]) / 1000.0;
                int nucleos = Convert.ToInt32(cpu["NumberOfCores"]);
                int threads = Convert.ToInt32(cpu["NumberOfLogicalProcessors"]);
                dados.CpuDetalhes = $"{clock:F2} GHz • {nucleos} Núcleos / {threads} Threads";
            }
        }

        // 3. GPU via Vortice.DXGI + Formatação do Driver Real
        string nomeGPU = "Não encontrado";
        double vram = 0;

        using (IDXGIFactory1 factory = DXGI.CreateDXGIFactory1<IDXGIFactory1>())
        {
            ulong maiorMemoria = 0;
            for (uint i = 0; ; i++)
            {
                if (factory.EnumAdapters1(i, out IDXGIAdapter1 adapter).Failure)
                    break;

                AdapterDescription1 descricao = adapter.Description1;
                if ((descricao.Flags & AdapterFlags.Software) != 0)
                {
                    adapter.Dispose();
                    continue;
                }

                ulong memoriaBytes = (ulong)(nuint)descricao.DedicatedVideoMemory;
                if (memoriaBytes > maiorMemoria)
                {
                    maiorMemoria = memoriaBytes;
                    nomeGPU = descricao.Description.Trim();
                    vram = memoriaBytes / (1024.0 * 1024.0 * 1024.0);
                }
                adapter.Dispose();
            }
        }

        string driverWmi = "Não encontrado";
        using (var driver = new ManagementObjectSearcher("SELECT Name, DriverVersion FROM Win32_VideoController"))
        {
            foreach (ManagementObject gpu in driver.Get())
            {
                string wmiName = gpu["Name"]?.ToString()?.Trim() ?? "";
                if (wmiName.Equals(nomeGPU, StringComparison.OrdinalIgnoreCase) ||
                    wmiName.Contains(nomeGPU, StringComparison.OrdinalIgnoreCase))
                {
                    driverWmi = gpu["DriverVersion"]?.ToString() ?? "Não encontrado";
                    break;
                }
            }
        }

        string driverFormatado = FormatarVersaoDriverGPU(nomeGPU, driverWmi);
        dados.Gpu = nomeGPU;
        dados.GpuDetalhes = $"VRAM: {vram:F1} GB • Driver: {driverFormatado}";

        // 4. Memória RAM (Velocidade real configurada, tipo DDR e Channel)
        using (var memoria = new ManagementObjectSearcher("SELECT Capacity, Speed, ConfiguredClockSpeed, SMBIOSMemoryType FROM Win32_PhysicalMemory"))
        {
            ulong memoriaTotal = 0;
            int freq = 0;
            int modulos = 0;
            int tipoCodigo = 0;

            foreach (ManagementObject ram in memoria.Get())
            {
                memoriaTotal += Convert.ToUInt64(ram["Capacity"]);

                int confSpeed = ram["ConfiguredClockSpeed"] != null ? Convert.ToInt32(ram["ConfiguredClockSpeed"]) : 0;
                int baseSpeed = ram["Speed"] != null ? Convert.ToInt32(ram["Speed"]) : 0;
                freq = confSpeed > 0 ? confSpeed : baseSpeed;

                if (ram["SMBIOSMemoryType"] != null)
                    tipoCodigo = Convert.ToInt32(ram["SMBIOSMemoryType"]);

                modulos++;
            }

            double gb = memoriaTotal / (1024.0 * 1024.0 * 1024.0);
            string tipoDDR = TraduzirTipoDDR(tipoCodigo);
            string canal = modulos switch
            {
                1 => "Single Channel",
                2 => "Dual Channel",
                4 => "Quad / Dual Channel",
                _ => $"{modulos} pentes"
            };

            dados.Ram = $"{gb:F0} GB {tipoDDR}".Trim();
            dados.RamDetalhes = $"{freq} MHz • {modulos} módulo(s) ({canal})";
        }

        // 5. Sistema Operacional + Build e Ativação
        using (var sistema = new ManagementObjectSearcher("SELECT Caption, BuildNumber FROM Win32_OperatingSystem"))
        {
            foreach (ManagementObject os in sistema.Get())
            {
                string caption = os["Caption"]?.ToString()?.Replace("Microsoft ", "").Trim() ?? "Windows";
                string build = os["BuildNumber"]?.ToString()?.Trim() ?? "";
                dados.Windows = string.IsNullOrEmpty(build) ? caption : $"{caption} (Build {build})";
            }
        }

        using (var ativacao = new ManagementObjectSearcher(
            "SELECT LicenseStatus FROM SoftwareLicensingProduct " +
            "WHERE PartialProductKey IS NOT NULL AND ApplicationID = '55c92734-d682-4d71-983e-d6ec3f16059f'"))
        {
            foreach (ManagementObject produto in ativacao.Get())
            {
                int status = Convert.ToInt32(produto["LicenseStatus"]);
                if (status == 1)
                {
                    dados.StatusAtivacao = "Ativado";
                    break;
                }
                dados.StatusAtivacao = "Não ativado";
            }
        }

        // 6. Armazenamento (com rótulo do disco e porcentagem usada)
        foreach (DriveInfo disco in DriveInfo.GetDrives())
        {
            if (!disco.IsReady) continue;

            double cap = disco.TotalSize / (1024.0 * 1024.0 * 1024.0);
            double livre = disco.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
            double usado = cap - livre;
            int percUsado = cap > 0 ? (int)Math.Round((usado / cap) * 100) : 0;

            string rotulo = string.IsNullOrWhiteSpace(disco.VolumeLabel) ? "Disco Local" : disco.VolumeLabel;

            dados.Discos.Add(new DiscoInfo
            {
                Resumo = $"{disco.Name} [{rotulo}] — {livre:F1} GB livres de {cap:F1} GB ({percUsado}% usado)"
            });
        }

        return dados;
    }

    private static string FormatarVersaoDriverGPU(string nomeGpu, string driverWmi)
    {
        if (string.IsNullOrWhiteSpace(driverWmi) || driverWmi == "Não encontrado")
            return "Não encontrado";

        // NVIDIA: Os últimos 5 dígitos numéricos (ex: 32.0.15.6636 -> 566.36)
        if (nomeGpu.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase) ||
            nomeGpu.Contains("GeForce", StringComparison.OrdinalIgnoreCase) ||
            nomeGpu.Contains("Quadro", StringComparison.OrdinalIgnoreCase) ||
            nomeGpu.Contains("RTX", StringComparison.OrdinalIgnoreCase) ||
            nomeGpu.Contains("GTX", StringComparison.OrdinalIgnoreCase))
        {
            string apenasNumeros = new string(driverWmi.Where(char.IsDigit).ToArray());
            if (apenasNumeros.Length >= 5)
            {
                string ultimos5 = apenasNumeros.Substring(apenasNumeros.Length - 5);
                string versaoNvidia = $"{ultimos5.Substring(0, 3)}.{ultimos5.Substring(3, 2)}";
                return $"{versaoNvidia} ({driverWmi})";
            }
        }

        // AMD: Tenta puxar a versão amigável do Adrenalin direto no Registro
        if (nomeGpu.Contains("AMD", StringComparison.OrdinalIgnoreCase) ||
            nomeGpu.Contains("Radeon", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\AMD\CN");
                string? adrenalin = key?.GetValue("RadeonSoftwareVersion")?.ToString();
                if (!string.IsNullOrWhiteSpace(adrenalin))
                    return $"Adrenalin {adrenalin} ({driverWmi})";
            }
            catch { }
        }

        return driverWmi;
    }

    private static string TraduzirTipoDDR(int code) => code switch
    {
        20 => "DDR",
        21 => "DDR2",
        24 => "DDR3",
        26 => "DDR4",
        34 => "DDR5",
        _ => ""
    };

    private static string ObterModoBoot()
    {
        try
        {
            if (GetFirmwareType(out uint type))
            {
                return type switch
                {
                    1 => "Legacy BIOS",
                    2 => "UEFI",
                    _ => "Desconhecido"
                };
            }
        }
        catch { }
        return "UEFI";
    }
}