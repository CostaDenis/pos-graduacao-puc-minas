namespace LivrosGraphQL;

public record CriarLivroInput(string Titulo, int Ano, int AutorId);

// MUTATION: as escritas.
public class Mutation
{
    public Livro CriarLivro(CriarLivroInput input, Dados dados)
    {
        // Os tipos e os campos obrigatórios o schema já garante. Aqui ficam só as outras regras.
        if (string.IsNullOrWhiteSpace(input.Titulo))
            throw Erro("O título é obrigatório.", "TITULO_OBRIGATORIO");

        if (!dados.AutorExiste(input.AutorId))
            throw Erro($"Autor {input.AutorId} não encontrado.", "AUTOR_NAO_ENCONTRADO");

        return dados.CriarLivro(input.Titulo, input.Ano, input.AutorId);
    }

    private static GraphQLException Erro(string mensagem, string codigo) =>
        new(ErrorBuilder.New().SetMessage(mensagem).SetCode(codigo).Build());
}
