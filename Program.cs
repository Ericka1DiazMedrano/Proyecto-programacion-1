using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProyectoFinalAgente
{
    class Program
    {
        // Instancia del cliente HTTP
        static HttpClient cliente = new HttpClient();

        static async Task Main(string[] args)
        {
            Console.WriteLine("=================================");
            Console.WriteLine(" PROYECTO FINAL - PROGRAMACION I ");
            Console.WriteLine("=================================\n");

            // Configuración
            string urlGroq = "https://api.groq.com/openai/v1/chat/completions";
            string modeloGroq = "llama-3.1-8b-instant";
            string rol = "Eres un consultor experto en programacion. Responde de forma clara y tecnica.";

            // Leer clave de entorno
            string apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");

            if (string.IsNullOrEmpty(apiKey))
            {
                Console.WriteLine("ERROR: La variable 'GROQ_API_KEY' no esta configurada.");
                return;
            }

            cliente.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);

            // Lista para guardar toda la conversacion (La memoria del agente)
            List<object> historialMensajes = new List<object>();
            historialMensajes.Add(new { role = "system", content = rol });

            Console.WriteLine("Escribe 'salir' para terminar.\n");

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("Tú: ");
                Console.ResetColor();

                string entrada = Console.ReadLine();

                if (string.IsNullOrEmpty(entrada)) continue;
                if (entrada.ToLower() == "salir") break;

                // 1. Guardamos lo que el usuario dijo en la memoria
                historialMensajes.Add(new { role = "user", content = entrada });

                Console.WriteLine("Consultor pensando...");

                // 2. Enviamos toda la memoria (historialMensajes) a la API
                var cuerpoPeticion = new
                {
                    model = modeloGroq,
                    messages = historialMensajes,
                    temperature = 0.5
                };

                string jsonString = JsonSerializer.Serialize(cuerpoPeticion);
                var contenido = new StringContent(jsonString, Encoding.UTF8, "application/json");

                try
                {
                    var respuesta = await cliente.PostAsync(urlGroq, contenido);
                    string respuestaTexto = await respuesta.Content.ReadAsStringAsync();

                    if (respuesta.IsSuccessStatusCode)
                    {
                        using JsonDocument doc = JsonDocument.Parse(respuestaTexto);
                        string textoAgente = doc.RootElement
                            .GetProperty("choices")[0]
                            .GetProperty("message")
                            .GetProperty("content")
                            .GetString();

                        // 3. Guardamos la respuesta del agente en la memoria para que no olvide
                        historialMensajes.Add(new { role = "assistant", content = textoAgente });

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("\nConsultor: " + textoAgente + "\n");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine("Error de API: " + respuesta.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}