/*
 * ============================================================
 * U2: Tarefa - Busca Linear vs Busca Binária
 * Disciplina: Ambiente Digital EAD
 * ============================================================
 * 
 * COMO USAR:
 * 1. Baixe o dicionário em: https://www.ime.usp.br/~pf/dicios/index.html
 *    (recomendado: "palavras.txt" — lista sem acentos, ou "br-utf8.txt" com acentos)
 * 2. Ajuste a variável CAMINHO_ARQUIVO abaixo com o caminho do arquivo baixado
 * 3. Compile e execute:
 *      dotnet run   (ou use o botão Run no Replit/OneCompiler)
 * ============================================================
 */

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

class BuscaPalavras
{
    // -------------------------------------------------------
    // CONFIGURAÇÃO — altere o caminho conforme necessário
    // -------------------------------------------------------
    const string CAMINHO_ARQUIVO = "palavras.txt"; // caminho do dicionário baixado

    // Frase que será buscada palavra por palavra
    static readonly string FRASE =
        "Não atire o pau no gato\n" +
        "Porque isso\n" +
        "Não se faz\n" +
        "O gatinho\n" +
        "É nosso amigo\n" +
        "Não devemos maltratar os animais\n" +
        "Jamais";

    // -------------------------------------------------------
    // PONTO DE ENTRADA
    // -------------------------------------------------------
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Busca Linear vs Busca Binária ===\n");

        // 1. Carregar o arquivo para a memória
        string[] dicionario = CarregarDicionario(CAMINHO_ARQUIVO);
        if (dicionario == null) return;

        Console.WriteLine($"Dicionário carregado: {dicionario.Length:N0} palavras.\n");

        // 2. Extrair palavras únicas da frase (normalizadas para comparação)
        string[] palavrasDaFrase = ExtrairPalavras(FRASE);
        Console.WriteLine("Frase utilizada:");
        Console.WriteLine(FRASE);
        Console.WriteLine($"\nPalavras extraídas para busca ({palavrasDaFrase.Length}):");
        Console.WriteLine(string.Join(", ", palavrasDaFrase));
        Console.WriteLine();

        // 3. Preparar cópia ordenada do dicionário para busca binária
        string[] dicionarioOrdenado = (string[])dicionario.Clone();
        Array.Sort(dicionarioOrdenado, StringComparer.OrdinalIgnoreCase);

        // -------------------------------------------------------
        // BUSCA LINEAR
        // -------------------------------------------------------
        Console.WriteLine("--- BUSCA LINEAR ---");
        var swLinear = Stopwatch.StartNew();

        foreach (string palavra in palavrasDaFrase)
        {
            bool encontrada = BuscaLinear(dicionario, palavra);
            Console.WriteLine($"  \"{palavra}\" → {(encontrada ? "encontrada" : "NÃO encontrada")}");
        }

        swLinear.Stop();
        double tempoLinearMs = swLinear.Elapsed.TotalMilliseconds;

        // -------------------------------------------------------
        // BUSCA BINÁRIA
        // -------------------------------------------------------
        Console.WriteLine("\n--- BUSCA BINÁRIA ---");
        var swBinaria = Stopwatch.StartNew();

        foreach (string palavra in palavrasDaFrase)
        {
            bool encontrada = BuscaBinaria(dicionarioOrdenado, palavra);
            Console.WriteLine($"  \"{palavra}\" → {(encontrada ? "encontrada" : "NÃO encontrada")}");
        }

        swBinaria.Stop();
        double tempoBinariaMs = swBinaria.Elapsed.TotalMilliseconds;

        // -------------------------------------------------------
        // RESULTADOS COMPARATIVOS
        // -------------------------------------------------------
        Console.WriteLine("\n============================================");
        Console.WriteLine("            COMPARATIVO DE TEMPO            ");
        Console.WriteLine("============================================");
        Console.WriteLine($"  Busca Linear:  {tempoLinearMs,10:F4} ms  ({tempoLinearMs * 1000,10:F2} µs)");
        Console.WriteLine($"  Busca Binária: {tempoBinariaMs,10:F4} ms  ({tempoBinariaMs * 1000,10:F2} µs)");
        Console.WriteLine("--------------------------------------------");

