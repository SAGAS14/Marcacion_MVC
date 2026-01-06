using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Historico
{
    public class Modal_HorasLaboradas
    {
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; }
        public string Sucursal { get; set; }
        public List<Modal_HorasLab_Lista> HorarioLaborado { get; set; }

    }
}