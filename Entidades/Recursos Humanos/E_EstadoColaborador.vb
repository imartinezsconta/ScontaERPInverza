Public Class E_EstadoColaborador
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEstadoEmpleado As Integer
    Private _Descripcion As String
    Private _Activo As Boolean
    Private _Pago As Boolean
    Private _InactivaColaborador As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_EstadoColaborador()
        IdEmpresa = 0
        _IdEstadoEmpleado = 0
        _Descripcion = String.Empty
        _Activo = False
        _Pago = False
        _InactivaColaborador = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEstadoEmpleado() As Integer
        Get
            Return _IdEstadoEmpleado
        End Get
        Set(ByVal value As Integer)
            _IdEstadoEmpleado = value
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
    Public Property Activo() As Boolean
        Get
            Return _Activo
        End Get
        Set(ByVal value As Boolean)
            _Activo = value
        End Set
    End Property
    Public Property Pago() As Boolean
        Get
            Return _Pago
        End Get
        Set(ByVal value As Boolean)
            _Pago = value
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

    Public Property InactivaColaborador As Boolean
        Get
            Return _InactivaColaborador
        End Get
        Set(value As Boolean)
            _InactivaColaborador = value
        End Set
    End Property
#End Region
End Class
