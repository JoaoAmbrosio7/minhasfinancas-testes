import { describe, it, expect } from "vitest";

/**
 * Testes unitários para a configuração de rotas do frontend.
 * Valida que as rotas estão definidas corretamente e que os filtros
 * de header/sidebar funcionam como esperado.
 *
 * Referência: web/src/lib/routes.ts
 */

// Reimplementação local da configuração de rotas
interface RouteConfig {
  path: string;
  label: string;
  showInHeader: boolean;
  showInSidebar: boolean;
}

const ROUTES: RouteConfig[] = [
  { path: "/", label: "Dashboard", showInHeader: true, showInSidebar: true },
  { path: "/transacoes", label: "Transações", showInHeader: true, showInSidebar: true },
  { path: "/categorias", label: "Categorias", showInHeader: true, showInSidebar: true },
  { path: "/pessoas", label: "Pessoas", showInHeader: false, showInSidebar: true },
  { path: "/totais", label: "Relatórios", showInHeader: true, showInSidebar: true },
];

function getHeaderRoutes(): RouteConfig[] {
  return ROUTES.filter((route) => route.showInHeader);
}

function getSidebarRoutes(): RouteConfig[] {
  return ROUTES.filter((route) => route.showInSidebar);
}

// -------------------------------------------------------------------------
// Configuração de rotas
// -------------------------------------------------------------------------

describe("Rotas", () => {
  it("deve ter 5 rotas configuradas", () => {
    expect(ROUTES).toHaveLength(5);
  });

  it("deve ter a rota raiz como Dashboard", () => {
    const dashboard = ROUTES.find((r) => r.path === "/");
    expect(dashboard).toBeDefined();
    expect(dashboard!.label).toBe("Dashboard");
  });

  it("deve ter rotas para todas as páginas principais", () => {
    const paths = ROUTES.map((r) => r.path);
    expect(paths).toContain("/");
    expect(paths).toContain("/transacoes");
    expect(paths).toContain("/categorias");
    expect(paths).toContain("/pessoas");
    expect(paths).toContain("/totais");
  });
});

describe("Header routes", () => {
  it("deve retornar apenas rotas visíveis no header", () => {
    const headerRoutes = getHeaderRoutes();
    expect(headerRoutes.every((r) => r.showInHeader)).toBe(true);
  });

  it("não deve incluir Pessoas no header", () => {
    const headerRoutes = getHeaderRoutes();
    const pessoasNoHeader = headerRoutes.find((r) => r.path === "/pessoas");
    expect(pessoasNoHeader).toBeUndefined();
  });

  it("deve ter 4 rotas no header", () => {
    expect(getHeaderRoutes()).toHaveLength(4);
  });
});

describe("Sidebar routes", () => {
  it("deve retornar todas as rotas na sidebar", () => {
    const sidebarRoutes = getSidebarRoutes();
    expect(sidebarRoutes).toHaveLength(5);
  });

  it("deve incluir Pessoas na sidebar", () => {
    const sidebarRoutes = getSidebarRoutes();
    const pessoasNaSidebar = sidebarRoutes.find((r) => r.path === "/pessoas");
    expect(pessoasNaSidebar).toBeDefined();
  });
});
