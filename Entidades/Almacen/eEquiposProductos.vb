Public Class eEquiposProductos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEquipoProducto As String
    Private _IdEPPadre As String
    Private _CodigoAlterno As String
    Private _CodigoAnterior As String
    Private _Nivel As Integer
    Private _IdInventario As String
    Private _IdVenta As String
    Private _Descripcion As String
    Private _UnidadMedida As String
    Private _IdMarca As Integer
    Private _CodigoSAC As String
    Private _PrecioVenta As Double
    Private _NumeroVIN As String
    Private _NumeroMotor As String
    Private _Marca As String
    Private _Modelo As String
    Private _TipoCombustible As String
    Private _CapacidadTanque As Double
    Private _CapacidadPasajeros As Integer
    Private _Rendimiento As String
    Private _Aplicaciones As String
    Private _Imagen As Byte()
    Private _IdBodegaPermanente As Integer
    Private _Minimo As Double
    Private _Maximo As Double
    Private _Transaccional As Boolean
    Private _Activa As Boolean
    Private _CCInventario As String
    Private _CCCosto As String
    Private _CCVentas As String
    Private _CCDescuentos As String
    Private _EsActivo As Boolean
    Private _TipoProducto As String
    Private _Servicio As Boolean
    Private _PrecioDolarizado As Boolean
    Private _Combo As Boolean
    Private _ComboDinamico As Boolean
    Private _uc As String
    Private _um As String
    Private _IdCentroCosto As Integer
    Private _TipoVehiculo As String
    Private _Clase As String
    Private _Color As String
    Private _Chasis As String
    Private _Motor As String
    Private _VIN As String
    Private _Cilindros As String
    Private _Cilindraje As String
    Private _Combustible As String
    Private _NumeroAsientos As Integer
    Private _NumeroPasajeros As Integer
    Private _Declaracion As String
    Private _Año As Integer
    Private _Margen As Double
    Private _Velocidades As String
#End Region

