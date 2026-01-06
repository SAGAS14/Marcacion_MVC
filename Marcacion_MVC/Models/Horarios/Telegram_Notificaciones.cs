using Marcacion_MVC.Models.ContextBD;
using Marcacion_MVC.Models.Services.Telegram;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Marcacion_MVC.Models.Horarios
{
    public class Telegram_Notificaciones
    {
        QuerryBD _db = new QuerryBD();
        public async Task<string> CrearMensaje(string Sucursal, string Semana)
        {
            bool enviar = false;
            Send_Telegram Send_SMS = new Send_Telegram();
            var Horarios = _db.ListarEmpleDiario(Sucursal, Semana);
            foreach (var item in Horarios.Where(x=>x.Notificar ))
            {
                DateTime FechaInicial = new DateTime();
                DateTime FechaFinal = new DateTime();
                FechaInicial = item.horarioAsignados.Select(x => x.Fecha).First();
                FechaFinal = item.horarioAsignados.Select(x => x.Fecha).Last(); 
                string Mensaje = $"Hola {item.Nombre.Substring(0,item.Nombre.IndexOf(' ')).ToUpperInvariant()}, te comparto el horario del \n{FechaInicial.ToShortDateString()} al {FechaFinal.ToShortDateString()} \n\n";
                foreach (var dias in item.horarioAsignados.Where(x=>x.Notificado==false))
                {
                    DateTime Horaini = DateTime.Today.Add(dias.HoraInicio); 
                    DateTime HoraFin = DateTime.Today.Add(dias.HoraFinal);
                    if (dias.DiaLibro>0 || dias.Id_Horario==0)
                        Mensaje += $"Día {dias.Fecha.ToString("dddd")}: Dia Libre\n\n"; 
                    else if (dias.MedioDia>0)
                        Mensaje += $"Día {dias.Fecha.ToString("dddd")}: {Horaini.ToString("hh:mm tt")} a {HoraFin.ToString("hh:mm tt")}\n\n";
                    else
                        Mensaje += $"Día {dias.Fecha.ToString("dddd")}: {Horaini.ToString("hh:mm tt")} a {HoraFin.ToString("hh:mm tt")}\nTiempo de descanso: {dias.TiempoDescanso.TotalMinutes} minutos\n\n";
                    enviar = true;
                }
                Mensaje += $"**Nota:** Por favor marcar en el horario establecido";
                if (enviar)
                {
                    await Send_SMS.EnviarMensaje(item.ChatID, Mensaje);
                    _db.MarcarHorarioEnviado(item.nkey, Semana);
                } 
            }
            return Sucursal + Semana;
        }
        public async Task<string> NotificarTraslado(string Sucursal, string Fecha,string cod_Empleado)
        {
            Send_Telegram Send_SMS = new Send_Telegram();
            var Empleado = _db.GetListPersonal(Sucursal, cod_Empleado);
            string Mensaje = $"Hola ";
            
            Mensaje += $"**Nota:** Por favor marcar en el horario establecido";
            await Send_SMS.EnviarMensaje(cod_Empleado, Mensaje);
             
            return Sucursal;
        } 
        public async Task<string> NotificacionPersonalizada(string Sucursal, string cod_Empleado, string Mensaje)
        {
            Send_Telegram Send_SMS = new Send_Telegram();
            var Empleado = _db.GetListPersonal(Sucursal, cod_Empleado);
             
            Mensaje += $"**Nota:** Por favor marcar en el horario establecido";
            await Send_SMS.EnviarMensaje("", Mensaje);

            return Sucursal;
        }

    }
}