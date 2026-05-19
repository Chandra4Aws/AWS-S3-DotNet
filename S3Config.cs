#nullable disable
using System;
using System.IO;

namespace s3_crud_client
{
    public class S3Config
    {
        public string AccessKey { get; private set; }
        public string SecretKey { get; private set; }
        public string EndpointUrl { get; private set; }
        public string Region { get; private set; }

        public S3Config(string propertiesFilePath)
        {
            if (!File.Exists(propertiesFilePath))
            {
                throw new FileNotFoundException($"Could not find properties file: {propertiesFilePath}");
            }

            var lines = File.ReadAllLines(propertiesFilePath);
            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();
                // Ignore comments and empty lines
                if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("#"))
                    continue;

                var splitIndex = trimmedLine.IndexOf('=');
                if (splitIndex < 0) continue;

                var key = trimmedLine.Substring(0, splitIndex).Trim();
                var value = trimmedLine.Substring(splitIndex + 1).Trim();

                switch (key)
                {
                    case "aws.accessKeyId":
                        AccessKey = value;
                        break;
                    case "aws.secretAccessKey":
                        SecretKey = value;
                        break;
                    case "aws.endpointUrl":
                        EndpointUrl = value;
                        break;
                    case "aws.region":
                        Region = value;
                        break;
                }
            }

            if (string.IsNullOrEmpty(AccessKey) || string.IsNullOrEmpty(SecretKey) || string.IsNullOrEmpty(EndpointUrl))
            {
                throw new ArgumentException($"Missing required configuration in {propertiesFilePath}");
            }
        }
    }
}
