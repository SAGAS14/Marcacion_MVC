using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Services.Telegram
{
    public class Resquest
    { 
        public string botToken { get; set; } 
        public string chatId { get; set; }
        public string text { get; set; }
    }
}