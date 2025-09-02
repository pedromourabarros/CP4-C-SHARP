using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace ProcessAsyncArqTxt
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== PROCESSADOR ASSÍNCRONO DE ARQUIVOS DE TEXTO ===");
            Console.WriteLine("Versão: .NET 8 - C#");
            Console.WriteLine();

            try
            {
                // Pede para o usuário informar o diretório
                string diretorio = SolicitarDiretorio();
                
                if (string.IsNullOrEmpty(diretorio) || !Directory.Exists(diretorio))
                {
                    Console.WriteLine("Diretório inválido ou não encontrado!");
                    return;
                }

                // Procura todos os arquivos .txt no diretório
                string[] arquivosTxt = Directory.GetFiles(diretorio, "*.txt", SearchOption.TopDirectoryOnly);
                
                if (arquivosTxt.Length == 0)
                {
                    Console.WriteLine("Nenhum arquivo .txt encontrado no diretório especificado!");
                    return;
                }

                // Mostra os arquivos encontrados
                Console.WriteLine($"\nArquivos .txt encontrados ({arquivosTxt.Length}):");
                Console.WriteLine(new string('-', 50));
                
                for (int i = 0; i < arquivosTxt.Length; i++)
                {
                    string nomeArquivo = Path.GetFileName(arquivosTxt[i]);
                    Console.WriteLine($"{i + 1:D3}. {nomeArquivo}");
                }
                
                Console.WriteLine(new string('-', 50));
                Console.WriteLine($"Total: {arquivosTxt.Length} arquivo(s)");
                Console.WriteLine();

                // Pede confirmação para processar
                Console.Write("Deseja processar estes arquivos? (S/N): ");
                string resposta = Console.ReadLine()?.Trim().ToUpper();
                
                if (resposta != "S" && resposta != "SIM")
                {
                    Console.WriteLine("Processamento cancelado pelo usuário.");
                    return;
                }

                Console.WriteLine("\n=== INICIANDO PROCESSAMENTO ASSÍNCRONO ===");
                Console.WriteLine();

                // Processa os arquivos de forma assíncrona
                var resultados = await ProcessarArquivosAsync(arquivosTxt);

                // Gera o relatório final
                await GerarRelatorioAsync(resultados, diretorio);

                Console.WriteLine("\n=== PROCESSAMENTO CONCLUÍDO COM SUCESSO! ===");
                Console.WriteLine($"Relatório salvo em: {Path.Combine(diretorio, "export", "relatorio.txt")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro durante a execução: {ex.Message}");
                Console.WriteLine($"Detalhes: {ex}");
            }

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }

        static string SolicitarDiretorio()
        {
            Console.Write("Digite o caminho completo do diretório: ");
            string diretorio = Console.ReadLine()?.Trim();
            
            if (string.IsNullOrEmpty(diretorio))
            {
                Console.WriteLine("Caminho não pode estar vazio!");
                return SolicitarDiretorio();
            }

            // Remove aspas se o usuário colocar
            diretorio = diretorio.Trim('"', '\'');
            
            return diretorio;
        }

        static async Task<List<ResultadoProcessamento>> ProcessarArquivosAsync(string[] arquivos)
        {
            var resultados = new List<ResultadoProcessamento>();
            var tasks = new List<Task<ResultadoProcessamento>>();

            Console.WriteLine("Iniciando processamento paralelo dos arquivos...");
            Console.WriteLine();

            // Cria uma tarefa para cada arquivo
            foreach (string arquivo in arquivos)
            {
                tasks.Add(ProcessarArquivoAsync(arquivo));
            }

            // Aguarda todas as tarefas terminarem
            var resultadosArray = await Task.WhenAll(tasks);
            resultados.AddRange(resultadosArray);

            // Ordena por nome do arquivo
            resultados.Sort((a, b) => string.Compare(a.NomeArquivo, b.NomeArquivo, StringComparison.OrdinalIgnoreCase));

            return resultados;
        }

        static async Task<ResultadoProcessamento> ProcessarArquivoAsync(string caminhoArquivo)
        {
            string nomeArquivo = Path.GetFileName(caminhoArquivo);
            
            Console.WriteLine($"Processando arquivo: {nomeArquivo}...");
            
            try
            {
                // Pequeno delay para mostrar o processamento assíncrono
                await Task.Delay(100);
                
                // Lê o arquivo de forma assíncrona
                string[] linhas = await File.ReadAllLinesAsync(caminhoArquivo);
                
                int totalLinhas = linhas.Length;
                int totalPalavras = 0;

                // Conta as palavras em cada linha
                foreach (string linha in linhas)
                {
                    if (!string.IsNullOrWhiteSpace(linha))
                    {
                        string[] palavras = linha.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                        totalPalavras += palavras.Length;
                    }
                }

                var resultado = new ResultadoProcessamento
                {
                    NomeArquivo = nomeArquivo,
                    TotalLinhas = totalLinhas,
                    TotalPalavras = totalPalavras,
                    CaminhoCompleto = caminhoArquivo
                };

                Console.WriteLine($"  ✓ {nomeArquivo} - {totalLinhas} linhas - {totalPalavras} palavras");
                
                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ✗ Erro ao processar {nomeArquivo}: {ex.Message}");
                
                return new ResultadoProcessamento
                {
                    NomeArquivo = nomeArquivo,
                    TotalLinhas = 0,
                    TotalPalavras = 0,
                    CaminhoCompleto = caminhoArquivo,
                    Erro = ex.Message
                };
            }
        }

        static async Task GerarRelatorioAsync(List<ResultadoProcessamento> resultados, string diretorioBase)
        {
            Console.WriteLine("\n=== GERANDO RELATÓRIO ===");
            
            // Cria a pasta export se não existir
            string pastaExport = Path.Combine(diretorioBase, "export");
            Directory.CreateDirectory(pastaExport);
            
            string caminhoRelatorio = Path.Combine(pastaExport, "relatorio.txt");
            
            try
            {
                using var writer = new StreamWriter(caminhoRelatorio, false, System.Text.Encoding.UTF8);
                
                // Cabeçalho do relatório
                await writer.WriteLineAsync("RELATÓRIO DE PROCESSAMENTO DE ARQUIVOS DE TEXTO");
                await writer.WriteLineAsync(new string('=', 60));
                await writer.WriteLineAsync($"Data/Hora: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                await writer.WriteLineAsync($"Diretório: {diretorioBase}");
                await writer.WriteLineAsync($"Total de arquivos: {resultados.Count}");
                await writer.WriteLineAsync(new string('-', 60));
                await writer.WriteLineAsync();

                // Calcula estatísticas gerais
                int totalLinhas = resultados.Sum(r => r.TotalLinhas);
                int totalPalavras = resultados.Sum(r => r.TotalPalavras);
                int arquivosComErro = resultados.Count(r => !string.IsNullOrEmpty(r.Erro));
                
                await writer.WriteLineAsync("ESTATÍSTICAS GERAIS:");
                await writer.WriteLineAsync($"  • Total de linhas processadas: {totalLinhas:N0}");
                await writer.WriteLineAsync($"  • Total de palavras processadas: {totalPalavras:N0}");
                await writer.WriteLineAsync($"  • Arquivos processados com sucesso: {resultados.Count - arquivosComErro}");
                await writer.WriteLineAsync($"  • Arquivos com erro: {arquivosComErro}");
                await writer.WriteLineAsync();

                // Lista os detalhes de cada arquivo
                await writer.WriteLineAsync("DETALHES POR ARQUIVO:");
                await writer.WriteLineAsync(new string('-', 60));
                
                foreach (var resultado in resultados)
                {
                    if (string.IsNullOrEmpty(resultado.Erro))
                    {
                        await writer.WriteLineAsync($"{resultado.NomeArquivo} - {resultado.TotalLinhas} linhas - {resultado.TotalPalavras} palavras");
                    }
                    else
                    {
                        await writer.WriteLineAsync($"{resultado.NomeArquivo} - ERRO: {resultado.Erro}");
                    }
                }
                
                await writer.WriteLineAsync(new string('-', 60));
                
                // Rodapé
                await writer.WriteLineAsync();
                await writer.WriteLineAsync($"Relatório gerado em: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                await writer.WriteLineAsync("Processador Assíncrono de Arquivos de Texto - .NET 8");
                
                Console.WriteLine($"Relatório salvo com sucesso em: {caminhoRelatorio}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao gerar relatório: {ex.Message}");
                throw;
            }
        }
    }

    public class ResultadoProcessamento
    {
        public string NomeArquivo { get; set; } = string.Empty;
        public int TotalLinhas { get; set; }
        public int TotalPalavras { get; set; }
        public string CaminhoCompleto { get; set; } = string.Empty;
        public string? Erro { get; set; }
    }
}
