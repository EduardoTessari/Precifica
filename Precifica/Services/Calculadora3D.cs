using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization; // Precisamos disso para o truque da vírgula!

namespace Precifica.Services
{
    public class Calculadora3D
    {
        public decimal CalcularFormulaDinamica(string formulaTemplate, Dictionary<string, decimal> variaveis)
        {
            // Criamos uma cópia da fórmula para trabalhar
            string formulaProcessada = formulaTemplate;

            foreach (var variavel in variaveis)
            {
                // CORREÇÃO 1 (Bug do Fantasma): Strings no C# são imutáveis. 
                // Se a gente não colocar "formulaProcessada =" antes do Replace, ele faz a troca e joga fora.

                // CORREÇÃO 2 (Bug da Localização): O InvariantCulture força o C# a transformar 
                // o decimal 0.15 em "0.15" (com ponto, formato americano) em vez de "0,15" (com vírgula),
                // impedindo que o motor matemático tenha um derrame ao ler a conta.

                formulaProcessada = formulaProcessada.Replace(
                    variavel.Key,
                    variavel.Value.ToString(CultureInfo.InvariantCulture)
                );
            }

            // O DataTable.Compute lê a string final (ex: "(100 * 0.15) + 10") e resolve a matemática
            DataTable tabela = new DataTable();
            var resultadoRaw = tabela.Compute(formulaProcessada, "");

            return Convert.ToDecimal(resultadoRaw);
        }
    }
}