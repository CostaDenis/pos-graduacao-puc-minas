# Aula 5 - 14/10/2026

- ARN -> CPF do recurso. Todos os recursos tem um ARN própio;

- Serverless: o que há por trás (de sustentação de serviço) não importa;

- Serverless: Blob, SaaS = OneDrive;

- Hospedar site na Cloud depende para quem é direcionado. Sites estáticos simples podem ser armazenados no s3;

## Tópico 1: Bucket/S3

![S3](imgs/s3.jpg)

O S3 surge como um armazenador de objetos.

Para armazenar arquivos de negócio.

O nome do S3/Bucket deve ser único no mundo.

Uma vez deletado, a AWS leva 9 segundos para excluir todos os itens de dentro dele.

Tem níveis de S3 que variam o tempo de acesso por arquivo e por preço.

- Tem classes dentro do S3 que faz a dinâmica do preço;
    - Cada classe tem uma regra;
    - Também tem preço de armazenamento, e de transferências de arquivos (requests);
    - Conforme a classe seja mais barata, menos disponibilidade para ela (no sentido de demorar mais para carregar os arquivos armazenados nessa classe);

- "O S3 não foi feito para albuns de fotos";

- "Usar de forma consciente, a menos que seja privado";

- Life Cycle -> regra para criar um ciclo de vida para para a classe e seus arquivos;
    - Ex: Depois de 30 dias, o arquivo carregado vai para o Deep Archive, e depois de 181 dias o arquivo é deletado;

- É possível criar versionamento do Bucket;

- Mesmo com Bucket privado, é possível disponibilizar os arquivos por forma de URL pré assinada (configura o tempo que fica disponível);

- "Quanto mais rede pública a aplicação possui, maior a chance de sofrer ataques";

- É recomendado criar uma policy para os acessos do seu Bucket;

Exemplo de Policy:
```bash

    {
    "Version": "2012-10-17",
    "Statement": [
        {
        "Sid": "AllowAccessToBucketObjects",
        "Effect": "Allow",
        "Principal": {
            "AWS": "arn:aws:iam::123456789012:role/MinhaRole"
        },
        "Action": [
            "s3:GetObject",
            "s3:PutObject",
            "s3:DeleteObject"
        ],
        "Resource": "arn:aws:s3:::meu-bucket-estudos/*"
        }
    ]
    }

```

- É tranquilamente possível deixar um site (estático, como um institucional) no Bucket. Para isso é necessário entrar nas propriedades e ativar a opção "Static website hosting";

## Tópico 2: O "Quarteto Fantástico de Monitoramento"

![Segurança](imgs/seguranca.jfif)

- <a href="https://maturitymodel.security.aws.dev/en/model/">AWS Security Maturity Model</a>;

- Normalmente os serviços de segurança da AWS consome 1/3 do fatura final da conta. Barato demais pelo tamanho de sua importância.

### CloudTrail - Quem fez o quê?

É o dedo duro da AWS

Registra todas as chamadas de API feitas na sua conta: quem, quando, de onde, o que fez e qual o resultado.

- Tipos de eventos:
    - Management Events: Criar, alterar e deletar recursos. Gratuito (primeira cópia);
    - Data Events: Leitura de objetos no S3, incovações de Lambda etc. Custo adicional;

- Organization Trail: Um único trail que cobre todas as contas da organização. Centralize os logs em um bucket da conta de segurança, com Object Lock.

- CloudTrail Lake: Data Lake gerenciado para consultas SQL nos logs, sem precisar montar Athena + Glue;

- Proteção dos logs: Use SCP para impedir que alguém desabilite o CloudTrail e ative o Log File Validation para detectar adulteração;

- Regra: Log imutável é log confiável;

### AWS Config - Como as coisas mudaram?

O AWS Config registra o ESTADO DE CONFIGURAÇÃO dos recursos ao longo do tempo. É o "Git" da sua infraestrutura: vê o histórico de cada recurso.

- Config Rule: regras que avaliam se os recursos estã em conformidade. Ex: "buckets s3 devem ter criptografia" e "Security Groups não devem ter a porta 22 aberta".

- Conformance Packs: Conjuntos prontos de regras para frameworks como CIS, NIST e PCI DSS. Implantam o copliance de um framework inteiro de uma vez.

- Remediação automática: o Config pode disparar um SSM Automation para corrigir recursos não conformes(ex: reativar a criptografia de um bucket);

- Config vs CloudTrail: o CloudTrail mostra quem fez a ação (log da API). O Config mostra o estado antes e depois(snapshots de configuração). São complementares;

Pacotes de conformidade -> regras.
A AWS já possui pacotes de confromidade, e também é possível criar seu própio template.

### GuardDuty - tem alguém me atacando?

É o serviço de deteccção de ameaças da AWS. Usa ML, threat intelligence e análise comportamental. Ativa com um clique e não exige agentes.

- Fonte de dados: CloudTrail, VPC Flow Logs, DNS Logs, EKS Audit Logs, S3 Data Events e Runtime Monitoring(ECS, EKS e EC2);

- O que detecta: Criptomineração em EC2, chamadas de API vindas de IPs maliciosos, exfiltração de dados do S3, credenciais comprometidas e movimentação lateral;

- Severidade: Os findings(problema de segurança que ele encontra) são classificados em Low, Medium e High. Integre com o EventBridge para alertar no Slack ou PagerDuty os findings High;
    - Ele faz um resumão de todos os pontos de alerta;

- Custo-Benefício: 30 dias de teste gratuito. Depois, cobra pelo volumen de logs analisados, para a maioria das contas é um valor baixo;

Importante: só avisa sobre perigos, mas ele em si por padrão não faz nada para proteger quando houver ataques.

#### Por que não tem anti-virus na Cloud?
Pois a arquitetura do antivirus para esse ambiente é bem mais complexa.

### Inspector - Software vulneráveis?

O Inspector faz análise de vulnerabilidades automática em instâncias EC2, funções Lambda e imagens de contêiner no ECR.

- O que verifica: CVEs conhecidos nos pactoes instalados, exposição de rede (portas abertas) e vulnerabilidades em Lambda;

- Contínuo e automático: Escaneia de novo sempre que um pactoe é instalado ou um CVE é publicado. Não é um scam único!

- SBOM(Software Bill of Materials): gera o inventário completo de dependências. Essencial para responder rápido quando surge uma falha como o Log4Shell;

- No pipeline CI / CD: integre o Inspector ao build e bloqueie o deploy de imagens com vulnerabilidades críticas antes que cheguem à produção;

### Como o quarteto trabalha junto?

- Imagine que alguém que desabilitou a criptografia de um bucket. Cada serviço colabora de uma forma diferente:

    - CloudTrail responde: "Quem desabilitou a criptografia do bucket às 14h32?";

    - Config detecta: "O bucket X estava com criptografia ativa e agora não está" e dispara a remediação automática;

    - GuardDuty alerta: "Chamadas de API incomuns do IP 185.x.x.x: possível credencial comprometida!" (em tempo real);

    - Inspector identifica: "A instância X tem um CVE crítico no pacote OpenSSL" (vulnerabilidade a corrigir);

- Security Hub Centraliza: reúne os findings do quarteto eu um único painel, com socre de conformidade, priorização e automação;