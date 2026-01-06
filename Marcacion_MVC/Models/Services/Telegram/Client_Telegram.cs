using Marcacion_MVC.Models.ContextBD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Telegram.BotAPI;
using Telegram.BotAPI.GettingUpdates;

namespace Marcacion_MVC.Models.Services.Telegram
{
    public class Client_Telegram
    {
        QuerryBD _db = new QuerryBD();
        public async Task<string> RecibirMensaje()
        {
            string ChatBot = "6627485197:AAGu5v_j4ekDKO9FhWSEcYGR_k7pTRkMOcA";
            /*
                if (result.message !=null)
                { 
                    if (result.message.text == "/miid")
                    {
                        string nombre = result.message.chat.first_name;
                        string IdChat = result.message.chat.id.ToString(); 
                        Send_Telegram send = new Send_Telegram();
                        await send.EnviarMensaje(IdChat, $"Hola {nombre}, Brindale este codigo {IdChat}  a tu encargado para aceptar que te notifiquen por telegram");
                    }
                }
            */ 
            BotClient bot = new BotClient(ChatBot);
            string urlString = $"https://api.telegram.org/bot{ChatBot}/getupdates";
            var actualizaciones = bot.GetUpdates(); 
            foreach (var item in actualizaciones)
            { 
                var message = item.Message;
                if (message != null)
                {
                    if (_db.verificarChatID(message.MessageId.ToString(), message.Chat.Id.ToString(),message.Text))
                    {
                        if (message.Text == "/codigo")
                        {
                            string nombre = message.Chat.FirstName;
                            string IdChat = message.Chat.Id.ToString();
                            string userName = message.Chat.Username;
                            Send_Telegram send = new Send_Telegram();
                            await send.EnviarMensaje(IdChat, $"Hola {nombre}, Brindale este codigo {IdChat}  a tu encargado para aceptar que te notifiquen por telegram");
                        }
                    }
                } 
            }
            return "";
        }
    }
}