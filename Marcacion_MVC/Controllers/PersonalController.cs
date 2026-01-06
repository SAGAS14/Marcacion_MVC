using Marcacion_MVC.Models.ContextBD;
using Marcacion_MVC.Models.Helpers;
using Marcacion_MVC.Models.Login;
using Marcacion_MVC.Models.Personal;
using Marcacion_MVC.Models.Services.Telegram;
using Marcacion_MVC.Models.Sucursales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Marcacion_MVC.Controllers
{
    public class PersonalController : Controller
    {
        QuerryBD _db = new QuerryBD();
        Listados Listados = new Listados();
        Sessiones _sessiones = new Sessiones();
        // GET: Personal
        public ActionResult Index(string Sucursales)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            if (Sucursales != null)
            {
                return Index(Sucursales,"");
            }
            string usuario = _sessiones.getSession("Usuario");
            var lstSuc = _db.LstarDepSuc(usuario, 1);
            Listados.Sucursales = lstSuc;
            Session["Sucursal"] = lstSuc; 
            return View("Index", Listados);
        }
        [HttpPost]
        public ActionResult Index(string Sucursales, string xTipo)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            var lstD = _db.ListarDias();
            var lst = _db.GetListPersonal(Sucursales, "");
            ViewBag.Sucursal = Sucursales;
            Listados.Sucursales = (List<string>)Session["Sucursal"];
            Listados.lstPersonas = lst;
            Listados.LstDias = lstD;
            if (Session["Mensaje"] != null)
            {
                ViewBag.Mensaje = Session["Mensaje"].ToString();
                Session["Mensaje"] = null;
            }
            return View("Index", Listados);
        } 
        public ActionResult Create()
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            var lstD = _db.ListarDias();  
            ViewBag.LstDias = lstD; 
            var areas = _db.GetAreas(0);
            ViewBag.areas = areas;
            ViewBag.ListTipo = _db.GetTipoEmpleado("");
            ViewBag.TipoDocumentos = ListaDocu("");
            ViewBag.Sucursales = (List<string>)Session["Sucursal"];
            Modal_Personal persona = new Modal_Personal(); 
            return View("Create", persona);
        }
        [HttpPost]
        public ActionResult Create(Modal_Personal per)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            try
            { 
                Session["Mensaje"] = _db.GuardarEmpleados(per);
                return RedirectToAction("Index", new { Sucursales = per.Sucursal,xTipo ="0" }); 
            }
            catch (Exception ex)
            { 
                ViewBag.Mensaje = "Error-"+ex.Message;
                return Create();
            }
        }
            //para enviar los tipo de documentos a la vista
        private List<Document> ListaDocu(string Tipo)
        {
            List<Document> document = new List<Document>
            {
                new Document
                {
                    text = "DUI",
                    value = "DUI",
                    select = Tipo == "DUI"
                }, 
                new Document
                {
                    text = "NIT",
                    value = "NIT",
                    select =Tipo == "NIT"
                }, 
                new Document
                {
                    text = "PASAPORTE",
                    value = "PASAPORTE",
                    select = Tipo== "PASAPORTE"
                }, 
                new Document
                {
                    text = "CARNET RESIDENCIA",
                    value = "CARNET RESIDENCIA",
                    select = Tipo == "CARNET RESIDENCIA"
                }
            };
            return document;

        }
        private List<Document> GetTipoDocuments(string tipo)
        {
            List<Document> document = new List<Document>
            {
                new Document
                {
                    text = "COLABORADOR/A",
                    value = "0",
                    select = tipo == "0"
                },
                new Document
                {
                    text = "GERENTE",
                    value = "1",
                    select = tipo == "1"
                }, 
                new Document
                {
                    text = "SUB-GERENTE",
                    value = "7",
                    select = tipo == "7"
                },
                new Document
                {
                    text = "SUPERVISOR",
                    value = "2",
                    select = tipo == "2"
                },
                new Document
                {
                    text = "ADMINISTRADOR",
                    value = "3",
                    select = tipo == "3"
                },
                new Document
                {
                    text = "PRESIDENCIA",
                    value = "4",
                    select = tipo == "4"
                },
                new Document
                {
                    text = "SUPER ADMIN",
                    value = "5",
                    select = tipo == "5"
                },
                new Document
                {
                    text = "RECURSOS HUMANOS",
                    value = "6",
                    select = tipo == "6"
                }
            };
            return document;
        }
        public ActionResult Edit(int id)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            string User = _sessiones.getSession("Usuario");
            //Mandar 0 para mostrar todas
            var areas = _db.GetAreas(0);
            var empleado = _db.GetListPersonal("", id.ToString());
            Listados.areas = areas;
            Listados.lstPersonas = empleado;
            Listados.Sucursales = _db.LstarDepSuc(User, 1); 
            Listados.TipoDocumentos = ListaDocu(empleado.Select(x => x.TipoDocumento).First());
            Listados.ListTipo = _db.GetTipoEmpleado(empleado.Select(x => x.Tipo).First());  
            if (Session["Mensaje"] != null)
            {
                ViewBag.Mensaje = Session["Mensaje"].ToString();
                Session["Mensaje"] = null;
            }
            return View("Edit", Listados);
        }
        [HttpPost]
        public ActionResult Edit(int id,FormCollection frm)
        {
            if (_sessiones.getSession("Usuario") == "")
                return RedirectToAction("Index", "Home");
            try
            {
                int NKey = int.Parse(frm["lstPersonas[0].NKey"]);
                string Nombre = frm["lstPersonas[0].Nombre"];
                string Apellido = frm["lstPersonas[0].Apellido"];
                string Empresa = frm["lstPersonas[0].Empresa"];
                string AsistenciaCod = frm["lstPersonas[0].AsistenciaCod"];
                string AsistenciaContra = frm["lstPersonas[0].AsistenciaContra"];
                string TipoDocumento = frm["TipoDocumento"];
                string NumDocumento = frm["lstPersonas[0].NumDocumento"];
                string Sucursales = frm["Sucursal"];
                string Area = frm["Area"];
                string Telefono = frm["lstPersonas[0].Telefono"];
                string ChatID = frm["lstPersonas[0].ChatID"];
                string Notificar = frm["lstPersonas[0].Notificar"]; 
                string Tipo = frm["Tipo"]; 
                string Usuario = frm["lstPersonas[0].Usuario"]; 
                string Activo = frm["lstPersonas[0].Activo"];  
                string HorasExtras = frm["lstPersonas[0].HorasExtras"];  
                string ID_VRH = frm["lstPersonas[0].ID_VRH"];  

                Modal_Personal Empleado = new Modal_Personal();  
                Empleado.NKey = NKey;
                Empleado.Nombre = Nombre;
                Empleado.Apellido = Apellido; 
                Empleado.Empresa = Empresa;
                Empleado.Sucursal = Sucursales;
                Empleado.Area = Sucursales=="0"?Area:"";
                Empleado.Telefono = Telefono;
                Empleado.AsistenciaCod = AsistenciaCod;
                Empleado.AsistenciaContra = AsistenciaContra;
                Empleado.TipoDocumento = TipoDocumento;
                Empleado.NumDocumento = NumDocumento;
                Empleado.Notificar = Notificar== "on";
                Empleado.ChatID = Notificar == "on"?ChatID:"";
                Empleado.Tipo = Tipo;
                Empleado.Usuario = Usuario;
                Empleado.Activo = Activo == "on";  
                Empleado.HorasExtras = HorasExtras == "on";  
                Empleado.ID_VRH = int.Parse(ID_VRH);  
                Session["Mensaje"] = _db.EditarEmpleado(Empleado);
                return RedirectToAction("Index", new { Sucursales , xTipo = "" });
            }
            catch (Exception ex)
            {
                Session["Mensaje"] = "Error-" + ex.Message.Replace("í","i").Replace("á","a").Replace("é", "e").Replace("ó", "o").Replace("ú", "u").Replace("\r\n",""); 
                return RedirectToAction("Edit", new { id });
            }
        } 
        /*No se utiliza por que hay webhook*/
        [HttpPost]
        public async Task<JsonResult> GetCode()
        {
            Client_Telegram client = new Client_Telegram();
            string Mensaje = await client.RecibirMensaje();
            return Json(Mensaje, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AgregarCodigo(string nkey, string Sucursal, string ChatID)
        {
            try
            {
                if (_sessiones.getSession("Usuario") == "")
                    return RedirectToAction("Index", "Home");
                _db.ActualizarUsuario(nkey, ChatID);
                Session["Mensaje"] = "Empleados sera notificado con horarios";
                return RedirectToAction("Index", new { Sucursales = Sucursal, xTipo = "" }) ;
            }
            catch (Exception ex)
            {
                Session["Mensaje"] ="Error"+ ex.Message;
                return RedirectToAction("Index", new { Sucursales = Sucursal, xTipo = "" });
            }
        }
        public JsonResult Guardar(List<DatosPersonal> emp)
        {
            try
            { 
                _db.EditarDiasEmpleados(emp);
                return Json("Exito- Modificación de empleados exitosa",JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            { 
                return Json("Error-" + ex.Message, JsonRequestBehavior.AllowGet); 
            } 
        }
    }
}