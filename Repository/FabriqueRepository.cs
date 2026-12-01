using GestNotesCS.Config;

namespace GestNotesCS.Repository;

public static class FabriqueRepository
{
    private static readonly Lazy<IEtudiantRepository> _etudiantRepository = new(Creer);

    public static IEtudiantRepository GetEtudiantRepository() => _etudiantRepository.Value;

    private static IEtudiantRepository Creer() => ConfigurationApp.Parametres.Persistence switch
    {
        ModePersistence.Database => new EtudiantRepositorySqlServer(ConfigurationApp.Parametres.ConnectionString),
        _ => new EtudiantRepositoryMemoire()
    };
}