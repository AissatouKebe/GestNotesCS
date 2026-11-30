using GestNotesCS.Repository;

namespace GestNotesCS.Service;

public static class FabriqueService
{
    private static readonly Lazy<IGenerateurMatricule> _generateur =
        new(() => new GenerateurMatricule());

    private static readonly Lazy<IRegleAdmission> _regleAdmission =
        new(() => new RegleMoyenneMinimale(10));

    private static readonly Lazy<IEtudiantService> _etudiantService =
        new(() => new EtudiantService(
            FabriqueRepository.GetEtudiantRepository(),
            _generateur.Value,
            _regleAdmission.Value));

    public static IGenerateurMatricule GetGenerateurMatricule() => _generateur.Value;
    public static IRegleAdmission GetRegleAdmission() => _regleAdmission.Value;
    public static IEtudiantService GetEtudiantService() => _etudiantService.Value;
}