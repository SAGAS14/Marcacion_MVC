using Marcacion_MVC.Models.ContextBD;
using Marcacion_MVC.Models.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Marcacion_MVC.Controllers
{
    public class AreasController : Controller
    {
        Sessiones _sessiones = new Sessiones();
        QuerryBD _db = new QuerryBD();
        // GET: Areas
        public ActionResult Index()
        {
            try
            {
                if (_sessiones.getSession("Usuario")=="") 
                    return RedirectToAction("Index", "Home");
                var LstAreas = _db.GetAreas(0);
                return View("Index", LstAreas);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error-" + ex.Message; 
                return View("Error");
            }
            
        } 
        public ActionResult Edit(int id)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            var empleados = _db.GetListPersonal("0", "");
            var Area = _db.GetAreas(id);
            ViewBag.Empleados = empleados.Where(x=>x.Area == id.ToString());
            return View("Edit", Area.First());
        } 

        [HttpPost]
        public ActionResult Edit(int id, FormCollection frm)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                string token = frm["__RequestVerificationToken"];
                string Nombre = frm["Nombre"];
                bool Estado = Convert.ToBoolean(frm["Estado"].Split(',')[0]);
                int est = 0;
                if (Estado) 
                    est = 1;  
                string Gerente = frm["Gerente"]; 
                ViewBag.Mensaje = _db.updateArea(id, Nombre, est, Gerente);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error-" + ex.Message;
                return View();
            }
        }
    }
}