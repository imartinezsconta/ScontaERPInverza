Imports Datos
Imports Entidades

Public Class ncaTipoEgreso
    Dim ncaTipoEgreso As New dcaTipoEgreso

    Public Sub CaTipoEgreso(objecaTipoEgreso As ecaTipoEgreso)
        ncaTipoEgreso.spcaTipoEgreso(objecaTipoEgreso)
    End Sub
End Class
