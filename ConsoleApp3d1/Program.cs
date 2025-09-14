// See https://aka.ms/new-console-template for more information
using System;

namespace Game3DArrayExample
{
    class Program
    {
        // Задаем размеры нашего 3D-массива
        static int width = 10;  // ширина поля
        static int height = 10; // высота поля
        static int depth = 1;   // глубина (слоев), для простоты сделаем 1 слой

        static GameObject[,,] gameField = new GameObject[width, height, depth];

        // Позиция игрока
        static int playerX = 5;
        static int playerY = 5;
        static int playerZ = 0;

        static GameObject playerObject = new GameObject("P", true);

        static void Main(string[] args)
        {
            InitializeGameField(gameField);

            // Поместим игрока на стартовую позицию
            gameField[playerX, playerY, playerZ] = playerObject;

            // Пример других объектов
            gameField[5, 2, 0] = new GameObject("B", true); // Куст "Bush"

            PrintGameField(gameField);

            Console.WriteLine("Управление: W-A-S-D - перемещение, Q - выход");

            while (true)
            {
                var key = Console.ReadKey(true).Key;

                int dx = 0, dy = 0;

                switch (key)
                {
                    case ConsoleKey.W: dy = -1; break; // Вверх
                    case ConsoleKey.S: dy = 1; break;  // Вниз
                    case ConsoleKey.A: dx = -1; break; // Влево
                    case ConsoleKey.D: dx = 1; break;  // Вправо
                    case ConsoleKey.Q: return;          // Выход
                }

                if (dx != 0 || dy != 0)
                {
                    MovePlayer(dx, dy, 0);
                    Console.Clear();
                    PrintGameField(gameField);
                    Console.WriteLine("Управление: W-A-S-D - перемещение, Q - выход");
                }
            }
        }

        static void MovePlayer(int deltaX, int deltaY, int deltaZ)
        {
            int newX = playerX + deltaX;
            int newY = playerY + deltaY;
            int newZ = playerZ + deltaZ;

            if (newX >= 0 && newX < width &&
                newY >= 0 && newY < height &&
                newZ >= 0 && newZ < depth)
            {
                // Ставим проверку проходимости — нет объектов, например:
                var targetCell = gameField[newX, newY, newZ];
                if (targetCell == null || !targetCell.IsActive)
                {
                    // Перемещаем игрока
                    gameField[playerX, playerY, playerZ] = null;
                    playerX = newX;
                    playerY = newY;
                    playerZ = newZ;
                    gameField[playerX, playerY, playerZ] = playerObject;
                }
                else
                {
                    Console.WriteLine("Препятствие! Ход невозможен.");
                }
            }
        }

        static void InitializeGameField(GameObject[,,] field)
        {
            for (int x = 0; x < field.GetLength(0); x++)
                for (int y = 0; y < field.GetLength(1); y++)
                    for (int z = 0; z < field.GetLength(2); z++)
                        field[x, y, z] = null;
        }

        static void PrintGameField(GameObject[,,] field)
        {
            for (int z = 0; z < field.GetLength(2); z++)
            {
                Console.WriteLine($"Слой {z}:");
                for (int y = 0; y < field.GetLength(1); y++)
                {
                    for (int x = 0; x < field.GetLength(0); x++)
                    {
                        if (field[x, y, z] != null)
                            Console.Write($"{field[x, y, z].Name} ");
                        else
                            Console.Write("$ ");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
        }
    }

    class GameObject
    {
        public string Name { get; }
        public bool IsActive { get; }

        public GameObject(string name, bool isActive)
        {
            Name = name;
            IsActive = isActive;
        }
    }
}