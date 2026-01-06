using Antlr.Runtime.Misc;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2010.Excel;
using Marcacion_MVC.Models.Areas;
using Marcacion_MVC.Models.Helpers;
using Marcacion_MVC.Models.Historico;
using Marcacion_MVC.Models.Horarios;
using Marcacion_MVC.Models.Notificaciones;
using Marcacion_MVC.Models.Personal;
using Marcacion_MVC.Models.Services.Telegram;
using Marcacion_MVC.Models.Sucursales;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Services.Description;
using Telegram.BotAPI.AvailableTypes;

namespace Marcacion_MVC.Models.ContextBD
{
    public class QuerryBD
    {
        ConexionBD _con = new ConexionBD();
        public List<Modal_Sucursales> GetSucursal(out string Mensaje, string user)
        {
            var lstSucur = new List<Modal_Sucursales>();
            try
            {
                var conection = _con.connectionCentral(out Mensaje);
                if (Mensaje == "")
                {
                    conection.Open();
                    string Querry = "EXEC [dbo].[spGETLocationUser] @User";
                    SqlCommand cmd = new SqlCommand(Querry, conection);
                    cmd.Parameters.AddWithValue("@User", user);
                    SqlDataReader read = cmd.ExecuteReader();
                    while (read.Read())
                    {
                        lstSucur.Add(new Modal_Sucursales
                        {
                            No = read["LocationCode"].ToString() == "ALL" ? "0" : read["LocationCode"].ToString(),
                            Sucursal = read["LocationCode"].ToString() == "ALL" ? "OFICINA" : read["LocationCode"].ToString(),
                        });
                    }
                    conection.Close();
                }
            }
            catch (Exception ex)
            {
                Mensaje = "Error-" + ex.Message;
            }

            return lstSucur;
        }

        internal string RegistrarHorario(string sucursal, string horaInicio, string horaFinal, string tipoJornada, string Usuario)
        {
            string querry = "exec gvp.Marcacion_AgregarHorario @Suc,@hInicio,@hFinal,@Tipo,@User";
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@Suc", sucursal);
            cmd.Parameters.AddWithValue("@hInicio", horaInicio);
            cmd.Parameters.AddWithValue("@hFinal", horaFinal);
            cmd.Parameters.AddWithValue("@Tipo", tipoJornada);
            cmd.Parameters.AddWithValue("@User", Usuario);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                Mensaje = read["Mensaje"].ToString();
            }
            con.Close();
            return Mensaje;
        }

