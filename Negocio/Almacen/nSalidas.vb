Imports Datos
Imports Entidades

Public Class nSalidas
    Implements IDisposable
    Dim objnSalidas As New dSalidas

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnSalidas IsNot Nothing Then
            objnSalidas.Dispose()
            objnSalidas = Nothing
        End If
    End Sub

    Public Sub acSalidas(objeSalidas As eSalidas, objeSalidasD As eSalidasDetalle)
        objnSalidas.acSalidas(objeSalidas, objeSalidasD)
    End Sub

    Public Sub DespacharSolicitudes(IdSalida As String, IdSolicitud As String, Descripcion As String, uc As String, um As String)
        objnSalidas.DespacharSolicitudes(IdSalida, IdSolicitud, Descripcion, uc, um)
    End Sub

    Public Sub DespacharSolicitudesOT(ByRef IdSalida As String, IdHojaTrabajo As String, Diagnostico As String, uc As String, um As String, idEmpresa As Integer)
        objnSalidas.DespacharSolicitudesOT(IdSalida, IdHojaTrabajo, Diagnostico, uc, um, idEmpresa)
    End Sub

    Public Sub AnularSalidas(IdSalida As String, uc As String, um As String, idEmpresa As Integer)
        objnSalidas.AnularSalidas(IdSalida, uc, um, idEmpresa)
    End Sub

    Public Sub acSalidasPC(objeSalidas As eSalidas, objeSalidasD As eSalidasDetalle)
        objnSalidas.acSalidasPC(objeSalidas, objeSalidasD)
    End Sub

    Public Sub acSalidasxCliente(objeSalidas As eSalidas, objeSalidasD As eSalidasDetalle)
        objnSalidas.acSalidasxCliente(objeSalidas, objeSalidasD)
    End Sub

    Public Sub spciDespacharSalidas(IdSalida As String, um As String, idEmpresa As Integer)
        objnSalidas.spciDespacharSalidas(IdSalida, um, idEmpresa)
    End Sub

    Public Sub spciDesaplicarSalidas(IdEmpresa As Integer, IdSalida As String, um As String)
        objnSalidas.spciDesaplicarSalidas(IdEmpresa, IdSalida, um)
    End Sub

    Public Function spImprimirSalidas(IdSalida As String) As DataSet
        Return objnSalidas.spImprimirSalidas(IdSalida)
    End Function
End Class
