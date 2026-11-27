namespace BibliothequeITBS.Views;

partial class LoginView
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelLeft = new Panel();
        lblBrand = new Label();
        lblTitleLeft = new Label();
        lblSub = new Label();
        lblFooter = new Label();
        lblHeading = new Label();
        lblDesc = new Label();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnLogin = new Button();
        lblHint = new Label();
        panelLeft.SuspendLayout();
        SuspendLayout();

        // panelLeft
        panelLeft.BackColor = Color.FromArgb(17, 35, 63);
        panelLeft.Controls.Add(lblBrand);
        panelLeft.Controls.Add(lblTitleLeft);
        panelLeft.Controls.Add(lblSub);
        panelLeft.Controls.Add(lblFooter);
        panelLeft.Dock = DockStyle.Left;
        panelLeft.Location = new Point(0, 0);
        panelLeft.Name = "panelLeft";
        panelLeft.Size = new Size(390, 590);
        panelLeft.TabIndex = 0;

        // lblBrand
        lblBrand.AutoSize = true;
        lblBrand.Font = new Font("Segoe UI", 38F, FontStyle.Bold, GraphicsUnit.Point);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(48, 72);
        lblBrand.Name = "lblBrand";
        lblBrand.Text = "ITBS";

        // lblTitleLeft
        lblTitleLeft.AutoSize = true;
        lblTitleLeft.Font = new Font("Segoe UI", 25F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitleLeft.ForeColor = Color.White;
        lblTitleLeft.Location = new Point(48, 160);
        lblTitleLeft.Name = "lblTitleLeft";
        lblTitleLeft.Text = "Bibliothèque\nintelligente";

        // lblSub
        lblSub.AutoSize = true;
        lblSub.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
        lblSub.ForeColor = Color.FromArgb(190, 205, 225);
        lblSub.Location = new Point(52, 285);
        lblSub.Name = "lblSub";
        lblSub.Text = "Un espace de savoir,\nun accès simplifié.";

        // lblFooter
        lblFooter.AutoSize = true;
        lblFooter.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
        lblFooter.ForeColor = Color.FromArgb(135, 157, 184);
        lblFooter.Location = new Point(52, 535);
        lblFooter.Name = "lblFooter";
        lblFooter.Text = "IT BUSINESS SCHOOL  •  2026";

        // lblHeading
        lblHeading.AutoSize = true;
        lblHeading.Font = new Font("Segoe UI", 25F, FontStyle.Bold, GraphicsUnit.Point);
        lblHeading.ForeColor = Color.FromArgb(22, 42, 70);
        lblHeading.Location = new Point(465, 95);
        lblHeading.Name = "lblHeading";
        lblHeading.Text = "Bienvenue";

        // lblDesc
        lblDesc.AutoSize = true;
        lblDesc.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblDesc.ForeColor = Color.Gray;
        lblDesc.Location = new Point(468, 145);
        lblDesc.Name = "lblDesc";
        lblDesc.Text = "Connectez-vous pour accéder à votre espace bibliothèque.";

        // lblUsername
        lblUsername.AutoSize = true;
        lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblUsername.ForeColor = Color.FromArgb(65, 80, 100);
        lblUsername.Location = new Point(468, 220);
        lblUsername.Name = "lblUsername";
        lblUsername.Text = "Identifiant";

        // txtUsername
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtUsername.Location = new Point(468, 247);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(390, 27);
        txtUsername.TabIndex = 0;
        txtUsername.Text = "etudiant";

        // lblPassword
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblPassword.ForeColor = Color.FromArgb(65, 80, 100);
        lblPassword.Location = new Point(468, 315);
        lblPassword.Name = "lblPassword";
        lblPassword.Text = "Mot de passe";

        // txtPassword
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtPassword.Location = new Point(468, 342);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(390, 27);
        txtPassword.TabIndex = 1;
        txtPassword.Text = "1234";
        txtPassword.UseSystemPasswordChar = true;

        // btnLogin
        btnLogin.BackColor = Color.FromArgb(37, 99, 180);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(468, 420);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(390, 48);
        btnLogin.TabIndex = 2;
        btnLogin.Text = "Se connecter   →";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;

        // lblHint
        lblHint.AutoSize = true;
        lblHint.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
        lblHint.ForeColor = Color.Gray;
        lblHint.Location = new Point(468, 490);
        lblHint.Name = "lblHint";
        lblHint.Text = "Démo étudiant : etudiant / 1234     •     Bibliothécaire : biblio / 1234";

        // LoginView
        AcceptButton = btnLogin;
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.White;
        ClientSize = new Size(940, 590);
        Controls.Add(panelLeft);
        Controls.Add(lblHeading);
        Controls.Add(lblDesc);
        Controls.Add(lblUsername);
        Controls.Add(txtUsername);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);
        Controls.Add(lblHint);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginView";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bibliothèque ITBS | Connexion";
        panelLeft.ResumeLayout(false);
        panelLeft.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    private Panel panelLeft;
    private Label lblBrand;
    private Label lblTitleLeft;
    private Label lblSub;
    private Label lblFooter;
    private Label lblHeading;
    private Label lblDesc;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnLogin;
    private Label lblHint;
}