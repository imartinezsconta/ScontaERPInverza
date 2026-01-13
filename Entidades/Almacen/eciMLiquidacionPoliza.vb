Public Class eciMLiquidacionPoliza
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdDMPoliza As Integer
    Private _FechaIngreso As String
    Private _FechaEmision As String
    Private _NumeroPoliza As String
    Private _IdCompra As String
    Private _IdProducto As String
    Private _IdBodega As Integer
    Private _IdProveedor As Integer
    Private _Cantidad As Integer
    Private _REFFACTURA As String
    Private _CostoUnitario As Decimal
    Private _FactorCIF As Decimal
    Private _CostoFOB As Decimal
    Private _CIF As String
    Private _TotalFOB As Decimal
    Private _CostoTotal As Decimal
    Private _CostoUnitarioU As Decimal
    Private _Fletes As Decimal
    Private _Seguros As Decimal
    Private _TotalPoliza As String
    Private _Resultado As Decimal
    Private _TC As Decimal
    Private _uc As String
    Private _um As String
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

    Public Property IdDMPoliza() As String
        Get
            Return _IdDMPoliza
        End Get
        Set(ByVal value As String)
            _IdDMPoliza = value
        End Set
    End Property

    Public Property FechaEmision() As String
        Get
            Return _FechaEmision
        End Get
        Set(ByVal value As String)
            _FechaEmision = value
        End Set
    End Property

    Public Property FechaIngreso() As String
        Get
            Return _FechaIngreso
        End Get
        Set(ByVal value As String)
            _FechaIngreso = value
        End Set
    End Property

    Public Property NumeroPoliza() As String
        Get
            Return _NumeroPoliza
        End Get
        Set(ByVal value As String)
            _NumeroPoliza = value
        End Set
    End Property

    Public Property IdCompra() As String
        Get
            Return _IdCompra
        End Get
        Set(ByVal value As String)
            _IdCompra = value
        End Set
    End Property


    Public Property IdProducto() As String
        Get
            Return _IdProducto
        End Get
        Set(ByVal value As String)
            _IdProducto = value
        End Set
    End Property

    Public Property IdBodega() As Integer
        Get
            Return _IdBodega
        End Get
        Set(ByVal value As Integer)
            _IdBodega = value
        End Set
    End Property

    Public Property IdProveedor() As Integer
        Get
            Return _IdProveedor
        End Get
        Set(ByVal value As Integer)
            _IdProveedor = value
        End Set
    End Property

    Public Property Cantidad() As Integer
        Get
            Return _Cantidad
        End Get
        Set(ByVal value As Integer)
            _Cantidad = value
        End Set
    End Property

    Public Property REFFACTURA() As String
        Get
            Return _REFFACTURA
        End Get
        Set(ByVal value As String)
            _REFFACTURA = value
        End Set
    End Property

    Public Property CostoUnitario() As Decimal
        Get
            Return _CostoUnitario
        End Get
        Set(ByVal value As Decimal)
            _CostoUnitario = value
        End Set
    End Property


    Public Property Resultado() As Decimal
        Get
            Return _Resultado
        End Get
        Set(ByVal value As Decimal)
            _Resultado = value
        End Set
    End Property

    Public Property TotalPoliza() As String
        Get
            Return _TotalPoliza
        End Get
        Set(ByVal value As String)
            _TotalPoliza = value
        End Set
    End Property
    Public Property FactorCIF As Decimal
        Get
            Return _FactorCIF
        End Get
        Set(ByVal value As Decimal)
            _FactorCIF = value
        End Set
    End Property

    Public Property CostoFOB() As Decimal
        Get
            Return _CostoFOB
        End Get
        Set(ByVal value As Decimal)
            _CostoFOB = value
        End Set
    End Property

    Public Property CIF() As String
        Get
            Return _CIF
        End Get
        Set(ByVal value As String)
            _CIF = value
        End Set
    End Property

    Public Property CostoTotal() As Decimal
        Get
            Return _CostoTotal
        End Get
        Set(ByVal value As Decimal)
            _CostoTotal = value
        End Set
    End Property

    Public Property CostoUnitarioU() As Decimal
        Get
            Return _CostoUnitarioU
        End Get
        Set(ByVal value As Decimal)
            _CostoUnitarioU = value
        End Set
    End Property

    Public Property Fletes() As Decimal
        Get
            Return _Fletes
        End Get
        Set(ByVal value As Decimal)
            _Fletes = value
        End Set
    End Property

    Public Property Seguros() As Decimal
        Get
            Return _Seguros
        End Get
        Set(ByVal value As Decimal)
            _Seguros = value
        End Set
    End Property

    Public Property TotalFOB() As Decimal
        Get
            Return _TotalFOB
        End Get
        Set(ByVal value As Decimal)
            _TotalFOB = value
        End Set
    End Property

    Public Property TC() As Decimal
        Get
            Return _TC
        End Get
        Set(ByVal value As Decimal)
            _TC = value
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
#End Region


#Region "Constructor"
    Public Sub dLiquidacionPoliza()
        _IdEmpresa = 0
        _IdDMPoliza = 0
        FechaIngreso = String.Empty
        FechaEmision = String.Empty
        IdProducto = String.Empty
        IdCompra = String.Empty
        IdBodega = 0
        IdProveedor = 0
        Cantidad = 0
        REFFACTURA = String.Empty
        CostoUnitario = 0.00
        FactorCIF = 0.00
        CostoFOB = 0.00
        CIF = "0.00"
        TotalFOB = 0.00
        CostoTotal = 0.00
        CostoUnitarioU = 0.00
        Fletes = 0.00
        Seguros = 0.00
        TC = 0.00
        NumeroPoliza = String.Empty
        _uc = String.Empty
        _um = String.Empty

    End Sub
#End Region
End Class
