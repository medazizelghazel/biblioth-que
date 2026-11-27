using BibliothequeITBS.Data;
using BibliothequeITBS.Models;
using System.Data;

namespace BibliothequeITBS.Controllers;

public sealed class LoanController
{
    public DataTable GetLoans(AppUser user) => Db.Query("""
        SELECT e.Id, u.Nom AS Étudiant, l.Titre AS Livre, e.DateRecupPrevue AS Récupération,
        e.DateRetourPrevue AS Retour_prévu, e.DureeJours AS Durée, e.Statut
        FROM Emprunt e JOIN Utilisateur u ON u.Id=e.EtudiantId JOIN Livre l ON l.Id=e.LivreId
        WHERE ($role='Bibliothecaire' OR e.EtudiantId=$uid) ORDER BY e.Id DESC
        """, ("$role",user.Role),("$uid",user.Id));

    public DataTable GetAvailableBooks() => Db.Query("""
        SELECT Id, Titre FROM Livre ORDER BY Titre
        """);

    public void RequestLoan(AppUser user, long bookId, DateTime pickup, int days)
    {
        var available = Convert.ToInt32(Db.Scalar("""
            SELECT NbExemplaires-(SELECT COUNT(*) FROM Emprunt
            WHERE LivreId=$id AND Statut IN ('En attente','En cours','En retard')
            AND DateRetourPrevue >= $date) FROM Livre WHERE Id=$id
            """, ("$id",bookId),("$date",pickup.ToString("s"))));
        if (available <= 0) throw new InvalidOperationException("Ce livre n'est pas disponible à cette date.");
        var due = pickup.Date.AddDays(days);
        Db.Execute("""
            INSERT INTO Emprunt(EtudiantId,LivreId,DateDemande,DateRecupPrevue,DureeJours,DateRetourPrevue,Statut)
            VALUES($u,$l,$now,$rec,$d,$ret,'En attente')
            """,("$u",user.Id),("$l",bookId),("$now",DateTime.Now.ToString("s")),
            ("$rec",pickup.Date.ToString("s")),("$d",days),("$ret",due.ToString("s")));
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