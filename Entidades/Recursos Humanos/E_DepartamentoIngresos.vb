Public Class E_DepartamentoIngresos
#Region "Atributos"
    Private _IdDepartamento As Integer
    Private _IdIngreso As Integer
    Private _dh As Integer
    Private _CuentaContable As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_DepartamentoIngresos()
        _IdDepartamento = 0
        _IdIngreso = 0
        _dh = 0
        _CuentaContable = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdDepartamento() As Integer
        Get
            Return _IdDepartamento
        End Get
        Set(ByVal value As Integer)
            _IdDepartamento = value
        End Set
    End Property
    Public Property IdIngreso() As Integer
        Get
            Return _IdIngreso
        End Get
        Set(ByVal value As Integer)
            _IdIngreso = value
        End Set
    End Property
    Public Property Dh() As Integer
        Get
            Return _dh
        End Get
        Set(ByVal value As Integer)
            _dh = value
        End Set
    End Property
    Public Property CuentaContable() As String
        Get
            Return _CuentaContable
        End Get
        Set(ByVal value As String)
            _CuentaContable = value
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
