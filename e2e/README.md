# Testes E2E — Minhas Finanças

Testes end-to-end com Playwright. Testam o frontend React no navegador de verdade, simulando o comportamento do usuário.

## Pré-requisitos

- Node.js 18+ ou Bun
- A API rodando em `http://localhost:5000`
- O frontend rodando em `http://localhost:5173`

## Instalação

```bash
cd ExameDesenvolvedorDeTestes/tests/e2e
npm install
npx playwright install chromium
```

## Rodando os testes

**Antes de rodar**, suba a aplicação:

```bash
# Terminal 1 — API
cd ExameDesenvolvedorDeTestes/ExameDesenvolvedorDeTestes/api
dotnet run --project MinhasFinancas.API

# Terminal 2 — Frontend
cd ExameDesenvolvedorDeTestes/ExameDesenvolvedorDeTestes/web
bun run dev
```

**Rodando os testes:**

```bash
# Modo headless (sem abrir o navegador)
npm test

# Modo headed (abre o navegador — bom para ver o que está acontecendo)
npm run test:headed

# Interface visual do Playwright
npm run test:ui

# Ver relatório HTML após rodar
npm run test:report
```

## Estrutura dos testes

```
tests/
├── support/
│   └── helpers.ts              ← funções utilitárias reutilizáveis
├── navigation.spec.ts          ← smoke tests de navegação
├── pessoas.spec.ts             ← CRUD de pessoas no browser
├── categorias.spec.ts          ← cadastro de categorias no browser
├── transacoes.spec.ts          ← cadastro de transações no browser
└── regras-negocio.spec.ts      ← regras de negócio visíveis no frontend
```

## O que é testado

| Arquivo | O que testa |
|---|---|
| `navigation.spec.ts` | Todas as páginas carregam sem erro |
| `pessoas.spec.ts` | Criar pessoa, validação de campos, data no futuro |
| `categorias.spec.ts` | Criar categoria, seleção de finalidade, validação |
| `transacoes.spec.ts` | Abrir formulário, validações, colunas da tabela |
| `regras-negocio.spec.ts` | Aviso de menor de idade, acessibilidade |

## Regras de negócio cobertas no frontend

O `TransacaoForm.tsx` implementa a seguinte lógica:

```typescript
const isMinor = selectedPessoa && selectedPessoa.idade < 18;

if (isMinor && data.tipo === TipoTransacao.Receita) {
  toast.error("Menores de 18 anos não podem registrar receitas.");
  return;
}
```

Os testes E2E verificam que essa lógica está funcionando no navegador.
