using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraTI23T
{
     class ModelCalculadora
    {
        //1° Variáveis= GLOBALMENTE = Código inteiro enxerga elas
        private double num1;//Encapsular a variável
        private double num2;
        private double resultado;
        
        //Método que instancia as variáveis = dá valor iniciais
        //2° Método construtor
        public ModelCalculadora()
        {
            this.num1 = 0;
            this.num2 = 0;
            this.resultado = 0;
        }//Fim do construtor

        public ModelCalculadora(double num1, double num2)
        {
            this.num1 = num1;
            this.num2 = num2;
        }//Fim do construtor com parâmetros



        //Método GET e SET
        public double getNum1() 
        {
            return this.num1;
        }//Fim do método get

        public double getNum2()
        {
            return this.num2;
        }//Fim do get

        public double getResultado()
        {
            return this.resultado;
        }//Fim do get



        //Métodos set - Modificadores
        public void setNum1(double num1) 
        { 
            this.num1 = num1;  
        }//Fim do set

        public void setNum2(double num2) 
        { 
            this.num2 = num2; 
        }//Fim do set

        public void setResultado(double resultado)
        {
            this.resultado = resultado;
        }//Fim do set



        //Operações aritméticas
        public double somar()
        {
            this.setResultado(this.getNum1() + this.getNum2());//Alterando o resultado
            return this.getResultado();//Mostra o resultado
        }//Fim do método



        public double subtrair()
        {
            this.setResultado(this.getNum1() - this.getNum2());
            return this.getResultado();
        }//Fim do subtrair



        public double multiplicar()
        {
            this.setResultado(this.getNum1() * this.getNum2());
            return this.getResultado();
        }//Fim do multiplicar



        public double dividir()
        {
            if (this.getNum2() == 0)
            {
                return -1;//Flage = Porque ele vai indicar que não da para dividir por zero
            }
            else
            {
                this.setResultado(this.getNum1() / this.getNum2());
                return this.getResultado();
            }
        }//Fim do dividir



    }//Fim da classe model
}//Fim do projetoCalculadoraTI23T
