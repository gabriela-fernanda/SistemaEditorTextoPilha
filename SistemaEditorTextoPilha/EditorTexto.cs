using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEditorTextoPilha
{
    public class EditorTexto
    {
        public Pilha Historico { get; set; }

        public EditorTexto()
        {
            Historico = new Pilha();
        }


        public void Digitar(Texto texto)
        {
            Historico.Empilhar(texto);
        }

        public void Desfazer()
        {
            if (Historico.EstaVazia())
            {
                Console.WriteLine("Esta vazio");
            }
            else
            {
                Texto textoRemovido = Historico.Desempilhar();
                Console.WriteLine(textoRemovido.ToString());
            }
        }

        public void MostrarHistorico()
        {
            Historico.ExibirPilha();
        }
    }
}
