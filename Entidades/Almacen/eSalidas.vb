Public Class eSalidas
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdSalida As String
    Private _Fecha As String
    Private _Descripcion As String
    Private _IdProyecto As Integer
    Private _IdCliente As Integer
    Private _IdFacturaRenta As String
    Private _IdHojaTrabajo As String
    Private _IdSolicitud As String
    Private _TipoSalida As String
    Private _Aplicada As Boolean
    Private _Anulada As Boolean
    Private _AnuladaPor As String
    Private _FechaAnulacion As String
    Private _IdBodega As Integer
    Private _RecibidoPor As String
    Private _EntregadoPor As String
    Private _IdRequisa As String
    Private _CuentaContable As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dSalidas()
        _IdEmpresa = 0
        _IdSalida = String.Empty
        _Fecha = String.Empty
        _Descripcion = String.Empty
        _IdProyecto = 0
        _IdCliente = 0
        _IdFacturaRenta = String.Empty
        _IdHojaTrabajo = String.Empty
        _IdSolicitud = String.Empty
        _TipoSalida = String.Empty
        _Aplicada = False
        _Anulada = False
        _AnuladaPor = String.Empty
        _FechaAnulacion = String.Empty
        _IdBodega = 0
        _RecibidoPor = String.Empty
        _EntregadoPor = String.Empty
        _IdRequisa = String.Empty
        CuentaContable = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Anulada As Boolean
        Get
            Return _Anulada
        End Get
        Set(ByVal value As Boolean)
            _Anulada = value
        End Set
    End Property
    Public Property AnuladaPor As String
        Get
            Return _AnuladaPor
        End Get
        Set(ByVal value As String)
            _AnuladaPor = value
        End Set
    End Property
    Public Property Aplicada As Boolean
        Get
            Return _Aplicada
        End Get
        Set(ByVal value As Boolean)
            _Aplicada = value
        End Set
    End Property
    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property EntregadoPor As String
        Get
            Return _EntregadoPor
        End Get
        Set(ByVal value As String)
            _EntregadoPor = value
        End Set
    End Property
    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(ByVal value As String)
            _Fecha = value
        End Set
    End Property
    Public Property FechaAnulacion As String
        Get
            Return _FechaAnulacion
        End Get
        Set(ByVal value As String)
            _FechaAnulacion = value
        End Set
    End Property
    Public Property IdBodega As Integer
        Get
            Return _IdBodega
        End Get
        Set(ByVal value As Integer)
            _IdBodega = value
        End Set
    End Property
    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(ByVal value As Integer)
            _IdCliente = value
        End Set
    End Property
    Public Property IdFacturaRenta As String
        Get
            Return _IdFacturaRenta
        End Get
        Set(ByVal value As String)
            _IdFacturaRenta = value
        End Set
    End Property
    Public Property IdHojaTrabajo As String
        Get
            Return _IdHojaTrabajo
        End Get
        Set(ByVal value As String)
            _IdHojaTrabajo = value
        End Set
    End Property
    Public Property IdProyecto As Integer
        Get
            Return _IdProyecto
        End Get
        Set(ByVal value As Integer)
            _IdProyecto = value
        End Set
    End Property
    Public Property IdRequisa As String
        Get
            Return _IdRequisa
        End Get
        Set(ByVal value As String)
            _IdRequisa = value
        End Set
    End Property
    Public Property IdSalida As String
        Get
            Return _IdSalida
        End Get
        Set(ByVal value As String)
            _IdSalida = value
        End Set
    End Property
    Public Property IdSolicitud As String
        Get
            Return _IdSolicitud
        End Get
        Set(ByVal value As String)
            _IdSolicitud = value
        End Set
    End Property
    Public Property RecibidoPor As String
        Get
            Return _RecibidoPor
        End Get
        Set(ByVal value As String)
            _RecibidoPor = value
        End Set
    End Property
    Public Property TipoSalida As String
        Get
            Return _TipoSalida
        End Get
        Set(ByVal value As String)
            _TipoSalida = value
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
    Public Property Um As String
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
        Set(ByVal value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property CuentaContable As String
        Get
            Return _CuentaContable
        End Get
        Set(value As String)
            _CuentaContable = value
        End Set
    End Property
#End Region

End Class
