using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DocumentsManager.Clases
{
    public class ClsEjecutarStoreProcedure
    {
        readonly NpgsqlConnection conexion = ClsObtenerConexion.Conexion();

        public void GestionarVacaciones()
        {
            conexion.Open();

            // Crear el comando para llamar al procedimiento almacenado
            using (var cmd = new NpgsqlCommand("\"SP_Gestionar_Vacaciones\"", conexion))
            {
                // Especificar que es un procedimiento almacenado
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                // Agregar parámetros si el procedimiento almacenado los requiere
                //cmd.Parameters.AddWithValue("parametro1", 123); // ejemplo de parámetro
                //cmd.Parameters.AddWithValue("parametro2", "valor");

                // Ejecutar el procedimiento almacenado
                cmd.ExecuteNonQuery(); // Si no se espera un valor de retorno
            }
            conexion.Close();
        }
    }
}
