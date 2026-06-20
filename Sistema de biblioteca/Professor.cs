namespace Sistema_de_biblioteca;

public class Professor: Usuario
{
    public Professor(string nome, int id) : base(nome, id) { }
    
    public override int LimiteEmprestimo()
    {
        return 10;
    }
}