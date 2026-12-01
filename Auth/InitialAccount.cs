using System.Text;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Planner.Auth;

internal static class InitialAccount
{
    public static async Task<int> RunAsync(LocalAccounts accounts)
    {
        if (Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Deschide un terminal interactiv pentru a configura contul.");
            return 1;
        }

        Console.Write("Nume de utilizator: ");
        var userName = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(userName) || userName.Length > LocalAccounts.MaxUserNameLength)
        {
            Console.Error.WriteLine("Introdu un nume de utilizator de cel mult 200 de caractere.");
            return 1;
        }

        var password = ReadPassword("Parolă: ");
        if (password.Length is 0 or > LocalAccounts.MaxPasswordLength)
        {
            Console.Error.WriteLine("Introdu o parolă de cel mult 1024 de caractere.");
            return 1;
        }

        if (password != ReadPassword("Confirmă parola: "))
        {
            Console.Error.WriteLine("Parolele introduse diferă.");
            return 1;
        }

        try
        {
            if (!await accounts.CreateAsync(userName, password))
            {
                Console.Error.WriteLine("Există deja un cont cu acest nume de utilizator.");
                return 1;
            }
        }
        catch (Exception exception) when (exception is NpgsqlException or DbUpdateException)
        {
            Console.Error.WriteLine("Contul nu a putut fi salvat. Verifică legătura și drepturile în PostgreSQL.");
            return 1;
        }

        Console.WriteLine("Contul a fost configurat.");
        return 0;
    }

    private static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        var password = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    Console.WriteLine();
                    return password.ToString();
                case ConsoleKey.Backspace when password.Length > 0:
                    password.Length--;
                    break;
                default:
                    if (!char.IsControl(key.KeyChar))
                    {
                        password.Append(key.KeyChar);
                    }
                    break;
            }
        }
    }
}
