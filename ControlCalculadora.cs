using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraTI23T
{
     class ControlCalculadora
    {
        //Variáveis Globais
        ModelCalculadora model;//Começandoa conectar a control e a model

        //Construtor vazio da classe ModelCalculadora
        public ControlCalculadora()
        {
            this.model = new ModelCalculadora();//Efetivando a ligação com a Model
        }//Fim do construtor vazio

        public ControlCalculadora(double num1, double num2)
        {
            this.model = new ModelCalculadora(num1, num2);
        }//Fim do construtor com parâmetros



        //Método Menu
        public String mostrarMenu()
        {
            return "----------MENU----------\n\n" +
                "Escolha uma das opções abaixo: \n" +
                "0.Sair\n" +
                "1. Somar\n" +
                "2. Subtrair\n" +
                "3. Multiplicar\n" +
                "4. Dividir\n";
        }//Fim do método



        public void realizarOperação()
        {
            Console.WriteLine(this.mostrarMenu());//Chamar o menu
            int opcao = Convert.ToInt32(Console.ReadLine());//Leia
            switch(opcao)
            {
                case 0:
                    Console.WriteLine("ByeBye"); 
                    break;
                case 1:
                    Console.WriteLine("A soma é: " + this.model.somar());
                    break;
                case 2:
                    Console.WriteLine("A subtração é: " + this.model.subtrair());
                    break;
                case 3:
                    Console.WriteLine("A multiplicação é: " + this.model.multiplicar());
                    break;
                case 4:
                    if (this.model.dividir() == -1)
                    {
                        Console.WriteLine("Impossível dividir por zero!");
                    }
                    else
                    {
                        Console.WriteLine("A divisão é: " + this.model.dividir());
                    }
                    break;
                default:
                    Console.WriteLine("Informe um valor entre 0 e 4");
                    break;
            }//Fim do escolha
        }//Fim do método





    }//Fim da classe
}//Fim do projeto CalculadoraTI23T
