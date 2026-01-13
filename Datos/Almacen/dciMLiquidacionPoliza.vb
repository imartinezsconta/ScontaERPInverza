Imports Entidades
Imports System.Data.SqlClient

Public Class dciMLiquidacionPoliza : Inherits dConectarBD

    '/////////////////////////////////////////  MODIFICACION DE POLIZA 29 DE NOVIEMBRE  2022 //////////////////

    Public Sub spciMLiquidacionPoliza(objeciMLiquidacionPoliza As eciMLiquidacionPoliza)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "SpciMliquidacionPoliza", .Connection = Conexion}
        cm.Parameters.Add("@Id_Empresa", SqlDbType.Int).Value = objeciMLiquidacionPoliza.IdEmpresa

        If objeciMLiquidacionPoliza.IdDMPoliza = 0 Then
            cm.Parameters.Add("@IdDMPoliza", SqlDbType.Int).Value = objeciMLiquidacionPoliza.IdDMPoliza
            cm.Parameters("@IdDMPoliza").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdDMPoliza").Size = 50
            cm.Parameters("@IdDMPoliza").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdDMPoliza", SqlDbType.Int).Value = objeciMLiquidacionPoliza.IdDMPoliza
        End If

        'cm.Parameters.Add("@IdDMPoliza", SqlDbType.Int).Value = objeciMLiquidacionPoliza.IdDMPoliza
        cm.Parameters.Add("@NumeroPoliza", SqlDbType.VarChar).Value = objeciMLiquidacionPoliza.NumeroPoliza
        cm.Parameters.Add("@FechaIngreso", SqlDbType.VarChar).Value = objeciMLiquidacionPoliza.FechaIngreso
        cm.Parameters.Add("@FechaEmision", SqlDbType.VarChar).Value = objeciMLiquidacionPoliza.FechaEmision
        cm.Parameters.Add("@IdCompra", SqlDbType.VarChar).Value = objeciMLiquidacionPoliza.IdCompra
        cm.Parameters.Add("@IdProducto", SqlDbType.VarChar).Value = objeciMLiquidacionPoliza.IdProducto
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeciMLiquidacionPoliza.IdBodega
        cm.Parameters.Add("@TipoProveedor", SqlDbType.Int).Value = objeciMLiquidacionPoliza.IdProveedor
        cm.Parameters.Add("@Cantidad", SqlDbType.Int).Value = objeciMLiquidacionPoliza.Cantidad
        cm.Parameters.Add("@REFFACTURA", SqlDbType.VarChar).Value = objeciMLiquidacionPoliza.REFFACTURA
        cm.Parameters.Add("@CostoUnitario", SqlDbType.Decimal).Value = objeciMLiquidacionPoliza.CostoUnitario
        cm.Parameters.Add("@CostoFOB", SqlDbType.Decimal).Value = objeciMLiquidacionPoliza.CostoFOB
        cm.Parameters.Add("@CIF", SqlDbType.NVarChar).Value = objeciMLiquidacionPoliza.CIF
        cm.Parameters.Add("@TotalFOBU$", SqlDbType.Decimal).Value = objeciMLiquidacionPoliza.TotalFOB
        cm.Parameters.Add("@CostoTotalU$", SqlDbType.Decimal).Value = objeciMLiquidacionPoliza.CostoTotal
        cm.Parameters.Add("@CostoUnitarioU$", SqlDbType.Decimal).Value = objeciMLiquidacionPoliza.CostoUnitarioU
        cm.Parameters.Add("@Fletes", SqlDbType.Decimal).Value = objeciMLiquidacionPoliza.Fletes
        cm.Parameters.Add("@Seguros", SqlDbType.Decimal).Value = objeciMLiquidacionPoliza.Seguros

        cm.Parameters.Add("@FactorCIF", SqlDbType.Decimal).Value = objeciMLiquidacionPoliza.FactorCIF
        cm.Parameters("@FactorCIF").SqlDbType = SqlDbType.Float

        cm.Parameters("@FactorCIF").Direction = ParameterDirection.Output
        cm.Parameters("@FactorCIF").Size = 50
        cm.Parameters.Add("@TC", SqlDbType.Decimal).Value = objeciMLiquidacionPoliza.TC
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeciMLiquidacionPoliza.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeciMLiquidacionPoliza.IdDMPoliza = IIf(IsDBNull(cm.Parameters("@IdDMPoliza").Value), 0, cm.Parameters("@IdDMPoliza").Value)
            objeciMLiquidacionPoliza.FactorCIF = IIf(IsDBNull(cm.Parameters("@FactorCIF").Value), 0, cm.Parameters("@FactorCIF").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        CerrarConexion()
        cm.Dispose()
    End Sub

    Public Sub Sp_Update_CIF(ByVal Empresa As Integer, NumeroPoliza As String, FactorCIF As Decimal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "Sp_Update_CIF", .Connection = Conexion}
        cm.Parameters.Add("@Id_Empresa", SqlDbType.Int).Value = Empresa
        cm.Parameters.Add("@NumeroPoliza", SqlDbType.VarChar).Value = NumeroPoliza
        cm.Parameters.Add("@FactorCIF", SqlDbType.Decimal).Value = FactorCIF

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        CerrarConexion()
        cm.Dispose()
    End Sub

    Public Sub fCalcularCostoCIF(ByVal Empresa As Integer, NumeroPoliza As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "fCalcularCostoCIF", .Connection = Conexion}
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = Empresa
        cm.Parameters.Add("@NumeroPoliza", SqlDbType.VarChar).Value = NumeroPoliza
        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        CerrarConexion()
        cm.Dispose()
    End Sub

    Public Sub fCalcularSegurosFletes(ByVal Empresa As Integer, NumeroPoliza As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "fCalcularSegurosFletes", .Connection = Conexion}
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = Empresa
        cm.Parameters.Add("@NumeroPoliza", SqlDbType.VarChar).Value = NumeroPoliza
        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        CerrarConexion()
        cm.Dispose()
    End Sub

    Public Sub SPDELETEPOLIZA(ByVal Empresa As Integer, IdDMPoliza As Integer, NumeroPoliza As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "Sp_delete_Poliza", .Connection = Conexion}
        cm.Parameters.Add("@Id_Empresa", SqlDbType.Int).Value = Empresa
        cm.Parameters.Add("@IdDMPoliza", SqlDbType.Int).Value = IdDMPoliza
        cm.Parameters.Add("@NumeroPoliza", SqlDbType.VarChar).Value = NumeroPoliza

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
        CerrarConexion()
        cm.Dispose()
    End Sub

    Public Sub Sp_delete_PolizaMaster(ByVal Empresa As Integer, NumeroPoliza As String, FechaIngreso As Date)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "Sp_delete_PolizaMaster", .Connection = Conexion}
        cm.Parameters.Add("@Id_Empresa", SqlDbType.Int).Value = Empresa
        cm.Parameters.Add("@NumeroPoliza", SqlDbType.VarChar).Value = NumeroPoliza
        cm.Parameters.Add("@FechaIngreso", SqlDbType.Date).Value = FechaIngreso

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
