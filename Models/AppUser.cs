namespace BibliothequeITBS.Models;

public sealed record AppUser(long Id, string Identifiant, string Nom, string Role, string Matricule = "")
{
    public bool IsLibrarian => Role == "Bibliothecaire";
    public string RoleLabel => IsLibrarian ? "Bibliothécaire" : "Étudiant";
}