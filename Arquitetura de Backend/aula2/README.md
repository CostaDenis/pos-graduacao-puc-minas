# Aula 2 - 16/11/2026

## Arquiteturas de APIs 
![API](imgs/api.jpg)

- API -> interface de programação de aplicação
- Hoje resolve problemas diversos, e até é um modelo de negócio para muitas empresas(oferecem a API como o produto)
- A mais comum é usando HTTP/REST

### Conceitos

#### API como fronteira de colaboração

Uma interface para que alguém ou outra aplicação possa acessar determinado serviço. *É necessário ter o contrato de entrada e o contrato de saída*.

Dois conceitos importantes:
- Protocolo de Transporte(Ex: HTTP)
- Protocolo de dados(Ex: JSON)

#### Necessidades de cada tipo de consumidor
Dependendo da natureza do consumidor da API, pode ser necessário utilizar protocolos distintos. Por exemplo: as aplicações usadas para sustentar os serviços do governo, geralmente utilizam SOAP(XML) por ser mais robusto.

| Consumidor | O que tende a valorizar |
|---|---|
| Aplicação web | Semântica HTTP e documentação |
| Aplicação móvel | Tamanho do payload e uso da rede |
| Integração entre organizações | Contrato durável e tradução de vocabulário |
| Canal em tempo real | Reconexão e ritmo de entrega |

Não existe protocolo melhor ou pior, mas sim um protocolo que se encaixa melhor no seu contexto.

#### Exemplo - A semântica do HTTP | [Projeto de exemplo](rest/README.md)
- Todo protocolo tem sua semântica
- O Http usa verbos para a sua semântica. Importante utilizar os verbos adequados.
- <a href="https://developer.mozilla.org/pt-BR/">Referência de portal para construção de APIs - Mozilla</a>

| Método | Intenção |
|---|---|
| GET | solicitar recurso |
| POST | criar recurso |
| PUT | atualizar recurso(ao todo) |
| PATCH | atualizar recurso(parcialmente) |
| DELETE | excluir recurso |

#### Além do HTTP
- REST/HTTP -> recursos e representações
- GraphQL -> schema e seleção de campos
- gRPC/RPC -> operação, mensagem e código gerado
- Web Socket -> canal bidirecional persistente
- SOAP/XML -> contrato XML e interoperabilidade legada

| Alternativa | Quando ajuda | Cuidado arquitetural |
|---|---|---|
| REST/HTTP | Recursos em integrações web heterogêneas | Não reduzir REST a nomes de URL |
| RPC/gRPC | Comandos ou colaboração interna tipada | Evolução de métodos, mensagens e toolchain |
| GraphQL | Leituras com seleção variável | Custo, autorização e cache nos resolvers |
| WebSocket | Atualização bidirecional em tempo real | Reconexão, ordenação e pressão de consumo |
| SOAP/XML | Contrato de parceiro legado | Isolar tradução do domínio |

#### O contrato verificável
Cabeçalhos transportam metadados da interação

- Content-Type -> descreve a representação enviada
- Accept -> expressa os formatos que o cliente aceita
- Location -> aponta um recurso selecionado
- ETag -> identifica a representação para cacha ou controle de concorrência

### Padrões e decisões para APIs
- *WEB*:
    - HTTPS/REST/JSON/XML/Web Socket 
- *Mobile*:
    - gRPC/GraphQL/Web Socket
- *Cloud*:
    - HTTPS/gRPC
- *Integrações*:
    - gRPC/SOAP/HTTPS
- *Omnichannel*:
    - Web Socket
    - (Gateway de integração: expõe seu backend à diferentes tipos de transporte. Faz uma abstração da sua API)
        - Exemplo: <a href="https://docs.mulesoft.com/mule-gateway/">mulesoft</a>
- *IoT*:
    - MQTT

### Protocolos

#### REST | [Projeto de exemplo](rest/README.md)

![REST](imgs/rest.jpg)
- O estilo REST, definido por Roy Filding não se delimita à apenas JSON com HTTP, mas sim a junção de:
    - restrições **cliente-servidor**, **sem estado** e **cache** delimitam a colaboração entre as partes da interação
    -  A **interface uniforme** reúne a identificação de recursos e as representações, além das mensagens autodescritivas e da hipermídia
    - O **sistema em camadas** admite intermediários entre cliente e servidor, enquanto o código sob demanda é a única restrição opcional do conjunto

