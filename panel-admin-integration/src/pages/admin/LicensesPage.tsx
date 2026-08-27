import { useEffect, useState, lazy, Suspense } from "react";
import {
  Copy,
  Eye,
  EyeOff,
  Key,
  MoreHorizontal,
  Pencil,
  Plus,
  RefreshCw,
  Shield,
  Terminal,
  Trash2,
} from "lucide-react";
import { supabase } from "@/integrations/supabase/client";
import { useAuth } from "@/hooks/useAuth";
import { useToast } from "@/hooks/use-toast";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { PageHeader } from "@/components/admin/ui/PageHeader";

interface License {
  id: number;
  license_key?: string;
  license_last4: string;
  vps_activation_token?: string | null;
  client_name: string;
  client_email: string | null;
  plan: string;
  status: "active" | "expired" | "revoked" | "suspended";
  expires_at: string | null;
  activated_at: string | null;
  vps_ip?: string | null;
  notes: string | null;
  price_paid?: number | null;
  payment_method?: string | null;
  created_by?: string;
  created_at: string;
  updated_at: string;
  max_devices: number;
  devices_in_use: number;
}

type LicenseForm = {
  client_name: string;
  client_email: string;
  plan: string;
  status: string;
  expires_at: string;
  vps_ip: string;
  notes: string;
  price_paid: string;
  payment_method: string;
  max_devices: string;
};

const EMPTY_FORM: LicenseForm = {
  client_name: "",
  client_email: "",
  plan: "pro",
  status: "active",
  expires_at: "",
  vps_ip: "",
  notes: "",
  price_paid: "",
  payment_method: "pix",
  max_devices: "1",
};

const AdminFilesSection = lazy(() => import("@/components/admin/AdminFilesSection"));

const STATUS_MAP: Record<string, { label: string; variant: "default" | "secondary" | "destructive" | "outline" }> = {
  active: { label: "Ativa", variant: "default" },
  expired: { label: "Expirada", variant: "secondary" },
  revoked: { label: "Revogada", variant: "destructive" },
  suspended: { label: "Suspensa", variant: "outline" },
};

const fmt = (d: string | null) =>
  d ? new Date(d).toLocaleDateString("pt-BR") : "—";

const copyText = async (value: string): Promise<boolean> => {
  try {
    if (navigator.clipboard?.writeText) {
      await navigator.clipboard.writeText(value);
      return true;
    }
  } catch { /* HTTP por IP não disponibiliza a Clipboard API. */ }
  const field = document.createElement("textarea");
  field.value = value;
  field.style.position = "fixed";
  field.style.opacity = "0";
  document.body.appendChild(field);
  field.focus();
  field.select();
  let copied = false;
  try { copied = document.execCommand("copy"); } catch { copied = false; }
  field.remove();
  return copied;
};

