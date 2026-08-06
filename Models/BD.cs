using Microsoft.Data.SqlClient;
using Dapper;
namespace Ej_Session;

public class BD{
private static string connectionString = @"Server=localhost;DataBase=BD;Integrated Security=true;TrustServerCertificate=true";

    public static int RegistrarUsuario(List <Usuario> u)
    {
        int Respuesta = 0;
        using(SqlConnection connection = new SqlConnection(connectionString)) {
        string query = "INSERT INTO Usuarios (Nombre,Apellido ,Usuario, Contraseña, Tipo) VALUES (@uNombre, @uApellido, @uUsuario, @uContraseña, @uTipo)";
        Respuesta = connection.Execute(query);
        }
        return Respuesta;
    }

    public static int IniciarSesion(List<Usuario> u)

    {
        int resultado;
        string query = "Select Usuario, Contraseña from Usuarios Where Usuario = @uUsuario and Contraseña = @uContraseña";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            resultado = connection.query<Usuario>(query);
        }
        return resultado;
    }

    public static Usuario ObtenerUsuario()
    {
        string Usuario;

        string query = "Select * From Usuarios";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            Usuario = connection.QueryFirstOrDefault<Jugadores>(query);
        }
        
        return Usuario;
    }





}