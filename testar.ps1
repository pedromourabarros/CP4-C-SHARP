# Script PowerShell para testar a aplicação C# .NET 8
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  TESTADOR DA APLICAÇÃO C# .NET 8" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Compilando o projeto..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERRO: Falha na compilação!" -ForegroundColor Red
    Read-Host "Pressione Enter para sair"
    exit 1
}

Write-Host ""
Write-Host "Compilação bem-sucedida!" -ForegroundColor Green
Write-Host ""
Write-Host "Executando a aplicação..." -ForegroundColor Yellow
Write-Host ""
Write-Host "NOTA: Digite o caminho: $PWD\exemplos"
Write-Host "      E confirme com 'S' quando solicitado"
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

dotnet run

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Teste concluído!"
Write-Host "Verifique o relatório em: exemplos\export\relatorio.txt"
Write-Host "========================================" -ForegroundColor Cyan
Read-Host "Pressione Enter para sair"
