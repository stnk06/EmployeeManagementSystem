using System;
using System.IO;
using System.Xml.Serialization;

namespace EmployeeManagementSystem.Utilities
{
    public class UserConfig
    {
        public string Username { get; set; }
        public bool IsRemembered { get; set; }
    }

    public static class ConfigManager
    {
        private static readonly string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "user.config");

        public static void SaveConfig(UserConfig config)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(UserConfig));
                using (StreamWriter writer = new StreamWriter(ConfigPath))
                {
                    serializer.Serialize(writer, config);
                }
            }
            catch (Exception)
            {
            }
        }

        public static UserConfig LoadConfig()
        {
            if (!File.Exists(ConfigPath))
                return new UserConfig();

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(UserConfig));
                using (StreamReader reader = new StreamReader(ConfigPath))
                {
                    return (UserConfig)serializer.Deserialize(reader);
                }
            }
            catch (Exception)
            {
                return new UserConfig();
            }
        }

        public static void ClearAutoLogin()
        {
            var config = LoadConfig();
            config.IsRemembered = false;
            SaveConfig(config);
        }
    }
}