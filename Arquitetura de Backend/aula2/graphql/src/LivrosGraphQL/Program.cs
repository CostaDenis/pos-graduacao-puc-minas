using LivrosGraphQL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<Dados>();

// O schema (o contrato) é gerado a partir destas classes C#.
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddTypeExtension<LivroResolvers>()
    .AddDataLoader<AutorPorIdDataLoader>();

var app = builder.Build();

// Um endpoint só, /graphql. Quem diz o que quer é a query, e não a URL.
app.MapGraphQL();

app.Run();
