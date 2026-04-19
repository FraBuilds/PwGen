using System.Security.Cryptography;
using System.Text;

const int DefaultLength = 16;
const int MinLength = 4;
const int MaxLength = 128;

const int DefaultCount = 1;
const int MinCount = 1;
const int MaxCount = 100;

// Set semplici e “ragionevoli”
const string Lower = "abcdefghijklmnopqrstuvwxyz";
const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
const string Digits = "0123456789";
const string Symbols = "!@#$%^&*()-_=+[]{};:,.?/";

static void PrintHelp()
{
    Console.WriteLine("pwgen - Password generator (Windows). Fatto con C# e .NET e l'intelligenza artificiale da Francesco Nole");
    Console.WriteLine();
    Console.WriteLine("Uso:");
    Console.WriteLine("  pwgen                 Genera 1 password da 16 caratteri");
    Console.WriteLine("  pwgen 24              Genera 1 password da 24 caratteri");
    Console.WriteLine("  pwgen --length 24     Genera 1 password da 24 caratteri");
    Console.WriteLine("  pwgen --count 5       Genera 5 password");
    Console.WriteLine("  pwgen --no-symbols    Esclude i simboli");
    Console.WriteLine("  pwgen --help          Mostra questo aiuto");
    Console.WriteLine();
    Console.WriteLine("Opzioni:");
    Console.WriteLine("  --length <n>   Lunghezza (min 4, max 128). Default 16");
    Console.WriteLine("  --count <n>    Quante password (min 1, max 100). Default 1");
    Console.WriteLine("  --no-symbols   Non usare simboli");
}

static bool TryParseArgs(string[] args, out int length, out int count, out bool useSymbols)
{
    length = DefaultLength;
    count = DefaultCount;
    useSymbols = true;

    if (args.Length == 0) return true;

    // Se l'utente passa solo "pwgen 24"
    if (args.Length == 1 && int.TryParse(args[0], out var loneLen))
    {
        length = loneLen;
        return Validate(length, count);
    }

    for (int i = 0; i < args.Length; i++)
    {
        var a = args[i];

        if (a is "--help" or "-h" or "/?")
        {
            PrintHelp();
            Environment.Exit(0);
        }
        else if (a == "--no-symbols")
        {
            useSymbols = false;
        }
        else if (a == "--length")
        {
            if (i + 1 >= args.Length || !int.TryParse(args[i + 1], out var v))
                return false;

            length = v;
            i++;
        }
        else if (a == "--count")
        {
            if (i + 1 >= args.Length || !int.TryParse(args[i + 1], out var v))
                return false;

            count = v;
            i++;
        }
        else
        {
            // argomento sconosciuto
            return false;
        }
    }

    return Validate(length, count);
}

static bool Validate(int length, int count)
{
    return length is >= MinLength and <= MaxLength
        && count is >= MinCount and <= MaxCount;
}

static string GeneratePassword(int length, bool useSymbols)
{
    var pool = new StringBuilder();
    pool.Append(Lower).Append(Upper).Append(Digits);
    if (useSymbols) pool.Append(Symbols);

    var chars = pool.ToString();
    if (chars.Length == 0) throw new InvalidOperationException("Character pool is empty.");

    // Generazione con RNG crittografico
    var bytes = new byte[length];
    RandomNumberGenerator.Fill(bytes);

    var result = new char[length];
    for (int i = 0; i < length; i++)
    {
        result[i] = chars[bytes[i] % chars.Length];
    }

    return new string(result);
}

// ---- main
if (!TryParseArgs(args, out int length, out int count, out bool useSymbols))
{
    Console.Error.WriteLine("Argomenti non validi. Usa --help per vedere l'uso.");
    Environment.Exit(2);
}

for (int i = 0; i < count; i++)
{
    Console.WriteLine(GeneratePassword(length, useSymbols));
}