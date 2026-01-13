Imports Datos
Imports Entidades

Public Class nConexionBD
    Dim objnCon As New dConexionBD

    Public Sub ConfigurarPlataformaBD(ByRef eCon As eConexionBD)
        objnCon.ConfigurarPlataformaBD(eCon)
    End Sub

End Class
