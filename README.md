# Testes Automatizados — Minhas Finanças

Repositório de testes automatizados para o sistema **Minhas Finanças**, um sistema de controle de gastos residenciais construído com Clean Architecture no backend (.NET 9) e React + TypeScript no frontend.

Este repositório contém **apenas testes** — nenhum código da aplicação foi alterado ou incluído aqui. Qualquer problema encontrado foi documentado na pasta `bugs/`.

---

## Pirâmide de Testes

A estratégia de testes segue a pirâmide clássica: muitos testes unitários na base (rápidos e baratos), testes de integração no meio (validam o fluxo completo com banco real), e poucos testes E2E no topo (simulam o usuário no browser).

```
          ┌───────────┐
          │    E2E     │  Playwright — simula o usuário no browser
         ┌┴───────────┴┐
         │  Integração  │  xUnit + WebApplicationFactory + SQLite
        ┌┴─────────────┴┐
        │ Unitários .NET │  xUnit + Moq + FluentAssertions
       ┌┴───────────────┴┐
       │ Unitários Front  │  Vitest — lógica pura do frontend
       └─────────────────┘
```

| Camada | Tecnologia | Testes | Resultado |
|---|---|---|---|
| Unitários Backend | xUnit, Moq, FluentAssertions | 38 | 38 passando |
| Unitários Frontend | Vitest | 37 | 37 passando |
| Integração | xUnit, WebApplicationFactory, SQLite | 29 | 29 passando |
| E2E | Playwright, Chromium | 27 | 24 passando |
| **Total** | | **131** | **128 passando** |

---

## Setup Inicial

Este repositório contém **apenas os testes**. Para compilar e rodar, ele precisa estar na mesma estrutura de pastas que o código da aplicação:

```
ExameDesenvolvedorDeTestes/
├── ExameDesenvolvedorDeTestes/   ← código da aplicação (fornecido no exame)
│   ├── api/
│   ├── web/
│   └── ...
└── tests/                        ← este repositório
    ├── MinhasFinancas.Tests.Unit/
    ├── MinhasFinancas.Tests.Integration/
    ├── web/
    └── e2e/
```

**Passos:**
1. Clone o código da aplicação na pasta `ExameDesenvolvedorDeTestes/ExameDesenvolvedorDeTestes/`
2. Clone este repositório na pasta `ExameDesenvolvedorDeTestes/tests/`
3. Siga as instruções abaixo para rodar cada tipo de teste

## Como Rodar os Testes

### Pré-requisitos
- .NET 9 SDK (ou superior)
- Node.js 18+
- npm

### Testes Unitários — Backend (.NET)

Esses testes não precisam de banco de dados nem de servidor rodando. São os mais rápidos.

```bash
dotnet test tests/MinhasFinancas.Tests.Unit/MinhasFinancas.Tests.Unit.csproj
```

Para ver o resultado detalhado:
```bash
dotnet test tests/MinhasFinancas.Tests.Unit/MinhasFinancas.Tests.Unit.csproj --logger "console;verbosity=detailed"
```

### Testes Unitários — Frontend (Vitest)

Testam a lógica pura do frontend: formatação de valores, validação de regras de negócio, configuração de rotas.

```bash
cd tests/web
npm install
npx vitest run
```

### Testes de Integração (.NET)

Sobem a API inteira em memória com um banco SQLite temporário. Testam o fluxo completo HTTP → Controller → Service → Repository → Banco.

```bash
dotnet test tests/MinhasFinancas.Tests.Integration/MinhasFinancas.Tests.Integration.csproj
```

### Testes E2E (Playwright)

Abrem um browser real e simulam o comportamento do usuário. Precisam que a API e o frontend estejam rodando.

**1. Suba a API** (em um terminal):
```bash
dotnet run --project ExameDesenvolvedorDeTestes/api/MinhasFinancas.API/MinhasFinancas.API.csproj
```

**2. Suba o frontend** (em outro terminal):
```bash
cd ExameDesenvolvedorDeTestes/web
npm install
npx --package=rolldown-vite vite
```

