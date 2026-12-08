# Aula 2 - 04/11/2026

Conceitos e princípios de Arquitetura de dados

## Tópico 1: Conceitos e princípios de arquitetura de dados

![Arquitetura de Dados](imgs/arquiteturaDados.png)

<b>Arquitetura de dados</b>: Conjunto de modelos, desenhos, regras a artefatos que definem padrões para todos os dados, sua estrutura, governança e operação.

Aquilo que a gente precisa de representação conceitual e física passa pela arquitetura.

### Ciclo de vida do dado
1. Captura e ingestão de dados
    - é importante estar sinalizado o tipo de ingestão de dados, desde formulários à ERPs. É aqui onde nasce o dado
2. Integração e movimentação
    - eles vão para algum lugar, como gestão de estoque, departamento de marketing etc.Por isso é importante o dado estar bem alinhado para onde ele vai.
3. Limpeza, consistência e armazenamento
    - eles tendem a ter alterações, por isso é importante ter consistência.
4. Processamento
5. Gestão de qualidade dos dados e metadados
    - um dado isolado é inútil, é o metadado que dá sentido em usar o dado em algum lugar
6. Gestão de acessos e dados sensíveis
    - agora com IA, a gestão de acesso ganha cada vez mais importância
7. Disponibilização, apresentação e consumo
    - Usar ferramentas para consumir dados, e com eles ter tomadas de decisão e outras finalidades

#### Estrutura organizacional 
Ter noções claras dos perfis que vão acessar os dados, como: Competências, Metodologias de trabalho e Papéis e responsabilidades

#### Evolução e Operação
- Gerenciamento
- Governança
- Operação
    - DataOps
    - MLOps
- Monitoramento e alarmística
- Plano de escalada e atuação

### Arquitetura de dados deve ser abordada por diferentes perspectivas

#### Integração e comunicação de sistemas transacionais
    Olhar para os elos de nossos sistemas transacionais

    - Sistema Monolito
        - Atualmente menos usual, mas ainda existem
    - Sistemas orientados a microsserviços
        - Necessidade de integração e comunicação entre N bases de dados. Pode ser feita em orientada a eventos ou por demanda
    - IoT
        - Olhar para essa arquitetura com cuidado na ingestão de dados
    - On-Premise
    - Cloud: single ou multi-cloud

#### Plataforma de dados
    Se chamava de Data Warehouse, depois Data Lake etc. São estruturas que são repositórios finais para contar com o armazenamento e os processos (qualidade, limpeza, disponibilização para consumo) para os dados

    - Data Warehouse
        - É o pioneiro para ingestão de dados. Surgiu pela nercessidade de consolidar os dados para ingestão, e usà-los para suporte de decisões(de todas as áreas da empresa). Custava muito, então só guardavam os dados mais importantes para decisões. Ingestão de dados através de ETL:
            - que já seleciona os dados necessários para análise, eles são estruturados para a modelagem mais eficiente, e por final são consumidos.
        - Usam mais para a camada analítica (indicadores do negócio) e para a visão gerencial

    - Data Lakehouse
        - Armazena o dado como ele já vem, pois aqui o custo de armazenamento já não é tão caro. Só muda ele conforme for usá-lo
        - Surgiu na época de Ciência de Dados e no início de Machine Learning

    - Data Lake House
        - Começa com um Data Lake, mas evolui para o Data Lake House na saída do dado. Tem uma convivência com as duas outras metodologias

#### Apresentação/Story Telling / Suporte à tomada de decisão
    Diferentes tipos de consumo para nossos dados

    Como consumir os dados?
    - Dashboards
    - Self Service BI
    - Disponibilização para outros sistemas
        - Inclui modelos de ML, agentes de IA. A partir daqui que vem o conceito como "Data-as-Experience"

    O Consumo de dados aqui já devem ser orientados à decisões

#### Inteligência Artificial/ Ciência de Dados/ Machine Learning
    Dados para a IA consumir. 

    - Exploração de dados e construção de modelos(ML)
    - Feature Store
        - Repositório de dados que os atributos são orientdados a modelos e a reutilização de dados para treino e re-treino de modelos de Machine Learning.
    - Treinamento e otimização
    - Modelo de scoring/inferência
        - Modo de avaliação de cada modelo em ML
    - MLOps - Operação e evolução dos modelos

