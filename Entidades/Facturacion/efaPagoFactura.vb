Public Class efaPagoFactura
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdPago As Integer
    Private _IdFactura As String
    Private _NoFactura As String
    Private _IdCliente As Integer
    Private _Fecha As String
    Private _TipoPago As String
    Private _Referencia As String
    Private _Moneda As String
    Private _IdROC As Integer
    Private _ROC As String
    Private _IdRetencion As Integer
    Private _TasaCambio As Double
    Private _ValorCordobas As Double
    Private _ValorDolares As Double
    Private _Observacion As String
    Private _Anulado As Boolean
    Private _FechaAnulado As Date
    Private _AnuladoPor As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaPagoFactura()
        IdEmpresa = 0
        IdPago = 0
        IdFactura = String.Empty
        NoFactura = String.Empty
        IdCliente = 0
        Fecha = String.Empty
        TipoPago = String.Empty
        Referencia = String.Empty
        Moneda = String.Empty
        IdROC = 0
        ROC = String.Empty
        IdRetencion = 0
        TasaCambio = 0
        TasaCambioParalelo = 0
        ValorCordobas = 0
        ValorDolares = 0
        Observacion = String.Empty
        Anulado = False
        FechaAnulado = Now
        AnuladoPor = String.Empty
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdPago As Integer
        Get
            Return _IdPago
        End Get
        Set(value As Integer)
            _IdPago = value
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

    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(value As Integer)
            _IdCliente = value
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

    Public Property TipoPago As String
        Get
            Return _TipoPago
        End Get
        Set(value As String)
            _TipoPago = value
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

    Public Property Moneda As String
        Get
            Return _Moneda
        End Get
        Set(value As String)
            _Moneda = value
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

    Public Property ValorCordobas As Double
        Get
            Return _ValorCordobas
        End Get
        Set(value As Double)
            _ValorCordobas = value
        End Set
    End Property

    Public Property ValorDolares As Double
        Get
            Return _ValorDolares
        End Get
        Set(value As Double)
            _ValorDolares = value
        End Set
    End Property

    Public Property Observacion As String
        Get
            Return _Observacion
        End Get
        Set(value As String)
            _Observacion = value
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

    Public Property FechaAnulado As Date
        Get
            Return _FechaAnulado
        End Get
        Set(value As Date)
            _FechaAnulado = value
        End Set
    End Property

    Public Property AnuladoPor As String
        Get
            Return _AnuladoPor
        End Get
        Set(value As String)
            _AnuladoPor = value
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

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property ROC As String
        Get
            Return _ROC
        End Get
        Set(value As String)
            _ROC = value
        End Set
    End Property

    Public Property TasaCambioParalelo As Double

    Public Property IdRetencion As Integer
        Get
            Return _IdRetencion
        End Get
        Set(value As Integer)
            _IdRetencion = value
        End Set
    End Property

    Public Property IdROC As Integer
        Get
            Return _IdROC
        End Get
        Set(value As Integer)
            _IdROC = value
        End Set
    End Property
#End Region
End Class
