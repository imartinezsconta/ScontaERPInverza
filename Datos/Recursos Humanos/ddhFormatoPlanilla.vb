Imports Entidades
Imports System.Data.SqlClient

Public Class ddhFormatoPlanilla : Inherits dConectarBD

    Public Sub spdhFormatoPlanilla(objedhFP As edhFormatoPlanilla)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spdhFormatoPlanilla", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objedhFP.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objedhFP.IdArchivo
            cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = objedhFP.IdModulo
            cm.Parameters.Add("@Archivo", SqlDbType.VarChar).Value = objedhFP.Archivo
            cm.Parameters.Add("@Papel", SqlDbType.VarChar).Value = objedhFP.Papel
            cm.Parameters.Add("@Orientacion", SqlDbType.VarChar).Value = objedhFP.Orientacion
            cm.Parameters.Add("@Letra", SqlDbType.VarChar).Value = objedhFP.Letra
            cm.Parameters.Add("@Voucher", SqlDbType.Bit).Value = objedhFP.Voucher
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objedhFP.Uc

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
