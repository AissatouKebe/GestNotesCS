using GestNotesCS.Entity;

namespace GestNotesCS.Repository;

public interface IEtudiantRepository
{
    void Ajouter(Etudiant etudiant);
    void AjouterNote(string matricule, double note);
    Etudiant? GetByMatricule(string matricule);
    IReadOnlyList<Etudiant> GetTous();
}