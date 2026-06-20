using System.Linq.Expressions;
using Sistema_de_biblioteca;

public class Program
{
    private static bool sistema = true;
    public static void Main()
    {
        Gerenciador gerenciador = new Gerenciador();
        while (sistema)
        {
            try
            {
                Console.WriteLine("Selecione uma opcao:\n1 - cadastrar livro\n2 - cadastrar usuario\n3 - listar livros\n4 - emprestar livro\n5 - devolver livro\n6 - sair");
                Opcao opcaoSelecionada = (Opcao)Convert.ToInt32(Console.ReadLine());
                switch (opcaoSelecionada)
                {
                    case Opcao.CadLivro:

                        gerenciador.AdicionarLivro();
                        break;
                    case Opcao.CadUsuario:
                        gerenciador.AdicionarUsuario();
                        break;
                    case Opcao.List:
                        gerenciador.ListarLivrosEUsuarios();
                        break;
                    case Opcao.Emprestar:
                        gerenciador.EmprestarLivro();
                        break;
                    case Opcao.Devolver:
                        gerenciador.DevolverLivro();
                        break;
                    case Opcao.Sair:
                        Console.WriteLine("sistema finalizado!");
                        sistema = false;
                        break;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}

enum Opcao {CadLivro = 1, CadUsuario, List, Emprestar, Devolver, Sair}