#Region "Constructor"
    Public Sub dEquiposProductos()
        IdEmpresa = 0
        _IdEquipoProducto = String.Empty
        _IdEPPadre = String.Empty
        _CodigoAlterno = String.Empty
        _CodigoAnterior = String.Empty
        _Nivel = 0
        _IdInventario = String.Empty
        _IdVenta = String.Empty
        _Descripcion = String.Empty
        _UnidadMedida = String.Empty
        IdMarca = 0
        CodigoSAC = String.Empty
        _PrecioVenta = 0
        _NumeroVIN = String.Empty
        _NumeroMotor = String.Empty
        _Marca = String.Empty
        _Modelo = String.Empty
        _TipoCombustible = String.Empty
        _CapacidadTanque = 0
        _CapacidadPasajeros = String.Empty
        _Rendimiento = String.Empty
        _Aplicaciones = String.Empty
        _Imagen = Nothing
        _IdBodegaPermanente = 0
        _Minimo = 0
        _Maximo = 0
        _Transaccional = False
        _Activa = False
        _CCInventario = String.Empty
        CCCosto = String.Empty
        CCVentas = String.Empty
        CCDescuentos = String.Empty
        _EsActivo = False
        TipoProducto = String.Empty
        Servicio = False
        PrecioDolarizado = False
        Combo = False
        ComboDinamico = False
        _uc = String.Empty
        _um = String.Empty
        IdCentroCosto = 0
        TipoVehiculo = String.Empty
        Clase = String.Empty
        Color = String.Empty
        Chasis = String.Empty
        Motor = String.Empty
        VIN = String.Empty
        Cilindros = String.Empty
        Cilindraje = String.Empty
        Combustible = String.Empty
        NumeroAsientos = 0
        NumeroPasajeros = 0
        Declaracion = String.Empty
        Año = 0
        Margen = 0.00
        Velocidades = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Activa As Boolean
        Get
            Return _Activa
        End Get
        Set(ByVal value As Boolean)
            _Activa = value
        End Set
    End Property
    Public Property CCInventario As String
        Get
            Return _CCInventario
        End Get
        Set(ByVal value As String)
            _CCInventario = value
        End Set
    End Property
    Public Property CodigoAlterno As String
        Get
            Return _CodigoAlterno
        End Get
        Set(ByVal value As String)
            _CodigoAlterno = value
        End Set
    End Property
    Public Property CodigoAnterior As String
        Get
            Return _CodigoAnterior
        End Get
        Set(ByVal value As String)
            _CodigoAnterior = value
        End Set
    End Property
    Public Property EsActivo As Boolean
        Get
            Return _EsActivo
        End Get
        Set(ByVal value As Boolean)
            _EsActivo = value
        End Set
    End Property
    Public Property IdEPPadre As String
        Get
            Return _IdEPPadre
        End Get
        Set(ByVal value As String)
            _IdEPPadre = value
        End Set
    End Property
    Public Property IdEquipoProducto As String
        Get
            Return _IdEquipoProducto
        End Get
        Set(ByVal value As String)
            _IdEquipoProducto = value
        End Set
    End Property
    Public Property IdInventario As String
        Get
            Return _IdInventario
        End Get
        Set(ByVal value As String)
            _IdInventario = value
        End Set
    End Property
    Public Property IdVenta As String
        Get
            Return _IdVenta
        End Get
        Set(ByVal value As String)
            _IdVenta = value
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
    Public Property Maximo As Double
        Get
            Return _Maximo
        End Get
        Set(ByVal value As Double)
            _Maximo = value
        End Set
    End Property
    Public Property Minimo As Double
        Get
            Return _Minimo
        End Get
        Set(ByVal value As Double)
            _Minimo = value
        End Set
    End Property
    Public Property Nivel As Integer
        Get
            Return _Nivel
        End Get
        Set(ByVal value As Integer)
            _Nivel = value
        End Set
    End Property
    Public Property NumeroVIN As String
        Get
            Return _NumeroVIN
        End Get
        Set(ByVal value As String)
            _NumeroVIN = value
        End Set
    End Property
    Public Property NumeroMotor As String
        Get
            Return _NumeroMotor
        End Get
        Set(ByVal value As String)
            _NumeroMotor = value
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
    Public Property PrecioVenta As Double
        Get
            Return _PrecioVenta
        End Get
        Set(ByVal value As Double)
            _PrecioVenta = value
        End Set
    End Property
    Public Property TipoCombustible As String
        Get
            Return _TipoCombustible
        End Get
        Set(ByVal value As String)
            _TipoCombustible = value
        End Set
    End Property
    Public Property CapacidadTanque As Double
        Get
            Return _CapacidadTanque
        End Get
        Set(ByVal value As Double)
            _CapacidadTanque = value
        End Set
    End Property
    Public Property CapacidadPasajeros As Integer
        Get
            Return _CapacidadPasajeros
        End Get
        Set(ByVal value As Integer)
            _CapacidadPasajeros = value
        End Set
    End Property
    Public Property Rendimiento As String
        Get
            Return _Rendimiento
        End Get
        Set(ByVal value As String)
            _Rendimiento = value
        End Set
    End Property
    Public Property Aplicaciones As String
        Get
            Return _Aplicaciones
        End Get
        Set(ByVal value As String)
            _Aplicaciones = value
        End Set
    End Property
    Public Property Imagen As Byte()
        Get
            Return _Imagen
        End Get
        Set(ByVal value As Byte())
            _Imagen = value
        End Set
    End Property
    Public Property IdBodegaPermanente As Integer
        Get
            Return _IdBodegaPermanente
        End Get
        Set(ByVal value As Integer)
            _IdBodegaPermanente = value
        End Set
    End Property
    Public Property Transaccional As Boolean
        Get
            Return _Transaccional
        End Get
        Set(ByVal value As Boolean)
            _Transaccional = value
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
    Public Property UnidadMedida As String
        Get
            Return _UnidadMedida
        End Get
        Set(ByVal value As String)
            _UnidadMedida = value
        End Set
    End Property
    Public Property CCCosto As String
        Get
            Return _CCCosto
        End Get
        Set(value As String)
            _CCCosto = value
        End Set
    End Property

    Public Property CCVentas As String
        Get
            Return _CCVentas
        End Get
        Set(value As String)
            _CCVentas = value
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

    Public Property TipoProducto As String
        Get
            Return _TipoProducto
        End Get
        Set(value As String)
            _TipoProducto = value
        End Set
    End Property

    Public Property Servicio As Boolean
        Get
            Return _Servicio
        End Get
        Set(value As Boolean)
            _Servicio = value
        End Set
    End Property

    Public Property PrecioDolarizado As Boolean
        Get
            Return _PrecioDolarizado
        End Get
        Set(value As Boolean)
            _PrecioDolarizado = value
        End Set
    End Property

    Public Property CCDescuentos As String
        Get
            Return _CCDescuentos
        End Get
        Set(value As String)
            _CCDescuentos = value
        End Set
    End Property

    Public Property IdMarca As Integer
        Get
            Return _IdMarca
        End Get
        Set(value As Integer)
            _IdMarca = value
        End Set
    End Property

    Public Property CodigoSAC As String
        Get
            Return _CodigoSAC
        End Get
        Set(value As String)
            _CodigoSAC = value
        End Set
    End Property

    Public Property Combo As Boolean
        Get
            Return _Combo
        End Get
        Set(value As Boolean)
            _Combo = value
        End Set
    End Property

    Public Property ComboDinamico As Boolean
        Get
            Return _ComboDinamico
        End Get
        Set(value As Boolean)
            _ComboDinamico = value
        End Set
    End Property

    Public Property IdCentroCosto As Integer
        Get
            Return _IdCentroCosto
        End Get
        Set(value As Integer)
            _IdCentroCosto = value
        End Set
    End Property

    Public Property TipoVehiculo As String
        Get
            Return _TipoVehiculo
        End Get
        Set(value As String)
            _TipoVehiculo = value
        End Set
    End Property

    Public Property Clase As String
        Get
            Return _Clase
        End Get
        Set(value As String)
            _Clase = value
        End Set
    End Property

    Public Property Color As String
        Get
            Return _Color
        End Get
        Set(value As String)
            _Color = value
        End Set
    End Property

    Public Property Chasis As String
        Get
            Return _Chasis
        End Get
        Set(value As String)
            _Chasis = value
        End Set
    End Property

    Public Property Motor As String
        Get
            Return _Motor
        End Get
        Set(value As String)
            _Motor = value
        End Set
    End Property

    Public Property VIN As String
        Get
            Return _VIN
        End Get
        Set(value As String)
            _VIN = value
        End Set
    End Property

    Public Property Cilindros As String
        Get
            Return _Cilindros
        End Get
        Set(value As String)
            _Cilindros = value
        End Set
    End Property

    Public Property Cilindraje As String
        Get
            Return _Cilindraje
        End Get
        Set(value As String)
            _Cilindraje = value
        End Set
    End Property

    Public Property Combustible As String
        Get
            Return _Combustible
        End Get
        Set(value As String)
            _Combustible = value
        End Set
    End Property

    Public Property NumeroAsientos As Integer
        Get
            Return _NumeroAsientos
        End Get
        Set(value As Integer)
            _NumeroAsientos = value
        End Set
    End Property

    Public Property NumeroPasajeros As Integer
        Get
            Return _NumeroPasajeros
        End Get
        Set(value As Integer)
            _NumeroPasajeros = value
        End Set
    End Property

    Public Property Declaracion As String
        Get
            Return _Declaracion
        End Get
        Set(value As String)
            _Declaracion = value
        End Set
    End Property

    Public Property Año As Integer
        Get
            Return _Año
        End Get
        Set(value As Integer)
            _Año = value
        End Set
    End Property

    Public Property Margen As Double
        Get
            Return _Margen
        End Get
        Set(value As Double)
            _Margen = value
        End Set
    End Property

    Public Property Velocidades As String
        Get
            Return _Velocidades
        End Get
        Set(value As String)
            _Velocidades = value
        End Set
    End Property
#End Region

End Class
