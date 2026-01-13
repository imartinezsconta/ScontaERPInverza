Imports Datos
Imports Entidades

Public Class nTipoAsiento
    Dim objnTipoAsiento As New dTipoAsiento

    Public Sub ac_TipoAsiento(ByVal objTipoAsiento As e_cTipoAsiento)
        objnTipoAsiento.ac_TipoAsiento(objTipoAsiento)
    End Sub

    Public Function ImprimirTA() As DataSet
        Return objnTipoAsiento.ImprimirTA
    End Function
End Class
