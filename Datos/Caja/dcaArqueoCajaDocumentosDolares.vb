Imports System.Data.SqlClient
Imports Entidades

Public Class dcaArqueoCajaDocumentosDolares : Inherits dConectarBD
    Public Sub spArqueoCajaDocumentosD(objecaACDD As ecaArqueoDocumentosDolares)

        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spArqueoCajaDocumentosD", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaACDD.IdEmpresa
        cmd.Parameters.Add("@IdArqueo", SqlDbType.Int).Value = objecaACDD.IdArqueo
        cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objecaACDD.IdCaja
        cmd.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objecaACDD.Documento
        cmd.Parameters.Add("@ROC", SqlDbType.VarChar).Value = objecaACDD.ROC
        cmd.Parameters.Add("@IdFormaPago", SqlDbType.Int).Value = objecaACDD.IdFormaPago
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objecaACDD.Fecha
        cmd.Parameters.Add("@Monto", SqlDbType.Float).Value = objecaACDD.Monto
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaACDD.Uc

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
