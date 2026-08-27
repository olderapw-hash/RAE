import {useCallback,useEffect,useMemo,useState} from "react";
import {CheckCircle2,FlaskConical,Loader2,PackageCheck,RefreshCw,ShieldCheck,Trash2,UploadCloud} from "lucide-react";
import {supabase} from "@/integrations/supabase/client";
import {useToast} from "@/hooks/use-toast";
import {PageHeader} from "@/components/admin/ui/PageHeader";
import {Badge} from "@/components/ui/badge";
import {Button} from "@/components/ui/button";
import {Card,CardContent,CardHeader,CardTitle} from "@/components/ui/card";
import {Input} from "@/components/ui/input";
import {Label} from "@/components/ui/label";
import {Select,SelectContent,SelectItem,SelectTrigger,SelectValue} from "@/components/ui/select";
import {Table,TableBody,TableCell,TableHead,TableHeader,TableRow} from "@/components/ui/table";
import {Textarea} from "@/components/ui/textarea";

type Release={id:number;version:string;channel:"stable"|"beta";file_name:string;download_url:string;sha256:string;file_size:number;signature:string;changelog:string|null;mandatory:number;published:number;created_at:string;updated_at:string};

async function adminToken(){let token="";try{token=JSON.parse(localStorage.getItem("orphea_panel_session_v1")||"null")?.token||""}catch{}if(!token)token=(await supabase.auth.getSession()).data.session?.access_token||"";if(!token)throw Error("Sessão administrativa expirada.");return token}
const channelLabel=(channel:string)=>channel==="beta"?"Beta":"Estável";

