using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Personal
{
    public class Modal_Personal
    {
        public int NKey { get; set; }
        public string Empresa { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Cargo { get; set; }
        public string AsistenciaCod { get; set; }
        public string AsistenciaContra { get; set; }
        public string TipoDocumento { get; set; }
        public string NumDocumento { get; set; }
        public string Sucursal { get; set; }
        public string Area { get; set; }
        public string Tipo { get; set; }
        public string Telefono { get; set; }
        public string ChatID { get; set; }
        public string Usuario { get; set; }
        public bool Notificar { get; set; }
        public int MedioDiaDef { get; set; }
        public int DiaLibreDef { get; set; }
        public int ID_VRH { get; set; }
        public bool Activo { get; set; }
        public bool HorasExtras { get; set; }
        public string AreaName { get; set; }
        public string DuiGerente { get; set; }
    }
    public class DatosPersonal
    {
        public string Sucursal { get; set; }
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string CodAsist { get; set; }
        public string Depart { get; set; }
        public int MedioDia { get; set; }
        public int DiaLibre { get; set; } 
    }
}