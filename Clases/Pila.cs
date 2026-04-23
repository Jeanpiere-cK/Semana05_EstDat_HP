using System;

namespace Clases
{
    public class Pila
    {
        public Nodo cima = null;

        public void Apilar(char c)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = c;

            if(cima == null)
            {
                cima = nuevo;

            }
            else
            {
                nuevo.siguiente = cima;
                cima = nuevo;
            }

        }
        public void Mostrar()
        {
            Nodo temp = cima;
            while(temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.siguiente;
            }
        }
        public char Peek()
        {
            return cima.dato;
        }
        public char Desapilar()
        {
            if(cima == null)
            {
                Console.WriteLine("Lista Vacía");
            }

            char elemento = cima.dato;
            cima = cima.siguiente;
            return elemento;
        }

        public string DesapilarTodo()
        {
            string resultado = "";
            while(cima != null)
            {
                resultado = resultado + cima.dato;
                cima = cima.siguiente;
            }
            return resultado;
        }
        public bool EstaVacia()
        {
            return cima == null;
        }
    }
}
