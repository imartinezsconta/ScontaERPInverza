
Imports Datos
Imports Entidades

Public Class ncaROCPagos
    Dim objnROCP As New dcaROCPagos

    Public Sub spcaROCPagos(ByVal ecaROCP As ecaROCPagos)
        objnROCP.spcaROCPagos(ecaROCP)
    End Sub
End Class