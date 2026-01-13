Public Class E_TipoAusencia
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTipoAusencia As Integer
    Private _Descripcion As String
    Private _Justificada As Boolean
    Private _Pagada As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_TipoAusencia()
        IdEmpresa = 0
        _IdTipoAusencia = 0
        _Descripcion = String.Empty
        _Justificada = False
        _Pagada = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"

    Public Property IdTipoAusencia() As Integer
        Get
            Return _IdTipoAusencia
        End Get
        Set(ByVal value As Integer)
            _IdTipoAusencia = value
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
    Public Property Justificada() As Boolean
        Get
            Return _Justificada
        End Get
        Set(ByVal value As Boolean)
            _Justificada = value
        End Set
    End Property
    Public Property Pagada() As Boolean
        Get
            Return _Pagada
        End Get
        Set(ByVal value As Boolean)
            _Pagada = value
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
