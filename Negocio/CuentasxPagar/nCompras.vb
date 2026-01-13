Imports Entidades
Imports Datos

Public Class nCompras
    Dim objnCompras As New dCompras

    Public Sub spfaCompras(objeCompras As efaCompras, objeComprasDetalle As efaComprasDetalle)
        objnCompras.spfaCompras(objeCompras, objeComprasDetalle)
    End Sub

    Public Sub spfaComprasDolares(objeCompras As efaCompras, objeComprasDetalle As efaComprasDetalle)
        objnCompras.spfaComprasDolares(objeCompras, objeComprasDetalle)
    End Sub
End Class
