using System.Data;
using ProyectoCapasMPV.datos;
using ProyectoCapasMPV.modelo;

namespace ProyectoCapasMPV.logica
{
    public class ClienteBLL
    {
        ClienteDAL dal = new ClienteDAL();

        public void Guardar(Cliente c)
        {
            dal.Insertar(c);
        }

        public DataTable Obtener()
        {
            return dal.Listar();
        }
    }
}