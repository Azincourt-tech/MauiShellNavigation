# MauiShellNavigation

Este é um projeto de exemplo e ponto de partida para aplicações construídas com **.NET MAUI (Multi-platform App UI)**, com foco na exploração e implementação da estrutura de navegação **Shell**.

## 🚀 Sobre o Projeto

O projeto utiliza o **.NET 10.0** e fornece uma base sólida para criar aplicativos multiplataforma que rodam em:
- **Android** (API 21.0 ou superior)
- **iOS** (15.0 ou superior)
- **macOS** (Mac Catalyst 15.0 ou superior)
- **Windows** (10.0.17763.0 ou superior)

Atualmente, o projeto contém a estrutura inicial padrão do .NET MAUI, incluindo:
- **AppShell**: Configuração centralizada de navegação.
- **MainPage**: Uma página inicial com um contador funcional para demonstrar a integração entre XAML e C#.
- **Recursos**: Gerenciamento de ícones, splash screens, fontes personalizadas e imagens de forma compartilhada.

## 🛠️ Tecnologias Utilizadas

- **C# / .NET 10.0**
- **XAML** para definição de interfaces.
- **.NET MAUI Shell** para gerenciamento de rotas e navegação.
- **Microsoft.Extensions.Logging** para depuração.

## 📂 Estrutura do Código

- `AppShell.xaml`: Define a hierarquia visual e as rotas do aplicativo.
- `MainPage.xaml`: Interface da página principal.
- `MauiProgram.cs`: Ponto de entrada do aplicativo onde os serviços e fontes são configurados.
- `Platforms/`: Contém código específico para cada sistema operacional, se necessário.
- `Resources/`: Centraliza ativos como fontes, imagens e estilos (XAML).

## 🏁 Como Começar

1. **Pré-requisitos**:
   - Visual Studio 2022 com a carga de trabalho ".NET Multi-platform App UI development".
   - SDK do .NET 10.0 instalado.

2. **Execução**:
   - Abra o arquivo `MauiShellNavigation.slnx` no Visual Studio.
   - Selecione a plataforma de destino (Android, iOS, Windows ou Mac).
   - Pressione `F5` para compilar e rodar.
