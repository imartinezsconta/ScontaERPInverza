Imports Entidades
Imports Datos

Public Class ncaROCSoportes
    Dim objncaRS As New dcaROCSoportes

    Public Sub spcaROCSoportes(ByVal objecaRS As ecaROCSoportes)
        objncaRS.spcaROCSoportes(objecaRS)
    End Sub
End Class
