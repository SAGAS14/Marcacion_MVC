using ClosedXML.Excel; 
using Marcacion_MVC.Models.Historico;
using Marcacion_MVC.Models.Horarios;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace Marcacion_MVC.Models.Reportes
{
    public class GenerarExcel
    {
        public MemoryStream GetMarcaionDiaria(List<MovMarcacion> ListaMarcacion, out string Mensaje)
        {
            Mensaje = string.Empty;
            try
            {
                var m = new MemoryStream();
                DataTable dt = new DataTable("Marcacion"); 
                dt.Columns.Add("ID");
                dt.Columns.Add("Suc/Dep");
                dt.Columns.Add("CodAsist");
                dt.Columns.Add("Nombre");
                dt.Columns.Add("Fecha");
                dt.Columns.Add("Inicio Jornada");
                dt.Columns.Add("Inicio Receso");
                dt.Columns.Add("Fin Receso");
                dt.Columns.Add("Fin Jornada");
                dt.Columns.Add("Comentario");
                foreach (var item in ListaMarcacion)
                {
                    dt.Rows.Add(item.MovAsistencia, item.SucursalDepartamento,item.CodAsit, item.Nombre+" "+item.Apellido, item.FechaMarcacion.ToShortDateString(), item.HoraInicio.ToString(@"hh\:mm\:ss"),
                        item.HoraInicioComida.ToString(@"hh\:mm\:ss"), item.HoraFinComida.ToString(@"hh\:mm\:ss"), item.HoraFin.ToString(@"hh\:mm\:ss"), item.Comentario);
                }

                #region excel v3
                using (XLWorkbook libro = new XLWorkbook())
                {
                    var Hoja = libro.AddWorksheet(dt);
                    Hoja.ColumnsUsed().AdjustToContents();
                    libro.SaveAs(m);
                    return m;
                }
                #endregion
            }
            catch (Exception ex)
            {
                Mensaje = "Error-" + ex.Message;
                return null;
            }
        }

        internal MemoryStream GetExcelHorasExtras(List<HorasExtras> objMovMarcacion, out string Mensaje)
        {
            Mensaje = string.Empty;
            try
            {
                var m = new MemoryStream();
                DataTable dt = new DataTable("Horas Extras");
                dt.Columns.Add("ID");
                dt.Columns.Add("Suc/Dep");
                dt.Columns.Add("CodAsist");
                dt.Columns.Add("Nombre");
                dt.Columns.Add("Fecha");
                dt.Columns.Add("Hora Inicio");
                dt.Columns.Add("Hora Final");
                dt.Columns.Add("Hora Marcacion");
                dt.Columns.Add("Horas Diurnas");
                dt.Columns.Add("Horas Nocturnas");
                dt.Columns.Add("Comentario");
                foreach (var item in objMovMarcacion)
                {
                    dt.Rows.Add(item.nkey, item.SucDep, item.Asist_Cod, item.Nombre, item.FechaEntreda, item.HoraInicio.ToString(@"hh\:mm\:ss"), item.HoraDefinida.ToString(@"hh\:mm\:ss"),
                    item.HoraFinMarca.ToString(@"hh\:mm\:ss"), item.HorasDiurnas.ToString(@"hh\:mm\:ss"), item.HorasNocturnas.ToString(@"hh\:mm\:ss"), item.Comentario);
                }

                #region excel v3
                using (XLWorkbook libro = new XLWorkbook())
                {
                    var Hoja = libro.AddWorksheet(dt);
                    Hoja.ColumnsUsed().AdjustToContents();
                    libro.SaveAs(m);
                    return m;
                }
                #endregion
            }
            catch (Exception ex)
            {
                Mensaje = "Error-" + ex.Message;
                return null;
            }
        }

        internal MemoryStream GetExcelHorasNocturnas(List<Nocturnas> objMovMarcacion, out string Mensaje)
        {
            Mensaje = string.Empty;
            try
            {
                var m = new MemoryStream();
                DataTable dt = new DataTable("Llegada Nocturnas");
                dt.Columns.Add("ID");
                dt.Columns.Add("Suc/Dep");
                dt.Columns.Add("CodRecursos");
                dt.Columns.Add("CodAsist");
                dt.Columns.Add("Nombre");
                dt.Columns.Add("Fecha");
                dt.Columns.Add("Inicio Jornada");
                dt.Columns.Add("Fin Jornada");
                dt.Columns.Add("Horas Nocturnas");
                dt.Columns.Add("Comentario");
                foreach (var item in objMovMarcacion)
                {
                    dt.Rows.Add(item.NKey, item.NombreDepartamento, item.ID_VRH,item.EmpleadoId, item.Nombre , item.EntraFecha.ToShortDateString(), item.EntraHoraSugerida.ToString(@"hh\:mm\:ss"),
                        item.SalidaHora.ToString(@"hh\:mm\:ss"), item.Nocturnidad.ToString(@"hh\:mm\:ss"), item.Comentario);
                }

                #region excel v3
                using (XLWorkbook libro = new XLWorkbook())
                {
                    var Hoja = libro.AddWorksheet(dt);
                    Hoja.ColumnsUsed().AdjustToContents();
                    libro.SaveAs(m);
                    return m;
                }
                #endregion
            }
            catch (Exception ex)
            {
                Mensaje = "Error-" + ex.Message;
                return null;
            }
        }

        internal MemoryStream GetExcelMarcacionTardia(List<LlegadasTarde> objMovMarcacion, out string Mensaje)
        {
            Mensaje = string.Empty;
            try
            {
                var m = new MemoryStream();
                DataTable dt = new DataTable("Llegada Tarde");
                dt.Columns.Add("ID");
                dt.Columns.Add("Suc/Dep");
                dt.Columns.Add("CodAsist");
                dt.Columns.Add("Nombre");
                dt.Columns.Add("Fecha");
                dt.Columns.Add("Inicio Jornada def");
                dt.Columns.Add("Hora marcacion");
                dt.Columns.Add("Tiempo Tarde"); 
                dt.Columns.Add("Comentario");
                foreach (var item in objMovMarcacion)
                {
                    dt.Rows.Add(item.MovAsist, item.SucursalDepartamento, item.CodAsit, item.Nombre + " " + item.Apellido, item.FechaMarcacion.ToShortDateString(), item.HoraIniDef.ToString(@"hh\:mm\:ss"),
                        item.HoraInicio.ToString(@"hh\:mm\:ss"), item.TiempoTarde.ToString(@"hh\:mm\:ss"), item.Comentario);
                }

                #region excel v3
                using (XLWorkbook libro = new XLWorkbook())
                {
                    var Hoja = libro.AddWorksheet(dt);
                    Hoja.ColumnsUsed().AdjustToContents();
                    libro.SaveAs(m);
                    return m;
                }
                #endregion
            }
            catch (Exception ex)
            {
                Mensaje = "Error-" + ex.Message;
                return null;
            }

        }
        internal MemoryStream GetExcelHorasLaboradas(List<Modal_HorasLaboradas> objMovMarcacion, out string Mensaje)
        {
            Mensaje = string.Empty;
            try
            {
                var m = new MemoryStream();
                DataTable dt = new DataTable("Horas Laboradas");
                dt.Columns.Add("Sucursal");
                dt.Columns.Add("Empleado");
                dt.Columns.Add("Fecha");
                dt.Columns.Add("Horario Definido");
                dt.Columns.Add("Horario Marcacion");
                dt.Columns.Add("Horas Esperadas");
                dt.Columns.Add("Hora Laboradas");
                dt.Columns.Add("Tiempo Descanso"); 
                foreach (var item in objMovMarcacion.OrderBy(x=>x.Sucursal))
                {
                    foreach (var Dias in item.HorarioLaborado.OrderBy(x=> x.Fecha))
                    {
                        dt.Rows.Add(item.Sucursal, item.Nombre,Dias.Fecha.ToShortDateString(),Dias.HoraInicioDef.ToString(@"hh\:mm\:ss")+"-"+ Dias.HoraFinalDef.ToString(@"hh\:mm\:ss"),
                            Dias.HoraMarcaInicial.ToString(@"hh\:mm\:ss")+"-"+ Dias.HoraMarcaFinal.ToString(@"hh\:mm\:ss"),
                            Dias.HorasEsperadas.ToString(@"hh\:mm\:ss"), Dias.TiempoLaborado.ToString(@"hh\:mm\:ss"),Dias.TiempoDescanso);
                    }
                }

                #region excel v3
                using (XLWorkbook libro = new XLWorkbook())
                {
                    var Hoja = libro.AddWorksheet(dt);
                    Hoja.ColumnsUsed().AdjustToContents();
                    libro.SaveAs(m);
                    return m;
                }
                #endregion
            }
            catch (Exception ex)
            {
                Mensaje = "Error-" + ex.Message;
                return null;
            }

        }

        internal MemoryStream GetReportSemanal(List<Modal_ListEmpleaDiario> modelo, out string mensaje)
        {
            mensaje = string.Empty;
            try
            {
                string[] Dias = new string[7];
                int dia = 0;
                var m = new MemoryStream();
                DataTable dt = new DataTable("Horario Asignado");
                dt.Columns.Add("Nombre");
                dt.Columns.Add("Lunes");
                dt.Columns.Add("Martes");
                dt.Columns.Add("Miercoles");
                dt.Columns.Add("Jueves");
                dt.Columns.Add("Viernes");
                dt.Columns.Add("Sabado");
                dt.Columns.Add("Domingo");

                foreach (var item in modelo)
                {
                    dia = 0;
                    foreach (var itemDias in item.horarioAsignados)
                    {
                        // Mensajes de depuración para ver los valores de las propiedades

                        if (itemDias.DiaLibro > 0 || itemDias.Id_Horario == 0)
                            Dias[dia] = "Dia Libre";
                        else
                        {
                            // Convertir TimeSpan a DateTime para formatear con AM/PM
                            DateTime inicio = DateTime.Today.Add(itemDias.HoraInicio);
                            DateTime final = DateTime.Today.Add(itemDias.HoraFinal);
                            Dias[dia] = $"{inicio.ToString("hh\\:mm tt")}\r\n{final.ToString("hh\\:mm tt")}";

                        }

                        dia++;
                    }
                    dt.Rows.Add(item.Nombre, Dias[0], Dias[1], Dias[2], Dias[3], Dias[4], Dias[5], Dias[6]);
                }
                 
                #region excel v3
                using (XLWorkbook libro = new XLWorkbook())
                {
                    var Hoja = libro.AddWorksheet(dt);
                    foreach (var row in Hoja.RowsUsed())
                    {
                        foreach (var cell in row.CellsUsed())
                        {
                            cell.Style.Alignment.WrapText = true;
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;  // Centrar horizontalmente
                            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                    }
                    Hoja.ColumnsUsed().AdjustToContents();
                    
                    libro.SaveAs(m);
                    return m;
                }
                #endregion
            }
            catch (Exception ex)
            {
                mensaje = "Error-" + ex.Message;
                return null;
            }
        }
    }
}