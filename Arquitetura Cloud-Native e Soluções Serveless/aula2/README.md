# Aula 2 - 23/09/2026

![AWS](imgs/aws.jpg)

## Tópico 1 - Agilidade, Escalabilidade e Disponibilidade

Agilidade-> velocidade para mudar a configuração do recurso

### Escalabilidade
Por exemplo um trigger para fazer a máquina escalar

Scale Up-> pega uma instância e a melhora(memória, cpu etc)
Scale Out-> adiciona mais máquinas(de mesma configuração que a máquina padrão) para melhorar a infraestrutura.

Normalmente compensa mais optar o Scale Out, pois o Scale Up fica caro rapidamente.

#### Auto Scalling
capacidade de você não precisar se preocupar com o fluxo de sua "Black Friday".

1. O CloudWatch indentifica aumento de carga, como CPU acima de 70%
2. O Auto Scalling inicia novas instâncias
3. As novas instâncias são registradas no balanceador de carga
4. Quando a demanda cair, as instâncias ociosas são derrubadas automaticamente.

### Disponibilidade
- 99,9%: cerca de 8h45 de indisponibilidade por ano.
- 99,99%: cerca de 52 minutos por ano, associado a arquiteturas de produção Multi-AZ.
- 99,999%: cerca de 5 minutos por ano, exigindo arquiteturas de missão crítica e maior complexidade.

Quanto maior a disponibilidade, mais tende a ser custosa e mais complexa. A decisão deve considerar o impacto real do downtime para o negócio

### Alta disponibilidade e resiliência
A alta disponibilidade não é um serviço isolado: é um resultado de uma arquitetura desenhada para continuar funcionando mesmo quando componentes falharem

#### Peças de uma arquitetura disponível na AWS
- Route 53 para DNS e mecanismos de failover.
- CloudFront para distribuição global de conteúdo.
- Load Balancer distribuindo tráfego entre múltiplos alvos.
- EC2 ou ECS com capacidade de escala automática.
- RDS Multi-AZ para redundância e recuperação automática do banco de dados.

Quando um componente falhar, evitar SPOF (Single Point Of Failure) e criar mecanismos automáticos de recuperação.

## Tópico 2: Estudo de caso - Airbnb

![Airbnb](imgs/airbnb.png)

De 3 servidores locais a uma plataforma global

- Servidores: milhares de máquinas virtuais rodando serviços.
- Armazenamento: grande volume de fotos.
- Bancos de dados: diferentes tecnologias para diferentes necessidades.
- Dados e IA: apoio a preços dinâmicos e detecção automática de fraudes.

<b>Custo de Downtime</b> -> dinheiro perdido por indisponibilidade/falha da aplicação. Também perde em reputação, evasão de clientes, multas e desgaste operacional.

## Tópico 3: Arquitetura

### Da Monolítica à Distribuída

1. Monolítica: tudo junto sem fronteiras, qualquer um mexe em tudo.

2. Monolítica Modular: um só deploy, mas com módulos fechados por área de negócio.

3. Microsserviços: cada serviço com código, banco e deploy próprio

Obs: o MM é o degrau que quase todo sistema deveria subir primeiro: organiza o sistema em fração do custo operacional de microsserviços.

### Arquitetura Cloud-Native

![Cloud Native](imgs/cloudNative.jpg)

Nao significa apenas executar todo os sistema dentro da Cloud. A abordagem muda a forma como aplicações são empacotadas, executadas, atualizadas, escaladas e operadas.

#### Contêineres x Máquinas Virtuais

##### VM
- Carrega todo o SO
- O tamanho é em torno de gigabytes
- A inicialização demora(por conta de carregar todo SO)
- A consistência varia entre ambientes

##### Contêiner
- Usa o SO do host
- O tamanho é de megabytes
- Inicialização mais rápida
- A mesma imagem para todos os ambientes

#### Serverless
Não significa ausencia de servidor, mas sim que a gestão de infraestrutura é totalmente abstraída do dev. Os servidores são gerenciados pelo Player.

#### Do código ao contêiner em produção
1. O time escreve o código e faz o Dockerfile
2. Pipeline constrói a imagem descrita
3. A imagem é publicada
4. O orquestrador recupera a imagem e colocar o contêiner para executar
5. A mesma imagem chega aos diferentes ambientes

#### Orquestração

##### Conceitos essenciais
- Estado desejado: declara a quantidade de cópias que o orquestrador mantém

- Verificação de saúde: conteiner que não responde é trocado

- Escala automática: mais cópias no disco

##### Por que orquestrar?
- Definir em qual máquina cada contêiner deve rodar.
- Substituir automaticamente um contêiner falho.
- Publicar novas versões sem tirar o sistema do ar.
- Aumentar ou reduzir réplicas conforme a demanda.

##### Os cinco pilares de Cloud-Native

- Conteiners: empacota a aplicação com tudo que precisa

- Orquestração: gerencia continuamente os conteiners

- Serviços desacoplados: permite que partes evoluam com maior independência

- Automação de DEVOPS: automatiza entrega e infraestrutura

- Observabilidade: entende o que acontece dentro do sistema em tempo real

#### DevOps

![DevOps](imgs/devops.jpg)

É apresentado como uma forma de trabalhar(uma cultura), e nao uma ferramente ou um cargo. A mudança central é aproximar construção de operação do software, reduzir atividades manuais e tratar falhas como aprendizado.

- O mesmo time constrói e sustenta o que colocou no ar
- A infraestrutura é descrita como código e versionada
- Falhas são usadas para aprendizado
- Time maduros conseguem entregar várias vezes no dia. Reduzir o tempo entre o commit e produção e se recuperar rapidamente quando algo quebra.

##### CI/CD
Pipeline em 6 passos

1. Envia o código para o github
2. O pipeline compila e roda testes
3. Verificações de qualidade e segurança
4. A imagem é publicada no registro
5. Deploy em homologação
6. Deploy para produção

##### Resiliência
Toda peça vai falhar algum dia. A pergunta é se o sistema cai junto

- Redundância: nunca uma única cópia de algo crítico
- Isolamento: separar recursos para que um problema não consuma tudo
- Recuperação automática: substituir o que quebrou sem depender de gente
- Engenharia do caos: provocar falhas de propósito para encontrar fragilidades antes do cliente]


