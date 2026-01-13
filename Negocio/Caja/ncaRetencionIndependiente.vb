Imports Datos
Imports Entidades

Public Class ncaRetencionIndependiente
    Dim objncaRetIndep As New dcaRetencionIndependiente

    Public Sub spcaRetIndep(ByVal ObjecaRetIndep As ecaRetencionIndependiente)
        objncaRetIndep.spcaRetIndep(ObjecaRetIndep)
    End Sub
End Class
