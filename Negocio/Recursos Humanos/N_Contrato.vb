Imports Datos
Imports Entidades

Public Class N_Contrato
    Dim objNegContrato As New D_Contrato

    Public Sub abColaboradorContrato(ByVal objEntColContrato As E_ColaboradorContrato)
        objNegContrato.abColaboradorContrato(objEntColContrato)
    End Sub
End Class
