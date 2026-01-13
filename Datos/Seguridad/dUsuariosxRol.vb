Imports System.Data.SqlClient
Imports Entidades

Public Class dUsuariosxRol : Inherits dConectarBD

    Public Sub spUsuariosxRol(objeUxR As eUsuariosxRol)
        dConectarBD()
        'Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spUsuariosxRol", .Connection = Conexion}
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spUsuariosxEmpresa", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeUxR.IdEmpresa
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = objeUxR.IdUsuario
        cmd.Parameters.Add("@IdRol", SqlDbType.Int).Value = objeUxR.IdRol
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeUxR.Fecha
        cmd.Parameters.Add("@activo", SqlDbType.Bit).Value = objeUxR.Activo
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeUxR.Uc
        cmd.Parameters.Add("@um", SqlDbType.VarChar).Value = objeUxR.Um

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub

End Class
