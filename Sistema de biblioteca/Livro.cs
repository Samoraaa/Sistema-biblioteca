namespace Sistema_de_biblioteca;

public class Livro
{
    public int isbn { get; private set;}
    public string titulo { get; private set;}
    public string autor { get; private set;}
    
    public bool disponivel { get; set; }
    
    public Livro(string tituloLivro, string autorLivro, int isbnLivro, bool livroDisponivel)
    {
        isbn = isbnLivro;
        titulo = tituloLivro;
        autor = autorLivro;
        disponivel = livroDisponivel;
    }
    
}