Public Class E_DepartamentoDeducciones
#Region "Atributos"
    Private _IdDepartamento As Integer
    Private _IdDeduccion As Integer
    Private _DH As Integer
    Private _CuentaContable As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_DepartamentoDeducciones()
        _IdDepartamento = 0
        _IdDeduccion = 0
        _DH = 0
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
    Public Property IdDeduccion() As Integer
        Get
            Return _IdDeduccion
        End Get
        Set(ByVal value As Integer)
            _IdDeduccion = value
        End Set
    End Property
    Public Property DH() As Integer
        Get
            Return _DH
        End Get
        Set(ByVal value As Integer)
            _DH = value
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
