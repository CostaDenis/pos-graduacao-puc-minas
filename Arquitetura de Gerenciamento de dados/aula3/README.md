# Aula 3 - 11/11/2026

## Tópico 1: SGBDs

### O que é um SGBD?
Software responsável pelo gerenciamente de banco de dados. Tem como principal objetivo liberar os sistemas aplicacionais das atividades de gerenciamento de acesso, manipulação, persistência e organização dos dados.

Modelos anteriores:
- Hierárquico: cada entidade era um arquivo, e eles tinham relacionamento hierárquico

- Rede: vários arquivos(entidades) fazendo referencia às estruturas com a mesma natureza(1:n)

- Orientado a objeto: classes e instanciamentos

- Relacionais: modelo mais adotado atualmente. Tabelas estruturadas e com relacionamentos

- NoSQL: o mais novo, tabelas sem estruturar definidas e sem relacionamentos. Provê maior flexidade para armazenar dados

### Banco de dados relacionais
- Dados são representados como tabela
- Cada linha da tabela representa um registro
- Cada registro tem uma chave exclusiva(id) para idententificá-lo
- cada coluna da tabela registra um atributo do registro
- Tabela podem ser relacionadas entre si através de uma chave estrangeira.

Exemplos: Oracle, SQLServer, PostgreSQL, MySQL

### Banco de dados NoSQL
Podem processar grande volumes de dados semi estruturados.

*Exemplos de utilização*:
- **Documentos**(MongoDb, CosmosDb, DocumentDb): coleções de documentos(agrupamentos que compartilham o mesmo critério)

- **Chave-valor**(Redis, DynamoDb): para devolver respostas rápidas com grande nível de estresse. Não é para consultas complexas. Normalmente são mais voltados para o cliente, como por exemplo um carrinho de compras.

- **Grafos**(Neo4j, Amazon Neptune): usar quando ter um grande volume de relacionamento entre as entidades. São utilizado bastante em redes sociais. Nós(entidades) e arestas(relacionamentos)

- **Colunar**(Amazon Redshift, Google Big Query): para consultas analíticas. Orientações por colunas. Muito usado em Big data

## Tópico 2: Data Warehouse, Data Lake, Data Lakehouse
Surgiram em momentos diferentes para atenderem coisas diferentes

### DataWarehouse
Foi o primeiro a surgir(final dos anos 80)

Data Warehouse é uma metodologia de armazenamento, processamento e disponibilização de dados tendo como principais objetivos:
- Atender consultas complexas de Analytics e BI
- Dados estruturados em bancos relacionais
- Estruturados por métricas e dimensões
- Ingestão de dados por ETL


Para diminuir a redundância de dados

![Modelo-Estrela](imgs/modelo-estrela.png)
Modelo estrela: uma tabela central que traz as mátricas/indicadores, e o resto dos atributos dela são FKs para as outras tabelas(são chamadas de dimensões)

#### Etapas de construção do dado dentro do DW
1. **Fonte de dados**
2. **Staging**: São ingeridos por ETL para uma Staging(área onde são armazenados). Ainda não são estruturados dimensionalmente.
3. **Warehouse**: Os dados são guardados já com modelo dimensional(modelo estrela)
4. **Data Marts**: consolida os dados com os diferentes objetivos do negócio
5. **Consumo**: prontos para serem consumidos, geralmente por Dashboards.


### Data Lake
Repositório centralizado para armazenar, processar e proteger grandes quantidades de dados estruturados, semiestruturados e não estruturados

- Estruturado por camadas
- Diferentes tipos de modelagem
- Muito usado para Ciência de Dados e Machine Learning
- Dados inseridos por processos de ELT

![Data Lake](imgs/dataLake.png)

### Data Lakehouse
Permite estruturas e esquemas como os usados em um Data Warehouse sejam aplicados aos dados não estruturados do tipo que normalmente seria armazenado em um Data Lake

- Dados estruturados, semi-estruturados e não estruturados
- Guardados por camadas com ingestão de ELT
- Organizados e apresentados de forma dimensional sem precisa reprocessar os dados

![Data Lakehouse](imgs/dataLakehouse.webp)

## Tópico 3: Processo ETL e ELT

- **ETL**(extract, transform and Load)
    - extrai o dado da fonte
    - é filtrado e transformado na ingestão
    - carregado e armazenado no repositório

- **ELT**(extract, Load and Transform)
    - extrai da fonte
    - carrega e armazena no repositório
    - é filtrado e transformado

## Tópico 4: Soluções em processamento distribuído, barramentos de mensageria

### Tipos de integração de dados
- **Dados de sistemas transacionais**
    - Estruturado para suportarem o armazenamento e processamento de dados de transações de negócio como vendas, compras, pagamentos, reservas tec.
    - Bd relacional
    - ACID(Atomicidade, Consistência, Isolamentoo e Durabilidade)
    - Otimizado para CRUD
    - Devem ter sempre uma referência temporal associada a cada transação e ligação com todos os dados de contexto.


- **Integração entre sistemas transacionais**
    - Comunicação entre produtos ou sistemas da organização
    - As integrações podem ser:
        - Orientadas a eventos(como o KAFKA)
        - Consulta transacional de dados(como por API Rest ou por GraphQL)
        - Consulta de histórico e/ou dados de conceito


- **Dados para analytics e Ciência de dados**
    - Repositório de dados que reúne todos os dados da organização de forma centralizada
    - Constituído por camadas para preparação e disponibilização de dados para diferentes finalidades
    - Dados não são orientados a transação e sim a consulta de grandes volumes
    - Podem ser constituídos por Data Lake, Data Warehouse ou Data Lakehouse

- **Integração entre camadas do repositório de dados**
    - Processamentos de dados devem ser garantidos para transitar os dados entre as camadas
    - Essa transação deve acontecer orientada à transação ou bloco a bloco de dados por processos batch
    - Entre cada camada, os dados passam por processos de consolidação, limpeza, consistência, controle de qualidade e orientação aos indicadores de negócio

- **Integração entre sistemas transacionais e repositório de dados**
    - Processamento de dados para garantir que todas as informações que são geradas, alteradas ou inativadas nos sistemas transacionais são integradas nos repositórios de dados da plataforma
    - Podem ser integrados via streaming ou via batch(operações agendadas ou programadas em função de outros eventos)
    - Carregamento de dados em Batch pode ser por ETL ou ELT

### Soluções de Pub/Sub

![Pub/Sub](imgs/pubSub.png)

Cada mensagem aqui tem um contrato de dados definido, para assegurar o que deve mandar e o que deve receber

O Tópico é gerenciado pelo Broker, conceito apresentado em <a href="https://github.com/CostaDenis/pos-graduacao-puc-minas/tree/main/Arquitetura%20de%20Backend">Arquitetura de backend</a>

### Solucões de IoT
IoT(Internet of things) -> metodologia para interligar um ou vários dispositivos à nossa rede, para facilitar no rotina do dia a dia.
