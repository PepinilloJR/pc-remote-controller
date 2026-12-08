using System.Diagnostics;
using System.Text.Json;

namespace configuration
{

    public static class Configuration
    {
        static public RemoteConfig RemoteConfig;
    }

    public class ConfigLoader
    {

        public static readonly RemoteConfig defaultConfig = new RemoteConfig(
            mouseacceleration: 0.2f
        );

        public static RemoteConfig loadConfigFile()
        {
            string fileName = "pcRemoteConfig.json";
#if DEBUG
            string URL = "packaging/";
#else
                string URL = ".config/pcremote";
#endif
            try
            {
                string fileJson = File.ReadAllText(URL + fileName);
                RemoteConfig remoteConfig = JsonSerializer.Deserialize<RemoteConfig>(fileJson);

                Console.WriteLine(fileJson);

                return remoteConfig;
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("No settings file detected, creating defualt.");
                string fileJson = JsonSerializer.Serialize<RemoteConfig>(defaultConfig);
                File.WriteAllText(URL + fileName, fileJson);
                return defaultConfig;
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine("No settings file detected, creating defualt.");
                string fileJson = JsonSerializer.Serialize<RemoteConfig>(defaultConfig);
                File.WriteAllText(URL + fileName, fileJson);
                return defaultConfig;
            }


        }

        public static void changeConfigFile(String configString)
        {
            string fileName = "pcRemoteConfig.json";
#if DEBUG
            string URL = "packaging/";
#else
                string URL = ".config/pcremote";
#endif

            RemoteConfig remoteSetttings;

            try
            {
                remoteSetttings = JsonSerializer.Deserialize<RemoteConfig>(configString);
                File.WriteAllText(URL + fileName, configString);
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

