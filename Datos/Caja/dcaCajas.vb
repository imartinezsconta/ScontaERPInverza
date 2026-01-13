Imports System.Data.SqlClient
Imports Entidades

Public Class dcaCajas : Inherits dConectarBD

    Public Sub spcaCajas(objecaCajas As ecaCajas)

        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaCajas", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaCajas.IdEmpresa
        If objecaCajas.IdCaja = 0 Then
            cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objecaCajas.IdCaja
            cmd.Parameters("@IdCaja").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdCaja").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objecaCajas.IdCaja
        End If
        cmd.Parameters.Add("@IdPuntoVenta", SqlDbType.Int).Value = objecaCajas.IdPuntoVenta
        cmd.Parameters.Add("@Usuario", SqlDbType.VarChar).Value = objecaCajas.Usuario
        cmd.Parameters.Add("@TipoCaja", SqlDbType.VarChar).Value = objecaCajas.TipoCaja
        cmd.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objecaCajas.CuentaContable
        cmd.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objecaCajas.Moneda
        cmd.Parameters.Add("@SICordobas", SqlDbType.Money).Value = objecaCajas.SICordobas
        cmd.Parameters.Add("@SIDolares", SqlDbType.Money).Value = objecaCajas.SIDolares
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaCajas.Uc
        cmd.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objecaCajas.IdEmpleado
        cmd.Parameters.Add("@TCVenta", SqlDbType.Float).Value = objecaCajas.TCVenta
        cmd.Parameters.Add("@TCCompra", SqlDbType.Float).Value = objecaCajas.TCCompra

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaCajas.IdCaja = IIf(IsDBNull(cmd.Parameters("@IdCaja").Value), 0, cmd.Parameters("@IdCaja").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spcaCajasDolares(objecaCajas As ecaCajas)

        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaCajasDolares", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaCajas.IdEmpresa
        If objecaCajas.IdCaja = 0 Then
            cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objecaCajas.IdCaja
            cmd.Parameters("@IdCaja").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdCaja").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objecaCajas.IdCaja
        End If
        cmd.Parameters.Add("@IdPuntoVenta", SqlDbType.Int).Value = objecaCajas.IdPuntoVenta
        cmd.Parameters.Add("@Usuario", SqlDbType.VarChar).Value = objecaCajas.Usuario
        cmd.Parameters.Add("@TipoCaja", SqlDbType.VarChar).Value = objecaCajas.TipoCaja
        cmd.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objecaCajas.CuentaContable
        cmd.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objecaCajas.Moneda
        cmd.Parameters.Add("@SICordobas", SqlDbType.Money).Value = objecaCajas.SICordobas
        cmd.Parameters.Add("@SIDolares", SqlDbType.Money).Value = objecaCajas.SIDolares
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaCajas.Uc
        cmd.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = objecaCajas.IdEmpleado
        cmd.Parameters.Add("@TCVenta", SqlDbType.Float).Value = objecaCajas.TCVenta
        cmd.Parameters.Add("@TCCompra", SqlDbType.Float).Value = objecaCajas.TCCompra

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaCajas.IdCaja = IIf(IsDBNull(cmd.Parameters("@IdCaja").Value), 0, cmd.Parameters("@IdCaja").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub

End Class
