Public Class eInventarioFisicoDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdInventario As Integer
    Private _IdMarbete As String
    Private _IdEquipoProducto As String
    Private _CodigoAlterno As String
    Private _Producto As String
    Private _PrimerConteo As Double
    Private _SegundoConteo As Double
    Private _Sobrante As Double
    Private _Faltante As Double
    Private _Existencias As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dciInventarioFisicoDetalle()
        IdEmpresa = 0
        IdInventario = 0
        IdMarbete = String.Empty
        IdEquipoProducto = String.Empty
        CodigoAlterno = String.Empty
        Producto = String.Empty
        PrimerConteo = 0
        SegundoConteo = 0
        Sobrante = 0
        Faltante = 0
        Existencias = 0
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

    Public Property IdInventario As Integer
        Get
            Return _IdInventario
        End Get
        Set(value As Integer)
            _IdInventario = value
        End Set
    End Property

    Public Property IdMarbete As String
        Get
            Return _IdMarbete
        End Get
        Set(value As String)
            _IdMarbete = value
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

    Public Property Producto As String
        Get
            Return _Producto
        End Get
        Set(value As String)
            _Producto = value
        End Set
    End Property

    Public Property PrimerConteo As Double
        Get
            Return _PrimerConteo
        End Get
        Set(value As Double)
            _PrimerConteo = value
        End Set
    End Property

    Public Property SegundoConteo As Double
        Get
            Return _SegundoConteo
        End Get
        Set(value As Double)
            _SegundoConteo = value
        End Set
    End Property

    Public Property Sobrante As Double
        Get
            Return _Sobrante
        End Get
        Set(value As Double)
            _Sobrante = value
        End Set
    End Property

    Public Property Faltante As Double
        Get
            Return _Faltante
        End Get
        Set(value As Double)
            _Faltante = value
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

    Public Property CodigoAlterno As String
        Get
            Return _CodigoAlterno
        End Get
        Set(value As String)
            _CodigoAlterno = value
        End Set
    End Property

    Public Property Existencias As Double
        Get
            Return _Existencias
        End Get
        Set(value As Double)
            _Existencias = value
        End Set
    End Property
#End Region
End Class
