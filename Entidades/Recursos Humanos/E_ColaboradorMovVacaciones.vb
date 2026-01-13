Public Class E_ColaboradorMovVacaciones
#Region "Atributos"
    Private _IdEmpleado As String
    Private _Id As Integer
    Private _Fecha As Date
    Private _Movimiento As String
    Private _Acumular As Double
    Private _Disminuir As Double
    Private _Monto As Double
    Private _Referencia As String
    Private _Comentarios As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ColaboradorMovVacaciones()
        _IdEmpleado = String.Empty
        _Id = 0
        _Fecha = Now
        _Movimiento = String.Empty
        _Acumular = 0
        _Disminuir = 0
        _Monto = 0
        _Referencia = String.Empty
        _Comentarios = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpleado() As String
        Get
            Return _IdEmpleado
        End Get
        Set(ByVal value As String)
            _IdEmpleado = value
        End Set
    End Property
    Public Property Id() As Integer
        Get
            Return _Id
        End Get
        Set(ByVal value As Integer)
            _Id = value
        End Set
    End Property
    Public Property Fecha() As Date
        Get
            Return _Fecha
        End Get
        Set(ByVal value As Date)
            _Fecha = value
        End Set
    End Property
    Public Property Movimiento() As String
        Get
            Return _Movimiento
        End Get
        Set(ByVal value As String)
            _Movimiento = value
        End Set
    End Property
    Public Property Acumular() As Double
        Get
            Return _Acumular
        End Get
        Set(ByVal value As Double)
            _Acumular = value
        End Set
    End Property
    Public Property Disminuir() As Double
        Get
            Return _Disminuir
        End Get
        Set(ByVal value As Double)
            _Disminuir = value
        End Set
    End Property
    Public Property Monto() As Double
        Get
            Return _Monto
        End Get
        Set(ByVal value As Double)
            _Monto = value
        End Set
    End Property
    Public Property Referencia() As String
        Get
            Return _Referencia
        End Get
        Set(ByVal value As String)
            _Referencia = value
        End Set
    End Property
    Public Property Comentarios() As String
        Get
            Return _Comentarios
        End Get
        Set(ByVal value As String)
            _Comentarios = value
        End Set
    End Property
    Public Property Uc() As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property
    Public Property Um() As String
        Get
            Return _um
        End Get
        Set(ByVal value As String)
            _um = value
        End Set
    End Property
#End Region
End Class
