Imports Datos
Imports Entidades

Public Class N_ColaboradorPPagos
    Dim objNegColaboradorPPagos As New D_ColaboradorPPagos

    Public Sub abColaboradorPPagos(ByVal objEntColaboradorPPagos As E_ColaboradorPrestamoPagos)
        objNegColaboradorPPagos.abColaboradorPPagos(objEntColaboradorPPagos)
    End Sub

End Class
