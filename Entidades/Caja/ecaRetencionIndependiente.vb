Public Class ecaRetencionIndependiente
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdDocumento As Integer
    Private _IdRetencion As Integer
    Private _IdCliente As Integer
    Private _IdCaja As Integer
    Private _IdFactura As String
    Private _NoFactura As String
    Private _Fecha As String
    Private _IdFormaPago As Integer
    Private _Concepto As String
    Private _TC As Double
    Private _TCP As Double
    Private _RetencionC As Double
    Private _RetencionD As Double
    Private _Moneda As String
    Private _AplicadoBanco As Boolean
    Private _Referencia As String
    Private _Anulado As Boolean
    Private _Contabilizado As Boolean
    Private _AsientoContable As String
    Private _IdCentroCosto As Integer
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaRetencionIndependiente()
        IdEmpresa = 0
        IdDocumento = 0
        IdRetencion = 0
        IdCliente = 0
        IdCaja = 0
        IdFactura = String.Empty
        NoFactura = String.Empty
        Fecha = String.Empty
        IdFormaPago = 0
        Concepto = String.Empty
        TC = 0
        TCP = 0
        RetencionC = 0
        RetencionD = 0
        Moneda = String.Empty
        AplicadoBanco = False
        Referencia = String.Empty
        Anulado = False
        Contabilizado = False
        AsientoContable = String.Empty
        IdCentroCosto = 0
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

    Public Property IdDocumento As Integer
        Get
            Return _IdDocumento
        End Get
        Set(value As Integer)
            _IdDocumento = value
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

    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(value As Integer)
            _IdCliente = value
        End Set
    End Property

    Public Property IdCaja As Integer
        Get
            Return _IdCaja
        End Get
        Set(value As Integer)
            _IdCaja = value
        End Set
    End Property

    Public Property IdFactura As String
        Get
            Return _IdFactura
        End Get
        Set(value As String)
            _IdFactura = value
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

    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(value As String)
            _Fecha = value
        End Set
    End Property

    Public Property IdFormaPago As Integer
        Get
            Return _IdFormaPago
        End Get
        Set(value As Integer)
            _IdFormaPago = value
        End Set
    End Property

    Public Property Concepto As String
        Get
            Return _Concepto
        End Get
        Set(value As String)
            _Concepto = value
        End Set
    End Property

    Public Property TC As Double
        Get
            Return _TC
        End Get
        Set(value As Double)
            _TC = value
        End Set
    End Property

    Public Property TCP As Double
        Get
            Return _TCP
        End Get
        Set(value As Double)
            _TCP = value
        End Set
    End Property

    Public Property RetencionC As Double
        Get
            Return _RetencionC
        End Get
        Set(value As Double)
            _RetencionC = value
        End Set
    End Property

    Public Property RetencionD As Double
        Get
            Return _RetencionD
        End Get
        Set(value As Double)
            _RetencionD = value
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

    Public Property AplicadoBanco As Boolean
        Get
            Return _AplicadoBanco
        End Get
        Set(value As Boolean)
            _AplicadoBanco = value
        End Set
    End Property

    Public Property Referencia As String
        Get
            Return _Referencia
        End Get
        Set(value As String)
            _Referencia = value
        End Set
    End Property

    Public Property Anulado As Boolean
        Get
            Return _Anulado
        End Get
        Set(value As Boolean)
            _Anulado = value
        End Set
    End Property

    Public Property Contabilizado As Boolean
        Get
            Return _Contabilizado
        End Get
        Set(value As Boolean)
            _Contabilizado = value
        End Set
    End Property

    Public Property AsientoContable As String
        Get
            Return _AsientoContable
        End Get
        Set(value As String)
            _AsientoContable = value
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
