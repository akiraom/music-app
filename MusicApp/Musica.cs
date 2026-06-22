class Musica
{
    public string Nome {  get; set; }
    public string Artista { get; set; }
    public string Tom {  get; set; }
    public string Genero { get; set; }
    public int NumPaginas { get; set; }


    public void ExibirFichaPartitura(Musica musica)
    {
        Console.WriteLine($"Nome: {musica.Nome}");
        Console.WriteLine($"Artista: {musica.Artista}");
        Console.WriteLine($"Tom: {musica.Tom}");
        Console.WriteLine($"Gênero {musica.Genero}");
        Console.WriteLine($"Número de páginas {musica.NumPaginas}");
    }


}
class Lista
{
    private List<Musica> partituras = new List<Musica>();
    public void AdicionarMusica(Musica musica)
    {
        partituras.Add(musica);
    }
    public void ListarMusicas()
    {
        foreach (var musica in partituras)
        {
            Console.WriteLine($"Nome: {musica.Nome}\nArtista: {musica.Artista}\nGênero: {musica.Genero}\nTom: {musica.Tom}\nNum. Páginas {musica.NumPaginas}");
            Console.WriteLine("========================================================================================================================");
        }
    }
    public void FiltrarNome(string nome)
    {
        int n = 0;
        foreach(var musica in partituras)
        {
            if (musica.Nome.Equals(nome))
            {
                Console.WriteLine($"Nome: {musica.Nome}\nArtista: {musica.Artista}\nGênero: {musica.Genero}\nTom: {musica.Tom}\nNum. Páginas {musica.NumPaginas}");
                Console.WriteLine("========================================================================================================================");
                n++;
            }
        }
        if (n == 0)
        {
            Console.WriteLine("Não foi possível encontrar nenhuma música com esse nome, por favor verifique a escrita e tente novamente mais tarde.");
        }
    }
    public void FiltrarArtista(string artista)
    {
        int n = 0;
        foreach (var musica in partituras)
        {
            if (musica.Artista.Equals(artista))
            {
                Console.WriteLine($"Nome: {musica.Nome}\nArtista: {musica.Artista}\nGênero: {musica.Genero}\nTom: {musica.Tom}\nNum. Páginas {musica.NumPaginas}");
                Console.WriteLine("========================================================================================================================");
                n++;
            }
        }
        if (n == 0)
        {
            Console.WriteLine("Não foi possível encontrar nenhum artista com esse nome, por favor verifique a escrita e tente novamente mais tarde.");
        }
    }
    public void FiltrarGenero(string genero)
    {
        int n = 0;
        foreach (var musica in partituras)
        {
            if (musica.Genero.Equals(genero))
            {
                Console.WriteLine($"Nome: {musica.Nome}\nArtista: {musica.Artista}\nGênero: {musica.Genero}\nTom: {musica.Tom}\nNum. Páginas {musica.NumPaginas}");
                Console.WriteLine("========================================================================================================================");
                n++;
            }
        }
        if (n == 0)
        {
            Console.WriteLine("Não foi possível encontrar nenhuma música deste gênero, por favor verifique a escrita e tente novamente mais tarde.");
        }
    }
}