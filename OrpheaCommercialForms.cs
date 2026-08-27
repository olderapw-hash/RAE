using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

internal static class OrpheaCommercialUi
{
	internal static readonly Color Background = Color.FromArgb(8, 14, 23);
	internal static readonly Color Header = Color.FromArgb(12, 23, 39);
	internal static readonly Color Surface = Color.FromArgb(16, 27, 44);
	internal static readonly Color SurfaceRaised = Color.FromArgb(20, 34, 54);
	internal static readonly Color Border = Color.FromArgb(38, 57, 82);
	internal static readonly Color Accent = Color.FromArgb(42, 112, 244);
	internal static readonly Color Text = Color.FromArgb(240, 244, 250);
	internal static readonly Color Muted = Color.FromArgb(143, 158, 180);
	internal static readonly Color Success = Color.FromArgb(53, 213, 138);

	internal static Image LoadLogo()
	{
		try
		{
			Assembly assembly = Assembly.GetExecutingAssembly();
			foreach (string name in assembly.GetManifestResourceNames())
			{
				if (!name.EndsWith("orphea-core-logo.png", StringComparison.OrdinalIgnoreCase)) continue;
				using (Stream stream = assembly.GetManifestResourceStream(name))
				using (var source = stream == null ? null : new Bitmap(stream))
					return source == null ? null : new Bitmap(source);
			}
		}
		catch { }
		return SystemIcons.Application.ToBitmap();
	}

	internal static string VersionText()
	{
		try
		{
			Assembly assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
			string location = assembly.Location;
			if (!string.IsNullOrEmpty(location))
			{
				string value = FileVersionInfo.GetVersionInfo(location).FileVersion;
				if (!string.IsNullOrWhiteSpace(value)) return value;
			}
			return assembly.GetName().Version == null ? "desconhecida" : assembly.GetName().Version.ToString();
		}
		catch { return "desconhecida"; }
	}

	internal static Button Button(string text, int width)
	{
		var button = new Button
		{
			Text = text,
			Width = width,
			Height = 38,
			FlatStyle = FlatStyle.Flat,
			BackColor = Accent,
			ForeColor = Color.White,
			Font = new Font("Segoe UI Semibold", 9F),
			Cursor = Cursors.Hand
		};
		button.FlatAppearance.BorderSize = 0;
		button.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 124, 255);
		button.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 95, 215);
		return button;
	}

	internal static Panel HeaderPanel(string title, string subtitle)
	{
		var panel = new Panel { Dock = DockStyle.Top, Height = 116, BackColor = Header, Padding = new Padding(28, 22, 28, 18) };
		var logo = new PictureBox { Location = new Point(28, 22), Size = new Size(60, 60), SizeMode = PictureBoxSizeMode.Zoom, Image = LoadLogo() };
		var brand = new Label { AutoSize = true, Location = new Point(104, 21), Font = new Font("Segoe UI Semibold", 17F), ForeColor = Color.White, Text = "ORPHEA " };
		var core = new Label { AutoSize = true, Location = new Point(209, 21), Font = new Font("Segoe UI Semibold", 17F), ForeColor = Accent, Text = "CORE" };
		var heading = new Label { AutoSize = true, Location = new Point(105, 54), Font = new Font("Segoe UI Semibold", 12.5F), ForeColor = Text, Text = title };
		var detail = new Label { AutoSize = true, Location = new Point(105, 80), Font = new Font("Segoe UI", 9F), ForeColor = Muted, Text = subtitle };
		panel.Controls.AddRange(new Control[] { logo, brand, core, heading, detail });
		return panel;
	}
}

internal sealed class OrpheaManualForm : Form
{
	private readonly ListBox topics = new ListBox();
	private readonly RichTextBox content = new RichTextBox();
	private readonly Dictionary<string, string> pages = new Dictionary<string, string>();

	internal OrpheaManualForm()
	{
		Text = "Orphea Core — Manual integrado";
		StartPosition = FormStartPosition.CenterParent;
		ClientSize = new Size(980, 680);
		MinimumSize = new Size(820, 580);
		BackColor = OrpheaCommercialUi.Background;
		ForeColor = OrpheaCommercialUi.Text;
		Font = new Font("Segoe UI", 9F);
		Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		AutoScaleMode = AutoScaleMode.Dpi;

		Controls.Add(BuildBody());
		Controls.Add(OrpheaCommercialUi.HeaderPanel("Manual integrado", "Referência prática para editar com segurança no Perfect World 1.7.4."));
		CreatePages();
		foreach (string key in pages.Keys) topics.Items.Add(key);
		topics.SelectedIndexChanged += delegate { ShowTopic(); };
		topics.SelectedIndex = 0;
	}

