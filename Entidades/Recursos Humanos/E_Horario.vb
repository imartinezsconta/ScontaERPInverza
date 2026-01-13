Public Class E_Horario
#Region "Atributos"
    Private _IdHorario As Integer
    Private _Descripcion As String
    Private _HoraEntrada As String
    Private _HoraSalida As String
    Private _HorasConsideradas As Double
    Private _HorasExtras As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_Horario()
        _IdHorario = 0
        _Descripcion = String.Empty
        _HoraEntrada = String.Empty
        _HoraSalida = String.Empty
        _HorasConsideradas = 0
        _HorasExtras = 0
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdHorario() As Integer
        Get
            Return _IdHorario
        End Get
        Set(ByVal value As Integer)
            _IdHorario = value
        End Set
    End Property
    Public Property Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property HoraEntrada() As String
        Get
            Return _HoraEntrada
        End Get
        Set(ByVal value As String)
            _HoraEntrada = value
        End Set
    End Property
    Public Property HoraSalida() As String
        Get
            Return _HoraSalida
        End Get
        Set(ByVal value As String)
            _HoraSalida = value
        End Set
    End Property
    Public Property HorasConsideradas() As Double
        Get
            Return _HorasConsideradas
        End Get
        Set(ByVal value As Double)
            _HorasConsideradas = value
        End Set
    End Property
    Public Property HorasExtras() As Double
        Get
            Return _HorasExtras
        End Get
        Set(ByVal value As Double)
            _HorasExtras = value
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
