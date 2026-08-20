Console.ForegroundColor = ConsoleColor.DarkGreen;

Console.WriteLine("==============================");
Console.WriteLine("Bienvenido A Dungeon Crawler");
Console.WriteLine("==============================");

// estadisticas
int vida = 100;
int ataque = 10;
int defensa = 5;
int oro = 0;

Console.WriteLine("Tu personaje arranca con: ");
Console.WriteLine($"* Vida: {vida} ");
Console.WriteLine($"* Ataque: {ataque}");
Console.WriteLine($"* defensa: {defensa}") ;
Console.WriteLine($"* Oro: {oro}");

// Lista de enemigos
List<string> enemigos = new List<string>{ "Gobling", "Minotauro", "Esqueleto" };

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
            Console.Beep(440, 300);
            enemigos.Remove(enemigos[0]);
            ListaEnemigos();
            break;

        case 2:
            Console.Clear();
            Console.WriteLine($"Escapaste de {enemigos[0]}!!");
            Console.Beep(494, 300);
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
