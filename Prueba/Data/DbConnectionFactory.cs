using Microsoft.Data.SqlClient;
using Prueba.Common;
namespace LoginModel.Data;


/*
 *  DbConnetionFactory sirve para la conexión de la BD
 *   
 */

public class DbConnetionFactory
{
    private readonly string _connectionString;

    public DbConnetionFactory()
    {
        //Leemos y obtenemos nuestra configuracion de Web.config
        var configuracion = new LectorWebConfig();
        var nodoConexion = configuracion.Lector();

         // Extraemos el valor del atributo connectionString
         _connectionString = nodoConexion.Attribute("connectionString")!.Value;

        // Opcional para desarrollo moderno en SQL Server local/remoto:
        // Evita el error de certificado.
        _connectionString += ";TrustServerCertificate=True;";
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}