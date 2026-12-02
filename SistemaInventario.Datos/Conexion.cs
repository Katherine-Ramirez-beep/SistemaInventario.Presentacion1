using Microsoft.Data.SqlClient;

namespace SistemaInventario.Datos
{
    public class Conexion
    {
        private readonly string _cadenaConexion;

        public Conexion()
        {
           
            _cadenaConexion = "Data Source=DESKTOP-QJNQ9RN\\KATHRASHEL;Initial Catalog=SistemaInventarioBD;User ID=sa;Password=Mytaetae25uwu;Trust Server Certificate=True;";
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }
    }
}