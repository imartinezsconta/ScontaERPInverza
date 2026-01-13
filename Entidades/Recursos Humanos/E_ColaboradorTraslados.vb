Public Class E_ColaboradorTraslados
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEmpleado As Integer
    Private _IdTraslado As Integer
    Private _Fecha As String
    Private _IdDepartamentoOrigen As Integer
    Private _IdDepartamentoDestino As Integer
    Private _FechaInicio As String
    Private _FechaFinal As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ColaboradorTraslados()
        IdEmpresa = 0
        IdEmpleado = 0
        IdTraslado = 0
        Fecha = String.Empty
        IdDepartamentoOrigen = 0
        IdDepartamentoDestino = 0
        FechaInicio = String.Empty
        FechaFinal = String.Empty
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

    Public Property IdEmpleado As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(value As Integer)
            _IdEmpleado = value
        End Set
    End Property

    Public Property IdTraslado As Integer
        Get
            Return _IdTraslado
        End Get
        Set(value As Integer)
            _IdTraslado = value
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

    Public Property IdDepartamentoOrigen As Integer
        Get
            Return _IdDepartamentoOrigen
        End Get
        Set(value As Integer)
            _IdDepartamentoOrigen = value
        End Set
    End Property

    Public Property IdDepartamentoDestino As Integer
        Get
            Return _IdDepartamentoDestino
        End Get
        Set(value As Integer)
            _IdDepartamentoDestino = value
        End Set
    End Property

    Public Property FechaInicio As String
        Get
            Return _FechaInicio
        End Get
        Set(value As String)
            _FechaInicio = value
        End Set
    End Property

    Public Property FechaFinal As String
        Get
            Return _FechaFinal
        End Get
        Set(value As String)
            _FechaFinal = value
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
