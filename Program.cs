using GestNotesCS.Config;
using GestNotesCS.Service;
using GestNotesCS.View;

IEtudiantService service = FabriqueService.GetEtudiantService();

if (ConfigurationApp.Parametres.Persistence == ModePersistence.Memory)
{
    var demo = service.AjouterEtudiant("Ba", "Amadou");
    foreach (double note in new[] { 10.0, 12.5, 14.0 })
        service.AjouterNote(demo.Matricule, note);
}

try
{
    new MenuConsole(service, new SaisieConsole()).Demarrer();
}
catch (InvalidOperationException)
{
    Console.WriteLine();
    Console.WriteLine("Entrée fermée, arrêt du programme.");
}