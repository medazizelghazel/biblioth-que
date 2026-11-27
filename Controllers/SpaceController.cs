using BibliothequeITBS.Data;
using System.Data;

namespace BibliothequeITBS.Controllers;

public sealed class SpaceController
{
    public DataTable GetSpaces() => Db.Query("""
        SELECT p.Id, p.Numero AS Place, z.Nom AS Zone, z.Type,
        CASE p.Active WHEN 1 THEN 'Active' ELSE 'Désactivée' END AS État
        FROM Place p JOIN Zone z ON z.Id=p.ZoneId ORDER BY z.Nom,p.Numero
        """);
    public DataTable GetZones() => Db.Query("SELECT Id, Nom FROM Zone ORDER BY Nom");
    public void AddZone(string name, string type)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Saisissez le nom de la zone.");
        Db.Execute("INSERT INTO Zone(Nom,Type) VALUES($n,$t)",("$n",name.Trim()),("$t",type));
    }
    public void AddPlace(string number, long zoneId)
    {
        if (string.IsNullOrWhiteSpace(number)) throw new InvalidOperationException("Saisissez le numéro de place.");
        Db.Execute("INSERT INTO Place(Numero,ZoneId) VALUES($n,$z)",("$n",number.Trim()),("$z",zoneId));
    }
    public void TogglePlace(long id) => Db.Execute("UPDATE Place SET Active=1-Active WHERE Id=$id",("$id",id));
}