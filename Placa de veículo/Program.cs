using System;
using System.Diagnostics.Metrics;
using System.Text.RegularExpressions;

namespace PlacaDeVeiculo;

class Program
{
    static void Main() 
    {

        Console.WriteLine("Por favor, insira o número da placa do veículo conforme o padrão brasileiro válido até o ano de 2018 (AAA1234) para ser realizada a validação. \n");
        Console.Write("Digite aqui: ");
        string numeroDaPlaca = Console.ReadLine();
        
        if(numeroDaPlaca.Length == 7)
        { 
            string tresPrimeiros = numeroDaPlaca[0..3];
            string quatroUltimos = numeroDaPlaca[3..7];

            if (tresPrimeiros.Contains(" ") && tresPrimeiros.Contains(" "))
            {

                Console.WriteLine("\nPlaca inválida! A placa do veículo deve conter 7 caracteres!");

            }
            
            if (!Regex.IsMatch(numeroDaPlaca, @"^[a-zA-Z]{3}[0-9]{4}$"))
            {
                Console.WriteLine("\nPlaca inválida! Use o padrão AAA1234.");
            }

            if (!Regex.IsMatch(tresPrimeiros, "[a-zA-Z]"))    
            {
                
                Console.WriteLine("\nPlaca inválida! Os três primeiros caracteres devem ser letras!");
            }

            if (!Regex.IsMatch(quatroUltimos, "[0-9]"))
            {
                
                Console.WriteLine("\nPlaca inválida! Os quatro últimos caracteres devem ser números!");
            }

            

            if (Regex.IsMatch(numeroDaPlaca, @"^[a-zA-Z]{3}[0-9]{4}$")) 
            {
                string textoMaiusculo = tresPrimeiros.ToUpper();
                Console.WriteLine($"\nA placa: {textoMaiusculo}-{quatroUltimos} é válida!");
            }

        }
        else if(numeroDaPlaca.Length > 7 || numeroDaPlaca.Length < 7) 
        {

            Console.WriteLine("\nPlaca inválida! A placa do veículo deve conter 7 caracteres!");          
        }




    }
}

