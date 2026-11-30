namespace GestNotesCS.Service;

internal class GenerateurMatricule : IGenerateurMatricule
{
    private int _compteur;

    public string Suivant()
    {
        _compteur++;
        return $"ism{_compteur}";
    }
}