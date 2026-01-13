Public Class E_PagarRetA
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdPagarA As Integer
    Private _RazonSocial As String
    Private _PagarseA As String
    Private _Direccion As String
    Private _Concepto As String
    Private _Cuenta As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_PagarRetA()
        IdEmpresa = 0
        _IdPagarA = 0
        _RazonSocial = String.Empty
        _PagarseA = String.Empty
        _Direccion = String.Empty
        _Concepto = String.Empty
        _Cuenta = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdPagarA() As Integer
        Get
            Return _IdPagarA
        End Get
        Set(ByVal value As Integer)
            _IdPagarA = value
        End Set
    End Property
    Public Property RazonSocial() As String
        Get
            Return _RazonSocial
        End Get
        Set(ByVal value As String)
            _RazonSocial = value
        End Set
    End Property
    Public Property PagarseA() As String
        Get
            Return _PagarseA
        End Get
        Set(ByVal value As String)
            _PagarseA = value
        End Set
    End Property
    Public Property Direccion() As String
        Get
            Return _Direccion
        End Get
        Set(ByVal value As String)
            _Direccion = value
        End Set
    End Property
    Public Property Concepto() As String
        Get
            Return _Concepto
        End Get
        Set(ByVal value As String)
            _Concepto = value
        End Set
    End Property
    Public Property Cuenta() As String
        Get
            Return _Cuenta
        End Get
        Set(ByVal value As String)
            _Cuenta = value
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
