Public Class efaTipoND
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTipoND As Integer
    Private _Descripcion As String
    Private _CuentaContable As String
    Private _RevierteIVA As Boolean
    Private _GeneraEntrada As Boolean
    Private _uc As String
    Private _um As String
#End Region


#Region "Constructor"
    Public Sub dfaTipoND()
        IdEmpresa = 0
        IdTipoND = 0
        Descripcion = String.Empty
        CuentaContable = String.Empty
        RevierteIVA = False
        GeneraEntrada = False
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

    Public Property IdTipoND As Integer
        Get
            Return _IdTipoND
        End Get
        Set(value As Integer)
            _IdTipoND = value
        End Set
    End Property

    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property CuentaContable As String
        Get
            Return _CuentaContable
        End Get
        Set(value As String)
            _CuentaContable = value
        End Set
    End Property

    Public Property RevierteIVA As Boolean
        Get
            Return _RevierteIVA
        End Get
        Set(value As Boolean)
            _RevierteIVA = value
        End Set
    End Property

    Public Property GeneraEntrada As Boolean
        Get
            Return _GeneraEntrada
        End Get
        Set(value As Boolean)
            _GeneraEntrada = value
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
