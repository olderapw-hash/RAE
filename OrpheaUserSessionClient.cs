using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using Newtonsoft.Json;

internal static class OrpheaUserSessionClient
{
	private const string LoginUrl = "https://admin.perfectworldold.com/admin/apicls/orphea_license_api.php?action=account-login";
	private const string RefreshUrl = "https://admin.perfectworldold.com/admin/apicls/orphea_license_api.php?action=session-refresh";
	private const string AuditUrl = "https://admin.perfectworldold.com/admin/apicls/orphea_license_api.php?action=user-audit";
	private static readonly string FilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore", "user-session.dat");
	internal static UserSession Current { get; private set; }

	internal sealed class UserSession
	{
		public string AuthToken { get; set; }
		public DateTime AuthUntilUtc { get; set; }
		public string Username { get; set; }
		public string DisplayName { get; set; }
		public string DeviceHash { get; set; }
		public string Role { get; set; }
		public string[] AllowedEditors { get; set; }
		public bool IsAdministrator => string.Equals(Role, "administrator", StringComparison.OrdinalIgnoreCase);
		public bool CanUse(string editor) => IsAdministrator || (string.Equals(Role, "editor", StringComparison.OrdinalIgnoreCase) && (AllowedEditors ?? new string[0]).Any(x => string.Equals(x, editor, StringComparison.OrdinalIgnoreCase)));
	}
	private sealed class Response { public bool ok { get; set; } public string error { get; set; } public string auth_token { get; set; } public string auth_until { get; set; } public string session_token { get; set; } public string offline_until { get; set; } public string expires_at { get; set; } public int max_devices { get; set; } public string license_hint { get; set; } public User user { get; set; } }
	private sealed class User { public string username { get; set; } public string display_name { get; set; } public string role { get; set; } public string[] allowed_editors { get; set; } }

	internal static UserSession Login(string username, string password)
	{
		var response = Post(LoginUrl, new { device_hash=OrpheaLicenseClient.DeviceHash(), device_name=Environment.MachineName, app_version="1.7.4", username=(username??"").Trim().ToLowerInvariant(), password=password??"" });
		return Store(response);
	}

	internal static UserSession LoadAndRefresh()
	{
		try
		{
			if (!File.Exists(FilePath)) return null;
			byte[] clear=ProtectedData.Unprotect(File.ReadAllBytes(FilePath),Encoding.UTF8.GetBytes("OrpheaCore-User-1.7.4"),DataProtectionScope.CurrentUser);
			var state=JsonConvert.DeserializeObject<UserSession>(Encoding.UTF8.GetString(clear));
			if(state==null||state.DeviceHash!=OrpheaLicenseClient.DeviceHash()||state.AuthUntilUtc<=DateTime.UtcNow)return null;
			var cachedLicense=OrpheaLicenseClient.Load();
			try{return Store(Post(RefreshUrl,new{auth_token=state.AuthToken,device_hash=state.DeviceHash}));}catch(WebException){if(cachedLicense==null)throw;Current=state;return state;}
		}
		catch(InvalidOperationException){Clear();throw;}catch{return null;}
	}

	internal static void Clear(){Current=null;try{if(File.Exists(FilePath))File.Delete(FilePath);}catch{}}
	internal static void ReportAction(string action, object details = null)
	{
		var state = Current;
		if (state == null || string.IsNullOrWhiteSpace(state.AuthToken)) return;
		System.Threading.ThreadPool.QueueUserWorkItem(delegate
		{
			try { Post(AuditUrl, new { auth_token=state.AuthToken, device_hash=state.DeviceHash, event_type=action, details=details }); } catch { }
		});
	}
	private static Response Post(string url,object body){try{using(var c=new WebClient()){c.Headers[HttpRequestHeader.ContentType]="application/json";c.Encoding=Encoding.UTF8;var r=JsonConvert.DeserializeObject<Response>(c.UploadString(url,"POST",JsonConvert.SerializeObject(body)));if(r==null||!r.ok)throw new InvalidOperationException(Error(r?.error));return r;}}catch(WebException ex){string raw="";try{using(var rd=new StreamReader(ex.Response?.GetResponseStream()??Stream.Null))raw=rd.ReadToEnd();}catch{}Response r=null;try{r=JsonConvert.DeserializeObject<Response>(raw);}catch{}if(!string.IsNullOrWhiteSpace(r?.error))throw new InvalidOperationException(Error(r.error),ex);throw;}}
	private static UserSession Store(Response r){DateTime until;if(!DateTime.TryParse(r.auth_until,null,System.Globalization.DateTimeStyles.AdjustToUniversal,out until))until=DateTime.UtcNow.AddHours(72);OrpheaLicenseClient.AcceptAccountLicense(r.session_token,r.offline_until,r.expires_at,r.max_devices,r.license_hint);var state=new UserSession{AuthToken=r.auth_token,AuthUntilUtc=until.ToUniversalTime(),Username=r.user?.username,DisplayName=r.user?.display_name,DeviceHash=OrpheaLicenseClient.DeviceHash(),Role=string.IsNullOrWhiteSpace(r.user?.role)?"administrator":r.user.role,AllowedEditors=r.user?.allowed_editors??new[]{"elements","task","gshop","npcgen"}};Directory.CreateDirectory(Path.GetDirectoryName(FilePath));byte[] clear=Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(state));File.WriteAllBytes(FilePath,ProtectedData.Protect(clear,Encoding.UTF8.GetBytes("OrpheaCore-User-1.7.4"),DataProtectionScope.CurrentUser));Current=state;return state;}
	private static string Error(string code){switch(code){case"invalid_credentials":return"Usuário ou senha inválidos.";case"user_blocked":return"Esta conta foi bloqueada pelo administrador.";case"invalid_user_session":return"A sessão da conta expirou. Entre novamente.";case"license_expired":return"A licença vinculada a esta conta expirou.";case"license_suspended":return"A licença vinculada a esta conta está suspensa.";case"license_revoked":return"A licença vinculada a esta conta foi revogada.";case"device_revoked":return"Este dispositivo foi bloqueado para a licença desta conta.";case"device_limit_reached":return"A licença desta conta atingiu o limite de dispositivos.";default:return"Não foi possível autenticar a conta ou validar sua licença.";}}
}