export default function LicensesPage() {
  const { user } = useAuth();
  const { toast } = useToast();
  const [licenses, setLicenses] = useState<License[]>([]);
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<License | null>(null);
  const [form, setForm] = useState<LicenseForm>(EMPTY_FORM);
  const [saving, setSaving] = useState(false);
  const [visibleKeys, setVisibleKeys] = useState<Set<string>>(new Set());
  const [issuedKey, setIssuedKey] = useState("");

  const api = async (action: string, options: RequestInit = {}) => {
    let accessToken = "";
    try {
      const local = JSON.parse(localStorage.getItem("orphea_panel_session_v1") || "null");
      accessToken = typeof local?.token === "string" ? local.token : "";
    } catch { /* tenta a sessão Supabase abaixo */ }
    if (!accessToken) {
      const { data } = await supabase.auth.getSession();
      accessToken = data.session?.access_token || "";
    }
    if (!accessToken) throw new Error("Sessão administrativa expirada.");
    const response = await fetch(`/admin/apicls/orphea_license_api.php?action=${encodeURIComponent(action)}`, {
      ...options,
      headers: { "Content-Type": "application/json", Authorization: `Bearer ${accessToken}`, "X-Panel-Session": accessToken, ...(options.headers ?? {}) },
    });
    const payload = await response.json();
    if (!response.ok || !payload.ok) throw new Error(payload.error || "Falha na API de licenças.");
    return payload;
  };

  const fetchLicenses = async () => {
    setLoading(true);
    try {
      const data = await api("admin-list");
      setLicenses(data.licenses as License[]);
    } catch (error) {
      toast({ title: "Erro ao carregar licenças", description: error instanceof Error ? error.message : String(error), variant: "destructive" });
    }
    setLoading(false);
  };

  useEffect(() => {
    fetchLicenses();
  }, []);

  const openCreate = () => {
    setEditing(null);
    setForm(EMPTY_FORM);
    setDialogOpen(true);
  };

  const openEdit = (lic: License) => {
    setEditing(lic);
    setForm({
      client_name: lic.client_name,
      client_email: lic.client_email ?? "",
      plan: lic.plan,
      status: lic.status,
      expires_at: lic.expires_at ? lic.expires_at.slice(0, 10) : "",
      vps_ip: lic.vps_ip ?? "",
      notes: lic.notes ?? "",
      price_paid: lic.price_paid?.toString() ?? "",
      payment_method: lic.payment_method ?? "pix",
      max_devices: String(lic.max_devices ?? 1),
    });
    setDialogOpen(true);
  };

  const handleSave = async () => {
    if (!form.client_name.trim()) {
      toast({ title: "Nome do cliente é obrigatório", variant: "destructive" });
      return;
    }
    setSaving(true);

    const payload = {
      client_name: form.client_name.trim(),
      client_email: form.client_email.trim() || null,
      plan: form.plan,
      status: form.status as License["status"],
      expires_at: form.expires_at ? new Date(form.expires_at + "T23:59:59Z").toISOString() : null,
      vps_ip: form.vps_ip.trim() || null,
      notes: form.notes.trim() || null,
      price_paid: form.price_paid ? parseFloat(form.price_paid) : null,
      payment_method: form.payment_method || null,
      max_devices: Math.max(1, Math.min(100, Number.parseInt(form.max_devices, 10) || 1)),
    };

    if (editing) {
      const error = await api("admin-update", {
        method: "POST",
        body: JSON.stringify({ id: editing.id, ...payload }),
      }).then(() => null).catch((e) => e as Error);
      if (error) {
        toast({ title: "Erro ao atualizar", description: error.message, variant: "destructive" });
      } else {
        toast({ title: "Licença atualizada" });
      }
    } else {
      let createdKey = "";
      const error = await api("admin-create", { method: "POST", body: JSON.stringify(payload) })
        .then(async (created) => {
          createdKey = created.license_key;
          setIssuedKey(createdKey);
        })
        .catch((e) => e as Error);
      if (error) {
        toast({ title: "Erro ao criar", description: error.message, variant: "destructive" });
      } else {
        toast({ title: "Licença criada com sucesso", description: `Chave: ${createdKey}` });
      }
    }

    setSaving(false);
    setDialogOpen(false);
    fetchLicenses();
  };

  const handleDelete = async (id: number) => {
    if (!confirm("Tem certeza que deseja excluir esta licença?")) return;
    await api("admin-delete", { method: "POST", body: JSON.stringify({ id }) });
    toast({ title: "Licença removida" });
    fetchLicenses();
  };

  const handleRegenerateKey = async (id: number) => {
    if (!confirm("Gerar uma nova chave? A chave anterior deixará de ativar novos dispositivos.")) return;
    try {
      const data = await api("admin-regenerate-key", { method: "POST", body: JSON.stringify({ id }) });
      const key = String(data.license_key || "");
      setIssuedKey(key);
      toast({ title: "Nova chave gerada", description: `Chave: ${key}` });
      fetchLicenses();
    } catch (error) {
      toast({ title: "Erro ao gerar nova chave", description: error instanceof Error ? error.message : String(error), variant: "destructive" });
    }
  };

  const toggleKeyVisibility = (id: number) => {
    setVisibleKeys((prev) => {
      const next = new Set(prev);
      const key = String(id);
      if (next.has(key)) next.delete(key);
      else next.add(key);
      return next;
    });
  };

  const copyKey = (key: string) => {
    copyText(key);
    toast({ title: "Chave copiada!" });
  };

  const setField = (k: keyof LicenseForm, v: string) =>
    setForm((f) => ({ ...f, [k]: v }));

  return (
    <div className="flex h-full flex-col overflow-hidden">
      <div className="px-1 pt-1">
        <PageHeader
          icon={Key}
          breadcrumbs={[
            { label: "Home", href: "/admin/control-center" },
            { label: "Plataforma" },
            { label: "Licenças" },
          ]}
          title="Licenças de Instalação"
          subtitle="Gerencie licenças para venda avulsa do painel"
          eyebrow="Superadmin"
          actions={
            <>
              <Button size="sm" variant="outline" onClick={fetchLicenses} disabled={loading}>
                <RefreshCw className={`mr-1.5 h-3.5 w-3.5 ${loading ? "animate-spin" : ""}`} />
                Atualizar
              </Button>
              <Button size="sm" onClick={openCreate}>
                <Plus className="mr-1.5 h-3.5 w-3.5" />
                Nova Licença
              </Button>
            </>
          }
        />
      </div>

      <div className="flex-1 overflow-auto py-3">
        {licenses.length === 0 && !loading ? (
          <div className="flex flex-col items-center justify-center py-20 text-muted-foreground">
            <Key className="mb-4 h-12 w-12 opacity-30" />
            <p className="text-sm font-semibold">Nenhuma licença criada</p>
            <p className="text-xs">Clique em "Nova Licença" para começar.</p>
          </div>
        ) : (
          <div className="rounded-lg border border-border bg-card/60 overflow-hidden">
            <Table>
              <TableHeader>
                <TableRow className="text-xs uppercase tracking-wider">
                  <TableHead>Cliente</TableHead>
                  <TableHead>Plano</TableHead>
                  <TableHead>Status</TableHead>
                  <TableHead>Chave</TableHead>
                  <TableHead>Token VPS</TableHead>
                  <TableHead>Validade</TableHead>
                  <TableHead>Dispositivos</TableHead>
                  <TableHead>VPS</TableHead>
                  <TableHead>Valor</TableHead>
                  <TableHead className="w-10" />
                </TableRow>
              </TableHeader>
              <TableBody>
                {licenses.map((lic) => {
                  const st = STATUS_MAP[lic.status] ?? STATUS_MAP.active;
                  const keyVisible = visibleKeys.has(String(lic.id));
                  return (
                    <TableRow key={lic.id} className="text-xs">
                      <TableCell>
                        <div className="font-semibold text-foreground">{lic.client_name}</div>
                        {lic.client_email && (
                          <div className="text-muted-foreground">{lic.client_email}</div>
                        )}
                      </TableCell>
                      <TableCell>
                        <Badge variant="outline" className="uppercase text-[10px]">
                          {lic.plan}
                        </Badge>
                      </TableCell>
                      <TableCell>
                        <Badge variant={st.variant} className="text-[10px]">
                          {st.label}
                        </Badge>
                      </TableCell>
                      <TableCell>
                        <div className="flex items-center gap-1 font-mono text-[10px]">
                          <span className="max-w-[120px] truncate">
                            {lic.license_key ? (keyVisible ? lic.license_key : "••••••••••••••••") : `••••-${lic.license_last4}`}
                          </span>
                          <button
                            onClick={() => toggleKeyVisibility(lic.id)}
                            className="p-0.5 text-muted-foreground hover:text-foreground"
                          >
                            {keyVisible ? <EyeOff className="h-3 w-3" /> : <Eye className="h-3 w-3" />}
                          </button>
                          <button
                            onClick={() => lic.license_key && copyKey(lic.license_key)}
							disabled={!lic.license_key}
                            className="p-0.5 text-muted-foreground hover:text-foreground"
                          >
                            <Copy className="h-3 w-3" />
                          </button>
                        </div>
                      </TableCell>
                      <TableCell>
                        {lic.vps_activation_token ? (
                          <div className="flex items-center gap-1">
                            <Shield className="h-3 w-3 text-primary" />
                            <span className="font-mono text-[10px] max-w-[80px] truncate">
                              {lic.vps_activation_token.slice(0, 12)}...
                            </span>
                            <button
                              onClick={() => {
                                copyText(lic.vps_activation_token!);
                                toast({ title: "Token VPS copiado!" });
                              }}
                              className="p-0.5 text-muted-foreground hover:text-foreground"
                              title="Copiar token"
                            >
                              <Copy className="h-3 w-3" />
                            </button>
                            <button
                              onClick={() => {
                                const cmd = `bash install-apicls-centos7.sh --secret SEU_SECRET --activation-token ${lic.vps_activation_token} --api-src /root/api_cls.php`;
                                copyText(cmd);
                                toast({ title: "Comando de instalação copiado!" });
                              }}
                              className="p-0.5 text-muted-foreground hover:text-foreground"
                              title="Copiar comando de instalação"
                            >
                              <Terminal className="h-3 w-3" />
                            </button>
                          </div>
                        ) : (
                          <span className="text-muted-foreground">—</span>
                        )}
                      </TableCell>
                      <TableCell>{fmt(lic.expires_at)}</TableCell>
                      <TableCell>
						<Badge variant={(lic.devices_in_use ?? 0) >= (lic.max_devices ?? 1) ? "destructive" : "outline"}>
							{lic.devices_in_use ?? 0} / {lic.max_devices ?? 1}
						</Badge>
					  </TableCell>
                      <TableCell className="font-mono text-muted-foreground">
                        {lic.vps_ip || "—"}
                      </TableCell>
                      <TableCell>
                        {lic.price_paid != null
                          ? `R$ ${Number(lic.price_paid).toFixed(2)}`
                          : "—"}
                        {lic.payment_method && (
                          <div className="text-muted-foreground capitalize">{lic.payment_method}</div>
                        )}
                      </TableCell>
                      <TableCell>
                        <DropdownMenu>
                          <DropdownMenuTrigger asChild>
                            <Button size="icon" variant="ghost" className="h-7 w-7">
                              <MoreHorizontal className="h-3.5 w-3.5" />
                            </Button>
                          </DropdownMenuTrigger>
                          <DropdownMenuContent align="end">
                            <DropdownMenuItem onClick={() => openEdit(lic)}>
                              <Pencil className="mr-2 h-3.5 w-3.5" /> Editar
                            </DropdownMenuItem>
                            <DropdownMenuItem onClick={() => handleRegenerateKey(lic.id)}>
                              <Key className="mr-2 h-3.5 w-3.5" /> Regenerar chave
                            </DropdownMenuItem>
                            <DropdownMenuItem
                              className="text-destructive"
                              onClick={() => handleDelete(lic.id)}
                            >
                              <Trash2 className="mr-2 h-3.5 w-3.5" /> Excluir
                            </DropdownMenuItem>
                          </DropdownMenuContent>
                        </DropdownMenu>
                      </TableCell>
                    </TableRow>
                  );
                })}
              </TableBody>
            </Table>
          </div>
        )}

        <Suspense fallback={null}>
          <AdminFilesSection />
        </Suspense>
      </div>

      <Dialog open={issuedKey.length > 0} onOpenChange={(open) => { if (!open) setIssuedKey(""); }}>
        <DialogContent className="max-w-xl text-center">
          <DialogHeader>
            <DialogTitle className="text-center text-xl text-emerald-500">Licença gerada com sucesso</DialogTitle>
          </DialogHeader>
          <p className="text-sm text-muted-foreground">Copie e guarde esta chave. Ela não poderá ser consultada novamente.</p>
          <div className="rounded-lg border border-emerald-500/40 bg-emerald-500/10 p-4 font-mono text-base font-bold tracking-wide text-emerald-400 break-all">
            {issuedKey}
          </div>
          <div className="flex justify-center gap-3">
            <Button type="button" onClick={async () => {
              const copied = await copyText(issuedKey);
              toast({ title: copied ? "Chave copiada!" : "Selecione a chave acima para copiar" });
            }}>
              <Copy className="mr-2 h-4 w-4" /> Copiar chave
            </Button>
            <Button type="button" variant="outline" onClick={() => setIssuedKey("")}>Fechar</Button>
          </div>
        </DialogContent>
      </Dialog>

      {/* Dialog criar/editar */}
      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogContent className="max-w-lg">
          <DialogHeader>
            <DialogTitle>{editing ? "Editar Licença" : "Nova Licença"}</DialogTitle>
          </DialogHeader>
          <div className="grid gap-4 py-2">
            <div className="grid grid-cols-2 gap-3">
              <div className="space-y-1.5">
                <Label>Nome do cliente *</Label>
                <Input
                  value={form.client_name}
                  onChange={(e) => setField("client_name", e.target.value)}
                  placeholder="Ex: João Silva"
                />
              </div>
              <div className="space-y-1.5">
                <Label>Email</Label>
                <Input
                  value={form.client_email}
                  onChange={(e) => setField("client_email", e.target.value)}
                  placeholder="joao@email.com"
                />
              </div>
            </div>

            <div className="grid grid-cols-4 gap-3">
              <div className="space-y-1.5">
                <Label>Plano</Label>
                <Select value={form.plan} onValueChange={(v) => setField("plan", v)}>
                  <SelectTrigger><SelectValue /></SelectTrigger>
                  <SelectContent>
                    <SelectItem value="pro">Pro</SelectItem>
                    <SelectItem value="ultimate">Ultimate</SelectItem>
                  </SelectContent>
                </Select>
              </div>
              <div className="space-y-1.5">
                <Label>Status</Label>
                <Select value={form.status} onValueChange={(v) => setField("status", v)}>
                  <SelectTrigger><SelectValue /></SelectTrigger>
                  <SelectContent>
                    <SelectItem value="active">Ativa</SelectItem>
                    <SelectItem value="suspended">Suspensa</SelectItem>
                    <SelectItem value="revoked">Revogada</SelectItem>
                    <SelectItem value="expired">Expirada</SelectItem>
                  </SelectContent>
                </Select>
              </div>
              <div className="space-y-1.5">
                <Label>Validade</Label>
                <Input
                  type="date"
                  value={form.expires_at}
                  onChange={(e) => setField("expires_at", e.target.value)}
                />
              </div>
              <div className="space-y-1.5">
                <Label>Dispositivos</Label>
                <Input
                  type="number"
                  min="1"
                  max="100"
                  value={form.max_devices}
                  onChange={(e) => setField("max_devices", e.target.value)}
                />
              </div>
            </div>

            {!editing && (
              <div className="flex flex-wrap items-center gap-2">
                <Label className="mr-1">Duração rápida:</Label>
                {[30, 90, 180, 365].map((days) => (
                  <Button
                    key={days}
                    type="button"
                    size="sm"
                    variant="outline"
                    onClick={() => {
                      const date = new Date();
                      date.setDate(date.getDate() + days);
                      setField("expires_at", date.toISOString().slice(0, 10));
                    }}
                  >
                    {days === 365 ? "1 ano" : `${days} dias`}
                  </Button>
                ))}
                <Button type="button" size="sm" variant="outline" onClick={() => setField("expires_at", "")}>
                  Vitalícia
                </Button>
              </div>
            )}

            <div className="grid grid-cols-3 gap-3">
              <div className="space-y-1.5">
                <Label>Valor pago (R$)</Label>
                <Input
                  type="number"
                  step="0.01"
                  value={form.price_paid}
                  onChange={(e) => setField("price_paid", e.target.value)}
                  placeholder="0.00"
                />
              </div>
              <div className="space-y-1.5">
                <Label>Forma de pagamento</Label>
                <Select value={form.payment_method} onValueChange={(v) => setField("payment_method", v)}>
                  <SelectTrigger><SelectValue /></SelectTrigger>
                  <SelectContent>
                    <SelectItem value="pix">PIX</SelectItem>
                    <SelectItem value="parcelado">Parcelado</SelectItem>
                    <SelectItem value="transferencia">Transferência</SelectItem>
                    <SelectItem value="boleto">Boleto</SelectItem>
                    <SelectItem value="outro">Outro</SelectItem>
                  </SelectContent>
                </Select>
              </div>
              <div className="space-y-1.5">
                <Label>IP da VPS</Label>
                <Input
                  value={form.vps_ip}
                  onChange={(e) => setField("vps_ip", e.target.value)}
                  placeholder="192.168.1.1"
                />
              </div>
            </div>

            <div className="space-y-1.5">
              <Label>Observações</Label>
              <Textarea
                value={form.notes}
                onChange={(e) => setField("notes", e.target.value)}
                rows={2}
                placeholder="Notas internas sobre esta licença..."
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button variant="outline" onClick={() => setDialogOpen(false)}>
              Cancelar
            </Button>
            <Button onClick={handleSave} disabled={saving}>
              {saving ? "Salvando..." : editing ? "Salvar alterações" : "Criar licença"}
            </Button>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}
