using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

internal static class OrpheaRecoveryManager
{
	private static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore", "recovery");
	private static readonly string SessionMarker = Path.Combine(Root, "session.running");

	internal sealed class RecoveryEntry
	{
		public string Kind { get; set; }
		public string SourcePath { get; set; }
		public string RecoveryPath { get; set; }
		public DateTime CreatedUtc { get; set; }
		public long Length { get; set; }
		public string Sha256 { get; set; }
	}

	internal static bool PreviousSessionFailed { get; private set; }

	internal static void BeginSession()
	{
		Directory.CreateDirectory(Root);
		PreviousSessionFailed = File.Exists(SessionMarker);
		File.WriteAllText(SessionMarker, DateTime.UtcNow.ToString("O"), Encoding.UTF8);
	}

	internal static void EndSession()
	{
		try { if (File.Exists(SessionMarker)) File.Delete(SessionMarker); } catch { }
	}

	internal static void SaveElements(eListCollection elements)
	{
		if (elements == null || string.IsNullOrWhiteSpace(elements.FileName)) return;
		Directory.CreateDirectory(Root);
		string recovery = Path.Combine(Root, "elements.recovery.data");
		string temporary = recovery + ".writing";
		try
		{
			elements.Save(temporary, recovery, null);
			if (!File.Exists(recovery) || new FileInfo(recovery).Length < 32) throw new InvalidDataException("A recuperação do elements.data ficou incompleta.");
			WriteMetadata("elements.data", elements.FileName, recovery);
		}
		finally { try { if (File.Exists(temporary)) File.Delete(temporary); } catch { } }
	}

	internal static void SaveTasks(TASKS tasks)
	{
		if (tasks == null || !tasks.FileLoaded || string.IsNullOrWhiteSpace(tasks.FileName)) return;
		Directory.CreateDirectory(Root);
		string recovery = Path.Combine(Root, "tasks.recovery.data");
		tasks.SaveRecovery(recovery);
		if (!File.Exists(recovery) || new FileInfo(recovery).Length < 12) throw new InvalidDataException("A recuperação do tasks.data ficou incompleta.");
		WriteMetadata("tasks.data", tasks.FileName, recovery);
	}

	internal static List<RecoveryEntry> GetEntries()
	{
		var result = new List<RecoveryEntry>();
		if (!Directory.Exists(Root)) return result;
		foreach (string file in Directory.GetFiles(Root, "*.recovery.json"))
		{
			try
			{
				var item = JsonConvert.DeserializeObject<RecoveryEntry>(File.ReadAllText(file, Encoding.UTF8));
				if (item != null && File.Exists(item.RecoveryPath)) result.Add(item);
			}
			catch { }
		}
		return result.OrderByDescending(x => x.CreatedUtc).ToList();
	}

	internal static void OfferPreviousRecovery(IWin32Window owner)
	{
		if (!PreviousSessionFailed) return;
		List<RecoveryEntry> entries = GetEntries();
		if (entries.Count == 0) return;
		if (MessageBox.Show("O Orphea Core detectou que a sessão anterior não foi encerrada corretamente.\n\nForam encontrados arquivos de recuperação automática. Deseja abrir o gerenciador?", "Recuperação após falha", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			ShowManager(owner);
	}

	internal static void ShowManager(IWin32Window owner)
	{
		using (var form = new Form { Text = "Orphea Core — Recuperação automática", StartPosition = FormStartPosition.CenterParent, Width = 880, Height = 420 })
		using (var list = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = false })
		using (var restore = new Button { Text = "Restaurar selecionado", Dock = DockStyle.Bottom, Height = 42 })
		{
			list.Columns.Add("Arquivo", 130); list.Columns.Add("Criado em", 150); list.Columns.Add("Destino original", 560);
			Action reload = delegate
			{
				list.Items.Clear();
				foreach (RecoveryEntry entry in GetEntries())
				{
					var row = new ListViewItem(new[] { entry.Kind, entry.CreatedUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss"), entry.SourcePath }) { Tag = entry };
					list.Items.Add(row);
				}
			};
			restore.Click += delegate
			{
				if (list.SelectedItems.Count == 0) return;
				RecoveryEntry entry = (RecoveryEntry)list.SelectedItems[0].Tag;
				try { Restore(entry); MessageBox.Show("Arquivo restaurado e validado. Reabra-o no editor.", "Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Information); }
				catch (Exception ex) { MessageBox.Show(ex.Message, "Falha na recuperação", MessageBoxButtons.OK, MessageBoxIcon.Error); }
			};
			form.Controls.Add(list); form.Controls.Add(restore); reload(); form.ShowDialog(owner);
		}
	}

	private static void Restore(RecoveryEntry entry)
	{
		if (entry == null || !File.Exists(entry.RecoveryPath)) throw new FileNotFoundException("Arquivo de recuperação não encontrado.");
		if (new FileInfo(entry.RecoveryPath).Length != entry.Length || !string.Equals(Hash(entry.RecoveryPath), entry.Sha256, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("O arquivo de recuperação falhou na validação SHA-256.");
		if (File.Exists(entry.SourcePath)) OrpheaBackupManager.CreateSnapshot(entry.SourcePath, entry.Kind + " (antes da recuperação)");
		string temporary = entry.SourcePath + ".orphea.recovery.tmp";
		File.Copy(entry.RecoveryPath, temporary, true);
		if (!string.Equals(Hash(temporary), entry.Sha256, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("A cópia restaurada não passou na validação.");
		if (File.Exists(entry.SourcePath)) File.Replace(temporary, entry.SourcePath, null, true); else File.Move(temporary, entry.SourcePath);
	}

	private static void WriteMetadata(string kind, string source, string recovery)
	{
		var entry = new RecoveryEntry { Kind = kind, SourcePath = Path.GetFullPath(source), RecoveryPath = recovery, CreatedUtc = DateTime.UtcNow, Length = new FileInfo(recovery).Length, Sha256 = Hash(recovery) };
		File.WriteAllText(Path.Combine(Root, Path.GetFileNameWithoutExtension(kind) + ".recovery.json"), JsonConvert.SerializeObject(entry, Formatting.Indented), Encoding.UTF8);
	}

	private static string Hash(string path)
	{
		using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1024 * 1024, FileOptions.SequentialScan))
		using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
	}
}
