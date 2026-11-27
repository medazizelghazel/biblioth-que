using BibliothequeITBS.Controllers;
using BibliothequeITBS.Data;
using BibliothequeITBS.Models;
using QRCoder;
using System.Data;
using System.Drawing;
using System.Globalization;

namespace BibliothequeITBS.Views;

public sealed class MainView : Form
{
    private readonly AppUser user;
    private readonly DashboardController dashboard = new();
    private readonly CatalogueController catalogue = new();
    private readonly LoanController loans = new();
    private readonly ReservationController reservations = new();
    private readonly SpaceController spaces = new();
    private readonly NotificationController notifications = new();
    private readonly Panel content = new();
    private readonly Label pageTitle = new();
    private readonly Color navy = Color.FromArgb(17, 35, 63);
    private readonly Color blue = Color.FromArgb(37, 99, 180);
    private readonly Color bg = Color.FromArgb(245, 247, 251);
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 60000 };

    public MainView(AppUser currentUser)
    {
        user = currentUser;
        Text = "Bibliothèque ITBS";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 700);
        BackColor = bg; Font = new Font("Segoe UI", 9);
        BuildShell();
        loans.RunAutomaticRules();
        timer.Tick += (_, _) => { loans.RunAutomaticRules(); };
        timer.Start();
        ShowDashboard();
    }

    // ---------- Structure générale ----------

    private void BuildShell()
    {
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 235, BackColor = navy };
        var brand = new Label { Text = "ITBS  /  BIBLIOTHÈQUE", ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(22, 28), AutoSize = true };
        var line = new Panel { BackColor = Color.FromArgb(55, 75, 105), Location = new Point(18, 72), Size = new Size(198, 1) };
        var userCard = new Panel { Location = new Point(15, 91), Size = new Size(205, 68), BackColor = Color.FromArgb(29, 52, 83) };
        userCard.Controls.Add(new Label { Text = user.Nom, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(12, 12), AutoSize = true });
        userCard.Controls.Add(new Label { Text = user.RoleLabel, ForeColor = Color.FromArgb(166, 190, 220), Location = new Point(12, 37), AutoSize = true });
        sidebar.Controls.AddRange(new Control[] { brand, line, userCard });
        int y = 185;
        AddNav(sidebar, "⌂   Tableau de bord", y, ShowDashboard); y += 48;
        AddNav(sidebar, "▤   Catalogue des livres", y, ShowCatalogue); y += 48;
        AddNav(sidebar, "⇄   Emprunts", y, ShowLoans); y += 48;
        AddNav(sidebar, "▦   Réservations", y, ShowReservations); y += 48;
        if (user.IsLibrarian)
        {
            AddNav(sidebar, "☷   Catégories", y, ShowCategories); y += 48;
            AddNav(sidebar, "⌖   Zones & places", y, ShowSpaces); y += 48;
            AddNav(sidebar, "▣   Accès & QR Code", y, ShowAccess); y += 48;
        }
        AddNav(sidebar, "✉   Notifications", y, ShowNotifications);
        var bottom = new Button { Text = "↪   Déconnexion", Dock = DockStyle.Bottom, Height = 48, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(220, 230, 242), BackColor = navy, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0) };
        bottom.FlatAppearance.BorderSize = 0; bottom.Click += (_, _) => Close(); sidebar.Controls.Add(bottom);

        // barre du haut : titre à gauche, date alignée à droite quelle que soit la taille de la fenêtre
        var top = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Color.White };
        pageTitle.AutoSize = false;
        pageTitle.SetBounds(28, 0, 700, 78);
        pageTitle.TextAlign = ContentAlignment.MiddleLeft;
        pageTitle.Font = new Font("Segoe UI", 19, FontStyle.Bold);
        pageTitle.ForeColor = navy;
        var date = new Label { Text = DateTime.Now.ToString("dddd dd MMMM yyyy", new CultureInfo("fr-FR")), AutoSize = true, ForeColor = Color.Gray };
        void PlaceDate() => date.Location = new Point(Math.Max(0, top.ClientSize.Width - date.Width - 28), (top.Height - date.Height) / 2);
        top.Resize += (_, _) => PlaceDate();
        top.Controls.AddRange(new Control[] { pageTitle, date });
        PlaceDate();

        content.Dock = DockStyle.Fill; content.Padding = new Padding(26); content.BackColor = bg;
        Controls.Add(content); Controls.Add(top); Controls.Add(sidebar);
    }

    private void AddNav(Control parent, string text, int y, Action action)
    {
        var b = new Button { Text = text, Location = new Point(12, y), Size = new Size(211, 42), FlatStyle = FlatStyle.Flat, BackColor = navy, ForeColor = Color.FromArgb(215, 226, 240), Font = new Font("Segoe UI", 9, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0; b.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 63, 99);
        b.Click += (_, _) => action(); parent.Controls.Add(b);
    }

    private void SetPage(string title)
    {
        content.Controls.Clear(); pageTitle.Text = title;
    }

    // ---------- Tableau de bord ----------

    private void ShowDashboard()
    {
        SetPage("Tableau de bord");
        var intro = new Label { Text = $"Bonjour {user.Nom} 👋\nVoici un aperçu de l'activité de la bibliothèque.", AutoSize = true, Font = new Font("Segoe UI", 11), ForeColor = Color.FromArgb(90, 105, 125), Location = new Point(28, 12) };
        content.Controls.Add(intro);
        var cards = new FlowLayoutPanel { Location = new Point(22, 90), Size = new Size(content.ClientSize.Width - 45, 150), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, WrapContents = true };
        foreach (var item in dashboard.GetStatistics(user))
        {
            var card = new Panel { Size = new Size(220, 112), BackColor = Color.White, Margin = new Padding(7), Padding = new Padding(16) };
            card.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, Color.FromArgb(229, 234, 242), 1, ButtonBorderStyle.Solid, Color.FromArgb(229, 234, 242), 1, ButtonBorderStyle.Solid, Color.FromArgb(229, 234, 242), 1, ButtonBorderStyle.Solid, Color.FromArgb(229, 234, 242), 1, ButtonBorderStyle.Solid);
            card.Controls.Add(new Label { Text = item.Value.ToString(), Font = new Font("Segoe UI", 25, FontStyle.Bold), ForeColor = blue, Location = new Point(16, 12), AutoSize = true });
            card.Controls.Add(new Label { Text = item.Key, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(90, 105, 125), Location = new Point(17, 70), AutoSize = true });
            cards.Controls.Add(card);
        }
        content.Controls.Add(cards);
        var note = new Panel { Location = new Point(29, 270), Size = new Size(720, 105), BackColor = Color.FromArgb(232, 241, 252) };
        note.Controls.Add(new Label { Text = "ESPACE BIBLIOTHÈQUE ITBS", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = blue, Location = new Point(18, 16), AutoSize = true });
        note.Controls.Add(new Label { Text = "Consultez le catalogue, suivez vos emprunts et gérez vos réservations depuis un seul espace.", Font = new Font("Segoe UI", 10), ForeColor = navy, Location = new Point(18, 45), AutoSize = true });
        content.Controls.Add(note);
    }

    // ---------- Catalogue ----------

    private void ShowCatalogue()
    {
        SetPage("Catalogue des livres");
        const int pageSize = 10;
        int page = 1;

        var search = new TextBox { PlaceholderText = "Titre, auteur, ISBN ou mot-clé", Width = 280, Font = new Font("Segoe UI", 10) };
        var cats = catalogue.GetCategories();
        var all = cats.NewRow(); all["Id"] = 0L; all["Nom"] = "Toutes les catégories";
        cats.Rows.InsertAt(all, 0);
        var cat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200, Font = new Font("Segoe UI", 10), DataSource = cats, DisplayMember = "Nom", ValueMember = "Id" };
        var pageLabel = new Label { AutoSize = true, Margin = new Padding(10, 10, 0, 0), ForeColor = Color.FromArgb(90, 105, 125) };

        var grid = CreateGrid();
        var bar = Toolbar(search, cat);

        void Reload()
        {
            var kw = search.Text.Trim();
            var cid = cat.SelectedValue is null ? 0 : Convert.ToInt64(cat.SelectedValue);
            var total = catalogue.CountBooks(kw, cid);
            var pages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
            page = Math.Min(Math.Max(page, 1), pages);
            grid.DataSource = catalogue.GetBooks(kw, cid, page, pageSize);
            pageLabel.Text = $"Page {page} / {pages}   ({total} livre(s))";
        }
        void NewSearch() { page = 1; Reload(); }

        // regroupement visuel : la couleur change à chaque nouvelle catégorie
        grid.DataBindingComplete += (_, _) =>
        {
            string? last = null; bool alt = false;
            foreach (DataGridViewRow r in grid.Rows)
            {
                var c = r.Cells["Catégorie"].Value?.ToString();
                if (c != last) { alt = !alt; last = c; }
                r.DefaultCellStyle.BackColor = alt ? Color.White : Color.FromArgb(240, 245, 252);
            }
        };

        search.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; NewSearch(); } };
        cat.SelectedIndexChanged += (_, _) => NewSearch();

        AddAction(bar, "Rechercher", NewSearch);
        AddAction(bar, "Actualiser", () => { search.Clear(); cat.SelectedIndex = 0; NewSearch(); });
        AddAction(bar, "Fiche", () => { if (SelectedId(grid) is long id) ShowBookDetail(id); });
        AddAction(bar, "◀", () => { page--; Reload(); });
        AddAction(bar, "▶", () => { page++; Reload(); });
        bar.Controls.Add(pageLabel);

        if (user.IsLibrarian)
        {
            AddAction(bar, "＋ Ajouter", () => EditBook(null, Reload));
            AddAction(bar, "Modifier", () => { if (SelectedId(grid) is long id) EditBook(id, Reload); });
            AddAction(bar, "Supprimer", () => RunSafe(() =>
            {
                if (SelectedId(grid) is long id && Confirm("Supprimer ce livre ?")) catalogue.DeleteBook(id);
                Reload();
            }));
        }

        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0 && SelectedId(grid) is long id) ShowBookDetail(id); };
        Reload();
        content.Controls.Add(grid); content.Controls.Add(bar);
    }

    private void ShowBookDetail(long id)
    {
        var row = catalogue.GetBookDetail(id);
        if (row is null) { MessageBox.Show("Ce livre n'existe plus."); return; }

        var available = Convert.ToInt32(row["Disponibles"]);
        var total = Convert.ToInt32(row["NbExemplaires"]);
        var next = row["ProchainRetour"] is DBNull || row["ProchainRetour"] is null
            ? "—"
            : DateTime.Parse(row["ProchainRetour"].ToString()!).ToString("dd/MM/yyyy");

        using var f = CreateDialog("Fiche du livre", 500, 400);
        f.Controls.Add(new Label { Text = row["Titre"].ToString(), Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = navy, Bounds = new Rectangle(30, 25, 440, 60) });

        void Line(string label, string value, int y)
        {
            f.Controls.Add(new Label { Text = label, Bounds = new Rectangle(30, y, 150, 25), ForeColor = Color.FromArgb(70, 85, 105), Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            f.Controls.Add(new Label { Text = value, Bounds = new Rectangle(190, y, 280, 25), ForeColor = Color.FromArgb(45, 58, 76) });
        }
        Line("Auteur", row["Auteur"].ToString()!, 100);
        Line("Catégorie", row["Categorie"].ToString()!, 135);
        Line("ISBN", string.IsNullOrWhiteSpace(row["ISBN"].ToString()) ? "—" : row["ISBN"].ToString()!, 170);
        Line("Exemplaires", total.ToString(), 205);
        Line("Prochain retour prévu", next, 240);

        var badge = new Label
        {
            Text = available > 0 ? $"Disponible ({available} sur {total})" : "Indisponible",
            Bounds = new Rectangle(30, 285, 440, 36),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = available > 0 ? Color.FromArgb(22, 101, 52) : Color.FromArgb(153, 27, 27),
            BackColor = available > 0 ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226)
        };
        f.Controls.Add(badge);

        var close = PrimaryButton("Fermer", 30, 340, 440);
        close.Click += (_, _) => f.Close();
        f.Controls.Add(close);
        f.ShowDialog(this);
    }

    private void EditBook(long? id, Action onSaved)
    {
        var categories = catalogue.GetCategories();
        if (categories.Rows.Count == 0) { MessageBox.Show("Ajoutez d'abord une catégorie."); return; }
        using var f = CreateDialog(id.HasValue ? "Modifier un livre" : "Ajouter un livre", 480, 390);
        var title = AddField(f, "Titre", 40, 30); var author = AddField(f, "Auteur", 40, 95); var isbn = AddField(f, "ISBN", 40, 160); var copies = AddField(f, "Exemplaires", 40, 225);
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(190, 280, 240, 34), Font = new Font("Segoe UI", 10), DataSource = categories, DisplayMember = "Nom", ValueMember = "Id" };
        f.Controls.Add(new Label { Text = "Catégorie", Bounds = new Rectangle(40, 286, 130, 25) }); f.Controls.Add(combo);
        if (id.HasValue)
        {
            var row = catalogue.GetBook(id.Value);
            if (row is not null)
            {
                title.Text = row["Titre"].ToString();
                author.Text = row["Auteur"].ToString();
                isbn.Text = row["ISBN"].ToString();
                copies.Text = row["NbExemplaires"].ToString();
                combo.SelectedValue = Convert.ToInt64(row["CategorieId"]);
            }
        }
        var save = PrimaryButton("Enregistrer", 190, 325, 240);
        save.Click += (_, _) => RunSafe(() =>
        {
            if (!int.TryParse(copies.Text, out var n))
                throw new InvalidOperationException("Le nombre d'exemplaires doit être un nombre entier.");
            catalogue.SaveBook(id, title.Text, author.Text, isbn.Text, n, Convert.ToInt64(combo.SelectedValue));
            f.DialogResult = DialogResult.OK; f.Close();
        });
        f.Controls.Add(save);
        if (f.ShowDialog(this) == DialogResult.OK) onSaved();
    }

    // ---------- Catégories ----------

    private void ShowCategories()
    {
        SetPage("Catégories de livres");
        var accents = new[]
        {
            Color.FromArgb(37, 99, 180), Color.FromArgb(22, 163, 125), Color.FromArgb(217, 119, 6),
            Color.FromArgb(147, 51, 234), Color.FromArgb(220, 70, 90)
        };

        var search = new TextBox { PlaceholderText = "Rechercher une catégorie", Width = 240, Font = new Font("Segoe UI", 10) };
        var bar = Toolbar(search);
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = bg, Padding = new Padding(0, 8, 0, 0) };
        Panel? selected = null;

        void Select(Panel card)
        {
            if (selected is not null)
            {
                selected.BackColor = Color.White;
                ((Control)selected.Tag!).Visible = false;
            }
            selected = card;
            card.BackColor = Color.FromArgb(235, 243, 254);
            ((Control)card.Tag!).Visible = true;
        }

        Button SmallButton(string text, int x, int w, Action action)
        {
            var b = new Button
            {
                Text = text,
                Bounds = new Rectangle(x, 0, w, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(37, 74, 120),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 237);
            b.Click += (_, _) => action();
            return b;
        }

        void Reload()
        {
            var table = catalogue.GetCategoriesWithCount();
            var kw = search.Text.Trim();
            flow.SuspendLayout();
            flow.Controls.Clear();
            selected = null;
            int i = 0;

            foreach (DataRow r in table.Rows)
            {
                var id = Convert.ToInt64(r["Id"]);
                var name = r["Catégorie"].ToString() ?? "";
                var count = Convert.ToInt32(r["Livres"]);
                if (kw.Length > 0 && !name.Contains(kw, StringComparison.CurrentCultureIgnoreCase)) continue;

                var card = new Panel { Size = new Size(250, 135), BackColor = Color.White, Margin = new Padding(8), Cursor = Cursors.Hand };
                var strip = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = accents[i++ % accents.Length] };
                var title = new Label
                {
                    Text = name,
                    Bounds = new Rectangle(22, 18, 215, 30),
                    AutoEllipsis = true,
                    Font = new Font("Segoe UI", 13, FontStyle.Bold),
                    ForeColor = navy
                };
                var info = new Label
                {
                    Text = count == 0 ? "Aucun livre" : count == 1 ? "1 livre" : $"{count} livres",
                    Bounds = new Rectangle(22, 52, 215, 22),
                    ForeColor = Color.FromArgb(120, 135, 155),
                    Font = new Font("Segoe UI", 9.5f)
                };
                var actions = new Panel { Bounds = new Rectangle(16, 92, 225, 30), Visible = false };
                actions.Controls.Add(SmallButton("Livres", 0, 66, () => ShowCategoryBooks(id, name)));
                actions.Controls.Add(SmallButton("Renommer", 72, 82, () => RunSafe(() =>
                {
                    var newName = Prompt("Renommer la catégorie", "Nouveau nom", name);
                    if (newName is not null) { catalogue.RenameCategory(id, newName); Reload(); }
                })));
                actions.Controls.Add(SmallButton("Supprimer", 160, 65, () => RunSafe(() =>
                {
                    if (Confirm($"Supprimer la catégorie « {name} » ?")) { catalogue.DeleteCategory(id); Reload(); }
                })));

                card.Tag = actions;
                card.Controls.AddRange(new Control[] { strip, title, info, actions });
                foreach (Control c in new Control[] { card, strip, title, info })
                {
                    c.Click += (_, _) => Select(card);
                    c.DoubleClick += (_, _) => ShowCategoryBooks(id, name);
                    c.Cursor = Cursors.Hand;
                }
                flow.Controls.Add(card);
            }

            if (flow.Controls.Count == 0)
                flow.Controls.Add(new Label
                {
                    Text = kw.Length > 0 ? "Aucune catégorie ne correspond à la recherche." : "Aucune catégorie. Cliquez sur « ＋ Ajouter » pour commencer.",
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Margin = new Padding(10),
                    Font = new Font("Segoe UI", 10)
                });
            flow.ResumeLayout();
        }

        search.TextChanged += (_, _) => Reload();
        AddAction(bar, "＋ Ajouter", () => RunSafe(() =>
        {
            var name = Prompt("Nouvelle catégorie", "Nom de la catégorie", "");
            if (name is not null) { catalogue.AddCategory(name); Reload(); }
        }));

        Reload();
        content.Controls.Add(flow); content.Controls.Add(bar);
    }

    private string? Prompt(string title, string label, string initial)
    {
        using var f = CreateDialog(title, 430, 190);
        f.Controls.Add(new Label { Text = label, Bounds = new Rectangle(30, 25, 370, 25) });
        var box = new TextBox { Bounds = new Rectangle(30, 55, 370, 30), Font = new Font("Segoe UI", 10), Text = initial };
        var ok = PrimaryButton("Enregistrer", 30, 105, 370);
        ok.Click += (_, _) => { f.DialogResult = DialogResult.OK; f.Close(); };
        f.Controls.AddRange(new Control[] { box, ok });
        f.AcceptButton = ok;
        return f.ShowDialog(this) == DialogResult.OK ? box.Text : null;
    }

    private void ShowCategoryBooks(long categoryId, string categoryName)
    {
        var books = catalogue.GetBooks("", categoryId, 1, 500);
        using var f = CreateDialog(categoryName, 680, 460);

        var header = new Label
        {
            Text = categoryName,
            Dock = DockStyle.Top,
            Height = 60,
            Padding = new Padding(24, 0, 0, 0),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = navy
        };
        var close = PrimaryButton("Fermer", 0, 0, 100);
        close.Dock = DockStyle.Bottom; close.Height = 46;
        close.Click += (_, _) => f.Close();

        Control body;
        if (books.Rows.Count == 0)
            body = new Label
            {
                Text = "Aucun livre dans cette catégorie.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 10)
            };
        else
        {
            var grid = CreateGrid();
            grid.DataSource = books;
            grid.Columns["Catégorie"]!.Visible = false;
            body = grid;
        }

        f.Controls.Add(body);
        f.Controls.Add(close);
        f.Controls.Add(header);
        f.ShowDialog(this);
    }

    // ---------- Emprunts ----------

    private void ShowLoans()
    {
        SetPage("Gestion des emprunts");
        var grid = CreateGrid();
        var filter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160, Font = new Font("Segoe UI", 10) };
        filter.Items.AddRange(new object[] { "Tous", "En attente", "En cours", "En retard", "Retourné", "Annulé" });
        filter.SelectedIndex = 0;
        var bar = Toolbar(filter);

        void Reload() => grid.DataSource = loans.GetLoans(user, filter.SelectedIndex <= 0 ? "" : filter.Text);
        filter.SelectedIndexChanged += (_, _) => Reload();

        AddAction(bar, "Actualiser", Reload);
        if (!user.IsLibrarian)
        {
            AddAction(bar, "＋ Demander un emprunt", () => RequestLoan(Reload));
            AddAction(bar, "Annuler demande", () => RunSafe(() => { if (SelectedId(grid) is long id) loans.Cancel(id, user); Reload(); }));
        }
        else
        {
            AddAction(bar, "Accepter / Récupéré", () => RunSafe(() => { if (SelectedId(grid) is long id) loans.SetInProgress(id); Reload(); }));
            AddAction(bar, "Enregistrer retour", () => RunSafe(() => { if (SelectedId(grid) is long id) loans.ReturnBook(id); Reload(); }));
        }
        Reload();
        content.Controls.Add(grid); content.Controls.Add(bar);
    }

    private void RequestLoan(Action onSaved)
    {
        var books = loans.GetAvailableBooks();
        if (books.Rows.Count == 0) { MessageBox.Show("Aucun livre disponible."); return; }
        using var f = CreateDialog("Nouvelle demande d'emprunt", 470, 310);
        var combo = new ComboBox { Bounds = new Rectangle(180, 35, 240, 34), DataSource = books, DisplayMember = "Titre", ValueMember = "Id", DropDownStyle = ComboBoxStyle.DropDownList };
        var date = new DateTimePicker { Bounds = new Rectangle(180, 95, 240, 34), MinDate = DateTime.Today, Format = DateTimePickerFormat.Short };
        var days = new NumericUpDown { Bounds = new Rectangle(180, 155, 240, 34), Minimum = 1, Maximum = 60, Value = 14 };
        f.Controls.AddRange(new Control[] { new Label { Text = "Livre", Bounds = new Rectangle(35, 40, 130, 25) }, combo, new Label { Text = "Date de récupération", Bounds = new Rectangle(35, 100, 140, 25) }, date, new Label { Text = "Durée (jours)", Bounds = new Rectangle(35, 160, 130, 25) }, days });
        var save = PrimaryButton("Envoyer la demande", 180, 215, 240);
        save.Click += (_, _) => RunSafe(() => { loans.RequestLoan(user, Convert.ToInt64(combo.SelectedValue), date.Value, (int)days.Value); f.DialogResult = DialogResult.OK; f.Close(); });
        f.Controls.Add(save); if (f.ShowDialog(this) == DialogResult.OK) onSaved();
    }

    // ---------- Réservations ----------

    private void ShowReservations()
    {
        SetPage("Réservations de places");
        var grid = CreateGrid(); var bar = Toolbar();
        AddAction(bar, "Actualiser", () => grid.DataSource = reservations.GetReservations(user));
        if (!user.IsLibrarian) AddAction(bar, "＋ Réserver une place", () => CreateReservation(grid));
        AddAction(bar, "Confirmer", () => RunSafe(() => { if (SelectedId(grid) is long id) reservations.Confirm(id, user); grid.DataSource = reservations.GetReservations(user); }));
        AddAction(bar, "Annuler", () => RunSafe(() => { if (SelectedId(grid) is long id) reservations.Cancel(id, user); grid.DataSource = reservations.GetReservations(user); }));
        grid.DataSource = reservations.GetReservations(user); content.Controls.Add(grid); content.Controls.Add(bar);
    }

    private void CreateReservation(DataGridView grid)
    {
        var places = reservations.GetActivePlaces();
        if (places.Rows.Count == 0) { MessageBox.Show("Aucune place active."); return; }
        using var f = CreateDialog("Réserver une place", 480, 370);
        var place = new ComboBox { Bounds = new Rectangle(180, 30, 245, 34), DataSource = places, DisplayMember = "Libelle", ValueMember = "Id", DropDownStyle = ComboBoxStyle.DropDownList };
        var date = new DateTimePicker { Bounds = new Rectangle(180, 90, 245, 34), MinDate = DateTime.Today, Format = DateTimePickerFormat.Short };
        var start = new DateTimePicker { Bounds = new Rectangle(180, 150, 110, 34), Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = DateTime.Today.AddHours(9) };
        var end = new DateTimePicker { Bounds = new Rectangle(315, 150, 110, 34), Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = DateTime.Today.AddHours(11) };
        f.Controls.AddRange(new Control[] { new Label { Text = "Place", Bounds = new Rectangle(35, 35, 130, 25) }, place, new Label { Text = "Date", Bounds = new Rectangle(35, 95, 130, 25) }, date, new Label { Text = "Début / Fin", Bounds = new Rectangle(35, 155, 130, 25) }, start, end });
        var save = PrimaryButton("Confirmer la demande", 180, 220, 245);
        save.Click += (_, _) => RunSafe(() => { reservations.Create(user, Convert.ToInt64(place.SelectedValue), date.Value, start.Value.ToString("HH:mm"), end.Value.ToString("HH:mm")); f.DialogResult = DialogResult.OK; f.Close(); });
        f.Controls.Add(save); if (f.ShowDialog(this) == DialogResult.OK) grid.DataSource = reservations.GetReservations(user);
    }

    // ---------- Zones & places ----------

    private void ShowSpaces()
    {
        SetPage("Zones & places");
        var grid = CreateGrid(); var bar = Toolbar();
        AddAction(bar, "Actualiser", () => grid.DataSource = spaces.GetSpaces());
        AddAction(bar, "＋ Ajouter zone", () => AddZone(grid));
        AddAction(bar, "＋ Ajouter place", () => AddPlace(grid));
        AddAction(bar, "Activer / désactiver", () => RunSafe(() => { if (SelectedId(grid) is long id) spaces.TogglePlace(id); grid.DataSource = spaces.GetSpaces(); }));
        grid.DataSource = spaces.GetSpaces(); content.Controls.Add(grid); content.Controls.Add(bar);
    }

    private void AddZone(DataGridView grid)
    {
        using var f = CreateDialog("Nouvelle zone", 430, 250);
        var name = AddField(f, "Nom de la zone", 30, 35);
        var type = new ComboBox { Bounds = new Rectangle(160, 100, 225, 34), DropDownStyle = ComboBoxStyle.DropDownList, Items = { "Lecture", "Travail individuel", "Travail en groupe", "Ordinateurs" } };
        type.SelectedIndex = 0; f.Controls.Add(new Label { Text = "Type", Bounds = new Rectangle(30, 105, 120, 25) }); f.Controls.Add(type);
        var save = PrimaryButton("Enregistrer", 160, 155, 225);
        save.Click += (_, _) => RunSafe(() => { spaces.AddZone(name.Text, type.Text); f.DialogResult = DialogResult.OK; f.Close(); });
        f.Controls.Add(save); if (f.ShowDialog(this) == DialogResult.OK) grid.DataSource = spaces.GetSpaces();
    }

    private void AddPlace(DataGridView grid)
    {
        var zones = spaces.GetZones(); if (zones.Rows.Count == 0) return;
        using var f = CreateDialog("Nouvelle place", 430, 250);
        var number = AddField(f, "Numéro", 30, 35);
        var zone = new ComboBox { Bounds = new Rectangle(160, 100, 225, 34), DataSource = zones, DisplayMember = "Nom", ValueMember = "Id", DropDownStyle = ComboBoxStyle.DropDownList };
        f.Controls.Add(new Label { Text = "Zone", Bounds = new Rectangle(30, 105, 120, 25) }); f.Controls.Add(zone);
        var save = PrimaryButton("Enregistrer", 160, 155, 225);
        save.Click += (_, _) => RunSafe(() => { spaces.AddPlace(number.Text, Convert.ToInt64(zone.SelectedValue)); f.DialogResult = DialogResult.OK; f.Close(); });
        f.Controls.Add(save); if (f.ShowDialog(this) == DialogResult.OK) grid.DataSource = spaces.GetSpaces();
    }

    // ---------- Accès & QR ----------

    private void ShowAccess()
    {
        SetPage("Contrôle d'accès & QR Codes");
        var panel = new Panel { BackColor = Color.White, Size = new Size(680, 330), Location = new Point(28, 30), Padding = new Padding(24) };
        panel.Controls.Add(new Label { Text = "QR CODES DE LA BIBLIOTHÈQUE", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = navy, Location = new Point(25, 22), AutoSize = true });
        panel.Controls.Add(new Label { Text = "Générer les codes à afficher à l'entrée et à la sortie.", ForeColor = Color.Gray, Location = new Point(25, 60), AutoSize = true });
        var entry = PrimaryButton("Générer QR entrée", 25, 110, 220); var exit = PrimaryButton("Générer QR sortie", 270, 110, 220);
        var picture = new PictureBox { Location = new Point(25, 165), Size = new Size(145, 145), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
        entry.Click += (_, _) => GenerateQr("ITBS|ENTREE|" + Guid.NewGuid().ToString("N"), picture);
        exit.Click += (_, _) => GenerateQr("ITBS|SORTIE|" + Guid.NewGuid().ToString("N"), picture);
        panel.Controls.AddRange(new Control[] { entry, exit, picture }); content.Controls.Add(panel);
        var note = new Label { Text = "Le QR Code est généré pour l'affichage. La lecture webcam nécessite un lecteur/capteur compatible à connecter.", Location = new Point(30, 390), AutoSize = true, ForeColor = Color.Gray };
        content.Controls.Add(note);
    }

    private void GenerateQr(string value, PictureBox picture)
    {
        using var generator = new QRCodeGenerator(); using var data = generator.CreateQrCode(value, QRCodeGenerator.ECCLevel.Q);
        var qr = new PngByteQRCode(data); using var ms = new MemoryStream(qr.GetGraphic(8)); picture.Image = Image.FromStream(ms);
    }

    // ---------- Notifications ----------

    private void ShowNotifications()
    {
        SetPage("Centre de notifications");
        var grid = CreateGrid(); var bar = Toolbar();
        AddAction(bar, "Actualiser", () => grid.DataSource = notifications.GetNotifications(user));
        AddAction(bar, "Marquer comme lues", () => { notifications.MarkAllRead(user); grid.DataSource = notifications.GetNotifications(user); });
        grid.DataSource = notifications.GetNotifications(user); content.Controls.Add(grid); content.Controls.Add(bar);
    }

    // ---------- Outils d'interface ----------

    private Panel Toolbar(params Control[] controls)
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, BackColor = bg, WrapContents = false, Padding = new Padding(0, 6, 0, 8), AutoScroll = true };
        foreach (var c in controls) c.Margin = new Padding(0, 4, 8, 0); // aligne champs et combos avec les boutons (36 px)
        bar.Controls.AddRange(controls); return bar;
    }

    private static void AddAction(Control parent, string text, Action action)
    {
        var b = new Button { Text = text, AutoSize = true, Height = 36, Margin = new Padding(0, 0, 8, 0), Padding = new Padding(12, 0, 12, 0), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Color.FromArgb(37, 74, 120), Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 237); b.Click += (_, _) => action(); parent.Controls.Add(b);
    }

    private DataGridView CreateGrid()
    {
        var g = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, EnableHeadersVisualStyles = false, ColumnHeadersHeight = 42, RowTemplate = { Height = 36 }, Font = new Font("Segoe UI", 9), GridColor = Color.FromArgb(235, 239, 245), ColumnHeadersDefaultCellStyle = { BackColor = Color.FromArgb(235, 241, 249), ForeColor = Color.FromArgb(36, 56, 82), Font = new Font("Segoe UI", 9, FontStyle.Bold), SelectionBackColor = Color.FromArgb(235, 241, 249) }, DefaultCellStyle = { BackColor = Color.White, ForeColor = Color.FromArgb(45, 58, 76), SelectionBackColor = Color.FromArgb(220, 235, 252), SelectionForeColor = Color.FromArgb(25, 45, 70), Padding = new Padding(5) } };
        // la colonne Id reste utilisable en interne mais n'est pas affichée
        g.DataBindingComplete += (_, _) => { if (g.Columns.Contains("Id")) g.Columns["Id"].Visible = false; };
        return g;
    }

    private static long? SelectedId(DataGridView grid)
    {
        if (grid.CurrentRow is null || !grid.Columns.Contains("Id")) return null;
        return long.TryParse(grid.CurrentRow.Cells["Id"].Value?.ToString(), out var id) ? id : null;
    }

    private static Form CreateDialog(string title, int width, int height) => new() { Text = title, ClientSize = new Size(width, height), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.White, Font = new Font("Segoe UI", 9) };

    private static TextBox AddField(Form form, string label, int x, int y)
    {
        form.Controls.Add(new Label { Text = label, Bounds = new Rectangle(x, y + 6, 135, 25), ForeColor = Color.FromArgb(70, 85, 105) });
        var t = new TextBox { Bounds = new Rectangle(x + 150, y, 240, 34), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle }; form.Controls.Add(t); return t;
    }

    private static Button PrimaryButton(string text, int x, int y, int width)
    {
        var b = new Button { Text = text, Bounds = new Rectangle(x, y, width, 40), BackColor = Color.FromArgb(37, 99, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0; return b;
    }

    private void RunSafe(Action action)
    {
        try { action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Bibliothèque ITBS", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private static bool Confirm(string message) => MessageBox.Show(message, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}