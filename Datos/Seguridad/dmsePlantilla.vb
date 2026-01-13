Imports Entidades
Imports System.Data.SqlClient

Public Class dmsePlantilla : Inherits dConectarBD

    Public Sub spmsePlantilla(objePlantillas As emsePlantilla)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spmsePlantilla", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objePlantillas.IdArchivo
            cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = objePlantillas.IdModulo
            cm.Parameters.Add("@Archivo", SqlDbType.VarChar).Value = objePlantillas.Archivo
            cm.Parameters.Add("@Papel", SqlDbType.VarChar).Value = objePlantillas.Papel
            cm.Parameters.Add("@Orientacion", SqlDbType.VarChar).Value = objePlantillas.Orientacion
            cm.Parameters.Add("@Letra", SqlDbType.VarChar).Value = objePlantillas.Letra
            cm.Parameters.Add("@Voucher", SqlDbType.Bit).Value = objePlantillas.Voucher
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objePlantillas.Uc

            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

End Class
