using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Razor.Parser.SyntaxTree;

namespace Marcacion_MVC.Models.Historico
{
    public class HorasExtras
    {
        public int nkey { get; set; }
        public string Asist_Cod { get; set; }
        public string SucDep { get; set; }
        public string Nombre { get; set; }
        public string FechaEntreda { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraDefinida { get; set; }
        public TimeSpan HoraFinMarca { get; set; }
        public string Comentario { get; set; } 
        public string NombreArea { get; set; }
        public bool Aplica { get; set; }
        public TimeSpan TotalHorasExtrasDiurnas { get; set; }
        public TimeSpan TotalHorasExtrasNocturnas { get; set; }
        public TimeSpan HorasDiurnas { get; set; }
        public TimeSpan HorasNocturnas { get; set; } 

    }
}