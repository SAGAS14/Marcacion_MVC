using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Historico
{
    public class Nocturnas
    {
        //Propiedades
        public string EmpleadoId { get; set; } 
        public string Nombre { get; set; }
        public DateTime EntraFecha { get; set; }
        public TimeSpan SalidaHora { get; set; }
        public string Comentario { get; set; }
        public int NKey { get; set; }
        public TimeSpan EntraHoraSugerida { get; set; }
        public TimeSpan Nocturnidad { get; set; }
        public double CantidadHoras { get; set; }
        public bool Aplica { get; set; }
        public string DepartamentoId { get; set; }
        public string NombreDepartamento { get; set; }
        public int ID_VRH { get; set; }
    }
}