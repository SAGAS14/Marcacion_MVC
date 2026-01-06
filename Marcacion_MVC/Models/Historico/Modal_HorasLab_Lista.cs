using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Historico
{
    public class Modal_HorasLab_Lista
    {
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicioDef { get; set; }
        public TimeSpan HoraFinalDef { get; set; }
        public TimeSpan HoraMarcaInicial { get; set; }
        public TimeSpan HoraInicioReceso { get; set; }
        public TimeSpan HoraFinalReceso { get; set; }
        public TimeSpan HoraMarcaFinal { get; set; }
        public TimeSpan TiempoDescanso { get; set; }
        public TimeSpan TiempoLaborado { get; set; }
        public TimeSpan HorasEsperadas { get; set; }
        public TimeSpan DescansoEsperado { get; set; }
        public string Comentario { get; set; }
    }
}