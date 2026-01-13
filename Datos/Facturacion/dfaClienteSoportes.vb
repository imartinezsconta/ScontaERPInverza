Imports System.Data.SqlClient
Imports Entidades

Public Class dfaClienteSoportes : Inherits dConectarBD

    Public Sub spfaClienteSoportes(ByVal objecaRS As efaClienteSoportes)
        dConectarBD()

        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaClienteSoportes", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaRS.IdEmpresa
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objecaRS.IdCliente
        cmd.Parameters.Add("@IdSoporteCliente", SqlDbType.VarChar).Value = objecaRS.IdSoporteCliente
        cmd.Parameters.Add("@IdSoporte", SqlDbType.Int).Value = objecaRS.IdSoporte
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objecaRS.Descripcion
        cmd.Parameters.Add("@NombreArchivo", SqlDbType.VarChar).Value = objecaRS.NombreArchivo
        cmd.Parameters.Add("@Imagen", SqlDbType.Image).Value = objecaRS.ImagenSoporte
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaRS.Uc
        cmd.Parameters.Add("@um", SqlDbType.VarChar).Value = objecaRS.Uc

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
