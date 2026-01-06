using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Marcacion_MVC.Models.Services.Telegram
{
    public class Send_Telegram
    {
        public async Task EnviarMensaje(string FromNumber,string Mensaje)
        { 
            // Token de tu bot de Telegram y chat_id del canal o grupo al que deseas enviar el mensaje.
            string botToken = "6627485197:AAGu5v_j4ekDKO9FhWSEcYGR_k7pTRkMOcA";  
            // Crear una instancia de HttpClient (se recomienda reutilizarla en toda la aplicación).
            using (HttpClient httpClient = new HttpClient())
            {
                try
                {
                    // URL de la API de Telegram para enviar mensajes.
                    //string apiUrl = $"https://api.telegram.org/bot{botToken}/sendMessage";
                    string apiUrl = "https://externo.farmacialabuena.com/API_Telegram/api/SendMessage";
                    // Crear un objeto TelegramMessage con el contenido del mensaje.
                    var message = new Resquest
                    {
                        botToken = botToken,
                        chatId = FromNumber,
                        text = Mensaje
                    }; 
                    // Serializar el mensaje a JSON.
                    string jsonMessage = JsonConvert.SerializeObject(message);
                    // Crear un contenido HTTP para la solicitud POST. 
                    var content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
                    // Enviar la solicitud POST a la API de Telegram.
                    HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                    // Verificar si la solicitud fue exitosa (código de estado 200).
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Mensaje enviado con éxito.");
                    }
                    else
                    {
                        Console.WriteLine($"La solicitud no fue exitosa. Código de estado: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Se produjo un error: {ex.Message}");
                }
            }

        }
    }
}