Imports Entidades
Imports System.Data.SqlClient
Public Class dDetalleGastosPoliza : Inherits dConectarBD

    Public Sub spciDetalleGastosPoliza(objeciDetalleGastosPoliza As eDetalleGastosPoliza)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "SpciGastosPoliza", .Connection = Conexion}
        cm.Parameters.Add("@Id_Empresa", SqlDbType.Int).Value = objeciDetalleGastosPoliza.IdEmpresa
        cm.Parameters.Add("@NumeroPoliza", SqlDbType.VarChar).Value = objeciDetalleGastosPoliza.NumeroPoliza
        If objeciDetalleGastosPoliza.IdGPoliza = 0 Then
            cm.Parameters.Add("@IdGPoliza", SqlDbType.Int).Value = objeciDetalleGastosPoliza.IdGPoliza
            cm.Parameters("@IdGPoliza").SqlDbType = SqlDbType.Int

        Else
            cm.Parameters.Add("@IdGPoliza", SqlDbType.VarChar).Value = objeciDetalleGastosPoliza.IdGPoliza
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeciDetalleGastosPoliza.Fecha
        cm.Parameters.Add("@IdTipoGastosP", SqlDbType.Decimal).Value = objeciDetalleGastosPoliza.IdTipoGastosP
        cm.Parameters.Add("@Monto", SqlDbType.Decimal).Value = objeciDetalleGastosPoliza.Monto
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeciDetalleGastosPoliza.Uc
        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        CerrarConexion()
        cm.Dispose()
    End Sub


    Public Sub SPMostrarTipoGasto(objeciDetalleGastosPoliza As eDetalleGastosPoliza)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "SP_CargarTipoPoliza", .Connection = Conexion}
        cm.Parameters.Add("@Id_Empresa", SqlDbType.Int).Value = objeciDetalleGastosPoliza.IdEmpresa
        cm.Parameters.Add("@Numeropoliza", SqlDbType.VarChar).Value = objeciDetalleGastosPoliza.NumeroPoliza

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        CerrarConexion()
        cm.Dispose()
    End Sub

End Class
