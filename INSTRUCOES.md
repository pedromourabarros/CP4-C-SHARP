# Instruções Rápidas

## Como Executar Rapidamente

### Opção 1: Script Automático (Recomendado)
```bash
# Windows (PowerShell)
.\testar.ps1

# Windows (CMD)
testar.bat
```

### Opção 2: Comandos Manuais
```bash
# 1. Compilar
dotnet build

# 2. Executar
dotnet run

# 3. Quando solicitado, digite:
C:\Users\win11\OneDrive\Desktop\CP4-C#\exemplos

# 4. Confirme com 'S'
```

## Estrutura do Projeto
```
CP4-C#/
├── Program.cs                    # Código principal
├── ProcessAsyncArqTxt.csproj    # Projeto .NET 8
├── exemplos/                     # Arquivos de teste
│   ├── arquivo1.txt
│   ├── arquivo2.txt
│   └── arquivo3.txt
├── export/                       # Relatórios gerados
│   └── relatorio.txt
├── testar.bat                    # Script Windows CMD
├── testar.ps1                    # Script PowerShell
└── README.md                     # Documentação completa
```

## O que a Aplicação Faz

1. Pede para o usuário informar um diretório com arquivos .txt
2. Lista todos os arquivos encontrados
3. Processa os arquivos em paralelo usando async/await
4. Conta linhas e palavras em cada arquivo
5. Gera um relatório na pasta export/
6. Mantém o console responsivo durante todo o processo

## Funcionalidades Implementadas

- Console Application em C# (.NET 8)
- Processamento assíncrono com async/await
- Contagem de linhas e palavras
- Relatório consolidado em arquivo
- Interface responsiva durante processamento
- Tratamento de erros robusto
- Validação de entrada do usuário
- Processamento paralelo de múltiplos arquivos

## Exemplo de Saída

```
=== PROCESSADOR ASSÍNCRONO DE ARQUIVOS DE TEXTO ===
Versão: .NET 8 - C#

Digite o caminho completo do diretório: C:\...\exemplos

Arquivos .txt encontrados (3):
--------------------------------------------------
001. arquivo1.txt
002. arquivo2.txt
003. arquivo3.txt
--------------------------------------------------
Total: 3 arquivo(s)

Deseja processar estes arquivos? (S/N): S

=== INICIANDO PROCESSAMENTO ASSÍNCRONO ===
Iniciando processamento paralelo dos arquivos...

Processando arquivo: arquivo1.txt...
Processando arquivo: arquivo2.txt...
Processando arquivo: arquivo3.txt...
  ✓ arquivo2.txt - 10 linhas - 75 palavras
  ✓ arquivo3.txt - 12 linhas - 54 palavras
  ✓ arquivo1.txt - 10 linhas - 80 palavras

=== GERANDO RELATÓRIO ===
Relatório salvo com sucesso em: C:\...\exemplos\export\relatorio.txt

=== PROCESSAMENTO CONCLUÍDO COM SUCESSO! ===
```

## Requisitos Técnicos

- .NET 8 SDK instalado
- Windows, macOS ou Linux
- PowerShell ou CMD (para scripts)

## Notas Importantes

- A aplicação cria automaticamente a pasta export/
- O relatório é salvo como export/relatorio.txt
- Arquivos são processados em paralelo para melhor performance
- O console permanece responsivo durante todo o processamento
- Tratamento de erros robusto para arquivos problemáticos

---

**Aplicação 100% funcional e testada!**
