Public Class E_ColaboradorContrato
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEmpleado As String
    Private _IdTipoContrato As Integer
    Private _Clasificacion As String
    Private _FechaInicio As Date
    Private _FechaFin As Date
    Private _Condiciones As String
    Private _FechaRealizacion As Date
    Private _FechaFirma As Date
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ColaboradorContrato()
        _IdEmpleado = 0
        _IdEmpleado = String.Empty
        _IdTipoContrato = 0
        _Clasificacion = String.Empty
        _FechaInicio = Now
        _FechaFin = Now
        _Condiciones = String.Empty
        _FechaRealizacion = Now
        _FechaFirma = Now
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
    Public Property IdTipoContrato() As Integer
        Get
            Return _IdTipoContrato
        End Get
        Set(ByVal value As Integer)
            _IdTipoContrato = value
        End Set
    End Property
    Public Property Clasificacion() As String
        Get
            Return _Clasificacion
        End Get
        Set(ByVal value As String)
            _Clasificacion = value
        End Set
    End Property
    Public Property FechaInicio() As Date
        Get
            Return _FechaInicio
        End Get
        Set(ByVal value As Date)
            _FechaInicio = value
        End Set
    End Property
    Public Property FechaFin() As Date
        Get
            Return _FechaFin
        End Get
        Set(ByVal value As Date)
            _FechaFin = value
        End Set
    End Property
    Public Property Condiciones() As String
        Get
            Return _Condiciones
        End Get
        Set(ByVal value As String)
            _Condiciones = value
        End Set
    End Property
    Public Property FechaRealizacion() As Date
        Get
            Return _FechaRealizacion
        End Get
        Set(ByVal value As Date)
            _FechaRealizacion = value
        End Set
    End Property
    Public Property FechaFirma() As Date
        Get
            Return _FechaFirma
        End Get
        Set(ByVal value As Date)
            _FechaFirma = value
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
