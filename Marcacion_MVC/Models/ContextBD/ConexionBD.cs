using DIConnectionStringDB;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;

namespace Marcacion_MVC.Models.ContextBD
{
    public class ConexionBD
    {
        public static string Server = "10.4.0.6", BaseDatos = "GVPCFG", User, pass; 
        public static string[] DatosDB = new string[1];
        public SqlConnection connectionCentral(out string Mensaje)
        {
            Mensaje = string.Empty;
            string line;
            try
            {
                CCryptorEngine UserPass = new CCryptorEngine();
                char Delimitador = '|';
                StreamReader Sr = new StreamReader(@"C:/ConfigApp.txt");
                line = Sr.ReadLine();
                while (line != null)
                {
                    DatosDB = UserPass.Desencriptar(line).Split(Delimitador);
                    line = Sr.ReadLine();
                }
                Sr.Close();
                User = DatosDB[0];
                pass = DatosDB[1];
                SqlConnection conection = new SqlConnection("Data Source = " + Server + "; Initial Catalog = " + BaseDatos + "; User=" + DatosDB[0] + "; Password=" + DatosDB[1] + ";Connect Timeout = 200"); ;
                return conection;
            }
            catch (Exception ex)
            {
                Mensaje = "Error-" + ex.Message;
                return null;
            }
        }
    }
}