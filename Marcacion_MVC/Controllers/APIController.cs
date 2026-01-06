using Marcacion_MVC.Models.ContextBD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;

namespace Marcacion_MVC.Controllers
{
    public class APIController : Controller
    {
        // GET: API 
        QuerryBD db = new QuerryBD();
        public class DatosMarcacion
        {
            public string asisClave { get; set; }
            public string claveAsis { get; set; }
            public string claveAPI { get; set; }
        }

        [HttpPost]
        public string Index(DatosMarcacion datos)
        { 
            string Mensaje = string.Empty;
            string jsonResult = string.Empty;
            try
            { 
                /*Leer archivo y clave api para comparar y tiempo de quemado*/
                var archivo = System.IO.File.OpenText(@"C:/temp/TokenAPI_Marcacion.txt");
                string line = archivo.ReadLine();
                archivo.Close();
                var jsonText = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(line);
                //Tiempo sea menor a 24Horas y clave sean iguales
                string fecha = jsonText["FechaExpira"];
                string Token = jsonText["Token"];
                var FechaExpira = DateTime.Parse(fecha);
                if (datos.claveAPI == Token && FechaExpira > DateTime.Now)
                {
                    try
                    {
                        string cadena = HttpContext.Request.Url.AbsoluteUri.ToUpper();
                        if (cadena.Contains("EXTERNO.FARMACIALABUENA.COM"))
                        {
                            jsonResult = Newtonsoft.Json.JsonConvert.SerializeObject(new
                            {
                                Success = false,
                                Message = "Error- No tienes permitido marcar fuera de red",
                                Date = DateTime.Now // Puedes incluir cualquier dato relevante aquí
                            });
                            return jsonResult;
                        }
                        else
                        {
                            Mensaje = db.Marcar(datos.asisClave, datos.claveAsis);
                        }
                        var json = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            Success = true,
                            Message = Mensaje,
                            Date = DateTime.Now // Puedes incluir cualquier dato relevante aquí
                        });
                        return json; 
                    }
                    catch (Exception ex)
                    {

                        jsonResult = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            Success = false,
                            Message = $"Error- Se genero un error contralado {ex.Message} {ex.InnerException?.Message}" ,
                            Date = DateTime.Now // Puedes incluir cualquier dato relevante aquí
                        });
                        return jsonResult;
                    }
                }
                else
                {
                    jsonResult = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        Success = false,
                        Message = "Error- Acceso denegado a la API o Token Expiro",
                        Date = DateTime.Now // Puedes incluir cualquier dato relevante aquí
                    });
                    return jsonResult;

                }
            }
            catch (Exception ex)
            {
                jsonResult = Newtonsoft.Json.JsonConvert.SerializeObject( new
                {
                    Success = false,
                    Message = "Error- Token no " + ex.Message,
                    Date = DateTime.Now // Puedes incluir cualquier dato relevante aquí
                });
                return jsonResult;
            }
        }

        [HttpGet]
        public object GetAPIKey(string User, string Pass)
        { 
            if (User == "ADMIN.GVP1101" && Pass == "TESTMARCA1415")
            {
                //crear Toiken de sesion
                string TokenAPI = Guid.NewGuid().ToString().Replace("-", "") + DateTime.Now.ToString().Replace("/", "").Replace(":", "").Replace(" ", "");
                var fechaExpira = DateTime.Now.AddHours(24).ToShortDateString();
                var fechaActual = DateTime.Now.ToShortDateString();
                var jsonText = new
                {
                    Token = TokenAPI,
                    FechaExpira = fechaExpira,
                    FechaActual = fechaActual
                };
                /*Escribir el token en un archivo para leerlo, insertarlo y cambiiarlo cada 24 horas*/
                //Guardarlo en la carpeta content
                var archivo = System.IO.File.CreateText(@"C:/temp/TokenAPI_Marcacion.txt");
                archivo.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(jsonText));
                archivo.Close();  
                return new
                {
                    success = true,
                    apiKey = TokenAPI,
                    Message = "API Key generada correctamente",
                };
            }
            else
            {
                return new
                {
                    success = false,
                    apiKey = "",
                    Message = "Error- Usuario o contraseña incorrecta",
                };
            }
        }
    }
}