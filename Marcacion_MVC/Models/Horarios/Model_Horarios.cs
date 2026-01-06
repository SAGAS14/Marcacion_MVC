using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Horarios
{
    public class Model_Horarios
    {
        public int nkey { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFinal { get; set; }
        public TimeSpan TiempoDescanso { get; set; }
        public bool RestarTiempoDescanso { get; set; }
        public decimal CantidadHoras { get; set; }
        public string Jornada { get; set; }
        public string Estado { get; set; }
        public string Sucursal { get; set; }
    }
}