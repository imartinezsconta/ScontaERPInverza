Imports System.Data.SqlClient
Imports Entidades

Public Class dcaCajasxUsuario : Inherits dConectarBD
    Public Sub spcaCajasxUsuario(objeCxU As ecaCajasxUsuario)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaCajasxUsuario", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCxU.IdEmpresa
        cmd.Parameters.Add("@IdUsuario", SqlDbType.VarChar).Value = objeCxU.IdUsuario
        cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objeCxU.IdCaja
        cmd.Parameters.Add("@Activa", SqlDbType.Bit).Value = objeCxU.Activa
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCxU.Uc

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