	private Control BuildBody()
	{
		var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 24, 28, 24), BackColor = OrpheaCommercialUi.Background };
		var sidebar = new Panel { Dock = DockStyle.Left, Width = 242, Padding = new Padding(0, 0, 18, 0), BackColor = OrpheaCommercialUi.Background };
		var label = new Label { Dock = DockStyle.Top, Height = 34, Text = "CONTEÚDO", Font = new Font("Segoe UI Semibold", 9F), ForeColor = OrpheaCommercialUi.Muted };
		topics.Dock = DockStyle.Fill;
		topics.BorderStyle = BorderStyle.None;
		topics.BackColor = OrpheaCommercialUi.Surface;
		topics.ForeColor = OrpheaCommercialUi.Text;
		topics.Font = new Font("Segoe UI Semibold", 10F);
		topics.ItemHeight = 38;
		topics.IntegralHeight = false;
		topics.DrawMode = DrawMode.OwnerDrawFixed;
		topics.DrawItem += DrawTopic;
		sidebar.Controls.Add(topics);
		sidebar.Controls.Add(label);

		var article = new Panel { Dock = DockStyle.Fill, Padding = new Padding(26, 22, 26, 18), BackColor = OrpheaCommercialUi.Surface };
		content.Dock = DockStyle.Fill;
		content.BorderStyle = BorderStyle.None;
		content.BackColor = OrpheaCommercialUi.Surface;
		content.ForeColor = Color.FromArgb(210, 220, 234);
		content.Font = new Font("Segoe UI", 10.5F);
		content.ReadOnly = true;
		content.DetectUrls = false;
		content.ScrollBars = RichTextBoxScrollBars.Vertical;
		var footer = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = OrpheaCommercialUi.Surface };
		var hint = new Label { Dock = DockStyle.Left, AutoSize = false, Width = 430, TextAlign = ContentAlignment.MiddleLeft, ForeColor = OrpheaCommercialUi.Muted, Text = "F1 abre este manual a qualquer momento." };
		var close = OrpheaCommercialUi.Button("Fechar", 118);
		close.Dock = DockStyle.Right;
		close.DialogResult = DialogResult.OK;
		footer.Controls.Add(close);
		footer.Controls.Add(hint);
		article.Controls.Add(content);
		article.Controls.Add(footer);
		body.Controls.Add(article);
		body.Controls.Add(sidebar);
		return body;
	}

	private void DrawTopic(object sender, DrawItemEventArgs e)
	{
		if (e.Index < 0) return;
		bool selected = (e.State & DrawItemState.Selected) != 0;
		using (var brush = new SolidBrush(selected ? Color.FromArgb(32, 76, 147) : OrpheaCommercialUi.Surface)) e.Graphics.FillRectangle(brush, e.Bounds);
		using (var textBrush = new SolidBrush(selected ? Color.White : Color.FromArgb(194, 205, 221)))
			e.Graphics.DrawString(topics.Items[e.Index].ToString(), topics.Font, textBrush, e.Bounds.Left + 14, e.Bounds.Top + 10);
	}

	private void CreatePages()
	{
		pages["Primeiros passos"] = "PRIMEIROS PASSOS\n\n1. Entre com sua conta do Orphea Core.\n2. A licença vinculada à conta será validada automaticamente.\n3. Abra o perfil do servidor 1.7.4 ou selecione a pasta do cliente.\n4. Confirme os caminhos de elements.data e tasks.data antes de editar.\n\nUse sempre uma cópia de trabalho. O Orphea cria cópias de emergência, mas elas não substituem o backup completo do servidor.";
		pages["Elements 1.7.4"] = "ELEMENTS.DATA\n\nO perfil homologado é PW v352 para o servidor 1.7.4. Abra o elements.data pela pasta element\\data do cliente.\n\n• Pesquise por ID ou nome.\n• Revise referências antes de excluir ou trocar IDs.\n• Use Salvar tudo para gravar alterações pendentes.\n• Depois de salvar, confirme a validação de integridade.\n\nNunca publique um arquivo que falhou na validação pós-salvamento.";
		pages["Task e referências"] = "TASKS.DATA E REFERÊNCIAS\n\nAo abrir o editor de Task pelo Orphea, o elements.data já carregado é compartilhado com o editor de missões. Isso fornece nomes e referências sem duplicar toda a base na memória.\n\n• Versão homologada: tasks.data 189.\n• Aguarde o indicador elements.data: Sim.\n• Salve pelo editor de Task e mantenha o backup gerado.\n• Se uma missão apresentar erro estrutural, restaure antes de insistir no salvamento.";
		pages["GShop e NPCGen"] = "GSHOP E NPCGEN\n\nEsses editores são abertos somente sob demanda pelo menu Editar. Fechar a janela deve liberar sua estrutura de memória quando for seguro.\n\nNo GShop, confira categoria, subcategoria, período de venda e IDs dos itens. No NPCGen, confirme mapa e versão antes de gravar. Não reutilize arquivos de outra versão sem validação.";
		pages["Salvar e recuperar"] = "SALVAMENTO E RECUPERAÇÃO\n\nAntes de cada gravação relevante, o Orphea cria uma cópia de emergência. O histórico e a recuperação ficam no menu Arquivo.\n\nFluxo recomendado:\n1. Salve.\n2. Aguarde a verificação do arquivo.\n3. Abra a Central de Diagnóstico.\n4. Teste uma cópia no cliente e no servidor.\n\nSe o programa for encerrado de forma inesperada, use Recuperação automática antes de continuar editando.";
		pages["Integridade"] = "INTEGRIDADE AVANÇADA\n\nA auditoria procura IDs duplicados, referências quebradas e incompatibilidades conhecidas. Avisos externos ou opcionais não são alterados automaticamente.\n\nLeia o relatório antes de usar qualquer correção. Correções automáticas exigem confirmação e uma cópia de segurança deve ser preservada.";
		pages["Diagnóstico"] = "CENTRAL DE DIAGNÓSTICO\n\nExibe CPU, memória privada, heap .NET, editores visíveis, tempos de carga e compatibilidade 1.7.4.\n\n• Atualizar diagnóstico: refaz as medições.\n• Otimizar memória: libera estruturas de editores já fechados.\n• Exportar relatório: gera um arquivo para suporte.\n• Abrir pasta dos logs: localiza falhas registradas em português.";
		pages["Conta e licença"] = "CONTA, LICENÇA E DISPOSITIVOS\n\nA autenticação acontece antes da validação da licença. Assim, você pode trocar de conta sem revogar manualmente a licença anterior.\n\nO contador no topo mostra o tempo restante em tempo real. Uma licença expirada ou revogada encerra a sessão. Dispositivos e permissões são administrados no painel /admin da VPS.";
		pages["Atualizações"] = "ATUALIZAÇÕES PROFISSIONAIS\n\nEscolha o canal Estável para produção ou Beta para validação antecipada. Pacotes são verificados por tamanho, SHA-256, versão interna e assinatura RSA.\n\nSe uma instalação falhar, o atualizador preserva a versão atual e tenta restaurar os arquivos anteriores. Consulte Ajuda > Notas de atualização para o histórico do canal.";
		pages["Solução de problemas"] = "SOLUÇÃO DE PROBLEMAS\n\nTravamento ou memória alta:\n• Feche editores secundários que não estiver usando.\n• Abra a Central de Diagnóstico e use Otimizar memória.\n\nTask sem nomes de itens:\n• Abra primeiro o elements.data e depois reabra o editor de Task.\n• Confirme elements.data: Sim na barra inferior.\n\nErro ao salvar:\n• Não substitua o arquivo válido.\n• Exporte o relatório e abra a pasta dos logs.\n• Restaure a cópia de emergência mais recente.";
	}

	private void ShowTopic()
	{
		if (topics.SelectedItem == null) return;
		string text;
		if (!pages.TryGetValue(topics.SelectedItem.ToString(), out text)) return;
		content.Text = text;
		content.Select(0, text.IndexOf('\n') < 0 ? text.Length : text.IndexOf('\n'));
		content.SelectionFont = new Font("Segoe UI Semibold", 18F);
		content.SelectionColor = OrpheaCommercialUi.Text;
		content.Select(0, 0);
	}
}

