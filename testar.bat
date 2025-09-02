@echo off
echo ========================================
echo   TESTADOR DA APLICACAO C# .NET 8
echo ========================================
echo.

echo Compilando o projeto...
dotnet build
if %ERRORLEVEL% NEQ 0 (
    echo ERRO: Falha na compilacao!
    pause
    exit /b 1
)

echo.
echo Compilacao bem-sucedida!
echo.
echo Executando a aplicacao...
echo.
echo NOTA: Digite o caminho: %CD%\exemplos
echo       E confirme com 'S' quando solicitado
echo.
echo ========================================
echo.

dotnet run

echo.
echo ========================================
echo Teste concluido!
echo Verifique o relatorio em: exemplos\export\relatorio.txt
echo ========================================
pause
