# Sistema de Biblioteca

Console app em C# para gerenciamento de livros e usuários de uma biblioteca, com controle de empréstimos e devoluções.

Projeto desenvolvido como exercício prático de **fundamentos de C#** e **orientação a objetos** (herança, polimorfismo, encapsulamento).

## Funcionalidades

- Cadastro de livros (título, autor, ISBN)
- Cadastro de usuários, com dois tipos: **Aluno** e **Professor**
- Listagem de livros e usuários cadastrados
- Empréstimo de livros, respeitando o limite de cada tipo de usuário
- Devolução de livros

## Regras de negócio

- Cada usuário tem um **limite de livros emprestados simultaneamente**, definido por polimorfismo:
  - `Usuario` (padrão): 1 livro
  - `Aluno`: 3 livros
  - `Professor`: 10 livros
- Um livro só pode ser emprestado se estiver disponível
- Um usuário não pode pegar livros emprestados além do seu limite
- Nome de usuário deve conter nome e sobrenome

## Estrutura do projeto

| Arquivo | Responsabilidade |
|---|---|
| `Program.cs` | Menu principal e loop do sistema |
| `Gerenciador.cs` | Lógica de negócio: cadastro, empréstimo e devolução |
| `Usuario.cs` | Classe base dos usuários |
| `Aluno.cs` | Usuário do tipo aluno (herda de `Usuario`) |
| `Professor.cs` | Usuário do tipo professor (herda de `Usuario`) |
| `Livro.cs` | Modelo de livro |

## Conceitos de POO aplicados

- **Herança**: `Aluno` e `Professor` herdam de `Usuario`
- **Polimorfismo**: método `LimiteEmprestimo()` é `virtual` na classe base e `override` em cada subclasse — o `Gerenciador` chama o método sem precisar saber qual tipo de usuário está por trás
- **Encapsulamento**: propriedades com `get` público e `set` privado, validação de dados feita dentro do construtor

## Como executar

```bash
dotnet run
```

## Menu

```
1 - Cadastrar livro
2 - Cadastrar usuário
3 - Listar livros e usuários
4 - Emprestar livro
5 - Devolver livro
6 - Sair
```

## Possíveis melhorias futuras

- Persistência em banco de dados (Entity Framework)
- Histórico de empréstimos com datas
- Controle de multa por atraso (`Aluno` paga, `Professor` não)
- Testes unitários para as regras de negócio
