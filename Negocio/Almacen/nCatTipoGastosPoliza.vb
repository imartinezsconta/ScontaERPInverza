Imports Entidades
Imports Datos
Public Class nCatTipoGastosPoliza
    Dim objNegCatTipoGastosPoliza As New dCatTipoGastosPoliza

    Public Sub abCatTipoGastosPoliza(ByVal objEntCatTipoGastosPoliza As eCatTipoGastosPoliza)
        objNegCatTipoGastosPoliza.spCatTipoGastosPoliza(objEntCatTipoGastosPoliza)
    End Sub
End Class
