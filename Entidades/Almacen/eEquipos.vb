
Public Class eEquipos
#Region "Atributos"
    Private _Codigo As String
    Private _IdEmpresa As Integer
    Private _Equipo As String
    Private _Marca As String
    Private _Modelo As String
    Private _Serie As String
    Private _Placa As String
    Private _Circulacion As Byte()
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub d_Equipos()
        _IdEmpresa = 0
        _Codigo = String.Empty
        _Equipo = String.Empty
        _Marca = String.Empty
        _Modelo = String.Empty
        _Serie = String.Empty
        _Placa = String.Empty
        _Circulacion = Nothing
        _uc = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Circulacion As Byte()
        Get
            Return _Circulacion
        End Get
        Set(ByVal value As Byte())
            _Circulacion = value
        End Set
    End Property
    Public Property Codigo As String
        Get
            Return _Codigo
        End Get
        Set(ByVal value As String)
            _Codigo = value
        End Set
    End Property
    Public Property Equipo As String
        Get
            Return _Equipo
        End Get
        Set(ByVal value As String)
            _Equipo = value
        End Set
    End Property
    Public Property Marca As String
        Get
            Return _Marca
        End Get
        Set(ByVal value As String)
            _Marca = value
        End Set
    End Property
    Public Property Modelo As String
        Get
            Return _Modelo
        End Get
        Set(ByVal value As String)
            _Modelo = value
        End Set
    End Property
    Public Property Placa As String
        Get
            Return _Placa
        End Get
        Set(ByVal value As String)
            _Placa = value
        End Set
    End Property
    Public Property Serie As String
        Get
            Return _Serie
        End Get
        Set(ByVal value As String)
            _Serie = value
        End Set
    End Property
    Public Property Uc As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
        End Set
    End Property
#End Region
End Class
