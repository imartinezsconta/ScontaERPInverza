Public Class eDocumentosD
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdBanco As Integer
    Private _IdCuenta As Integer
    Private _IdDocumento As String
    Private _Linea As Integer
    Private _CuentaC As String
    Private _NombreCuenta As String
    Private _IdCentroCosto As Integer
    Private _Documento As String
    Private _RUC As String
    Private _RazonSocial As String
    Private _Factura As String
    Private _SubTotal As Double
    Private _FechaEmision As String
    Private _IdRetencion As Integer
    Private _NumeroRetencion As String
    Private _HaberC As Double
    Private _DebeC As Double
    Private _HaberU As Double
    Private _DebeU As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dEntradas()
        IdEmpresa = 0
        IdBanco = 0
        IdCuenta = 0
        _IdDocumento = String.Empty
        Linea = 0
        _CuentaC = String.Empty
        _NombreCuenta = String.Empty
        IdCentroCosto = 0
        Documento = String.Empty
        RUC = String.Empty
        RazonSocial = String.Empty
        Factura = String.Empty
        SubTotal = 0
        FechaEmision = String.Empty
        IdRetencion = 0
        NumeroRetencion = String.Empty
        _HaberC = 0
        _HaberU = 0
        _DebeC = 0
        _DebeU = 0
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdDocumento As String
        Get
            Return _IdDocumento
        End Get
        Set(ByVal value As String)
            _IdDocumento = value
        End Set
    End Property
    Public Property CuentaC As String
        Get
            Return _CuentaC
        End Get
        Set(ByVal value As String)
            _CuentaC = value
        End Set
    End Property
    Public Property NombreCuenta As String
        Get
            Return _NombreCuenta
        End Get
        Set(ByVal value As String)
            _NombreCuenta = value
        End Set
    End Property
    Public Property DebeC As Double
        Get
            Return _DebeC
        End Get
        Set(ByVal value As Double)
            _DebeC = value
        End Set
    End Property
    Public Property DebeU As Double
        Get
            Return _DebeU
        End Get
        Set(ByVal value As Double)
            _DebeU = value
        End Set
    End Property
    Public Property HaberC As Double
        Get
            Return _HaberC
        End Get
        Set(ByVal value As Double)
            _HaberC = value
        End Set
    End Property
    Public Property HaberU As Double
        Get
            Return _HaberU
        End Get
        Set(ByVal value As Double)
            _HaberU = value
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

    Public Property Documento As String
        Get
            Return _Documento
        End Get
        Set(value As String)
            _Documento = value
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

    Public Property IdBanco As Integer
        Get
            Return _IdBanco
        End Get
        Set(value As Integer)
            _IdBanco = value
        End Set
    End Property

    Public Property IdCuenta As Integer
        Get
            Return _IdCuenta
        End Get
        Set(value As Integer)
            _IdCuenta = value
        End Set
    End Property

    Public Property Linea As Integer
        Get
            Return _Linea
        End Get
        Set(value As Integer)
            _Linea = value
        End Set
    End Property

    Public Property RUC As String
        Get
            Return _RUC
        End Get
        Set(value As String)
            _RUC = value
        End Set
    End Property

    Public Property RazonSocial As String
        Get
            Return _RazonSocial
        End Get
        Set(value As String)
            _RazonSocial = value
        End Set
    End Property

    Public Property Factura As String
        Get
            Return _Factura
        End Get
        Set(value As String)
            _Factura = value
        End Set
    End Property

    Public Property SubTotal As Double
        Get
            Return _SubTotal
        End Get
        Set(value As Double)
            _SubTotal = value
        End Set
    End Property

    Public Property FechaEmision As String
        Get
            Return _FechaEmision
        End Get
        Set(value As String)
            _FechaEmision = value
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

    Public Property IdRetencion As Integer
        Get
            Return _IdRetencion
        End Get
        Set(value As Integer)
            _IdRetencion = value
        End Set
    End Property

    Public Property NumeroRetencion As String
        Get
            Return _NumeroRetencion
        End Get
        Set(value As String)
            _NumeroRetencion = value
        End Set
    End Property
#End Region
End Class
