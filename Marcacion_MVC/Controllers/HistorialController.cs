using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Marcacion_MVC.Models.ContextBD;
using Marcacion_MVC.Models.Historico;
using Marcacion_MVC.Models.Login;
using Marcacion_MVC.Models.Reportes;
using Marcacion_MVC.Models.Sucursales;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Marcacion_MVC.Controllers
{
    public class HistorialController : Controller
    {
        Sessiones _sessiones = new Sessiones();
        QuerryBD db = new QuerryBD();
        // GET: Historial
        public ActionResult Index()
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                if (Session["Mensaje"] != null)
                {
                    ViewBag.Mensaje = Session["Mensaje"].ToString();
                    Session["Mensaje"] = null;
                }
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.Mostrar = "show active";
                ViewBag.activoDiario = "active";
                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 0);
                Session["Dept"] = dept;
                ViewBag.SucDep = dept;
                ViewBag.fechaIni = DateTime.Now.ToString("yyyy-MM-dd");
                ViewBag.fechaFin = DateTime.Now.ToString("yyyy-MM-dd");

            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
            }
            return View();
        }
        [HttpPost]
        public ActionResult Index(string Sucursal, string FechaIni, string FechaFin, string CodAsist)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                string usuario = _sessiones.getSession("Usuario");
                ViewBag.activoDiario = "active";
                ViewBag.Mostrar = "show active";
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.Sucursal = Sucursal;
                var dept = db.LstarDepSuc(usuario, 0);
                ViewBag.SucDep = dept;
                ViewBag.CodAsist = CodAsist;

                ViewBag.fechaIni = Convert.ToDateTime(FechaIni).ToString("yyyy-MM-dd");
                ViewBag.fechaFin = Convert.ToDateTime(FechaFin).ToString("yyyy-MM-dd");

                var objMovMarcacion = db.ListMovMarcaciones(Sucursal, FechaIni, FechaFin, CodAsist);

                return View(objMovMarcacion);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
                return View();
            }

        }
        public ActionResult GenerarInforme(string Sucursal, string FechaIni, string FechaFin, string CodAsist, string tipo)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");

            MemoryStream file = new MemoryStream();
            string NombreArchivo = string.Empty;
            if (tipo == "1")//Marcacion diaria
            {
                NombreArchivo = "MarcacionDiaria-" + Sucursal + "-" + FechaIni + "-" + FechaFin + "-" + CodAsist;
                var objMovMarcacion = db.ListMovMarcaciones(Sucursal, FechaIni, FechaFin, CodAsist);
                GenerarExcel generarExcel = new GenerarExcel();
                file = generarExcel.GetMarcaionDiaria(objMovMarcacion, out string Mensaje);
                if (Mensaje != "")
                {
                    return RedirectToAction("Index", "Historial");
                }
            }
            else if (tipo == "2") //Llegada tardia
            {
                NombreArchivo = "LlegadaTardia-" + Sucursal + "-" + FechaIni + "-" + FechaFin + "-" + CodAsist;
                var objMovMarcacion = db.ListMovMarcacionesTardia(Sucursal, FechaIni, FechaFin, CodAsist);
                GenerarExcel generarExcel = new GenerarExcel();
                file = generarExcel.GetExcelMarcacionTardia(objMovMarcacion, out string Mensaje);
                if (Mensaje != "")
                {
                    Session["Mensaje"] = Mensaje;
                    return RedirectToAction("LlegadaTarde", "Historial");
                    //return null;
                }
            }
            else if (tipo == "3") //Horas Nocturnas
            {
                NombreArchivo = "HorasNocturnas-" + Sucursal + "-" + FechaIni + "-" + FechaFin + "-" + CodAsist;
                var objMovMarcacion = db.ListMovMarcacionesNocturnas(Sucursal, FechaIni, FechaFin, CodAsist);
                GenerarExcel generarExcel = new GenerarExcel();
                file = generarExcel.GetExcelHorasNocturnas(objMovMarcacion, out string Mensaje);
                if (Mensaje != "")
                {
                    Session["Mensaje"] = Mensaje;
                    return RedirectToAction("HorasNocturnas", "Historial");
                    //return null;
                }
            }
            else if (tipo == "4") //Horas extras
            {
                NombreArchivo = "HorasExtras-" + Sucursal + "-" + FechaIni + "-" + FechaFin + "-" + CodAsist;
                var objMovMarcacion = db.ListHorasExtras(Sucursal, FechaIni, FechaFin, CodAsist);
                GenerarExcel generarExcel = new GenerarExcel();
                file = generarExcel.GetExcelHorasExtras(objMovMarcacion, out string Mensaje);
                if (Mensaje != "")
                {
                    Session["Mensaje"] = Mensaje;
                    return RedirectToAction("HorasExtras", "Historial");
                    //return null;
                }
            }


            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.ContentType = "application/vnd.openxmlformats-officedocument.speadsheetml.shee";
            Response.AddHeader("content-disposition", "attachment;filename=" + NombreArchivo + ".xlsx");
            Response.BinaryWrite(file.ToArray());
            Response.Flush();
            Response.End();
            return File(file, "application/pdf", Sucursal + "-" + FechaIni + "-" + FechaFin + "-" + CodAsist);
        }
        public ActionResult LlegadaTarde()
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                if (Session["Mensaje"] != null)
                {
                    ViewBag.Mensaje = Session["Mensaje"].ToString();
                    Session["Mensaje"] = null;
                }
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.Mostrar = "show active";
                ViewBag.LLegadaTarde = "active";
                ViewBag.fechaIni = DateTime.Now.ToString("yyyy-MM-dd");
                ViewBag.fechaFin = DateTime.Now.ToString("yyyy-MM-dd");

                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 0);
                Session["Dept"] = dept;
                ViewBag.SucDep = dept;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
            }
            return View();
        }
        [HttpPost]
        public ActionResult LlegadaTarde(string Sucursal, string FechaIni, string FechaFin, string CodAsist)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.LLegadaTarde = "active";
                ViewBag.Mostrar = "show active";
                ViewBag.Sucursal = Sucursal;
                ViewBag.CodAsist = CodAsist;
                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 0);
                ViewBag.SucDep = dept;
                ViewBag.fechaIni = Convert.ToDateTime(FechaIni).ToString("yyyy-MM-dd");
                ViewBag.fechaFin = Convert.ToDateTime(FechaFin).ToString("yyyy-MM-dd");
                var objMovMarcacion = db.ListMovMarcacionesTardia(Sucursal, FechaIni, FechaFin, CodAsist);

                return View(objMovMarcacion);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
            }
            return View();
        }
        public ActionResult HorasExtras()
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.Mostrar = "show active";
                ViewBag.HorasExtras = "active";

                ViewBag.fechaIni = DateTime.Now.ToString("yyyy-MM-dd");
                ViewBag.fechaFin = DateTime.Now.ToString("yyyy-MM-dd");

                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 0);
                ViewBag.SucDep = dept;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
            }
            return View();
        }
        [HttpPost]
        public ActionResult HorasExtras(string Sucursal, string FechaIni, string FechaFin, string CodAsist, string TipoReport)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.HorasExtras = "active";
                ViewBag.Mostrar = "show active";
                ViewBag.Sucursal = Sucursal;
                ViewBag.CodAsist = CodAsist;
                ViewBag.TipoReport = TipoReport;
                ViewBag.fechaIni = Convert.ToDateTime(FechaIni).ToString("yyyy-MM-dd");
                ViewBag.fechaFin = Convert.ToDateTime(FechaFin).ToString("yyyy-MM-dd");
                var objMovMarcacion = db.ListHorasExtras(Sucursal, FechaIni, FechaFin, CodAsist);

                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 0);
                ViewBag.SucDep = dept;
                return View(objMovMarcacion);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
                return View();
            }
        }
        public ActionResult HorasNocturnas()
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.Mostrar = "show active";
                ViewBag.Nocturnas = "active";

                ViewBag.fechaIni = DateTime.Now.ToString("yyyy-MM-dd");
                ViewBag.fechaFin = DateTime.Now.ToString("yyyy-MM-dd");

                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 0);
                ViewBag.SucDep = dept;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
            }
            return View();
        }
        [HttpPost]
        public ActionResult HorasNocturnas(string Sucursal, string FechaIni, string FechaFin, string CodAsist, string TipoReport)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.Nocturnas = "active";
                ViewBag.Mostrar = "show active";
                ViewBag.Sucursal = Sucursal;
                ViewBag.CodAsist = CodAsist;
                ViewBag.TipoReport = TipoReport;
                ViewBag.fechaIni = Convert.ToDateTime(FechaIni).ToString("yyyy-MM-dd");
                ViewBag.fechaFin = Convert.ToDateTime(FechaFin).ToString("yyyy-MM-dd");
                var objMovMarcacion = db.ListMovMarcacionesNocturnas(Sucursal, FechaIni, FechaFin, CodAsist);

                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 0);
                ViewBag.SucDep = dept;
                return View(objMovMarcacion);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
                return View();
            }
        }
        public JsonResult CambiarAplicaNoctu(string ID, string Aplica)
        {
            string Mensaje = string.Empty;
            try
            {
                Mensaje = db.CambiarAplicaNoctu(ID, Aplica);
            }
            catch (Exception ex)
            {
                Mensaje = "Error- " + ex.Message;
            }

            return Json(Mensaje, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CambiarAplicaExtra(string ID, string Aplica)
        {
            string Mensaje = string.Empty;
            try
            {
                Mensaje = db.CambiarAplicaExtra(ID, Aplica);
            }
            catch (Exception ex)
            {
                Mensaje = "Error- " + ex.Message;
            }

            return Json(Mensaje, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Quitar(string ID, string Tipo, string Hora, string Razon)
        {
            string Mensaje = string.Empty;
            try
            {
                string usuario = _sessiones.getSession("Usuario");
                if (db.ActualizarHoraMarcada(ID, Tipo, Hora, usuario, Razon))
                    Mensaje = Hora;
                else
                    Mensaje = "Error- No se encontro registro que modificar";
            }
            catch (Exception ex)
            {
                Mensaje = "Error- " + ex.Message;
            }

            return Json(Mensaje, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Comentario(MovMarcacion movMarca)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 0);
                ViewBag.SucDep = dept;
                ViewBag.activoDiario = "active";
                ViewBag.Mostrar = "show active";
                ViewBag.Sucursal = movMarca.SucursalDepartamento;
                ViewBag.fechaIni = Convert.ToDateTime(movMarca.FechaMarcacion).ToString("yyyy-MM-dd");
                ViewBag.fechaFin = Convert.ToDateTime(movMarca.FechaMarcacion).ToString("yyyy-MM-dd");
                var ComentarioResult = db.AgregarComentario(movMarca.MovAsistencia, movMarca.Comentario, usuario, "1");
                var objMovMarcacion = db.ListMovMarcaciones(movMarca.SucursalDepartamento, movMarca.FechaMarcacion.ToString("yyyy-MM-dd"), movMarca.FechaMarcacion.ToString("yyyy-MM-dd"), "");
                return View("Index", objMovMarcacion);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
                return View("Index");
            }

        }

        [HttpGet]
        public ActionResult HorasLaboradas()
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 1);
                ViewBag.SucDep = dept;

                ViewBag.Laboradas = "active";
                ViewBag.Mostrar = "show active";

                ViewBag.fechaIni = DateTime.Now.ToString("yyyy-MM-dd");
                ViewBag.fechaFin = DateTime.Now.ToString("yyyy-MM-dd");

                return View("HorasLaboradas");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
                return View("Index");
            }

        }
        [HttpPost]
        public ActionResult HorasLaboradas(string Sucursal, string FechaIni, string FechaFin, string CodAsist)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                string usuario = _sessiones.getSession("Usuario");
                var Model = db.ListarHorasLaboradas(Sucursal, FechaIni, FechaFin, CodAsist);
                var dept = db.LstarDepSuc(usuario, 1);
                ViewBag.SucDep = dept;

                ViewBag.Laboradas = "active";
                ViewBag.Mostrar = "show active";

                ViewBag.Sucursal = Sucursal;
                ViewBag.CodAsist = CodAsist;
                ViewBag.fechaIni = Convert.ToDateTime(FechaIni).ToString("yyyy-MM-dd");
                ViewBag.fechaFin = Convert.ToDateTime(FechaFin).ToString("yyyy-MM-dd");
                return View("HorasLaboradas", Model);
            }
            catch (Exception ex)
            {
                ViewBag.Laboradas = "active";
                ViewBag.Mostrar = "show active";
                ViewBag.Mensaje = "Error- " + ex.Message;
                return View("HorasLaboradas");
            }
        }
        [HttpPost]
        public ActionResult ReportHorasLaboradas(string Modelo)
        {
            if (Modelo != "")
            {
                var modelo = JsonConvert.DeserializeObject<List<Modal_HorasLaboradas>>(Modelo);


                MemoryStream file = new MemoryStream();
                string NombreArchivo = string.Empty;
                try
                {
                    NombreArchivo = "HorasLaboradas" + DateTime.Now.ToString("dd/MM/yyyy");
                    GenerarExcel generarExcel = new GenerarExcel();
                    file = generarExcel.GetExcelHorasLaboradas(modelo, out string Mensaje);
                    if (Mensaje != "")
                    {
                        Session["Mensaje"] = Mensaje;
                        return RedirectToAction("HorasLaboradas", "Historial");
                        //return null;
                    }
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.speadsheetml.shee";
                    Response.AddHeader("content-disposition", "attachment;filename=" + NombreArchivo + ".xlsx");
                    Response.BinaryWrite(file.ToArray());
                    Response.Flush();
                    Response.End();
                    return File(file, "application/pdf", NombreArchivo);
                }
                catch (Exception ex)
                {
                    ViewBag.Mensaje = "Error- " + ex.Message;
                    return View("HorasLaboradas");
                }
            }
            else
            {
                ViewBag.Mensaje = "Error- No hay informacion que exportar";
                return View("HorasLaboradas");

            }
        }

        public ActionResult NoMarcacion()
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                if (Session["Mensaje"] != null)
                {
                    ViewBag.Mensaje = Session["Mensaje"].ToString();
                    Session["Mensaje"] = null;
                }
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.Mostrar = "show active";
                ViewBag.NoLaboradas = "active";
                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 0);
                Session["Dept"] = dept;
                ViewBag.SucDep = dept;
                ViewBag.fechaIni = DateTime.Now.ToString("yyyy-MM-dd");
                ViewBag.fechaFin = DateTime.Now.ToString("yyyy-MM-dd");

            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
            }
            return View();
        }
        [HttpPost]
        public ActionResult NoMarcacion(string Sucursal, string FechaIni, string FechaFin, string CodAsist)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                string usuario = _sessiones.getSession("Usuario");
                ViewBag.Mostrar = "active";
                ViewBag.NoLaboradas = "show active";
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.Sucursal = Sucursal;
                var dept = db.LstarDepSuc(usuario, 0);
                ViewBag.SucDep = dept;
                ViewBag.CodAsist = CodAsist;

                ViewBag.fechaIni = Convert.ToDateTime(FechaIni).ToString("yyyy-MM-dd");
                ViewBag.fechaFin = Convert.ToDateTime(FechaFin).ToString("yyyy-MM-dd");

                var objMovMarcacion = db.ListMovNoMarcado(Sucursal, FechaIni, FechaFin, CodAsist);

                return View(objMovMarcacion);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
                return View();
            }

        }
        [HttpPost]
        public ActionResult ComentarioFallado(MarcacionFallada movMarca)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                string usuario = _sessiones.getSession("Usuario");
                var dept = db.LstarDepSuc(usuario, 0);
                ViewBag.SucDep = dept;
                ViewBag.activoDiario = "active";
                ViewBag.Mostrar = "show active";
                ViewBag.Sucursal = movMarca.Sucursal;
                ViewBag.fechaIni = Convert.ToDateTime(movMarca.Fecha).ToString("yyyy-MM-dd");
                ViewBag.fechaFin = Convert.ToDateTime(movMarca.Fecha).ToString("yyyy-MM-dd");
                var ComentarioResult = db.AgregarComentario(movMarca.nkey, movMarca.Comentario, usuario, "2");
                var objMovMarcacion = db.ListMovNoMarcado(movMarca.Sucursal, movMarca.Fecha.ToString("yyyy-MM-dd"), movMarca.Fecha.ToString("yyyy-MM-dd"), "");
                return View("NoMarcacion", objMovMarcacion);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
                return View("NoMarcacion");
            }

        }

        [HttpGet]
        public ActionResult MarcacionAsueto()
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                if (Session["Mensaje"] != null)
                {
                    ViewBag.Mensaje = Session["Mensaje"].ToString();
                    Session["Mensaje"] = null;
                }
                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.Mostrar = "show active";
                ViewBag.Asuetos = "active";
                string usuario = _sessiones.getSession("Usuario");
                var dept = db.GetSucursal(out string mensaje,usuario);

                var lstSuc = db.LstarDepSuc(usuario, 1);
                Session["Dept"] = lstSuc;
                ViewBag.SucDep = lstSuc;

                ViewBag.fechaIni = DateTime.Now.ToString("yyyy-MM-dd");
                ViewBag.fechaFin = DateTime.Now.ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;
            }
            return View();
        }
        [HttpPost]
        public ActionResult MarcacionAsueto(Model_Asuetos request)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");

                /*Validar que vengan datos todos son obligatorios*/
                if (request.Sucursales == null || request.Sucursales.Count == 0)
                    return Content("Error- Debe seleccionar al menos una sucursal");
                if (request.Days == null || request.Days.Count == 0)
                    return Content("Error- Debe seleccionar al menos un dia");
                if (request.Year == 0)
                    return Content("Error- Debe seleccionar un año");
                if (request.Month == 0)
                    return Content("Error- Debe seleccionar un mes");
                if (request.Month < 1 || request.Month > 12)
                    return Content("Error- El mes debe estar entre 1 y 12");
                if (request.Days.Count > 31)
                    return Content("Error- El mes no puede tener mas de 31 dias");

                ViewBag.Permiso = _sessiones.getSession("Permiso");
                ViewBag.Asuetos = "active";
                ViewBag.Mostrar = "show active";  
                  
                string usuario = _sessiones.getSession("Usuario");
                var dept = db.GetSucursal(out string mensaje, usuario); 

                var lstSuc = db.LstarDepSuc(usuario, 1);
                Session["Dept"] = lstSuc;
                ViewBag.SucDep = lstSuc; 

                string Sucursales = string.Join(",", request.Sucursales.Select(s => $"'{s}'"));
                string dias = string.Join(",", request.Days);

                ViewBag.Year = request.Year;
                ViewBag.Month = request.Month;
                ViewBag.Sucursales = Sucursales;
                ViewBag.dias = dias;
                var Asueto = db.ListarMarcacionAsueto(Sucursales, dias,request.Year, request.Month);
                return PartialView("_ViewAsuetos", Asueto);
                /*Buscar las sucursales seleccionadas y las fechas para saber los asuetos*/

            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error- " + ex.Message;

                return Content("Error- " + ex.Message);
            }
        }
        public ActionResult Exportar(string Sucursales, string dias,string Year, string Month)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                /*Validar que vengan todos los datos*/
                if (string.IsNullOrEmpty(Sucursales))
                    return Content("Error- Debe seleccionar al menos una sucursal");
                if (string.IsNullOrEmpty(dias))
                    return Content("Error- Debe seleccionar al menos un dia");
                 
                var detalle = db.ListarMarcacionAsueto(Sucursales, dias, int.Parse(Year), int.Parse(Month));

                var consolidado = detalle
                    .GroupBy(x => new { x.Sucursal, x.AsistCode, x.Nombre,x.ID_VRH })
                    .Select(g => new
                    {
                        g.Key.Sucursal,
                        g.Key.AsistCode,
                        g.Key.Nombre,
                        g.Key.ID_VRH,
                        TotalDias = g.Select(x => x.Fecha).Distinct().Count(),
                        TotalHoras = g.Sum(x => x.CantHoras)
                    })
                    .ToList();

                var wb = new XLWorkbook();

                // Hoja 1: Detalle
                var wsDetalle = wb.Worksheets.Add("Detalle");
                wsDetalle.Cell(1, 1).Value = "Sucursal";
                wsDetalle.Cell(1, 2).Value = "ID_Recursos";
                wsDetalle.Cell(1, 3).Value = "AsistCode";
                wsDetalle.Cell(1, 4).Value = "Nombre";
                wsDetalle.Cell(1, 5).Value = "Semana";
                wsDetalle.Cell(1, 6).Value = "Fecha";
                wsDetalle.Cell(1, 7).Value = "HoraInicio";
                wsDetalle.Cell(1, 8).Value = "HoraFin";
                wsDetalle.Cell(1, 9).Value = "CantHoras";
                wsDetalle.Cell(1, 10).Value = "HorasComida"; 
                 
                for (int i = 0; i < detalle.Count; i++)
                {
                    var d = detalle[i];
                    wsDetalle.Cell(i + 2, 1).Value = d.Sucursal;
                    wsDetalle.Cell(i + 2, 2).Value = d.ID_VRH;
                    wsDetalle.Cell(i + 2, 3).Value = d.AsistCode;
                    wsDetalle.Cell(i + 2, 4).Value = d.Nombre;
                    wsDetalle.Cell(i + 2, 5).Value = d.Semana;
                    wsDetalle.Cell(i + 2, 6).Value = d.Fecha;
                    wsDetalle.Cell(i + 2, 7).Value = d.HoraInicio;
                    wsDetalle.Cell(i + 2, 8).Value = d.HoraFin;
                    wsDetalle.Cell(i + 2, 9).Value = d.CantHoras;
                    wsDetalle.Cell(i + 2, 10).Value = d.HorasComida;
                }

                wsDetalle.Columns().AdjustToContents();  
                // Hoja 2: Consolidado
                var wsConsolidado = wb.Worksheets.Add("Consolidado");
                wsConsolidado.Cell(1, 1).Value = "Sucursal";
                wsConsolidado.Cell(1, 2).Value = "ID_Recurso";
                wsConsolidado.Cell(1, 3).Value = "AsistCode";
                wsConsolidado.Cell(1, 4).Value = "Nombre";
                wsConsolidado.Cell(1, 5).Value = "Total Días";
                wsConsolidado.Cell(1, 6).Value = "Total Horas";
                 
                for (int i = 0; i < consolidado.Count; i++)
                {
                    var c = consolidado[i];
                    wsConsolidado.Cell(i + 2, 1).Value = c.Sucursal;
                    wsConsolidado.Cell(i + 2, 2).Value = c.ID_VRH;
                    wsConsolidado.Cell(i + 2, 3).Value = c.AsistCode;
                    wsConsolidado.Cell(i + 2, 4).Value = c.Nombre;
                    wsConsolidado.Cell(i + 2, 5).Value = c.TotalDias;
                    wsConsolidado.Cell(i + 2, 6).Value = c.TotalHoras;
                }

                wsConsolidado.Columns().AdjustToContents();


                // Exportar como archivo
                var ms = new MemoryStream();

                wb.SaveAs(ms);
                ms.Position = 0;

                return File(ms.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Reporte_Asuetos.xlsx");
            }
            catch (Exception ex)
            {
                return Content("Error-" + ex.Message);
            }
        }


    }
}