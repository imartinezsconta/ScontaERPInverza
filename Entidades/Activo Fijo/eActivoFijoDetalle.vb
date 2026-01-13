Public Class eActivoFijoDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdLoteActivo As Integer
    Private _IdLoteDetalle As Integer
    Private _Descripcion As String
    Private _NoFactura As String
    Private _NoCheque As String
    Private _NombreProveedor As String
    Private _Clasificacion As String
    Private _Estado As Boolean
    Private _Etiqueta As String
    Private _FechaCompra As String
    Private _VidaUtil As Integer
    Private _Cantidad As Double
    Private _Bajas As Double
    Private _Vendidos As Double
    Private _ValorVentaInicial As Double
    Private _ValorBajaInicial As Double
    Private _DepAcumInic As Double
    Private _SubTotal As Double
    Private _IVA As Double
    Private _ValorCompra As Double
    Private _ValorVentaInicialD As Double
    Private _ValorBajaInicialD As Double
    Private _DepAcumInicDolar As Double
    Private _SubTotalDolar As Double
    Private _IVADolar As Double
    Private _ValorCompraDolar As Double
    Private _ValorRevaluacion As Double
    Private _ValorResidual As Double
    Private _DepreciacionAnual As Double
    Private _DepreciacionMensual As Double
    Private _DepreciacionAcumulada As Double
    Private _ValorLibros As Double
    Private _NumVIN As String
    Private _NumMotor As String
    Private _Chasis As String
    Private _Placa As String
    Private _Modelo As String
    Private _Marca As String
    Private _Serie As String
    Private _Imagen As Byte()
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub dActivoFijoDetalle()
        _IdEmpresa = 0
        _IdLoteActivo = 0
        _IdLoteDetalle = 0
        _Descripcion = String.Empty
        NoFactura = String.Empty
        NoCheque = String.Empty
        NombreProveedor = String.Empty
        _Clasificacion = String.Empty
        _Estado = False
        _Etiqueta = String.Empty
        FechaCompra = String.Empty
        _VidaUtil = 0
        _Cantidad = 0
        _Bajas = 0
        _Vendidos = 0
        ValorVentaInicial = 0
        ValorBajaInicial = 0
        DepAcumInic = 0
        _SubTotal = 0
        _IVA = 0
        _ValorCompra = 0
        ValorVentaInicialD = 0
        ValorBajaInicialD = 0
        DepAcumInicDolar = 0
        _SubTotalDolar = 0
        _IVADolar = 0
        _ValorCompraDolar = 0
        _ValorRevaluacion = 0
        _ValorResidual = 0
        DepreciacionAnual1 = 0
        _DepreciacionMensual = 0
        _DepreciacionAcumulada = 0
        _ValorLibros = 0
        _NumVIN = String.Empty
        _NumMotor = String.Empty
        _Chasis = String.Empty
        _Placa = String.Empty
        _Modelo = String.Empty
        _Marca = String.Empty
        _Serie = String.Empty
        Imagen = Nothing
        _uc = String.Empty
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

    Public Property IdloteActivo() As Integer
        Get
            Return _IdLoteActivo
        End Get
        Set(ByVal value As Integer)
            _IdLoteActivo = value
        End Set
    End Property
    Public Property IdLoteDetalle() As Integer
        Get
            Return _IdLoteDetalle
        End Get
        Set(ByVal value As Integer)
            _IdLoteDetalle = value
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
    Public Property Estado() As Boolean
        Get
            Return _Estado
        End Get
        Set(ByVal value As Boolean)
            _Estado = value
        End Set
    End Property
    Public Property Etiqueta() As String
        Get
            Return _Etiqueta
        End Get
        Set(ByVal value As String)
            _Etiqueta = value
        End Set
    End Property
    Public Property VidaUtil() As Integer
        Get
            Return _VidaUtil
        End Get
        Set(ByVal value As Integer)
            _VidaUtil = value
        End Set
    End Property
    Public Property Cantidad() As Double
        Get
            Return _Cantidad
        End Get
        Set(ByVal value As Double)
            _Cantidad = value
        End Set
    End Property
    Public Property Bajas() As Double
        Get
            Return _Bajas
        End Get
        Set(ByVal value As Double)
            _Bajas = value
        End Set
    End Property
    Public Property Vendidos() As Double
        Get
            Return _Vendidos
        End Get
        Set(ByVal value As Double)
            _Vendidos = value
        End Set
    End Property
    Public Property SubTotal() As Double
        Get
            Return _SubTotal
        End Get
        Set(ByVal value As Double)
            _SubTotal = value
        End Set
    End Property
    Public Property IVA() As Double
        Get
            Return _IVA
        End Get
        Set(ByVal value As Double)
            _IVA = value
        End Set
    End Property
    Public Property ValorCompra() As Double
        Get
            Return _ValorCompra
        End Get
        Set(ByVal value As Double)
            _ValorCompra = value
        End Set
    End Property
    Public Property SubTotalDolar() As Double
        Get
            Return _SubTotalDolar
        End Get
        Set(ByVal value As Double)
            _SubTotalDolar = value
        End Set
    End Property
    Public Property IVADolar() As Double
        Get
            Return _IVADolar
        End Get
        Set(ByVal value As Double)
            _IVADolar = value
        End Set
    End Property
    Public Property ValorCompraDolar() As Double
        Get
            Return _ValorCompraDolar
        End Get
        Set(ByVal value As Double)
            _ValorCompraDolar = value
        End Set
    End Property
    Public Property ValorRevaluacion() As Double
        Get
            Return _ValorRevaluacion
        End Get
        Set(ByVal value As Double)
            _ValorRevaluacion = value
        End Set
    End Property
    Public Property ValorResidual() As Double
        Get
            Return _ValorResidual
        End Get
        Set(ByVal value As Double)
            _ValorResidual = value
        End Set
    End Property
    Public Property DepreciacionAnual() As Double
        Get
            Return DepreciacionAnual1
        End Get
        Set(ByVal value As Double)
            _IdEmpresa = value
        End Set
    End Property
    Public Property DepreciacionMensual() As Double
        Get
            Return _DepreciacionMensual
        End Get
        Set(ByVal value As Double)
            _DepreciacionMensual = value
        End Set
    End Property
    Public Property DepreciacionAcumulada() As Double
        Get
            Return _DepreciacionAcumulada
        End Get
        Set(ByVal value As Double)
            _DepreciacionAcumulada = value
        End Set
    End Property
    Public Property ValorLibros() As Double
        Get
            Return _ValorLibros
        End Get
        Set(ByVal value As Double)
            _ValorLibros = value
        End Set
    End Property
    Public Property NumVIN() As String
        Get
            Return _NumVIN
        End Get
        Set(ByVal value As String)
            _NumVIN = value
        End Set
    End Property
    Public Property NumMotor() As String
        Get
            Return _NumMotor
        End Get
        Set(ByVal value As String)
            _NumMotor = value
        End Set
    End Property
    Public Property Chasis() As String
        Get
            Return _Chasis
        End Get
        Set(ByVal value As String)
            _Chasis = value
        End Set
    End Property
    Public Property Placa() As String
        Get
            Return _Placa
        End Get
        Set(ByVal value As String)
            _Placa = value
        End Set
    End Property
    Public Property Modelo() As String
        Get
            Return _Modelo
        End Get
        Set(ByVal value As String)
            _Modelo = value
        End Set
    End Property
    Public Property Marca() As String
        Get
            Return _Marca
        End Get
        Set(ByVal value As String)
            _Marca = value
        End Set
    End Property
    Public Property Serie() As String
        Get
            Return _Serie
        End Get
        Set(ByVal value As String)
            _Serie = value
        End Set
    End Property
    Public Property uc() As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property

    Public Property DepAcumInicDolar As Double
        Get
            Return _DepAcumInicDolar
        End Get
        Set(value As Double)
            _DepAcumInicDolar = value
        End Set
    End Property

    Public Property DepreciacionAnual1 As Double
        Get
            Return _DepreciacionAnual
        End Get
        Set(value As Double)
            _DepreciacionAnual = value
        End Set
    End Property

    Public Property DepAcumInic As Double
        Get
            Return _DepAcumInic
        End Get
        Set(value As Double)
            _DepAcumInic = value
        End Set
    End Property

    Public Property Imagen As Byte()
        Get
            Return _Imagen
        End Get
        Set(value As Byte())
            _Imagen = value
        End Set
    End Property

    Public Property ValorVentaInicial As Double
        Get
            Return _ValorVentaInicial
        End Get
        Set(value As Double)
            _ValorVentaInicial = value
        End Set
    End Property

    Public Property ValorBajaInicial As Double
        Get
            Return _ValorBajaInicial
        End Get
        Set(value As Double)
            _ValorBajaInicial = value
        End Set
    End Property

    Public Property ValorVentaInicialD As Double
        Get
            Return _ValorVentaInicialD
        End Get
        Set(value As Double)
            _ValorVentaInicialD = value
        End Set
    End Property

    Public Property ValorBajaInicialD As Double
        Get
            Return _ValorBajaInicialD
        End Get
        Set(value As Double)
            _ValorBajaInicialD = value
        End Set
    End Property

    Public Property FechaCompra As String
        Get
            Return _FechaCompra
        End Get
        Set(value As String)
            _FechaCompra = value
        End Set
    End Property

    Public Property NoFactura As String
        Get
            Return _NoFactura
        End Get
        Set(value As String)
            _NoFactura = value
        End Set
    End Property

    Public Property NoCheque As String
        Get
            Return _NoCheque
        End Get
        Set(value As String)
            _NoCheque = value
        End Set
    End Property

    Public Property NombreProveedor As String
        Get
            Return _NombreProveedor
        End Get
        Set(value As String)
            _NombreProveedor = value
        End Set
    End Property
#End Region
End Class