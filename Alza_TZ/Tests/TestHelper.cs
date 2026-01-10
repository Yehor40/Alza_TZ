using DotNetEnv;

namespace Alza_TZ.Tests;

public static class TestHelper
{
    public static void LoadDotEnv()
    {
        string currentPath = AppContext.BaseDirectory;
        string? envPath = null;

        // Traverse up the directory tree to find the .env file
        while (currentPath != null)
        {
            var testPath = Path.Combine(currentPath, ".env");
            if (File.Exists(testPath))
            {
                envPath = testPath;
                break;
            }

            currentPath = Directory.GetParent(currentPath)?.FullName;
        }

        if (envPath == null)
            throw new Exception("CRITICAL: .env file not found in any parent directory of " + AppContext.BaseDirectory);

        Env.Load(envPath);
    }
}