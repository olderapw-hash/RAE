// Layout compartilhado do painel /admin (Fase 1 da nova arquitetura).
//
// Estrutura:
//   ┌─────────────────────────────────────────┐
//   │ Header global (logo · nome · servidor) │
//   ├─────────┬───────────────────────────────┤
//   │ Sidebar │ <Outlet />                    │
//   │ (nav)   │                               │
//   └─────────┴───────────────────────────────┘
//
// A sidebar agrupa as 6 grandes áreas do painel:
//   - Personagens Iniciais   (templates, kits, catálogo, backups)
//   - Personagens Reais      (busca/edição, histórico, restore)
//   - Correio & Recompensas  (placeholder Fase 2)
//   - Eventos                (placeholder Fase 2)
//   - Operação do Servidor   (placeholder Fase 2)
//   - Segurança              (membros, auditoria, configurações)
//
// Nada aqui faz fetch novo: cada subpágina usa os hooks/contextos
// já existentes (useClsconfig, useServerPermissions, etc).
import { Link, NavLink, Outlet, useLocation } from "react-router-dom";
import {
  Boxes,
  CalendarDays,
  ChevronDown,
  Gauge,
  Globe,
  Key,
  LogOut,
  Settings,
  Shield,
  ShieldCheck,
  UserCog,
  Users as UsersIcon,
  Wand2,
} from "lucide-react";
import { useAuth } from "@/hooks/useAuth";
import { useAppSettings } from "@/hooks/useAppSettings";
import { canUseDirectVpsApi } from "@/lib/gamePortalApi";
import { useServers } from "@/hooks/useServers";
import { useServerPermissions } from "@/hooks/useServerPermissions";
import { PendingInvitesBanner } from "@/components/PendingInvitesBanner";
import { TrialBanner } from "@/components/TrialBanner";
import { InstallerUpdateBanner } from "@/components/InstallerUpdateBanner";
import { ProBadge } from "@/components/ProBadge";
import { useInstallerRelease } from "@/hooks/useInstallerRelease";
import { Download } from "lucide-react";
import {
  Sidebar,
  SidebarContent,
  SidebarGroup,
  SidebarGroupContent,
  SidebarMenu,
  SidebarMenuItem,
  SidebarProvider,
  SidebarTrigger,
  useSidebar,
} from "@/components/ui/sidebar";
import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from "@/components/ui/collapsible";
import { cn } from "@/lib/utils";
import { useEffect, useState } from "react";
import gmCommanderIcon from "@/assets/gm-commander-icon.png";
import { ServerSetupTutorial } from "@/components/admin/ServerSetupTutorial";
import { AdminThemeProvider, useAdminTheme } from "@/hooks/useAdminTheme";
import { AdminThemeToggle } from "@/components/admin/layout/AdminThemeToggle";
import { OperatorPermissionsProvider } from "@/hooks/useOperatorPermissions";

const GmCommanderIcon = ({ className }: { className?: string }) => (
  <img src={gmCommanderIcon} alt="" className={cn("object-contain", className)} />
);

interface NavChild {
  to: string;
  label: string;
  end?: boolean;
}

interface NavSection {
  id: string;
  label: string;
  icon: React.ComponentType<{ className?: string }>;
  basePath: string;
  children: NavChild[];
  /** Esconde a seção se essa permissão não existir. `undefined` = sempre mostra. */
  requirePermission?:
    | "manage_members"
    | "view_audit"
    | "manage_servers";
  /** Marca como "em breve" — visual diferente. */
  comingSoon?: boolean;
  /** Marca como recurso pago — exibe badge PRO no modo trial. */
  proInTrial?: boolean;
}

