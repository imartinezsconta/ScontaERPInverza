Imports System.Data.SqlClient
Imports Entidades

Public Class dcaIngresos : Inherits dConectarBD

    Public Sub spcaIngresos(objecaIngresos As ecaIngresos, objecaIngresosPago As ecaIngresosPago)

        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaIngresos", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaIngresos.IdEmpresa
        If objecaIngresos.IdIngreso = 0 Then
            cmd.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objecaIngresos.IdIngreso
            cmd.Parameters("@IdIngreso").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdIngreso").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objecaIngresos.IdIngreso
        End If
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objecaIngresos.Fecha
        cmd.Parameters.Add("@IdTipoIngreso", SqlDbType.Int).Value = objecaIngresos.IdTipoIngreso
        cmd.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objecaIngresos.Documento
        cmd.Parameters.Add("@Concepto", SqlDbType.VarChar).Value = objecaIngresos.Concepto
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objecaIngresos.IdCliente
        cmd.Parameters.Add("@ValorIngreso", SqlDbType.Money).Value = objecaIngresos.ValorIngreso
        cmd.Parameters.Add("@TasaCambio", SqlDbType.Money).Value = objecaIngresos.TasaCambio
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = objecaIngresosPago.Id
        cmd.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objecaIngresosPago.Moneda
        cmd.Parameters.Add("@Denominacion", SqlDbType.Money).Value = objecaIngresosPago.Denominacion
        cmd.Parameters.Add("@Cantidad", SqlDbType.Money).Value = objecaIngresosPago.Cantidad
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaIngresos.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaIngresos.IdIngreso = IIf(IsDBNull(cmd.Parameters("@IdIngreso").Value), 0, cmd.Parameters("@IdIngreso").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try

    End Sub

    Public Sub spcaIngresosVuelto(objecaIngresos As ecaIngresos, objecaIngresosVuelto As ecaIngresosVuelto)

        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaIngresosVuelto", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaIngresos.IdEmpresa
        If objecaIngresos.IdIngreso = 0 Then
            cmd.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objecaIngresos.IdIngreso
            cmd.Parameters("@IdIngreso").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdIngreso").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objecaIngresos.IdIngreso
        End If
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objecaIngresos.Fecha
        cmd.Parameters.Add("@IdTipoIngreso", SqlDbType.VarChar).Value = objecaIngresos.IdTipoIngreso
        cmd.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objecaIngresos.Documento
        cmd.Parameters.Add("@Concepto", SqlDbType.VarChar).Value = objecaIngresos.Concepto
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objecaIngresos.IdCliente
        cmd.Parameters.Add("@ValorIngreso", SqlDbType.Money).Value = objecaIngresos.ValorIngreso
        cmd.Parameters.Add("@TasaCambio", SqlDbType.Money).Value = objecaIngresos.TasaCambio
        cmd.Parameters.Add("@IdV", SqlDbType.Int).Value = objecaIngresosVuelto.Id
        cmd.Parameters.Add("@MonedaV", SqlDbType.VarChar).Value = objecaIngresosVuelto.Moneda
        cmd.Parameters.Add("@DenominacionV", SqlDbType.Money).Value = objecaIngresosVuelto.Denominacion
        cmd.Parameters.Add("@CantidadV", SqlDbType.Money).Value = objecaIngresosVuelto.Cantidad
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaIngresos.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaIngresos.IdIngreso = IIf(IsDBNull(cmd.Parameters("@IdIngreso").Value), 0, cmd.Parameters("@IdIngreso").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try

    End Sub

    Public Sub spcaInicializarPagoIngresos(objecaIngresos As ecaIngresos)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaInicializarPagoIngresos", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaIngresos.IdEmpresa
        If objecaIngresos.IdIngreso = 0 Then
            cmd.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objecaIngresos.IdIngreso
            cmd.Parameters("@IdIngreso").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdIngreso").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objecaIngresos.IdIngreso
        End If
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objecaIngresos.Fecha
        cmd.Parameters.Add("@IdTipoIngreso", SqlDbType.VarChar).Value = objecaIngresos.IdTipoIngreso
        cmd.Parameters.Add("@Documento", SqlDbType.VarChar).Value = objecaIngresos.Documento
        cmd.Parameters.Add("@Concepto", SqlDbType.VarChar).Value = objecaIngresos.Concepto
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objecaIngresos.IdCliente
        cmd.Parameters.Add("@ValorIngreso", SqlDbType.VarChar).Value = objecaIngresos.ValorIngreso
        cmd.Parameters.Add("@TasaCambio", SqlDbType.Money).Value = objecaIngresos.TasaCambio
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaIngresos.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaIngresos.IdIngreso = IIf(IsDBNull(cmd.Parameters("@IdIngreso").Value), 0, cmd.Parameters("@IdIngreso").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
    End Sub
End Class
