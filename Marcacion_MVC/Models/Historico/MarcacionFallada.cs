using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Historico
{
    public class MarcacionFallada
    {
        public int nkey { get; set; }
        public string Sucursal { get; set; }
        public int EmpleadoId { get; set; }
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicial { get; set; }
        public TimeSpan HoraFinal { get; set; }
        public string Comentario { get; set; }
    }
}