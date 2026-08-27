using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tasks;

internal sealed class OrpheaIntegrityIssue
{
	public string Severity { get; set; }
	public string Category { get; set; }
	public string Description { get; set; }
	internal int ListIndex = -1;
	internal int ItemIndex = -1;
	internal int FieldIndex = -1;
	internal int Value;
	internal bool Fixable;
}

internal sealed class OrpheaIntegrityResult
{
	internal readonly List<OrpheaIntegrityIssue> Issues = new List<OrpheaIntegrityIssue>();
	internal long ElapsedMilliseconds;
	internal int Lists;
	internal int Items;
	internal int Tasks;
	internal string Summary(string stage)
	{
		return stage + ": " + Issues.Count + " ocorrência(s), " + Issues.Count(x => x.Severity == "Erro") + " erro(s), " + Issues.Count(x => x.Fixable) + " corrigível(is). " +
			Lists + " listas, " + Items.ToString("N0") + " itens e " + Tasks.ToString("N0") + " missões auditados em " + (ElapsedMilliseconds / 1000d).ToString("N2") + " s.";
	}
}

internal static class OrpheaIntegrityAuditor
{
	internal static OrpheaIntegrityResult Audit(eListCollection elements, TASKS tasks)
	{
		var watch = Stopwatch.StartNew();
		var result = new OrpheaIntegrityResult();
		if (elements == null || elements.Lists == null)
		{
			result.Issues.Add(new OrpheaIntegrityIssue { Severity = "Erro", Category = "Elements", Description = "elements.data não está carregado." });
			return result;
		}
		if (elements.Version != 352) result.Issues.Add(new OrpheaIntegrityIssue { Severity = "Erro", Category = "Compatibilidade", Description = "Versão Elements " + elements.Version + "; a versão 1.7.4 exige 352." });
		result.Lists = elements.Lists.Length;
		var idsByList = new HashSet<int>[elements.Lists.Length];
		for (int l = 0; l < elements.Lists.Length; l++)
		{
			eList list = elements.Lists[l];
			if (list == null || list.elementValues == null) { idsByList[l] = new HashSet<int>(); continue; }
			result.Items += list.ItemCount;
			var ids = new HashSet<int>();
			var first = new Dictionary<int, int>();
			for (int e = 0; e < list.ItemCount; e++)
			{
				int id;
				try { id = list.getid(e); } catch { continue; }
				if (id <= 0) continue;
				int firstIndex;
				if (first.TryGetValue(id, out firstIndex)) result.Issues.Add(new OrpheaIntegrityIssue { Severity = "Erro", Category = "ID duplicado", Description = list.uListName + ": ID " + id + " repetido nos itens " + firstIndex + " e " + e + ".", ListIndex = l, ItemIndex = e, Value = id });
				else first[id] = e;
				ids.Add(id);
			}
			idsByList[l] = ids;
		}

		for (int l = 0; l < elements.Lists.Length; l++)
		{
			eList list = elements.Lists[l];
			if (list == null || list.ItemCount == 0 || list.elementFields == null) continue;
			for (int f = 1; f < list.FieldCount; f++)
			{
				int[] targets = null;
				bool explicitlyBound = list.FieldsBindedLists != null && list.FieldsBindedLists.TryGetValue(f, out targets);
				// Only bindings declared explicitly by the 1.7.4 layout are safe enough
				// for automatic diagnosis/correction. Generic field types may share an ID
				// space and previously produced false positives.
				if (!explicitlyBound) continue;
				if (targets == null || targets.Length == 0) continue;
				targets = targets.Where(x => x >= 0 && x < idsByList.Length).Distinct().ToArray();
				if (targets.Length == 0) continue;
				for (int e = 0; e < list.ItemCount; e++)
				{
					int id;
					try { id = list.GetValueIFast(e, f); } catch { continue; }
					if (id <= 0 || targets.Any(t => idsByList[t].Contains(id))) continue;
					string fieldName = list.elementFields[f] ?? "campo " + f;
					bool recipeReference = list.uListName.Contains("RECIPE") && (fieldName.Contains("material") || fieldName.Contains("target") || fieldName.Contains("item"));
					bool npcServiceReference = list.uListName == "NPC_ESSENCE" && fieldName.EndsWith("_service", StringComparison.OrdinalIgnoreCase);
					bool safeToFix = recipeReference || npcServiceReference;
					string category = recipeReference ? "Receita" : (npcServiceReference ? "Serviço de NPC" : "Referência externa/opcional");
					result.Issues.Add(new OrpheaIntegrityIssue { Severity = safeToFix ? "Erro" : "Aviso", Category = category, Description = list.uListName + ", item " + e + ", campo " + fieldName + ": ID não localizado " + id + (safeToFix ? "." : " (revisar; não será alterado automaticamente)."), ListIndex = l, ItemIndex = e, FieldIndex = f, Value = id, Fixable = safeToFix });
				}
			}
		}

		if (tasks == null || !tasks.FileLoaded)
			result.Issues.Add(new OrpheaIntegrityIssue { Severity = "Aviso", Category = "Task", Description = "tasks.data não está carregado; a auditoria de missões não foi executada." });
		else
		{
			if (tasks.version != 189) result.Issues.Add(new OrpheaIntegrityIssue { Severity = "Erro", Category = "Compatibilidade", Description = "Versão Task " + tasks.version + "; a versão 1.7.4 exige 189." });
			var seen = new Dictionary<string, string>();
			foreach (ATaskTempl task in Flatten(tasks.QuestsArray))
			{
				result.Tasks++;
				string key = task.m_usIDSpace + ":" + task.m_ID;
				string location;
				if (seen.TryGetValue(key, out location)) result.Issues.Add(new OrpheaIntegrityIssue { Severity = "Erro", Category = "Task duplicado", Description = "Missão " + key + " aparece mais de uma vez (primeira: " + location + ").", Value = task.m_ID });
				else seen[key] = task.Name;
			}
		}
		watch.Stop(); result.ElapsedMilliseconds = watch.ElapsedMilliseconds;
		return result;
	}

