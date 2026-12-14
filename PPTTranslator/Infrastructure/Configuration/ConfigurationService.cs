using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace PPTTranslator.Infrastructure.Configuration
{
    public class ConfigurationService
    {
        private readonly string _configPath;
        private readonly JavaScriptSerializer _serializer;

        public ConfigurationService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appData, "PPTTranslator");
            Directory.CreateDirectory(appFolder);
            _configPath = Path.Combine(appFolder, "settings.json");
            _serializer = new JavaScriptSerializer();
        }

        public AppConfiguration Load()
        {
            if (!File.Exists(_configPath))
            {
                return CreateDefault();
            }

            var json = File.ReadAllText(_configPath, Encoding.UTF8);
            var fileModel = _serializer.Deserialize<ConfigurationFileModel>(json);
            if (fileModel == null)
            {
                return CreateDefault();
            }

            return new AppConfiguration
            {
                LastInputFilePath = fileModel.LastInputFilePath,
                LastOutputFilePath = fileModel.LastOutputFilePath,
                SourceLanguage = string.IsNullOrWhiteSpace(fileModel.SourceLanguage) ? "Vietnamese" : fileModel.SourceLanguage,
                TargetLanguage = string.IsNullOrWhiteSpace(fileModel.TargetLanguage) ? "English" : fileModel.TargetLanguage,
                Engine = fileModel.Engine,
                ApiKey = Unprotect(fileModel.ProtectedApiKey)
            };
        }

        public void Save(AppConfiguration config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            var fileModel = new ConfigurationFileModel
            {
                LastInputFilePath = config.LastInputFilePath,
                LastOutputFilePath = config.LastOutputFilePath,
                SourceLanguage = config.SourceLanguage,
                TargetLanguage = config.TargetLanguage,
                Engine = config.Engine,
                ProtectedApiKey = Protect(config.ApiKey)
            };

            var json = _serializer.Serialize(fileModel);
            File.WriteAllText(_configPath, json, Encoding.UTF8);
        }

        private static string Protect(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var bytes = Encoding.UTF8.GetBytes(value);
            var encryptedBytes = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(encryptedBytes);
        }

        private static string Unprotect(string protectedValue)
        {
            if (string.IsNullOrWhiteSpace(protectedValue))
            {
                return string.Empty;
            }

            var encryptedBytes = Convert.FromBase64String(protectedValue);
            var bytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(bytes);
        }

        private static AppConfiguration CreateDefault()
        {
            return new AppConfiguration
            {
                SourceLanguage = "Vietnamese",
                TargetLanguage = "English",
                Engine = TranslationEngine.OpenAI,
                ApiKey = string.Empty,
                LastInputFilePath = string.Empty,
                LastOutputFilePath = string.Empty
            };
        }

        private class ConfigurationFileModel
        {
            public string LastInputFilePath { get; set; }
            public string LastOutputFilePath { get; set; }
            public string SourceLanguage { get; set; }
            public string TargetLanguage { get; set; }
            public TranslationEngine Engine { get; set; }
            public string ProtectedApiKey { get; set; }
        }
    }
}
