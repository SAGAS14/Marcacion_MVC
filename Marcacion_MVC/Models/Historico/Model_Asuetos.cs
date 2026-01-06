using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Historico
{
	public class Model_Asuetos
	{
        public int Year { get; set; }
        public int Month { get; set; } // De 1 a 12
        public List<int> Days { get; set; }
        public List<string> Sucursales { get; set; } 
    } 
    public class Model_RptAsueto
    {
        public string Sucursal { get; set; }
        public string AsistCode { get; set; }
        public string Nombre { get; set; }
        public string Semana { get; set; }
        public string Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int CantHoras { get; set; }
        public int HorasComida { get; set; }
        public int ID_VRH { get; set; }
    }
}