	private static IEnumerable<ATaskTempl> Flatten(ATaskTempl[] tasks)
	{
		if (tasks == null) yield break;
		foreach (ATaskTempl task in tasks)
		{
			if (task == null) continue;
			yield return task;
			foreach (ATaskTempl child in Flatten(task.pSub)) yield return child;
		}
	}
}

internal sealed class OrpheaIntegrityForm : Form
{
	private readonly eListCollection elements;
	private readonly TASKS tasks;
	private readonly DataGridView grid = new DataGridView();
	private readonly Label status = new Label();
	private readonly Button audit = new Button();
	private readonly Button correct = new Button();
	private OrpheaIntegrityResult current;
	private OrpheaIntegrityResult beforeCorrection;

	internal OrpheaIntegrityForm(eListCollection elements, TASKS tasks)
	{
		this.elements = elements; this.tasks = tasks;
		Text = "Orphea Core — Integridade avançada"; StartPosition = FormStartPosition.CenterParent; Size = new Size(1100, 680); MinimumSize = new Size(850, 520);
		grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false; grid.AutoGenerateColumns = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nível", DataPropertyName = "Severity", Width = 70 });
		grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Categoria", DataPropertyName = "Category", Width = 145 });
		grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Descrição", DataPropertyName = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
		status.Dock = DockStyle.Top; status.Height = 48; status.Padding = new Padding(10); status.Text = tasks == null || !tasks.FileLoaded ? "MODO SOMENTE ELEMENTS — tasks.data não carregado. Clique em Auditar para iniciar." : "Elements e Task prontos. Clique em Auditar para iniciar. Nenhum dado será alterado.";
		var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 54, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
		audit.Text = "Auditar agora"; audit.Width = 130; audit.Height = 32;
		correct.Text = "Corrigir referências selecionadas"; correct.Width = 230; correct.Height = 32; correct.Enabled = false;
		var export = new Button { Text = "Exportar relatório", Width = 145, Height = 32 };
		audit.Click += async delegate { await RunAudit("ANTES"); };
		correct.Click += async delegate { await CorrectSelected(); };
		export.Click += delegate { Export(); };
		bottom.Controls.Add(audit); bottom.Controls.Add(correct); bottom.Controls.Add(export);
		Controls.Add(grid); Controls.Add(status); Controls.Add(bottom);
	}

