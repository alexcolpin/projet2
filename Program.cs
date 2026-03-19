using System;

public class CompteEpargne
{
    public int Numero { get; set; }
    public string Nom { get; set; }
    public double Solde { get; set; }

    public double TauxInteret { get; set; }
    public string DateOuverture { get; set; }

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
        if (Solde - montant < 0)
        {
            Console.WriteLine("Refusé");
            return false;
        }

        Solde -= montant;
        return true;
    }
}

public class ComptePayant
{
    public int Numero { get; set; }
    public string Nom { get; set; }
    public double Solde { get; set; }

    public double Commission { get; set; }
    public int NombreOperations { get; set; }

    public void Afficher()
    {
        Console.WriteLine(Numero + " / " + Nom + " / " + Solde);
    }

    public bool Crediter(double montant)
    {
        Solde += montant - Commission;
        NombreOperations++;
        return true;
    }

    public bool Debiter(double montant)
    {
        Solde -= montant + Commission;
        NombreOperations++;
        return true;
    }
}

class Program
{
    static void Main()
    {
        CompteEpargne e = new CompteEpargne();
        e.Numero = 10;
        e.Nom = "Diane";
        e.Solde = 800;
        e.TauxInteret = 0.04;
        e.DateOuverture = "01/09/2024";

        e.Crediter(100);
        e.Debiter(200);
        e.Debiter(800);
        e.Afficher();

        ComptePayant p = new ComptePayant();
        p.Numero = 11;
        p.Nom = "Emma";
        p.Solde = 600;
        p.Commission = 2;

        p.Crediter(50);
        p.Debiter(100);
        p.Debiter(50);

        p.Afficher();
        Console.WriteLine("Opérations : " + p.NombreOperations);
    }
}
/*
question partie 3 :
    1. Quelles informations sont identiques entre Compte, CompteEpargne et 
    ComptePayant ? 
        mêmes attributs : Numero, Nom, Solde

    2. Quelles méthodes sont dupliquées ? 
        mêmes méthodes : Crediter, Debiter, Afficher

    3. Que se passe-t-il si on modifie une seule classe ? 
        si on modifie une → faut modifier les autres
 
    4. Est-ce que ce code est facile à maintenir ? Pourquoi ? 
        non, car code dupliqué

*/