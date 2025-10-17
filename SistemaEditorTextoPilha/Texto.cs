using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEditorTextoPilha
{
    public class Texto
    {
        public string TextoDigitado { get; set; }

        public Texto Proximo {  get; set; } 

        public Texto(string textoDigitado)
        {
            TextoDigitado = textoDigitado;
            this.Proximo = null;
            
        }

        public override string ToString()
        {
            return $"Texto Digitado: {this.TextoDigitado}";
        }
    }
}
