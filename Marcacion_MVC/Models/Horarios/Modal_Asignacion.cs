using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Horarios
{
    public class Modal_Asignacion
    {
        public string Semana { get; set; }
        public string Sucursal { get; set; }
        public int ID { get; set; }
        public string Nombre { get; set; }
        public int Horario { get; set; }
        public int CuatroHoras { get; set; }
        public int IdCuatroHora { get; set; }
        public int DiaLibre { get; set; } 

    } 

    public class Modal_AsignacionDiario
    {
        public int ID { get; set; }
        public string Semana { get; set; }
        public string Sucursal { get; set; }
        public string Nombre { get; set; }
        public List<Horario> Horarios { get; set; }
    }

    public class Horario
    {
        public DateTime Fecha { get; set; }
        public string IdHorario { get; set; }
    }
}