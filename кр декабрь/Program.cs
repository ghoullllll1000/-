using System;

namespace кр_декабрь
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player(100, false, 120);

            Scene scene = new Scene();

            Door door1 = new Door("Главный вход", true);
            Door door2 = new Door("Окно", false);
            Checkpoint checkpoint1 = new Checkpoint("Комната");
            Checkpoint checkpoint2 = new Checkpoint("Коридор");
            Trap trap1 = new Trap(15, "Шипы");
            Trap trap2 = new Trap(20, "Копья");
            Light light1 = new Light("Лампа");

            scene.AddObjects(door1);
            scene.AddObjects(door2);
            scene.AddObjects(checkpoint1);
            scene.AddObjects(checkpoint2);
            scene.AddObjects(trap1);
            scene.AddObjects(trap2);
            scene.AddObjects(light1);

            scene.PrintAll();
        }
    }
}
