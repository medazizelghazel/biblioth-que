using Microsoft.Data.Sqlite;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace BibliothequeITBS.Data;

public static class Db
{
    private static readonly string DbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BibliothequeITBS", "bibliotheque.db");
    private static string ConnectionString => $"Data Source={DbPath};";

    public static SqliteConnection Open()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys=ON;";
        pragma.ExecuteNonQuery();
        return connection;
    }

    public static DataTable Query(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);
        using var reader = command.ExecuteReader();

        var table = new DataTable();

        // Create columns without any PK/UNIQUE/NOT NULL constraints
        for (int i = 0; i < reader.FieldCount; i++)
        {
            var name = reader.GetName(i);
            if (table.Columns.Contains(name)) name = $"{name}{i}"; // duplicate names in JOINs
            table.Columns.Add(name, typeof(object));
        }

        var values = new object[reader.FieldCount];
        table.BeginLoadData();
        while (reader.Read())
        {
            reader.GetValues(values);
            table.Rows.Add(values);
        }
        table.EndLoadData();

        return table;
    }

    public static int Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);
        return command.ExecuteNonQuery();
    }

    public static object? Scalar(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);
        return command.ExecuteScalar();
    }

    public static long Count(string sql) => Convert.ToInt64(Scalar(sql) ?? 0);

    private static void AddParameters(SqliteCommand command, params (string Name, object? Value)[] parameters)
    {
        foreach (var p in parameters)
            command.Parameters.AddWithValue(p.Name, p.Value ?? DBNull.Value);
    }

    public static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    public static void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
        CREATE TABLE IF NOT EXISTS Utilisateur(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, Identifiant TEXT NOT NULL UNIQUE,
          MotDePasseHash TEXT NOT NULL, Nom TEXT NOT NULL, Role TEXT NOT NULL,
          Matricule TEXT DEFAULT '', Email TEXT DEFAULT '', Service TEXT DEFAULT '');
        CREATE TABLE IF NOT EXISTS Categorie(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, Nom TEXT NOT NULL UNIQUE);
        CREATE TABLE IF NOT EXISTS Livre(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, Titre TEXT NOT NULL, Auteur TEXT NOT NULL,
          ISBN TEXT DEFAULT '', NbExemplaires INTEGER NOT NULL DEFAULT 1,
          CategorieId INTEGER NOT NULL REFERENCES Categorie(Id));
        CREATE TABLE IF NOT EXISTS Emprunt(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, EtudiantId INTEGER NOT NULL REFERENCES Utilisateur(Id),
          LivreId INTEGER NOT NULL REFERENCES Livre(Id), DateDemande TEXT NOT NULL,
          DateRecupPrevue TEXT NOT NULL, DureeJours INTEGER NOT NULL,
          DateRetourPrevue TEXT NOT NULL, DateRetourEffective TEXT NULL,
          Statut TEXT NOT NULL DEFAULT 'En attente');
        CREATE TABLE IF NOT EXISTS Zone(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, Nom TEXT NOT NULL, Type TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Place(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, Numero TEXT NOT NULL,
          ZoneId INTEGER NOT NULL REFERENCES Zone(Id), Active INTEGER NOT NULL DEFAULT 1);
        CREATE TABLE IF NOT EXISTS Reservation(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, EtudiantId INTEGER NOT NULL REFERENCES Utilisateur(Id),
          PlaceId INTEGER NOT NULL REFERENCES Place(Id), DateReservation TEXT NOT NULL,
          Debut TEXT NOT NULL, Fin TEXT NOT NULL, Statut TEXT NOT NULL DEFAULT 'En attente',
          HeureEntree TEXT NULL, HeureSortie TEXT NULL, QrEntree TEXT NOT NULL DEFAULT '',
          QrSortie TEXT NOT NULL DEFAULT '');
        CREATE TABLE IF NOT EXISTS Notification(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, UtilisateurId INTEGER NOT NULL REFERENCES Utilisateur(Id),
          Message TEXT NOT NULL, DateEnvoi TEXT NOT NULL, Lu INTEGER NOT NULL DEFAULT 0);
        CREATE TABLE IF NOT EXISTS AccesLog(
          Id INTEGER PRIMARY KEY AUTOINCREMENT, ReservationId INTEGER NOT NULL REFERENCES Reservation(Id),
          Type TEXT NOT NULL, Horodatage TEXT NOT NULL, Resultat TEXT NOT NULL);
        """;
        cmd.ExecuteNonQuery();

        if (CountOn(c, "SELECT COUNT(*) FROM Utilisateur") == 0)
        {
            Insert(c, "INSERT INTO Utilisateur(Identifiant,MotDePasseHash,Nom,Role,Matricule,Email) VALUES($u,$p,$n,$r,$m,$e)",
                ("$u","etudiant"),("$p",Hash("1234")),("$n","Étudiant Démo"),("$r","Etudiant"),("$m","ITBS001"),("$e","etudiant@itbs.tn"));
            Insert(c, "INSERT INTO Utilisateur(Identifiant,MotDePasseHash,Nom,Role,Service) VALUES($u,$p,$n,$r,$s)",
                ("$u","biblio"),("$p",Hash("1234")),("$n","Bibliothécaire"),("$r","Bibliothecaire"),("$s","Bibliothèque"));
        }
        if (CountOn(c, "SELECT COUNT(*) FROM Categorie") == 0)
        {
            Insert(c, "INSERT INTO Categorie(Nom) VALUES('Informatique'),('Gestion'),('Droit'),('Marketing')");
            Insert(c, "INSERT INTO Livre(Titre,Auteur,ISBN,NbExemplaires,CategorieId) VALUES('Programmation C#','Andrew Troelsen','978-1-',4,1),('Bases de données','Ramez Elmasri','978-2-',3,1),('Management','Stephen Robbins','978-3-',2,2),('Marketing digital','Philip Kotler','978-4-',3,4)");
            Insert(c, "INSERT INTO Zone(Nom,Type) VALUES('Salle de lecture','Lecture'),('Espace individuel','Travail individuel'),('Salle de groupe','Travail en groupe'),('Espace informatique','Ordinateurs')");
            Insert(c, "INSERT INTO Place(Numero,ZoneId) VALUES('L01',1),('L02',1),('I01',2),('I02',2),('G01',3),('PC01',4)");
        }
    }

    private static long CountOn(SqliteConnection c, string sql)
    {
        using var cmd = c.CreateCommand(); cmd.CommandText = sql;
        return Convert.ToInt64(cmd.ExecuteScalar() ?? 0);
    }
    private static void Insert(SqliteConnection c, string sql, params (string Name, object? Value)[] ps)
    {
        using var cmd = c.CreateCommand(); cmd.CommandText = sql;
        foreach (var p in ps) cmd.Parameters.AddWithValue(p.Name, p.Value ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }
}