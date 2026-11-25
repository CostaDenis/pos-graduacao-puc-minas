# Aula 6 - 21/10/2026

## Tópico 1: FinOps
Conjunto de boas práticas para diminuir o custo da cloud.

Anatomia do desperdício: Recursos Órfãos, Desperdício invisível e Arquitetura errada.

![FinOps](imgs/finOps.png)

### Checks
- Check 1: EBS
    - Volumes desanexados(armazenamento sem uso)

- Check 2: IPs
    - IPs desanexados. Desde 2024 a AWS cobra por todo IPV4 público

- Check 3: Load Balancer
    - Sem target. Ele cobra apenas por existir e não pela carga de uso dele.

- Check 4: EC2 Stopped
    - Apesar da instância estar desligada, ela ainda pode estar gerando custos, como backup, SSD, IPs etc. O correto é derrubar a instância sem uso para cortar custo.

- Check 5: Bancos ociosos
    - Um RDS parado religa sozinho após 7 dias. Se não for usar, deleta!

- Check 6: Snapshots e AMIs Órfãs
    - Cuidar de backups esquecidos(é uma boa a empresa ter uma boa política de tempo para armazenar backup). Uma boa saída é criar uma DLM(Data lifecycke Manager) para criar e expirar snapshots automaticamente.

- Check 7: VPC e NAT GATEWAYS
    - Cada NAT GATEWAY gera um custo

### Rightsizing
Processo para ajustar seus recursos ao tamanho necessário para a carga de trabalho. Não precisa de uma instância super poderosa se o trabalho a fazer é simples.

<b>Antipadrão</b>-> Dimensionar pelo pior dia(em relação a carga de trabalho), sem observação. Ex: definir a configuração default do X recurso preparado para a Black Friday.

<b>Janela de Observação</b>-> Mínimo de 14 dias.

#### AWS Compute Optimizer
Usa ML para recomendar tamanho e família de EC2, Auto Scaling, EBS, Lambda e Fargate. Classica em Under-provisioned, Over-provisioned e Optimized.

#### Containers(EKS/ECS)
Ajusta dois níveis: os pods(requests/limits) e os nodes.
- VPA: recomenda requests sem aplicar.
- HPA e KEDA: escalam por CPU/memória ou por filas e eventos.
- Karpenter: provisiona nodes sob demanda, com melhor aproveitamente e uso de Spot.


### Schedulers
Processo de desligar recursos/ambientes de trabalho quando não há nenhuma carga de trabalho. Por exemplo: desligar ambiente DEV e QA no horário de fora do  trabalho.
Se usa função Lambda para fazer esse processo.
Desligar fora do expediente economiza cerca de <b>70%</b>

- AWS Instance Scheduler: Solução oficial da AWS. Liga EC2 e RDS das 8h às 19h em dias úteis.

- Auto Scaling Groups: Scheduled actions zeram a capacidade à noite e restauram pela amanhã.

Essa solução deve ser adotada com cuidado, pois pode ter pipelines noturnos, ou testes agendados e devs em outro fuso-horário. É possível oferecer tags de exceção.

### Saving Plans
Fechar um acordo com a AWS. Assim você firma que vai utilizar o serviço por X tempo(de 1 ano a 3 anos), e como recompensa a Amazon oferece um preço reduzido.
"Nunca usar o Saving Plans de <b>instâncias</b>. Dá muito problema".

### Instance Spot
Utilizar a instância de uma máquina que não tem muita adesão do público, e em troca ganha um desconto.