internal sealed class OrpheaTermsForm : Form
{
	internal OrpheaTermsForm()
	{
		Text = "Orphea Core — Termos de licença";
		StartPosition = FormStartPosition.CenterParent;
		ClientSize = new Size(820, 640);
		MinimumSize = new Size(700, 520);
		BackColor = OrpheaCommercialUi.Background;
		ForeColor = OrpheaCommercialUi.Text;
		Font = new Font("Segoe UI", 9F);
		Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		AutoScaleMode = AutoScaleMode.Dpi;

		var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 24, 30, 22), BackColor = OrpheaCommercialUi.Background };
		var text = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = OrpheaCommercialUi.Surface, ForeColor = Color.FromArgb(210, 220, 234), Font = new Font("Segoe UI", 10F), Padding = new Padding(20), Text = TermsText() };
		var footer = new Panel { Dock = DockStyle.Bottom, Height = 58, Padding = new Padding(0, 14, 0, 0), BackColor = OrpheaCommercialUi.Background };
		var close = OrpheaCommercialUi.Button("Fechar", 126);
		close.Dock = DockStyle.Right;
		close.DialogResult = DialogResult.OK;
		footer.Controls.Add(close);
		body.Controls.Add(text);
		body.Controls.Add(footer);
		Controls.Add(body);
		Controls.Add(OrpheaCommercialUi.HeaderPanel("Termos de licença", "Condições de uso do software e proteção dos dados do servidor."));
	}

	private static string TermsText()
	{
		return "TERMOS DE USO DO ORPHEA CORE — EDIÇÃO 2026\n\n" +
			"1. LICENÇA DE USO\nA licença concede ao titular e aos dispositivos autorizados o direito de usar o Orphea Core durante sua vigência. A licença é vinculada à conta e não transfere propriedade do software.\n\n" +
			"2. CREDENCIAIS E DISPOSITIVOS\nO titular é responsável por proteger sua conta. Sessões, máquinas autorizadas e ações administrativas podem ser registradas para segurança e suporte.\n\n" +
			"3. ARQUIVOS DO SERVIDOR\nO usuário continua responsável pelos arquivos editados e pela implantação no cliente ou servidor. Faça backup e valide em ambiente de testes antes de publicar.\n\n" +
			"4. ATUALIZAÇÕES E SEGURANÇA\nO software pode exigir uma versão mínima por motivos de integridade. Pacotes oficiais são verificados por assinatura e hash. Não contorne os controles de licença, atualização ou integridade.\n\n" +
			"5. LIMITAÇÃO OPERACIONAL\nFerramentas de correção automática atuam somente após confirmação. Arquivos modificados por terceiros ou incompatíveis com Perfect World 1.7.4 podem exigir recuperação manual.\n\n" +
			"6. REVOGAÇÃO\nA licença ou sessão pode ser encerrada quando expirar, for revogada pelo administrador ou exceder o limite autorizado de dispositivos.\n\n" +
			"7. PRIVACIDADE TÉCNICA\nO serviço processa os dados mínimos necessários para autenticação, licença, dispositivo, auditoria e atualização. Senhas não devem ser armazenadas em texto aberto pelo aplicativo.\n\n" +
			"8. ACEITE\nO uso continuado do Orphea Core confirma a ciência destes termos e das regras comerciais definidas pelo fornecedor da licença.";
	}
}

