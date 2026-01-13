Imports System.Data.SqlClient
Imports Entidades

Public Class dEquipos : Inherits dConectarBD

    Public Sub spciEquipos(objEquipos As eEquipos)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciEquipos", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEquipos.IdEmpresa
        cmd.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = objEquipos.Codigo
        cmd.Parameters.Add("@Equipo", SqlDbType.VarChar).Value = objEquipos.Equipo
        cmd.Parameters.Add("@Marca", SqlDbType.VarChar).Value = objEquipos.Marca
        cmd.Parameters.Add("@Modelo", SqlDbType.VarChar).Value = objEquipos.Modelo
        cmd.Parameters.Add("@Serie", SqlDbType.VarChar).Value = objEquipos.Serie
        cmd.Parameters.Add("@Placa", SqlDbType.VarChar).Value = objEquipos.Placa
        cmd.Parameters.Add("@Circulacion", SqlDbType.Image).Value = objEquipos.Circulacion
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEquipos.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
    End Sub
End Class
