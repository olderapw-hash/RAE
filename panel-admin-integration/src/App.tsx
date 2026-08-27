import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import { Toaster as Sonner } from "@/components/ui/sonner";
import { Toaster } from "@/components/ui/toaster";
import { TooltipProvider } from "@/components/ui/tooltip";
import { ItemCatalogProvider } from "@/context/ItemCatalogContext";
import { LicenseGate } from "@/components/LicenseGate";
import { AuthProvider } from "@/hooks/useAuth";
import { AppSettingsProvider } from "@/hooks/useAppSettings";
import { ServerPermissionsProvider } from "@/hooks/useServerPermissions";
import { ProtectedRoute } from "@/components/ProtectedRoute";
import { SuperadminRoute } from "@/components/SuperadminRoute";
import { TrialRoute } from "@/components/TrialRoute";
import { AdminLayout } from "@/components/admin/layout/AdminLayout";
import { TrialLayout } from "@/components/trial/TrialLayout";
import TrialTemplatesPage from "./pages/trial/TrialTemplatesPage.tsx";
import AdminUsers from "./pages/AdminUsers.tsx";
import Auth from "./pages/Auth.tsx";
import AuthConfirmed from "./pages/AuthConfirmed.tsx";
import Landing from "./pages/Landing.tsx";
import ServerPortal from "./pages/ServerPortal.tsx";
import GameChangePassword from "./pages/GameChangePassword.tsx";
import { PublicPortalRoutes } from "@/components/portal/PortalLandingGate";
import Pricing from "./pages/Pricing.tsx";
import CheckoutSuccess from "./pages/CheckoutSuccess.tsx";
import Onboarding from "./pages/Onboarding.tsx";
import Servers from "./pages/Servers.tsx";
import Install from "./pages/Install.tsx";
import Audit from "./pages/Audit.tsx";
import Members from "./pages/Members.tsx";
import Invites from "./pages/Invites.tsx";
import NotFound from "./pages/NotFound.tsx";
import ResetPassword from "./pages/ResetPassword.tsx";

// Páginas internas do painel /admin (Fase 1 da nova arquitetura).
import TemplatesPage from "./pages/admin/TemplatesPage.tsx";
import TemplatesKitsPage from "./pages/admin/TemplatesKitsPage.tsx";
import TemplatesCatalogPage from "./pages/admin/TemplatesCatalogPage.tsx";
import TemplatesBackupsPage from "./pages/admin/TemplatesBackupsPage.tsx";
import RolesPage from "./pages/admin/RolesPage.tsx";
import RolesHistoryPage from "./pages/admin/RolesHistoryPage.tsx";
import RolesBackupsPage from "./pages/admin/RolesBackupsPage.tsx";
// MailPage removido da sidebar — envio consolidado em GM Commander.
import MailTemplatesPage from "./pages/admin/MailTemplatesPage.tsx";
import MailHistoryPage from "./pages/admin/MailHistoryPage.tsx";
import EventsPage from "./pages/admin/EventsPage.tsx";
import IngameEventsPage from "./pages/admin/IngameEventsPage.tsx";
import RankPvpPage from "./pages/admin/RankPvpPage.tsx";
import PvpArenaPage from "./pages/admin/PvpArenaPage.tsx";
import HourlyOnlineGoldEventPage from "./pages/admin/HourlyOnlineGoldEventPage.tsx";
import PromoCodesAdminPage from "./pages/admin/PromoCodesAdminPage.tsx";
import ServerOpsPage from "./pages/admin/ServerOpsPage.tsx";
import ControlCenterPage from "./pages/admin/ControlCenterPage.tsx";
import ServerLogsPage from "./pages/admin/ServerLogsPage.tsx";
import ServerActionsPage from "./pages/admin/ServerActionsPage.tsx";
import ServerMessagesPage from "./pages/admin/ServerMessagesPage.tsx";
import ServerHistoryPage from "./pages/admin/ServerHistoryPage.tsx";
import ServerPortalSettingsPage from "./pages/admin/ServerPortalSettingsPage.tsx";
import PlayerStoreSettingsPage from "./pages/admin/PlayerStoreSettingsPage.tsx";
import AuctionHousePage from "./pages/admin/AuctionHousePage.tsx";
import PublicNewsSettingsPage from "./pages/admin/PublicNewsSettingsPage.tsx";
import ServerRatesPage from "./pages/admin/ServerRatesPage.tsx";
import ChatRedemptionPage from "./pages/admin/ChatRedemptionPage.tsx";
import GameDatabasePage from "./pages/admin/GameDatabasePage.tsx";
import InstancesPage from "./pages/admin/InstancesPage.tsx";
import SecurityOverviewPage from "./pages/admin/SecurityOverviewPage.tsx";
// SecurityModerationPage removida — kick/ban/mute consolidados em GM Commander.
import SecurityHistoryPage from "./pages/admin/SecurityHistoryPage.tsx";
import SecuritySettingsPage from "./pages/admin/SecuritySettingsPage.tsx";
import SitePage from "./pages/admin/SitePage.tsx";
import InstallerReleasesPage from "./pages/admin/InstallerReleasesPage.tsx";
import OrpheaUpdatesPage from "./pages/admin/OrpheaUpdatesPage.tsx";
import GmCommanderPage from "./pages/admin/GmCommanderPage.tsx";
import LicensesPage from "./pages/admin/LicensesPage.tsx";
import DevicesPage from "./pages/admin/DevicesPage.tsx";
import LicenseAccountsPage from "./pages/admin/LicenseAccountsPage.tsx";
import OperatorManagementPage from "./pages/admin/OperatorManagementPage.tsx";
import AccountSettingsPage from "./pages/admin/AccountSettingsPage.tsx";
import PrivacyPolicy from "./pages/PrivacyPolicy.tsx";
import TermsOfService from "./pages/TermsOfService.tsx";
import RefundPolicy from "./pages/RefundPolicy.tsx";

