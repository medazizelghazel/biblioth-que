using BibliothequeITBS.Data;
using BibliothequeITBS.Models;

namespace BibliothequeITBS.Controllers;

public sealed class DashboardController
{
    public Dictionary<string, long> GetStatistics(AppUser user) => new()
    {
        ["Livres au catalogue"] = Db.Count("SELECT COUNT(*) FROM Livre"),
        ["Emprunts actifs"] = Db.Count("SELECT COUNT(*) FROM Emprunt WHERE Statut IN ('En attente','En cours','En retard')"),
        ["Réservations à venir"] = Db.Count("SELECT COUNT(*) FROM Reservation WHERE Statut IN ('En attente','Confirmée')"),
        ["Étudiants présents"] = Db.Count("SELECT COUNT(*) FROM Reservation WHERE Statut='Présent'")
    };
}