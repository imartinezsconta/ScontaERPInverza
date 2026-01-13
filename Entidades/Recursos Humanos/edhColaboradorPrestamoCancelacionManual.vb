Public Class edhColaboradorPrestamoCancelacionManual
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdPagoManual As Integer
    Private _IdPrestamo As Integer
    Private _IdEmpleado As Integer
    Private _Fecha As DateTime
    Private _Comentarios As String
    Private _MontoPrestamo As Double
    Private _MontoCancelado As Double
    Private _Moneda As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Cosntructor"
    Public Sub ddhColaboradorPrestamoCancelacionManual()
        _IdEmpleado = 0
        IdPagoManual = 0
        IdPrestamo = 0
        _IdEmpleado = 0
        Fecha = Now
        Comentarios = String.Empty
        MontoPrestamo = 0
        MontoCancelado = 0
        Moneda = String.Empty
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

    Public Property IdPagoManual As Integer
        Get
            Return _IdPagoManual
        End Get
        Set(value As Integer)
            _IdPagoManual = value
        End Set
    End Property

    Public Property IdPrestamo As Integer
        Get
            Return _IdPrestamo
        End Get
        Set(value As Integer)
            _IdPrestamo = value
        End Set
    End Property

    Public Property IdEmpleado As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(value As Integer)
            _IdEmpleado = value
        End Set
    End Property

    Public Property Fecha As Date
        Get
            Return _Fecha
        End Get
        Set(value As Date)
            _Fecha = value
        End Set
    End Property

    Public Property Comentarios As String
        Get
            Return _Comentarios
        End Get
        Set(value As String)
            _Comentarios = value
        End Set
    End Property

    Public Property MontoPrestamo As Double
        Get
            Return _MontoPrestamo
        End Get
        Set(value As Double)
            _MontoPrestamo = value
        End Set
    End Property

    Public Property MontoCancelado As Double
        Get
            Return _MontoCancelado
        End Get
        Set(value As Double)
            _MontoCancelado = value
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
End Class
