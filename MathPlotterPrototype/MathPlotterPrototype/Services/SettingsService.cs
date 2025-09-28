using MathPlotterPrototype.Models;
using Newtonsoft.Json;
using System.IO;


namespace MathPlotterPrototype.Services
{
    public static class SettingsService
    {
        private static readonly string SettingsFile = "Previous_Plot.json";

        public static void Save(FunctionParameters parameters)
        {
            var json = JsonConvert.SerializeObject(parameters, Formatting.Indented);
            File.WriteAllText(SettingsFile, json);
        }

        public static FunctionParameters Load()
        {
            if (!File.Exists(SettingsFile))
                return new FunctionParameters();

            var json = File.ReadAllText(SettingsFile);
            return JsonConvert.DeserializeObject<FunctionParameters>(json);
        }
    }
}
