Imports System.Data.SqlClient
Imports Entidades

Public Class dcaROCPagos : Inherits dConectarBD

    Public Sub spcaROCPagos(ByVal ecaROCP As ecaROCPagos)
        dConectarBD()

        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaROCPagos", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = ecaROCP.IdEmpresa
        If ecaROCP.IdSalidaCaja = 0 Then
            cmd.Parameters.Add("@IdSalidaCaja", SqlDbType.Int).Value = ecaROCP.IdSalidaCaja
            cmd.Parameters("@IdSalidaCaja").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdSalidaCaja").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdSalidaCaja", SqlDbType.Int).Value = ecaROCP.IdSalidaCaja
        End If
        cmd.Parameters.Add("@IdROC", SqlDbType.Int).Value = ecaROCP.IdROC
        cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = ecaROCP.IdCaja
        cmd.Parameters.Add("@ROC", SqlDbType.VarChar).Value = ecaROCP.ROC
        cmd.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = ecaROCP.IdDocumento
        cmd.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = ecaROCP.IdAsiento
        cmd.Parameters.Add("@IdBanco", SqlDbType.Int).Value = ecaROCP.IdBanco
        cmd.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = ecaROCP.IdCuenta
        cmd.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = ecaROCP.NoCuenta
        cmd.Parameters.Add("@IdFormaPago", SqlDbType.Int).Value = ecaROCP.IdFormaPago
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = ecaROCP.Fecha
        cmd.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = ecaROCP.Referencia
        cmd.Parameters.Add("@Beneficiario", SqlDbType.VarChar).Value = ecaROCP.Beneficiario
        cmd.Parameters.Add("@MonedaPago", SqlDbType.VarChar).Value = ecaROCP.Moneda
        cmd.Parameters.Add("@MontoC", SqlDbType.Float).Value = ecaROCP.MontoC
        cmd.Parameters.Add("@MontoD", SqlDbType.Money).Value = ecaROCP.MontoD
        cmd.Parameters.Add("@TC", SqlDbType.Float).Value = ecaROCP.TasaCambio
        cmd.Parameters.Add("@TCP", SqlDbType.Float).Value = ecaROCP.TasaCambioParalelo
        cmd.Parameters.Add("@Comision", SqlDbType.Float).Value = ecaROCP.Comision
        cmd.Parameters.Add("@Impuesto", SqlDbType.Float).Value = ecaROCP.Impuesto
        cmd.Parameters.Add("@Ajuste", SqlDbType.Float).Value = ecaROCP.Ajuste
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = ecaROCP.Uc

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
