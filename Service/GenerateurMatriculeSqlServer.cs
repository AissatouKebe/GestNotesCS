using Microsoft.Data.SqlClient;

namespace GestNotesCS.Service;

internal class GenerateurMatriculeSqlServer : IGenerateurMatricule
{
    private readonly string _connectionString;

    public GenerateurMatriculeSqlServer(string connectionString) => _connectionString = connectionString;

    public string Suivant()
    {
        using var connexion = new SqlConnection(_connectionString);
        connexion.Open();
        using var commande = new SqlCommand("SELECT NEXT VALUE FOR MatriculeSeq", connexion);
        int numero = (int)commande.ExecuteScalar()!;
        return $"ism{numero}";
    }
}