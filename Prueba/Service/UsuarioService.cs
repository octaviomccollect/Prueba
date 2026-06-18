using LoginModel.Data;
using LoginModel.Enum;
using LoginModel.Models;
using Microsoft.Data.SqlClient;
using System.Net.NetworkInformation;
using System;
using System.Data;

namespace LoginModel.Services;

public class UsuarioService
{
    private readonly DbConnetionFactory _dbConnetionFactory;

    public UsuarioService(DbConnetionFactory dbConnetionFactory)
    {
        _dbConnetionFactory = dbConnetionFactory;
    }

	/// <summary>
	/// Valida si existe un usuario con el nombre especificado.
	/// </summary>
	/// <param name="usuario">Nombre del usuario que se buscará.</param>
	/// <returns>Una instancia de Usuario si el usuario existe; en caso contrario, null.</returns>

	public Usuario? obtenerUsuario(string usuario)
    {
        
        using var connection = _dbConnetionFactory.CreateConnection();
		connection.Open();

        using var command = new SqlCommand(
            "SP_OBTENER_USUARIO",
            connection
        );

        command.CommandType =CommandType.StoredProcedure;


        command.Parameters.AddWithValue("@usuario", usuario);
        using var reader = command.ExecuteReader();

        if(reader.Read())
        {
            return new Usuario
            {
                Id = (int)reader["Id"],
                usuario = reader["usuario"].ToString()!,
                nombreUsuario = reader["nombre_usuario"].ToString()!,
                contrasena = reader["password_hash"].ToString()!,
                estatus = reader["estatus"].ToString()!,
                horaEntrada = (TimeSpan)reader["hora_inicio"],
                horaSalida = (TimeSpan)reader["hora_fin"],

            };
        }

        
        return null;
    }

    public bool cambioContrasena(string usuario,string contrasena) 
    {
        using var connection = _dbConnetionFactory.CreateConnection();
        connection.Open();

        using var command = new SqlCommand(
            "SP_CAMBIO_PASSWORD",
            connection
        );

        command.CommandType = CommandType.StoredProcedure;


        command.Parameters.AddWithValue("@usuario", usuario);
        command.Parameters.AddWithValue("@contrasena", contrasena);
        
        int confimacion = command.ExecuteNonQuery();

        //Si la contraseña no se actualiza, se retorna false
        if (confimacion == 0) {
            return false;
        }


        return true;
    }

}
