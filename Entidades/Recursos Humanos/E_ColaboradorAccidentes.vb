Public Class E_ColaboradorAccidentes
#Region "Atributos"
    Private _IdEmpleado As String
    Private _Id As Integer
    Private _IdTAcc As Integer
    Private _Fecha As Date
    Private _Lugar As String
    Private _Causa As String
    Private _Consecuencia As String
    Private _Descripcion As String
    Private _DiasIncapacidad As Double
    Private _IdAP As Integer
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub L_ColaboradorAccidentes()
        _IdEmpleado = String.Empty
        _Id = 0
        _IdTAcc = 0
        _Fecha = Now
        _Lugar = String.Empty
        _Causa = String.Empty
        _Consecuencia = String.Empty
        _Descripcion = String.Empty
        _DiasIncapacidad = 0
        _IdAP = 0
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
    Public Property IdTAcc() As Integer
        Get
            Return _IdTAcc
        End Get
        Set(ByVal value As Integer)
            _IdTAcc = value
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
    Public Property Lugar() As String
        Get
            Return _Lugar
        End Get
        Set(ByVal value As String)
            _Lugar = value
        End Set
    End Property
    Public Property Causa() As String
        Get
            Return _Causa
        End Get
        Set(ByVal value As String)
            _Causa = value
        End Set
    End Property
    Public Property Consecuencia() As String
        Get
            Return _Consecuencia
        End Get
        Set(ByVal value As String)
            _Consecuencia = value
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
    Public Property DiasIncapacidad() As Double
        Get
            Return _DiasIncapacidad
        End Get
        Set(ByVal value As Double)
            _DiasIncapacidad = value
        End Set
    End Property
    Public Property IdAP() As Integer
        Get
            Return _IdAP
        End Get
        Set(ByVal value As Integer)
            _IdAP = value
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
