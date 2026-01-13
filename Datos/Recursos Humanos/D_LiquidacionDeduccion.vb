Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_LiquidacionDeduccion : Inherits dConectarBD
    Public Sub D_LiquidacionDeduccion()
    End Sub

    Public Sub abLiquidacionDeduccion(ByVal objEntLiquidacionDed As E_LiquidacionDeducciones)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spLiquidacionDeducciones"
        cm.Connection = Conexion
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = objEntLiquidacionDed.Id
        cm.Parameters.Add("@IdDeduccion", SqlDbType.Int).Value = objEntLiquidacionDed.IdDeduccion
        cm.Parameters.Add("@Total", SqlDbType.Money).Value = objEntLiquidacionDed.Total
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntLiquidacionDed.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntLiquidacionDed.Um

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
