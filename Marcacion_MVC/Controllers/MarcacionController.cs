using Marcacion_MVC.Models.ContextBD; 
using System; 
using System.Net;
using System.Net.Http; 
using System.Web.Http; 

namespace Marcacion_MVC.Controllers
{
    [RoutePrefix("api/marcacion")]
    public class MarcacionController : ApiController
    {
        // POST: api/Marcacion 
        QuerryBD db = new QuerryBD();

        [HttpPost]
        public HttpResponseMessage Marcar(string asisClave, string claveAsis)
        {
            string Mensaje = string.Empty;
            try
            {
                Mensaje = db.Marcar(asisClave, claveAsis); 
                // Aquí puedes agregar la lógica para procesar la marcación
                // Por ejemplo, guardar en la base de datos o realizar alguna acción
                // Simulando una respuesta exitosa
                var response = new
                {
                    Success = true,
                    Message = Mensaje,
                    Date = DateTime.Now // Puedes incluir cualquier dato relevante aquí
                };
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    Success = false,
                    Message = ex.Message,
                    Date = DateTime.Now // Puedes incluir cualquier dato relevante aquí
                };
                return Request.CreateResponse(HttpStatusCode.InternalServerError, errorResponse);
            }
        }
        [System.Web.Http.HttpGet]  
        public HttpResponseMessage test()
        {
            string Mensaje = string.Empty;
            try
            {
                Mensaje= "Servicio de Marcacion Activo";
                var response = new
                {
                    Success = true,
                    Message = Mensaje,
                    Date = DateTime.Now // Puedes incluir cualquier dato relevante aquí
                };
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    Success = false,
                    Message = ex.Message,
                    Date = DateTime.Now // Puedes incluir cualquier dato relevante aquí
                };
                return Request.CreateResponse(HttpStatusCode.InternalServerError, errorResponse);
            }
        }
    }
}
