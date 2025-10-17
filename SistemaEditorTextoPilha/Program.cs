using SistemaEditorTextoPilha;

EditorTexto editor = new EditorTexto();

int opcao;

do
{
    Console.WriteLine("\nEscolha uma opção: \n1 - Digitar novo texto \n2 - Desfazer ultima ação \n3 - Mostrar historico \n4 - Sair");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            
            Console.WriteLine("Digite o texto que deseja: ");
            string texto = Console.ReadLine();
            Texto textoDigitado = new Texto(texto);
            editor.Digitar(textoDigitado);
            break;
        case 2:
            editor.Desfazer();
            break;
        case 3:
            editor.MostrarHistorico();
            break;
        case 4:
            Console.WriteLine("Tchau tchau");
            break;
        default:
            Console.WriteLine("Opção invalida");
            break;
    }

} while (opcao != 4);