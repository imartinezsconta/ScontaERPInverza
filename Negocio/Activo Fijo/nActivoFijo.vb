Imports Datos
Imports Entidades

Public Class nActivoFijo
    Dim objnafActivoFijo As New dActivoFijo

    Public Sub spafActivoFijo(ByVal objeafActivoFijo As eActivoFijo, ByVal objafActivoFijoDetalle As eActivoFijoDetalle)
        objnafActivoFijo.spafActivoFijo(objeafActivoFijo, objafActivoFijoDetalle)
    End Sub

    Public Sub spafActivosSoportes(ByVal eafAS As eafActivosSoportes)
        objnafActivoFijo.spafActivosSoportes(eafAS)
    End Sub

    Public Sub spActualizarImagenActivoFijo(ByVal objafActivoFijoDetalle As eActivoFijoDetalle)
        objnafActivoFijo.spActualizarImagenActivoFijo(objafActivoFijoDetalle)
    End Sub

    Public Sub spafCargaMasiva(ByVal objeafCM As eafCargaMasiva)
        objnafActivoFijo.spafCargaMasiva(objeafCM)
    End Sub
End Class
