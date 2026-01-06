using Marcacion_MVC.Models.ContextBD;
using Marcacion_MVC.Models.Login;
using Marcacion_MVC.Models.Notificaciones;
using Marcacion_MVC.Models.Services.Telegram;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Telegram.BotAPI.AvailableTypes;

namespace Marcacion_MVC.Controllers
{
    public class NotificacionesController : Controller
    {
        QuerryBD _db = new QuerryBD();
        Sessiones _sessiones = new Sessiones();
        Contactos contactos = new Contactos(); 
        Send_Telegram Send_SMS = new Send_Telegram();
        // GET: Notificaciones
        public ActionResult Index()
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            string User = _sessiones.getSession("Usuario");
            var listContact = _db.ListarContactos(User);
            ViewBag.areas = _db.ListarContactosAreas(User);
            return View(listContact);
        }
        public JsonResult GetMensajes(string id)
        {
            try
            { 
                var ListChatMensaje = _db.listarMensajes(id);
                return Json(ListChatMensaje, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            { 
                Session["Mensaje"] = "Error-"+ex.Message;
                return Json(null, JsonRequestBehavior.AllowGet);
            }
                    
        }
        public JsonResult GetMensajesAreas(string id)
        {
            try
            { 
                var MensajeAreas = _db.listarMensajesAreas(id);
                var empleados = _db.listarEmpleadosAreas(id);
                return Json(new { ListSMS = MensajeAreas, ListEmpl = empleados }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            { 
                Session["Mensaje"] = "Error-"+ex.Message;
                return Json(null, JsonRequestBehavior.AllowGet);
            }
                    
        }
        /*Sin uso para este caso si usa en la misma de arriba*/
        public JsonResult GetEmpleadosAreas(string id)
        {
            try
            { 
                var empleados = _db.listarEmpleadosAreas(id); 
                return Json(empleados, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Session["Mensaje"] = "Error-" + ex.Message;
                return Json(null, JsonRequestBehavior.AllowGet);
            }

        }
        public async Task<JsonResult> sendMensaje(string chatId, string Mensaje)
        {
            try
            {
                string User = _sessiones.getSession("Usuario");
                await Send_SMS.EnviarMensaje(chatId, Mensaje);
                _db.SaveMessage(chatId,Mensaje,User,"0");
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            { 
                Session["Mensaje"] = "Error-"+ex.Message;
                return Json(null, JsonRequestBehavior.AllowGet);
            }       
        } 
        public async Task<JsonResult> SendMensajeArea(string Area, string Mensaje)
        {
            try
            {
                string User = _sessiones.getSession("Usuario");
                var empleados = _db.listarEmpleadosAreas(Area).Where(x=>x.Notificar=="True").ToList();
                foreach (var item in empleados)
                { 
                    await Send_SMS.EnviarMensaje(item.ChatID, Mensaje);
                    _db.SaveMessage(item.ChatID, Mensaje, User, "1");
                } 
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            { 
                Session["Mensaje"] = "Error-"+ex.Message;
                return Json(null, JsonRequestBehavior.AllowGet);
            }
                    
        }
    }
}