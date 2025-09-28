using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace PlotPro.Tests.UI
{
    public static class UIAppLauncher
    {
        public static string ResolveAppPath()
        {
            // 1) Environment variable wins
            var env = Environment.GetEnvironmentVariable("APP_PATH");
            if (!string.IsNullOrWhiteSpace(env) && File.Exists(env))
                return env!;

            // 2) Try common build output locations (Debug/Release, AnyCPU/x64)
            var probeRoots = new[]
            {
            Path.GetFullPath(Path.Combine(TestContext.CurrentContext.WorkDirectory, @"..\..\..\..")), // repo root-ish
            TestContext.CurrentContext.WorkDirectory
        };

            foreach (var root in probeRoots.Distinct())
            {
                if (!Directory.Exists(root)) continue;

                var candidates = Directory.EnumerateFiles(root, "Plot.Shell.exe", SearchOption.AllDirectories)
                    .Where(p => p.Contains(@"\bin\") && p.Contains("net8.0-windows"))
                    .OrderByDescending(File.GetLastWriteTimeUtc)
                    .ToList();

                if (candidates.Any())
                    return candidates.First();
            }

            Assert.Inconclusive("Could not locate Plot.Shell.exe. Set APP_PATH to the full path of your shell exe.");
            throw new InvalidOperationException(); // keeps compiler happy
        }
    }
}
