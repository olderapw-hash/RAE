using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

internal static class OrpheaDiagnostics
{
	private static readonly object Sync = new object();
	internal static readonly string LogsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore", "logs");
	internal static long ElementsLoadMilliseconds { get; private set; }
	internal static long TasksLoadMilliseconds { get; private set; }
	internal static long PeakPrivateBytes { get; private set; }
	internal static int ReleasedEditors { get; private set; }
	private static Stopwatch taskWatch;
	internal static string CurrentContext { get; private set; }

	internal static void RecordElementsLoad(long milliseconds) { ElementsLoadMilliseconds = Math.Max(0, milliseconds); }
	internal static void StartTasksLoad() { taskWatch = Stopwatch.StartNew(); }
	internal static void FinishTasksLoad() { if (taskWatch != null) { taskWatch.Stop(); TasksLoadMilliseconds = taskWatch.ElapsedMilliseconds; taskWatch = null; } }
	internal static void SetContext(string context) { CurrentContext = context; }
	internal static void SamplePerformance(long privateBytes) { if (privateBytes > PeakPrivateBytes) PeakPrivateBytes = privateBytes; }
	internal static void RecordEditorReleased() { ReleasedEditors++; }

	internal static string RecordError(Exception exception, string operation, string context)
	{
		try
		{
			lock (Sync)
			{
				Directory.CreateDirectory(LogsDirectory);
				string path = Path.Combine(LogsDirectory, "erro-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".log");
				var text = new StringBuilder();
				text.AppendLine("Orphea Core " + Assembly.GetExecutingAssembly().GetName().Version);
				text.AppendLine("Data: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
				text.AppendLine("Operacao: " + operation);
				string effectiveContext = string.IsNullOrWhiteSpace(context) ? CurrentContext : context;
				text.AppendLine("Contexto: " + (string.IsNullOrWhiteSpace(effectiveContext) ? "nao informado" : effectiveContext));
				text.AppendLine("Resumo: " + FriendlyError(exception));
				text.AppendLine();
				text.AppendLine(exception == null ? "Erro desconhecido." : exception.ToString());
				File.WriteAllText(path, text.ToString(), Encoding.UTF8);
				return path;
			}
		}
		catch { return null; }
	}

	internal static string FriendlyError(Exception exception)
	{
		if (exception == null) return "Erro desconhecido.";
		if (exception is IndexOutOfRangeException) return "Um indice ficou fora dos limites da lista ou matriz.";
		if (exception is NullReferenceException) return "Um dado obrigatorio nao foi inicializado.";
		if (exception is UnauthorizedAccessException) return "O Windows negou acesso ao arquivo ou pasta.";
		if (exception is IOException) return "O arquivo esta em uso, indisponivel ou nao pode ser gravado.";
		if (exception is InvalidDataException) return "O arquivo ou campo possui uma estrutura invalida.";
		if (exception is OutOfMemoryException) return "A memoria disponivel nao foi suficiente para concluir a operacao.";
		return exception.GetBaseException().Message;
	}
}

internal sealed class OrpheaDiagnosticsCenter : Form
{
	private readonly Func<string> reportFactory;
	private readonly Label cpu = new Label();
	private readonly Label memory = new Label();
	private readonly Label elementsTime = new Label();
	private readonly Label tasksTime = new Label();
	private readonly Label managedHeap = new Label();
	private readonly Label editors = new Label();
	private readonly TextBox report = new TextBox();
	private readonly Timer timer = new Timer();
	private readonly Process process = Process.GetCurrentProcess();
	private TimeSpan previousCpu;
	private DateTime previousSample;

	internal OrpheaDiagnosticsCenter(Func<string> reportFactory, Action optimizeMemory)
	{
		this.reportFactory = reportFactory;
		Text = "Orphea Core — Central de Diagnóstico";
		StartPosition = FormStartPosition.CenterParent;
		MinimumSize = new Size(820, 560);
		Size = new Size(980, 680);
		var metrics = new TableLayoutPanel { Dock = DockStyle.Top, Height = 82, ColumnCount = 6, Padding = new Padding(10) };
		for (int i = 0; i < 6; i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666F));
		SetupMetric(cpu, "CPU"); SetupMetric(memory, "Memória"); SetupMetric(managedHeap, "Heap .NET"); SetupMetric(editors, "Editores"); SetupMetric(elementsTime, "Elements"); SetupMetric(tasksTime, "Task");
		metrics.Controls.Add(cpu, 0, 0); metrics.Controls.Add(memory, 1, 0); metrics.Controls.Add(managedHeap, 2, 0); metrics.Controls.Add(editors, 3, 0); metrics.Controls.Add(elementsTime, 4, 0); metrics.Controls.Add(tasksTime, 5, 0);
		report.Dock = DockStyle.Fill; report.Multiline = true; report.ReadOnly = true; report.ScrollBars = ScrollBars.Both; report.WordWrap = false; report.Font = new Font("Consolas", 9F);
		var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
		var refresh = NewButton("Atualizar diagnóstico", 155);
		var export = NewButton("Exportar relatório", 140);
		var openLogs = NewButton("Abrir pasta dos logs", 155);
		var optimize = NewButton("Otimizar memória", 140);
		refresh.Click += delegate { RefreshReport(); };
		export.Click += delegate { ExportReport(); };
		openLogs.Click += delegate { Directory.CreateDirectory(OrpheaDiagnostics.LogsDirectory); Process.Start(new ProcessStartInfo(OrpheaDiagnostics.LogsDirectory) { UseShellExecute = true }); };
		optimize.Click += delegate { optimizeMemory?.Invoke(); RefreshMetrics(); RefreshReport(); };
		buttons.Controls.Add(refresh); buttons.Controls.Add(export); buttons.Controls.Add(openLogs); buttons.Controls.Add(optimize);
		Controls.Add(report); Controls.Add(metrics); Controls.Add(buttons);
		previousCpu = process.TotalProcessorTime; previousSample = DateTime.UtcNow;
		timer.Interval = 1000; timer.Tick += delegate { RefreshMetrics(); }; timer.Start();
		FormClosed += delegate { timer.Stop(); timer.Dispose(); process.Dispose(); };
		RefreshMetrics(); RefreshReport();
	}

	private static void SetupMetric(Label label, string title) { label.Dock = DockStyle.Fill; label.TextAlign = ContentAlignment.MiddleCenter; label.BorderStyle = BorderStyle.FixedSingle; label.Text = title + "\n—"; }
	private static Button NewButton(string text, int width) { return new Button { Text = text, Width = width, Height = 32 }; }
	private void RefreshMetrics()
	{
		process.Refresh();
		DateTime now = DateTime.UtcNow; TimeSpan current = process.TotalProcessorTime;
		double elapsed = Math.Max(0.001, (now - previousSample).TotalSeconds);
		double usage = Math.Max(0, Math.Min(100, (current - previousCpu).TotalSeconds / elapsed / Environment.ProcessorCount * 100));
		previousCpu = current; previousSample = now;
		cpu.Text = "CPU\n" + usage.ToString("N1") + "%";
		memory.Text = "Memória\n" + (process.PrivateMemorySize64 / 1048576d).ToString("N0") + " MB";
		OrpheaDiagnostics.SamplePerformance(process.PrivateMemorySize64);
		managedHeap.Text = "Heap .NET\n" + (GC.GetTotalMemory(false) / 1048576d).ToString("N0") + " MB";
		editors.Text = "Editores\n" + Application.OpenForms.Cast<Form>().Count(f => f.Visible);
		elementsTime.Text = "Elements\n" + FormatTime(OrpheaDiagnostics.ElementsLoadMilliseconds);
		tasksTime.Text = "Task\n" + FormatTime(OrpheaDiagnostics.TasksLoadMilliseconds);
	}
	private static string FormatTime(long value) { return value <= 0 ? "não medido" : (value / 1000d).ToString("N2") + " s"; }
	private void RefreshReport() { try { report.Text = reportFactory(); } catch (Exception ex) { report.Text = "Falha ao gerar diagnóstico: " + OrpheaDiagnostics.FriendlyError(ex); } }
	private void ExportReport()
	{
		using (var dialog = new SaveFileDialog { Filter = "Relatório de texto|*.txt", FileName = "diagnostico-orphea-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt" })
			if (dialog.ShowDialog(this) == DialogResult.OK) { File.WriteAllText(dialog.FileName, report.Text, Encoding.UTF8); MessageBox.Show("Relatório exportado com sucesso.", "Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Information); }
	}
}
