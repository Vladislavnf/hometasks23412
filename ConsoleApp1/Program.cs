using System;
using System.IO;
using System.Diagnostics;
using System.Threading;

class Program
{
    static bool stopFlag = false;

    static void Main(string[] args)
    {
        Console.WriteLine("=== РОБОТА З ФАЙЛОМ ===");
        Console.WriteLine("Меню:\n1 - Шифрування\n2 - Розшифрування");
        Console.Write("Виберіть режим: ");
        string choice = Console.ReadLine();

        Console.Write("Введіть ім'я файлу: ");
        string filename = Console.ReadLine();
        Console.Write("Введіть пароль: ");
        string password = Console.ReadLine();

        // Потік для зупинки процесу
        Thread stopThread = new Thread(() =>
        {
            Console.WriteLine("Натисніть 's' + Enter для зупинки процесу...");
            string cmd = Console.ReadLine();
            if (cmd.ToLower() == "s")
                stopFlag = true;
        });
        stopThread.Start();

        Stopwatch sw = Stopwatch.StartNew();

        if (choice == "1")
            ProcessFile(filename, password, true);   // шифрування
        else if (choice == "2")
            ProcessFile(filename, password, false);  // розшифрування
        else
            Console.WriteLine("Невірний вибір!");

        sw.Stop();
        Console.WriteLine($"Загальний час: {sw.Elapsed.Seconds} сек");

        stopThread.Join(); // чекаємо завершення потоку зупинки
    }

    static void ProcessFile(string filename, string password, bool encrypt)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine($"Файл {filename} не знайдено!");
            return;
        }

        string outFile = encrypt ? filename + ".enc" : "dec_" + filename;

        using (FileStream inFile = new FileStream(filename, FileMode.Open, FileAccess.Read))
        using (FileStream outFileStream = new FileStream(outFile, FileMode.Create, FileAccess.Write))
        {
            int i = 0;
            int passLen = password.Length;

            Console.WriteLine(encrypt ? "Шифрування..." : "Розшифрування...");

            int b;
            while ((b = inFile.ReadByte()) != -1)
            {
                if (stopFlag)
                {
                    Console.WriteLine("Робота зупинена користувачем.");
                    outFileStream.Close();
                    File.Delete(outFile); // видаляємо частково оброблений файл
                    return;
                }

                byte encryptedByte = (byte)(b ^ password[i % passLen]);
                outFileStream.WriteByte(encryptedByte);
                i++;

                // Імітація тривалого процесу
                if (i % 1000 == 0)
                    Thread.Sleep(1);
            }
        }

        Console.WriteLine(encrypt ? $"Файл зашифровано у: {outFile}" : $"Файл розшифровано у: {outFile}");
    }
}