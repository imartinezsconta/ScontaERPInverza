Public Class ecaCajasxUsuario
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdUsuario As String
    Private _IdCaja As Integer
    Private _Activa As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaCajasxUsuario()
        IdEmpresa = 0
        IdUsuario = String.Empty
        IdCaja = 0
        _Activa = False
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

    Public Property IdUsuario As String
        Get
            Return _IdUsuario
        End Get
        Set(value As String)
            _IdUsuario = value
        End Set
    End Property

    Public Property IdCaja As Integer
        Get
            Return _IdCaja
        End Get
        Set(value As Integer)
            _IdCaja = value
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

    Public Property Activa As Boolean
        Get
            Return _Activa
        End Get
        Set(value As Boolean)
            _Activa = value
        End Set
    End Property
#End Region

End Class
