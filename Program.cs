using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraTI23T
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Informe o primeiro número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());//Peguei o primeiro número

            Console.WriteLine("Informe o segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());//Peguei o segundo número
            //Passando os dois números para a classe de controle
            ControlCalculadora controle = new ControlCalculadora(num1, num2);

            controle.realizarOperação();//Executar ações
            Console.ReadLine();//Manter o prompt aberto

        }//Fim do método main
    }//Fim da classe program
}//Fim do projeto CalculadoraTI23T 