        if (tempoBinariaMs > 0)
        {
            double fator = tempoLinearMs / tempoBinariaMs;
            Console.WriteLine($"  A busca binária foi ~{fator:F1}x mais rápida.");
        }

        Console.WriteLine("============================================");
        Console.WriteLine("\nUnidades: ms = milissegundos | µs = microssegundos");
    }

    // -------------------------------------------------------
    // CARREGAR DICIONÁRIO
    // Lê o arquivo linha a linha e retorna um array de strings.
    // Linhas vazias e linhas que começam com '#' são ignoradas.
    // -------------------------------------------------------
    static string[] CarregarDicionario(string caminho)
    {
        if (!File.Exists(caminho))
        {
            Console.WriteLine($"ERRO: arquivo '{caminho}' não encontrado.");
            Console.WriteLine("Baixe o dicionário em https://www.ime.usp.br/~pf/dicios/index.html");
            Console.WriteLine("e coloque o arquivo na mesma pasta do programa.");
            return null;
        }

        // Tenta UTF-8; se falhar, usa Latin-1 (ISO-8859-1)
        string[] linhas;
        try
        {
            linhas = File.ReadAllLines(caminho, Encoding.UTF8);
        }
        catch
        {
            linhas = File.ReadAllLines(caminho, Encoding.Latin1);
        }

        // Filtra linhas vazias e comentários
        return linhas
            .Where(l => !string.IsNullOrWhiteSpace(l) && !l.StartsWith("#"))
            .Select(l => l.Trim())
            .ToArray();
    }

    // -------------------------------------------------------
    // EXTRAIR PALAVRAS DA FRASE
    // Remove pontuação, converte para minúsculas e elimina duplicatas.
    // -------------------------------------------------------
    static string[] ExtrairPalavras(string frase)
    {
        // Separa por espaço, quebra de linha e outros separadores
        char[] separadores = { ' ', '\n', '\r', '\t', ',', '.', '!', '?', ';', ':', '-', '"', '\'' };

        return frase
            .Split(separadores, StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.ToLowerInvariant())   // normaliza para minúsculas
            .Distinct()                           // remove duplicatas
            .Where(p => p.Length > 0)
            .ToArray();
    }

    // -------------------------------------------------------
    // BUSCA LINEAR
    // Percorre o array do início ao fim comparando cada elemento.
    // Complexidade: O(n) — no pior caso percorre todo o array.
    // -------------------------------------------------------
    static bool BuscaLinear(string[] array, string alvo)
    {
        foreach (string item in array)
        {
            // Comparação sem diferenciar maiúsculas/minúsculas
            if (string.Equals(item, alvo, StringComparison.OrdinalIgnoreCase))
                return true; // encontrou — encerra imediatamente
        }
        return false; // percorreu tudo e não encontrou
    }

    // -------------------------------------------------------
    // BUSCA BINÁRIA
    // Requer array ORDENADO. A cada passo descarta metade do array.
    // Complexidade: O(log n) — muito mais eficiente para arrays grandes.
    // -------------------------------------------------------
    static bool BuscaBinaria(string[] arrayOrdenado, string alvo)
    {
        int esquerda = 0;
        int direita = arrayOrdenado.Length - 1;

        while (esquerda <= direita)
        {
            int meio = esquerda + (direita - esquerda) / 2; // evita overflow

            int comparacao = string.Compare(
                arrayOrdenado[meio], alvo,
                StringComparison.OrdinalIgnoreCase);

            if (comparacao == 0)
                return true;           // achou exatamente no meio

            if (comparacao < 0)
                esquerda = meio + 1;   // alvo está na metade direita
            else
                direita = meio - 1;    // alvo está na metade esquerda
        }

        return false; // não encontrado
    }
}
