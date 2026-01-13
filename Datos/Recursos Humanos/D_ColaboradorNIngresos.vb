Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorNIngresos : Inherits dConectarBD
    Public Sub D_ColaboradorNIngresos()
    End Sub

    Public Sub abColaboradorNIngresos(ByVal objEntColaboradorNIngresos As E_ColaboradorNominaIng)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spColaboradorNominaIngresos"
        cm.Connection = Conexion
        cm.Parameters.Add("@Comprobante", SqlDbType.Int).Value = objEntColaboradorNIngresos.Comprobante
        cm.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objEntColaboradorNIngresos.IdIngreso
        cm.Parameters.Add("@Total", SqlDbType.Money).Value = objEntColaboradorNIngresos.Total
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntColaboradorNIngresos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntColaboradorNIngresos.Um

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
