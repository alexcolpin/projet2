using System;

public class Compte
{
    public int Numero { get; set; }
    public string Nom { get; set; }
    public double Solde { get; set; }

    public Compte(int numero, string nom, double solde)
    {
        Numero = numero;
        Nom = nom;
        Solde = solde;
    }

    public virtual bool Crediter(double montant)
    {
        if (montant <= 0) return false;

        Solde += montant;
        return true;
    }

    public virtual bool Debiter(double montant)
    {
        if (Solde - montant < -200)
        {
            Console.WriteLine("Refusé");
            return false;
        }

        Solde -= montant;
        return true;
    }

    public void Afficher()
    {
        Console.WriteLine(Numero + " / " + Nom + " / " + Solde);
    }
}

public class CompteEpargne : Compte
{
    public double TauxInteret { get; set; }
    public string DateOuverture { get; set; }

    public CompteEpargne(int n, string nom, double s, double t, string d)
        : base(n, nom, s)
    {
        TauxInteret = t;
        DateOuverture = d;
    }

    public override bool Debiter(double montant)
    {
        if (Solde - montant < 0)
        {
            Console.WriteLine("Refusé");
            return false;
        }

        return base.Debiter(montant);
    }
}

public class ComptePayant : Compte
{
    public double Commission { get; set; }
    public int NombreOperations { get; set; }

    public ComptePayant(int n, string nom, double s, double c)
        : base(n, nom, s)
    {
        Commission = c;
        NombreOperations = 0;
    }

    public override bool Crediter(double montant)
    {
        NombreOperations++;
        return base.Crediter(montant - Commission);
    }

    public override bool Debiter(double montant)
    {
        NombreOperations++;
        return base.Debiter(montant + Commission);
    }
}

class Program
{
    static void Main()
    {
        Compte c1 = new Compte(20, "Farid", 1500);
        CompteEpargne c2 = new CompteEpargne(21, "Gina", 1000, 0.03, "15/01/2024");
        ComptePayant c3 = new ComptePayant(22, "Hugo", 700, 3);

        c1.Afficher();
        c2.Afficher();
        c3.Afficher();
    }
}