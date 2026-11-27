using BibliothequeITBS.Data;
using System.Data;

namespace BibliothequeITBS.Controllers;

public sealed class CatalogueController
{
    public DataTable GetBooks(string search = "", string category = "") => Db.Query("""
        SELECT l.Id, l.Titre AS Livre, l.Auteur, l.ISBN, c.Nom AS Catégorie,
        l.NbExemplaires AS Exemplaires,
        (l.NbExemplaires - (SELECT COUNT(*) FROM Emprunt e WHERE e.LivreId=l.Id
          AND e.Statut IN ('En attente','En cours','En retard'))) AS Disponibles
        FROM Livre l JOIN Categorie c ON c.Id=l.CategorieId
        WHERE ($q='' OR l.Titre LIKE $like OR l.Auteur LIKE $like OR l.ISBN LIKE $like)
          AND ($cat='' OR c.Nom LIKE $cat)
        ORDER BY l.Titre
        """, ("$q", search), ("$like", "%" + search + "%"),
             ("$cat", category == "" ? "" : "%" + category + "%"));

    public DataTable GetCategories() => Db.Query("SELECT Id, Nom FROM Categorie ORDER BY Nom");

    public void SaveBook(long? id, string title, string author, string isbn, int copies, long categoryId)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || copies < 1)
            throw new InvalidOperationException("Vérifiez le titre, l'auteur et le nombre d'exemplaires.");
        if (id.HasValue)
            Db.Execute("UPDATE Livre SET Titre=$t,Auteur=$a,ISBN=$i,NbExemplaires=$n,CategorieId=$c WHERE Id=$id",
                ("$t",title.Trim()),("$a",author.Trim()),("$i",isbn.Trim()),("$n",copies),("$c",categoryId),("$id",id.Value));
        else
            Db.Execute("INSERT INTO Livre(Titre,Auteur,ISBN,NbExemplaires,CategorieId) VALUES($t,$a,$i,$n,$c)",
                ("$t",title.Trim()),("$a",author.Trim()),("$i",isbn.Trim()),("$n",copies),("$c",categoryId));
    }

    public void DeleteBook(long id)
    {
        var changed = Db.Execute("""
            DELETE FROM Livre WHERE Id=$id AND NOT EXISTS
            (SELECT 1 FROM Emprunt WHERE LivreId=$id AND Statut IN ('En attente','En cours','En retard'))
            """, ("$id", id));
        if (changed == 0) throw new InvalidOperationException("Ce livre possède un emprunt actif ou n'existe plus.");
    }

    public void AddCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Saisissez un nom.");
        Db.Execute("INSERT INTO Categorie(Nom) VALUES($n)", ("$n", name.Trim()));
    }
}