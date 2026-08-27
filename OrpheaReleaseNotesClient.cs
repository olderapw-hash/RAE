using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Newtonsoft.Json;

internal static class OrpheaReleaseNotesClient
{
	private const string NotesUrl = "https://admin.perfectworldold.com/admin/apicls/orphea_license_api.php?action=release-notes";

	internal sealed class ReleaseNote
	{
		public string version { get; set; }
		public string channel { get; set; }
		public string changelog { get; set; }
		public bool mandatory { get; set; }
		public string created_at { get; set; }
	}

	private sealed class Response
	{
		public bool ok { get; set; }
		public string error { get; set; }
		public List<ReleaseNote> releases { get; set; }
	}

	internal static List<ReleaseNote> Load(string channel)
	{
		var session = OrpheaUserSessionClient.Current;
		if (session == null) throw new InvalidOperationException("Entre novamente para consultar as notas de atualização.");
		try
		{
			using (var client = new NotesWebClient())
			{
				client.Headers[HttpRequestHeader.ContentType] = "application/json";
				client.Encoding = Encoding.UTF8;
				string json = client.UploadString(NotesUrl, "POST", JsonConvert.SerializeObject(new
				{
					auth_token = session.AuthToken,
					device_hash = session.DeviceHash,
					channel = string.Equals(channel, "beta", StringComparison.OrdinalIgnoreCase) ? "beta" : "stable"
				}));
				var response = JsonConvert.DeserializeObject<Response>(json);
				if (response == null || !response.ok) throw new InvalidOperationException("Não foi possível carregar as notas publicadas.");
				return response.releases ?? new List<ReleaseNote>();
			}
		}
		catch (WebException ex)
		{
			throw new InvalidOperationException("Não foi possível conectar ao servidor de atualizações.", ex);
		}
	}

	private sealed class NotesWebClient : WebClient
	{
		protected override WebRequest GetWebRequest(Uri address)
		{
			var request = base.GetWebRequest(address);
			request.Timeout = 15000;
			return request;
		}
	}
}