const SECTIONS: NavSection[] = [
  {
    id: "control-center",
    label: "Central de Controle",
    icon: Gauge,
    basePath: "/admin/control-center",
    children: [
      { to: "/admin/control-center", label: "Dashboard NOC", end: true },
      { to: "/admin/server", label: "Operação (start/stop)", end: true },
      { to: "/admin/server/instances", label: "Instâncias" },
      { to: "/admin/server/logs", label: "Logs" },
      { to: "/admin/server/messages", label: "Mensagens & manutenção" },
      { to: "/admin/server/rates", label: "Rates (EXP/drop)" },
      { to: "/admin/server/portal", label: "Portal de cadastro" },
      { to: "/admin/server/public-news", label: "Noticias do site" },
      { to: "/admin/server/actions", label: "Export" },
      { to: "/admin/server/history", label: "Histórico" },
      { to: "/admin/database", label: "Banco MySQL do jogo" },
    ],
  },
  {
    id: "templates",
    label: "Personagens Iniciais",
    icon: UsersIcon,
    basePath: "/admin/templates",
    children: [
      { to: "/admin/templates", label: "Editor de templates", end: true },
      { to: "/admin/templates/kits", label: "Kits iniciais" },
      { to: "/admin/templates/catalogo", label: "Catálogo de itens" },
      { to: "/admin/templates/backups", label: "Backups" },
    ],
  },
  {
    id: "roles",
    label: "Personagens Reais",
    icon: UserCog,
    basePath: "/admin/roles",
    proInTrial: true,
    children: [
      { to: "/admin/roles", label: "Buscar / editar", end: true },
      { to: "/admin/roles/historico", label: "Histórico" },
      { to: "/admin/roles/backups", label: "Backups & restore" },
    ],
  },
  // ⚠️ Correio & Recompensas removido: envio de item/gold agora vive
  // exclusivamente em GM Commander → Compensação. Templates e histórico
  // continuam acessíveis pelas rotas /admin/mail/templates e /admin/mail/history
  // (atalhos dentro do GM Commander), mas sem entrada paralela na sidebar.
  {
    id: "events",
    label: "Eventos",
    icon: CalendarDays,
    basePath: "/admin/events",
    proInTrial: true,
    children: [
      { to: "/admin/events/rank-pvp", label: "Rank PvP" },
      { to: "/admin/events/hourly-gold", label: "Hora logada" },
      { to: "/admin/events/promo-codes", label: "Codigos premiados" },
      { to: "/admin/events/redemption", label: "Resgate no chat (!ferias)" },
      { to: "/admin/events/player-store", label: "Loja do jogador" },
      { to: "/admin/events/auction", label: "Casa de Leiloes" },
      { to: "/admin/events/arena-pvp", label: "Arena PvP" },
      { to: "/admin/events/ingame", label: "Eventos ingame" },
    ],
  },
  {
    id: "gm",
    label: "cOMANDOS gm",
    icon: GmCommanderIcon,
    basePath: "/admin/gm",
    proInTrial: true,
    children: [
      { to: "/admin/gm", label: "Painel operacional", end: true },
    ],
  },
  {
    id: "operators",
    label: "Gestão de Operadores",
    icon: UserCog,
    basePath: "/admin/operators",
    requirePermission: "manage_servers",
    children: [{ to: "/admin/operators", label: "Gerenciar operadores", end: true }],
  },
  {
    id: "security",
    label: "Segurança",
    icon: Shield,
    basePath: "/admin/security",
    proInTrial: true,
    children: [
      { to: "/admin/security", label: "Visão geral", end: true },
      // ⚠️ "Moderação" removida: kick/ban/unban/mute estão em GM Commander → Moderação.
      { to: "/admin/security/history", label: "Histórico" },
      { to: "/admin/members", label: "Membros & permissões" },
      { to: "/admin/audit", label: "Auditoria" },
      { to: "/admin/security/settings", label: "Configurações" },
    ],
  },
];

/**
 * Seções exclusivas do superadmin — configuração da plataforma/site,
 * separadas das seções operacionais do servidor pra não misturar.
 */
const SUPERADMIN_SECTIONS: NavSection[] = [
  {
    id: "site",
    label: "Site (Landing)",
    icon: Globe,
    basePath: "/admin/site",
    children: [{ to: "/admin/site", label: "Editar conteúdo", end: true }],
  },
  {
    id: "installer",
    label: "Installer / Releases",
    icon: Download,
    basePath: "/admin/installer",
    children: [
      { to: "/admin/installer", label: "API / Installer", end: true },
      { to: "/admin/installer/orphea", label: "Atualizações do Orphea Core" },
    ],
  },
  {
    id: "licenses",
    label: "Licenças",
    icon: Key,
    basePath: "/admin/licenses",
    children: [
      { to: "/admin/licenses", label: "Gerenciar licenças", end: true },
      { to: "/admin/licenses/devices", label: "Dispositivos autorizados" },
      { to: "/admin/licenses/accounts", label: "Contas do Orphea Core" },
    ],
  },
];

export const AdminLayout = () => {
  return (
    <AdminThemeProvider>
      <AdminLayoutShell />
    </AdminThemeProvider>
  );
};

const AdminLayoutShell = () => {
  const { resolved } = useAdminTheme();

  return (
    <SidebarProvider defaultOpen>
      <div
        className={cn(
          "adminlte-shell adminlte-app-wrapper",
          resolved === "dark" ? "adminlte-theme-dark" : "adminlte-theme-light",
        )}
      >
        <AdminNavSidebar />
        <div className="adminlte-app-main">
          <PendingInvitesBanner />
          <TrialBanner />
          <InstallerUpdateBanner />
          <AdminTopBar />
          <main className="adminlte-content-wrapper">
            <OperatorPermissionsProvider>
              <Outlet />
            </OperatorPermissionsProvider>
            <ServerSetupTutorial />
          </main>
          <AdminFooter />
        </div>
      </div>
    </SidebarProvider>
  );
};

