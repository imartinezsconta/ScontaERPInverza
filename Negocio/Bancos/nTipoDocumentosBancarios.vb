Imports Datos
Imports Entidades

Public Class nTipoDocumentosBancarios
    Dim objdTDB As New dTipoDocumentosBancarios

    Public Sub spTipoDocumentosBancos(objeTDB As eTipoDocumentosBancarios)
        objdTDB.spTipoDocumentosBancos(objeTDB)
    End Sub
End Class
