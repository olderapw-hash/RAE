import { useCallback, useEffect, useState } from "react";
import { Ban, Laptop, RefreshCw, RotateCcw } from "lucide-react";
import { supabase } from "@/integrations/supabase/client";
import { useToast } from "@/hooks/use-toast";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { PageHeader } from "@/components/admin/ui/PageHeader";

interface LicenseDevice {
  id: number;
  license_id: number;
  device_hash: string;
  device_name: string | null;
  app_version: string | null;
  first_seen_at: string;
  last_seen_at: string;
  revoked_at: string | null;
  client_name: string;
  license_last4: string;
  license_status: string;
  max_devices: number;
}

const fmt = (value: string | null) => value ? new Date(value.replace(" ", "T") + (value.includes("Z") ? "" : "Z")).toLocaleString("pt-BR") : "—";

export default function DevicesPage() {
  const { toast } = useToast();
  const [devices, setDevices] = useState<LicenseDevice[]>([]);
  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState<number | null>(null);

  const api = useCallback(async (action: string, body?: unknown) => {
    let token = "";
    try { token = JSON.parse(localStorage.getItem("orphea_panel_session_v1") || "null")?.token || ""; } catch { /* fallback */ }
    if (!token) token = (await supabase.auth.getSession()).data.session?.access_token || "";
    if (!token) throw new Error("Sessão administrativa expirada.");
    const response = await fetch(`/admin/apicls/orphea_license_api.php?action=${encodeURIComponent(action)}`, {
      method: body ? "POST" : "GET",
      headers: { "Content-Type": "application/json", Authorization: `Bearer ${token}`, "X-Panel-Session": token },
      body: body ? JSON.stringify(body) : undefined,
    });
    const data = await response.json();
    if (!response.ok || !data.ok) throw new Error(data.error || "Falha na API de dispositivos.");
    return data;
  }, []);

  const load = useCallback(async () => {
    setLoading(true);
    try { setDevices((await api("admin-all-devices")).devices || []); }
    catch (error) { toast({ title: "Erro ao carregar dispositivos", description: error instanceof Error ? error.message : String(error), variant: "destructive" }); }
    finally { setLoading(false); }
  }, [api, toast]);

  useEffect(() => { load(); }, [load]);

  const changeState = async (device: LicenseDevice, restore: boolean) => {
    const verb = restore ? "liberar" : "revogar";
    if (!confirm(`Deseja ${verb} o dispositivo ${device.device_name || device.device_hash.slice(0, 12)}?`)) return;
    setBusy(device.id);
    try {
      await api(restore ? "admin-device-restore" : "admin-device-revoke", { id: device.id });
      toast({ title: restore ? "Dispositivo liberado" : "Dispositivo revogado" });
      await load();
    } catch (error) { toast({ title: `Erro ao ${verb}`, description: error instanceof Error ? error.message : String(error), variant: "destructive" }); }
    finally { setBusy(null); }
  };

  return (
    <div className="h-full overflow-auto">
      <div className="mx-auto max-w-7xl space-y-6">
        <PageHeader icon={Laptop} breadcrumbs={[{ label: "Home", href: "/admin/control-center" }, { label: "Licenças", href: "/admin/licenses" }, { label: "Dispositivos" }]} title="Dispositivos autorizados" subtitle="Máquinas vinculadas às licenças do Orphea Core." eyebrow="Superadmin" actions={<Button variant="outline" onClick={load} disabled={loading}><RefreshCw className={`mr-2 h-4 w-4 ${loading ? "animate-spin" : ""}`} />Atualizar</Button>} />
        <Card className="admin-card border-border/60 bg-card/60 backdrop-blur-md">
          <CardHeader><CardTitle className="text-sm font-bold uppercase tracking-wider">Todos os dispositivos</CardTitle><CardDescription>Revogar desconecta o programa na próxima verificação. Liberar restaura o acesso se houver vaga na licença.</CardDescription></CardHeader>
          <CardContent>
            <div className="overflow-x-auto rounded-md border">
              <Table>
                <TableHeader><TableRow><TableHead>Cliente / licença</TableHead><TableHead>Dispositivo</TableHead><TableHead>Versão</TableHead><TableHead>Primeiro acesso</TableHead><TableHead>Último acesso</TableHead><TableHead>Status</TableHead><TableHead className="text-right">Ação</TableHead></TableRow></TableHeader>
                <TableBody>
                  {!loading && devices.length === 0 && <TableRow><TableCell colSpan={7} className="h-28 text-center text-muted-foreground">Nenhum dispositivo ativado.</TableCell></TableRow>}
                  {devices.map((device) => <TableRow key={device.id}>
                    <TableCell><div className="font-semibold">{device.client_name}</div><div className="text-xs text-muted-foreground">••••-{device.license_last4} · licença {device.license_status}</div></TableCell>
                    <TableCell><div>{device.device_name || "Sem nome"}</div><div className="max-w-52 truncate font-mono text-[10px] text-muted-foreground" title={device.device_hash}>{device.device_hash}</div></TableCell>
                    <TableCell>{device.app_version || "—"}</TableCell><TableCell>{fmt(device.first_seen_at)}</TableCell><TableCell>{fmt(device.last_seen_at)}</TableCell>
                    <TableCell><Badge variant={device.revoked_at ? "destructive" : "default"}>{device.revoked_at ? "Revogado" : "Ativo"}</Badge></TableCell>
                    <TableCell className="text-right">{device.revoked_at ? <Button size="sm" variant="outline" disabled={busy === device.id} onClick={() => changeState(device, true)}><RotateCcw className="mr-2 h-3.5 w-3.5" />Liberar</Button> : <Button size="sm" variant="destructive" disabled={busy === device.id} onClick={() => changeState(device, false)}><Ban className="mr-2 h-3.5 w-3.5" />Revogar</Button>}</TableCell>
                  </TableRow>)}
                </TableBody>
              </Table>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
