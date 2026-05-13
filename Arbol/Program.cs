using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Arbol
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Crud c=new Crud();
            Nodo arbol = null;
            int num;
            for(int i = 0; i < 15; i++)
            {
                Console.WriteLine($"insertar valor");
                num=int.Parse(Console.ReadLine());
                arbol=c.InsertarArbol(arbol,num);
            }
            Console.WriteLine("-------------");
            Console.WriteLine("arbol impreso");
            Nodo temp=arbol;
            c.MostrarArbol(temp,4);
            Console.WriteLine("Recorrido del arbol");
            Console.WriteLine(" ");
            Console.WriteLine("Pre orden");
            c.PreOrden(arbol);
            Console.WriteLine(" ");
            Console.WriteLine("In orden");
            c.InOrden(arbol);
            Console.WriteLine(" ");
            Console.WriteLine("Post orden");
            c.PostOrden(arbol);
        }
    }
}
