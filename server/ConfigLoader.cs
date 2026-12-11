using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace configuration
{
    public static class Configuration
    {
        static public RemoteConfig RemoteConfig;
    }

    public class ConfigLoader
    {
        public static string getDefaultConfigFilePath([CallerFilePath] string debugPath = "")
        {
            string fileName = "pcRemoteConfig.json";
            string URL = String.Empty;
#if DEBUG
            debugPath = debugPath.Replace("\\ConfigLoader.cs", "");
            debugPath = debugPath.Replace("/ConfigLoader.cs", "");
            URL = debugPath + "/packaging/";
#else
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) {
                URL = ".config/pcremote";
            } else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) {
                URL = Environment.SpecialFolder.CommonDocuments.ToString() + "/pcremote";
            }
#endif
            return URL + fileName;
        }

        public static readonly RemoteConfig defaultConfig = new RemoteConfig(
            mouseacceleration: 0.2f
        );

        public static RemoteConfig loadConfigFile()
        {
            string URL = getDefaultConfigFilePath();
            try
            {
                string fileJson = File.ReadAllText(URL);
                RemoteConfig remoteConfig = JsonSerializer.Deserialize<RemoteConfig>(fileJson);

                Console.WriteLine(fileJson);

                return remoteConfig;
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("No settings file detected, creating defualt.");
                string fileJson = JsonSerializer.Serialize<RemoteConfig>(defaultConfig);
                File.WriteAllText(URL, fileJson);
                return defaultConfig;
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine("No settings file detected, creating defualt.");
                string fileJson = JsonSerializer.Serialize<RemoteConfig>(defaultConfig);
                File.WriteAllText(URL, fileJson);
                return defaultConfig;
            }
        }

        public static void changeConfigFile(String configString)
        {
            string URL = getDefaultConfigFilePath();

            RemoteConfig remoteSetttings;

            try
            {
                remoteSetttings = JsonSerializer.Deserialize<RemoteConfig>(configString);
                File.WriteAllText(URL, configString);
                Configuration.RemoteConfig = remoteSetttings;
            }
            catch (JsonException ex)
            {
                Console.WriteLine("Reading the remote settings failed.");
                Console.WriteLine("Using the default/old settings instead.");
                remoteSetttings = loadConfigFile();
                Configuration.RemoteConfig = remoteSetttings;
            }
        }
    }

    public struct RemoteConfig
    {
        public RemoteConfig(
            float mouseacceleration
        )
        {
            this.mouseacceleration = mouseacceleration;
        }

        public float mouseacceleration { get; set; }
    }
}

