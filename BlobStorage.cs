using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureStorage
{
    public static class BlobStorage
    {
        private static string storageConnectionString = "";
        // Replace with your container name
        private static string containerName = "test";

        static void Uoloadfiles() 
        {
            // Replace with the path to the file you want to upload
            string filePath = @"C:\1\CUENTO.pdf";
            // The name the file will have in the blob container
            string blobName = "CUENTO.pdf";

            try
            {
                // Parse the connection string and create a reference to the storage account
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(storageConnectionString);

                // Create the blob client
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                // Get a reference to the container
                CloudBlobContainer container = blobClient.GetContainerReference(containerName);

                // Create the container if it does not exist
                container.CreateIfNotExists();

                // Get a reference to the blob
                CloudBlockBlob blockBlob = container.GetBlockBlobReference(blobName);

                // Upload the file
                blockBlob.UploadFromFile(filePath);

                Console.WriteLine("File uploaded successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error uploading file: " + ex.Message);
            }
        }

        static void Vaciarcontainer()
        {
            try
            {
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(storageConnectionString);
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
                CloudBlobContainer container = blobClient.GetContainerReference(containerName);

                // Eliminar todos los blobs del contenedor
                BlobContinuationToken continuationToken = null;
                do
                {
                    var resultSegment = container.ListBlobsSegmented(null, true, BlobListingDetails.None, null, continuationToken, null, null);
                    foreach (IListBlobItem item in resultSegment.Results)
                    {
                        if (item is CloudBlockBlob blob)
                        {
                            blob.DeleteIfExists();
                            Console.WriteLine($"Blob eliminado: {blob.Name}");
                        }
                        else if (item is CloudPageBlob pageBlob)
                        {
                            pageBlob.DeleteIfExists();
                            Console.WriteLine($"PageBlob eliminado: {pageBlob.Name}");
                        }
                        else if (item is CloudBlobDirectory)
                        {
                            // Los directorios virtuales se eliminan al eliminar los blobs que contienen
                        }
                    }
                    continuationToken = resultSegment.ContinuationToken;
                } while (continuationToken != null);

                Console.WriteLine("Todos los blobs han sido eliminados del contenedor.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error eliminando blobs: " + ex.Message);
            }
        }

    }
}
