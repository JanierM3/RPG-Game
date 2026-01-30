// Rpg por turnos
using System;
using static
System.Runtime.InteropServices.JavaScript.JSType;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("\nCon que clase te gustaria jugar (Guerrero, Mago, Berserker): \n");
        string clase = Console.ReadLine().Trim();

        Console.WriteLine("\nQue raza quieres elegir: (Humano, Elfo, Orco, Goblin, Demon," + "Angel, Criatura del vacio, Alien) \n");
        string raza = Console.ReadLine().Trim();

        // Equals y el StringComparison.OrdinalIgnoreCase es por si el usuario ingresa caracteres así "elfo", "ORCO","ElFo" y seran considerados iguales
        if (raza.Equals("Humano", StringComparison.OrdinalIgnoreCase) ||
                        raza.Equals("Elfo", StringComparison.OrdinalIgnoreCase) ||
                        raza.Equals("Orco", StringComparison.OrdinalIgnoreCase) ||
                        raza.Equals("Goblin", StringComparison.OrdinalIgnoreCase) ||
                        raza.Equals("Demon", StringComparison.OrdinalIgnoreCase) ||
                        raza.Equals("Angel", StringComparison.OrdinalIgnoreCase) ||
                        raza.Equals("Criatura del vacio", StringComparison.OrdinalIgnoreCase) ||
                        raza.Equals("Alien", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nQue fisico quieres que tenga tu personaje: (Musculoso, Flaco, Gordo, Normal) \n");
            string fisico = Console.ReadLine().Trim();

            Console.WriteLine("\nQue genero quieres que tenga tu personaje: (Hombre, Mujer, Nose)");
            string genero = Console.ReadLine().Trim();

            Console.WriteLine("\nQuieres que tu personaje tenga una cicatriz de guerra: (S/N)");
            string cicatriz = Console.ReadLine().Trim();

            if(cicatriz.Equals("S", StringComparison.OrdinalIgnoreCase))   
            {
                Console.WriteLine("Tu personaje tiene una cicatriz\r\n");

            }
            else
            {
                onsole.WriteLine("Parece que eres nuevo en la guerra\r\n");
            }
        }

        Console.WriteLine("¿Como quieres que se llame tu personaje?: ");
        string nombre = Console.ReadLine();

        Personaje miPersonaje = null;

        // Equals y el StringComparison.OrdinalIgnoreCase es por si el usuario ingresa caracteres así "Guerrero", "guerrero", "GUERRERO", y "GuErReRo" y serán considerados iguales
        if (clase.Equals("Guerrero", StringComparison.OrdinalIgnoreCase))
        {
            miPersonaje = new Guerrero();
        }

        else if (clase.Equals("Mago", StringComparison.OrdinalIgnoreCase))
        {
            miPersonaje = new Mago();
        }

        else if (clase.Equals("Berserker", StringComparison.OrdinalIgnoreCase))
        {
            miPersonaje = new Berserker();
        }

        if (miPersonaje != null)
        {
            miPersonaje.Nombre = nombre;
            miPersonaje.Atacar();
            miPersonaje.Defender();
        }
        else
        {
            Console.WriteLine("Clase no reconocida se implementará mas adelante");
        }
    }
}

public class Personaje
{
    public string Nombre {get; set;}
     public int PuntosVida { get; private set; }
    public int fuerza { get; private set; }
    public int poderMagico { get; private set; }
    public int furiaDescotrolada { get; private set; }

    public int PuntosVida
    {
        get{ return PuntosVida; }  
        set { PuntosVida = value > 0 ? value : 1; } 
    }

    public int Fuerza
    {
        get { return fuerza; }
        set { fuerza = value > 0 ? value : 1; } // Asegura que la fuerza sea al menos 1
    }

    public int poderMagico
    {
        get { return poderMagico; }
        set { poderMagico = value > 0 ? value : 1;}
    }

    public int FuriaDescotrolada
    {
        get { return furiaDescotrolada; }
        set { furiaDescotrolada = value > 0 ? value : 1; }
    }

    public virtual void Atacar()
    {
        Console.WriteLine($"{Nombre} ataca.");
    }

    public virtual void Defender()
    {
        Console.WriteLine($"{Nombre} se defiende");
    }
}

public class Guerrero : Personaje
{
    public Guerrero()
    {
        Fuerza = 100;
    }

    public override void Atacar()
    {
        Console.WriteLine($"\n{Nombre} lanza un ataque con una fuerza de {Fuerza}.");
        Console.WriteLine("El impacto del ataque le ha causado un daño considerable " +
                          "a enemigo pero se esta reponiendo para atacar");
    }

    public override void Defender()
    {
        Console.WriteLine("\n El enemigo lanza un ataque poderoso");
        Console.WriteLine($"{Nombre} levanta su espadón y se defiende, omitiendo el daño de su rival.");
    }

}

public class Berserker : Personaje
{
    public Berserker()
    {
        FuriaDescotrolada = 1000;
    }

    public override void Atacar()
    {
        Console.WriteLine($"\n{Nombre} Se abalanza hacia su enemigo con una furia desenfrenada de: " +
                         $"{FuriaDescotrolada} de la habilidad furia descontrolada");

        Console.WriteLine("El impacto del ataque le ha causado un daño considerable a " +
                         "enemigo pero se esta reponiendo para atacar");
    }

     public override void Defender()
    {
        Console.WriteLine("\n El enemigo lanza un ataque poderoso");

        Console.WriteLine($"{Nombre} Esquiva los ataques con sus reflejos agudos");

        Console.WriteLine("Ahora activas tu definitiva y lo atacas sin titubear, " +
                         " se ensalzan en una batalla difícil");

        Console.WriteLine("Golpes van y vienen heridas por doquier");

        Console.WriteLine($"La batalla se definirá con un solo ataque, " +
                         $" el enemigo toma la iniciativa pero {Nombre}");

        Console.WriteLine($"{Nombre} Usa una habilidad oculta que toma por sorpresa a su rival  " +
                         $"y le da la victoria {Nombre}");
    }
}

public class Mago : Personaje
{
    public Mago()
    {
        PoderMagico = 200;
    }

    public override void Atacar()
    {
        Console.WriteLine($"\n{Nombre} Lanza una habilidad con un poder mágico de {PoderMagico}");
        Console.WriteLine("El impacto del ataque le ha causado un daño considerable al enemigo " +
                         "pero se esta reponiendo para atacar");
    }

    public override void Defender()
    {
        Console.WriteLine("\n El enemigo lanza un ataque poderoso");
        Console.WriteLine($"{Nombre} Crea un escudo mágico que repele el ataque de su enemigo y se lo devuelve " +
                          $"multiplicado x2");
    }
}
