using System;
using TradeSystem2;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Password Hash Generator ===\n");

        string adminHash = PasswordHelper.HashPassword("Admin@123");
        string userHash = PasswordHelper.HashPassword("123456");

        Console.WriteLine("ADMIN HASH:");
        Console.WriteLine(adminHash);

        Console.WriteLine("\nUSER HASH:");
        Console.WriteLine(userHash);

        Console.WriteLine("\nPress any key...");
        Console.ReadKey();
    }
}