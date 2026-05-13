using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Crud
    {
        public Nodo InsertarArbol(Nodo arbol,int valor)
        {
            if(arbol== null)
            {
                Nodo nuevo=new Nodo();
                nuevo.dato=valor;
                nuevo.izquierda=null;
                nuevo.derecha=null;
                arbol=nuevo;
            }
            else  if(valor < arbol.dato)
            {
                arbol.izquierda=InsertarArbol(arbol.izquierda,valor);
            }
            else if(valor > arbol.dato)
            {
                arbol.derecha=InsertarArbol(arbol.derecha,valor);
            }
            return arbol;
        }
        public void MostrarArbol(Nodo arbol,int nro)
        {
            if(arbol==null)return;
            
                MostrarArbol(arbol.derecha,nro+1);
                
            
            for(int i = 0; i < nro; i++)
            {
                Console.Write("  ");
            }
            Console.WriteLine(arbol.dato);
            MostrarArbol(arbol.izquierda, nro + 1);
        }
        public void PreOrden(Nodo arbol)
        {
            if (arbol != null)
            {
                Console.Write(arbol.dato);
                PreOrden(arbol.izquierda);
                PreOrden(arbol.derecha);
            }
        }
        public void InOrden(Nodo arbol)
        {
            if (arbol != null)
            {
                InOrden(arbol.izquierda);
                Console.Write(arbol.dato);
                InOrden(arbol.derecha);
            }
        }
        public void PostOrden(Nodo arbol)
        {
            if (arbol != null)
            {
                PostOrden(arbol.izquierda);
                PostOrden(arbol.derecha);
                Console.Write(arbol.dato);
            }
        }
    }
}
