Imports System.Data.SqlClient
Imports Entidades

Public Class ddhColaboradorPrestamoCancelacionManual : Inherits dConectarBD

    Public Sub spdhColaboradorPrestamoCancelacionManual(objeCPCM As edhColaboradorPrestamoCancelacionManual)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spdhColaboradorPrestamoCancelacionManual", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCPCM.IdEmpresa
        cm.Parameters.Add("@IdPagoManual", SqlDbType.Int).Value = objeCPCM.IdPagoManual
        cm.Parameters.Add("@IdPrestamo", SqlDbType.Int).Value = objeCPCM.IdPrestamo
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objeCPCM.IdEmpleado
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeCPCM.Fecha
        cm.Parameters.Add("@Comentarios", SqlDbType.VarChar).Value = objeCPCM.Comentarios
        cm.Parameters.Add("@MontoPrestamo", SqlDbType.Float).Value = objeCPCM.MontoPrestamo
        cm.Parameters.Add("@MontoPrestamoCM", SqlDbType.Float).Value = objeCPCM.MontoCancelado
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeCPCM.Moneda
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCPCM.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
