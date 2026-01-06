using Marcacion_MVC.Models.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.Horarios
{
    public class DiaSemana
    {
        public int No { get; set; }
        public string Dia { get; set; }
    }
    public class Model_Listas
    {
        public List<Model_Horarios> lstHorarios { get; set; }
        public List<Modal_ListaEmpHorario> lstEmpleSemanal { get; set; }
        public List<DiaSemana> ListDias { get; set; }
        public List<Modal_ListEmpleaDiario> ListEmpleaDiarios { get; set; }
        public List<string> Sucursales { get; set; }
    }
}