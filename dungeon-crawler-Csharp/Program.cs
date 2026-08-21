// Instanciacion de objetos - Asi se crea

Jugador jugador = new Jugador();
// jugador.AsignarId(1);
// Molde o clase de mi objeto, de acá salen todos

Console.ForegroundColor = ConsoleColor.DarkGreen;

Console.WriteLine("==============================");
Console.WriteLine("Bienvenido A Dungeon Crawler");
Console.WriteLine("==============================");
Console.WriteLine("Tu personaje arranca con: ");
Console.WriteLine($"* ID: {jugador.IdJugador} ");
Console.WriteLine($"* Vida: {jugador.vida} ");
Console.WriteLine($"* Ataque: {jugador.ataque}");
Console.WriteLine($"* defensa: {jugador.defensa}");
Console.WriteLine($"* Oro: {jugador.oro}");

// Lista de enemigos
List<string> enemigos = new List<string> { "Gobling", "Minotauro", "Esqueleto" };

void ListaEnemigos()
{
    if (enemigos.Count == 0) { return; }

    Console.ForegroundColor = ConsoleColor.Red;

    Console.WriteLine("==============================");

    Console.WriteLine("Enemigos Faltantes por derrotar:");
    foreach (string enemigo in enemigos)
    {
        Console.WriteLine("- " + enemigo);
    }

    Console.WriteLine("==============================");
    Console.ForegroundColor = ConsoleColor.DarkGreen;

}

ListaEnemigos();


// Switch con Acciones

do
{
    // Acciones
    Console.WriteLine("Dungeon 1");
    Console.WriteLine($"Te cruzaste con el {enemigos[0]}");
    Console.WriteLine("Que decidis hacer?");
    Console.WriteLine("[1] - Atacar");
    Console.WriteLine("[2] - Escapar");
    Console.Write("Selecciona una Opcion: ");

    int opcion = int.Parse(Console.ReadLine());


    switch (opcion)
    {
        case 1:
            Console.Clear();
            Console.WriteLine($"Mataste al Enemigo {enemigos[0]}");
            // Console.Beep(440, 300);
            enemigos.Remove(enemigos[0]);
            ListaEnemigos();
            break;

        case 2:
            Console.Clear();
            Console.WriteLine($"Escapaste de {enemigos[0]}!!");
            // Console.Beep(494, 300);
            enemigos.Remove(enemigos[0]);
            break;
        default:
            Console.Clear();
            Console.Write("Se ingreso un valor fuera de rango");
            break;
    }
}
while (enemigos.Count > 0);

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("Felicidades Terminaste la Dungeon 1");

// Console.Beep() Realiza un sonido en la consola
// Console.Clear() Limpia toda la consola

// Console.ForegroundColor = ConsoleColor.DarkGreen; // Permite darle colores a los textos
public class Jugador
{
    // prueba con private
    // Get me permite recuperar el valor de la propiedad privada
    private int _idJugador { get; set; }
    public int IdJugador
    {
        get { return _idJugador; }
        set { _idJugador = value; }
    }

    public int vida = 120;
    public int ataque = 10;
    public int defensa = 5;
    public int oro = 0;


    // Metodos
    public void AsignarID(int id)
    {
        _idJugador = id;
    }
}

public class Enemigo
{
    public int vida = 50;
    public int ataque = 5;
    public int defensa = 2;
}