const AdminFooter = () => {
  const { settings } = useAppSettings();
  const text = settings.footer_text?.trim() || "Desenvolvido por:";
  const label = settings.footer_link_label?.trim() || "Sath~";
  const url = settings.footer_link_url?.trim() || "https://discord.gg/lovable-dev";

  return (
    <footer className="adminlte-footer">
      <span>{text}</span>{" "}
      <a href={url} target="_blank" rel="noopener noreferrer">
        {label}
      </a>
    </footer>
  );
};

/* -------------------------------------------------------------------------- */
/* Sidebar                                                                    */
/* -------------------------------------------------------------------------- */

const AdminNavSidebar = () => {
  const { state } = useSidebar();
  const collapsed = state === "collapsed";
  const { can } = useServerPermissions();
  const { isSuperadmin } = useAuth();
  const { settings } = useAppSettings();

  const sections = SECTIONS.filter((s) => {
    if (!s.requirePermission) return true;
    if (isSuperadmin) return true;
    return can(s.requirePermission);
  });

  const brandInitial = (settings.server_name?.trim()?.[0] ?? "A").toUpperCase();

  return (
    <Sidebar collapsible="icon" className="border-0">
      <SidebarContent className="adminlte-sidebar-scroll flex flex-col">
        <div className="adminlte-brand">
          {settings.logo_url ? (
            <img src={settings.logo_url} alt="" className="adminlte-brand-logo object-cover" />
          ) : (
            <div className="adminlte-brand-logo">{brandInitial}</div>
          )}
          {!collapsed && (
            <div className="adminlte-brand-text">
              <strong>{settings.server_name || "Orphea Core"}</strong>
              <small>Painel operacional · PW</small>
            </div>
          )}
        </div>
        {sections.map((section) => (
          <NavSectionGroup key={section.id} section={section} collapsed={collapsed} />
        ))}

        {isSuperadmin && (
          <>
            {!collapsed && <div className="adminlte-platform-label">Plataforma</div>}
            {SUPERADMIN_SECTIONS.map((section) => (
              <NavSectionGroup key={section.id} section={section} collapsed={collapsed} />
            ))}
          </>
        )}

        <div className="mt-auto border-t border-white/10 p-2">
          <NavLink
            to="/admin/account"
            className={({ isActive }) =>
              cn("adminlte-sidebar-footer-link", isActive && "active", collapsed && "justify-center px-2")
            }
            title="Minha Conta"
          >
            <Settings className="h-4 w-4 shrink-0" />
            {!collapsed && <span>Minha Conta</span>}
          </NavLink>
        </div>
      </SidebarContent>
    </Sidebar>
  );
};

const NavSectionGroup = ({
  section,
  collapsed,
}: {
  section: NavSection;
  collapsed: boolean;
}) => {
  const { isTrial } = useServerPermissions();
  const showProBadge = isTrial && section.proInTrial === true;
  const location = useLocation();
  const isActiveSection =
    location.pathname.startsWith(section.basePath) ||
    section.children.some((c) =>
      c.end ? location.pathname === c.to : location.pathname.startsWith(c.to),
    );
  const [open, setOpen] = useState(isActiveSection);

  // Reabre automaticamente se a rota mudar para dentro deste grupo.
  useEffect(() => {
    if (isActiveSection) setOpen(true);
  }, [isActiveSection]);

  const Icon = section.icon;

  if (collapsed) {
    return (
      <SidebarGroup className="adminlte-nav-section adminlte-nav-section--collapsed">
        <Link
          to={section.children[0]?.to ?? section.basePath}
          title={section.label}
          className={cn(
            "adminlte-nav-section-icon",
            isActiveSection && "is-active",
          )}
        >
          <Icon className="h-4 w-4" />
        </Link>
      </SidebarGroup>
    );
  }

  return (
    <SidebarGroup
      className={cn("adminlte-nav-section", isActiveSection && "is-active", open && "is-open")}
    >
      <Collapsible open={open} onOpenChange={setOpen}>
        <CollapsibleTrigger asChild>
          <button type="button" className="adminlte-nav-section-trigger">
            <span className="adminlte-nav-section-icon-wrap" aria-hidden>
              <Icon className="h-4 w-4" />
            </span>
            <span className="adminlte-nav-section-label">{section.label}</span>
            {section.comingSoon && (
              <span className="adminlte-nav-badge">EM BREVE</span>
            )}
            {showProBadge && <ProBadge />}
            <ChevronDown className="adminlte-nav-section-chevron" aria-hidden />
          </button>
        </CollapsibleTrigger>
        <CollapsibleContent className="adminlte-nav-submenu">
          <SidebarGroupContent className="p-0">
            <SidebarMenu className="gap-0">
              {section.children.map((child) => (
                <SidebarMenuItem key={child.to}>
                  <NavLink
                    to={child.to}
                    end={child.end}
                    className={({ isActive }) =>
                      cn("adminlte-nav-link", isActive && "active")
                    }
                  >
                    {child.label}
                  </NavLink>
                </SidebarMenuItem>
              ))}
            </SidebarMenu>
          </SidebarGroupContent>
        </CollapsibleContent>
      </Collapsible>
    </SidebarGroup>
  );
};

