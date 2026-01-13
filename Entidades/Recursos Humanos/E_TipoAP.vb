Public Class E_TipoAP
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTA As Integer
    Private _Descripcion As String
    Private _Clasificacion As String
    Private _TipoNovedad As String
    Private _IdEstadoEmpleado As Integer
    Private _Requerimiento As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_TipoAP()
        IdEmpresa = 0
        _IdTA = 0
        _Descripcion = String.Empty
        _Clasificacion = String.Empty
        TipoNovedad = String.Empty
        IdEstadoEmpleado = 0
        Requerimiento = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdTA() As Integer
        Get
            Return _IdTA
        End Get
        Set(ByVal value As Integer)
            _IdTA = value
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
    Public Property Clasificacion() As String
        Get
            Return _Clasificacion
        End Get
        Set(ByVal value As String)
            _Clasificacion = value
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

    Public Property TipoNovedad As String
        Get
            Return _TipoNovedad
        End Get
        Set(value As String)
            _TipoNovedad = value
        End Set
    End Property

    Public Property IdEstadoEmpleado As Integer
        Get
            Return _IdEstadoEmpleado
        End Get
        Set(value As Integer)
            _IdEstadoEmpleado = value
        End Set
    End Property

    Public Property Requerimiento As String
        Get
            Return _Requerimiento
        End Get
        Set(value As String)
            _Requerimiento = value
        End Set
    End Property
#End Region
End Class
