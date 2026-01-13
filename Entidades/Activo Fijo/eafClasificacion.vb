Public Class eafClasificacion
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _Clasificacion As String
    Private _ClasificacionPadre As String
    Private _Nivel As Integer
    Private _Descripcion As String
    Private _Abrevicacion As String
    Private _VidaUtil As Integer
    Private _Transaccional As Boolean
    Private _Activa As Boolean
    Private _CCRevaluacion As String
    Private _CCActivo As String
    Private _CCDepAcum As String
    Private _CCGastosDep As String
    Private _CCGananciaVenta As String
    Private _CCPerdidaVenta As String
    Private _CCCaja As String
    Private _CCGastosDonacion As String
    Private _CCPerdidaDaño As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub c_cCatalogoContable()
        _IdEmpresa = 0
        Clasificacion = String.Empty
        ClasificacionPadre = String.Empty
        _Nivel = 0
        _Descripcion = String.Empty
        Abrevicacion = String.Empty
        VidaUtil = 0
        _Transaccional = False
        _Activa = False
        _CCRevaluacion = String.Empty
        CCActivo = String.Empty
        CCDepAcum = String.Empty
        CCGastosDep = String.Empty
        CCGananciaVenta = String.Empty
        CCPerdidaVenta = String.Empty
        CCCaja = String.Empty
        CCGastosDonacion = String.Empty
        CCPerdidaDaño = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpresa() As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property Nivel() As Integer
        Get
            Return _Nivel
        End Get
        Set(ByVal value As Integer)
            _Nivel = value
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

    Public Property Transaccional() As Boolean
        Get
            Return _Transaccional
        End Get
        Set(ByVal value As Boolean)
            _Transaccional = value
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

    Public Property Clasificacion As String
        Get
            Return _Clasificacion
        End Get
        Set(value As String)
            _Clasificacion = value
        End Set
    End Property

    Public Property ClasificacionPadre As String
        Get
            Return _ClasificacionPadre
        End Get
        Set(value As String)
            _ClasificacionPadre = value
        End Set
    End Property

    Public Property CCRevaluacion As String
        Get
            Return _CCRevaluacion
        End Get
        Set(value As String)
            _CCRevaluacion = value
        End Set
    End Property

    Public Property CCActivo As String
        Get
            Return _CCActivo
        End Get
        Set(value As String)
            _CCActivo = value
        End Set
    End Property

    Public Property CCDepAcum As String
        Get
            Return _CCDepAcum
        End Get
        Set(value As String)
            _CCDepAcum = value
        End Set
    End Property

    Public Property CCGastosDep As String
        Get
            Return _CCGastosDep
        End Get
        Set(value As String)
            _CCGastosDep = value
        End Set
    End Property

    Public Property CCGananciaVenta As String
        Get
            Return _CCGananciaVenta
        End Get
        Set(value As String)
            _CCGananciaVenta = value
        End Set
    End Property

    Public Property CCPerdidaVenta As String
        Get
            Return _CCPerdidaVenta
        End Get
        Set(value As String)
            _CCPerdidaVenta = value
        End Set
    End Property

    Public Property CCCaja As String
        Get
            Return _CCCaja
        End Get
        Set(value As String)
            _CCCaja = value
        End Set
    End Property

    Public Property VidaUtil As Integer
        Get
            Return _VidaUtil
        End Get
        Set(value As Integer)
            _VidaUtil = value
        End Set
    End Property

    Public Property CCGastosDonacion As String
        Get
            Return _CCGastosDonacion
        End Get
        Set(value As String)
            _CCGastosDonacion = value
        End Set
    End Property

    Public Property Abrevicacion As String
        Get
            Return _Abrevicacion
        End Get
        Set(value As String)
            _Abrevicacion = value
        End Set
    End Property

    Public Property CCPerdidaDaño As String
        Get
            Return _CCPerdidaDaño
        End Get
        Set(value As String)
            _CCPerdidaDaño = value
        End Set
    End Property
#End Region
End Class