Vem com o status operacional para representar recursos(clientes, pedidos, produtos etc). Pela URI identifica o recurso e o JSON é o retrato de uma representação naquele instante.

- As rotas tendem a usar substantivos(que são os recursos). Ex: pedidos, carteiras/ativos

- Não deve reprensentar na rota a intenção da chamada do método, ex: criarCarteira. Em vez disso é combinado a URI mais o verbo HTTP

- Os status HTTP definem a natureza da resposta para aquela chamada, dividindo-as por familias:
    - 2XX: sucesso
    - 4XX: erro do lado do cliente
    - 5XX: erro do lado do servidor

#### gRPC | [Projeto de exemplo](grpc/README.md)

![gRPC](imgs/grpc.png)
- Orientado em comandos. O nome da rota denota a intenção, ex: criarCliente.

- O RPC originalmente é um protocolo baseado em comandos

- gRPC(RPC da Google) se preocupa muito com performance, fazendo pensar em duas coisas:
    - Protocolo de transporte
    - Protocolo de dados

- Opera na versão mais eficiente do HTTP. Versões do HTTP:
    - HTTP 1.0: toda qualquer chamada entre cliente-servidor abria uma nova conexão TCP, e fazer isso é caro pela perspectiva de tempo de máquina
    - HTTP 1.1: permite que uma única conexão TCP trafegue várias objetos web(imagens, textos etc)
    - HTTP 2.0: permite uma conexão TCP persistente, junto com uma versão HTTP persistente. Na mesma conexão HTTP é possível ter múltiplos objetos operados.

- gRPC roda sobre HTTP, porém pelo menos dever ser o *HTTP 2.0*

- Geralmente é uma forma mais *eficiente* para transportar dados, pois usa um protocolo chamado **protobuf**
    - **protobuf**: uma forma binária de codificar informações entre cliente-servidor.
    - <a href="https://protobuf.dev/">Documentação</a>
    - Faz com que uma mensagem seja codificada em bytes, fazendo com que a comunicação seja mais performática.

- Também oferece uma conexão bidirecional

- Tem um arquivo intermediário *.proto*(uma linguagem de declaração de serviço) que determina o contrato
    - Pra compilar, é necessário criar uma interpretação do arquivo .proto para o cliente e para o servidor. A interpretação do lado do cliente é chamada como Stub, e a do lado do servidor é Skeleton.

- Quando você implementa o gRPC, é você que define o protocolo, diferentemente de REST

- Uma desvantagem é que, se não possuir o arquivo .proto, não é possível decodificar a mensagem.

#### GraphQL | [Projeto de exemplo](graphql/README.md)

![GraphQL](imgs/graphql.gif)

- Surgiu internamente no Facebook

- Controle sobre o que queremos receber ao fazer a requisição

- Rota única: POST /graphql

- Para cada campo, é um *Resolver* que devolve o dado. Para os clientes é ótimo, porém para o Servidor fica pesado, pois a consulta pode virar N+1

- Códigos de erro aqui são herdados de REST

- Query: consulta

- Mutation: envia o pacote de dados 

#### WebSocket | [Projeto de exemplo](websocket/README.md)

![WebSocket](imgs/websocket.png)

- Comunicação bidirecional entre cliente-servidor

- o códgio do servidor pode ficar complexo devido a implementação do protocolo(conjuntos de métodos para lidar com a conexão)
### Como pensar em APIs a partir da lente de uma plataforma

#### Plataforma de execução de APIs
Exemplos: 
1. AWS API Gateway - Para execução e escalabilidade de APIs
2. Apigee - Gerenciamento e execução em tempo real
3. Kong - Plataforma para execução e monitoramento de APIs
4. Nginx - Proxy reverso amplamente usado para APIs
5. Ocelot - Gateway leve para APIs baseadas em .NET

#### Plataforma de densenvolvimento de APIs
- IDE e suas extensões
- Servidor Mocks(para testes também)
- Testes locais

Exemplos de ferramentas para desenvolvimento:
- Postman
- Swagger

#### Plataforma para Engajamento De APIs
- Um portal para ajudar o Desenvolvedor na integração de sistemas(devs externos). Mas também existe a ideia parecida para devs internos, chamado de IDP
Exemplo de Portal: <a href="https://www.bb.com.br/site/developers/">Portal Developers BB</a>

A finalidade desses portais é para tornar a vida do desenvolvedor mais fácil para a integração entre sistemas

Exemplo de IDP: <a href="https://backstage.io/">Backstage</a>. Pode ser usado para criar seu próprio IDP