export default function OrpheaUpdatesPage(){
 const{toast}=useToast(),[rows,setRows]=useState<Release[]>([]),[loading,setLoading]=useState(true),[busy,setBusy]=useState(false),[editingId,setEditingId]=useState<number|null>(null),[progress,setProgress]=useState(0),[filter,setFilter]=useState("all"),[file,setFile]=useState<File|null>(null),[version,setVersion]=useState(""),[channel,setChannel]=useState("stable"),[notes,setNotes]=useState(""),[mandatory,setMandatory]=useState(false);
 const api=useCallback(async(action:string,body?:unknown)=>{const token=await adminToken(),response=await fetch(`/admin/apicls/orphea_license_api.php?action=${action}`,{method:body?"POST":"GET",headers:{...(body?{"Content-Type":"application/json"}:{}),Authorization:`Bearer ${token}`,"X-Panel-Session":token},body:body?JSON.stringify(body):undefined}),data=await response.json();if(!response.ok||!data.ok)throw Error(data.error||"Falha na API");return data},[]);
 const load=useCallback(async()=>{setLoading(true);try{const data=await api("admin-releases");setRows(data.releases||[])}catch(error){toast({title:"Erro ao carregar versões",description:error instanceof Error?error.message:String(error),variant:"destructive"})}finally{setLoading(false)}},[api,toast]);
 useEffect(()=>{load()},[load]);
 const visibleRows=useMemo(()=>filter==="all"?rows:rows.filter(release=>release.channel===filter),[filter,rows]);
 const publishedStable=rows.filter(release=>release.channel==="stable"&&Number(release.published)).length,publishedBeta=rows.filter(release=>release.channel==="beta"&&Number(release.published)).length;

 const upload=async()=>{if(!file||!/^\d+(\.\d+){1,3}([-.][\w.]+)?$/.test(version)){toast({title:"Informe uma versão válida e selecione o pacote ZIP",variant:"destructive"});return}const summary=[`Versão: ${version}`,`Canal: ${channelLabel(channel)}`,`Tipo: ${mandatory?"obrigatória":"opcional"}`,`Arquivo: ${file.name}`].join("\n");if(!window.confirm(`Confirme a publicação:\n\n${summary}`))return;setBusy(true);setProgress(0);try{const token=await adminToken(),form=new FormData();form.append("package",file);form.append("version",version);form.append("channel",channel);form.append("changelog",notes);form.append("mandatory",mandatory?"1":"0");await new Promise<void>((resolve,reject)=>{const request=new XMLHttpRequest();request.open("POST","/admin/apicls/orphea_license_api.php?action=admin-release-upload");request.setRequestHeader("Authorization",`Bearer ${token}`);request.setRequestHeader("X-Panel-Session",token);request.upload.onprogress=event=>event.lengthComputable&&setProgress(Math.round(event.loaded/event.total*100));request.onload=()=>{let data:{ok?:boolean;error?:string}={};try{data=JSON.parse(request.responseText)}catch{}request.status<300&&data.ok?resolve():reject(Error(data.error||`HTTP ${request.status}`))};request.onerror=()=>reject(Error("Falha de rede durante o envio."));request.send(form)});toast({title:"Versão publicada",description:`${version} foi assinada e liberada no canal ${channelLabel(channel)}.`});setFile(null);setNotes("");setMandatory(false);await load()}catch(error){toast({title:"Erro ao publicar",description:error instanceof Error?error.message:String(error),variant:"destructive"})}finally{setBusy(false);setProgress(0)}};
 const saveRelease=async(release:Release,changes:Partial<Release>)=>{setEditingId(release.id);try{await api("admin-release-save",{...release,...changes});await load();toast({title:"Versão atualizada"})}catch(error){toast({title:"Não foi possível alterar a versão",description:error instanceof Error?error.message:String(error),variant:"destructive"})}finally{setEditingId(null)}};
 const removeRelease=async(release:Release)=>{if(!window.confirm(`Remover definitivamente a versão ${release.version} (${channelLabel(release.channel)})?`))return;setEditingId(release.id);try{await api("admin-release-delete",{id:release.id});await load();toast({title:"Versão removida"})}catch(error){toast({title:"Erro ao remover",description:error instanceof Error?error.message:String(error),variant:"destructive"})}finally{setEditingId(null)}};

 return <div className="h-full overflow-auto"><div className="mx-auto max-w-6xl space-y-6 pb-10">
  <PageHeader icon={PackageCheck} breadcrumbs={[{label:"Home",href:"/admin/control-center"},{label:"Installer",href:"/admin/installer"},{label:"Orphea Core"}]} title="Atualizações do Orphea Core" subtitle="Publique, assine e controle versões Estável e Beta em um único lugar." eyebrow="Superadmin" actions={<Button variant="outline" onClick={load} disabled={loading}><RefreshCw className={`mr-2 h-4 w-4 ${loading?"animate-spin":""}`}/>Atualizar</Button>}/>
  <div className="grid gap-4 sm:grid-cols-3">
   <Card><CardContent className="flex items-center gap-4 pt-6"><ShieldCheck className="h-8 w-8 text-emerald-500"/><div><p className="text-2xl font-bold">{publishedStable}</p><p className="text-sm text-muted-foreground">Estáveis publicadas</p></div></CardContent></Card>
   <Card><CardContent className="flex items-center gap-4 pt-6"><FlaskConical className="h-8 w-8 text-amber-500"/><div><p className="text-2xl font-bold">{publishedBeta}</p><p className="text-sm text-muted-foreground">Betas publicadas</p></div></CardContent></Card>
   <Card><CardContent className="flex items-center gap-4 pt-6"><CheckCircle2 className="h-8 w-8 text-primary"/><div><p className="text-2xl font-bold">{rows.length}</p><p className="text-sm text-muted-foreground">Versões cadastradas</p></div></CardContent></Card>
  </div>
  <Card><CardHeader><CardTitle>Publicar nova versão</CardTitle></CardHeader><CardContent className="grid gap-5 md:grid-cols-2">
   <div className="space-y-2"><Label>Versão</Label><Input value={version} onChange={event=>setVersion(event.target.value)} placeholder="2025.54.0.42"/></div>
   <div className="space-y-2"><Label>Canal</Label><Select value={channel} onValueChange={setChannel}><SelectTrigger><SelectValue/></SelectTrigger><SelectContent><SelectItem value="stable">Estável — produção</SelectItem><SelectItem value="beta">Beta — validação</SelectItem></SelectContent></Select></div>
   <div className="space-y-2 md:col-span-2"><Label>Pacote ZIP assinado</Label><Input key={file?.name||"empty"} type="file" accept=".zip" onChange={event=>setFile(event.target.files?.[0]||null)}/></div>
   <div className="space-y-2 md:col-span-2"><Label>Notas da versão</Label><Textarea value={notes} onChange={event=>setNotes(event.target.value)} rows={4} placeholder="Descreva correções e melhorias desta versão."/></div>
   <label className="flex cursor-pointer items-center gap-3 rounded-lg border p-3 text-sm"><input type="checkbox" className="h-4 w-4 accent-primary" checked={mandatory} onChange={event=>setMandatory(event.target.checked)}/><span><strong>Atualização obrigatória</strong><br/><span className="text-muted-foreground">O programa será encerrado se o usuário recusar.</span></span></label>
   <div className="space-y-2"><Button className="h-full min-h-14 w-full" onClick={upload} disabled={busy||!file}><UploadCloud className="mr-2 h-4 w-4"/>{busy?`Publicando ${progress}%`:"Revisar e publicar"}</Button>{busy&&<div className="h-1.5 overflow-hidden rounded-full bg-muted"><div className="h-full bg-primary transition-all" style={{width:`${progress}%`}}/></div>}</div>
  </CardContent></Card>
  <Card><CardHeader className="flex-row items-center justify-between gap-4"><CardTitle>Versões publicadas</CardTitle><Select value={filter} onValueChange={setFilter}><SelectTrigger className="w-44"><SelectValue/></SelectTrigger><SelectContent><SelectItem value="all">Todos os canais</SelectItem><SelectItem value="stable">Estável</SelectItem><SelectItem value="beta">Beta</SelectItem></SelectContent></Select></CardHeader><CardContent><Table>
   <TableHeader><TableRow><TableHead>Versão</TableHead><TableHead>Canal e estado</TableHead><TableHead>Pacote</TableHead><TableHead>Integridade</TableHead><TableHead>Data</TableHead><TableHead className="text-right">Ações</TableHead></TableRow></TableHeader>
   <TableBody>{loading&&<TableRow><TableCell colSpan={6} className="h-28 text-center"><Loader2 className="mx-auto h-6 w-6 animate-spin"/></TableCell></TableRow>}{!loading&&visibleRows.length===0&&<TableRow><TableCell colSpan={6} className="h-28 text-center text-muted-foreground">Nenhuma versão neste canal.</TableCell></TableRow>}{!loading&&visibleRows.map(release=>{const rowBusy=editingId===release.id;return <TableRow key={release.id} className={!Number(release.published)?"opacity-60":""}>
    <TableCell><strong>{release.version}</strong>{!!Number(release.mandatory)&&<Badge variant="destructive" className="ml-2">Obrigatória</Badge>}<p className="mt-1 max-w-56 truncate text-xs text-muted-foreground" title={release.changelog||""}>{release.changelog||"Sem notas"}</p></TableCell>
    <TableCell><Badge variant={release.channel==="beta"?"secondary":"default"}>{channelLabel(release.channel)}</Badge><p className={`mt-2 text-xs ${Number(release.published)?"text-emerald-600":"text-muted-foreground"}`}>{Number(release.published)?"● Publicada":"○ Pausada"}</p></TableCell>
    <TableCell><a className="font-medium text-primary hover:underline" href={release.download_url}>{release.file_name}</a><div className="text-xs text-muted-foreground">{(release.file_size/1048576).toFixed(1)} MB</div></TableCell>
    <TableCell><code className="rounded bg-muted px-2 py-1 text-xs" title={release.sha256}>{release.sha256.slice(0,12)}…</code><p className="mt-2 text-xs text-emerald-600">Assinatura válida</p></TableCell>
    <TableCell className="text-sm">{new Date(release.created_at.replace(" ","T")+"Z").toLocaleString("pt-BR")}</TableCell>
    <TableCell><div className="flex justify-end gap-2"><Button size="sm" variant="outline" disabled={rowBusy} onClick={()=>saveRelease(release,{published:Number(release.published)?0:1})}>{Number(release.published)?"Pausar":"Publicar"}</Button><Button size="sm" variant="outline" disabled={rowBusy} onClick={()=>saveRelease(release,{mandatory:Number(release.mandatory)?0:1})}>{Number(release.mandatory)?"Tornar opcional":"Exigir"}</Button><Button size="icon" variant="ghost" disabled={rowBusy} onClick={()=>removeRelease(release)}><Trash2 className="h-4 w-4"/></Button></div></TableCell>
   </TableRow>})}</TableBody>
  </Table></CardContent></Card>
 </div></div>;
}
