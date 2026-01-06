using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Horarios
{
    public class Modal_ListEmpleaDiario
    {
        public int nkey { get; set; }
        public string Nombre { get; set; }
        public string Asiste_Code { get; set; }
        public string Puesto { get; set; }
        public string Sucursal { get; set; } 
        public bool Notificar { get; set; } 
        public string ChatID { get; set; }  
        public List<horarioAsignado> horarioAsignados { get; set; }
    }
    public class horarioAsignado
    {
        public DateTime Fecha { get; set; }
        public int Id_Horario { get; set; }
        public int DiaLibro { get; set; }
        public int MedioDia { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFinal { get; set; }
        public TimeSpan TiempoDescanso { get; set; }
        public bool RestarDescanso { get; set; }
        public bool Notificado { get; set; }
    }
}