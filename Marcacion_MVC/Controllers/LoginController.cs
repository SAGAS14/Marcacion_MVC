using Marcacion_MVC.Models.ContextBD;
using Marcacion_MVC.Models.Login;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Marcacion_MVC.Controllers
{
    public class LoginController : Controller
    {
        QuerryBD _db = new QuerryBD();
        Sessiones _session = new Sessiones();
        // GET: Login
        public ActionResult Index()
        { 
            /*
                _session.setSession("Usuario", "CARLOS.SAGASTIZADO");
                _session.setSession("Permiso", "25");
                return RedirectToAction("Index", "Home");
            */
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public ActionResult Index(FormCollection frm)
        {
            try
            {
                string Usuario = frm["userName"].ToUpper();
                string Contraseña = frm["password"]; 
                string Domain = "GRUPOVASPORT";
                if (Login.ImpersonateValidUser(Usuario, Domain, Contraseña))
                {
                    if (Usuario.Length > 0)
                    {
                        _session.setSession("Usuario", Usuario);
                        //Para consulta el permiso que tiene
                        var Emple = _db.GetListPersonal("", "");
                        string permiso;
                        string Suc=string.Empty; 
                        //Usuario = "RUTH.RIVAS";
                        if (Emple.Count>0)
                        {
                            permiso = Emple.Where(y => y.Usuario == Usuario).Select(x => x.Tipo).First();
                            Suc = Emple.Where(y => y.Usuario == Usuario).Select(x => x.Sucursal).First();
                        }
                        else
                            permiso = "";
                        _session.setSession("Usuario", Usuario);
                        _session.setSession("Permiso", permiso);
                        _session.setSession("Suc", Suc);
                        return RedirectToAction("Index", "Home");
                    }

                }
                else if(Login.ImpersonateValidUser(Usuario, "", Contraseña))
                {
                    if (Usuario.Length > 0)
                    {
                        _session.setSession("Usuario", Usuario);
                        //Para consulta el permiso que tiene
                        var Emple = _db.GetListPersonal("", "");
                        string permiso;
                        string Suc = string.Empty;
                        //Usuario = "RUTH.RIVAS";
                        if (Emple != null)
                        {
                            permiso = Emple.Where(y => y.Usuario == Usuario).Select(x => x.Tipo).First();
                            Suc = Emple.Where(y => y.Usuario == Usuario).Select(x => x.Sucursal).First();
                        }
                        else
                            permiso = "";
                        _session.setSession("Usuario", Usuario);
                        _session.setSession("Permiso", permiso);
                        _session.setSession("Suc", Suc);
                        return RedirectToAction("Index", "Home");
                    }

                }
                else
                    _session.setSession("Mensaje", "Error- Usuario o contraseña incorrecta, intente nuevamente");
            }
            catch (Exception ex)
            {
                _session.setSession("Mensaje", "Error- " + ex.Message); 
            }
            return RedirectToAction("Index", "Home");
        }
        public ActionResult Logout()
        { 
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll(); 
            return RedirectToAction("Index", "Home");
        }
    }
}