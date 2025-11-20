using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalculadoraSimplesAPI.Models
{
    public class Calculadora
{
    public double valor1 { get; set; }
    public double valor2 { get; set; }
    public double Resultado { get; set; }

    public Calculadora()
    {

    }

    public Calculadora(double valor1, double valor2)
    {
        this.valor1 = valor1;
        this.valor2 = valor2;
    }

    public void somar()
    {
        Resultado = valor1 + valor2;
    }
    public void subtrair()
    {
        Resultado = valor1 - valor2;
    }
    public void multiplicar()
    {
        Resultado = valor1 * valor2;
    }
    public void dividir()
    {
        Resultado = valor1 / valor2;
    }
}
}