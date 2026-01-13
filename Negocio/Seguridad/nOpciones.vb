Imports Entidades
Imports Datos

Public Class nOpciones
    Implements IDisposable
    Dim objdOpciones As New dOpciones

    Public Sub Dispose() Implements IDisposable.Dispose
        If objdOpciones IsNot Nothing Then
            objdOpciones.Dispose()
            objdOpciones = Nothing
        End If
    End Sub

    Public Sub spOpciones(objeOpciones As cOpciones)
        objdOpciones.spOpciones(objeOpciones)
    End Sub
End Class
