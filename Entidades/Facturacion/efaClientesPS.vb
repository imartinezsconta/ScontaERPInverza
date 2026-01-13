Public Class efaClientesPS
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdCliente As Integer
    Private _IdEquipoProducto As String
    Private _IdBodega As Integer
    Private _Cantidad As Double
    Private _PrecioVenta As Double
    Private _Ajuste As Double
    Private _DescuentoPorcentaje As Double
    Private _DescuentoValor As Double
    Private _PrecioFinal As Double
    Private _Activo As Boolean
    Private _PrecioDolarizado As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaClientesPS()
        IdEmpresa = 0
        IdCliente = 0
        IdEquipoProducto = String.Empty
        IdBodega = 0
        Cantidad = 0
        PrecioVenta = 0
        Ajuste = 0
        DescuentoPorcentaje = 0
        DescuentoValor = 0
        PrecioFinal = 0
        Activo = False
        PrecioDolarizado = False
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

    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(value As Integer)
            _IdCliente = value
        End Set
    End Property

    Public Property IdEquipoProducto As String
        Get
            Return _IdEquipoProducto
        End Get
        Set(value As String)
            _IdEquipoProducto = value
        End Set
    End Property

    Public Property IdBodega As Integer
        Get
            Return _IdBodega
        End Get
        Set(value As Integer)
            _IdBodega = value
        End Set
    End Property

    Public Property PrecioVenta As Double
        Get
            Return _PrecioVenta
        End Get
        Set(value As Double)
            _PrecioVenta = value
        End Set
    End Property

    Public Property Ajuste As Double
        Get
            Return _Ajuste
        End Get
        Set(value As Double)
            _Ajuste = value
        End Set
    End Property

    Public Property DescuentoPorcentaje As Double
        Get
            Return _DescuentoPorcentaje
        End Get
        Set(value As Double)
            _DescuentoPorcentaje = value
        End Set
    End Property

    Public Property DescuentoValor As Double
        Get
            Return _DescuentoValor
        End Get
        Set(value As Double)
            _DescuentoValor = value
        End Set
    End Property

    Public Property PrecioFinal As Double
        Get
            Return _PrecioFinal
        End Get
        Set(value As Double)
            _PrecioFinal = value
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

    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(value As Boolean)
            _Activo = value
        End Set
    End Property

    Public Property Cantidad As Double
        Get
            Return _Cantidad
        End Get
        Set(value As Double)
            _Cantidad = value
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
#End Region

End Class
