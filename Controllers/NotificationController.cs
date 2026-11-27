using BibliothequeITBS.Data;
using BibliothequeITBS.Models;
using System.Data;

namespace BibliothequeITBS.Controllers;

public sealed class NotificationController
{
    public DataTable GetNotifications(AppUser user) => Db.Query("""
        SELECT Id, Message, DateEnvoi AS Date, CASE Lu WHEN 1 THEN 'Lue' ELSE 'Non lue' END AS État
        FROM Notification WHERE UtilisateurId=$u ORDER BY DateEnvoi DESC
        """,("$u",user.Id));
    public void MarkAllRead(AppUser user) => Db.Execute("UPDATE Notification SET Lu=1 WHERE UtilisateurId=$u",("$u",user.Id));
}