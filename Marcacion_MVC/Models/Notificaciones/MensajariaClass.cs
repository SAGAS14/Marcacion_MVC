using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Notificaciones
{
    public class MensajariaClass
    {
        public string nombre { get; set; }
        public string chatID { get; set; }
        public string sendChatID { get; set; }
        public string Mensaje { get; set; }
        public string fecha { get; set; }
    }

    public class EmpleadosAreas
    {
        public string AreaNombre { get; set; }
        public string AreaID { get; set; }
        public string NombreEmpleado { get; set; }
        public string Notificar { get; set; }
        public string ChatID { get; set; }
    }

    public class AreasMensajeria
    {
        public List<EmpleadosAreas> empleados { get; set; }
        public List<MensajariaClass> MensajeAreas { get; set; }
    }
}