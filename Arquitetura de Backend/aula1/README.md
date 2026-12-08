# Aula 1 - 09/11/2026

# Estilos Arquiteturais
Macro padrão para organizar arquiteturas

- "Qualquer construção humana possui um estilo arquitetusral"

- "A forma daquele estilo deve servir a função. Exemplo: uma casa deve ter um estilo arquitetural para proteger do frio etc"

- Nada é absoluto na arquitetura

- Cada estilo arquitetural opera bem para cada "terreno"

## Comece pela pergunta

### Organização interna
Como vou organizar internamente a minha arquitetura de backend?
Como separar responsabilidades?
- Camadas, MVC, Hexagonal
- Microkernel, Monolito Modular

### Decomposição por domínio
Dominio -> está ligada a organização e conceitos de regras de negócio
Onde termina um modelo de negócio?
- DDD, microsserviços
- Macroserviços

### Integração e comunicação
Que contrato atravessa a fronteira?
- APIs, Pipers and Filters
- Eventos

### Execução e operação
Onde a solução roda e se recupera?
- Nuvem, conteiners
- Orquestração, serverless


## Padrões e decisões
Cada estilo ajuda a organizar responsabilidades

Todo estilo de vantagens e desvantagnes

Esses elementos não são excludentes, nada impede de misturar estilos
![Características dos estilos](imgs/caracteristicas-estilos.svg)
### Comparação

#### **Camadas**(MVC, MVP, MVVM, DDD) | [Projeto de exemplo](camadas/README.md)

| Responsabilidade e Conectores | Forças | Anti-padrão | Quando usar | Evite quando |
|---|---|---|---|---|
| Separar interface, casos de uso, regras e infraestrutura por chamadas permitidas | Testabilidade e mudança localizada | Sumidouro ou atalho oculto | Regras precisam ser isoladas da infraestrutura | A passagem obrigatória não agrega trabalho |

![Arquitetura de camadas](imgs/camadas.svg)

- Separa responsabilidades tecnológicas. Exs:
    - Segurança
    - Persistencia de dados
    - Lógica de negócios
- Surgiu nos anos 70
- Uma camada DEVE ter uma função, se não, não tem motivo para existir
- Tem regras sobre quais camadas chamam uma a outra 
- <a href="https://martinfowler.com/bliki/AnemicDomainModel.html">Anemic Domain Model</a>


*"Pense nos andares de um prédio, em que cada andar se comunica apenas com o andar vizinho"*

O Estilo em camadas define uma regra de dependência entre quatro responsabilidades. A **apresentação** traduz a interação e o formato das mensagens, a **aplicação** coordena os casos de uso, o **domínio** preserva as regrass de negócio e as *invariantes*(condições que precisam valer sempre, com um slado que nunca pode ficar negativo), e a **infraestrutura** oferece banco de dados, mesageria e outros adaptadores(como as providers de preços que realizei no <a href="https://github.com/CostaDenis/portfolio-hub">portfolio-hub</a>).

O estilo em camadas(layred architecture) é o mais difundido, porque costuma surgir da própria divisão das equipes. **Mark Richards** e **Neal Ford** chamam esse fenômeno de *architecture by implication em Fundamentals of Software Architecture*, situação em que o estilo é adotado por inércia e sem decisão registrada. 
A **lei de Conway** explica o mecanismo: organizações produzem arquiteturas que reproduzem sua estrutura de comunicação, e uma equipe divida em frontend(apresentação), backend(negócios) e banco de dados(dados) tende a produzir um sistema em três camadas, mesmo sem planejamento do arquiteto.

##### **Sumidouro**
![Sumidouro](imgs/sumidouro.svg)
O anti-padrão de uma arquitetura é o **Sumidouro**, onde uma camada não tem uma função e apenas repassa para a próxima camada. O ideal é que a arquitetura de Camadas seja como a figura do lado direito.

##### **Características arquiteturais de Camadas**

###### **Princípio aberto-fechado na fronteira com os dados**
OCP -> estabelece que entidades de software devem ser abertas para extensão, mas fechadas para modificação. Por exemplo: dado um *UserRepository*, ele tem extensão para buscar/criar/atualizar/excluir em diversos tipos de base de dados(MySQL, SQLServer, Postgres) sem precisar modificálo para isso.
"As camadas tem dependências, mas pode trocar a implementação delas sem provocar impacto na camada de cima"

###### MVC e DDD

![MVC e DDD](imgs/mvc-ddd.svg)

MVC especializa o estilo em camadas para o ciclo de requisições HTTP.

O DDD organiza a camada de negócios pelos conceitos do domínio, como Pedido, Pagamento e Cliente, e protege as regras de cada conceito dentro de um agregado.

###### **Camadas lógicas e camadas físicas**

![Camadas físicas](imgs/camadas-fisicas.svg)

A estrutura de camadas separadas por responsabilidade(ex: services, repositories etc) se configura como uma **camada lógica**.

Mas também é possível separar por **camada física**, que seria como se fosse envelopar uma outra parte da aplicação. Por exemplo: separat a aplicação do banco. Ao adicionar uma camada física, você também adiciona uma nova chamada na rede, que depende da latência de rede.

Usando camadas físicas, você ganha mais controle. Mas é mais trabalhoso implatá-la

