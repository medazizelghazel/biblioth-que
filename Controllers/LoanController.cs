using BibliothequeITBS.Data;
using BibliothequeITBS.Models;
using System.Data;

namespace BibliothequeITBS.Controllers;

public sealed class LoanController
{
    public DataTable GetLoans(AppUser user, string status = "") => Db.Query("""
    SELECT e.Id, u.Nom AS Étudiant, l.Titre AS Livre, e.DateRecupPrevue AS Récupération,
    e.DateRetourPrevue AS Retour_prévu, e.DureeJours AS Durée, e.Statut
    FROM Emprunt e JOIN Utilisateur u ON u.Id=e.EtudiantId JOIN Livre l ON l.Id=e.LivreId
    WHERE ($role='Bibliothecaire' OR e.EtudiantId=$uid)
      AND ($status='' OR e.Statut=$status)
    ORDER BY e.Id DESC
    """, ("$role", user.Role), ("$uid", user.Id), ("$status", status));

    public DataTable GetAvailableBooks() => Db.Query("""
        SELECT Id, Titre FROM Livre ORDER BY Titre
        """);

    public void RequestLoan(AppUser user, long bookId, DateTime pickup, int days)
    {
        var start = pickup.Date;
        var end = start.AddDays(days);

        var total = Convert.ToInt32(Db.Scalar(
            "SELECT NbExemplaires FROM Livre WHERE Id=$id", ("$id", bookId)) ?? 0);

        // loans that overlap the requested period (late loans always block a copy)
        var busy = Convert.ToInt32(Db.Scalar("""
        SELECT COUNT(*) FROM Emprunt
        WHERE LivreId=$id
          AND Statut IN ('En attente','En cours','En retard')
          AND (Statut='En retard'
               OR (DateRecupPrevue <= $end AND DateRetourPrevue >= $start))
        """, ("$id", bookId), ("$start", start.ToString("s")), ("$end", end.ToString("s"))) ?? 0);

        if (total - busy <= 0)
            throw new InvalidOperationException("Ce livre n'est pas disponible sur cette période.");

        var already = Convert.ToInt32(Db.Scalar("""
        SELECT COUNT(*) FROM Emprunt
        WHERE EtudiantId=$u AND LivreId=$id AND Statut IN ('En attente','En cours','En retard')
        """, ("$u", user.Id), ("$id", bookId)) ?? 0);
        if (already > 0)
            throw new InvalidOperationException("Vous avez déjà un emprunt actif pour ce livre.");

        Db.Execute("""
        INSERT INTO Emprunt(EtudiantId,LivreId,DateDemande,DateRecupPrevue,DureeJours,DateRetourPrevue,Statut)
        VALUES($u,$l,$now,$rec,$d,$ret,'En attente')
        """, ("$u", user.Id), ("$l", bookId), ("$now", DateTime.Now.ToString("s")),
            ("$rec", start.ToString("s")), ("$d", days), ("$ret", end.ToString("s")));
        Notify(user.Id, "Votre demande d'emprunt a été enregistrée.");
    }

    public void SetInProgress(long id) => Db.Execute("UPDATE Emprunt SET Statut='En cours' WHERE Id=$id AND Statut='En attente'",("$id",id));
    public void ReturnBook(long id) => Db.Execute("UPDATE Emprunt SET Statut='Retourné',DateRetourEffective=$d WHERE Id=$id AND Statut IN ('En cours','En retard')",("$id",id),("$d",DateTime.Now.ToString("s")));
    public void Cancel(long id, AppUser user) => Db.Execute("UPDATE Emprunt SET Statut='Annulé' WHERE Id=$id AND EtudiantId=$u AND Statut='En attente'",("$id",id),("$u",user.Id));

    public void RunAutomaticRules()
    {
        Db.Execute("""
            UPDATE Emprunt SET Statut='Annulé'
            WHERE Statut='En attente' AND datetime('now','localtime') > datetime(DateRecupPrevue,'+24 hours')
            """);
        Db.Execute("""
            UPDATE Emprunt SET Statut='En retard'
            WHERE Statut='En cours' AND datetime('now','localtime') > datetime(DateRetourPrevue)
            """);
        Db.Execute("""
            UPDATE Reservation SET Statut='Expirée'
            WHERE Statut IN ('En attente','Confirmée')
            AND datetime('now','localtime') > datetime(DateReservation || ' ' || Debut,'+30 minutes')
            """);
    }

    private static void Notify(long userId, string message) =>
        Db.Execute("INSERT INTO Notification(UtilisateurId,Message,DateEnvoi) VALUES($u,$m,$d)",
            ("$u",userId),("$m",message),("$d",DateTime.Now.ToString("s")));
}