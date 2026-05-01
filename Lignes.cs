public class Ligne
{
    private int numeroLigne;
    private Arret[] arrets;
    private Vehicules[] vehicules;

    public Ligne (int numero, Arret[] arrets, Vehicules[] vehicules)
    {
        numeroLigne = numero;
        this.arrets = arrets;
        this.vehicules = vehicules;
    }

    public void LancerService()
    {
        foreach (var v in vehicules)
            v.Demarrer();
    }

    public void SimulerTour()
    {
        foreach (var v in vehicules)
        {
            foreach (var a in arrets)
            {
                a.FaireMonter(5);
    
                v.AfficherEtat();
            }
        }
    }
}
