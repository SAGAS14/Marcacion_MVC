using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;

namespace Marcacion_MVC.Models.Sucursales
{
    public class SucursalesCS
    {
        public int NKey { get; set; }
        public string Sucursal { get; set; }
        public string Referencia { get; set; }
        public TimeSpan LunesInicio { get; set; }
        public TimeSpan LunesCierre { get; set; }
        public TimeSpan MartesInicio { get; set; }
        public TimeSpan MartesCierre { get; set; }
        public TimeSpan MiercolesInicio { get; set; }
        public TimeSpan MiercolesCierre { get; set; }
        public TimeSpan JuevesInicio { get; set; }
        public TimeSpan JuevesCierre { get; set; }
        public TimeSpan ViernesInicio { get; set; }
        public TimeSpan ViernesCierre { get; set; }
        public TimeSpan SabadoInicio { get; set; }
        public TimeSpan SabadoCierre { get; set; }
        public TimeSpan DomingoInicio { get; set; }
        public TimeSpan DomingoCierre { get; set; }
        public bool Estado { get; set; }
        public bool HorasNoc { get; set; }
    }
}