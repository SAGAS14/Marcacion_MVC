using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Historico
{
    public class LlegadasTarde
    {
        public int MovAsist { get; set; }
        public string SucursalDepartamento { get; set; }
        public string CodAsit { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaMarcacion { get; set; }
        public TimeSpan HoraIniDef { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public TimeSpan HoraFinDef { get; set; }
        public TimeSpan TiempoTarde { get; set; }
        public string Comentario { get; set; }
    }
}