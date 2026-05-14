using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARBOL_BINARIO
{
    internal class Arbol
    {
        public Nodo insertar(Nodo actual,int num)
        {
            Nodo nuevo = new Nodo(num);

            if (actual == null) {
                return nuevo;
            }
            else if ((actual.izquierda != null || actual.derecha == null)&&(actual.izquierda==null || actual.derecha != null))
            {
                MessageBox.Show("Nodo Ocupado");
            }
            else if(actual.izquierda == null)
            {
                actual.izquierda = nuevo;
            }
            else actual.derecha = nuevo;
            return actual;
        }
        public void mostrar(Nodo actual, TreeView t, TreeNode rama)
        {
            //mostrar raiz
            TreeNode raiz = new TreeNode(actual.numero.ToString());
            raiz.Tag = actual; //Almacena referencia de memoria
            //mostrar rama
            if(rama == null)
                t.Nodes.Add(raiz);
            //mostrar hoja
            else rama.Nodes.Add(raiz);
            if (actual.izquierda != null)
                mostrar(actual.izquierda,t,raiz);
            if (actual.derecha != null)
                mostrar(actual.derecha, t, raiz);
        }
        public int Altura(Nodo actual)
        {
            if(actual == null) return 0;
            else
            {
                int AIzquierda = Altura(actual.izquierda);
                int ADerecha = Altura(actual.derecha);

                return Math.Max(AIzquierda,ADerecha) + 1;
            }
        }
    }
}
