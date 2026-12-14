namespace AmazonAurora.Servers;

public enum ServerEnvironment
{
    /// <summary>
    /// Amazon Aurora API endpoint (via Amazon RDS)
    /// </summary>
    Production,
}

public static class ServerEnvironmentExtensions
{
    extension(ServerEnvironment)
    {
        public static ServerEnvironment Default() => ServerEnvironment.Production;
    }
}
