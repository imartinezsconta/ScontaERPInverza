Imports Datos
Imports Entidades

Public Class ncaFormasPago
    Dim objncaFormasPago As New dcaFormasPago

    Public Sub spcaFormasPago(ByVal objeFormasPago As ecaFormasPago)
        objncaFormasPago.spcaFormasPago(objeFormasPago)
    End Sub
End Class
