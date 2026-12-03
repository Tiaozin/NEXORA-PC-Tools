# NEXORA PC Tools

![C#](https://img.shields.io/badge/C%23-.NET%208-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![WPF](https://img.shields.io/badge/Interface-WPF%20Desktop-0078D4?style=flat-square&logo=windows&logoColor=white)
![Platform](https://img.shields.io/badge/Windows-10%20%7C%2011%20(x64)-0078D6?style=flat-square&logo=windows11&logoColor=white)

Utilitário desktop para **manutenção, otimização, limpeza, energia e diagnóstico do Windows**, reunindo rotinas técnicas de bancada em uma interface gráfica moderna.

Desenvolvido em **C#** com **WPF** sobre **.NET 8**, o aplicativo já solicita elevação automática de privilégios (`app.manifest`) para executar comandos administrativos do sistema sem depender de scripts soltos no terminal.

**Download direto (Release):** [Baixar última versão (.zip)](https://github.com/Tiaozin/NEXORA-PC-Tools/releases)

---

## Capturas de Tela

| Diagnóstico e Hardware | Limpeza e Otimização |
| :---: | :---: |
| ![Informações do PC](img/hardware.png) | ![Limpeza do Sistema](img/limpeza.png) |

---

## Funcionalidades

- [x] **Informações do PC:** leitura detalhada de processador e memória via `WMI`, placa de vídeo dedicada/integrada via `Vortice.DXGI`, placa-mãe, versão do Windows e unidades de armazenamento.
- [x] **Ativação do Windows:** verificação rápida do status atual de licença e atalho para o assistente de ativação.
- [x] **Otimização do Sistema:** desativação segura de serviços desnecessários do Windows com backup automático e restauração em um clique.
- [x] **Planos de Energia:** alternância instantânea entre *Desempenho Máximo*, *Alto Desempenho*, *Equilibrado* e *Economia de Energia*.
- [x] **Drivers e Dispositivos:** verificação do Gerenciador de Dispositivos e atalhos diretos para portais de drivers e Windows Update.
- [x] **Limpeza do Windows:** remoção de arquivos temporários (`%TEMP%` e `Windows\Temp`), lixeira, cache DNS, cache do Windows Update, limpeza de componentes via `DISM`, miniaturas, relatórios de erro e modo de limpeza completa.
- [ ] **Programas (WinGet):** instalação em lote, atualização geral (`upgrade --all`), busca e desinstalação por ID *(em correção)*.

---

## Tecnologias e Dependências

- **Linguagem / Framework:** C# e .NET 8 (`net8.0-windows` com WPF)
- **Hardware e Diagnóstico:** `System.Management` (WMI) e `Vortice.DXGI`
- **Privilégios:** execução nativa como Administrador via `app.manifest`
- **Integração de Pacotes:** WinGet (Windows Package Manager)

---

## Como Usar (Versão Pronta)

Se você só quer rodar a ferramenta sem instalar SDK nem compilar código:

1. Acesse a aba **[Releases](https://github.com/Tiaozin/NEXORA-PC-Tools/releases)** aqui no GitHub e baixe o arquivo `.zip` mais recente.
2. Extraia o conteúdo em qualquer pasta do seu PC.
3. Execute o **`NEXORA PC Tools.exe`** e aceite a confirmação de Administrador (UAC) do Windows.

> **Nota:** Caso o Windows não tenha o runtime do .NET 8 instalado, baixe o [.NET 8 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0).

---

## Como Compilar do Zero (Desenvolvedores)

### 1. Pré-requisitos
- Windows 10 ou Windows 11 (64 bits)
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### 2. Clonar e rodar via terminal
Abra o PowerShell e execute:

```powershell
git clone [https://github.com/Tiaozin/NEXORA-PC-Tools.git](https://github.com/Tiaozin/NEXORA-PC-Tools.git)
cd NEXORA-PC-Tools
dotnet restore
dotnet run
```

### 3. Gerar build de Release (opcional)

```powershell
dotnet publish -c Release -r win-x64 --self-contained false
```

Os arquivos compilados serão gerados em `bin\Release\net8.0-windows\win-x64\publish\`.

---

## Autor

Feito por **Sebastião Marcos ([Tiaozin](https://github.com/Tiaozin))** — Sistemas de Informação (IFMG — Campus São João Evangelista).