**3. Rode os testes** (em outro terminal):
```bash
cd tests/e2e
npm install
npx playwright install chromium
npx playwright test
```

Para ver os testes rodando no browser:
```bash
npx playwright test --headed
```

Para ver o relatório HTML após rodar:
```bash
npx playwright show-report
```

---

## Regras de Negócio Testadas

O foco dos testes são as três regras de negócio principais do sistema. Cada regra foi coberta em múltiplas camadas da pirâmide para garantir confiança.

### 1. Menor de idade não pode registrar receitas

A entidade `Pessoa` calcula a idade dinamicamente a partir da data de nascimento. Se a pessoa tem menos de 18 anos, o sistema deve impedir o registro de transações do tipo Receita.

| Camada | Teste | O que valida |
|---|---|---|
| Unitário .NET | `PessoaTests.EhMaiorDeIdade_*` | Cálculo de idade e maioridade |
| Unitário Frontend | `domain.test.ts` — "menor de idade e receita" | Lógica de bloqueio no formulário |
| Integração | `TransacoesIntegrationTests.Create_DeveRetornar500_QuandoMenorDeIdadeTentaRegistrarReceita` | Exceção lançada pela API |
| E2E | `regras-negocio.spec.ts` | Aviso visual no formulário |

### 2. Categoria só pode ser usada conforme sua finalidade

Cada categoria tem uma finalidade: Despesa, Receita ou Ambas. Uma categoria de Despesa não pode ser usada em uma transação de Receita, e vice-versa.

| Camada | Teste | O que valida |
|---|---|---|
| Unitário .NET | `CategoriaTests.PermiteTipo_*` | Método `PermiteTipo()` da entidade |
| Unitário Frontend | `domain.test.ts` — "compatibilidade de categoria" | Lógica de filtro no frontend |
| Integração | `TransacoesIntegrationTests.Create_DeveRetornar500_QuandoCategoriaEhDespesaETipoEhReceita` | Exceção lançada pela API |

### 3. Exclusão de pessoa

Ao excluir uma pessoa, ela deve desaparecer do sistema.

| Camada | Teste | O que valida |
|---|---|---|
| Integração | `PessoasIntegrationTests.Delete_DeveFazerPessoaDesaparecer_AposExclusao` | GET retorna 404 após DELETE |

---

## Bugs Encontrados

Durante o desenvolvimento dos testes, identifiquei três problemas na aplicação. Cada um está documentado em detalhe na pasta `bugs/`.

| ID | Descrição | Severidade | Regra afetada |
|---|---|---|---|
| [BUG-001](bugs/BUG-001.md) | Setter `internal` em `Transacao.Categoria` e `Transacao.Pessoa` impede que testes externos validem as regras de negócio diretamente na entidade | Média | Todas as regras de transação |
| [BUG-002](bugs/BUG-002.md) | EF Core InMemory Provider não suporta as subqueries de agregação usadas em `TotaisQuery.cs`, causando erro 500 em todos os endpoints quando usado nos testes | Baixa | Consultas de totais |
| [BUG-003](bugs/BUG-003.md) | Frontend aponta para `localhost:5000` mas a API roda em `localhost:5135`, impedindo comunicação em ambiente local | Alta | Toda a aplicação |

---

## Estrutura do Repositório

