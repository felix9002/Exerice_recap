class Program
{
    static void Main()
    {
        // 1. Véhicules
        Bus bus1 = new Bus(1, 60, 300, true);
        Bus bus2 = new Bus(2, 60, 300, false);
        Tram tram = new Tram(3, 120, 450, 2);
        MetroAutomatique metro = new MetroAutomatique(4, 200, 500);

        Vehicules[] flotte = { bus1, bus2, tram, metro };

        // 2. Arrêts
        Arret a1 = new Arret("Gare Centrale");
        Arret a2 = new Arret("Université");
        Arret a3 = new Arret("Marché");

        a1.AjouterPassagers(10);
        a2.AjouterPassagers(6);
        a3.AjouterPassagers(8);

        Arret[] arrets = { a1, a2, a3 };

        // 3. Ligne
        Ligne ligne = new Ligne(42, arrets, flotte);

        // 4. Puissance max
        Console.WriteLine(Moteur.GetPuissanceMax());

        // 5. Lancer service
        ligne.LancerService();

        // 6. Simulation
         ligne.SimulerTour();

        // 7. Exception vitesse
        try
        {
            bus1.Accelerer(40);    
            bus1.Freiner(200); // provoque vitesse négative indirecte
        }
        catch (Exception e)
        {
            Console.WriteLine("Erreur vitesse : " + e.Message);
        }

        // 8. GPS
        bus1.ActualiserPosition(50.85, 4.35);
        Console.WriteLine($"Position Bus1: {bus1.Latitude}, {bus1.Longitude}");

        // 9. Types
        foreach (var v in flotte)
            Console.WriteLine(v.GetTypeVehicule());

        // 10. Incident
        foreach (var v in flotte)
        {
            if (v is MetroAutomatique m)
                m.SignalerIncident("Porte bloquée");
        }
    }
}
