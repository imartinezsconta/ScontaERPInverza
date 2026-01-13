Imports Datos
Imports Entidades

Public Class nfaPagoFactura

    Public objnfaPagoFactura As New dfaPagoFactura

    Public Sub spfaPagoFactura(objefaPagoFactura As efaPagoFactura)
        objnfaPagoFactura.spfaPagoFactura(objefaPagoFactura)
    End Sub

    Public Sub spFacturasPago(objefaPagoFactura As efaPagoFactura)
        objnfaPagoFactura.spFacturasPago(objefaPagoFactura)
    End Sub
End Class
