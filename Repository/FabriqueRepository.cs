namespace GestNotesCS.Repository;

public static class FabriqueRepository
{
    private static readonly Lazy<IEtudiantRepository> _etudiantRepository =
        new(() => new EtudiantRepositoryMemoire());

    public static IEtudiantRepository GetEtudiantRepository() => _etudiantRepository.Value;
}