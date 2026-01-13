Imports System.Data.SqlClient
Imports Entidades

Public Class dcaArqueoCajaDocumentosCordobas : Inherits dConectarBD

    Public Sub spArqueoCajaDocumentosC(objecaACDC As ecaArqueoDocumentosCordobas)

        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spArqueoCajaDocumentosC", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaACDC.IdEmpresa
        cmd.Parameters.Add("@IdArqueo", SqlDbType.Int).Value = objecaACDC.IdArqueo
        cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objecaACDC.IdCaja
        cmd.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objecaACDC.Documento
        cmd.Parameters.Add("@ROC", SqlDbType.VarChar).Value = objecaACDC.ROC
        cmd.Parameters.Add("@IdFormaPago", SqlDbType.Int).Value = objecaACDC.IdFormaPago
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objecaACDC.Fecha
        cmd.Parameters.Add("@Monto", SqlDbType.Float).Value = objecaACDC.Monto
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaACDC.Uc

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