/* -------------------------------------------------------------------------- */
/* Top bar                                                                    */
/* -------------------------------------------------------------------------- */

const AdminTopBar = () => {
  const { user, signOut, isSuperadmin } = useAuth();
  const { settings } = useAppSettings();
  const { active: activeServer } = useServers();
  const { current: currentRelease, hasUpdate } = useInstallerRelease();

  return (
    <header className="adminlte-navbar">
      <div className="adminlte-navbar-left">
        <SidebarTrigger className="-ml-1" />
        <div className="adminlte-navbar-title hidden sm:block">
          <h1>{settings.server_name || "Orphea Core"}</h1>
          <p>Painel de operação · Perfect World</p>
        </div>
      </div>

      <div className="adminlte-navbar-right">
        {canUseDirectVpsApi() && (
          <span className="adminlte-badge adminlte-badge-info hidden sm:inline-flex" title="Chamadas admin vão direto para api_cls.php na VPS">
            VPS direto
          </span>
        )}
        {canUseDirectVpsApi() ? (
          <span
            className="adminlte-badge adminlte-badge-success hidden sm:inline-flex"
            title="Operacao direta nesta VPS (sem Supabase)"
          >
            <span className="h-1.5 w-1.5 shrink-0 rounded-full bg-current" />
            Esta VPS
          </span>
        ) : activeServer ? (
          <Link
            to="/servers"
            className="adminlte-badge adminlte-badge-success max-w-[240px]"
            title={`Servidor ativo: ${activeServer.server_name}\n${activeServer.pw_api_base_url ?? "(sem URL)"}`}
          >
            <span className="h-1.5 w-1.5 shrink-0 rounded-full bg-current" />
            <span className="truncate">{activeServer.server_name}</span>
          </Link>
        ) : (
          <Link
            to="/servers"
            className="adminlte-badge adminlte-badge-danger"
            title="Nenhum servidor ativo — abra Servidores para cadastrar/ativar"
          >
            Sem servidor ativo
          </Link>
        )}

        <AdminThemeToggle />

        <Link
          to="/install"
          className="adminlte-nav-btn adminlte-nav-btn-primary relative"
          title={
            currentRelease
              ? `Installer da API · v${currentRelease.version}${hasUpdate ? " (nova versão!)" : ""}`
              : "Instalar API no servidor"
          }
        >
          <Download className="h-3.5 w-3.5" />
          Install
          {currentRelease && (
            <span className="rounded bg-white/20 px-1 py-0.5 text-[10px] font-mono">
              v{currentRelease.version}
            </span>
          )}
          {hasUpdate && (
            <span className="absolute -right-1 -top-1 h-2.5 w-2.5 rounded-full bg-white ring-2 ring-[hsl(var(--lte-primary))]" />
          )}
        </Link>

        {isSuperadmin && (
          <Link
            to="/admin/users"
            className="adminlte-nav-btn hidden md:inline-flex"
            title="Gestão de usuários (superadmin)"
          >
            <ShieldCheck className="h-3.5 w-3.5" />
            Usuários
          </Link>
        )}
        {user && (
          <span
            className="adminlte-user-chip hidden max-w-[200px] truncate lg:inline-flex"
            title={user.email ?? ""}
          >
            <span className="adminlte-user-avatar" aria-hidden>
              {(user.email?.[0] ?? "A").toUpperCase()}
            </span>
            {user.email}
          </span>
        )}
        <button
          onClick={signOut}
          className="adminlte-nav-btn"
          title="Sair"
        >
          <LogOut className="h-3.5 w-3.5" />
          Sair
        </button>
      </div>
    </header>
  );
};

// Workaround para ESLint que reclama de import não usado de Boxes
void Boxes;
