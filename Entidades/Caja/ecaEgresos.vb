Public Class ecaEgresos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEgreso As Integer
    Private _Fecha As String
    Private _IdTipoEgreso As Integer
    Private _Documento As String
    Private _Concepto As String
    Private _IdProveedor As Integer
    Private _EgresoCordobas As Double
    Private _EgresoDolares As Double
    Private _ValorEgreso As Double
    Private _TasaCambio As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaEgresos()
        IdEmpresa = 0
        IdEgreso = 0
        Fecha = String.Empty
        _IdTipoEgreso = 0
        Documento = String.Empty
        Concepto = String.Empty
        _IdProveedor = 0
        EgresoCordobas = 0
        EgresoDolares = 0
        ValorEgreso = 0
        TasaCambio = 0
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEgreso As Integer
        Get
            Return _IdEgreso
        End Get
        Set(value As Integer)
            _IdEgreso = value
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

    Public Property IdTipoEgreso As Integer
        Get
            Return _IdTipoEgreso
        End Get
        Set(value As Integer)
            _IdTipoEgreso = value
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

    Public Property Concepto As String
        Get
            Return _Concepto
        End Get
        Set(value As String)
            _Concepto = value
        End Set
    End Property

    Public Property EgresoCordobas As Double
        Get
            Return _EgresoCordobas
        End Get
        Set(value As Double)
            _EgresoCordobas = value
        End Set
    End Property

    Public Property EgresoDolares As Double
        Get
            Return _EgresoDolares
        End Get
        Set(value As Double)
            _EgresoDolares = value
        End Set
    End Property

    Public Property ValorEgreso As Double
        Get
            Return _ValorEgreso
        End Get
        Set(value As Double)
            _ValorEgreso = value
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

    Public Property IdProveedor As Integer
        Get
            Return _IdProveedor
        End Get
        Set(value As Integer)
            _IdProveedor = value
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
#End Region
End Class
