using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using CapaEntidad;
using System.Data;

namespace CapaDatos
{
    public class D_Agenda
    {
        SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["conectar"].ConnectionString);

        public List<E_Agenda> ListarAgendas(string buscar)
        {
            SqlDataReader LeerFilas;
            SqlCommand cmd = new SqlCommand("SP_BuscarAgenda", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            conexion.Open();

            cmd.Parameters.AddWithValue("@Buscar", buscar);
            LeerFilas = cmd.ExecuteReader();

            List<E_Agenda> Listar = new List<E_Agenda>();
            while (LeerFilas.Read())
            {
                Listar.Add(new E_Agenda
                {
                    ID_Agen = LeerFilas.GetInt32(0),
                    codigo = LeerFilas.GetString(1),
                    nombre = LeerFilas.GetString(2),
                    apellido = LeerFilas.GetString(3),
                    direccion = LeerFilas.GetString(4),
                    telefono = LeerFilas.GetString(5),
                    fechCita = LeerFilas.GetDateTime(6)
                });
            }
            conexion.Close();
            LeerFilas.Close();
            return Listar;
        }

        public void InsertAgenda(E_Agenda Agenda)
        {
            SqlCommand cmd = new SqlCommand("SP_InsertAgenda", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            conexion.Open();

            cmd.Parameters.AddWithValue("@nombre", Agenda.nombre);
            cmd.Parameters.AddWithValue("@apellido", Agenda.apellido);
            cmd.Parameters.AddWithValue("@direccion", Agenda.direccion);
            cmd.Parameters.AddWithValue("@telefono", Agenda.telefono);
            cmd.Parameters.AddWithValue("@fecha_cita", Agenda.fechCita);


            cmd.ExecuteNonQuery();
            conexion.Close();
        }

        public void EditAgenda(E_Agenda Agenda)
        {
            SqlCommand cmd = new SqlCommand("SP_EditAgenda", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            conexion.Open();

            cmd.Parameters.AddWithValue("@ID_AGEN", Agenda.ID_Agen);
            cmd.Parameters.AddWithValue("@nombre", Agenda.nombre);
            cmd.Parameters.AddWithValue("@apellido", Agenda.apellido);
            cmd.Parameters.AddWithValue("@direccion", Agenda.direccion);
            cmd.Parameters.AddWithValue("@telefono", Agenda.telefono);
            cmd.Parameters.AddWithValue("@fecha_cita", Agenda.fechCita);

            cmd.ExecuteNonQuery();
            conexion.Close();
        }

        public void EliminarAgenda(E_Agenda Agenda)
        {
            SqlCommand cmd = new SqlCommand("SP_EliminarAgenda", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            conexion.Open();

            cmd.Parameters.AddWithValue("@ID_AGEN", Agenda.ID_Agen);

            cmd.ExecuteNonQuery();
            conexion.Close();
        }
    }
}
