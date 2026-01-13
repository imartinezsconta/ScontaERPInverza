Imports Datos
Imports Entidades

Public Class N_TiposPrestamo
    Dim objnTP As New D_TiposPrestamo

    Public Sub spTiposPrestamos(ByVal objeTP As E_TiposPrestamo)
        objnTP.spTiposPrestamos(objeTP)
    End Sub
End Class
