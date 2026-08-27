using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

internal static class OrpheaBackupManager
{
	private const int RetentionPerFile = 8;
	private static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore", "backups");

	internal sealed class Snapshot
	{
		public string Id { get; set; }
		public string SourcePath { get; set; }
		public string Kind { get; set; }
		public DateTime CreatedUtc { get; set; }
		public long Length { get; set; }
		public string Sha256 { get; set; }
		public string DataPath { get; set; }
		public string MetadataPath { get; set; }
	}

	internal static string CreateSnapshot(string sourcePath, string kind)
	{
		if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath)) return null;
		string fullSource = Path.GetFullPath(sourcePath);
		string bucket = Path.Combine(Root, HashText(fullSource.ToUpperInvariant()).Substring(0, 24));
		Directory.CreateDirectory(bucket);
		string id = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);
		string data = Path.Combine(bucket, id + ".data");
		string metadata = Path.Combine(bucket, id + ".json");
		CopyStreaming(fullSource, data);
		var snapshot = new Snapshot { Id=id, SourcePath=fullSource, Kind=string.IsNullOrWhiteSpace(kind)?Path.GetFileName(fullSource):kind, CreatedUtc=DateTime.UtcNow, Length=new FileInfo(data).Length, Sha256=HashFile(data), DataPath=data, MetadataPath=metadata };
		File.WriteAllText(metadata, JsonConvert.SerializeObject(snapshot, Formatting.Indented), Encoding.UTF8);
		Prune(bucket);
		return data;
	}

	internal static List<Snapshot> GetSnapshots()
	{
		var result = new List<Snapshot>();
		if (!Directory.Exists(Root)) return result;
		foreach (string metadata in Directory.GetFiles(Root, "*.json", SearchOption.AllDirectories))
		{
			try { Snapshot item=JsonConvert.DeserializeObject<Snapshot>(File.ReadAllText(metadata,Encoding.UTF8)); if(item!=null){item.MetadataPath=metadata;if(string.IsNullOrWhiteSpace(item.DataPath))item.DataPath=Path.ChangeExtension(metadata,".data");if(File.Exists(item.DataPath))result.Add(item);} } catch { }
		}
		return result.OrderByDescending(x=>x.CreatedUtc).ToList();
	}

	internal static void Restore(Snapshot snapshot)
	{
		if(snapshot==null||!File.Exists(snapshot.DataPath))throw new FileNotFoundException("O snapshot selecionado não existe.");
		if(new FileInfo(snapshot.DataPath).Length!=snapshot.Length||!string.Equals(HashFile(snapshot.DataPath),snapshot.Sha256,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("O snapshot falhou na verificação de integridade.");
		string target=Path.GetFullPath(snapshot.SourcePath);Directory.CreateDirectory(Path.GetDirectoryName(target));
		if(File.Exists(target))CreateSnapshot(target,snapshot.Kind+" (antes da restauração)");
		string temporary=target+".orphea.restore.tmp";
		try { CopyStreaming(snapshot.DataPath,temporary);if(!string.Equals(HashFile(temporary),snapshot.Sha256,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("A cópia restaurada não passou na verificação.");if(File.Exists(target))File.Replace(temporary,target,null,true);else File.Move(temporary,target); }
		finally { try{if(File.Exists(temporary))File.Delete(temporary);}catch{} }
	}

	internal static void ShowManager(IWin32Window owner)
	{
		using(var form=new Form{Text="Orphea Core — Backups e restauração",StartPosition=FormStartPosition.CenterParent,Size=new Size(920,500),MinimizeBox=false})
		using(var grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoGenerateColumns=false})
		using(var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=52,FlowDirection=FlowDirection.RightToLeft,Padding=new Padding(8)})
		using(var restore=new Button{Text="Restaurar selecionado",Width=170,Height=32})
		using(var open=new Button{Text="Abrir pasta",Width=120,Height=32})
		{
			grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Arquivo",DataPropertyName="Kind",Width=160});grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Criado em",DataPropertyName="CreatedLocal",Width=145});grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Tamanho",DataPropertyName="SizeText",Width=100});grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Local original",DataPropertyName="SourcePath",AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill});
			Action reload=()=>grid.DataSource=GetSnapshots().Select(x=>new SnapshotRow(x)).ToList();
			restore.Click+=delegate{var row=grid.CurrentRow==null?null:grid.CurrentRow.DataBoundItem as SnapshotRow;if(row==null)return;if(MessageBox.Show("O arquivo atual será preservado como um novo snapshot antes da restauração.\n\nFeche o editor correspondente antes de continuar. Restaurar agora?","Confirmar restauração",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;try{Restore(row.Value);MessageBox.Show("Arquivo restaurado e validado com sucesso. Reabra o arquivo no editor.","Orphea Core",MessageBoxButtons.OK,MessageBoxIcon.Information);reload();}catch(Exception ex){MessageBox.Show(ex.Message,"Falha ao restaurar",MessageBoxButtons.OK,MessageBoxIcon.Error);}};
			open.Click+=delegate{Directory.CreateDirectory(Root);System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Root){UseShellExecute=true});};bottom.Controls.Add(restore);bottom.Controls.Add(open);form.Controls.Add(grid);form.Controls.Add(bottom);reload();form.ShowDialog(owner);
		}
	}

	private sealed class SnapshotRow
	{
		internal readonly Snapshot Value;internal SnapshotRow(Snapshot value){Value=value;}public string Kind{get{return Value.Kind;}}public string CreatedLocal{get{return Value.CreatedUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");}}public string SizeText{get{return(Value.Length/1048576d).ToString("N1")+" MB";}}public string SourcePath{get{return Value.SourcePath;}}
	}
	private static void CopyStreaming(string source,string destination){using(FileStream input=new FileStream(source,FileMode.Open,FileAccess.Read,FileShare.Read,1024*1024,FileOptions.SequentialScan))using(FileStream output=new FileStream(destination,FileMode.Create,FileAccess.Write,FileShare.None,1024*1024,FileOptions.SequentialScan))input.CopyTo(output,1024*1024);}
	private static string HashFile(string path){using(FileStream stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,1024*1024,FileOptions.SequentialScan))using(SHA256 sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();}
	private static string HashText(string value){using(SHA256 sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-","").ToLowerInvariant();}
	private static void Prune(string bucket){var metadata=Directory.GetFiles(bucket,"*.json").OrderByDescending(File.GetCreationTimeUtc).ToList();foreach(string item in metadata.Skip(RetentionPerFile)){try{string data=Path.ChangeExtension(item,".data");if(File.Exists(data))File.Delete(data);File.Delete(item);}catch{}}}
}