// Painel do Jogador (área /jogador) — sessão pela conta do jogo.
import { PlayerArea } from "@/components/player/PlayerArea";
import { PlayerProtectedRoute } from "@/components/player/PlayerProtectedRoute";
import PlayerLogin from "./pages/jogador/PlayerLogin.tsx";
import PlayerRegister from "./pages/jogador/PlayerRegister.tsx";
import PlayerDashboard from "./pages/jogador/PlayerDashboard.tsx";
import PlayerCharacters from "./pages/jogador/PlayerCharacters.tsx";
import PlayerCharacter from "./pages/jogador/PlayerCharacter.tsx";
import PlayerAccount from "./pages/jogador/PlayerAccount.tsx";
import PlayerMarketplace from "./pages/jogador/PlayerMarketplace.tsx";
import PlayerAuction from "./pages/jogador/PlayerAuction.tsx";
import PlayerDonate from "./pages/jogador/PlayerDonate.tsx";
import PlayerStore from "./pages/jogador/PlayerStore.tsx";
import PlayerGoals from "./pages/jogador/PlayerGoals.tsx";
import PlayerRewards from "./pages/jogador/PlayerRewards.tsx";
import PlayerPromoCode from "./pages/jogador/PlayerPromoCode.tsx";
import PlayerFounder from "./pages/jogador/PlayerFounder.tsx";
import PlayerRanking from "./pages/jogador/PlayerRanking.tsx";
import PlayerGuildIcons from "./pages/jogador/PlayerGuildIcons.tsx";
import PlayerLogs from "./pages/jogador/PlayerLogs.tsx";
import MarketplacePw126 from "./pages/marketplace/MarketplacePw126.tsx";
import MarketplaceListingDetail from "./pages/marketplace/MarketplaceListingDetail.tsx";
import {
  PublicDownloadPage,
  PublicNewsDetailPage,
  PublicNewsPage,
  PublicRankingsPage,
  PublicSupportPage,
} from "./pages/public/PublicPages.tsx";

const queryClient = new QueryClient();

