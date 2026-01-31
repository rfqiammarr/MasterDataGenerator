public static class Generator
{
    public static void GenerateAll(string entity)
    {
        var root = Directory.GetCurrentDirectory();

        // scan project folder
        var api = Directory.GetDirectories(root, "*Api*").FirstOrDefault();
        var app = Directory.GetDirectories(root, "*Application*").FirstOrDefault();
        var infra = Directory.GetDirectories(root, "*Infrastructure*").FirstOrDefault();

        if (api == null || app == null || infra == null)
        {
            Console.WriteLine("Make sure to run the CLI from the root solution (the one that contains Api, Application, and Infrastructure)");
            return;
        }

        var apiNs = Path.GetFileName(api);
        var appNs = Path.GetFileName(app);
        var infraNs = Path.GetFileName(infra);

        // -- TARGET FOLDER --

        var dtoFolder = Path.Combine(app, "DTOs", $"{entity}s");
        var iRepoFolder = Path.Combine(app, "Interfaces", "Repositories", "Masters", $"{entity}s");
        var serviceFolder = Path.Combine(app, "Services", "Masters", $"{entity}s");
        var iServiceFolder = Path.Combine(app, "Interfaces", "Services", "Masters" , $"{entity}s");

        var repoFolder = Path.Combine(infra, "Repositories", "Masters", $"{entity}s");

        var controllerFolder = Path.Combine(api, "Areas", "V1", "Controllers", "Masters");

        var contractsCommandsFolder = Path.Combine(api, "Contracts", $"{entity}s", "Commands");
        var contractsQueriesFolder = Path.Combine(api, "Contracts", $"{entity}s", "Queries");

        // -- GENERATE --

        Generate("Dto.txt", dtoFolder, $"{entity}Dto.cs", entity, appNs);
        Generate("IRepository.txt", iRepoFolder, $"I{entity}Repository.cs", entity, appNs);
        Generate("IService.txt", iServiceFolder, $"I{entity}Service.cs", entity, appNs);
        Generate("Service.txt", serviceFolder, $"{entity}Service.cs", entity, appNs);
        Generate("ApiEndPoint.txt", serviceFolder, $"ApiEndPoint.cs", entity, appNs);
        Generate("Repository.txt", repoFolder, $"{entity}Repository.cs", entity, infraNs);
        Generate("Controller.txt", controllerFolder, $"{entity}Controller.cs", entity, apiNs);
        Generate("Request.txt", contractsCommandsFolder, $"{entity}Request.cs", entity, apiNs);
        Generate("GetRequest.txt", contractsQueriesFolder, $"Get{entity}Request.cs", entity, apiNs);
        Generate("GetResponse.txt", contractsQueriesFolder, $"Get{entity}Response.cs", entity, apiNs);

        Console.WriteLine($"\n GENERATE done for Entity: {entity}");
    }

    private static void Generate(string templateName, string folder, string fileName, string entity, string ns)
    {
        Directory.CreateDirectory(folder);

        var exePath = AppContext.BaseDirectory;
        var templatePath = Path.Combine(exePath, "Templates", templateName);

        if (!File.Exists(templatePath))
        {
            Console.WriteLine($"Template not found: {templatePath}");
            return;
        }

        var content = File.ReadAllText(templatePath);

        content = content.Replace("{{Entity}}", entity)
                         .Replace("{{Namespace}}", ns);

        var outputPath = Path.Combine(folder, fileName);
        File.WriteAllText(outputPath, content);

        Console.WriteLine($" success {outputPath}");
    }
}