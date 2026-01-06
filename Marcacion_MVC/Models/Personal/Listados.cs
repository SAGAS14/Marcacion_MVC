using Marcacion_MVC.Models.Areas;
using Marcacion_MVC.Models.Helpers;
using Marcacion_MVC.Models.Horarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Personal
{
    public class Listados
    {
        public List<Modal_Personal> lstPersonas { get; set; }
        public List<DiaSemana> LstDias { get; set; }
        public List<string> Sucursales { get; set; }
        public List<Modal_Areas> areas { get; set; }
        public List<Document> TipoDocumentos { get; set; }
        public List<Document> ListTipo { get; set; }
    }
    public class Document {
        public string value { get; set; }
        public string text { get; set; }
        public bool select { get; set; }
    } 
}