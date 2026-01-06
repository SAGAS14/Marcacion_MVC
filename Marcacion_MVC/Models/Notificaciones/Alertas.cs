using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Razor.Parser.SyntaxTree;

namespace Marcacion_MVC.Models.Notificaciones
{
    public class Alertas
    {
        public int CantNoti { get; set; }
        public int ID { get; set; }
        public string Mensaje { get; set; }
        public string DepartName { get; set; }
        public string CodeDep { get; set; }
        public string Nombre { get; set; }
        public string fechaMarcacion { get; set; }
        public string HoraInicio { get; set; }
        public string HoraFinal { get; set; }
        public string HoraIniComida { get; set; }
        public string HoraFinComida { get; set; }
        public string HoraIniDef { get; set; }
        public string HoraFinDef { get; set; }
    }
}