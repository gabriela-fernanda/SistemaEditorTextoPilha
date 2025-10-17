using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEditorTextoPilha
{
    public class Pilha
    {
        public Texto Topo { get; set; }
        public int Contador = 0;

        public Pilha()
        {
            Topo = null;
        }

        public bool EstaVazia()
        {
            if(this.Topo == null)
                return true;
            else
                return false;
            
        }

        public bool EstaCheia()
        {
            if(Contador == 10)
                return true;
            else
                return false;
        }

        public void Empilhar(Texto item)
        {
            if (EstaCheia())
            {
                Console.WriteLine("\nA pilha esta cheia");
            }
            else if (EstaVazia())
            {
                this.Topo = item;
                Contador++;
            }
            else
            {
                item.Proximo = this.Topo;
                this.Topo = item;
                Contador++;
            }
            }
        

        public Texto Desempilhar()
        {
            if(EstaVazia())
            {
                return null;
            }
            else
            {
                Texto aux = this.Topo;
                this.Topo = this.Topo.Proximo;
                return aux;
            }
        }

        public Texto TopoPilha()
        {
            if (EstaVazia())
            {
                return null;
            }
            else
            {
                return this.Topo;
            }
        }

        public void ExibirPilha()
        {
            if (EstaVazia())
            {
                Console.WriteLine("\nA pilha esta vazia");
            }
            else
            {
                Texto aux = this.Topo;
                while(aux != null)
                {
                    Console.WriteLine();
                    Console.WriteLine("\nTexto digitado = " + aux.TextoDigitado);
                    aux = aux.Proximo;
                }
            }
        }


    }
}
