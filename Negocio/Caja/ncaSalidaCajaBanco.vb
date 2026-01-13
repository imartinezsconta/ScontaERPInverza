Imports Datos

Public Class ncaSalidaCajaBanco
    Dim objncaSCB As New dcaSalidasCajaBancos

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

        objncaSCB.spcaSalidasBancos(IdEmpresa,
                                 IdSalidaCaja,
                                 IdCaja,
                                 Fecha,
                                 IdDocumento,
                                 IdAsiento,
                                 IdBanco,
                                 IdCuenta,
                                 NoCuenta,
                                 IdFormaPago,
                                 Referencia,
                                 Beneficiario,
                                 MonedaPago,
                                 MontoCordobas,
                                 MontoDolares,
                                 TC,
                                 TCP,
                                 MontoPagadoC,
                                 MontoPagadoD,
                                 Comision,
                                 Impuesto,
                                 Ajuste,
                                 Usuario)

    End Sub
End Class
