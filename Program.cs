using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

public class Objet
{
    public string Nom;
    public string Description;
    public int Valeur;

    public Objet(string n, string d, int v)
    {
        Nom = n;
        Description = d;
        Valeur = v;
    }

    public void AfficherInfo()
    {
        Console.WriteLine("------info------");
        Console.WriteLine($"-Nom : {Nom}");
        Console.WriteLine($"-Description : {Description}");
        Console.WriteLine($"-Valeur : {Valeur}");
    }

}

public class Arme
{
    public string Nom;
    public string Description;
    public int Valeur;
    public int Degats;
    public int Portee;

    public Arme(string n, string d, int v, int d, int p)
    {
        Nom = n;
        Description = d;
        Valeur = v;
        Degats = d;
        Portee = p;
    }

    public void AfficherStatistiques()
    {
        Console.WriteLine("------statistiques-----");
        Console.WriteLine($"-Nom : {Nom}");
        Console.WriteLine($"-Description : {Description}");
        Console.WriteLine($"-Valeur : {Valeur}");
        Console.WriteLine($"-Degats : {Degats}");
        Console.WriteLine($"-Portee : {Portee}");
    }
    
}

public class Inventaire
{
    public Objet[] Objets;
    public int CapaciteMax;
    public int Quantite;

    public Inventaire(int capMax)
    {
        Objets = new Objet[capMax];
        CapaciteMax = capMax;
        Quantite = 0;
    }

    public bool AjouterObjet(Objet o)
    {
        if (Quantite < CapaciteMax)
        {
            Objets[Quantite] = o;
            Quantite++;
            return true;
        }
        else
        {
            return false;
        }
        
    }

    public void RetirerObjet(string nom)
    {
        for(int i = 0; i < Quantite; i++)
        {
            if (Objets[i].Nom == nom)
            {
                Objets[i] = null;
            }
        }
    }

    public Objet ChercherObjet(string nom)
    {
        for (int i = 0; i < Quantite; i++)
        {
            if (Objets[i].Nom == nom)
            {
                return Objets[i];
            }
        }

        return null;

    }

    public void AfficherContenu()
    {
        for(int i = 0; i < Quantite; i++)
        {
            Console.WriteLine($"{Objets[i].AfficherInfo()}");
        }
    }

    public int CalculerValeurTotale()
    {
        int s = 0;

        for(int i = 0; i < Quantite; i++)
        {
            s = s + Objets[i].Valeur;
        }

        return s;
    }

}

public class Personnage
{
    public string Nom;
    public int PointsVie;
    public int PointsVieMax;
    public int Force;
    public int Defense;
    public Inventaire Inv;

    public Personnage(string n, int pv, int pvm, int f, int d, int capMax)
    {
        Nom = n;
        PointsVie = pv;
        PointsVieMax = pvm;
        Force = f;
        Defense = d;
        Inv = new Inventaire(capMax);
    }

    public void Attaquer(Personnage cible)
    {
        cible.RecevoirDegats(Force);
    }

    public void RecevoirDegats(int degats)
    {
        int pvMax = PointsVieMax + Defense;
        
        if (degat >= pvMax)
        {
            PointsVie = 0;
            Defense = 0;
        }

        else if (degat > defense)
        {
            defense = 0;
            PointsVie = PointsVie - (degat - defense);
        }

        else
        {
            defense = defense - degat;
        }
        
    }

    public void SeReposer()
    {
        
    }

    public void Soigner(int montant)
    {
        PointsVie += montant;

        if (PointsVie > PointsVieMax)
        {
            PointsVie = PointsVieMax;
        }
    }

    public bool EstVivant()
    {
        return PointsVie > 0;
    }

    public void Equiper(Arme a)
    {
        Force = Force + a.Degats;
    }

    public void AfficherStatut()
    {
        Console.WriteLine("~~~~~~~~Statut~~~~~~~~");
        Console.WriteLine($"-Nom : {Nom}");
        Console.WriteLine($"-PV : {PointsVie}");
        Console.WriteLine($"-Stats : {Inv.CalculerValeurTotale()}");
    }

}

public class Combat
{
    Personnage Heros;
    Personnage Monstre;

    public Combat(Personnage heros, Personnage monstre)
    {
        Heros = heros;
        Monstre = monstre;
    }

    
}