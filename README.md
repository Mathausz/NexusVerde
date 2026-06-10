# NexusVerde-Fiap

## Monitoramento Ambiental Inteligente com Análise de Imagens

### Integrantes

| Nome                           | RM       |
| ------------------------------ | -------- |
| Mathaus Victor Souza Marcelino | RM564146 |
| Luan Peixoto Marins Rocha      | RM562258 |
| Filippo Tolone                 | RM562329 |
| Eduardo Novaes Mollo           | RM561515 |
| Carlos Alberto Guedes Neto     | RM566022 |

---

# Sobre o Projeto

O Nexus Verde é uma plataforma de monitoramento ambiental desenvolvida para auxiliar na identificação de possíveis áreas de degradação ambiental utilizando análise automatizada de imagens.

A solução foi criada com foco em sustentabilidade, preservação ambiental e uso de tecnologia para apoio à tomada de decisão.

O sistema permite o cadastro de regiões monitoradas, armazenamento de imagens, processamento automatizado e geração de alertas ambientais baseados em regras de análise.

---

# Problema

O monitoramento ambiental tradicional pode demandar grande esforço operacional e tempo para identificação de alterações em áreas extensas.

Mudanças na vegetação, áreas queimadas e possíveis regiões de desmatamento muitas vezes exigem análise manual ou ferramentas complexas.

---

# Solução Proposta

O Nexus Verde automatiza parte desse processo através de uma API REST desenvolvida em .NET.

A aplicação recebe imagens ambientais e realiza:

* Divisão da imagem em células;
* Cálculo da cor média de cada região;
* Classificação ambiental automática;
* Cálculo de nível de risco;
* Armazenamento histórico das análises;
* Geração de alertas ambientais.

---

# Principais Funcionalidades

## Regiões Monitoradas

Permite cadastrar áreas de interesse para monitoramento ambiental.

## Fontes Satelitais

Gerenciamento das fontes utilizadas para obtenção de imagens ambientais.

## Imagens Satelitais

Registro e armazenamento das imagens utilizadas para análise.

## Análises Ambientais

Processamento das imagens com classificação automática das áreas analisadas.

## Alertas Ambientais

Geração automática de alertas com base nos resultados obtidos durante as análises.

## Histórico de Monitoramento

Consulta de registros históricos para acompanhamento da evolução das regiões monitoradas.

---

# Tecnologias Utilizadas

## Backend

* ASP.NET Core
* C#
* Entity Framework Core
* Oracle Database
* Swagger / OpenAPI

## Processamento de Imagens

* SixLabors ImageSharp

## Mobile

* React Native
* Expo
* Fetch API

## Ferramentas

* GitHub
* Postman
* Android Studio

---

# Arquitetura da Solução

```mermaid
graph TD

A[Aplicativo Mobile] --> B[API Nexus Verde]

B --> C[Controllers]

C --> D[Services]

D --> E[Repositories]

E --> F[Oracle Database]

D --> G[Processamento de Imagem]

G --> H[Classificação Ambiental]

H --> I[Alertas Ambientais]
```

---

# Fluxo de Funcionamento

```mermaid
flowchart TD

A[Upload de Imagem] --> B[Processamento]

B --> C[Divisão em Células]

C --> D[Cálculo da Cor Média]

D --> E[Classificação]

E --> F[Nível de Risco]

F --> G[Salvar Histórico]

G --> H[Gerar Alerta]
```

---

# Modelo de Dados

```mermaid
erDiagram

REGIOES_MONITORADAS ||--o{ IMAGENS_SATELITAIS : possui

REGIOES_MONITORADAS ||--o{ ANALISES_AMBIENTAIS : possui

ANALISES_AMBIENTAIS ||--o{ ALERTAS_AMBIENTAIS : gera

REGIOES_MONITORADAS {
    int Id
    string Nome
}

IMAGENS_SATELITAIS {
    int Id
    string NomeArquivo
}

ANALISES_AMBIENTAIS {
    int Id
    string NivelRisco
}

ALERTAS_AMBIENTAIS {
    int Id
    string TipoAlerta
}
```

---

# Classificações Ambientais

O sistema realiza classificações baseadas na predominância de cores identificadas na imagem.

| Classificação      | Interpretação                                  |
| ------------------ | ---------------------------------------------- |
| Vegetação Saudável | Área com predominância de vegetação preservada |
| Vegetação Moderada | Área com vegetação intermediária               |
| Solo Exposto       | Possível degradação ou remoção vegetal         |
| Possível Queimada  | Área escurecida compatível com queimadas       |
| Área Indefinida    | Região sem classificação confiável             |

---

# API REST

## Regiões Monitoradas

```http
GET /api/RegioesMonitoradas
POST /api/RegioesMonitoradas
PUT /api/RegioesMonitoradas/{id}
DELETE /api/RegioesMonitoradas/{id}
```

## Fontes Satelitais

```http
GET /api/FontesSatelitais
POST /api/FontesSatelitais
PUT /api/FontesSatelitais/{id}
DELETE /api/FontesSatelitais/{id}
```

## Análises Ambientais

```http
POST /api/AnalisesAmbientais/analisar-imagem
GET /api/AnalisesAmbientais
GET /api/AnalisesAmbientais/{id}
```

## Alertas Ambientais

```http
GET /api/AlertasAmbientais
GET /api/AlertasAmbientais/pendentes
PUT /api/AlertasAmbientais/{id}/resolver
```

---

# Exemplo de Resposta

```json
{
  "totalCelulas": 100,
  "vegetacaoSaudavel": 58,
  "vegetacaoModerada": 22,
  "soloExposto": 15,
  "possivelQueimada": 5,
  "nivelRisco": "Medio",
  "resumo": "A região apresenta predominância de vegetação saudável com pequenas áreas de risco."
}
```

---

# Como Executar

## Clonar Repositório

```bash
git clone <url-do-repositorio>
```

## Restaurar Dependências

```bash
dotnet restore
```

## Executar Migrations

```bash
dotnet ef database update
```

## Executar Projeto

```bash
dotnet run
```

---

# Swagger

Após iniciar a aplicação:

```txt
http://localhost:5170
```

ou

```txt
http://localhost:5170/swagger
```

---

# Testes Realizados

```txt
As imagens precisam ser em pixel, pois, como é um projeto facultativo, não tem como ser realmente com imagens reais. Mas, com cuidado e paciência, dá para ser as imagens de verdade.
```
## Backend

* CRUD completo das entidades
* Integração Oracle
* Migrations
* Swagger
* Processamento de imagens
* Geração de alertas

## Mobile

* Consumo da API via Fetch
* Integração com Android Emulator
* Consulta de dados da API
* Tratamento de erros
* Comunicação HTTP

---

# Diferenciais do Projeto

* Monitoramento ambiental automatizado
* Processamento de imagens
* Arquitetura em camadas
* Persistência em Oracle
* API REST documentada
* Integração Mobile
* Sistema de alertas ambientais
* Histórico de análises

---

# Conclusão

O Nexus Verde demonstra como tecnologias modernas podem ser utilizadas para apoiar iniciativas de preservação ambiental, fornecendo uma plataforma capaz de processar imagens, identificar possíveis riscos ambientais e auxiliar no monitoramento contínuo de regiões de interesse.
