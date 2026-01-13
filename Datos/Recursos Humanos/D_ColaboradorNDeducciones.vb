Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorNDeducciones : Inherits dConectarBD
    Public Sub D_ColaboradorNDeducciones()
    End Sub

    Public Sub abColaboradorNDeducciones(ByVal objEntColaboradorNDeducciones As E_ColaboradorNominaDed)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spColaboradorNominaDeducciones"
        cm.Parameters.Add("@Comprobante", SqlDbType.Int).Value = objEntColaboradorNDeducciones.Comprobante
        cm.Parameters.Add("@IdDeduccion", SqlDbType.Int).Value = objEntColaboradorNDeducciones.IdDeduccion
        cm.Parameters.Add("@Total", SqlDbType.Money).Value = objEntColaboradorNDeducciones.Total
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntColaboradorNDeducciones.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntColaboradorNDeducciones.Um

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
