Imports Datos
Imports Entidades

Public Class nEmpresas
    Dim objnEmpresas As New dEmpresas

    Public Sub ac_Empresas(ByVal objEmpresas As ecEmpresas)
        objnEmpresas.ac_Empresas(objEmpresas)
    End Sub

    Public Function ImprimirEmpresas() As DataSet
        Return objnEmpresas.ImprimirEmpresas
    End Function
End Class
