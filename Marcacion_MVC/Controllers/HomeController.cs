using Marcacion_MVC.Models.ContextBD;
using Marcacion_MVC.Models.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web; 
using System.Web.Mvc;
using System.Web.Services.Description;

namespace Marcacion_MVC.Controllers
{
    public class HomeController : Controller
    {
        Sessiones _sessiones = new Sessiones();
        public ActionResult Index()
        { 
            ViewBag.Mensaje = _sessiones.getSession("Mensaje");
            ViewBag.MensajeMarcacion = _sessiones.getSession("MensajeMarcacion"); 
            _sessiones.setSession("Mensaje", null);
            _sessiones.setSession("MensajeMarcacion", null);
            return View();
        }
        QuerryBD db = new QuerryBD();
        [HttpPost]
        public ActionResult Index(string asisClave, string claveAsis) 
        {
            try
            { 
                string cadena = HttpContext.Request.Url.AbsoluteUri.ToUpper();
                if (cadena.Contains("EXTERNO.FARMACIALABUENA.COM"))
                    _sessiones.setSession("MensajeMarcacion", "Error- No tienes permitido marcar fuera de red");
                else
                {
                    string Mensaje = db.Marcar(asisClave, claveAsis);
                    ViewBag.MensajeMarcacion = Mensaje;
                    _sessiones.setSession("MensajeMarcacion", Mensaje);
                }
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            { 
                ViewBag.MensajeMarcacion = ex.Message;
                _sessiones.setSession("MensajeMarcacion", ex.Message);
                return RedirectToAction("Index", "Home");
            }
        } 
        public JsonResult DetailsNoti(int id)
        {
            var detnot = db.ViewDetailsNoti(id);
            return Json(detnot, JsonRequestBehavior.AllowGet);
        } 
        public ActionResult Revisado(int id)
        {
            var detnot = db.NotiRevisada(id);
            ViewBag.Mensaje = detnot;
            _sessiones.setSession("Mensaje", detnot);
            return RedirectToAction("Index","Home");
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}