#### Estrutura Organizacional dos times e suas metodologias
    - Organização centralizada
        - Quando tem o time de dados claramente definido em certa estrutura
    - Data Mesh
        - Ter times orientados à Domínios de dados (nada de time central). Ex: Domínio de gerenciamente de dados dos Artistas(Spotify)
    - Data Fabric
        - Promove a existência de uma camada abstrata para fazer a representação de todos os dados. Dá para aplicar em até empresas que não possuem um Data Lake

    Data Mesh e Data Fabric se complementam muito bem.

#### Vertentes verticas dessas perspectivas:
- Gerenciamento
    - Conjunto de ferramentas para gerenciar os dados

- Governança
    - Definir políticas e garantir papéis para cada um da empresa

- Segurança
    - Gestão de acesso, mascaramento de dados sensíveis, dados conformes com a LGPD

#### Quem são os profissionais envolvidos no gerenciamento de dados
- CTO
    - Para organizações mais centralizadas
- Líder de dados
    - Mais voltados para orientações táticas, e é mais próximo ao do time no dia-a-dia
- Engenheiro de dados
    - Ingestao, contruir a Pipeline de dados, trazer todas as boas práticas para levar os dados para dentro da plataforma
- Analista de dados
    - Estão do lado do negócio, e é o principal consumidor de dados para dashboard, para tomadas de decisões etc
- Cientistas de dados
    - Fazem a modelagem de dados, e para construir os modelos
- Engenheiros de ML/IA
    - Reponsável por treinar e re-treinar modelos, exploram os dados na plataforma de dados.
- Curador de dados
    - O dono do dado e que garante a governança(gestão de acesso etc)
- Arquiteto de dados
    - Avalia as ferramentas para uso


## Tópico 2: Conceitos de Data Mesh

![Data Mesh](imgs/dataMesh.png)

Conceito apresentado por Zhamak Dehghani (que acabou criando um livro com esse nome), que defende uma correlação próxima da estrutura do time de dados para um formato mais ágil(por squads, tribos etc)

### Visão Global
Organização organizacional composta por times de Domínio
OBS: <b>Não depende de nenhuma stack!</b>

#### Centro
Os times de Dominio constroem produtos de dados para serem consumidos por outros Dominios ou pelo usuário final

#### Time de Data Platform
Absorve ferramentas para o uso transversal, por exemplo para query, para estruturação de contratos de dados

#### Time de Governança
Documentação de políticas, Compliance, gestão de acesso. Composto por representantes de cada dominio

#### Time de Enabling
Garante boas práticas, consultorias, passam exemplos, promovem documentação.

### Princípios
1. Domínio Orientado
    - Cada time trata o seu própio produto. O Ownership é orientado a contextos do <b>Domain-Driven-Design</b>

2. Data-as-Product
    - Olhar para os dados como um artefato de valor que a organização está disponibilizando para seu cliente
    - Eles podem ser classificados por alguns tipos, como
        - orientado à fonte: feito para outros Dominios
        - Aggregate: dados para alguma finalidade para treinar modelos
    - Contrato: conjunto de atributos dos metadados para serem combinados entre os produtores e os consumidores. Define e registra o contrato, normalmente armazenado no catálogo

3. Self Service
    - Construir a partir do Time de Data Plataform o conjunto de ferramentas a serem usadas pelos times de dominios

4. Governança Federada
    - Ter os membros(representantes de cada time de Dominio) e vão tratar de politicas, tomadas de decisões e avaliar consequências.


## Tópico 3: Arquitetura de dados moderna: Camadas de dados

### Arquitetura moderna e Big Data
- Orientada a dados(de ponta a ponta)
    - Gera valor no final
- Automatização de processos
    - Os dados tendem a escalar
- Flezível nos dados, no consumo e no processamento
    - A estrutura muda, nunca vai ser a mesma
- Segura
    - Os dados devem estar em segurança
- Inteligente
    - No sentido de usar as ferramentas mais recentes do mercado(agentes, skills etc)
- Colaborativa
    - No sentido de atender todos os perfis de quem irá usufruir dos dados

### Os 5 Vs do Big Data

![Os 5 Vs](imgs/bigData.png)

1. Volume
    - Grande volume de dados(Teras e Petas)
2. Variedade
    - Dados estruturados, não estruturados
3. velocidade
    - Dados produzidos por dispositivos móveis a todo momento
4. Veracidade
    - Garantir que os dados sejam corretamente estruturados
5. Valor
    - Gerem o valor final para a organização

### Visão geral de uma arquitetura de dados
![Arquitetura de dados](imgs/arqDados.png)