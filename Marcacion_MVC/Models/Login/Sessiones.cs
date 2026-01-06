using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Login
{
    public class Sessiones
    {
        private String session;
        public String getSession(String name)
        {
            this.session = Convert.ToString(HttpContext.Current.Session[name]);
            return session;
        }
        public void setSession(String name, String data)
        {
            HttpContext.Current.Session[name] = data;
        } 
    }
}