Public Class eCargaMasivaInventario
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEntrada As String
    Private _Fecha As String
    Private _IdProductoGrupo As String
    Private _Grupo As String
    Private _IdProductoSubGrupo As String
    Private _SubGrupo As String
    Private _Producto As String
    Private _CodigoAlterno As String
    Private _IdMarca As Integer
    Private _Marca As String
    Private _Descripcion As String
    Private _UnidadMedida As String
    Private _CodigoSAC As String
    Private _PrecioDolarizado As Boolean
    Private _Costo As Double
    Private _PrecioVenta As Double
    Private _IdBodega As Integer
    Private _Bodega As String
    Private _Minimo As Double
    Private _Maximo As Double
    Private _TipoProducto As String
    Private _Existencia As Double
    Private _uc As String
    Private _IdCentroCosto As Integer
#End Region

#Region "Constructor"
    Public Sub dCargaMasivaInventario()
        IdEmpresa = 0
        IdEntrada = String.Empty
        Fecha = String.Empty
        IdProductoGrupo = String.Empty
        Grupo = String.Empty
        IdProductoSubGrupo = String.Empty
        SubGrupo = String.Empty
        Producto = String.Empty
        CodigoAlterno = String.Empty
        IdMarca = 0
        Marca = String.Empty
        Descripcion = String.Empty
        UnidadMedida = String.Empty
        CodigoSAC = String.Empty
        PrecioDolarizado = False
        Costo = 0
        PrecioVenta = 0
        IdBodega = 0
        Bodega = String.Empty
        Minimo = 0
        Maximo = 0
        TipoProducto = String.Empty
        Existencia = 0
        Uc = String.Empty
        IdCentroCosto = 0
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

    Public Property IdEntrada As String
        Get
            Return _IdEntrada
        End Get
        Set(value As String)
            _IdEntrada = value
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

    Public Property IdProductoGrupo As String
        Get
            Return _IdProductoGrupo
        End Get
        Set(value As String)
            _IdProductoGrupo = value
        End Set
    End Property

    Public Property Grupo As String
        Get
            Return _Grupo
        End Get
        Set(value As String)
            _Grupo = value
        End Set
    End Property

    Public Property IdProductoSubGrupo As String
        Get
            Return _IdProductoSubGrupo
        End Get
        Set(value As String)
            _IdProductoSubGrupo = value
        End Set
    End Property

    Public Property SubGrupo As String
        Get
            Return _SubGrupo
        End Get
        Set(value As String)
            _SubGrupo = value
        End Set
    End Property

    Public Property Producto As String
        Get
            Return _Producto
        End Get
        Set(value As String)
            _Producto = value
        End Set
    End Property

    Public Property CodigoAlterno As String
        Get
            Return _CodigoAlterno
        End Get
        Set(value As String)
            _CodigoAlterno = value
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

    Public Property Marca As String
        Get
            Return _Marca
        End Get
        Set(value As String)
            _Marca = value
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

    Public Property UnidadMedida As String
        Get
            Return _UnidadMedida
        End Get
        Set(value As String)
            _UnidadMedida = value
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

    Public Property PrecioDolarizado As Boolean
        Get
            Return _PrecioDolarizado
        End Get
        Set(value As Boolean)
            _PrecioDolarizado = value
        End Set
    End Property

    Public Property Costo As Double
        Get
            Return _Costo
        End Get
        Set(value As Double)
            _Costo = value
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

    Public Property IdBodega As Integer
        Get
            Return _IdBodega
        End Get
        Set(value As Integer)
            _IdBodega = value
        End Set
    End Property

    Public Property Bodega As String
        Get
            Return _Bodega
        End Get
        Set(value As String)
            _Bodega = value
        End Set
    End Property

    Public Property Minimo As Double
        Get
            Return _Minimo
        End Get
        Set(value As Double)
            _Minimo = value
        End Set
    End Property

    Public Property Maximo As Double
        Get
            Return _Maximo
        End Get
        Set(value As Double)
            _Maximo = value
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

    Public Property Existencia As Double
        Get
            Return _Existencia
        End Get
        Set(value As Double)
            _Existencia = value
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

    Public Property IdCentroCosto As Integer
        Get
            Return _IdCentroCosto
        End Get
        Set(value As Integer)
            _IdCentroCosto = value
        End Set
    End Property
#End Region
End Class
