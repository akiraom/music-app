
using System.Diagnostics;
Lista partitura = new Lista();
void Menu()
{
    Console.Clear();
    Console.WriteLine("Bem vindos ao My Music Play");
    Console.WriteLine("1. Adicionar Partitura\n2. Listar Partituras");
    Console.Write("Selecione para onde deseja navegar: ");
    int escolha = int.Parse(Console.ReadLine()!);
    switch (escolha)
    {
        case 1:
            AdicionarPartitura();
            break;
        case 2:
            ListarPartituras();
            break;
        default:
            Console.Clear();
            Console.WriteLine("Opção inválida, por favor tente novamente");
            Menu();
            break;

    }
}
void AdicionarPartitura()
{
    Console.Clear();
    Console.WriteLine("Adicionar Partituras: ");
    Musica musica = new Musica();
    Console.Write("Digite o nome da música: ");
    musica.Nome = Console.ReadLine()!;
    Console.Write("Digite o nome do aritsta: ");
    musica.Artista = Console.ReadLine()!;
    Console.Write("Digite o tom da Música: ");
    musica.Tom = Console.ReadLine()!;
    Console.Write("Digite o gênero da música: ");
    musica.Genero = Console.ReadLine()!;
    Console.Write("Digite o número de páginas da partitura: ");
    musica.NumPaginas = int.Parse(Console.ReadLine()!);
    partitura.AdicionarMusica(musica);
    Console.WriteLine($"Música {musica.Nome} adicionada com sucesso!");
    Console.Write("Deseja adicionar mais uma música? (S/N)");
    char confirmar = char.Parse(Console.ReadLine().ToUpper());
    if (confirmar == 'S')
    {
        Console.Clear();
        AdicionarPartitura();
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Voltando ao menu");
        Menu();
    }
}
void ListarPartituras()
{
    Console.Clear();
    Console.WriteLine("Listar Partituras");
    Console.WriteLine("1. Listar todas as partituras.\n2. Filtrar partituras");
    Console.Write("Selecione sua opção: ");
    int escolha = int.Parse(Console.ReadLine()!);
    switch (escolha)
    {
        case 1:
            Console.Clear();
            partitura.ListarMusicas();
            Console.Write("Digite qualquer tecla para voltar ao menu: ");
            Console.ReadKey();
            Menu();
            break;
        case 2:
            Console.Clear();
            Console.WriteLine("1. Nome\n2. Artista\n3. Gênero");
            Console.Write("Selecione seu filtro");
            escolha = int.Parse(Console.ReadLine()!);
            switch (escolha)
            {
                case 1:
                    Console.Clear();
                    FiltrarNomes();
                    break;
                case 2:
                    Console.Clear();
                    FiltrarArtista();
                    break;
                case 3:
                    Console.Clear();
                    FiltrarGenero();
                    break;
                default:
                    break;
            }
            break;
        default:
            Console.WriteLine("Opção inválida");
            ListarPartituras();
            break;
    }
}
void FiltrarNomes()
{
        Console.Clear();
        Console.Write("Digite o nome da música que deseja buscar: ");
        string nome = Console.ReadLine()!;
        partitura.FiltrarNome(nome);
        Console.Write("Aperte qualquer tecla para  voltar ao menu: ");
        Console.ReadKey();
        Menu();
}
void FiltrarArtista()
{
    Console.Clear();
    Console.Write("Digite o nome do artista que deseja buscar: ");
    string artista = Console.ReadLine()!;
    partitura.FiltrarArtista(artista);
    Console.Write("Aperte qualquer tecla para  voltar ao menu: ");
    Console.ReadKey();
    Menu();
}
void FiltrarGenero()
{
    Console.Clear();
    Console.Write("Digite o gênero que deseja buscar: ");
    string genero = Console.ReadLine()!;
    partitura.FiltrarGenero(genero);
    Console.Write("Aperte qualquer tecla para  voltar ao menu: ");
    Console.ReadKey();
    Menu();
}
Menu();