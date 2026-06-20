namespace Sistema_de_biblioteca;

public class Usuario
{
    public string nomeUsuario {get; private set;}
    public int idUsuario {get; private set;}
    public List<Livro> livrosEmprestado{get; set;} = new List<Livro>(0);

    public Usuario(string nome, int id)
    {
        int quantidadePalavras = nome.Trim().Split(" ").Length;
        if (quantidadePalavras < 2)
        {
            throw new("O contato deve ter nome e sobrenome");
        }
        nomeUsuario = nome;
        idUsuario = id;
    }

    public virtual int LimiteEmprestimo()
    {
        return 1;
    }
}
       
    