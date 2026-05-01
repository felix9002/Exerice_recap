public class Moteur
{
   private int puissances;
   private bool allume;
   private static int puissanceMax = 500;
   public Moteur (int puiss)
    {
        puissances = puiss;
        allume = false;
    }
    public void Demarrer()
    {
        allume=true;
    }
    public void Arreter()
    {
        allume=false;
    }
    public bool EstAllume()
    {
        return allume;
    }
    public int Getpuissance()
    {
        return puissances;
    }
    public static int GetPuissanceMax()
    {
        return puissanceMax;
    }

    public int puissance()
    {
       return puissances;
    }

}