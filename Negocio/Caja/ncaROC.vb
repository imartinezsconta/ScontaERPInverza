Imports Entidades
Imports Datos

Public Class ncaROC
    Dim objncaROC As New dcaROC

    Public Sub spcaROC(ByVal objecaROC As ecaROC, Opc As Boolean)
        objncaROC.spcaROC(objecaROC, Opc)
    End Sub
End Class
