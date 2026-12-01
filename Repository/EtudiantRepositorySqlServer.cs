using GestNotesCS.Entity;
using Microsoft.Data.SqlClient;

namespace GestNotesCS.Repository;

internal class EtudiantRepositorySqlServer : IEtudiantRepository
{
    private readonly string _connectionString;

    public EtudiantRepositorySqlServer(string connectionString) => _connectionString = connectionString;

    public void Ajouter(Etudiant etudiant)
    {
        using var connexion = new SqlConnection(_connectionString);
        connexion.Open();
        using var commande = new SqlCommand(
            "INSERT INTO Etudiant (Matricule, Nom, Prenom) VALUES (@matricule, @nom, @prenom)", connexion);
        commande.Parameters.AddWithValue("@matricule", etudiant.Matricule);
        commande.Parameters.AddWithValue("@nom", etudiant.Nom);
        commande.Parameters.AddWithValue("@prenom", etudiant.Prenom);
        commande.ExecuteNonQuery();
    }

    public void AjouterNote(string matricule, double note)
    {
        using var connexion = new SqlConnection(_connectionString);
        connexion.Open();
        using var commande = new SqlCommand(
            "INSERT INTO Note (Matricule, Valeur) VALUES (@matricule, @valeur)", connexion);
        commande.Parameters.AddWithValue("@matricule", matricule);
        commande.Parameters.AddWithValue("@valeur", note);
        commande.ExecuteNonQuery();

    }

    public Etudiant? GetByMatricule(string matricule)
    {
        using var connexion = new SqlConnection(_connectionString);
        connexion.Open();

        Etudiant etudiant;
        using (var commande = new SqlCommand(
            "SELECT Matricule, Nom, Prenom FROM Etudiant WHERE Matricule = @matricule", connexion))
        {
            commande.Parameters.AddWithValue("@matricule", matricule);
            using var lecteur = commande.ExecuteReader();
            if (!lecteur.Read())
                return null;
            etudiant = new Etudiant(lecteur.GetString(0), lecteur.GetString(1), lecteur.GetString(2));
        }

        using (var commande = new SqlCommand(
            "SELECT Valeur FROM Note WHERE Matricule = @matricule ORDER BY Id", connexion))
        {
            commande.Parameters.AddWithValue("@matricule", etudiant.Matricule);
            using var lecteur = commande.ExecuteReader();
            while (lecteur.Read())
                etudiant.Notes.Add(lecteur.GetDouble(0));
        }

        return etudiant;
    }

    public IReadOnlyList<Etudiant> GetTous()
    {

        var etudiants = new List<Etudiant>();
        var parMatricule = new Dictionary<string, Etudiant>(StringComparer.OrdinalIgnoreCase);

        using var connexion = new SqlConnection(_connectionString);
        connexion.Open();

        using (var commande = new SqlCommand(
            "SELECT Matricule, Nom, Prenom FROM Etudiant ORDER BY Id", connexion))
        using (var lecteur = commande.ExecuteReader())
        {
            while (lecteur.Read())
            {
                var etudiant = new Etudiant(lecteur.GetString(0), lecteur.GetString(1), lecteur.GetString(2));
                etudiants.Add(etudiant);
                parMatricule[etudiant.Matricule] = etudiant;
            }
        }

        using (var commande = new SqlCommand(
            "SELECT Matricule, Valeur FROM Note ORDER BY Id", connexion))
        using (var lecteur = commande.ExecuteReader())
        {
            while (lecteur.Read())
                parMatricule[lecteur.GetString(0)].Notes.Add(lecteur.GetDouble(1));
        }

        return etudiants;
    }
}