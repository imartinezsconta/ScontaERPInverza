Public Class e_cConfiguracion
#Region "Atributos"
    Private _IdEmpresa As String
    Private _Id As Integer
    Private _Descripcion As String
    Private _Cuenta As String
    Private _Afectacion As String
    Private _Activa As Boolean
    Private _ReportesFiscales As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub c_cConfiguracion()
        _IdEmpresa = String.Empty
        _Id = 0
        _Descripcion = String.Empty
        Cuenta = String.Empty
        Afectacion = String.Empty
        _Activa = False
        ReportesFiscales = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"

    Public Property IdEmpresa() As String
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As String)
            _IdEmpresa = value
        End Set
    End Property
    Public Property Id() As Integer
        Get
            Return _Id
        End Get
        Set(ByVal value As Integer)
            _Id = value
        End Set
    End Property
    Public Property Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property


    Public Property Activa() As Boolean
        Get
            Return _Activa
        End Get
        Set(ByVal value As Boolean)
            _Activa = value
        End Set
    End Property

    Public Property Uc() As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property
    Public Property Um() As String
        Get
            Return _um
        End Get
        Set(ByVal value As String)
            _um = value
        End Set
    End Property

    Public Property Cuenta As String
        Get
            Return _Cuenta
        End Get
        Set(value As String)
            _Cuenta = value
        End Set
    End Property

    Public Property Afectacion As String
        Get
            Return _Afectacion
        End Get
        Set(value As String)
            _Afectacion = value
        End Set
    End Property

    Public Property ReportesFiscales As Boolean
        Get
            Return _ReportesFiscales
        End Get
        Set(value As Boolean)
            _ReportesFiscales = value
        End Set
    End Property
#End Region
End Class

