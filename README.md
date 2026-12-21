# Processamento assíncrono de arquivos de texto em C#

## Sobre o Projeto

Este projeto foi desenvolvido como parte da disciplina C# Software Development. É uma aplicação console que processa múltiplos arquivos de texto de forma assíncrona, contando linhas e palavras em cada arquivo e gerando um relatório consolidado.

## Desenvolvedores

**Grupo**

- **RM550161** - Eduardo Osorio Filho
- **RM550610** - Fabio Hideki Kamikihara  
- **RM550260** - Pedro Moura Barros
- **RM98896** - Rodrigo Fernandes dos Santos

## Funcionalidades

- Seleção de diretório pelo usuário
- Busca automática de arquivos .txt
- Processamento paralelo usando async/await
- Contagem de linhas e palavras
- Geração de relatório consolidado
- Interface responsiva durante processamento
- Tratamento de erros

## Requisitos

- .NET 8.0 ou superior
- Windows, macOS ou Linux
- Visual Studio 2022 ou VS Code

## Estrutura do Projeto

```
ProcessAsyncArqTxt/
├── Program.cs                 # Código principal
├── ProcessAsyncArqTxt.csproj  # Arquivo de projeto
├── README.md                  # Documentação
├── exemplos/                  # Arquivos de teste
└── export/                    # Relatórios gerados
```

## Como Executar

### Pré-requisitos
Verifique se o .NET 8 SDK está instalado:
```bash
dotnet --version
```

### Compilar e Executar
```bash
# Compilar
dotnet build

# Executar
dotnet run
```

### Modo Release
```bash
dotnet run --configuration Release
```

## Como Usar

1. Execute a aplicação com `dotnet run`
2. Digite o caminho do diretório com arquivos .txt
3. Confirme o processamento digitando 'S'
4. Aguarde o processamento automático
5. Verifique o relatório na pasta `export/relatorio.txt`

## Características Técnicas

### Programação Assíncrona
- Uso de Task.WhenAll() para processamento paralelo
- Implementação de async/await para operações de I/O
- Console responsivo durante todo o processamento

### Manipulação de Arquivos
- Leitura assíncrona com File.ReadAllLinesAsync()
- Criação automática de diretórios
- Tratamento robusto de erros

### Estrutura do Código
- Program.cs: Lógica principal
- ResultadoProcessamento: Classe para resultados
- Métodos assíncronos bem organizados

## Formato do Relatório

O relatório inclui estatísticas gerais e detalhes por arquivo:

```
RELATÓRIO DE PROCESSAMENTO DE ARQUIVOS DE TEXTO
============================================================
Data/Hora: 15/12/2024 14:30:25
Diretório: C:\Users\Usuario\Documentos\ArquivosTxt
Total de arquivos: 5
------------------------------------------------------------

ESTATÍSTICAS GERAIS:
  • Total de linhas processadas: 1,250
  • Total de palavras processadas: 8,750
  • Arquivos processados com sucesso: 5
  • Arquivos com erro: 0

DETALHES POR ARQUIVO:
------------------------------------------------------------
arquivo1.txt - 100 linhas - 560 palavras
arquivo2.txt - 230 linhas - 1500 palavras
arquivo3.txt - 180 linhas - 1200 palavras
------------------------------------------------------------
```

## Testes

### Arquivos de Teste
Use os arquivos incluídos na pasta `exemplos/` ou baixe os 1.000 arquivos disponibilizados:
https://github.com/fcrusco/ProcessAsyncArqTxt/blob/master/ProcessAsyncArqTxt/arquivos-txt.zip

### Cenários de Teste
- Pasta vazia
- Pasta com arquivos .txt
- Arquivos com problemas
- Diretório inválido

## Critérios de Avaliação

- Uso correto de programação assíncrona
- Manipulação adequada de arquivos
- Código bem organizado e estruturado
- Interface clara para o usuário
- Tratamento de erros

## Notas de Implementação

- Encoding UTF-8 para caracteres especiais
- Processamento paralelo para melhor performance
- Confirmação antes de processar arquivos
- Validação de entrada e tratamento de exceções

## Scripts de Teste

- `testar.bat` - Script para CMD
- `testar.ps1` - Script para PowerShell

## Licença

Projeto educacional desenvolvido para a disciplina C# Software Development.

---

