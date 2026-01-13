Public Class eReporteArchivos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdArchivo As Integer
    Private _Modulo As Integer
    Private _Archivo As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dReporteArchivos()
        IdEmpresa = 0
        IdArchivo = 0
        Modulo = 0
        Archivo = String.Empty
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property IdArchivo As Integer
        Get
            Return _IdArchivo
        End Get
        Set(value As Integer)
            _IdArchivo = value
        End Set
    End Property

    Public Property Modulo As Integer
        Get
            Return _Modulo
        End Get
        Set(value As Integer)
            _Modulo = value
        End Set
    End Property

    Public Property Archivo As String
        Get
            Return _Archivo
        End Get
        Set(value As String)
            _Archivo = value
        End Set
    End Property

    Public Property Uc As String
        Get
            Return _uc
        End Get
        Set(value As String)
            _uc = value
        End Set
    End Property

    Public Property Um As String
        Get
            Return _um
        End Get
        Set(value As String)
            _um = value
        End Set
    End Property
#End Region
End Class
