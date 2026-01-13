Imports Datos
Imports Entidades

Public Class NcaCajas
    Dim objncaCajas As New dcaCajas

    Public Sub CaCajas(objecaCajas As ecaCajas)
        objncaCajas.spcaCajas(objecaCajas)
    End Sub

    Public Sub spcaCajasDolares(objecaCajas As ecaCajas)
        objncaCajas.spcaCajasDolares(objecaCajas)
    End Sub

End Class
