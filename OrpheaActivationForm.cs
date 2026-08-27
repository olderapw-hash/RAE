using System;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

internal sealed class OrpheaActivationForm : Form
{
	private readonly TextBox keyBox = new TextBox();
	private readonly Label status = new Label();
	private readonly Button activateButton;
	internal bool ContinueAllowed { get; private set; }

	internal OrpheaActivationForm()
	{
		Text = "Orphea Core — Ativação";
		StartPosition = FormStartPosition.CenterScreen;
		FormBorderStyle = FormBorderStyle.FixedDialog;
		MaximizeBox = false;
		MinimizeBox = false;
		ClientSize = new Size(520, 310);
		BackColor = Color.FromArgb(20, 24, 32);
		ForeColor = Color.White;
		Font = new Font("Segoe UI", 9F);

		var title = new Label { Text = "ORPHEA CORE", Font = new Font("Segoe UI Semibold", 20F), ForeColor = Color.FromArgb(88, 180, 255), AutoSize = true, Location = new Point(30, 24) };
		var subtitle = new Label { Text = "Ative sua licença para vincular este dispositivo.", AutoSize = true, ForeColor = Color.Gainsboro, Location = new Point(34, 69) };
		var keyLabel = new Label { Text = "Chave de licença", AutoSize = true, Location = new Point(34, 112) };
		keyBox.Location = new Point(37, 136);
		keyBox.Size = new Size(446, 30);
		keyBox.Font = new Font("Consolas", 11F);
		keyBox.CharacterCasing = CharacterCasing.Upper;

		activateButton = new Button { Text = "Ativar licença", Location = new Point(287, 184), Size = new Size(196, 38), BackColor = Color.FromArgb(30, 120, 210), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
		activateButton.Click += ActivateClick;
		status.Location = new Point(37, 238);
		status.Size = new Size(446, 46);
		status.ForeColor = Color.Silver;
		Controls.AddRange(new Control[] { title, subtitle, keyLabel, keyBox, activateButton, status });
		AcceptButton = activateButton;

		var cached = OrpheaLicenseClient.Load();
		if (cached != null)
		{
			try { cached = OrpheaLicenseClient.Refresh(cached); }
			catch (WebException) { /* O servidor está indisponível: respeita a janela offline já validada. */ }
			catch (InvalidOperationException ex)
			{
				OrpheaLicenseClient.Clear();
				cached = null;
				status.Text = ex.Message;
				status.ForeColor = Color.FromArgb(255, 120, 120);
			}
		}
		if (cached != null)
		{
			ContinueAllowed = true;
			status.Text = "Licença ativa neste dispositivo. Validação offline até " + cached.OfflineUntilUtc.ToLocalTime().ToString("g") + ".";
			status.ForeColor = Color.FromArgb(80, 220, 125);
			status.Text = "✓ Chave validada com sucesso.\n" + status.Text;
			activateButton.Text = "Continuar";
			activateButton.Click -= ActivateClick;
			activateButton.Click += (sender, args) => { DialogResult = DialogResult.OK; Close(); };
			activateButton.Enabled = false;
			var autoOpenTimer = new Timer { Interval = 1300 };
			autoOpenTimer.Tick += (sender, args) => { autoOpenTimer.Stop(); autoOpenTimer.Dispose(); DialogResult = DialogResult.OK; Close(); };
			autoOpenTimer.Start();
		}
	}

	private void ActivateClick(object sender, EventArgs args)
	{
		try
		{
			status.Text = "Validando licença...";
			UseWaitCursor = true;
			Application.DoEvents();
			OrpheaLicenseClient.Activate(keyBox.Text);
			ContinueAllowed = true;
			status.Text = "✓ Chave validada com sucesso.";
			status.ForeColor = Color.FromArgb(80, 220, 125);
			activateButton.Enabled = false;
			var closeTimer = new Timer { Interval = 1300 };
			closeTimer.Tick += (tickSender, tickArgs) => { closeTimer.Stop(); closeTimer.Dispose(); DialogResult = DialogResult.OK; Close(); };
			closeTimer.Start();
		}
		catch (Exception ex)
		{
			status.Text = ex.Message;
			status.ForeColor = Color.FromArgb(255, 120, 120);
		}
		finally
		{
			UseWaitCursor = false;
		}
	}
}
