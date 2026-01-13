Public Class ecaTipoEgreso
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTipoEgreso As Integer
    Private _Descripcion As String
    Private _CuentaCredito As String
    Private _uc As String
    Private _um As String

#End Region

#Region "Constructor"
    Public Sub dcaTipoEgreso()
        IdEmpresa = 0
        _IdTipoEgreso = 0
        Descripcion = String.Empty
        CuentaCredito = String.Empty
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdTipoEgreso As Integer
        Get
            Return _IdTipoEgreso
        End Get
        Set(value As Integer)
            _IdTipoEgreso = value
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

    Public Property CuentaCredito As String
        Get
            Return _CuentaCredito
        End Get
        Set(value As String)
            _CuentaCredito = value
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
