using BibliothequeITBS.Data;
using System.Data;
using System.Text;

namespace BibliothequeITBS.Controllers;

public sealed class CatalogueController
{
    // ---------- Livres : recherche, filtre, pagination ----------

    private static (string Where, List<(string, object?)> Params) BookFilter(string keyword, long categoryId)
    {
        var ps = new List<(string, object?)>();
        var where = new StringBuilder("1=1");
        var words = keyword.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        for (int i = 0; i < words.Length; i++)
        {
            where.Append($" AND (l.Titre LIKE $w{i} OR l.Auteur LIKE $w{i} OR l.ISBN LIKE $w{i} OR c.Nom LIKE $w{i})");
            ps.Add(($"$w{i}", "%" + words[i] + "%"));
        }
        if (categoryId > 0)
        {
            where.Append(" AND l.CategorieId=$cat");
            ps.Add(("$cat", categoryId));
        }
        return (where.ToString(), ps);
    }

    public int CountBooks(string keyword = "", long categoryId = 0)
    {
        var (where, ps) = BookFilter(keyword, categoryId);
        return Convert.ToInt32(Db.Scalar(
            $"SELECT COUNT(*) FROM Livre l JOIN Categorie c ON c.Id=l.CategorieId WHERE {where}",
            ps.ToArray()) ?? 0);
    }

    public DataTable GetBooks(string keyword = "", long categoryId = 0, int page = 1, int pageSize = 10)
    {
        var (where, ps) = BookFilter(keyword, categoryId);
        ps.Add(("$limit", pageSize));
        ps.Add(("$offset", (Math.Max(page, 1) - 1) * pageSize));
        return Db.Query($"""
            SELECT l.Id, c.Nom AS Catégorie, l.Titre AS Livre, l.Auteur, l.ISBN,
            l.NbExemplaires AS Exemplaires,
            (l.NbExemplaires - (SELECT COUNT(*) FROM Emprunt e WHERE e.LivreId=l.Id
              AND e.Statut IN ('En attente','En cours','En retard'))) AS Disponibles
            FROM Livre l JOIN Categorie c ON c.Id=l.CategorieId
            WHERE {where}
            ORDER BY c.Nom, l.Titre
            LIMIT $limit OFFSET $offset
            """, ps.ToArray());
    }

    // ---------- Livres : détail, ajout, modification, suppression ----------

    public DataRow? GetBook(long id) => Db.Query(
        "SELECT Titre, Auteur, ISBN, NbExemplaires, CategorieId FROM Livre WHERE Id=$id",
        ("$id", id)).Rows.Cast<DataRow>().FirstOrDefault();

    public DataRow? GetBookDetail(long id) => Db.Query("""
        SELECT l.Titre, l.Auteur, l.ISBN, c.Nom AS Categorie, l.NbExemplaires,
        (l.NbExemplaires - (SELECT COUNT(*) FROM Emprunt e WHERE e.LivreId=l.Id
          AND e.Statut IN ('En attente','En cours','En retard'))) AS Disponibles,
        (SELECT MIN(e.DateRetourPrevue) FROM Emprunt e WHERE e.LivreId=l.Id
          AND e.Statut IN ('En cours','En retard')) AS ProchainRetour
        FROM Livre l JOIN Categorie c ON c.Id=l.CategorieId
        WHERE l.Id=$id
        """, ("$id", id)).Rows.Cast<DataRow>().FirstOrDefault();

    public void SaveBook(long? id, string title, string author, string isbn, int copies, long categoryId)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || copies < 1)
            throw new InvalidOperationException("Vérifiez le titre, l'auteur et le nombre d'exemplaires.");
        if (id.HasValue)
            Db.Execute("UPDATE Livre SET Titre=$t,Auteur=$a,ISBN=$i,NbExemplaires=$n,CategorieId=$c WHERE Id=$id",
                ("$t", title.Trim()), ("$a", author.Trim()), ("$i", isbn.Trim()), ("$n", copies), ("$c", categoryId), ("$id", id.Value));
        else
            Db.Execute("INSERT INTO Livre(Titre,Auteur,ISBN,NbExemplaires,CategorieId) VALUES($t,$a,$i,$n,$c)",
                ("$t", title.Trim()), ("$a", author.Trim()), ("$i", isbn.Trim()), ("$n", copies), ("$c", categoryId));
    }

    public void DeleteBook(long id)
    {
        var active = Convert.ToInt64(Db.Scalar("""
            SELECT COUNT(*) FROM Emprunt WHERE LivreId=$id
            AND Statut IN ('En attente','En cours','En retard')
            """, ("$id", id)) ?? 0);
        if (active > 0)
            throw new InvalidOperationException("Ce livre est en cours d'emprunt et ne peut pas être supprimé.");

        var history = Convert.ToInt64(Db.Scalar(
            "SELECT COUNT(*) FROM Emprunt WHERE LivreId=$id", ("$id", id)) ?? 0);
        if (history > 0)
            throw new InvalidOperationException(
                "Ce livre a un historique d'emprunts. Mettez son nombre d'exemplaires à jour plutôt que de le supprimer.");

        var changed = Db.Execute("DELETE FROM Livre WHERE Id=$id", ("$id", id));
        if (changed == 0)
            throw new InvalidOperationException("Ce livre n'existe plus.");
    }

    // ---------- Catégories ----------

    public DataTable GetCategories() => Db.Query("SELECT Id, Nom FROM Categorie ORDER BY Nom");

    public DataTable GetCategoriesWithCount() => Db.Query("""
        SELECT c.Id, c.Nom AS Catégorie, COUNT(l.Id) AS Livres
        FROM Categorie c LEFT JOIN Livre l ON l.CategorieId=c.Id
        GROUP BY c.Id, c.Nom ORDER BY c.Nom
        """);

    private static void CheckCategoryName(string name, long id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Saisissez un nom de catégorie.");
        var exists = Convert.ToInt64(Db.Scalar(
            "SELECT COUNT(*) FROM Categorie WHERE Nom=$n COLLATE NOCASE AND Id<>$id",
            ("$n", name.Trim()), ("$id", id)) ?? 0);
        if (exists > 0)
            throw new InvalidOperationException("Cette catégorie existe déjà.");
    }

    public void AddCategory(string name)
    {
        CheckCategoryName(name, 0);
        Db.Execute("INSERT INTO Categorie(Nom) VALUES($n)", ("$n", name.Trim()));
    }

    public void RenameCategory(long id, string name)
    {
        CheckCategoryName(name, id);
        Db.Execute("UPDATE Categorie SET Nom=$n WHERE Id=$id", ("$n", name.Trim()), ("$id", id));
    }

    public void DeleteCategory(long id)
    {
        var changed = Db.Execute("""
            DELETE FROM Categorie WHERE Id=$id
            AND NOT EXISTS (SELECT 1 FROM Livre WHERE CategorieId=$id)
            """, ("$id", id));
        if (changed == 0)
            throw new InvalidOperationException("Cette catégorie contient des livres et ne peut pas être supprimée.");
    }
}