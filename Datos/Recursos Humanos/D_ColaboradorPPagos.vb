Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorPPagos : Inherits dConectarBD
    Public Sub D_ColaboradorPPagos()
    End Sub

    Public Sub abColaboradorPPagos(ByVal objEntColaboradorPPagos As E_ColaboradorPrestamoPagos)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spColaboradorPrestamoPagos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntColaboradorPPagos.IdEmpresa
        cm.Parameters.Add("@IdPrestamo", SqlDbType.Int).Value = objEntColaboradorPPagos.IdPrestamo
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = objEntColaboradorPPagos.Id
        cm.Parameters.Add("@FechaPago", SqlDbType.Date).Value = objEntColaboradorPPagos.FechaPago
        cm.Parameters.Add("@Comprobante", SqlDbType.Int).Value = objEntColaboradorPPagos.Comprobante
        cm.Parameters.Add("@MontoPagado", SqlDbType.Money).Value = objEntColaboradorPPagos.MontoPagado
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntColaboradorPPagos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntColaboradorPPagos.Um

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
