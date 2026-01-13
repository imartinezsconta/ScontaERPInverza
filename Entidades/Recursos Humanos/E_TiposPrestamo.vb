Public Class E_TiposPrestamo
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTipoPrestamo As Integer
    Private _Descripcion As String
    Private _CuentaContable As String
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dTiposPrestamo()
        IdEmpresa = 0
        IdTipoPrestamo = 0
        Descripcion = String.Empty
        CuentaContable = String.Empty
        Activo = False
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

    Public Property IdTipoPrestamo As Integer
        Get
            Return _IdTipoPrestamo
        End Get
        Set(value As Integer)
            _IdTipoPrestamo = value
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

    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(value As Boolean)
            _Activo = value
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

    Public Property CuentaContable As String
        Get
            Return _CuentaContable
        End Get
        Set(value As String)
            _CuentaContable = value
        End Set
    End Property
#End Region
End Class
