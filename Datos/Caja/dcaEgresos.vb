Imports System.Data.SqlClient
Imports Entidades

Public Class dcaEgresos : Inherits dConectarBD

    Public Sub spcaEgresos(objecaEgresosPago As ecaEgresosPago)

        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaEgresosPago", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaEgresosPago.IdEmpresa
        If objecaEgresosPago.IdEgreso = 0 Then
            cmd.Parameters.Add("@IdEgreso", SqlDbType.Int).Value = objecaEgresosPago.IdEgreso
            cmd.Parameters("@IdEgreso").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdEgreso").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdEgreso", SqlDbType.Int).Value = objecaEgresosPago.IdEgreso
        End If
        cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objecaEgresosPago.IdCaja
        cmd.Parameters.Add("@IdFormaPago", SqlDbType.Int).Value = objecaEgresosPago.IdFormaPago
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objecaEgresosPago.Fecha
        cmd.Parameters.Add("@Concepto", SqlDbType.NVarChar).Value = objecaEgresosPago.Concepto
        cmd.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objecaEgresosPago.Moneda
        cmd.Parameters.Add("@ValorCordobas", SqlDbType.Float).Value = objecaEgresosPago.ValorCordobas
        cmd.Parameters.Add("@ValorDolares", SqlDbType.Float).Value = objecaEgresosPago.ValorDolares
        cmd.Parameters.Add("@TC", SqlDbType.Float).Value = objecaEgresosPago.TasaCambio
        cmd.Parameters.Add("@TCP", SqlDbType.Float).Value = objecaEgresosPago.TasaCambioParalela
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaEgresosPago.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaEgresosPago.IdEgreso = IIf(IsDBNull(cmd.Parameters("@IdEgreso").Value), 0, cmd.Parameters("@IdEgreso").Value)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try

    End Sub

    Public Sub spcaInicializarPagoEgresos(objecaEgresos As ecaEgresos)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaInicializarPagoEgresos", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaEgresos.IdEmpresa
        If objecaEgresos.IdEgreso = 0 Then
            cmd.Parameters.Add("@IdEgreso", SqlDbType.Int).Value = objecaEgresos.IdEgreso
            cmd.Parameters("@IdEgreso").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdEgreso").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdEgreso", SqlDbType.Int).Value = objecaEgresos.IdEgreso
        End If
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objecaEgresos.Fecha
        cmd.Parameters.Add("@IdTipoEgreso", SqlDbType.VarChar).Value = objecaEgresos.IdTipoEgreso
        cmd.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objecaEgresos.Documento
        cmd.Parameters.Add("@Concepto", SqlDbType.VarChar).Value = objecaEgresos.Concepto
        cmd.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = objecaEgresos.IdProveedor
        cmd.Parameters.Add("@ValorEgreso", SqlDbType.VarChar).Value = objecaEgresos.ValorEgreso
        cmd.Parameters.Add("@TasaCambio", SqlDbType.Money).Value = objecaEgresos.TasaCambio
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaEgresos.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaEgresos.IdEgreso = IIf(IsDBNull(cmd.Parameters("@IdEgreso").Value), 0, cmd.Parameters("@IdEgreso").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
    End Sub

End Class
