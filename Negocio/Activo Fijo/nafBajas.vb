Imports Entidades
Imports Datos

Public Class nafBajas
    Dim objnafBajas As New dafBajas

    Public Sub spafBajas(ByVal objeafBajas As eafBajas)
        objnafBajas.spafBajas(objeafBajas)
    End Sub
    Public Sub spafBajasSoportes(ByVal objeafBajasSoportes As eafBajasSoportes)
        objnafBajas.spafBajasSoportes(objeafBajasSoportes)
    End Sub

End Class
