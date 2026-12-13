# Aula 5 - 19/10/2026

## Tópico 1: Backend For Frontend(BFF)

BFF -> Backend orientado à interface

- Padrão arquitetural a nível de servidor para otimização de interfaces;

- Serviço de backend, como o papel de centralizar e destribuir requisições vindas do frontend, formatar e filtrar respostas do backend;

- NÃO DEVE CENTRALIZAR LÓGICA DE API, o objetivo do BFF é apenas servir como apoio para projetos frontend que consomem uma API;

- O BFF em si é um backend(C#, Python etc) para acessar outra camada do Backend(API na maioria das vezes). Normalmente é feito em Node por já ter uma familiaridade com o Frontend;
    - É mantido pelo  time de frontend;

### Problemas enfrentados sem o BFF

![Frontend sem BFF](imgs/frontend.png)

- Os dados retornados por cada uma das APIs podem ser diferentes;

- O frontend precisa ter um conhecimento específico de cada API;

- Grande quantidade de lógica de formatação e filtragrem de dados de respostas na camada frontend;

- Se múltiplos frontends consultam a mesma API, eventualmente ima resposta deverá atender a múltiplos cenários, fazendo com que uma fas interfaces fique sobrecarregadas;

### Porque utilizar BFF

- Diminuição da complexidade no frontend -> o frontend deve ser focado em apenas regras de interface;

- Diminuição de recurso do browser: a quantidade de recurso computacional que o browser utiliza pode ser significamente menor quando transferimos as lógicas de agregação e filtragem de dados para o BFF, o que melhora a UX;

- Autonomia: cada time de frontend pode ter seu própio BFF, possibilitando uma melhor integração com a interface projetada e um melhor "time-to-market";

- Alterações na regra de negócio no backend não requerem alterações no código de frontend;

Exemplo de arquitetura BFF:

![BFF Exemplo](imgs/bffEx.png)

### Porque não utilizar

- Latência: a latência pode ser aumentada (uma camada de requisição a mais entre o cliente e a fonte de dados);

- Complexidade: mais serviços significam mais partes "deployaveis" para produção;

- Ponto de falha: um erro em algum dos microserviços provavelmente será propagado para o BFF;

### Outros pontos de atenção

- É necessário cuidado para que o BFF não se torne um backend completo, com segurança, autenticação, duplicidade de código entre ele e o backend;

- O Bff tem que ser leve, que concentre poucas regras de negócio, sempre focadas na representação da interface;

### Formas de implementação

- Funções Serverless(AWS Lambda, Azure Functions, GCP Functions etc)
    - Função Serverless é a abstração de um servidor backend(Uma função por URL por exemplo). As funções são STATELESS;

- Aplicações Node/C#/Python etc;

- <a href="https://graphql.org/">GraphQL</a>
    - Linguagem de query própia, abstraindo as requisições HTTP;
    - Tudo é POST;

## Tópico 2: Aplicações PWA

Progressive Web Apps.

Os PWAs são aplicações baseadas na Web que oferecem ao client funcionalidades como a possibilidade sem conexão, notificação push e acesso a recursos nativos dos dispositivos móveis;

"Os Progressive Web Apps fornecem uma experiência instalável, semelhante a 
um aplicativo, em computadores e dispositivos móveis que são criados e 
entregues diretamente pela Web. Eles são aplicativos da web que são rápidos 
e confiáveis. E o mais importante, são aplicativos da web que funcionam em 
qualquer navegador. Se você está construindo um aplicativo da Web hoje, já 
está no caminho da criação de um aplicativo da Web progressivo."

### Características
- Código JS que executa em background;
- É associado a um domínio(scope);
- APlicação executa mesmo após o fechamento da página;
- Precisa de HTTPS(execeção apenas para localhost);
- Responde à eventos;

### PWA - APIs

- Service Worker: atua como proxy entre o app e o servidor(talvez a API mais importante de PWA);

- Cache API: guarda os arquivos estáticos do app;

- Fetch -> Requisição HTTP ao servidor / Service Worker;

- Push Notifications -> Permite interagir com o cliente(App Like);

- IndexedDB -> Estrutura os dados no Browser;

### WebManifest

- Arquivo do app PWA que declara as características visuais do app:
    - Cor da barra de busca;
    - Favicon;
    - Nome;
    - URL de início;
- Essas aplicações podem ser instaladas em dispositivos móveis ou no própio desktop;

### App Shell

- Separar a interface em duas:
    - Application / Shell: conteúdo estático(menu, placeholder) e colocar tudo em um CSS para guardar no chace;
    - Content: parte dinâmica na aplicação. Isso não vai no cache;

## Tópico 3: Estratégias de Teste

### Piramide de testes

![Piramide de testes](imgs/testingPyramid.png)

Estratégia para mensurar e priorizar cada camada de testes.

De baixo para cima: mais rápidos para serem executados, são escritos com menor esforço e que tem maior granularidade.

De cima para baixo: mais esforço para escrever, mais lento para se executar, e requer mais manutenção.

- Unit -> a menor parte do app. Pode ser um teste para executar uma função(backend), ou para renderizar o componente X(frontend).

- Integration -> testa as conexões entre camadas. Por exemplo: um código que sai da API e contata o Banco de Dados para retornar X recurso(backend). Também pode ser para testar se o formulário de Login funciona(frontend);

- End to end: testa uma jornada (como se fosse um Caso de Uso). Por exemplo, desde o cliente envia um request de login para a interface, acessa o backend, e devolve a resposta.
    - Como são mais caros, normalmente são apenas para casos críticos;

O que acontece aqui é que, olhando pela perspectiva de Frontend, tem uma redundância entre testes unitários e de integração, pois alguns caminhos são comuns para ambos os casos. Ex: Um teste de integração que verifica se tal componente é renderizado na tela depois de X ação do cliente, mas também já há testes unitários que verificam a mesma coisa.

Devido a isso, a comunidade sugeriu uma nova Pirâmide de Testes:

#### <a href="https://kentcdodds.com/blog/the-testing-trophy-and-testing-classifications">Nova Pirâmide</a>

![Pirâmide de testes proposta](imgs/newTestingPyramid.png)

Aqui tem maior prioridade de acordo com demandas de Frontend.

- Static -> Tipos e ao ambiente que voce escreve seu código.

- Unit -> com menor prioridade em comparação ao de Integration. Pois deixa de escrever testes de componentes que já são testados em Integration;

- End to End -> mesma coisa, apenas para casos críticos;

### Testes de Snapshots

Testa o Output de HTML gerado pelo componente.


## Tópico 4: Performance

Por que é dificil medir performance em Frontend? Porque os dados podem ser dinâmicos para cada cliente, por exemplo a tela da Netflix, ela é personalizada para cada um.
O jeito mais seguro para testar é pegando a média.

A medição em si da performance não é exata no frontend, pois a percepção para FE é mais complexa por envolver conteúdos visuais(barra de carregamento etc).

### Ferramentas de medição de performance

- <a href="https://web.dev/articles/vitals?hl=pt-br">Web.vitals</a>: conjunto de métricas de qualidade para entregar uma boa UX;
    - LCP(Largest Contetful Paint): tempo de carregamento da área visível. O LCP deve ocorrer dentro de 2.5 segundos após o início de carregamento da página;
    - INP(Interection to Next Paint): quando tempo que leva para poder interagir com a aplicação;
    - CLS(Cumulative Layout Shift): avalia se o layout mantém a estabilidade dos components(no exemplo de: um botão não manter seu posicionamento correto, e não ter que mudar caso renderize algo a mais na tela que faça que o mesmo mude de posição). O recomendado é manter um CLS de 0.1 ou menos;

- Chrome DevTools;

- Webpack bundle analyser;
    - Pega toda a aplicação e vê no código final o que mais ocupa espaço. Ajuda a identificar bibliotecas e arquivos que não estão sendo utilizados no final;

- <a href="https://pagespeed.web.dev/">PageSpeed insights</a>;

## Tópico 5: Fundamentos de Segurança em Frontend

Aqui, o escopo de segurança é meio raso, pois poucos problemas podem ser exclusivamente da interface.

### Boas práticas

- <a href="https://owasp.org/projects/top-ten">OWASP</a>(Open Web Application Security Project): comunidade que fala sobre as vulnerabilidades mais perigosas;

- SQL Injection;
    - Dá para previnir via interface (Como no Blazor que exige que certos campos de textos sejam válidos antes de disparar a requisição);

- Vulnerable and Outdated Components;
    - Bibliotecas que possuem brechas de segurança, e quando usadas, deixam sua aplicação ou até mesmo sua máquina em perigo(npm audit ajuda nessa caso);

- Security Logging and Monitoring Failures;
    - Impossibilidade de monitorar a aplicação, uma vez que ataques ou comportamentos suspeitos possam estar acontecendo sem o consentimento do time de desenvolvimento;
    - Ferramentas de prevenção: <a href="https://docs.newrelic.com/">New Relic</a>, <a href="https://sentry.io/welcome/">Sentry</a>;

### Ferramentas

- Horusec -> ferramente integrada no VSCODE para deteccção de vulnerabilidades;

- Npm audit: comando para identificar pacotes instalados com vulnerabilidades conhecidas;

- Sonaqube SAST: ferramenta para monitorar o OWASP TOP10, code smells etc;

## Tópico 6: WebAssembly(WASM)

Linguagem binária para rodar diretamente no browser. focado em eficiência, velocidade e portabilidade(porque o WASM roda em diversas plataformas).

### Ciclo de vida do WASM

1. Compilação: o código é escrito em linguagem de baixo nível e compilado para um arquivo .wasm;

2. Carregamento: o arquivo .wasm é carregado pelo JS no navegado via APIs nativas do browser;

3. Execução: o WASM roda em uma sandbox dentro da WebAssembly Runtime do browser;

4. Interação: por ser escrito em linguagens de baizo nível, o WASM não possui acesso direto à APIs do browser. Entretanto, é possível chamar funções entre WASM e JS para manipular DOM, eventos etc;

### Principais benefícios

Geralmente esses pontos são direcionados à performance (para animações), ou para a portabilidade.

- Desempenho superior ao JS devido à compilação prévia e execução próxima ao nativo;

- Execução segura em uma sandbox protegida dentro do navegador;

- Redução do tempo de carregamento por ser um formato binário compacto;

- Portabilidade: o mesmo código roda em diversas plataformas sem alteração;

- Suporte a código legado: permite rodas apss existentes diretamente no browser;

### Principais ferramentas

- Blazor(.NET, C#);
- Yew(Rust);
- Pyodide(Python);
- Unity WebGL(para jogos);

### Casos de uso

- <a href="https://www.figma.com/blog/webassembly-cut-figmas-load-time-by-3x/">Figma</a>
- <a href="https://www.notion.com/blog/how-we-sped-up-notion-in-the-browser-with-wasm-sqlite">Notion</a>
