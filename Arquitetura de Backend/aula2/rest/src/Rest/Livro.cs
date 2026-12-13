namespace Rest;

// O RECURSO da API. Cada livro é identificado por uma URI: /livros/{id}
public record Livro(Guid Id, string Titulo, string Autor, int Ano);

// Contratos de ENTRADA.
// POST e PUT recebem o livro completo. O id não entra aqui: quem define é a API (POST) ou a URI (PUT).
public record LivroRequest(string? Titulo, string? Autor, int Ano);

// PATCH recebe só o que vai mudar: campo não enviado chega como null e é mantido.
public record LivroPatchRequest(string? Titulo, string? Autor, int? Ano);
