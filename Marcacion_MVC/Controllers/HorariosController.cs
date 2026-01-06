using DocumentFormat.OpenXml.Office2010.Excel;
using Marcacion_MVC.Models.ContextBD;
using Marcacion_MVC.Models.Historico;
using Marcacion_MVC.Models.Horarios;
using Marcacion_MVC.Models.Login;
using Marcacion_MVC.Models.Reportes;
using Marcacion_MVC.Models.Services.Telegram;
using Marcacion_MVC.Models.Sucursales;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Marcacion_MVC.Controllers
{
    public class HorariosController : Controller
    {
        Sessiones _sessiones = new Sessiones();
        QuerryBD _db = new QuerryBD();
        Model_Listas lst = new Model_Listas();
        // GET: Horarios
        public ActionResult Index()
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            string usuario = _sessiones.getSession("Usuario");
            var lstS = _db.LstarDepSuc(usuario, 1);
            lst.Sucursales = lstS;
            return View("Index", lst);
        }
        public ActionResult Mostrar(string Sucursales)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            string usuario = _sessiones.getSession("Usuario");
            ViewBag.Sucursal = Sucursales;
            var lstS = _db.LstarDepSuc(usuario,1);
            lst.Sucursales = lstS;
            var lstH = _db.listarHorarios(Sucursales,0);
            Session["Horarios"] = lstH;
            lst.lstHorarios = lstH;
            return View("Index", lst);
        }
        public ActionResult Agregar(FormCollection frm)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            string Usuario = _sessiones.getSession("Usuario"); 
            string Sucursal = frm["Sucursal"];
            string horaInicio = frm["HoraIni"];
            string horaFinal = frm["HoraFinal"];
            string tipoJornada = frm["Tipo"];
            ViewBag.Sucursal = Sucursal;
            string ResultMensaje = _db.RegistrarHorario(Sucursal,horaInicio,horaFinal, tipoJornada, Usuario);
            var lstS = _db.LstarDepSuc(Usuario, 1);
            lst.Sucursales = lstS;
            var lstH = _db.listarHorarios(Sucursal, 0);
            Session["Horarios"] = lstH;
            lst.lstHorarios = lstH;
            ViewBag.Mensaje = ResultMensaje;
            return View("Index", lst);
        }
        public ActionResult Asignar()
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            ViewBag.Semana = "show active";
            /*Buscar sucursal*/ 
            string usuario = _sessiones.getSession("Usuario");
            var lstS = _db.LstarDepSuc(usuario, 1);
            lst.Sucursales = lstS;
            return View("Asignar", lst); 
        }
        [HttpGet]
        public ActionResult Edit(int id)
        { 
            return View();
        }
        // GET: test/Delete/5
        [HttpGet]
        public ActionResult Blocked(int id)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                var lstH = _db.listarHorarios("", id);
                return View(lstH.Where(x=>x.nkey==id).First());
            }
            catch (Exception ex)
            { 
                Session["Mensaje"] = "Error-" + ex.Message;
                return RedirectToAction("Index");
            } 
        }
         

        [HttpPost] 
        public ActionResult Blocked(int id,int?page)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                Session["Mensaje"] = _db.EditarHorario(id,0,out string Sucursales);
                return RedirectToAction("Mostrar", new { Sucursales });
            }
            catch (Exception ex)
            {
                Session["Mensaje"] = "Error-" + ex.Message;
                return RedirectToAction("Blocked", new { id });
            }
        }
        [HttpGet]
        public ActionResult unlock(int id)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                var lstH = _db.listarHorarios("", id);
                return View(lstH.Where(x => x.nkey == id).First());
            }
            catch (Exception ex)
            {
                Session["Mensaje"] = "Error-" + ex.Message;
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        public ActionResult unlock(int id, int? page)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                Session["Mensaje"] = _db.EditarHorario(id, 1, out string Sucursales);
                return RedirectToAction("Mostrar", new { Sucursales });
            }
            catch (Exception ex)
            {
                Session["Mensaje"] = "Error-" + ex.Message;
                return RedirectToAction("unlock", new { id });
            }
        } 
        public ActionResult Semanal(string Sucursales, string semana)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            ViewBag.Semana = "show active";
            ViewBag.Semanal = semana;
            ViewBag.Sucursal = Sucursales;

            var horarios = _db.listarHorarios(Sucursales,0);
            var list = _db.ListarEmpleSemanal(Sucursales, semana);
            string usuario = _sessiones.getSession("Usuario");
            var lstS = _db.LstarDepSuc(usuario, 1);
            lst.Sucursales = lstS;
            lst.lstEmpleSemanal = list;
            lst.lstHorarios = horarios.Where(x=>x.Estado == "ACTIVO").ToList();
            lst.ListDias = _db.ListarDias();
            return View("Asignar", lst);
        }
        public ActionResult Diario(string Sucursales, string semanaDia)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            ViewBag.Dia = "show active";
            ViewBag.Diario = semanaDia;
            ViewBag.Sucursal = Sucursales;

            var horarios = _db.listarHorarios(Sucursales, 0); 
            var list = _db.ListarEmpleDiario(Sucursales, semanaDia);
            string usuario = _sessiones.getSession("Usuario");
            var lstS = _db.LstarDepSuc(usuario, 1);
            lst.Sucursales = lstS;

            lst.ListEmpleaDiarios = list;
            lst.lstHorarios = horarios.Where(x => x.Estado == "ACTIVO").ToList(); 
            return View("Asignar", lst);
        }
        public ActionResult AsignarSemanal(List<Modal_Asignacion> emp)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");

            string Usuario = _sessiones.getSession("Usuario");
            _db.GuardarHorarioSemanal(emp, Usuario);
            ViewBag.Semanal = emp.Select(x => x.Semana).First();
            return Json(new { success = true, message = "Datos guardados exitosamente." });
        }

        public JsonResult AsignarDiario(List<Modal_AsignacionDiario> emp)
        {
            try
            { 
                _db.GuardarHorarioDiario(emp);
                ViewBag.Semanal = emp.Select(x => x.Semana).First();
                return Json(new { success = true, message = "Datos guardados exitosamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al procesar los datos: " + ex.Message });
            }
            
        }
        public async Task<ActionResult> Notificar(string Sucursal, string Semana)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                Telegram_Notificaciones noti = new Telegram_Notificaciones();
                
                await noti.CrearMensaje(Sucursal, Semana);

                ViewBag.Mensaje = "Horario Enviado exitosamente"; 
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error-" + ex.Message; 
            } 
            return Diario(Sucursal, Semana);
        } 
        public JsonResult ObtenerHoras(string Sucursal)
        {
            var horarios = _db.listarHorarios(Sucursal, 0) ;
            return Json(horarios,JsonRequestBehavior.AllowGet);
        }
        public ActionResult CambiarTiempoDescanso(string nkey,string Tiempo,string Sucursal,string Tipo)
        {  
            string xtiempo = (int.Parse(Tiempo) / 60).ToString("00")+":"+(int.Parse(Tiempo) % 60).ToString("00");
            string Mensaje = _db.UdpateTiempoDescanso(nkey, xtiempo, Tipo); 
            return RedirectToAction("Mostrar", new { Sucursales=Sucursal }); 
        }
        public ActionResult Descargar(string json)
        {
            if (json != "")
            {
                var modelo = JsonConvert.DeserializeObject<List<Modal_ListEmpleaDiario>>(json);


                MemoryStream file = new MemoryStream();
                string NombreArchivo = string.Empty;
                try
                {
                    NombreArchivo = "HorarioSemanal-" + DateTime.Now.ToString("dd/MM/yyyy");
                    GenerarExcel generarExcel = new GenerarExcel();
                    file = generarExcel.GetReportSemanal(modelo, out string Mensaje);
                    if (Mensaje != "")
                    {
                        Session["Mensaje"] = Mensaje;
                        return RedirectToAction("Asignar");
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
                    ViewBag.Dia = "show active";
                    ViewBag.Mensaje = "Error- " + ex.Message;
                    return View("Asignar");
                }
            }
            else
            {
                ViewBag.Mensaje = "Error- No hay informacion que exportar";
                return View("Asignar");

            }
        }

    }
}