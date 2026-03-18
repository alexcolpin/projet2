using System;

public class Compte
{
    public int Numero { get; set; }
    public string Nom { get; set; }
    public double Solde { get; set; }

    public void Afficher()
    {
        Console.WriteLine(Numero + " / " + Nom + " / " + Solde);
    }

    public bool Crediter(double montant)
    {
        if (montant <= 0) return false;

        Solde += montant;
        return true;
    }

    public bool Debiter(double montant)
    {
        if (montant <= 0) return false;

        if (Solde - montant < -200)
        {
            Console.WriteLine("Refusé");
            return false;
        }

        Solde -= montant;
        return true;
    }

    public static void Transferer(Compte source, Compte destination, double montant)
    {
        if (source.Debiter(montant))
        {
            destination.Crediter(montant);
        }
    }
}

class Program
{
    static void Main()
    {
        Compte c1 = new Compte();
        c1.Numero = 1;
        c1.Nom = "Alice";
        c1.Solde = 1000;

        Compte c2 = new Compte();
        c2.Numero = 2;
        c2.Nom = "Bob";
        c2.Solde = 500;

        Compte c3 = new Compte();
        c3.Numero = 3;
        c3.Nom = "Charlie";
        c3.Solde = 200;

        c1.Crediter(300);
        c2.Debiter(100);
        Compte.Transferer(c1, c3, 150);

        c1.Afficher();
        c2.Afficher();
        c3.Afficher();
    }
}