#### **Pipes and Filters**(DevOps, Nuvem, ETL) | [Projeto de exemplo](pipes-and-filters/README.md)
*"Pense numa esteira de fábrica, em que cada etapa executa uma única operação e entrega o resultado à etapa seguinte."*

| Responsabilidade e Conectores | Forças | Anti-padrão | Quando usar | Evite quando |
|---|---|---|---|---|
| Transformar dados por pipes com contratos de entrada, saída e rejeição | Composição e throughput | Estado compartilhado invisível | Etapas de transformação são explícitas | O fluxo é interativo e exige consistência imediata |

![Pipes and Filters](imgs/pipes-filters.svg)

- Padrão para pegar informações e aplicar alterações sobre elas(como um fluxo de Pipe Line)
- Para introduzir outros estágios na arquitetura é fácil, como se estivesse montando um lego. 
- Padrão muito usado para organizar sua aplicação através de pequenas coisas que trocam informações(ETL, integrações, nuvem)


Filtro -> fragmento/classe. Cada filtro espera uma entrada e devolve uma saída.
Pipe -> liga os filtros


##### **Tipos de filtros**

| Tipo | Papel | Exemplos |
|---|---|---|
| **Producer** | Entrada do fluxo, gera ou lê os dados iniciais | Leitura de arquivo, chamada a API, leitura de fila |
| **Transformer** | Recebe dados, aplica transformação e os emite sem descartar | Normalizar campos, enriquecer com dados externos, calcular métricas |
| **Tester** | Avalia os dados contra um critério, descarta os que não passam | Validar schema, filtrar por nível, separar por categoria |
| **Consumer** | Término do fluxo, persiste ou envia os dados processados | Gravar no banco, enviar e-mail, publicar em fila |


#### **Microkernel**(Android, Linux) | [Projeto de exemplo](microkernel/README.md)
*"Pense num videogame de cartuchos, em que o console permanece o mesmo e cada cartucho acrescenta um jogo sem alterar o console."*

| Responsabilidade e Conectores | Forças | Anti-padrão | Quando usar | Evite quando |
|---|---|---|---|---|
| Manter invariantes no núcleo e variações por contrato de plugin | Extensibilidade e modificabilidade | Core creep | Variações podem entrar e sair isoladamente | Plugins precisam controlar detalhes do núcleo |

![Microkernel](imgs/microkernel.svg)

Richards e Ford chamam o estilo de Plug-in Architecture. A premissa do estilo é que o núcleo evolui lentamente e os plugins evoluem com rapidez e de forma independente, sem coordenação entre equipes. A única relação entre o núcleo e os plugins é o contrato que o núcleo define e que cada plugin implementa, e os plugins não dependem uns dos outros. 

- Vem do Linux, um core(Kernel) que possa ter extensão
- Pode ter vários plugins(extensões)
- Usado para extensibilidade e modificabilidade

Exemplos de Microkernel:
- Android
    - O Android roda em aproximadamente 4 bilhões de aparelhos, sendo que até o momento tem até a versão 17. Porém, para cada marca de celular, tem plugins específicos para aquele aparelho.

    - São aproximadamente 50 mil variações de Android no planeta

- Navegador
    - O navegador é outro exemplo onde tem diversos plugins. A cada novo plugin adicionado não é necessário reinstalar todo o navegador, o navegador apenas tem a capacidade de se modificar e extender para usar esse plugin

- VS Code
    - Vem limpo, mas é possível adicionar diversos plugins para modificar o software, sendo apenas Temas, ou para dar suporte à uma nova linguagem etc

- Wordpress
    - Um sistema de gerenciamento de conteúdo base, e lá oferecer temas, SEO, analytics 


##### **Usar quando:**
- O produto precisa ser personalizado para clientes ou mercados diferentes sem alterar o código central
- Equipes diferentes desenvolvem extensões de forma independente e em paralelo

#### **Monólito Modular** | [Projeto de exemplo](monolito-modular/README.md)
*"Pense numa casa em que todos os cômodos ficam sob o mesmo teto e cada cômodo tem paredes e porta próprias."*

| Responsabilidade e Conectores | Forças | Anti-padrão | Quando usar | Evite quando |
|---|---|---|---|---|
| Organizar capacidades por interfaces internas numa implantação | Simplicidade operacional e consistência local | Módulos que leem dados internos alheios | Equipe e operação ainda são uma unidade | Escala ou implantação independente já foi medida |

![Monolito Modular](imgs/monolito-modular.svg)

Uma única unidade implantável é organizada em módulos alinhados ao domínio, em fatias verticais que reúnem API, casos de uso, regras e persistência de uma capacidade de negócio. 

- Monolito
    - Não é necessariamente ruim
    - É uma forma conveniente de implantar uma aplicação apenas transportando poucos objetos
    - Traz simplicidade
    - Pode virar uma "macarronada" facilmente

- Monolito por módulo
    - Cada módulo matém uma parte da organização interna
    - Operam cada módulo de forma independente
    - Um módulo consome outro apenas por API pública
    - Cada conjunto de dados tem apenas um escritor
    - O anti-padrão característico é o módulo que lê a tabela ou o modelo interno de outro módulo, prática facilitada pelo fato de a pasta vizinha estar acessível por um import. Sem verificação automática, a separação em módulos existe apenas na estrutura de pastas
    - Pode testar as regras arquitetonicamente se no projeto há alguma violação de comunicação entre os módulos.
