using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace unitTestAspTGdd
{
    public static class TestConfiguration
    {
        private static readonly Lazy<IConfiguration> _configuration =
            new Lazy<IConfiguration>(() =>
            {
                string projectPath = Path.GetFullPath(
                    Path.Combine(
                        AppContext.BaseDirectory,
                        "../../../../webAspTgdd"));

                return new ConfigurationBuilder()
                    .SetBasePath(projectPath)
                    .AddJsonFile(
                        "appsettings.Development.json",
                        optional: false,
                        reloadOnChange: false)
                    .Build();
            });

        public static IConfiguration Configuration =>
            _configuration.Value;
    }
}