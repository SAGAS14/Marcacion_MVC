using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Historico
{
    public class MovMarcacion
    {
        // Propiedades
        public int MovAsistencia { get; set; }
        public string SucursalDepartamento { get; set; }
        public string CodAsit { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaMarcacion { get; set; } 
        public TimeSpan HoraInicioDefecto { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraInicioComida { get; set; }
        public TimeSpan HoraFinComida { get; set; }
        public TimeSpan HoraFin { get; set; }
        public TimeSpan HoraFinDefecto { get; set; }
        public DateTime FechaInicio { get; set; } 
        public DateTime FechaFin { get; set; } 
        public string Comentario { get; set; }
    }
}