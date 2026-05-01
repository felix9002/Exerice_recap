
public abstract class Vehicules
{
    private int numero;
    private double vitesse;
    private int capacitemax;
    private Moteur moteur;

    public Vehicules (int num, int capmax, int puiss)
    {
        numero = num;
        capacitemax = capmax;
        moteur = new Moteur(puiss);
        vitesse = 0;
    }
    public int Numero
    {
        get
        { 
           return numero;
        }
    }
    public double Vitesse
    {
        get
        {
            return vitesse;
        }
        private set
        {   
            if(value < 0 || value > 120)
                throw new ArgumentOutOfRangeException("vitesse invalide");
            vitesse = value;

        }

    }
    public void Accelerer (int increment)
    {   
        vitesse = Math.Min(120, vitesse + increment);
    }
    public void Freiner (int decrement)
    {
         vitesse = Math.Max(0, vitesse - decrement);
    }
    public abstract void Demarrer ();
    public abstract string GetTypeVehicule ();

    public void AfficherEtat()
    {
        Console.WriteLine($"Vehicule {numero} ({GetTypeVehicule()}) - Vitesse: {vitesse} km/h - Moteur: {(moteur.EstAllume() ? "Allumé" : "Éteint")}");
    }

        protected Moteur GetMoteur() => moteur;

}
