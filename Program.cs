using System;
using System.IO;
using System.Threading.Tasks;

namespace s3_crud_client
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string propertiesFile = "config.properties";
            S3Config config;

            try
            {
                config = new S3Config(propertiesFile);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return;
            }

            using var s3Service = new S3Service(config);

            string bucketName = $"test-crud-bucket-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
            string objectKey = "folder1/test-file.txt";
            string objectKey2 = "folder2/subfolder/another-file.txt";

            string? tempFile = null;
            string? tempFile2 = null;
            string? downloadFile = null;

            try
            {
                // Setup temp files
                tempFile = Path.GetTempFileName();
                await File.WriteAllTextAsync(tempFile, "Hello S3 CRUD World! This is the original content.");

                tempFile2 = Path.GetTempFileName();
                await File.WriteAllTextAsync(tempFile2, "Content for a second file deep in a folder.");

                downloadFile = Path.GetTempFileName();

                // 1. Create
                Console.WriteLine("\n[1] Creating Bucket...");
                await s3Service.CreateBucketAsync(bucketName);

                Console.WriteLine("\n[2] Uploading Objects (Create)...");
                await s3Service.UploadObjectAsync(bucketName, objectKey, tempFile);
                await s3Service.UploadObjectAsync(bucketName, objectKey2, tempFile2);

                // 2. Read (List & Download)
                Console.WriteLine("\n[3] Listing Objects Recursively...");
                await s3Service.ListAllObjectsRecursivelyAsync(bucketName);

                Console.WriteLine("\n[4] Downloading Object (Read)...");
                await s3Service.DownloadObjectAsync(bucketName, objectKey, downloadFile);
                Console.WriteLine($"Downloaded content: {await File.ReadAllTextAsync(downloadFile)}");

                // 3. Update (Overwrite)
                Console.WriteLine("\n[5] Updating Object...");
                await File.WriteAllTextAsync(tempFile, "Hello S3! This is the UPDATED content.");
                await s3Service.UpdateObjectAsync(bucketName, objectKey, tempFile);

                Console.WriteLine("\n[6] Downloading Updated Object...");
                await s3Service.DownloadObjectAsync(bucketName, objectKey, downloadFile);
                Console.WriteLine($"Updated content: {await File.ReadAllTextAsync(downloadFile)}");

                // 4. Delete
                Console.WriteLine("\n[7] Deleting Objects...");
                await s3Service.DeleteObjectAsync(bucketName, objectKey);
                await s3Service.DeleteObjectAsync(bucketName, objectKey2);

                Console.WriteLine("\n[8] Listing Objects after delete...");
                await s3Service.ListAllObjectsRecursivelyAsync(bucketName);

                Console.WriteLine("\n[9] Deleting Bucket...");
                await s3Service.DeleteBucketAsync(bucketName);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Error occurred during S3 operations:");
                Console.Error.WriteLine(ex.ToString());
            }
            finally
            {
                // Clean up local temp files
                try
                {
                    if (tempFile != null && File.Exists(tempFile)) File.Delete(tempFile);
                    if (tempFile2 != null && File.Exists(tempFile2)) File.Delete(tempFile2);
                    if (downloadFile != null && File.Exists(downloadFile)) File.Delete(downloadFile);
                }
                catch (IOException ex)
                {
                    Console.Error.WriteLine($"Failed to clean up temp files: {ex.Message}");
                }
            }
        }
    }
}