internal sealed class OrpheaAboutForm : Form
{
	internal OrpheaAboutForm()
	{
		Text = "Sobre o Orphea Core";
		StartPosition = FormStartPosition.CenterParent;
		FormBorderStyle = FormBorderStyle.FixedDialog;
		MaximizeBox = false;
		MinimizeBox = false;
		ClientSize = new Size(760, 550);
		BackColor = OrpheaCommercialUi.Background;
		ForeColor = OrpheaCommercialUi.Text;
		Font = new Font("Segoe UI", 9F);
		Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		AutoScaleMode = AutoScaleMode.Dpi;

		Controls.Add(BuildBody());
		Controls.Add(OrpheaCommercialUi.HeaderPanel("Edição comercial para Perfect World 1.7.4", "Edição, diagnóstico, recuperação e atualização em uma única suíte."));
	}

	private Control BuildBody()
	{
		var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 24, 28, 20), BackColor = OrpheaCommercialUi.Background };
		var info = new TableLayoutPanel { Dock = DockStyle.Top, Height = 154, ColumnCount = 2, RowCount = 2, BackColor = OrpheaCommercialUi.Background };
		info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
		info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
		info.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
		info.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
		info.Controls.Add(Card("VERSÃO INSTALADA", OrpheaCommercialUi.VersionText()), 0, 0);
		info.Controls.Add(Card("COMPATIBILIDADE", "Perfect World 1.7.4 • Elements 352 • Task 189"), 1, 0);
		info.Controls.Add(Card("CONTA", AccountText()), 0, 1);
		info.Controls.Add(Card("LICENÇA", LicenseText()), 1, 1);

		var security = new Panel { Dock = DockStyle.Top, Height = 150, Padding = new Padding(20, 16, 20, 14), BackColor = OrpheaCommercialUi.Surface };
		var heading = new Label { Dock = DockStyle.Top, Height = 28, Font = new Font("Segoe UI Semibold", 11F), ForeColor = OrpheaCommercialUi.Text, Text = "Proteção da instalação" };
		var details = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(190, 204, 222), Text = "✓ Pacotes assinados com RSA-3072 e verificados por SHA-256\n✓ Proteção contra downgrade e versão interna divergente\n✓ Recuperação automática e backups versionados\n✓ Sessão, licença e permissões validadas pela conta" };
		security.Controls.Add(details);
		security.Controls.Add(heading);

		var footer = new Panel { Dock = DockStyle.Bottom, Height = 62, Padding = new Padding(0, 16, 0, 0), BackColor = OrpheaCommercialUi.Background };
		var close = OrpheaCommercialUi.Button("Fechar", 116);
		close.Dock = DockStyle.Right;
		close.DialogResult = DialogResult.OK;
		var terms = OrpheaCommercialUi.Button("Termos", 116);
		terms.Dock = DockStyle.Right;
		terms.Margin = new Padding(0, 0, 10, 0);
		terms.BackColor = OrpheaCommercialUi.SurfaceRaised;
		terms.FlatAppearance.BorderSize = 1;
		terms.FlatAppearance.BorderColor = OrpheaCommercialUi.Border;
		terms.Click += delegate { using (var form = new OrpheaTermsForm()) form.ShowDialog(this); };
		var manual = OrpheaCommercialUi.Button("Abrir manual", 132);
		manual.Dock = DockStyle.Left;
		manual.Click += delegate { using (var form = new OrpheaManualForm()) form.ShowDialog(this); };
		footer.Controls.Add(close);
		footer.Controls.Add(terms);
		footer.Controls.Add(manual);

		var copyright = new Label { Dock = DockStyle.Bottom, Height = 30, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(84, 101, 127), Text = "Orphea Core © 2026  •  Ambiente protegido  •  Windows x64" };
		body.Controls.Add(copyright);
		body.Controls.Add(footer);
		body.Controls.Add(security);
		body.Controls.Add(info);
		return body;
	}

	private static Control Card(string title, string value)
	{
		var card = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 10), Padding = new Padding(16, 10, 16, 8), BackColor = OrpheaCommercialUi.Surface };
		var caption = new Label { Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI Semibold", 8F), ForeColor = OrpheaCommercialUi.Muted, Text = title };
		var text = new Label { Dock = DockStyle.Fill, AutoEllipsis = true, Font = new Font("Segoe UI Semibold", 9.5F), ForeColor = OrpheaCommercialUi.Text, Text = value, TextAlign = ContentAlignment.MiddleLeft };
		card.Controls.Add(text);
		card.Controls.Add(caption);
		return card;
	}

	private static string AccountText()
	{
		var user = OrpheaUserSessionClient.Current;
		if (user == null) return "Não identificada";
		return string.IsNullOrWhiteSpace(user.DisplayName) ? user.Username : user.DisplayName + " (" + user.Username + ")";
	}

	private static string LicenseText()
	{
		var state = OrpheaLicenseClient.CurrentState;
		if (state == null) return "Não carregada";
		return state.ExpiresAtUtc.HasValue ? "Válida até " + state.ExpiresAtUtc.Value.ToLocalTime().ToString("dd/MM/yyyy HH:mm") : "Vitalícia";
	}
}
