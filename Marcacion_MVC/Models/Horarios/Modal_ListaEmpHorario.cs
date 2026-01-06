using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Horarios
{
    public class Modal_ListaEmpHorario
    {
        public int nkey { get; set; } 
        public string Nombre { get; set; } 
        public string Cargo { get; set; } 
        public string Codigo_Asist { get; set; }
        public string Puesto { get; set; }
        public string Sucursal { get; set; }
        public int Id_Horario { get; set; }
        public int Id_MedioDia { get; set; }
        public string Fecha { get; set; }
        public int DiaLibre { get; set; }
        public int MedioDia { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFinal { get; set; }

    }
}