```
tests/
├── README.md                              ← este arquivo
├── nuget.config                           ← fonte de pacotes NuGet
│
├── .github/workflows/
│   └── tests.yml                          ← CI GitHub Actions
│
├── bugs/                                  ← bugs documentados
│   ├── BUG-001.md
│   ├── BUG-002.md
│   └── BUG-003.md
│
├── MinhasFinancas.Tests.Unit/             ← unitários backend (.NET)
│   ├── Domain/
│   │   ├── PessoaTests.cs                 ← idade, maioridade
│   │   ├── CategoriaTests.cs              ← compatibilidade de finalidade
│   │   └── TransacaoTests.cs              ← valores padrão, regras documentadas
│   ├── Application/
│   │   ├── TransacaoServiceTests.cs       ← criação com dados inválidos
│   │   ├── PessoaServiceTests.cs          ← CRUD com mocks
│   │   └── CategoriaServiceTests.cs       ← CRUD com mocks
│   └── ValueObjects/
│       └── DataFilterTests.cs             ← normalização de período
│
├── MinhasFinancas.Tests.Integration/      ← integração (.NET)
│   ├── Support/
│   │   ├── CustomWebApplicationFactory.cs ← factory com SQLite temporário
│   │   └── IntegrationTestBase.cs         ← classe base dos testes
│   └── Api/
│       ├── PessoasIntegrationTests.cs     ← CRUD completo via HTTP
│       ├── CategoriasIntegrationTests.cs  ← cadastro via HTTP
│       └── TransacoesIntegrationTests.cs  ← regras de negócio via HTTP
│
├── web/                                   ← unitários frontend (Vitest)
│   ├── vitest.config.ts
│   ├── package.json
│   ├── formatters.test.ts                 ← formatação de moeda e datas
│   ├── domain.test.ts                     ← regras de negócio no frontend
│   └── routes.test.ts                     ← configuração de rotas
│
└── e2e/                                   ← E2E (Playwright)
    ├── playwright.config.ts
    ├── package.json
    └── tests/
        ├── support/helpers.ts             ← funções utilitárias
        ├── navigation.spec.ts             ← smoke tests de navegação
        ├── pessoas.spec.ts                ← CRUD de pessoas no browser
        ├── categorias.spec.ts             ← cadastro de categorias
        ├── transacoes.spec.ts             ← cadastro de transações
        └── regras-negocio.spec.ts         ← regras de negócio + acessibilidade
```

---

## Justificativa das Escolhas

### Por que separar unitários de backend e frontend?
O backend tem regras de negócio nas entidades e serviços que precisam ser testadas com xUnit e Moq. O frontend tem lógica própria (formatação, validação de formulários, configuração de rotas) que faz mais sentido testar com Vitest, que é a ferramenta nativa do ecossistema React/Vite.

### Por que SQLite em vez de InMemory nos testes de integração?
O EF Core InMemory Provider não suporta subqueries com `Sum()` usadas em `TotaisQuery.cs`. Ao usar InMemory, todos os endpoints retornavam 500 (documentado no BUG-002). A solução foi usar SQLite com arquivo temporário — é o mesmo banco usado em produção e suporta todas as queries. Cada teste recebe um banco isolado que é deletado após a execução.

### Por que os testes de `Transacao` não testam o setter diretamente?
As propriedades `Categoria` e `Pessoa` da entidade `Transacao` possuem setter `internal`, acessível apenas dentro da assembly `MinhasFinancas.Domain` (documentado no BUG-001). Como não podemos alterar o código da aplicação, as regras foram testadas indiretamente nos unitários (via `PermiteTipo()` e `EhMaiorDeIdade()`) e diretamente nos testes de integração (via HTTP).

### Por que Playwright e não Cypress?
O exame especificou Playwright como tecnologia obrigatória para testes E2E.

### Por que usar `WebApplicationFactory` nos testes de integração?
É a abordagem recomendada pela Microsoft para testes de integração em ASP.NET Core. Sobe a API inteira em memória sem precisar de um servidor externo, permitindo testar o pipeline completo (middleware, DI, controllers, serviços, repositórios, banco).

---

## Ferramentas Utilizadas

| Ferramenta | Uso |
|---|---|
| xUnit | Framework de testes .NET |
| Moq | Mocking de dependências nos unitários |
| FluentAssertions | Assertions legíveis e expressivas |
| WebApplicationFactory | Testes de integração ASP.NET Core |
| SQLite | Banco de dados isolado para integração |
| Vitest | Testes unitários do frontend |
| Playwright | Testes E2E no browser |
| GitHub Actions | CI/CD automatizado |
