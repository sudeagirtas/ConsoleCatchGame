using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

class Program
{
    // Oyun alanı boyutları
    static int width = 40;
    static int height = 20;

    // Oyuncu başlangıç konumu
    static int playerX = 20;
    static int playerY = 18;

    static int score = 0;

    static Random random = new Random();

    // Düşen objeleri tutan liste
    static List<Item> items = new List<Item>();

    // Log dosyası
    static StreamWriter log;

    // Log yazdırma fonksiyonu
    static void Log(string message)
    {
        log.WriteLine($"{DateTime.Now} -> {message}");
        log.Flush();
    }

    // Oyun ekranını çizdirme
    static void Draw()
    {
        Console.Clear();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (x == playerX && y == playerY)
                {
                    Console.Write("@"); // oyuncu
                }
                else
                {
                    bool printed = false;

                    foreach (var item in items)
                    {
                        if (item.X == x && item.Y == y)
                        {
                            Console.Write(item.Symbol);
                            printed = true;
                            break;
                        }
                    }

                    if (!printed)
                        Console.Write(" ");
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine("Score: " + score);
    }

    // Yeni obje oluşturma
    static void SpawnItem()
    {
        int x = random.Next(0, width);
        char symbol = random.Next(2) == 0 ? '*' : 'O';

        items.Add(new Item { X = x, Y = 0, Symbol = symbol });

        Log($"UPDATE -> itemSpawned x={x} y=0 symbol={symbol}");
    }

    // Objeleri aşağı hareket ettirme
    static void MoveItems()
    {
        foreach (var item in items)
        {
            item.Y++;

            Log($"UPDATE -> itemMoved x={item.X} y={item.Y}");
        }
    }

    // Çarpışma kontrolü
    static void CheckCollision()
    {
        for (int i = items.Count - 1; i >= 0; i--)
        {
            var item = items[i];

            Log($"CHECK -> playerX={playerX} playerY={playerY} itemX={item.X} itemY={item.Y}");

            if (item.X == playerX && item.Y == playerY)
            {
                score++;

                Log($"COLLISION -> score={score}");

                items.RemoveAt(i);
            }
        }
    }

    // Klavye input kontrolü
    static void HandleInput()
    {
        if (Console.KeyAvailable)
        {
            var key = Console.ReadKey(true).Key;

            Log($"INPUT -> key={key} playerX={playerX} playerY={playerY}");

            switch (key)
            {
                case ConsoleKey.LeftArrow:
                    if (playerX > 0)
                        playerX--;
                    break;

                case ConsoleKey.RightArrow:
                    if (playerX < width - 1)
                        playerX++;
                    break;

                case ConsoleKey.UpArrow:
                    if (playerY > 0)
                        playerY--;
                    break;

                case ConsoleKey.DownArrow:
                    if (playerY < height - 1)
                        playerY++;
                    break;
            }

            Log($"MOVE -> playerX={playerX} playerY={playerY}");
        }
    }

    static void Main()
    {
        Console.CursorVisible = false;

        // log dosyası aç
        log = new StreamWriter("log.txt", true);

        DateTime startTime = DateTime.Now;

        while (true)
        {
            HandleInput();

            // Rastgele obje spawn
            if (random.Next(10) < 3)
                SpawnItem();

            MoveItems();

            CheckCollision();

            Draw();

            // 30 saniye sonra oyun biter
            if ((DateTime.Now - startTime).TotalSeconds > 30)
            {
                Log($"GAME_END -> finalScore={score}");
                break;
            }

            Thread.Sleep(150);
        }

        log.Close();

        Console.Clear();
        Console.WriteLine("Game Over");
        Console.WriteLine("Final Score: " + score);
        Console.ReadKey();
    }
}

// Düşen obje sınıfı
class Item
{
    public int X;
    public int Y;
    public char Symbol;
}