using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Notaciones_Infija
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa Ecuacion Infija : ");
            string infija = Console.ReadLine();
            Console.WriteLine("Prefija : " + Prefija(infija));
        }
        static int Precedencia(char c)
        {
            if (c == '+' || c == '-') { return 1; }
            if (c == '*' || c == '/') { return 1; }
            return 0;
        }
        static string Prefija(string infija)
        {
            Pila p_operadores = new Pila();
            ListaSalida salida = new ListaSalida();
            for(int i = infija.Length-1; i>=0; i--)
            {
                char c = infija[i];
                if(char.IsLetterOrDigit(c))
                {
                    salida.AgregarSalida(c);
                }
                else if(c == ')')
                {
                    p_operadores.Apilar(c);
                }
                else if (c == '(') 
                {
                    while(p_operadores.EstaVacia() && p_operadores.Peek() != ')')
                    {
                        salida.AgregarSalida(p_operadores.Desapilar());
                    }
                    if(p_operadores.EstaVacia())
                    {
                        p_operadores.Desapilar();
                    }
                }
                else
                {
                    while(!p_operadores.EstaVacia() && Precedencia(c) < Precedencia(p_operadores.Peek()))
                    {
                        salida.AgregarSalida(p_operadores.Desapilar());
                    }
                    p_operadores.Apilar(c);
                }
            }
            while(!p_operadores.EstaVacia())
            {
                salida.AgregarSalida(p_operadores.Desapilar());
            }
            string resultado = salida.Imprimir();
            char[] arreglo = resultado.ToCharArray();
            Array.Reverse(arreglo);
            string final = new string(arreglo);
            return final;
            
        }
    }
}
