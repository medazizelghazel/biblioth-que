using BibliothequeITBS.Data;
using BibliothequeITBS.Models;
using System.Data;

namespace BibliothequeITBS.Controllers;

public sealed class ReservationController
{
    public DataTable GetReservations(AppUser user) => Db.Query("""
        SELECT r.Id, u.Nom AS Étudiant, z.Nom AS Zone, p.Numero AS Place,
        r.DateReservation AS Date, r.Debut AS Début, r.Fin AS Fin, r.Statut
        FROM Reservation r JOIN Utilisateur u ON u.Id=r.EtudiantId
        JOIN Place p ON p.Id=r.PlaceId JOIN Zone z ON z.Id=p.ZoneId
        WHERE ($role='Bibliothecaire' OR r.EtudiantId=$uid)
        ORDER BY r.DateReservation DESC,r.Debut
        """,("$role",user.Role),("$uid",user.Id));

    public DataTable GetActivePlaces() => Db.Query("""
        SELECT p.Id, p.Numero || ' — ' || z.Nom AS Libelle
        FROM Place p JOIN Zone z ON z.Id=p.ZoneId WHERE p.Active=1 ORDER BY z.Nom,p.Numero
        """);

    public void Create(AppUser user, long placeId, DateTime date, string start, string end)
    {
        if (TimeSpan.Parse(end) <= TimeSpan.Parse(start))
            throw new InvalidOperationException("L'heure de fin doit être après l'heure de début.");
        var day = date.ToString("yyyy-MM-dd");
        var conflict = Convert.ToInt64(Db.Scalar("""
            SELECT COUNT(*) FROM Reservation
            WHERE DateReservation=$day AND Statut IN ('En attente','Confirmée','Présent')
            AND (PlaceId=$place OR EtudiantId=$uid)
            AND NOT (Fin <= $start OR Debut >= $end)
            """,("$day",day),("$place",placeId),("$uid",user.Id),("$start",start),("$end",end)) ?? 0);
        if (conflict > 0) throw new InvalidOperationException("Conflit : la place ou votre compte est déjà réservé sur ce créneau.");
        var entry = Guid.NewGuid().ToString("N");
        var exit = Guid.NewGuid().ToString("N");
        Db.Execute("""
            INSERT INTO Reservation(EtudiantId,PlaceId,DateReservation,Debut,Fin,Statut,QrEntree,QrSortie)
            VALUES($u,$p,$d,$s,$f,'En attente',$qi,$qo)
            """,("$u",user.Id),("$p",placeId),("$d",day),("$s",start),("$f",end),("$qi",entry),("$qo",exit));
        Db.Execute("INSERT INTO Notification(UtilisateurId,Message,DateEnvoi) VALUES($u,$m,$d)",
            ("$u",user.Id),("$m","Votre réservation a été créée. Confirmez-la avant votre arrivée."),("$d",DateTime.Now.ToString("s")));
    }
    public void Confirm(long id, AppUser user) =>
        Db.Execute("UPDATE Reservation SET Statut='Confirmée' WHERE Id=$id AND ($role='Bibliothecaire' OR EtudiantId=$uid) AND Statut='En attente'",
            ("$id",id),("$role",user.Role),("$uid",user.Id));
    public void Cancel(long id, AppUser user) =>
        Db.Execute("UPDATE Reservation SET Statut='Annulée' WHERE Id=$id AND ($role='Bibliothecaire' OR EtudiantId=$uid) AND Statut IN ('En attente','Confirmée')",
            ("$id",id),("$role",user.Role),("$uid",user.Id));
}