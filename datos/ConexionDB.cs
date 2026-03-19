using Npgsql;

namespace ProyectoCapasMPV.datos
{
    public class ConexionDB
    {
        private static string cadena = "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=gym";

        public static NpgsqlConnection ObtenerConexion()
        {
            var con = new NpgsqlConnection(cadena);
            con.Open();
            return con;
        }
    }
}