        public List<Model_Horarios> listarHorarios(string Sucursal, int nkey)
        {
            var lista = new List<Model_Horarios>();
            string querry = "exec gvp.Marcacion_MostrarHorarios @Sucursal, @nkey";
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@Sucursal", Sucursal);
            cmd.Parameters.AddWithValue("@nkey", nkey);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                lista.Add(new Model_Horarios
                {
                    nkey = (int)read["nkey"],
                    HoraInicio = (TimeSpan)read["HoraInicio"],
                    HoraFinal = (TimeSpan)read["HoraFinal"],
                    TiempoDescanso = (TimeSpan)read["TiempoDescanso"],
                    CantidadHoras = (decimal)read["CantidadHoras"],
                    RestarTiempoDescanso = (bool)read["RestarDescanso"],
                    Jornada = read["Tipo"].ToString(),
                    Estado = read["Estado"].ToString(),
                    Sucursal = read["Sucursal"].ToString()
                });

            }
            con.Close();
            return lista;
        }
        public List<DiaSemana> ListarDias()
        {
            var lista = new List<DiaSemana>();
            lista.Add(new DiaSemana { No = 1, Dia = "LUNES" });
            lista.Add(new DiaSemana { No = 2, Dia = "MARTES" });
            lista.Add(new DiaSemana { No = 3, Dia = "MIERCOLES" });
            lista.Add(new DiaSemana { No = 4, Dia = "JUEVES" });
            lista.Add(new DiaSemana { No = 5, Dia = "VIERNES" });
            lista.Add(new DiaSemana { No = 6, Dia = "SABADO" });
            lista.Add(new DiaSemana { No = 7, Dia = "DOMINGO" });

            return lista;
        }

        internal bool ActualizarUsuario(string nkey, string chatID)
        {
            bool Result = false;
            string querry = "update gvp.Marcacion_Empleados set ChatID =@chatID, Notificar=1 where nkey =@nkey";
            SqlConnection con = _con.connectionCentral(out string xMensaje);
            con.Open();
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@nkey", nkey);
            cmd.Parameters.AddWithValue("@chatID", chatID);
            int i = cmd.ExecuteNonQuery();
            if (i > 0)
                Result = true;
            return Result;
        }

        internal void GuardarHorarioDiario(List<Modal_AsignacionDiario> emp)
        {
            foreach (var item in emp)
            {
                int id = item.ID;
                string semana = item.Semana;
                string sucursal = item.Sucursal;
                foreach (var horarios in item.Horarios)
                {
                    SqlConnection con = _con.connectionCentral(out string xMensaje);
                    con.Open();
                    string querry = "exec gvp.Marcacion_ActualizarHorarioDiario @id,@semana,@sucursal,@fecha,@idHorario";
                    SqlCommand cmd = new SqlCommand(querry, con);
                    cmd.Parameters.AddWithValue("@id", item.ID);
                    cmd.Parameters.AddWithValue("@semana", item.Semana);
                    cmd.Parameters.AddWithValue("@sucursal", item.Sucursal);
                    cmd.Parameters.AddWithValue("@fecha", horarios.Fecha.ToString("yyyy/MM/dd"));
                    string hor = horarios.IdHorario == null ? "0" : horarios.IdHorario;
                    cmd.Parameters.AddWithValue("@idHorario", hor);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

        }

        internal void EditarDiasEmpleados(List<DatosPersonal> emp)
        {
            foreach (var item in emp)
            {
                string querry = "exec gvp.Marcacion_ActDiaLibreEmpleado @prmID,@prmDiaLibre,@prmMedioDia";
                SqlConnection con = _con.connectionCentral(out string xMensaje);
                con.Open();
                SqlCommand cmd = new SqlCommand(querry, con);
                cmd.Parameters.AddWithValue("@prmID", item.ID);
                cmd.Parameters.AddWithValue("@prmDiaLibre", item.DiaLibre);
                cmd.Parameters.AddWithValue("@prmMedioDia", item.MedioDia);
                cmd.ExecuteNonQuery();
            }
        }

        internal bool verificarChatID(string IdMessage, string IdChatId, string Mensaje)
        {
            bool enviar = false;
            string querry = "exec gvp.Marcacion_InsertWebhook @IdMessage,@ChatId,@Texto";
            SqlConnection con = _con.connectionCentral(out string xMensaje);
            con.Open();
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@IdMessage", IdMessage);
            cmd.Parameters.AddWithValue("@ChatId", IdChatId);
            cmd.Parameters.AddWithValue("@Texto", Mensaje);
            SqlDataReader read = cmd.ExecuteReader();
            if (read.Read())
            {
                enviar = (bool)read["Enviar"];
            }
            return enviar;
        }

        public List<Modal_ListaEmpHorario> ListarEmpleSemanal(string Sucursal, string semana)
        {
            var lista = new List<Modal_ListaEmpHorario>();

            string querry = "exec gvp.Marcacion_ListarHorario @Sucursal, @Semana, @tipo";
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@Sucursal", Sucursal);
            cmd.Parameters.AddWithValue("@Semana", semana);
            cmd.Parameters.AddWithValue("@tipo", 1);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                lista.Add(new Modal_ListaEmpHorario
                {
                    nkey = (int)read["nkey"],
                    Nombre = read["Empleado"].ToString(),
                    Codigo_Asist = read["Asistencia_Cod"].ToString(),
                    Cargo = read["Cargo"].ToString(),
                    Puesto = read["Tipo"].ToString(),
                    Sucursal = read["Sucursal"].ToString(),
                    Id_Horario = (int)read["Id_Horario"],
                    Id_MedioDia = (int)read["IdMedioDia"],
                    DiaLibre = (int)read["DiaLibre"],
                    MedioDia = (int)read["MedioDia"],
                    HoraInicio = (TimeSpan)read["HoraInicio"],
                    HoraFinal = (TimeSpan)read["HoraFinal"],
                });

            }
            con.Close();

            return lista;
        }

        public List<Modal_ListEmpleaDiario> ListarEmpleDiario(string Sucursal, string semana)
        {
            var empleadoDictionary = new Dictionary<int, Modal_ListEmpleaDiario>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            string Querry = "exec gvp.Marcacion_ListarHorario @Sucursal,@Semana,2";
            var lst = new List<Modal_ListEmpleaDiario>();
            con.Open();
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@Sucursal", Sucursal);
            cmd.Parameters.AddWithValue("@Semana", semana);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                int nkey = Convert.ToInt32(read["nkey"]);

                // Verifica si ya existe un empleado con este nkey en el diccionario
                if (!empleadoDictionary.ContainsKey(nkey))
                {
                    // Si no existe, crea una nueva instancia de Modal_ListEmpleaDiario para el empleado
                    var empleado = new Modal_ListEmpleaDiario
                    {
                        nkey = nkey,
                        Nombre = read["Empleado"].ToString(),
                        Asiste_Code = read["Asistencia_Cod"].ToString(),
                        Sucursal = read["Sucursal"].ToString(),
                        Puesto = read["Tipo"].ToString(),
                        ChatID = read["ChatID"].ToString(),
                        Notificar = (bool)read["Notificar"],
                        horarioAsignados = new List<horarioAsignado>()
                    };

                    // Agrega el empleado al diccionario y a la lista principal
                    empleadoDictionary.Add(nkey, empleado);
                    lst.Add(empleado);
                }

                // Crea una instancia de horarioAsignado para cada registro y agrégalo a la lista de horarioAsignados del empleado
                var horario = new horarioAsignado
                {
                    Fecha = Convert.ToDateTime(read["FechaHorario"]),
                    Id_Horario = Convert.ToInt32(read["Id_Horario"]),
                    DiaLibro = Convert.ToInt32(read["DiaLibre"]),
                    MedioDia = Convert.ToInt32(read["MedioDia"]),
                    HoraInicio = TimeSpan.Parse(read["HoraInicio"].ToString()),
                    HoraFinal = TimeSpan.Parse(read["HoraFinal"].ToString()),
                    TiempoDescanso = TimeSpan.Parse(read["TiempoDescanso"].ToString()),
                    RestarDescanso = (bool)read["RestarDescanso"],
                    Notificado = (bool)read["Notificado"]
                };

                empleadoDictionary[nkey].horarioAsignados.Add(horario);
            }
            con.Close();
            return lst;
        }
        static DateTime ObtnerDiasSemana(int year, int weekOfYear)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            DateTime fechaPrimerDia = jan1.AddDays((weekOfYear - 1) * 7 - (int)jan1.DayOfWeek + (int)DayOfWeek.Monday);
            return fechaPrimerDia;
        }
        internal int VerificarHorario8Horas()
        {
            int nkey = 0;
            string querry = "gvp.Marcacion_Dia8Horas";
            SqlConnection con = _con.connectionCentral(out string xMensaje);
            con.Open();
            SqlCommand cmd = new SqlCommand(querry, con);
            SqlDataReader read = cmd.ExecuteReader();
            if (read.Read())
            {
                nkey = (int)read["nkey"];
            }
            return nkey;
        }
        public string GuardarHorarioSemanal(List<Modal_Asignacion> model,string User)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);

            int numeroSemana = int.Parse(model.Select(x => x.Semana).First().Substring(6));
            int año = int.Parse(model.Select(x => x.Semana).First().Substring(0, 4)); // El año al que pertenece la semana

            // Obtener el primer día de la semana
            DateTime primerDiaDeLaSemana = ObtnerDiasSemana(año, numeroSemana);
            List<DateTime> diasDeLaSemana = new List<DateTime>();
            // Mostrar los días de la semana
            for (int i = 0; i < 7; i++)
            {
                DateTime dia = primerDiaDeLaSemana.AddDays(i);
                diasDeLaSemana.Add(dia);
            }
            foreach (var item in model.Where(x=>x.Horario!= 0 || x.IdCuatroHora!=0))
            {
                int dl = 0;
                int md = 0;
                foreach (var Dias in diasDeLaSemana)
                {
                    dl++;
                    md++;
                    con.Open();
                    string Querry = "exec gvp.Marcacion_InsertarHorario @Semana,@Sucursal,@Fecha,@IdHorario,@IdEmplea,@DiaLibre,@CuatroHoras,@IdCuatro,@User";
                    SqlCommand cmd = new SqlCommand(Querry, con);
                    cmd.Parameters.AddWithValue("@Semana", item.Semana);
                    cmd.Parameters.AddWithValue("@Sucursal", item.Sucursal);
                    cmd.Parameters.AddWithValue("@Fecha", Dias.ToShortDateString());

                    //cmd.Parameters.AddWithValue("@IdHorario", item.Horario);
                    cmd.Parameters.AddWithValue("@IdEmplea", item.ID);
                    if (item.Sucursal == "0" && dl > 5)
                        cmd.Parameters.AddWithValue("@IdHorario", 0);
                    else
                    {
                        if (dl == 5 && item.Sucursal == "0")
                        {
                            int idhora = VerificarHorario8Horas();
                            cmd.Parameters.AddWithValue("@IdHorario", idhora);

                        }
                        else
                            cmd.Parameters.AddWithValue("@IdHorario", item.Horario);
                    }


                    if (item.CuatroHoras == md && item.Sucursal != "0")
                    {
                        cmd.Parameters.AddWithValue("@IdCuatro", item.IdCuatroHora);
                        cmd.Parameters.AddWithValue("@CuatroHoras", item.IdCuatroHora==0?0:item.CuatroHoras);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@IdCuatro", 0);
                        cmd.Parameters.AddWithValue("@CuatroHoras", 0);
                    }
                    if (item.DiaLibre == dl && item.Sucursal != "0")
                        cmd.Parameters.AddWithValue("@DiaLibre", item.DiaLibre);
                    else
                        cmd.Parameters.AddWithValue("@DiaLibre", 0);
                    cmd.Parameters.AddWithValue("@User", User);
                    cmd.ExecuteReader();
                    con.Close();
                }
            }


            return "Exito- Registro de horario exitoso";
        }

        public List<Modal_Personal> GetListPersonal(string Sucursal, string ID)
        {
            var lst = new List<Modal_Personal>();
            string querry = "exec gvp.Marcacion_ListarEmpleados @Sucursal, @ID";
            SqlConnection con = _con.connectionCentral(out string Mensaje);
             
            Ping ping = new Ping();
            if (ping.Send(con.DataSource.ToString(), 500).Status == IPStatus.Success)
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(querry, con);
                cmd.Parameters.AddWithValue("@Sucursal", Sucursal);
                cmd.Parameters.AddWithValue("@ID", ID);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Modal_Personal marcacionUsuario = new Modal_Personal
                    {
                        NKey = (int)reader["nkey"],
                        Empresa = reader["Empresa"].ToString(),
                        Nombre = reader["Nombre"].ToString(),
                        Apellido = reader["Apellido"].ToString(),
                        Cargo = reader["Cargo"].ToString(),
                        AsistenciaCod = reader["Asistencia_Cod"].ToString(),
                        AsistenciaContra = reader["Asistencia_Contra"].ToString(),
                        TipoDocumento = reader["TipoDocumento"].ToString(),
                        NumDocumento = reader["NumDocumento"].ToString(),
                        Sucursal = reader["Sucursal"].ToString(),
                        Area = reader["Area"].ToString(),
                        Tipo = reader["Tipo"].ToString(),
                        Telefono = reader["Telefono"].ToString(),
                        ChatID = reader["ChatID"].ToString(),
                        Usuario = reader["UserDominio"].ToString(),
                        Notificar = Convert.ToBoolean(reader["Notificar"]),
                        HorasExtras = Convert.ToBoolean(reader["AplicaHorasExtras"]),
                        MedioDiaDef = (int)reader["MedioDiaDef"],
                        DiaLibreDef = (int)reader["DiaLibreDef"],
                        Activo = Convert.ToBoolean(reader["Activo"]),
                        AreaName = reader["AreaName"].ToString(),
                        DuiGerente = reader["DuiGerente"].ToString(),
                        ID_VRH = (int)reader["ID_VRH"],
                    };
                    lst.Add(marcacionUsuario);
                }
            }
            return lst; 
        }

        internal List<Modal_Areas> GetAreas(int id)
        {
            // int id =0  para mostrar todas las areas
            var lst = new List<Modal_Areas>();
            string querry = "exec gvp.Marcacion_MostrarAreas @nkey";
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@nkey", id);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Modal_Areas marcacionUsuario = new Modal_Areas
                {
                    id = (int)reader["nkey"],
                    Nombre = reader["Nombre"].ToString(),
                    DuiGerente = reader["DuiGerente"].ToString(),
                    Gerente = reader["Gerente"].ToString(),
                    Estado = Convert.ToBoolean(reader["Estado"])
                };
                lst.Add(marcacionUsuario);
            }
            return lst;
        }

        internal string updateArea(int id, string nombre, int estado, string gerente)
        {
            string querry = "EXEC gvp.Marcacion_ActualizarArea @Nombre, @Estado,@DuiGerente,@id";
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@Estado", estado);
            cmd.Parameters.AddWithValue("@DuiGerente", gerente);
            int i = cmd.ExecuteNonQuery();
            con.Close();
            return "Exito- Actualizacion correcta";
        }
        internal string getUserLogin(string Id)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "exec GVPCFG.gvp.LoginGlobal_getSession @Id";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@Id", Id);
            SqlDataReader read = cmd.ExecuteReader();
            string user = "";
            while (read.Read())
            {
                user = read["Usuario"].ToString();
            }
            con.Close();
            return user;
        }

        internal string EditarEmpleado(Modal_Personal empleado)
        {
            string xMensaje = string.Empty;
            string querry = "exec gvp.Marcacion_EditarEmpleado @Nombre,@Apellido,@TipoDocumento,@NumDocumento,@Sucursal,@area,@Tipo,@Telefono,@ChatID,@Notificar,@Activo,@HorasExtras,@ID_VRH,@id,@Usuario";
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@Nombre", empleado.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", empleado.Apellido);
            cmd.Parameters.AddWithValue("@TipoDocumento", empleado.TipoDocumento);
            cmd.Parameters.AddWithValue("@Sucursal", empleado.Sucursal);
            cmd.Parameters.AddWithValue("@NumDocumento", empleado.NumDocumento);
            cmd.Parameters.AddWithValue("@area", empleado.Area);
            cmd.Parameters.AddWithValue("@Tipo", empleado.Tipo == "null" ? "0" : empleado.Tipo);
            cmd.Parameters.AddWithValue("@Telefono", empleado.Telefono);
            cmd.Parameters.AddWithValue("@ChatID", empleado.ChatID);
            cmd.Parameters.AddWithValue("@Notificar", empleado.Notificar == true ? 1 : 0);
            cmd.Parameters.AddWithValue("@Activo", empleado.Activo == true ? 1 : 0);
            cmd.Parameters.AddWithValue("@HorasExtras", empleado.HorasExtras == true ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", empleado.NKey);
            cmd.Parameters.AddWithValue("@ID_VRH", empleado.ID_VRH);
            cmd.Parameters.AddWithValue("@Usuario", empleado.Usuario.Trim().ToUpper());
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                xMensaje = read["Mensaje"].ToString();
            }
            con.Close();
            return xMensaje;
        }

        internal string GuardarEmpleados(Modal_Personal empleado)
        {
            string Mensaje = string.Empty;
            SqlConnection con = _con.connectionCentral(out Mensaje);

            string Querry = "exec gvp.Marcacion_CrearEmpleado @Empresa,@Nombre,@Apellido,@TipoDocumento,@NumDocumento,@Sucursal,@Area,@Tipo,@Telefono,@Activo,@Usuario";
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = Querry;
            cmd.Connection = con;
            cmd.Parameters.AddWithValue("@Empresa", empleado.Empresa);
            cmd.Parameters.AddWithValue("@Nombre", empleado.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", empleado.Apellido);
            cmd.Parameters.AddWithValue("@TipoDocumento", empleado.TipoDocumento);
            cmd.Parameters.AddWithValue("@NumDocumento", empleado.NumDocumento);
            cmd.Parameters.AddWithValue("@Sucursal", empleado.Sucursal);
            cmd.Parameters.AddWithValue("@Area", empleado.Area == null ? "" : empleado.Area);
            cmd.Parameters.AddWithValue("@Tipo", empleado.Tipo==null?"0":empleado.Tipo);
            cmd.Parameters.AddWithValue("@Telefono", empleado.Telefono == null ? "" : empleado.Telefono);
            cmd.Parameters.AddWithValue("@Activo", 1);
            cmd.Parameters.AddWithValue("@Usuario", empleado.Usuario == null ? "" : empleado.Usuario);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                Mensaje = read["Mensaje"].ToString();
            }
            con.Close();
            return Mensaje;
        }

        internal string EditarHorario(int idhorario, int accion, out string Sucursal)
        {
            string Mensaje = string.Empty;
            Sucursal = string.Empty;
            SqlConnection con = _con.connectionCentral(out Mensaje);

            string Querry = "exec gvp.Marcacion_ActualizarHorario @nkey, @Accion";
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = Querry;
            cmd.Connection = con;
            cmd.Parameters.AddWithValue("@Accion", accion);
            cmd.Parameters.AddWithValue("@nkey", idhorario);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                Sucursal = read["Sucursal"].ToString();
            }
            con.Close();
            return Mensaje;
        }
        internal List<SucursalesCS> ListSucursales()
        {
            string Mensaje = string.Empty;
            SqlConnection con = _con.connectionCentral(out Mensaje);

            List<SucursalesCS> listaHorarios = new List<SucursalesCS>();
            string Querry = "SELECT * FROM [GVPCFG].[gvp].[Marcacion_SucursalesHorarios]";
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = Querry;
            cmd.Connection = con;
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                // Crear una instancia de HorarioSucursal y asignar valores desde el SqlDataReader
                SucursalesCS horario = new SucursalesCS
                {
                    NKey = Convert.ToInt32(reader["nkey"]),
                    Sucursal = Convert.ToString(reader["Sucursal"]),
                    Referencia = Convert.ToString(reader["Refencia"]),
                    LunesInicio = TimeSpan.Parse(Convert.ToString(reader["LunesInicio"])),
                    LunesCierre = TimeSpan.Parse(Convert.ToString(reader["LunesCierre"])),
                    MartesInicio = TimeSpan.Parse(Convert.ToString(reader["MartesInicio"])),
                    MartesCierre = TimeSpan.Parse(Convert.ToString(reader["MartesCierre"])),
                    MiercolesInicio = TimeSpan.Parse(Convert.ToString(reader["MiercolesInicio"])),
                    MiercolesCierre = TimeSpan.Parse(Convert.ToString(reader["MiercolesCierre"])),
                    JuevesInicio = TimeSpan.Parse(Convert.ToString(reader["JuevesInicio"])),
                    JuevesCierre = TimeSpan.Parse(Convert.ToString(reader["JuevesCierre"])),
                    ViernesInicio = TimeSpan.Parse(Convert.ToString(reader["ViernesInicio"])),
                    ViernesCierre = TimeSpan.Parse(Convert.ToString(reader["ViernesCierre"])),
                    SabadoInicio = TimeSpan.Parse(Convert.ToString(reader["SabadoInicio"])),
                    SabadoCierre = TimeSpan.Parse(Convert.ToString(reader["SabadoCierre"])),
                    DomingoInicio = TimeSpan.Parse(Convert.ToString(reader["DomingoInicio"])),
                    DomingoCierre = TimeSpan.Parse(Convert.ToString(reader["DomingoCierre"])),
                    Estado = (bool)reader["Estado"],
                    HorasNoc = (bool)reader["AplicaHorasNocturnas"]
                };

                // Agregar el objeto 'horario' a la lista
                listaHorarios.Add(horario);
            }
            con.Close();
            return listaHorarios;

        }

        internal string Marcar(string usuario, string pass)
        {

            SqlConnection con = _con.connectionCentral(out string Mensaje);
            Ping ping = new Ping();
            string user = "";
            if (ping.Send(con.DataSource.ToString(), 10000).Status == IPStatus.Success)
            {
                con.Open();
                string Querry = "exec gvp.Marcacion_MarcarAsistencia @usuario,@pass";
                SqlCommand cmd = new SqlCommand(Querry, con);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@pass", pass);
                SqlDataReader read = cmd.ExecuteReader();
                while (read.Read())
                {
                    user = read["Mensaje"].ToString();
                }
                con.Close();
            }
            else
                user = "Error- No tenemos conexión con el servidor para realizar la marcación, Intente más tarde";
            return user;
        }
        public List<MovMarcacion> ListMovMarcaciones(string Sucursal, string FechaIni, string FechaFin, string CodAsist)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "exec gvp.Marcacion_rptMarcacion @Sucursal,@FechaIni, @FechaFin,@CodAsist, @tipoReport";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@Sucursal", Sucursal);
            cmd.Parameters.AddWithValue("@FechaIni", FechaIni);
            cmd.Parameters.AddWithValue("@FechaFin", FechaFin);
            cmd.Parameters.AddWithValue("@CodAsist", CodAsist);
            cmd.Parameters.AddWithValue("@tipoReport", 1);
            SqlDataReader reader = cmd.ExecuteReader();
            List<MovMarcacion> listaMovimientos = new List<MovMarcacion>();
            while (reader.Read())
            {
                MovMarcacion movimiento = new MovMarcacion
                {
                    MovAsistencia = Convert.ToInt32(reader["movAsist"]),
                    SucursalDepartamento = Convert.ToString(reader["Suc/Dep"]),
                    CodAsit = Convert.ToString(reader["Asistencia_Cod"]),
                    Nombre = Convert.ToString(reader["Nombre"]),
                    Apellido = Convert.ToString(reader["Apellido"]),
                    FechaMarcacion = (DateTime)reader["FechaMarcacion"],
                    HoraInicioDefecto = TimeSpan.Parse(Convert.ToString(reader["HoraIniDef"])),
                    HoraInicio = TimeSpan.Parse(Convert.ToString(reader["HoraInicio"])),
                    HoraInicioComida = TimeSpan.Parse(Convert.ToString(reader["HoraIniComida"])),
                    HoraFinComida = TimeSpan.Parse(Convert.ToString(reader["HoraFinComida"])),
                    HoraFin = TimeSpan.Parse(Convert.ToString(reader["HoraFin"])),
                    HoraFinDefecto = TimeSpan.Parse(Convert.ToString(reader["HoraFinDef"])),
                    Comentario = Convert.ToString(reader["Comentario"])
                };

                // Agregar el objeto 'movimiento' a la lista
                listaMovimientos.Add(movimiento);
            }
            con.Close();

            return listaMovimientos;
        }

        internal List<LlegadasTarde> ListMovMarcacionesTardia(string sucursal, string fechaIni, string fechaFin, string CodAsist)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "exec gvp.Marcacion_RptLlegadasTardia @Sucursal,@FechaIni, @FechaFin,@CodAsist";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
            cmd.Parameters.AddWithValue("@FechaIni", fechaIni);
            cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
            cmd.Parameters.AddWithValue("@CodAsist", CodAsist);
            SqlDataReader reader = cmd.ExecuteReader();

            List<LlegadasTarde> listaMovimientos = new List<LlegadasTarde>();
            while (reader.Read())
            {
                LlegadasTarde movimiento = new LlegadasTarde
                {
                    MovAsist = Convert.ToInt32(reader["movAsist"]),
                    SucursalDepartamento = Convert.ToString(reader["Suc/Dep"]),
                    CodAsit = Convert.ToString(reader["CodAsit"]),
                    Nombre = Convert.ToString(reader["Nombre"]),
                    Apellido = Convert.ToString(reader["Apellido"]),
                    FechaMarcacion = Convert.ToDateTime(reader["FechaMarcacion"]),
                    HoraIniDef = TimeSpan.Parse(Convert.ToString(reader["HoraIniDef"])),
                    HoraInicio = TimeSpan.Parse(Convert.ToString(reader["HoraInicio"])),
                    HoraFin = TimeSpan.Parse(Convert.ToString(reader["HoraFin"])),
                    HoraFinDef = TimeSpan.Parse(Convert.ToString(reader["HoraFinDef"])),
                    TiempoTarde = TimeSpan.Parse(Convert.ToString(reader["TiempoTarde"])),
                    Comentario = Convert.ToString(reader["Comentario"])
                };

                // Agregar el objeto 'movimiento' a la lista
                listaMovimientos.Add(movimiento);
            }
            con.Close();

            return listaMovimientos;
        }

        internal List<Nocturnas> ListMovMarcacionesNocturnas(string sucursal, string fechaIni, string fechaFin, string CodAsist)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "exec gvp.Marcacion_RptHorasNocturnas @Sucursal,@FechaIni, @FechaFin,@CodAsist";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
            cmd.Parameters.AddWithValue("@FechaIni", fechaIni);
            cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
            cmd.Parameters.AddWithValue("@CodAsist", CodAsist);
            SqlDataReader reader = cmd.ExecuteReader();

            var oObjNotucturnas = new List<Nocturnas>();
            while (reader.Read())
            {
                Nocturnas movimiento = new Nocturnas
                {
                    EmpleadoId = reader["Empleado_id"].ToString(),
                    Nombre = Convert.ToString(reader["Nombre"]),
                    EntraFecha = Convert.ToDateTime(reader["Entra_fecha"]),
                    SalidaHora = TimeSpan.Parse(Convert.ToString(reader["Salida_hora"])),
                    Comentario = Convert.ToString(reader["Comentario"]),
                    NKey = Convert.ToInt32(reader["nkey"]),
                    EntraHoraSugerida = TimeSpan.Parse(Convert.ToString(reader["Entra_hora_sugerida"])),
                    Nocturnidad = (TimeSpan)reader["Nocturnidad"],
                    DepartamentoId = Convert.ToString(reader["dpto"]),
                    Aplica = (bool)reader["AplicaNocturnidad"],
                    NombreDepartamento = Convert.ToString(reader["namedpto"]),
                    ID_VRH = Convert.ToInt32(reader["ID_VRH"]),
                };
                // Agregar el objeto 'movimiento' a la lista
                oObjNotucturnas.Add(movimiento);
            }
            con.Close();

            return oObjNotucturnas;
        }
        public List<Alertas> ListaAlertas()
        {
            var oListAlert = new List<Alertas>();
            try
            {

                SqlConnection con = _con.connectionCentral(out string Mensaje);
                Ping ping = new Ping();
                if (ping.Send(con.DataSource.ToString(), 500).Status == IPStatus.Success)
                {
                    con.Open();
                    string Querry = "exec gvp.Marcacion_Notificaciones";
                    SqlCommand cmd = new SqlCommand(Querry, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Alertas alerts = new Alertas
                        {
                            CantNoti = (int)reader["Total"],
                            ID = (int)reader["nkey"],
                            Mensaje = reader["Notificacion"].ToString()
                        };
                        // Agregar el objeto 'movimiento' a la lista
                        oListAlert.Add(alerts);
                    }
                    con.Close();
                }
                return oListAlert;
            }
            catch (Exception ex)
            { 
                return oListAlert;
            }
        }
        internal string AgregarComentario(int InvMov,string Comentario, string User,string Tipo)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = string.Empty;
            if (Tipo=="1")
                Querry = "exec gvp.Marcacion_Justificar @MovAsist,@Comentario, @User";
            else
                Querry = "exec gvp.Marcacion_JustificarFallada @MovAsist,@Comentario, @User";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@MovAsist", InvMov);
            cmd.Parameters.AddWithValue("@Comentario", Comentario);
            cmd.Parameters.AddWithValue("@User", User);
            SqlDataReader read = cmd.ExecuteReader();
            string user = "";
            while (read.Read())
            {
                user = read["Mensaje"].ToString();
            }
            con.Close();
            return user;

        }

        internal List<string> LstarDepSuc(string usuario, int tipo)
        {
            List<string> strings = new List<string>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "EXEC gvp.Marcacion_MostrarDepSucAsignada @User,@tipo";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@User", usuario);
            cmd.Parameters.AddWithValue("@tipo", tipo);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                strings.Add(read["Sucursal"].ToString());
            }
            con.Close();
            return strings;
        }

        internal List<Contactos> ListarContactos(string user)
        {
            var ListContact = new List<Contactos>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "EXEC gvp.Marcacion_ListaContactos @User";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@User", user);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                ListContact.Add(new Contactos
                {
                    Nombre = read["Nombre"].ToString(),
                    Mensaje = read["Mensaje"].ToString(),
                    ChatID = read["ChatID"].ToString(),
                    SucDep = read["Suc/Dep"].ToString(),
                });
            }
            con.Close();
            return ListContact;
        }
        internal List<Contactos> ListarContactosAreas(string user)
        {
            var ListContact = new List<Contactos>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "EXEC gvp.Marcacion_ListaContactosAreas @User";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@User", user);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                ListContact.Add(new Contactos
                {
                    SucDep = read["Suc/Dep"].ToString(),
                });
            }
            con.Close();
            return ListContact;
        }

        internal List<MensajariaClass> listarMensajes(string id)
        {
            var Mensajes = new List<MensajariaClass>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "EXEC gvp.Marcacion_GetMensajesContact @id";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                Mensajes.Add(new MensajariaClass
                {
                    nombre = read["Nombre"].ToString(),
                    chatID = read["ChatID"].ToString(),
                    sendChatID = read["sendChatID"].ToString(),
                    Mensaje = read["Mensaje"].ToString(),
                    fecha = read["fecha"].ToString()
                });
            }
            con.Close();
            return Mensajes;
        }
        internal List<EmpleadosAreas> listarEmpleadosAreas(string id)
        {
            var Empleados = new List<EmpleadosAreas>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "EXEC gvp.Marcacion_ListarEmpleadosArea @id";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                Empleados.Add(new EmpleadosAreas
                {
                    AreaNombre = read["areaNombre"].ToString(),
                    AreaID = read["AreaID"].ToString(),
                    NombreEmpleado = read["NombreEmpleado"].ToString(),
                    Notificar = read["Notificar"].ToString(),
                    ChatID = read["ChatID"].ToString()
                });
            }
            con.Close();
            return Empleados;
        }

        internal List<MensajariaClass> listarMensajesAreas(string id)
        {
            var Mensajes = new List<MensajariaClass>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "EXEC gvp.Marcacion_GetMensajeAreas @id";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                Mensajes.Add(new MensajariaClass
                {
                    nombre = read["areaNombre"].ToString(),
                    Mensaje = read["Mensaje"].ToString(),
                    fecha = read["FechaMensaje"].ToString()
                });
            }
            con.Close();
            return Mensajes;
        }

        internal void SaveMessage(string chatId, string mensaje, string user, string tipo)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "exec gvp.Marcacion_SaveMensaje @prmChatID,@prmMensaje, @User, @tipo";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@prmChatID", chatId);
            cmd.Parameters.AddWithValue("@prmMensaje", mensaje);
            cmd.Parameters.AddWithValue("@User", user);
            cmd.Parameters.AddWithValue("@tipo", tipo);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        internal Alertas ViewDetailsNoti(int id)
        {
            Alertas alertas = new Alertas();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "EXEC gvp.[Marcacion_ViewDetailsNoti] @id";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                alertas.ID = (int)read["nkey"];
                alertas.DepartName = read["DepartName"].ToString();
                alertas.Mensaje = read["msgNotificar"].ToString();
                alertas.CodeDep = read["CodeDep"].ToString();
                alertas.Nombre = read["Nombre"].ToString();
                alertas.fechaMarcacion = DateTime.Parse(read["FechaMarcacion"].ToString()).ToShortDateString();
                alertas.HoraInicio = DateTime.Parse(read["HoraInicio"].ToString()).ToShortTimeString();
                alertas.HoraFinal = DateTime.Parse(read["HoraFin"].ToString()).ToShortTimeString();
                alertas.HoraIniComida = DateTime.Parse(read["HoraIniComida"].ToString()).ToShortTimeString();
                alertas.HoraFinComida = DateTime.Parse(read["HoraFinComida"].ToString()).ToShortTimeString();
                alertas.HoraIniDef = DateTime.Parse(read["HoraIniDef"].ToString()).ToShortTimeString();
                alertas.HoraFinDef = DateTime.Parse(read["HoraFinDef"].ToString()).ToShortTimeString();
            }
            con.Close();
            return alertas;
        }

        internal string NotiRevisada(int id)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "update gvp.Marcacion_MovAsistencia set Revisado =1 where nkey =  @id";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
            return "Exito- Notificacion marcada como revisada";
        }

        internal string updateSucursal(SucursalesCS sucur)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "EXEC [gvp].[Marcacion_EditarHorariosSucursal] @prmNkey,@prmReferencia,@prmLunesIni,@prmLunesCie,@prmMartesIni,@prmMartesCie,@prmMiercolesIni,@prmMiercolesCie,@prmJuevesIni,@prmJuevesCie,@prmViernesIni,@prmViernesCie,@prmSabadoIni,@prmSabadoCie,@prmDomingoIni,@prmDomingoCie,@prmEstado,@prmHoraNoc";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@prmNkey", sucur.NKey);
            cmd.Parameters.AddWithValue("@prmReferencia", sucur.Referencia);
            cmd.Parameters.AddWithValue("@prmLunesIni", sucur.LunesInicio);
            cmd.Parameters.AddWithValue("@prmLunesCie", sucur.LunesCierre);
            cmd.Parameters.AddWithValue("@prmMartesIni", sucur.MartesInicio);
            cmd.Parameters.AddWithValue("@prmMartesCie", sucur.MartesCierre);
            cmd.Parameters.AddWithValue("@prmMiercolesIni", sucur.MiercolesInicio);
            cmd.Parameters.AddWithValue("@prmMiercolesCie", sucur.MiercolesCierre);
            cmd.Parameters.AddWithValue("@prmJuevesIni", sucur.JuevesInicio);
            cmd.Parameters.AddWithValue("@prmJuevesCie", sucur.JuevesCierre);
            cmd.Parameters.AddWithValue("@prmViernesIni", sucur.ViernesInicio);
            cmd.Parameters.AddWithValue("@prmViernesCie", sucur.ViernesCierre);
            cmd.Parameters.AddWithValue("@prmSabadoIni", sucur.SabadoInicio);
            cmd.Parameters.AddWithValue("@prmSabadoCie", sucur.SabadoCierre);
            cmd.Parameters.AddWithValue("@prmDomingoIni", sucur.DomingoInicio);
            cmd.Parameters.AddWithValue("@prmDomingoCie", sucur.DomingoCierre);
            cmd.Parameters.AddWithValue("@prmEstado", sucur.Estado);
            cmd.Parameters.AddWithValue("@prmHoraNoc", sucur.HorasNoc);
            cmd.ExecuteNonQuery();
            con.Close();
            return "Exito- Actualizacion Completa";
        }

        internal object SaveSucur(SucursalesCS sucur)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "exec gvp.Marcacion_CrearSuc @prmSuc,@prmReferencia,@prmLunesIni,@prmLunesCie,@prmMartesIni,@prmMartesCie,@prmMiercolesIni,@prmMiercolesCie,@prmJuevesIni,@prmJuevesCie,@prmViernesIni,@prmViernesCie,@prmSabadoIni,@prmSabadoCie,@prmDomingoIni,@prmDomingoCie,@prmEstado";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@prmSuc", sucur.Sucursal.ToUpper());
            cmd.Parameters.AddWithValue("@prmReferencia", sucur.Referencia.ToUpper());
            cmd.Parameters.AddWithValue("@prmLunesIni", sucur.LunesInicio);
            cmd.Parameters.AddWithValue("@prmLunesCie", sucur.LunesCierre);
            cmd.Parameters.AddWithValue("@prmMartesIni", sucur.MartesInicio);
            cmd.Parameters.AddWithValue("@prmMartesCie", sucur.MartesCierre);
            cmd.Parameters.AddWithValue("@prmMiercolesIni", sucur.MiercolesInicio);
            cmd.Parameters.AddWithValue("@prmMiercolesCie", sucur.MiercolesCierre);
            cmd.Parameters.AddWithValue("@prmJuevesIni", sucur.JuevesInicio);
            cmd.Parameters.AddWithValue("@prmJuevesCie", sucur.JuevesCierre);
            cmd.Parameters.AddWithValue("@prmViernesIni", sucur.ViernesInicio);
            cmd.Parameters.AddWithValue("@prmViernesCie", sucur.ViernesCierre);
            cmd.Parameters.AddWithValue("@prmSabadoIni", sucur.SabadoInicio);
            cmd.Parameters.AddWithValue("@prmSabadoCie", sucur.SabadoCierre);
            cmd.Parameters.AddWithValue("@prmDomingoIni", sucur.DomingoInicio);
            cmd.Parameters.AddWithValue("@prmDomingoCie", sucur.DomingoCierre);
            cmd.Parameters.AddWithValue("@prmEstado", sucur.Estado);
            cmd.ExecuteNonQuery();
            con.Close();
            return "Exito- Nueva sucursal Creada";
        }

        internal List<HorasExtras> ListHorasExtras(string sucursal, string fechaIni, string fechaFin, string codAsist)
        {
            var ListHorasExtras = new List<HorasExtras>();
            var ListHorasExtrasAgrupado = new List<HorasExtras>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "select * from gvp.Marcacion_Fn_HorasExtras(@sucursal,@fechaIni,@fechaFin,@codAsist)";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@sucursal", sucursal);
            cmd.Parameters.AddWithValue("@fechaIni", fechaIni);
            cmd.Parameters.AddWithValue("@fechaFin", fechaFin);
            cmd.Parameters.AddWithValue("@codAsist", codAsist);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                ListHorasExtras.Add(new HorasExtras
                {
                    nkey = (int)read["nkey"], 
                    Asist_Cod = read["Asist_Cod"].ToString(),
                    SucDep = read["Sucursal"].ToString(),
                    Nombre = read["Nombre"].ToString(),
                    FechaEntreda = DateTime.Parse(read["entra_fecha"].ToString()).ToShortDateString(),
                    HoraInicio = (TimeSpan)read["HoraInicio"],
                    HoraFinMarca = (TimeSpan)read["HoraFin"],
                    HoraDefinida = (TimeSpan)read["HoraFinal"],
                    HorasDiurnas = (TimeSpan)read["HorasExtrasDiurnas"],
                    HorasNocturnas = (TimeSpan)read["HorasExtraNocturna"],
                    Comentario = read["Comentario"].ToString(),
                    NombreArea = read["Area"].ToString(),
                    Aplica = (bool)read["AplicaHorasExtras"]
                });
            }



            con.Close();
            return ListHorasExtras;
        }
        public class HorariosRegistrados
        {
            public DateTime Fecha { get; set; }
            public string Sucursal { get; set; }
        }
        internal List<HorariosRegistrados> ListarHorariosRegistrados(string sucursal, string Mes,string Year)
        {
            var horarios = new List<HorariosRegistrados>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "exec gvp.Marcacion_GetHorariosRegistrados @sucursal,@Mes,@year";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@sucursal", sucursal); 
            cmd.Parameters.AddWithValue("@Mes", Mes);
            cmd.Parameters.AddWithValue("@year", Year);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                horarios.Add(new HorariosRegistrados{ 
                    Fecha = (DateTime)read["Fecha"],
                    Sucursal= read["Sucursal"].ToString()
                });
            }
            con.Close();
            return horarios;
        }

        internal string CambiarAplicaNoctu(string iD, string aplica)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "update gvp.Marcacion_MovAsistencia set AplicaNocturnidad =@aplica where nkey =  @id";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@id", iD);
            cmd.Parameters.AddWithValue("@aplica", aplica=="true"?1:0);
            cmd.ExecuteNonQuery();
            con.Close();
            return "Exito- Marcacion modificada";
        }
        internal string CambiarAplicaExtra(string iD, string aplica)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "update gvp.Marcacion_MovAsistencia set AplicaHorasExtras =@aplica where nkey =  @id";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@id", iD);
            cmd.Parameters.AddWithValue("@aplica", aplica=="true"?1:0);
            cmd.ExecuteNonQuery();
            con.Close();
            return "Exito- Marcacion modificada";
        }

        internal List<Personal.Document> GetTipoEmpleado(string tipo)
        {
            var horarios = new List<Personal.Document>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "select * from gvp.Marcacion_Cargos";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@prmTipo", tipo); 
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                horarios.Add(new Personal.Document
                {
                    text = read["Descripcion"].ToString(),
                    value = read["Tipo"].ToString(),
                    select = read["Tipo"].ToString()==tipo,
                });
            }
            con.Close();
            return horarios;
        }

        internal List<Modal_HorasLaboradas> ListarHorasLaboradas(string sucursal, string fechaIni, string fechaFin, string codAsist)
        {

            var empleadoDictionary = new Dictionary<int, Modal_HorasLaboradas>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            string Querry = "exec gvp.Marcacion_RptHorasTrabajadas @Sucursal,@fechaIni,@fechaFin,@codAsist";
            var lst = new List<Modal_HorasLaboradas>();
            con.Open();
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@Sucursal", sucursal);
            cmd.Parameters.AddWithValue("@fechaIni", fechaIni);
            cmd.Parameters.AddWithValue("@fechaFin", fechaFin);
            cmd.Parameters.AddWithValue("@codAsist", codAsist);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                int nkey = Convert.ToInt32(read["nkey"]);

                // Verifica si ya existe un empleado con este nkey en el diccionario
                if (!empleadoDictionary.ContainsKey(nkey))
                {
                    // Si no existe, crea una nueva instancia de Modal_ListEmpleaDiario para el empleado
                    var empleado = new Modal_HorasLaboradas
                    {
                        IdEmpleado = nkey,
                        Nombre = read["Empleado"].ToString(), 
                        Sucursal = read["Sucursal"].ToString(), 
                        HorarioLaborado = new List<Modal_HorasLab_Lista>()
                    };

                    // Agrega el empleado al diccionario y a la lista principal
                    empleadoDictionary.Add(nkey, empleado);
                    lst.Add(empleado);
                }

                Console.WriteLine(read["FechaMarcacion"].ToString());
                // Crea una instancia de horarioAsignado para cada registro y agrégalo a la lista de horarioAsignados del empleado
                var horario = new Modal_HorasLab_Lista
                {
                    Fecha = (DateTime)read["FechaMarcacion"],
                    HoraInicioDef = (TimeSpan)read["InicioDefinido"],
                    HoraFinalDef = (TimeSpan)read["HoraFinDefinido"],
                    HoraMarcaInicial = (TimeSpan)read["HoraInicio"],
                    HoraInicioReceso = (TimeSpan)read["HoraIniComida"],
                    HoraFinalReceso = (TimeSpan)read["HoraFinComida"],
                    HoraMarcaFinal = (TimeSpan)read["HoraFin"],
                    TiempoDescanso = (TimeSpan)read["TiempoDescanso"],
                    TiempoLaborado = (TimeSpan)read["TiempoLaborado"],
                    HorasEsperadas = (TimeSpan)read["CantidadHoras"],
                    DescansoEsperado = (TimeSpan)read["DescansoEsperado"],
                    Comentario =read["Comentario"].ToString()
                };

                empleadoDictionary[nkey].HorarioLaborado.Add(horario);
            }
            con.Close();
            return lst;

        } 
        internal bool ActualizarHoraMarcada(string iD, string tipo, string hora,string Usuario,string Razon)
        {
            int i = 0;
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "exec gvp.Marcacion_ModificarHoraMarcacion @User,@ID,@Tipo,@Hora,@Razon";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@User", Usuario);
            cmd.Parameters.AddWithValue("@ID", iD);
            cmd.Parameters.AddWithValue("@Tipo", tipo);
            cmd.Parameters.AddWithValue("@Hora", hora);
            cmd.Parameters.AddWithValue("@Razon", Razon);
            i =cmd.ExecuteNonQuery();
            con.Close();
            return i>=1;
        }

        internal List<MarcacionFallada> ListMovNoMarcado(string sucursal, string fechaIni, string fechaFin, string codAsist)
        {
            var ListMarcacionFallada = new List<MarcacionFallada>();
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = "exec gvp.Marcacion_ViewMovNoRealizado @sucursal,@fechaIni,@fechaFin,@codAsist";
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@sucursal", sucursal);
            cmd.Parameters.AddWithValue("@fechaIni", fechaIni);
            cmd.Parameters.AddWithValue("@fechaFin", fechaFin);
            cmd.Parameters.AddWithValue("@codAsist", codAsist);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                ListMarcacionFallada.Add(new MarcacionFallada
                {
                    nkey = (int)read["nkey"], 
                    Sucursal = read["Sucursal"].ToString(),
                    Nombre = read["Nombre"].ToString(),
                    Fecha = (DateTime)read["FechaHorario"],
                    HoraInicial = (TimeSpan)read["HoraInicio"],
                    HoraFinal = (TimeSpan)read["HoraFinal"], 
                    Comentario = read["Comentario"].ToString()
                });
            }
            return ListMarcacionFallada;
        }

        internal void MarcarHorarioEnviado(int EmpleadoID, string semana)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string querry = $"update gvp.Marcacion_Emplea_Horarios set Notificado = 1 where Id_Empleado ={EmpleadoID} and Semana ='{semana}'"; 
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.ExecuteNonQuery();
            con.Close();
            
        }

        internal string UdpateTiempoDescanso(string nkey, string tiempo,string tipo)
        {
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string querry = $"update gvp.Marcacion_Horarios set TiempoDescanso = @Descanso,tipo=@tipo where nkey = @nkey";
            SqlCommand cmd = new SqlCommand(querry, con);
            cmd.Parameters.AddWithValue("@Descanso", tiempo);
            cmd.Parameters.AddWithValue("@tipo", tipo);
            cmd.Parameters.AddWithValue("@nkey", nkey);
            cmd.ExecuteNonQuery();
            con.Close();
            return "Exito- horario modificado";
        }

        internal List<Model_RptAsueto> ListarMarcacionAsueto(string sucursales, string Dias, int year, int mount)
        {
            var RptAsueto = new List<Model_RptAsueto>(); 
            SqlConnection con = _con.connectionCentral(out string Mensaje);
            con.Open();
            string Querry = $"select * from gvp.Marcacion_ViewAsuestos where Sucursal IN({sucursales}) and Year(FechaMarcacion) = @year and MONTH(FechaMarcacion) = @mount and day(FechaMarcacion) in({Dias})"; 
            SqlCommand cmd = new SqlCommand(Querry, con);
            cmd.Parameters.AddWithValue("@sucursal", sucursales);
            cmd.Parameters.AddWithValue("@Dias", Dias);
            cmd.Parameters.AddWithValue("@year", year); 
            cmd.Parameters.AddWithValue("@mount", mount); 
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                RptAsueto.Add(new Model_RptAsueto
                { 
                    AsistCode = read["Asist_Cod"].ToString(),
                    Sucursal = read["Sucursal"].ToString(),
                    Nombre = read["Nombre"].ToString(),
                    Fecha = DateTime.Parse(read["FechaMarcacion"].ToString()).ToShortDateString(),
                    HoraInicio = (TimeSpan)read["HoraInicio"],
                    HoraFin = (TimeSpan)read["HoraFin"], 
                    CantHoras = (int)read["CantHoras"],
                    HorasComida = (int)read["HoraComida"],
                    ID_VRH = (int)read["ID_VRH"], 
                });
            } 

            con.Close();
            return RptAsueto;
        }

        internal void SaveTokenAPI(string tokenAPI)
        {
            throw new NotImplementedException();
        }
    }
}