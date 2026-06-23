using DbUp;

var connectionString =
    Environment.GetEnvironmentVariable("STEPCALC_CONNECTION_STRING")
    ?? "Server=localhost,1433;Database=StepCalc;User Id=sa;Password=StepCalc_dev_12345!;TrustServerCertificate=True;MultipleActiveResultSets=True";

EnsureDatabase.For.SqlDatabase(connectionString);

var upgradeEngine = DeployChanges.To
    .SqlDatabase(connectionString)
    .WithScriptsEmbeddedInAssembly(typeof(Program).Assembly)
    .WithTransaction()
    .LogToConsole()
    .Build();

var result = upgradeEngine.PerformUpgrade();

if (result.Successful)
{
    Console.WriteLine("Database migrations applied successfully.");
    return 0;
}

Console.Error.WriteLine(result.Error);
return 1;
