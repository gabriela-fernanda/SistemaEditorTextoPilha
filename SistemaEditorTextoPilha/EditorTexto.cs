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


        public void Digitar(string texto)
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
                string textoRemovido = Historico.Desempilhar();
                Console.WriteLine($"O '{textoRemovido}' foi desfeito.");
            }
        }

        public void MostrarHistorico()
        {
            Historico.ExibirPilha();
        }
    }
}
