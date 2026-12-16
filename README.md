# NEXORA PC Tools

<p>Utilitário desktop para manutenção, diagnóstico de hardware, otimização de sistema, gerenciamento de memória RAM e instalação automatizada de programas no Windows.</p>

![C#](https://img.shields.io/badge/C%23-.NET%208-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Windows-10%20%7C%2011%20%7C%20LTSC%20(x64)-0078D6?style=flat-square&logo=windows11&logoColor=white)
![Version](https://img.shields.io/badge/Release-v3.1-8B5CF6?style=flat-square)

<img src="Assets/preview.png" alt="NEXORA PC Tools Preview" width="850">

## Funcionalidades

- **Diagnóstico de Hardware:** leitura detalhada de CPU, placa-mãe (modo de boot UEFI/Legacy), memória RAM (frequência e canais reais), armazenamento e versão exata do driver da GPU.
- **Otimizador de Memória RAM:** limpeza nativa de *Working Set*, *Standby List*, *Modified Page List* e *Low Priority Standby List*, com limpeza automática configurável por limite de uso (%) ou intervalo de tempo.
- **Execução em Segundo Plano (System Tray):** monitoramento em tempo real direto na bandeja do sistema (exibindo porcentagem livre de RAM, paginação e cache do sistema ao passar o mouse), com opção de iniciar minimizado junto com o Windows.
- **Limpeza & Manutenção:** remoção rápida de arquivos temporários do sistema, cache do Windows Update, logs antigos e otimização de espaço em disco.
- **Otimização de Sistema:** gerenciamento de serviços desnecessários (com backup e restauração), planos de energia (Alto Desempenho / Desempenho Máximo) e ajustes de resposta do Windows.
- **Instalador em Lote (WinGet):** instalação automatizada de softwares organizados por categorias (*Populares*, *Hardware & Diagnóstico*, *Jogos*, *Runtimes/DLLs* e *Dev & Suporte*), com suporte automático para instalação do WinGet em edições **Windows LTSC**.
- **Central de ISOs & Boot:** links diretos para imagens oficiais do Windows 10, Windows 11, LTSC e Server, assistente Fido (PowerShell), Rufus e Ventoy.

---

## Como Baixar e Usar

Acesse a aba **[Releases](../../releases)** do repositório e escolha a versão ideal para você:

1. **Instalador (`NEXORA-PC-Tools-v3.2-Setup.exe`) — Recomendado:**
   Instala o aplicativo no Windows e cria atalhos na Área de Trabalho e no Menu Iniciar.
2. **Versão Portátil (`NEXORA-PC-Tools-v3.2-Portatil.zip`):**
   Basta extrair o arquivo `.zip` e executar direto, sem precisar instalar nada — ideal para pendrive de bancada.

> **Nota sobre permissões e aviso do Windows:**
> - O programa já solicita execução como **Administrador** automaticamente para que todas as rotinas de limpeza de RAM, serviços e planos de energia funcionem sem restrições.
> - Por ser um projeto independente e de código aberto sem certificado digital pago, o **Windows SmartScreen** pode exibir um aviso na primeira execução. Caso apareça, clique em **Mais informações** > **Executar assim mesmo**. Todo o código-fonte está disponível neste repositório para auditoria.

---

## Compilar pelo Código-Fonte

Caso queira clonar e gerar o build manualmente:

### Pré-requisitos
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows 10 ou Windows 11 (x64)

### Comandos
```bash
git clone [https://github.com/Tiaozin/NEXORA-PC-Tools.git](https://github.com/Tiaozin/NEXORA-PC-Tools.git)
cd NEXORA-PC-Tools
dotnet publish -c Release -r win-x64 --self-contained true -p:DebugType=none -p:SatelliteResourceLanguages=pt-BR
