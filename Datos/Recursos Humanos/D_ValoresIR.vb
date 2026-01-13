Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ValoresIR : Inherits dConectarBD
    Public Sub D_ValoresIR()
    End Sub

    Public Sub abValoresIR(ByVal objEntValoresIR As E_ValoresIR)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spValoresIR"
        cm.Connection = Conexion
        cm.Parameters.Add("@Categoria", SqlDbType.VarChar).Value = objEntValoresIR.Categoria
        cm.Parameters.Add("@SalarioDesde", SqlDbType.Money).Value = objEntValoresIR.SalarioDesde
        cm.Parameters.Add("@SalarioHasta", SqlDbType.Money).Value = objEntValoresIR.SalarioHasta
        cm.Parameters.Add("@MontoFijo", SqlDbType.Money).Value = objEntValoresIR.MontoFijo
        cm.Parameters.Add("@Porcentaje", SqlDbType.Float).Value = objEntValoresIR.Porcentaje
        cm.Parameters.Add("@SobreExcesoDe", SqlDbType.Money).Value = objEntValoresIR.SobreExcesoDe
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntValoresIR.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntValoresIR.Um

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
