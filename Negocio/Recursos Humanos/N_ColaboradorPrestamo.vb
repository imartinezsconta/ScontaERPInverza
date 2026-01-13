Imports Datos
Imports Entidades

Public Class N_ColaboradorPrestamo
    Dim objNegColaboradorPrestamo As New D_ColaboradorPrestamo

    Public Sub abColaboradorPrestamo(ByVal objEntCPrestamo As E_ColaboradorPrestamo)
        objNegColaboradorPrestamo.abColaboradorPrestamo(objEntCPrestamo)
    End Sub

End Class
