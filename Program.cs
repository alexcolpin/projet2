using System;

public class Compte
{
    public int Numero { get; set; }
    public string Nom { get; set; }
    public double Solde { get; set; }

    // Méthode afficher :
    public void Afficher()
    {
        Console.WriteLine(Numero + " / " + Nom + " / " + Solde + " €");
    }

    // Créditer :
    public bool Crediter(double montant)
    {
        if (montant <= 0)
        {
            Console.WriteLine("Erreur : le montant doit être supérieur à 0.");
            return false;
        }

        Solde = Solde + montant;
        return true;
    }

    // Débiter (avec découvert autorisé jusqu'à -200) :
    public bool Debiter(double montant)
    {
        if (montant <= 0)
        {
            Console.WriteLine("Erreur : le montant doit être supérieur à 0.");
            return false;
        }

        if (Solde - montant < -200)
        {
            Console.WriteLine("Erreur : découvert autorisé dépassé.");
            return false;
        }

        Solde = Solde - montant;
        return true;
    }

    // Méthode transfert :
    public static void Transferer(Compte source, Compte destination, double montant)
    {
        if (source == destination)
        {
            Console.WriteLine("Erreur : transfert vers le même compte interdit.");
            return;
        }

        if (source.Debiter(montant))
        {
            destination.Crediter(montant);
            Console.WriteLine("Transfert effectué.");
        }
        else
        {
            Console.WriteLine("Transfert refusé.");
        }
    }
}

class Program
{
    static void Main()
    {
        // 1. Création des comptes :
        Compte compte1 = new Compte();
        Compte compte2 = new Compte();
        Compte compte3 = new Compte();

        // 2. Initialiser compte1 :
        compte1.Numero = 1;
        compte1.Nom = "Alice";
        compte1.Solde = 1000;

        // 3. Initialiser compte2 et compte3 :
        compte2.Numero = 2;
        compte2.Nom = "Bob";
        compte2.Solde = 500;

        compte3.Numero = 3;
        compte3.Nom = "Charlie";
        compte3.Solde = 200;

        // Tableau pour boucle :
        Compte[] comptes = { compte1, compte2, compte3 };

        Console.WriteLine("Liste des comptes :");

        foreach (Compte c in comptes)
        {
            c.Afficher();
        }

        Console.WriteLine();

        // Référence vs copie :
        Compte compte4 = compte1;

        compte1.Crediter(500);

        Console.WriteLine("Après crédit de 500 sur compte1 :");
        Console.WriteLine("Solde compte1 : " + compte1.Solde);
        Console.WriteLine("Solde compte4 : " + compte4.Solde);

        Console.WriteLine();

        compte4.Debiter(100);

        Console.WriteLine("Après débit de 100 sur compte4 :");
        Console.WriteLine("Solde compte1 : " + compte1.Solde);
        Console.WriteLine("Solde compte4 : " + compte4.Solde);

        Console.WriteLine();
        Console.WriteLine("Remarque : compte1 et compte4 pointent vers le même objet.");

        Console.WriteLine();

        // Test transfert valide :
        Compte.Transferer(compte1, compte2, 200);

        // Test transfert refusé :
        Compte.Transferer(compte3, compte2, 1000);

        // Test transfert vers le même compte :
        Compte.Transferer(compte2, compte2, 100);

        Console.WriteLine();

        // Affichage final :
        Console.WriteLine("Etat final des comptes :");
        compte1.Afficher();
        compte2.Afficher();
        compte3.Afficher();
    }
}