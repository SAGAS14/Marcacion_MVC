using Marcacion_MVC.Models.ContextBD;
using Marcacion_MVC.Models.Login;
using Marcacion_MVC.Models.Sucursales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Marcacion_MVC.Controllers
{
    public class SucursalesController : Controller
    {
        Sessiones _sessiones = new Sessiones();
        // GET: Sucursales
        QuerryBD db = new QuerryBD();
        public ActionResult Index()
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            if (Session["Mensaje"] != null)
            {
                ViewBag.Mensaje = Session["Mensaje"].ToString();
                Session["Mensaje"] = null;
            }

            var oListSucur = db.ListSucursales();
            return View(oListSucur);
        }
        [HttpPost]
        public ActionResult Index(string Sucursal)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            return View();
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            var oListSucur = db.ListSucursales().Where(x=>x.NKey == id).First(); 
            return View(oListSucur);
        }
        [HttpPost]
        public ActionResult Edit(SucursalesCS sucur)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");

                string Permiso = _sessiones.getSession("permiso");
                if (Permiso != "5" && Permiso != "6")
                {
                    var oListSucur = db.ListSucursales().Where(x => x.NKey == sucur.NKey).First();
                    sucur.HorasNoc = oListSucur.HorasNoc;
                }
                Session["Mensaje"] = db.updateSucursal(sucur);
                return RedirectToAction("Index", "Sucursales");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }
        [HttpGet]
        public ActionResult Create()
        { 
            return View();
        }
        [HttpGet]
        public JsonResult Validar(string Sucursal,string mes,string Year)
        { 
            var lstH = db.ListarHorariosRegistrados(Sucursal, mes, Year);
            return Json(lstH,JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Create(SucursalesCS Sucur)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                Session["Mensaje"] = db.SaveSucur(Sucur);
                return RedirectToAction("Index", "Sucursales"); 
            }
            catch (Exception ex)
            { 
                ViewBag.Mensaje = ex.Message;
                return View();
            } 
        }
    }
}