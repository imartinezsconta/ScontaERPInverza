
Public Class eDetalleGastosPoliza

#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _NumeroPoliza As String
    Private _IdGPoliza As Integer
    Private _Fecha As String
    Private _IdTipoGastosP As Integer
    Private _Monto As Decimal
    Private _uc As String
    Private _um As String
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


    Public Property NumeroPoliza() As String
        Get
            Return _NumeroPoliza
        End Get
        Set(ByVal value As String)
            _NumeroPoliza = value
        End Set
    End Property


    Public Property IdGPoliza() As Integer
        Get
            Return _IdGPoliza
        End Get
        Set(ByVal value As Integer)
            _IdGPoliza = value
        End Set
    End Property

    Public Property Fecha() As String
        Get
            Return _Fecha
        End Get
        Set(ByVal value As String)
            _Fecha = value
        End Set
    End Property

    Public Property IdTipoGastosP() As Integer
        Get
            Return _IdTipoGastosP
        End Get
        Set(ByVal value As Integer)
            _IdTipoGastosP = value
        End Set
    End Property

    Public Property Monto() As Decimal
        Get
            Return _Monto
        End Get
        Set(ByVal value As Decimal)
            _Monto = value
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
    Public Sub dgastospolizasdetalle()
        IdEmpresa = 0
        IdGPoliza = 0
        Monto = 0.00
        NumeroPoliza = String.Empty
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region



End Class