/** Modo VPS: chave de licença embutida no build → esconde páginas públicas */
const isVpsMode = !!import.meta.env.VITE_LICENSE_KEY;
/** Portal publico do servidor (cadastro ingame) — ative na VPS com VITE_PUBLIC_PORTAL=true */
const useServerPortal = isVpsMode || import.meta.env.VITE_PUBLIC_PORTAL === "true";

/** Basename opcional do React Router; separado do base de assets do Vite. */
const routerBasePath = import.meta.env.VITE_ROUTER_BASENAME
  ? import.meta.env.VITE_ROUTER_BASENAME.replace(/\/$/, "")
  : "";

const App = () => (
  <QueryClientProvider client={queryClient}>
    <LicenseGate>
    <TooltipProvider>
      <BrowserRouter basename={routerBasePath || undefined}>
        <AuthProvider>
          <AppSettingsProvider>
            <ServerPermissionsProvider>
              <ItemCatalogProvider>
                <Toaster />
                <Sonner />
                <Routes>
                  {/* Modo VPS: portal publico do servidor + cadastro ingame */}
                  {useServerPortal ? (
                    <Route element={<PublicPortalRoutes />}>
                      <Route path="/" element={<ServerPortal />} />
                      <Route path="/noticias" element={<PublicNewsPage />} />
                      <Route path="/noticias/:slug" element={<PublicNewsDetailPage />} />
                      <Route path="/download" element={<PublicDownloadPage />} />
                      <Route path="/rankings" element={<PublicRankingsPage />} />
                      <Route path="/suporte" element={<PublicSupportPage />} />
                      <Route path="/cadastro" element={<Navigate to="/jogador/cadastro" replace />} />
                      <Route path="/alterar-senha" element={<GameChangePassword />} />
                      <Route path="/auth" element={<Auth />} />
                    </Route>
                  ) : (
                    <>
                      <Route path="/" element={<Landing />} />
                      <Route path="/cadastro" element={<Navigate to="/jogador/cadastro" replace />} />
                      <Route path="/alterar-senha" element={<GameChangePassword />} />
                      <Route path="/auth" element={<Auth />} />
                    </>
                  )}
                  <Route path="/auth/confirmed" element={<AuthConfirmed />} />
                  <Route path="/reset-password" element={<ResetPassword />} />
                  <Route path="/pricing" element={isVpsMode ? <Navigate to="/auth" replace /> : <Pricing />} />
                  <Route path="/privacy" element={<PrivacyPolicy />} />
                  <Route path="/terms" element={<TermsOfService />} />
                  <Route path="/refund-policy" element={<RefundPolicy />} />
                  <Route path="/checkout/success" element={<CheckoutSuccess />} />
                  <Route path="/marketplace/pw126" element={<MarketplacePw126 />} />
                  <Route path="/marketplace/pw126/:id" element={<MarketplaceListingDetail />} />
                  <Route
                    path="/onboarding"
                    element={<Navigate to="/admin" replace />}
                  />

                  {/* /admin — layout compartilhado com sidebar lateral.
                      Todas as subpáginas herdam header + sidebar via <Outlet/>. */}
                  <Route
                    path="/admin"
                    element={
                      <ProtectedRoute requireAdmin requireSubscription>
                        <AdminLayout />
                      </ProtectedRoute>
                    }
                  >
                    {/* Landing do /admin → templates (área principal). */}
                    <Route index element={<Navigate to="/admin/templates" replace />} />

                    {/* Personagens Iniciais */}
                    <Route path="templates" element={<TemplatesPage />} />
                    <Route path="templates/kits" element={<TemplatesKitsPage />} />
                    <Route path="templates/catalogo" element={<TemplatesCatalogPage />} />
                    <Route path="templates/backups" element={<TemplatesBackupsPage />} />

                    {/* Personagens Reais */}
                    <Route path="roles" element={<RolesPage />} />
                    <Route path="roles/historico" element={<RolesHistoryPage />} />
                    <Route path="roles/backups" element={<RolesBackupsPage />} />

                    {/* Correio & Recompensas — formulário de envio consolidado em GM Commander.
                        /admin/mail vira atalho. Templates e histórico continuam disponíveis
                        como recursos auxiliares (presets e log de envios). */}
                    <Route path="mail" element={<Navigate to="/admin/gm?tab=compensation" replace />} />
                    <Route path="mail/templates" element={<MailTemplatesPage />} />
                    <Route path="mail/history" element={<MailHistoryPage />} />

                    {/* Eventos — hub com subnavegação. Subsessão inicial: Rank PvP. */}
                    <Route path="events" element={<EventsPage />} />
                    <Route path="events/rank-pvp" element={<RankPvpPage />} />
                    <Route path="events/ingame" element={<IngameEventsPage />} />
                    <Route path="events/hourly-gold" element={<HourlyOnlineGoldEventPage />} />
                    <Route path="events/promo-codes" element={<PromoCodesAdminPage />} />
                    <Route path="events/redemption" element={<ChatRedemptionPage />} />
                    <Route path="events/player-store" element={<PlayerStoreSettingsPage />} />
                    <Route path="events/auction" element={<AuctionHousePage />} />
                    <Route path="events/arena-pvp" element={<PvpArenaPage />} />
                    <Route path="events/gvg" element={<Navigate to="/admin/events/arena-pvp" replace />} />

                    {/* Central de Controle (NOC) — dashboard premium do snapshot. */}
                    <Route path="control-center" element={<ControlCenterPage />} />
                    <Route path="database" element={<GameDatabasePage />} />

                    {/* Operação do Servidor (start/stop/restart + instâncias). */}
                    <Route path="server" element={<ServerOpsPage />}>
                      <Route path="instances" element={<InstancesPage />} />
                      <Route path="logs" element={<ServerLogsPage />} />
                      <Route path="messages" element={<ServerMessagesPage />} />
                      <Route path="rates" element={<ServerRatesPage />} />
                      <Route path="redemption" element={<Navigate to="/admin/events/redemption" replace />} />
                      <Route path="actions" element={<ServerActionsPage />} />
                      <Route path="portal" element={<ServerPortalSettingsPage />} />
                      <Route path="public-news" element={<PublicNewsSettingsPage />} />
                      <Route path="player-store" element={<Navigate to="/admin/events/player-store" replace />} />
                      <Route path="auction" element={<Navigate to="/admin/events/auction" replace />} />
                      <Route path="history" element={<ServerHistoryPage />} />
                    </Route>

                    {/* GM Commander — compensação, moderação e comunicação. */}
                    <Route path="gm" element={<GmCommanderPage />} />
                    <Route path="operators" element={<OperatorManagementPage />} />

                    {/* Segurança v1 — moderação operacional (kick/ban/mute) consolidada em GM Commander. */}
                    <Route path="security" element={<SecurityOverviewPage />}>
                      <Route
                        path="moderation"
                        element={<Navigate to="/admin/gm?tab=moderation" replace />}
                      />
                      <Route path="history" element={<SecurityHistoryPage />} />
                      <Route path="settings" element={<SecuritySettingsPage />} />
                    </Route>

                    {/* Site (landing pública) — apenas superadmin (guard interno). */}
                    <Route
                      path="site"
                      element={
                        <SuperadminRoute>
                          <SitePage />
                        </SuperadminRoute>
                      }
                    />
                    {/* Installer / Releases — apenas superadmin. */}
                    <Route
                      path="installer"
                      element={
                        <SuperadminRoute>
                          <InstallerReleasesPage />
                        </SuperadminRoute>
                      }
                    />
                    <Route path="installer/orphea" element={<SuperadminRoute><OrpheaUpdatesPage /></SuperadminRoute>} />
                    {/* Licenças de instalação — apenas superadmin. */}
                    <Route
                      path="licenses"
                      element={
                        <SuperadminRoute>
                          <LicensesPage />
                        </SuperadminRoute>
                      }
                    />
                    <Route
                      path="licenses/devices"
                      element={
                        <SuperadminRoute>
                          <DevicesPage />
                        </SuperadminRoute>
                      }
                    />
					<Route path="licenses/accounts" element={<SuperadminRoute><LicenseAccountsPage /></SuperadminRoute>} />

                    {/* Conta do usuário */}
                    <Route path="account" element={<AccountSettingsPage />} />

                    {/* Segurança — membros e auditoria (shell AdminLTE). */}
                    <Route path="members" element={<Members />} />
                    <Route path="audit" element={<Audit />} />

                    {/* Gestão de usuários da plataforma — superadmin. */}
                    <Route
                      path="users"
                      element={
                        <SuperadminRoute>
                          <AdminUsers />
                        </SuperadminRoute>
                      }
                    />
                  </Route>

                  {/* /trial — área enxuta para usuários no Free Trial.
                      Só libera edição manual de templates iniciais. */}
                  <Route
                    path="/trial"
                    element={
                      <TrialRoute>
                        <TrialLayout />
                      </TrialRoute>
                    }
                  >
                    <Route index element={<Navigate to="/trial/templates" replace />} />
                    <Route path="templates" element={<TrialTemplatesPage />} />
                  </Route>

                  {/* Aliases legados (links antigos continuam válidos). */}
                  <Route path="/members" element={<Navigate to="/admin/members" replace />} />
                  <Route path="/audit" element={<Navigate to="/admin/audit" replace />} />
                  <Route
                    path="/servers"
                    element={
                      <ProtectedRoute requireAdmin={false}>
                        <Servers />
                      </ProtectedRoute>
                    }
                  />
                  <Route
                    path="/invites"
                    element={
                      <ProtectedRoute requireAdmin={false}>
                        <Invites />
                      </ProtectedRoute>
                    }
                  />
                  <Route path="/install" element={<Install />} />

                  {/* Painel do Jogador — área autenticada pela conta do jogo. */}
                  <Route path="/jogador" element={<PlayerArea />}>
                    <Route path="login" element={<PlayerLogin />} />
                    <Route path="cadastro" element={<PlayerRegister />} />
                    <Route
                      index
                      element={
                        <PlayerProtectedRoute>
                          <PlayerDashboard />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="personagens"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerCharacters />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="personagem/:roleid"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerCharacter />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="marketplace"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerMarketplace />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="leilao"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerAuction />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="doacao"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerDonate />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="loja"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerStore />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="metas"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerGoals />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="recompensas"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerRewards />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="codigo"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerPromoCode />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="fundador"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerFounder />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="ranking"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerRanking />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="guilda"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerGuildIcons />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="logs"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerLogs />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="conta"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerAccount />
                        </PlayerProtectedRoute>
                      }
                    />
                  </Route>

                  {/* Alias quando o SPA esta publicado dentro de /admin. */}
                  <Route path="/admin/jogador" element={<PlayerArea />}>
                    <Route path="login" element={<PlayerLogin />} />
                    <Route path="cadastro" element={<PlayerRegister />} />
                    <Route
                      index
                      element={
                        <PlayerProtectedRoute>
                          <PlayerDashboard />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="personagens"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerCharacters />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="personagem/:roleid"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerCharacter />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="marketplace"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerMarketplace />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="leilao"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerAuction />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="doacao"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerDonate />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="loja"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerStore />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="metas"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerGoals />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="recompensas"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerRewards />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="codigo"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerPromoCode />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="fundador"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerFounder />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="ranking"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerRanking />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="guilda"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerGuildIcons />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="logs"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerLogs />
                        </PlayerProtectedRoute>
                      }
                    />
                    <Route
                      path="conta"
                      element={
                        <PlayerProtectedRoute>
                          <PlayerAccount />
                        </PlayerProtectedRoute>
                      }
                    />
                  </Route>

                  {/* ADD ALL CUSTOM ROUTES ABOVE THE CATCH-ALL "*" ROUTE */}
                  <Route path="*" element={<NotFound />} />
                </Routes>
              </ItemCatalogProvider>
            </ServerPermissionsProvider>
          </AppSettingsProvider>
        </AuthProvider>
      </BrowserRouter>
    </TooltipProvider>
    </LicenseGate>
  </QueryClientProvider>
);

export default App;
