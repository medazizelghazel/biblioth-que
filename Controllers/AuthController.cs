using BibliothequeITBS.Data;
using BibliothequeITBS.Models;

namespace BibliothequeITBS.Controllers;

public sealed class AuthController
{
    public AppUser? Login(string username, string password)
    {
        var table = Db.Query("""
            SELECT Id, Identifiant, Nom, Role, COALESCE(Matricule,'') AS Matricule
            FROM Utilisateur
            WHERE Identifiant=$u AND MotDePasseHash=$p
            """, ("$u", username.Trim()), ("$p", Db.Hash(password)));
        if (table.Rows.Count == 0) return null;
        var r = table.Rows[0];
        return new AppUser(Convert.ToInt64(r["Id"]), r["Identifiant"].ToString()!,
            r["Nom"].ToString()!, r["Role"].ToString()!, r["Matricule"].ToString()!);
    }
}