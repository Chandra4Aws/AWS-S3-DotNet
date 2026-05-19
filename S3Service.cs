using System;
using System.IO;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.Runtime;

namespace s3_crud_client
{
    public class S3Service : IDisposable
    {
        private readonly IAmazonS3 _s3Client;

        public S3Service(S3Config config)
        {
            var credentials = new BasicAWSCredentials(config.AccessKey, config.SecretKey);
            
            var s3Config = new AmazonS3Config
            {
                ServiceURL = config.EndpointUrl,
                ForcePathStyle = true, // Force path style access which is often required for custom endpoints like MinIO
                UseHttp = config.EndpointUrl.StartsWith("http://"),
                AuthenticationRegion = !string.IsNullOrEmpty(config.Region) ? config.Region : "us-east-1"
            };

            _s3Client = new AmazonS3Client(credentials, s3Config);
        }

        /// <summary>
        /// Create a new S3 bucket
        /// </summary>
        public async Task CreateBucketAsync(string bucketName)
        {
            var putBucketRequest = new PutBucketRequest
            {
                BucketName = bucketName,
                UseClientRegion = true
            };

            await _s3Client.PutBucketAsync(putBucketRequest);
            Console.WriteLine($"Bucket created: {bucketName}");
        }

        /// <summary>
        /// Upload an object (file) to an S3 bucket
        /// </summary>
        public async Task UploadObjectAsync(string bucketName, string key, string filePath)
        {
            var putObjectRequest = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                FilePath = filePath
            };

            await _s3Client.PutObjectAsync(putObjectRequest);
            Console.WriteLine($"Object uploaded successfully. Key: {key}");
        }

        /// <summary>
        /// Read (Download) an object from an S3 bucket
        /// </summary>
        public async Task DownloadObjectAsync(string bucketName, string key, string destinationPath)
        {
            var getObjectRequest = new GetObjectRequest
            {
                BucketName = bucketName,
                Key = key
            };

            using var response = await _s3Client.GetObjectAsync(getObjectRequest);
            await response.WriteResponseStreamToFileAsync(destinationPath, false, System.Threading.CancellationToken.None);
            Console.WriteLine($"Object downloaded successfully to: {destinationPath}");
        }

        /// <summary>
        /// Delete an object from an S3 bucket
        /// </summary>
        public async Task DeleteObjectAsync(string bucketName, string key)
        {
            var deleteObjectRequest = new DeleteObjectRequest
            {
                BucketName = bucketName,
                Key = key
            };

            await _s3Client.DeleteObjectAsync(deleteObjectRequest);
            Console.WriteLine($"Object deleted: {key}");
        }

        /// <summary>
        /// Delete an S3 bucket (Must be empty)
        /// </summary>
        public async Task DeleteBucketAsync(string bucketName)
        {
            var deleteBucketRequest = new DeleteBucketRequest
            {
                BucketName = bucketName
            };

            await _s3Client.DeleteBucketAsync(deleteBucketRequest);
            Console.WriteLine($"Bucket deleted: {bucketName}");
        }

        /// <summary>
        /// List all items recursively in a bucket using paginator
        /// </summary>
        public async Task ListAllObjectsRecursivelyAsync(string bucketName)
        {
            Console.WriteLine($"--- Listing all objects in bucket: {bucketName} ---");

            var request = new ListObjectsV2Request
            {
                BucketName = bucketName
            };

            int count = 0;
            ListObjectsV2Response response;

            do
            {
                response = await _s3Client.ListObjectsV2Async(request);

                foreach (var s3Object in response.S3Objects)
                {
                    Console.WriteLine($"Key: {s3Object.Key}, Size: {s3Object.Size}, Last Modified: {s3Object.LastModified}");
                    count++;
                }

                request.ContinuationToken = response.NextContinuationToken;
            } while (response.IsTruncated == true);

            Console.WriteLine($"Total objects found: {count}");
            Console.WriteLine("------------------------------------------------------");
        }

        /// <summary>
        /// Update an object (S3 objects are immutable, so update is just an overwrite upload)
        /// </summary>
        public async Task UpdateObjectAsync(string bucketName, string key, string filePath)
        {
            Console.WriteLine("Updating (overwriting) object...");
            await UploadObjectAsync(bucketName, key, filePath);
        }

        public void Dispose()
        {
            _s3Client?.Dispose();
        }
    }
}
