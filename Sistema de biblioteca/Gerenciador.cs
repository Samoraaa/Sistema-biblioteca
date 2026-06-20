namespace Sistema_de_biblioteca;

public class Gerenciador
{
    private List<Usuario> usuarios = new List<Usuario>(0);
    private List<Livro> livros = new List<Livro>(0);

    public void AdicionarUsuario()
    {
        Console.WriteLine("Informe o nome do usuario a ser cadastrado");
        string usuarioInformado = Console.ReadLine();
        Console.WriteLine("Informe o id do usuario a ser cadastrado");
        int idInformado = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Qual opcao de usuario para cadastrar\n1 - Professor\n2 - Aluno\n3 - Usuario");
        OpcaoUsuario opcaoUsuario = (OpcaoUsuario)Convert.ToInt32(Console.ReadLine());
        switch (opcaoUsuario)
        {
            case OpcaoUsuario.Professor:
                Professor professorAdicionado = new Professor(usuarioInformado, idInformado);
                usuarios.Add(professorAdicionado);
                Console.WriteLine($"Usuario -Professor: {usuarioInformado} Id: {idInformado}- adicionado com sucesso");
                break;
            case OpcaoUsuario.Aluno:
                Aluno alunoAdicionado = new Aluno(usuarioInformado, idInformado);
                usuarios.Add(alunoAdicionado);
                Console.WriteLine($"Usuario -Aluno: {usuarioInformado} Id: {idInformado}- adicionado com sucesso");
                break;
            case OpcaoUsuario.Usuario:
                Usuario usuarioAdicionado = new Usuario(usuarioInformado, idInformado);
                usuarios.Add(usuarioAdicionado);
                Console.WriteLine($"Usuario: {usuarioInformado} - Id: {idInformado}, adicionado com sucesso");
                break;
        }
    }

    public void AdicionarLivro()
    {
        try
        {
            Console.WriteLine("Informe o titulo do livro a ser cadastrado");
            string tituloInformado = Console.ReadLine();
            Console.WriteLine("Informe o autor do livro a ser cadastrado");
            string autorInformado = Console.ReadLine();
            Console.WriteLine("Informe o isbn do livro a ser cadastrado");
            int isbnInformado = Convert.ToInt32(Console.ReadLine());
            Livro livroAdicionado = new Livro(tituloInformado, autorInformado, isbnInformado, true);
            livros.Add(livroAdicionado);
            Console.WriteLine($"Livro: {tituloInformado} - autor: {autorInformado} - ISBN: {isbnInformado}, adicionado com sucesso");
        }
        catch(NotSupportedException ex)
        {
            Console.WriteLine("escreva um id com numeros");
        }

    }

    public void ListarLivrosEUsuarios()
    {
        Console.WriteLine("-----Livros-----");
        foreach (Livro listandoLivros in livros)
        {
            Console.WriteLine($"Livro: {listandoLivros.titulo} - autor: {listandoLivros.autor} - isbn: {listandoLivros.isbn} - disponivel: {listandoLivros.disponivel} ");
        }
        Console.WriteLine("-----Usuarios-----");
        foreach (Usuario listandoUsuario in usuarios)
        {
            Console.WriteLine($"Usuario: {listandoUsuario.nomeUsuario} - Id: {listandoUsuario.idUsuario} - livros carregados: {listandoUsuario.livrosEmprestado.Count}");
        }
    }

    public void EmprestarLivro()
    {
        Console.WriteLine("Qual usuario pegara o livro emprestado?");
        string usuarioInformado = Console.ReadLine();
        Usuario usuarioProcurado = usuarios.Find(x => x.nomeUsuario == usuarioInformado);
        if (usuarioProcurado != null && usuarioProcurado.livrosEmprestado.Count < usuarioProcurado.LimiteEmprestimo() && usuarios.Count > 0)
        {
            Console.WriteLine("Informe o livro a ser emprestado");
            string tituloInformado = Console.ReadLine();
            Livro livroEmprestado = livros.Find(procurandoLivro => procurandoLivro.titulo == tituloInformado );
            if (livroEmprestado != null && livroEmprestado.disponivel == true)
            {
                usuarioProcurado.livrosEmprestado.Add(livroEmprestado);
                livroEmprestado.disponivel = false;
            }
            else if(livroEmprestado == null)
            {
                throw new Exception("Livro nao encontrado");
            }
            else if(livros.Count <= 0)
            {
                throw new Exception("nao tem livros cadastrados");
            }
        }
        else if(usuarioProcurado == null)
        {
            throw new Exception("Usuario nao encontrado");
        }
        else if (usuarios.Count <= 0)
        {
            throw new Exception("nao tem usuarios cadastrados");
        }
        else if (usuarioProcurado.livrosEmprestado.Count > usuarioProcurado.LimiteEmprestimo())
        {
            throw new Exception("Este usuario ja bateu limite de emprestimos");
        }
    }
    
    public void  DevolverLivro()
    {
        Console.WriteLine("Qual usuario esta com o livro?");
        string usuarioInformado = Console.ReadLine();
        Usuario usuarioProcurado = usuarios.Find(x => x.nomeUsuario == usuarioInformado);
        if (usuarioProcurado != null && usuarios.Count > 0)
        {
            Console.WriteLine("Informe o livro a ser devolvido");
            string tituloInformado = Console.ReadLine();
            Livro livroDevolvido = livros.Find(procurandoLivro => procurandoLivro.titulo == tituloInformado );
            if (livroDevolvido != null && livroDevolvido.disponivel == false && livros.Count > 0)
            {
                usuarioProcurado.livrosEmprestado.Remove(livroDevolvido);
                livroDevolvido.disponivel = true;
            }
            else if(livroDevolvido == null)
            {
                throw new Exception("Livro nao encontrado");
            }
            else if(livros.Count <= 0)
            {
                throw new Exception("nao tem livros cadastrados");
            }
        }
        else if(usuarioProcurado == null)
        {
            throw new Exception("Usuario nao encontrado");
        }
        else if (usuarios.Count <= 0)
        {
            throw new Exception("nao tem usuarios cadastrados");
        }
    }
}
enum OpcaoUsuario{Professor = 1, Aluno, Usuario}