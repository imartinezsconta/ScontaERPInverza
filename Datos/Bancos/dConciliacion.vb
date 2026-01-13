Imports System.Data.SqlClient
Imports Entidades

Public Class dConciliacion : Inherits dConectarBD

    Public Sub spbcConciliacionCordobas(objeConc As eConciliacion, objeConcDet As eConciliacionDetalle)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spbcConciliacionCordobas", .CommandTimeout = 1200, .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeConc.IdEmpresa
        cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objeConc.IdBanco
        cm.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = objeConc.IdCuenta
        If objeConc.IdConciliacion = 0 Then
            cm.Parameters.Add("@IdConciliacion", SqlDbType.VarChar).Value = objeConc.IdConciliacion
            cm.Parameters("@IdConciliacion").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdConciliacion").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdConciliacion", SqlDbType.VarChar).Value = objeConc.IdConciliacion
        End If

        cm.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = objeConc.NoCuenta
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeConc.Fecha
        cm.Parameters.Add("@Periodo", SqlDbType.Int).Value = objeConc.Periodo
        cm.Parameters.Add("@TC", SqlDbType.Float).Value = objeConc.TC
        cm.Parameters.Add("@SaldoInicial", SqlDbType.Float).Value = objeConc.SaldoInicial
        cm.Parameters.Add("@Ingresos", SqlDbType.Float).Value = objeConc.Ingresos
        cm.Parameters.Add("@Egresos", SqlDbType.Float).Value = objeConc.Egresos
        cm.Parameters.Add("@IngresosFlotantes", SqlDbType.Float).Value = objeConc.IngresosFlotantes
        cm.Parameters.Add("@EgresosFlotantes", SqlDbType.Float).Value = objeConc.EgresosFlotantes
        cm.Parameters.Add("@SaldoBanco", SqlDbType.Float).Value = objeConc.SaldoBanco
        cm.Parameters.Add("@Finalizada", SqlDbType.Bit).Value = objeConc.Finalizada
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeConc.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeConc.IdConciliacion = IIf(IsDBNull(cm.Parameters("@IdConciliacion").Value), "", cm.Parameters("@IdConciliacion").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spConciliaDetalle(IdEmpresa As Integer, SaldoBanco As Double, IdConciliacion As Integer, Linea As Integer, Banco As Boolean, Local As Boolean, Usuario As String, IdBanco As Integer, IdCuenta As Integer)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spConciliaDetalle", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cmd.Parameters.Add("@SaldoBanco", SqlDbType.Float).Value = SaldoBanco
        cmd.Parameters.Add("@IdConciliacion", SqlDbType.Int).Value = IdConciliacion
        cmd.Parameters.Add("@Linea", SqlDbType.Int).Value = Linea
        cmd.Parameters.Add("@Banco", SqlDbType.Bit).Value = Banco
        cmd.Parameters.Add("@Local", SqlDbType.Bit).Value = Local
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario
        cmd.Parameters.Add("@IdBanco", SqlDbType.Int).Value = IdBanco
        cmd.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = IdCuenta

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub spbcConciliacionDolares(objeConc As eConciliacion, objeConcDet As eConciliacionDetalle)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spbcConciliacionDolares", .Connection = Conexion, .CommandTimeout = 1200}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeConc.IdEmpresa
        cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objeConc.IdBanco
        cm.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = objeConc.IdCuenta
        If objeConc.IdConciliacion = 0 Then
            cm.Parameters.Add("@IdConciliacion", SqlDbType.VarChar).Value = objeConc.IdConciliacion
            cm.Parameters("@IdConciliacion").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdConciliacion").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdConciliacion", SqlDbType.VarChar).Value = objeConc.IdConciliacion
        End If

        cm.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = objeConc.NoCuenta
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeConc.Fecha
        cm.Parameters.Add("@Periodo", SqlDbType.Int).Value = objeConc.Periodo
        cm.Parameters.Add("@TC", SqlDbType.Float).Value = objeConc.TC
        cm.Parameters.Add("@SaldoInicialD", SqlDbType.Float).Value = objeConc.SaldoInicial
        cm.Parameters.Add("@IngresosD", SqlDbType.Float).Value = objeConc.Ingresos
        cm.Parameters.Add("@EgresosD", SqlDbType.Float).Value = objeConc.Egresos
        cm.Parameters.Add("@IngresosFlotantesD", SqlDbType.Float).Value = objeConc.IngresosFlotantes
        cm.Parameters.Add("@EgresosFlotantesD", SqlDbType.Float).Value = objeConc.EgresosFlotantes
        cm.Parameters.Add("@SaldoBancoD", SqlDbType.Float).Value = objeConc.SaldoBancoD
        cm.Parameters.Add("@Finalizada", SqlDbType.Bit).Value = objeConc.Finalizada
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeConc.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeConc.IdConciliacion = IIf(IsDBNull(cm.Parameters("@IdConciliacion").Value), "", cm.Parameters("@IdConciliacion").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spConciliaDetalleDolares(IdEmpresa As Integer, SaldoBanco As Double, IdConciliacion As Integer, Linea As Integer, Banco As Boolean, Local As Boolean, Usuario As String, IdBanco As Integer, IdCuenta As Integer)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spConciliaDetalleDolares", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cmd.Parameters.Add("@SaldoBanco", SqlDbType.Float).Value = SaldoBanco
        cmd.Parameters.Add("@IdConciliacion", SqlDbType.Int).Value = IdConciliacion
        cmd.Parameters.Add("@Linea", SqlDbType.Int).Value = Linea
        cmd.Parameters.Add("@Banco", SqlDbType.Bit).Value = Banco
        cmd.Parameters.Add("@Local", SqlDbType.Bit).Value = Local
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario
        cmd.Parameters.Add("@IdBanco", SqlDbType.Int).Value = IdBanco
        cmd.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = IdCuenta

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub
End Class
