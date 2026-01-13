Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class dTasaCambio : Inherits dConectarBD
    Public Sub dTasaCambio()
    End Sub

    Public Sub ac_TasaCambio(ByVal objTasaCambio As e_cTasaCambio)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spTasaCambio"
        cm.Connection = Conexion
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objTasaCambio.Fecha
        cm.Parameters.Add("@ValorOficial", SqlDbType.Money).Value = objTasaCambio.ValorOficial
        cm.Parameters.Add("@ValorCompra", SqlDbType.Money).Value = objTasaCambio.ValorCompra
        cm.Parameters.Add("@ValorVenta", SqlDbType.Money).Value = objTasaCambio.ValorVenta
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objTasaCambio.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objTasaCambio.Um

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

    Public Function ImprimirTC() As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirTC"
        cm.Connection = Conexion

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Sub spTCPromedio(Fecha As String, um As String)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spTCPromedio", .Connection = Conexion}

        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = Fecha
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = um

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
