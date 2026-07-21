using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;

namespace Zoologico.ApiTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var httpClient = new HttpClient();
            var rutaEspecies = "api/Catalogos/especies";
            httpClient.BaseAddress = new Uri("http://localhost:5051/");

            Console.WriteLine("=== Iniciando Pruebas de Integración LIMS ===");
            
            try
            {
                // 1. GET ALL
                Console.WriteLine("1. Obteniendo todas las especies registradas...");
                var response = httpClient.GetAsync(rutaEspecies).Result;
                var json = response.Content.ReadAsStringAsync().Result;
                var result = JsonConvert.DeserializeObject<Modelos.ApiResult<List<Modelos.Especie>>>(json);
                
                if (result != null && result.Success)
                {
                    Console.WriteLine($"Éxito: Se obtuvieron {result.Data.Count} especies.");
                }
                else
                {
                    Console.WriteLine($"Error al obtener especies: {result?.Message}");
                }

                // 2. POST
                Console.WriteLine("\n2. Creando nueva especie de prueba...");
                var nuevaEspecie = new Modelos.Especie()
                {
                    Id = string.Empty,
                    NombreCientifico = "Prueba integrationis",
                    NombreComun = "Especie de Prueba",
                    Descripcion = "Especie de prueba para integración",
                    GeneroId = "1" // Asume que existe un género con ID 1
                };
                
                var especieJson = JsonConvert.SerializeObject(nuevaEspecie);
                var content = new StringContent(especieJson, Encoding.UTF8, "application/json");
                response = httpClient.PostAsync(rutaEspecies, content).Result;
                json = response.Content.ReadAsStringAsync().Result;
                var especieCreada = JsonConvert.DeserializeObject<Modelos.ApiResult<Modelos.Especie>>(json);

                if (especieCreada != null && especieCreada.Success && especieCreada.Data != null)
                {
                    Console.WriteLine($"Éxito: Especie creada con ID = {especieCreada.Data.Id}");
                    
                    // 3. PUT (Update)
                    Console.WriteLine($"\n3. Actualizando especie con ID = {especieCreada.Data.Id}...");
                    especieCreada.Data.NombreCientifico = "Prueba integrationis var. actualizada";
                    
                    especieJson = JsonConvert.SerializeObject(especieCreada.Data);
                    content = new StringContent(especieJson, Encoding.UTF8, "application/json");
                    response = httpClient.PutAsync($"{rutaEspecies}/{especieCreada.Data.Id}", content).Result;
                    json = response.Content.ReadAsStringAsync().Result;
                    
                    Console.WriteLine($"Respuesta de actualización: {json}");

                    // 4. DELETE
                    Console.WriteLine($"\n4. Eliminando lógicamente especie con ID = {especieCreada.Data.Id}...");
                    response = httpClient.DeleteAsync($"{rutaEspecies}/{especieCreada.Data.Id}").Result;
                    json = response.Content.ReadAsStringAsync().Result;
                    
                    Console.WriteLine($"Respuesta de eliminación lógica: {json}");
                }
                else
                {
                    Console.WriteLine($"Error al crear especie: {especieCreada?.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción durante las pruebas: {ex.Message}");
            }

            Console.WriteLine("\n=== Pruebas completadas. Presione Enter para salir. ===");
            Console.ReadLine();
        }
    }
}