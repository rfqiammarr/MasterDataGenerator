using MasterDataGenerator;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: mygen generate <EntityName>");
            return;
        }

        var command = args[0];
        var entity = args[1];

        if (command == "generate")
        {
            Generator.GenerateAll(entity);
        }
        else
        {
            Console.WriteLine($"Unknown command: {command}");
        }
    }
}