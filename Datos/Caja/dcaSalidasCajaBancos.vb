Imports System.Data.SqlClient

Public Class dcaSalidasCajaBancos : Inherits dConectarBD
    Public Sub spcaSalidasBancos(ByRef IdEmpresa As Integer,
                                 ByRef IdSalidaCaja As Integer,
                                 ByRef IdCaja As Integer,
                                 ByRef Fecha As String,
                                 ByRef IdDocumento As String,
                                 ByRef IdAsiento As String,
                                 ByRef IdBanco As Integer,
                                 ByRef IdCuenta As Integer,
                                 ByRef NoCuenta As String,
                                 ByRef IdFormaPago As Integer,
                                 ByRef Referencia As String,
                                 ByRef Beneficiario As String,
                                 ByRef MonedaPago As String,
                                 ByRef MontoCordobas As Double,
                                 ByRef MontoDolares As Double,
                                 ByRef TC As Double,
                                 ByRef TCP As Double,
                                 ByRef MontoPagadoC As Double,
                                 ByRef MontoPagadoD As Double,
                                 ByRef Comision As Double,
                                 ByRef Impuesto As Double,
                                 ByRef Ajuste As Double,
                                 ByRef Usuario As String)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaSalidasBancos", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        If IdSalidaCaja = 0 Then
            cmd.Parameters.Add("@IdSalidaCaja", SqlDbType.Int).Value = IdSalidaCaja
            cmd.Parameters("@IdSalidaCaja").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdSalidaCaja").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdSalidaCaja", SqlDbType.Int).Value = IdSalidaCaja
        End If
        cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = IdCaja
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = Fecha
        cmd.Parameters.Add("@IdDocumento", SqlDbType.VarChar).Value = IdDocumento
        cmd.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = IdAsiento
        cmd.Parameters.Add("@IdBanco", SqlDbType.Int).Value = IdBanco
        cmd.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = IdCuenta
        cmd.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = NoCuenta
        cmd.Parameters.Add("@IdFormaPago", SqlDbType.Int).Value = IdFormaPago
        cmd.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = Referencia
        cmd.Parameters.Add("@Beneficiario", SqlDbType.VarChar).Value = Beneficiario
        cmd.Parameters.Add("@MonedaPago", SqlDbType.VarChar).Value = MonedaPago
        cmd.Parameters.Add("@MontoC", SqlDbType.Float).Value = MontoCordobas
        cmd.Parameters.Add("@MontoD", SqlDbType.Float).Value = MontoDolares
        cmd.Parameters.Add("@TC", SqlDbType.Float).Value = TC
        cmd.Parameters.Add("@TCP", SqlDbType.Float).Value = TCP
        cmd.Parameters.Add("@MontoPagadoC", SqlDbType.Float).Value = MontoPagadoC
        cmd.Parameters.Add("@MontoPagadoD", SqlDbType.Float).Value = MontoPagadoD
        cmd.Parameters.Add("@Comision", SqlDbType.Float).Value = Comision
        cmd.Parameters.Add("@Impuesto", SqlDbType.Float).Value = Impuesto
        cmd.Parameters.Add("@Ajuste", SqlDbType.Float).Value = Ajuste
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            IdSalidaCaja = IIf(IsDBNull(cmd.Parameters("@IdSalidaCaja").Value), 0, cmd.Parameters("@IdSalidaCaja").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
