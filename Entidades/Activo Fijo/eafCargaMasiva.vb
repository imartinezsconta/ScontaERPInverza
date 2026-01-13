Public Class eafCargaMasiva
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdLoteActivo As Integer
    Private _Descripcion As String
    Private _Fecha As String
    Private _NoFactura As String
    Private _NoCheque As String
    Private _IdProveedor As Integer
    Private _FechaIngreso As String
    Private _Moneda As String
    Private _TasaCambio As Double
    Private _IdLoteDetalle As Integer
    Private _Etiqueta As String
    Private _NombreActivo As String
    Private _NoFacturaDetalle As String
    Private _NoChequeDetalle As String
    Private _NombreProveedor As String
    Private _Clasificacion As String
    Private _VidaUtil As Integer
    Private _Cantidad As Integer
    Private _ValorInicialCompra As Double
    Private _ValorVentaInicial As Double
    Private _ValorBajaInicial As Double
    Private _DepreciacionInicial As Double
    Private _SubTotalCompras As Double
    Private _Ventas As Double
    Private _Bajas As Double
    Private _ValorInicialCompraD As Double
    Private _ValorVentaInicialD As Double
    Private _ValorBajaInicialD As Double
    Private _DepreciacionInicialD As Double
    Private _SubTotalComprasDolares As Double
    Private _NoVIN As String
    Private _NoMotor As String
    Private _Chasis As String
    Private _Placa As String
    Private _Modelo As String
    Private _Marca As String
    Private _Serie As String
    Private _CargaInicial As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dafCargaMasiva()
        IdEmpresa = 0
        IdLoteActivo = 0
        Descripcion = String.Empty
        Fecha = String.Empty
        NoFactura = String.Empty
        NoCheque = String.Empty
        IdProveedor = 0
        FechaIngreso = String.Empty
        Moneda = String.Empty
        TasaCambio = 0
        IdLoteDetalle = 0
        Etiqueta = String.Empty
        NombreActivo = String.Empty
        NoFacturaDetalle = String.Empty
        NoChequeDetalle = String.Empty
        NombreProveedor = String.Empty
        Clasificacion = String.Empty
        VidaUtil = 0
        Cantidad = 0
        ValorInicialCompra = 0
        ValorVentaInicial = 0
        ValorBajaInicial = 0
        DepreciacionInicial = 0
        SubTotalCompras = 0
        Ventas = 0
        Bajas = 0
        ValorInicialCompraD = 0
        ValorVentaInicialD = 0
        ValorBajaInicialD = 0
        DepreciacionInicialD = 0
        SubTotalComprasDolares = 0
        NoVIN = String.Empty
        NoMotor = String.Empty
        Chasis = String.Empty
        Placa = String.Empty
        Modelo = String.Empty
        Marca = String.Empty
        Serie = String.Empty
        CargaInicial = False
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

    Public Property IdLoteActivo As Integer
        Get
            Return _IdLoteActivo
        End Get
        Set(value As Integer)
            _IdLoteActivo = value
        End Set
    End Property

    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(value As String)
            _Fecha = value
        End Set
    End Property

    Public Property IdProveedor As Integer
        Get
            Return _IdProveedor
        End Get
        Set(value As Integer)
            _IdProveedor = value
        End Set
    End Property

    Public Property Moneda As String
        Get
            Return _Moneda
        End Get
        Set(value As String)
            _Moneda = value
        End Set
    End Property

    Public Property IdLoteDetalle As Integer
        Get
            Return _IdLoteDetalle
        End Get
        Set(value As Integer)
            _IdLoteDetalle = value
        End Set
    End Property

    Public Property Etiqueta As String
        Get
            Return _Etiqueta
        End Get
        Set(value As String)
            _Etiqueta = value
        End Set
    End Property

    Public Property NombreActivo As String
        Get
            Return _NombreActivo
        End Get
        Set(value As String)
            _NombreActivo = value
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

    Public Property VidaUtil As Integer
        Get
            Return _VidaUtil
        End Get
        Set(value As Integer)
            _VidaUtil = value
        End Set
    End Property

    Public Property Cantidad As Integer
        Get
            Return _Cantidad
        End Get
        Set(value As Integer)
            _Cantidad = value
        End Set
    End Property

    Public Property SubTotalCompras As Double
        Get
            Return _SubTotalCompras
        End Get
        Set(value As Double)
            _SubTotalCompras = value
        End Set
    End Property

    Public Property DepreciacionInicial As Double
        Get
            Return _DepreciacionInicial
        End Get
        Set(value As Double)
            _DepreciacionInicial = value
        End Set
    End Property

    'Public Property IVA As Double
    '    Get
    '        Return _IVA
    '    End Get
    '    Set(value As Double)
    '        _IVA = value
    '    End Set
    'End Property

    Public Property SubTotalComprasDolares As Double
        Get
            Return _SubTotalComprasDolares
        End Get
        Set(value As Double)
            _SubTotalComprasDolares = value
        End Set
    End Property

    'Public Property IVADolares As Double
    '    Get
    '        Return _IVADolares
    '    End Get
    '    Set(value As Double)
    '        _IVADolares = value
    '    End Set
    'End Property

    Public Property NoVIN As String
        Get
            Return _NoVIN
        End Get
        Set(value As String)
            _NoVIN = value
        End Set
    End Property

    Public Property NoMotor As String
        Get
            Return _NoMotor
        End Get
        Set(value As String)
            _NoMotor = value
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

    Public Property Placa As String
        Get
            Return _Placa
        End Get
        Set(value As String)
            _Placa = value
        End Set
    End Property

    Public Property Modelo As String
        Get
            Return _Modelo
        End Get
        Set(value As String)
            _Modelo = value
        End Set
    End Property

    Public Property Marca As String
        Get
            Return _Marca
        End Get
        Set(value As String)
            _Marca = value
        End Set
    End Property

    Public Property Serie As String
        Get
            Return _Serie
        End Get
        Set(value As String)
            _Serie = value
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

    Public Property FechaIngreso As String
        Get
            Return _FechaIngreso
        End Get
        Set(value As String)
            _FechaIngreso = value
        End Set
    End Property

    Public Property TasaCambio As Double
        Get
            Return _TasaCambio
        End Get
        Set(value As Double)
            _TasaCambio = value
        End Set
    End Property

    Public Property DepreciacionInicialD As Double
        Get
            Return _DepreciacionInicialD
        End Get
        Set(value As Double)
            _DepreciacionInicialD = value
        End Set
    End Property

    Public Property Ventas As Double
        Get
            Return _Ventas
        End Get
        Set(value As Double)
            _Ventas = value
        End Set
    End Property

    Public Property Bajas As Double
        Get
            Return _Bajas
        End Get
        Set(value As Double)
            _Bajas = value
        End Set
    End Property

    'Public Property VentasD As Double
    '    Get
    '        Return _VentasD
    '    End Get
    '    Set(value As Double)
    '        _VentasD = value
    '    End Set
    'End Property

    'Public Property BajasD As Double
    '    Get
    '        Return _BajasD
    '    End Get
    '    Set(value As Double)
    '        _BajasD = value
    '    End Set
    'End Property

    Public Property ValorInicialCompra As Double
        Get
            Return _ValorInicialCompra
        End Get
        Set(value As Double)
            _ValorInicialCompra = value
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

    Public Property ValorInicialCompraD As Double
        Get
            Return _ValorInicialCompraD
        End Get
        Set(value As Double)
            _ValorInicialCompraD = value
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

    Public Property CargaInicial As Boolean
        Get
            Return _CargaInicial
        End Get
        Set(value As Boolean)
            _CargaInicial = value
        End Set
    End Property

    Public Property NoFacturaDetalle As String
        Get
            Return _NoFacturaDetalle
        End Get
        Set(value As String)
            _NoFacturaDetalle = value
        End Set
    End Property

    Public Property NoChequeDetalle As String
        Get
            Return _NoChequeDetalle
        End Get
        Set(value As String)
            _NoChequeDetalle = value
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
