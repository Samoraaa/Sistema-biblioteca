namespace Sistema_de_biblioteca;

public class Aluno: Usuario
{
    public Aluno(string nome, int id) : base(nome, id) { }
    
    public override int LimiteEmprestimo()
    {
        return 3;
    }
}