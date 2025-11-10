using System.Text.Json.Serialization;
class Program
{
    static void Main()
    {

        /* Console.WriteLine("Hello, World!");
        Console.WriteLine("Digite seu nome: ");
        string nome = Console.ReadLine();
        Console.WriteLine($"Olá {nome}!");
        Console.WriteLine("Digite o ano do seu nascimento");
        int ano = int.Parse(Console.ReadLine());
        int idade = 2025 - ano;
        Console.WriteLine($"Você tem {idade} anos.");

        if (idade >= 18) Console.WriteLine("Você é maior de idade");
        else Console.WriteLine("Você é menor de idade");
        string[] nomes = { "fredi", "Mariana" };

        if (string.Equals(nomes[0], "fReDi", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Igual");
        }
        for (int i = 0; i < 2; i++)
        {
            Console.WriteLine(nome[i]);
        }
        foreach (string nomeF in nomes)
        {
            Console.WriteLine(nomeF);
        } */

        /* string nome = "fredi";
        Console.WriteLine(nome.Length);
        Console.WriteLine(nome.EndsWith("di"));
        Console.WriteLine(nome.StartsWith("F"));
        Console.WriteLine(nome.Contains("ed"));
        Console.WriteLine(nome.IndexOf("ed"));
        Console.WriteLine(string.IsNullOrEmpty(nome));
        Console.WriteLine(string.IsNullOrWhiteSpace(nome));

        string[] nomesSpaco = { "Fredi", "Machado" };
        Console.WriteLine(string.Join('+', nomesSpaco));

        Test t = new Test();
        t.X = 10;

        Test t2 = t;
        t2.X = 20;

        Console.WriteLine(t.X); */
        /* 
                string s = null;
                try
                {
                    Console.WriteLine(s.Length);
                }
                catch (System.NullReferenceException)
                {
                    Console.WriteLine("Erro");
                } */

        /* Ilogger logger = new FileLogger("mylog.txt");
        contaBanco conta1 = new contaBanco("Fredi", 100, logger);
        contaBanco conta2 = new contaBanco("Mariana", 100, logger);

        List<contaBanco> contas = new List<contaBanco>();

        contas.Add(conta1);
        contas.Add(conta2);

        foreach (contaBanco conta in contas)
        {
            Console.WriteLine(conta.Balance);
        }

        DataStore<string> store = new DataStore<string>();
        store.Value = "Fredi";
        Console.WriteLine(store.Value.Length); */

        /* var calculate = new Calculate(Sum);
        var result = calculate(10, 20);
        Console.WriteLine(result);
        Run(calculate);
        Run(Multiply); */

        /* "Testando".WriteLine(ConsoleColor.Red); */
        int[] numbers = { 1, 4, 8, 10, 42 };
        var n = numbers.OrderByDescending(num => num);

        var accounts = new List<contaBanco>
        {
            new contaBanco("Fredi", 100) { Branch = "123" },
            new contaBanco("Mariana", 50) { Branch = "321" },
            new contaBanco("Isabella", 50) { Branch = "321" }
        };

        var acc = accounts.GroupBy(account => account.Branch);

        foreach (var group in acc)
        {
            Console.WriteLine($"Agência: {group.Key}");
            Console.WriteLine("----");
            foreach (var account in group)
            {
                Console.WriteLine($"{account.Name} possui ${account.Balance}");
            }
            Console.WriteLine("----");
        }

        var nameQuery = accounts.Select(account => new { account.Name, account.Branch });
        var test = Enumerable.Empty<int>();
        var range = Enumerable.Range(0, 26).Select(number => (char)('a' + number));

        
        RunAsync().GetAwaiter().GetResult();

        
        var multiply = (int x, int y) => x * y;
        Run(multiply);

        var test2 = (string name) => Console.WriteLine(name);
        test2("Testando lambda string");
    }

    

    static async Task RunAsync()
    {
        Console.WriteLine("Executando...");

        var task = Task.Run(() =>
        {
            Thread.Sleep(5000);
            Console.WriteLine("Acordou..");
            return 42;
        });

        var result = await task;
        Console.WriteLine("Pronto");
        Console.WriteLine(result);
        Console.WriteLine();
    }

    static void Run(Func<int, int, int> calc)
    {
        Console.WriteLine(calc(10, 5));
    }

    static int Sum(int a, int b)
    {
        return a + b;
    }
    static int Multiply(int x, int y)
    {
        return x * y;
    }
}

delegate int Calculate(int a, int b);

/* class Test
{
    public int X;
} */

class DataStore<T>
{
    public T Value { get; set; }
}

class FileLogger : Ilogger
{
    private readonly string filePath;
    public FileLogger(string filePath)
    {
        this.filePath = filePath;
    }
    public void log(string message)
    {
        File.AppendAllText(filePath, $"{message}{Environment.NewLine}");
    }
}
class ConsoleLogger : Ilogger
{
    public void log(string message)
    {
        Console.WriteLine($"LOGGER: {message}");
    }
}
interface Ilogger
{
    void log(string message);

}
class contaBanco
{
    private string nome{ get; set; }

    private readonly Ilogger logger;
    private decimal saldo;
    public string Branch { get; set; }

    public string Name
    {
        get{ return nome; }
    }
    public decimal Balance
    {
        get { return saldo; }
    }

    [JsonConstructor]
    public contaBanco(string name, decimal balance)
        : this(name, balance, new ConsoleLogger())
    {
    }

    public contaBanco(string nome, decimal saldo, Ilogger logger)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome Invalido.", nameof(nome));
        }
        if (saldo < 0)
        {
            throw new Exception("Saldo não pode ser negativo");
        }
        this.nome = nome;
        this.saldo = saldo;
        this.logger = logger;
    }
    public void Depositar(decimal amontoado)
    {
        if (amontoado <= 0)
        {
            logger.log($"Não é possivel depositar {amontoado} na conta de {nome}");
            return;
        }
        saldo += amontoado;
    }

    public decimal GetSaldo()
    {
        return saldo;
    }
}