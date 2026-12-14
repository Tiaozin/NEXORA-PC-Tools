# NEXORA PC Tools

<p>Utilitário desktop para manutenção, diagnóstico de hardware, otimização de sistema e instalação automatizada de programas no Windows.</p>

![C#](https://img.shields.io/badge/C%23-.NET%208-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Windows-10%20%7C%2011%20%7C%20LTSC%20(x64)-0078D6?style=flat-square&logo=windows11&logoColor=white)
![Version](https://img.shields.io/badge/Release-v3.0-8B5CF6?style=flat-square)

<img src="Assets/preview.png" alt="NEXORA PC Tools Preview" width="850">

## Funcionalidades

- **Diagnóstico de Hardware:** leitura detalhada de CPU, placa-mãe (modo de boot UEFI/Legacy), memória RAM (frequência e canais reais), armazenamento e versão exata do driver da GPU.
- **Limpeza & Manutenção:** remoção rápida de arquivos temporários do sistema, cache do Windows Update, logs antigos e otimização de espaço em disco.
- **Otimização de Sistema:** gerenciamento de serviços desnecessários, planos de energia (Alto Desempenho / Desempenho Máximo) e ajustes de resposta do Windows.
- **Instalador em Lote (WinGet):** instalação automatizada de softwares organizados por categorias (*Populares*, *Hardware & Diagnóstico*, *Jogos*, *Runtimes/DLLs* e *Dev & Suporte*), com suporte automático para instalação do WinGet em edições **Windows LTSC**.
- **Central de ISOs & Boot:** links diretos para imagens oficiais do Windows 10, Windows 11, LTSC e Server, assistente Fido (PowerShell), Rufus e Ventoy.

---

## Como Baixar e Usar

Acesse a aba **[Releases](../../releases)** do repositório e escolha a versão ideal para você:

1. **Instalador (`NEXORA-PC-Tools-v3.0-Setup.exe`) — Recomendado:**
   Instala o aplicativo no Windows e cria atalhos na Área de Trabalho e no Menu Iniciar.
2. **Versão Portátil (`NEXORA-PC-Tools-v3.0-Portatil.zip`):**
   Basta extrair o arquivo `.zip` e executar direto, sem precisar instalar nada — ideal para pendrive de bancada.

> **Nota sobre permissões e aviso do Windows:**
> - Recomenda-se executar o programa como **Administrador** para que todas as rotinas de limpeza, serviços e planos de energia funcionem sem restrições.
> - Por ser um projeto independente e de código aberto sem certificado digital pago, o **Windows SmartScreen** pode exibir um aviso na primeira execução. Caso apareça, clique em **Mais informações** > **Executar assim mesmo**. Todo o código-fonte está disponível neste repositório para auditoria.

---

## Compilar pelo Código-Fonte

Caso queira clonar e gerar o build manualmente:

### Pré-requisitos
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows 10 ou Windows 11 (x64)

### Comandos
```bash
git clone https://github.com/Tiaozin/NEXORA-PC-Tools.git
cd NEXORA-PC-Tools
dotnet publish -c Release -r win-x64 --self-contained true -p:DebugType=none -p:SatelliteResourceLanguages=pt-BR
```

---

## Autor

<table>
  <tr>
    <td align="center">
      <a href="https://github.com/Tiaozin">
        <img src="https://github.com/Tiaozin.png" width="85px;" alt="Sebastião Marcos"/><br />
        <sub><b>@Tiaozin</b></sub>
      </a>
    </td>
    <td>
      <strong>Sebastião Marcos</strong><br />
      Sistemas de Informação — IFMG • Campus São João Evangelista<br /><br />
      <a href="https://github.com/Tiaozin">
        <img src="https://img.shields.io/badge/GitHub-Tiaozin-181717?style=flat-square&logo=github&logoColor=white" alt="GitHub">
      </a>
    </td>
  </tr>
</table>
