using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models; 
using System; 
namespace AzureStorage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string searchServiceName = "tst-busqueda";
            string apiKey = "";
            string indexName = "search-1779152108821";
            string indexer = "search-1779152108821-indexer";

            SearchServiceClient serviceClient = new SearchServiceClient(
                searchServiceName,
                new SearchCredentials(apiKey)
            );

            try
            {
                // Crear el cliente del índice directamente
                ISearchIndexClient indexClient = new SearchIndexClient(
                    searchServiceName,
                    indexName,
                    new SearchCredentials(apiKey)
                );

                //var indexersResult = serviceClient.Indexers.List();
                //Console.WriteLine("Indexers disponibles:");
                //foreach (var idx in indexersResult.Indexers)
                //{
                //    Console.WriteLine($"- {idx.Name}");
                //}

                // Ejemplo para subir o actualizar documentos en el índice
                serviceClient.Indexers.Run("search-1779152108821-indexer");
                Console.WriteLine($"Indexer '{indexer}' ejecutado correctamente.");

                // Obtener la definición del índice y mostrar los campos filterable
                //var index = serviceClient.Indexes.Get(indexName);
                //Console.WriteLine("Campos filterable en el índice:");
                //foreach (var field in index.Fields)
                //{
                //    if (field.IsFilterable == true)
                //        Console.WriteLine($"- {field.Name}");
                //}

                // Consulta
                string searchText = "pegar";
                //string filter = "title eq 'El niño trató de acertar el hechizo.pdf'";

                var parameters = new SearchParameters
                {
                    //Filter = filter

                };

                var results = indexClient.Documents.Search(searchText, parameters);

                Console.WriteLine("Resultados filtrados:");
                foreach (var result in results.Results)
                {
                    Console.WriteLine(result.Document.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error conectando a Azure Search: " + ex.Message);
            }
        }
    }
}
