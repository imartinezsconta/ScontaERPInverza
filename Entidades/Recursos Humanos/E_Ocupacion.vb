Public Class E_Ocupacion
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdOcupacion As Integer
    Private _Descripcion As String
    Private _Profesional As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub L_Ocupacion()
        IdEmpresa = 0
        _IdOcupacion = 0
        _Descripcion = String.Empty
        _Profesional = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdOcupacion() As Integer
        Get
            Return _IdOcupacion
        End Get
        Set(ByVal value As Integer)
            _IdOcupacion = value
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
    Public Property Profesional() As Boolean
        Get
            Return _Profesional
        End Get
        Set(ByVal value As Boolean)
            _Profesional = value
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

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property
#End Region
End Class
