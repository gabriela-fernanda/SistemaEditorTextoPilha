using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEditorTextoPilha
{
    public class Pilha
    {
        public string[] TextoDigitado = new string[10];
        public int Topo = -1;

        public bool EstaVazia()
        {
            if(Topo == -1)
                return true;
            else
                return false;
            
        }

        public bool EstaCheia()
        {
            if(Topo == TextoDigitado.Length -1)
                return true;
            else
                return false;
        }

        public void Empilhar(string item)
        {
            if (EstaCheia())
            {
                Console.WriteLine("A pilha esta cheia");
            }
            else
            {
                Topo++;
                TextoDigitado[Topo] = item;
            }
        }

        public string Desempilhar()
        {
            if(EstaVazia())
            {
                return "A pilha esta vazia";
            }
            else
            {
                string aux = TextoDigitado[Topo];
                Topo--;
                return aux;
            }
        }

        public string TopoPilha()
        {
            if (EstaVazia())
            {
                return null;
            }
            else
            {
                return TextoDigitado[Topo];
            }
        }

        public void ExibirPilha()
        {
            if (EstaVazia())
            {
                Console.WriteLine("A pilha esta vazia");
            }
            else
            {
                for(int i = Topo; i >= 0; i--)
                {
                    Console.WriteLine(TextoDigitado[i]);
                }
            }
        }


    }
}
