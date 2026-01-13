Imports Datos
Imports Entidades

Public Class nfaClientesContrato
    Dim objNegClientesContrato As New dfaClientesContrato

    Public Sub spClientesContrato(ByVal objEntClienteContrato As efaClientesContrato)
        objNegClientesContrato.spClientesContrato(objEntClienteContrato)
    End Sub
End Class
