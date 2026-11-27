using BibliothequeITBS.Controllers;
using BibliothequeITBS.Models;

namespace BibliothequeITBS.Views;

public sealed partial class LoginView : Form
{
    private readonly AuthController controller = new();
    private readonly TextBox username = new();
    private readonly TextBox password = new();

    public AppUser? AuthenticatedUser { get; private set; }

    public LoginView()
    {
        Text = "Bibliothèque ITBS | Connexion";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(940, 590);
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var left = new Panel { Dock = DockStyle.Left, Width = 390, BackColor = Color.FromArgb(17, 35, 63) };
        var brand = new Label { Text = "ITBS", Font = new Font("Segoe UI", 38, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(48, 72) };
        var titleLeft = new Label { Text = "Bibliothèque\nintelligente", Font = new Font("Segoe UI", 25, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(48, 160) };
        var sub = new Label { Text = "Un espace de savoir,\nun accès simplifié.", Font = new Font("Segoe UI", 12), ForeColor = Color.FromArgb(190, 205, 225), AutoSize = true, Location = new Point(52, 285) };
        var footer = new Label { Text = "IT BUSINESS SCHOOL  •  2026", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.FromArgb(135, 157, 184), AutoSize = true, Location = new Point(52, 535) };
        left.Controls.AddRange(new Control[] { brand, titleLeft, sub, footer });

        var heading = new Label { Text = "Bienvenue", Font = new Font("Segoe UI", 25, FontStyle.Bold), ForeColor = Color.FromArgb(22, 42, 70), AutoSize = true, Location = new Point(465, 95) };
        var desc = new Label { Text = "Connectez-vous pour accéder à votre espace bibliothèque.", Font = new Font("Segoe UI", 10), ForeColor = Color.Gray, AutoSize = true, Location = new Point(468, 145) };
        var userLabel = FieldLabel("Identifiant", 468, 220);
        username.SetBounds(468, 247, 390, 44); StyleInput(username); username.Text = "etudiant";
        var passLabel = FieldLabel("Mot de passe", 468, 315);
        password.SetBounds(468, 342, 390, 44); StyleInput(password); password.UseSystemPasswordChar = true; password.Text = "1234";
        var login = new Button { Text = "Se connecter   →", Bounds = new Rectangle(468, 420, 390, 48), BackColor = Color.FromArgb(37, 99, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
        login.FlatAppearance.BorderSize = 0; login.Click += (_, _) => SignIn();
        var hint = new Label { Text = "Démo étudiant : etudiant / 1234     •     Bibliothécaire : biblio / 1234", Font = new Font("Segoe UI", 8), ForeColor = Color.Gray, AutoSize = true, Location = new Point(468, 490) };
        Controls.AddRange(new Control[] { left, heading, desc, userLabel, username, passLabel, password, login, hint });
        AcceptButton = login;
    }

    private static Label FieldLabel(string text, int x, int y) => new() { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(65, 80, 100) };
    private static void StyleInput(TextBox box) { box.Font = new Font("Segoe UI", 11); box.BorderStyle = BorderStyle.FixedSingle; }

    private void InitializeComponent()
    {
        SuspendLayout();
        // 
        // LoginView
        // 
        ClientSize = new Size(282, 253);
        Name = "LoginView";
        Load += LoginView_Load;
        ResumeLayout(false);

    }

    private void SignIn()
    {
        AuthenticatedUser = controller.Login(username.Text, password.Text);
        if (AuthenticatedUser is null) { MessageBox.Show("Identifiant ou mot de passe incorrect.", "Connexion refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        DialogResult = DialogResult.OK; Close();
    }

    private void LoginView_Load(object sender, EventArgs e)
    {

    }
}