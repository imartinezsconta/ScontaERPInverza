Imports System.Data.SqlClient
Imports Entidades

Public Class dbancos : Inherits dConectarBD
    Public Sub acBancos(objeBancos As eBancos, objeBancosD As eBancosD)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spbcBancos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeBancos.IdEmpresa
        If objeBancos.IdBanco = 0 Then
            cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objeBancos.IdBanco
            cm.Parameters("@IdBanco").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdBanco").Size = 50
            cm.Parameters("@IdBanco").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objeBancos.IdBanco
        End If

        cm.Parameters.Add("@Banco", SqlDbType.VarChar).Value = objeBancos.NombreBanco
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeBancos.Activo
        cm.Parameters.Add("@IdCuenta", SqlDbType.VarChar).Value = objeBancosD.IdCuenta
        cm.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = objeBancosD.NoCuenta
        cm.Parameters.Add("@NombreCuenta", SqlDbType.VarChar).Value = objeBancosD.NombreCuenta
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeBancosD.CuentaContable
        cm.Parameters.Add("@ME", SqlDbType.Int).Value = objeBancosD.MonedaE
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeBancosD.Fecha
        cm.Parameters.Add("@SaldoInicial", SqlDbType.Money).Value = objeBancosD.SaldoInicial
        cm.Parameters.Add("@NoCheque", SqlDbType.Int).Value = objeBancosD.NoCheque
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objeBancosD.Activa
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeBancos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeBancos.Um
        cm.Parameters.Add("@Logo", SqlDbType.Image).Value = objeBancosD.Logo
        cm.Parameters.Add("@VisualizaCotizacion", SqlDbType.Bit).Value = objeBancosD.VisualizaCotizacion
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeBancosD.IdCentroCosto

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeBancos.IdBanco = IIf(IsDBNull(cm.Parameters("@IdBanco").Value), 0, cm.Parameters("@IdBanco").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try

    End Sub
End Class
