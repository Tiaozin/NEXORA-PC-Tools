# NEXORA PC Tools

![C#](https://img.shields.io/badge/C%23-.NET%208-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Windows-10%20%7C%2011%20%7C%20LTSC%20(x64)-0078D6?style=flat-square&logo=windows11&logoColor=white)
![Version](https://img.shields.io/badge/Release-v3.0-8B5CF6?style=flat-square)

Utilitário desktop para **manutenção, pós-formatação, otimização, limpeza e diagnóstico do Windows**, reunindo rotinas de bancada em uma única interface.

**Download direto:** [Baixar última versão (.zip)](https://github.com/Tiaozin/NEXORA-PC-Tools/releases)

---

## Funcionalidades

- **Informações do PC:** exibe especificações completas de processador, placa de vídeo (com versão real do driver), memória RAM (capacidade, frequência real e canal), placa-mãe/BIOS (UEFI/Legacy), versão do Windows e discos.
- **Programas (WinGet):** instalação rápida em lote separada por categorias (*Populares*, *Hardware & Diagnóstico*, *Jogos*, *Runtimes/DLLs* e *Dev & Suporte*), atualização geral e busca manual. Conta com **instalação automática do WinGet** caso o sistema (como o Windows LTSC) não o possua.
- **Download de ISOs:** acesso direto às imagens oficiais do Windows 10, Windows 11, edições Enterprise LTSC e Server, assistente Fido (PowerShell), além de links para Rufus, Ventoy e guia rápido para pendrive bootável.
- **Ativação do Windows:** verificação rápida do status de licença e atalho para ativação.
- **Otimização do Sistema:** desativação segura de serviços desnecessários em segundo plano com backup automático e restauração em um clique.
- **Planos de Energia:** alternância instantânea entre *Desempenho Máximo*, *Alto Desempenho*, *Equilibrado* e *Economia de Energia*.
- **Drivers e Dispositivos:** verificação de dispositivos com erro e atalhos diretos para drivers NVIDIA, AMD e Windows Update.
- **Limpeza do Windows:** remoção de arquivos temporários, lixeira, cache DNS, downloads do Windows Update, limpeza de componentes (`DISM`), miniaturas e relatórios de erro.

---

## Como Usar

1. Acesse **[Releases](https://github.com/Tiaozin/NEXORA-PC-Tools/releases)** e baixe o arquivo `.zip` mais recente.
2. Extraia a pasta em qualquer local do computador.
3. Execute o **`NEXORA PC Tools.exe`** como Administrador.

> **Requisito:** Caso o Windows ainda não possua o runtime necessário, instale o [.NET 8 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0).

---

## Como Compilar do Zero

Requer [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado no Windows 10/11 (x64):

```powershell
git clone [https://github.com/Tiaozin/NEXORA-PC-Tools.git](https://github.com/Tiaozin/NEXORA-PC-Tools.git)
cd NEXORA-PC-Tools
dotnet restore
dotnet run
