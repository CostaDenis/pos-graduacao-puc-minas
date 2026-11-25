# Aula 3 - 30/09/2026

![VPC](imgs/vpc.png)

## Tópico 1: VPC(Virtual Private Cloud)
A VPC é sua própria nuvem privada, isolada logicamente das redes de outros clientes

- Bloco CIDR: DEfine quantos IPs a VPC terá.
- Multi-AZ: A VPC abrange todas as AZs da região; as subnets ficam em cada AZ.
- Default VPC: toda conta já vem com uma VPC. É bom para testes, para para produção não. É mais vantagem criar uma do zero.

- Componentes principais da VPC: 
- Subnets
- Route Tables
- Internet Gateway e Nat Gateway 
- Security Groups e NACLs

A AWS recomenda criar VPCs distintas para produção e homologação
## Tópico 2: Subnets
As subnets segmentam a VPC em zonas com regras de acessos distintas. O que torna uma subnet pública ou privada é a tabela da rota

- Subnet pública: possui rota para o Internet Gateway(para Application Load Balancer, Bastion Host e NAT Gateway)

- Subnet privada: sem rota direta para internet (para EC2 de aplicação, RDS, ElastiCache e tarefas ECS)

- CIDR das subnets: É uma subdivisão do bloco da VPC. Exemplo: 10.0.1.0/24 tem 256 IPs, dos quais 251 são utilizáveis.

- Multi-AZ obrigatório: crie pelo menos 2 subnets públicas e 2 privadas, em AZs diferentes

- Regra: BD e aplicações sempre em subnet privada

## Tópico 3: Internet gateway e NAT Gateway
Os gateways controlam o tráfego entre VPC e Internet

- Internet Gateway: permite tráfego bidirecional entre subnets públicas e internet

- Nat Gateway: premite que subnets privadas acessem a internet
    - sempre fica na subnet publica

- Elastic Ip: o NAT Gateway usa um ip público

- Custo: cerca de $32/mes por Nat Gateway

## Tópico 4: Route Tables
Decidem para onde o tráfego vai, dentro e fora da VPC

- Cada subnet tem uma Route Table: Se você não associar nenhuma, a subnet usa a Main Route Table (cuidado!)