using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace PilasSem5
{
    public class Program
    {
        static void Main(string[] args)
        {
            
            Pila p = new Pila();
            

            p.Apilar('a');
            p.Apilar('b');
            p.Apilar('c');
            p.Apilar('d');
            p.Mostrar();


            p.Desapilar();
            p.Mostrar();
            

            

        }
    }
}
          