	private async Task RunAudit(string stage)
	{
		audit.Enabled = false; correct.Enabled = false; status.Text = "Auditando Elements, Task e referências..."; Cursor = Cursors.WaitCursor;
		try { current = await Task.Run(() => OrpheaIntegrityAuditor.Audit(elements, tasks)); if (stage == "ANTES") beforeCorrection = current; grid.DataSource = current.Issues; status.Text = current.Summary(stage); correct.Enabled = current.Issues.Any(x => x.Fixable); }
		catch (Exception ex) { OrpheaDiagnostics.RecordError(ex, "Auditoria de integridade", null); MessageBox.Show(OrpheaDiagnostics.FriendlyError(ex), "Falha na auditoria", MessageBoxButtons.OK, MessageBoxIcon.Error); }
		finally { audit.Enabled = true; Cursor = Cursors.Default; }
	}

	private async Task CorrectSelected()
	{
		if (current == null) return;
		var selected = grid.SelectedRows.Cast<DataGridViewRow>().Select(x => x.DataBoundItem as OrpheaIntegrityIssue).Where(x => x != null && x.Fixable).Distinct().ToList();
		if (selected.Count == 0) { MessageBox.Show("Selecione uma ou mais linhas classificadas como Erro e corrigíveis. Avisos de referência externa/opcional não podem ser alterados automaticamente.", "Nenhuma correção segura selecionada", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
		if (MessageBox.Show("Serão zeradas " + selected.Count + " referências que apontam para IDs inexistentes.\n\nUm snapshot do elements.data será criado antes da alteração. Continuar?", "Confirmar correção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
		OrpheaBackupManager.CreateSnapshot(elements.FileName, "elements.data (antes da correção de integridade)");
		bool wasChanged = elements.FileChanged;
		int changed = 0;
		foreach (OrpheaIntegrityIssue issue in selected) if (elements.SetValue(issue.ListIndex, issue.ItemIndex, issue.FieldIndex, "0", AutoSaveStage: true)) changed++;
		elements.FileChanged = wasChanged || changed > 0;
		MessageBox.Show(changed + " referência(s) corrigida(s) em memória. Revise o relatório DEPOIS e salve o Elements quando estiver satisfeito.", "Correção concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
		await RunAudit("DEPOIS");
	}

	private void Export()
	{
		if (current == null) return;
		using (var dialog = new SaveFileDialog { Filter = "Relatório de texto|*.txt", FileName = "integridade-orphea-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt" })
		if (dialog.ShowDialog(this) == DialogResult.OK)
		{
			var text = new StringBuilder();
			if (beforeCorrection != null && !ReferenceEquals(beforeCorrection, current)) { AppendResult(text, beforeCorrection, "ANTES"); text.AppendLine(); AppendResult(text, current, "DEPOIS"); }
			else AppendResult(text, current, "RELATÓRIO");
			File.WriteAllText(dialog.FileName, text.ToString(), Encoding.UTF8);
		}
	}

	private static void AppendResult(StringBuilder text, OrpheaIntegrityResult result, string stage)
	{
		text.AppendLine(result.Summary(stage)); text.AppendLine();
		foreach (var issue in result.Issues) text.AppendLine(issue.Severity + " | " + issue.Category + " | " + issue.Description);
	}
}
