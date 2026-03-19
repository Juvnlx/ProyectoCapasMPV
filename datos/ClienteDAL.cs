using Npgsql;
using System.Data;
using ProyectoCapasMPV.modelo;

namespace ProyectoCapasMPV.datos
{
    public class ClienteDAL
    {
        public void Insertar(Cliente c)
        {
            using var con = ConexionDB.ObtenerConexion();

            string sql = "INSERT INTO cliente(nombre, correo) VALUES(@n, @c)";
            using var cmd = new NpgsqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@n", c.Nombre);
            cmd.Parameters.AddWithValue("@c", c.Correo);

            cmd.ExecuteNonQuery();
        }

        public DataTable Listar()
        {
            using var con = ConexionDB.ObtenerConexion();

            string sql = "SELECT * FROM cliente";
            using var cmd = new NpgsqlCommand(sql, con);

            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            return dt;
        }
    }
}