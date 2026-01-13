Imports Datos
Imports Entidades

Public Class nDocumentos
    Dim objnDocumentos As New dDocumentos

    Public Sub ac_Documentos(ByVal objDocumentos As e_cDocumentos)
        objnDocumentos.ac_Documentos(objDocumentos)
    End Sub

    Public Function ImprimirDocumentos() As DataSet
        Return objnDocumentos.ImprimirDocumentos
    End Function
End Class
