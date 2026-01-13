Public Class efaLimiteCredito
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdLimiteCredito As Integer
    Private _FechaRegistro As String
    Private _Descripcion As String
    Private _DiasCredito As Integer
    Private _TC As Decimal
    Private _MontoLimiteC As Decimal
    Private _MontoLimiteU As Decimal
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaZonaGeografica()
        IdEmpresa = 0
        IdLimiteCredito = 0
        Descripcion = String.Empty
        DiasCredito = 0
        FechaRegistro = String.Empty
        TC = 0.0
        MontoLimiteC = 0.0
        MontoLimiteU = 0.0
        _Activo = False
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

    Public Property IdLimiteCredito As Integer
        Get
            Return _IdLimiteCredito
        End Get
        Set(value As Integer)
            _IdLimiteCredito = value
        End Set
    End Property

    Public Property FechaRegistro As String
        Get
            Return _FechaRegistro
        End Get
        Set(value As String)
            _FechaRegistro = value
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

    Public Property DiasCredito As Integer
        Get
            Return _DiasCredito
        End Get
        Set(value As Integer)
            _DiasCredito = value
        End Set
    End Property

    Public Property TC As Decimal
        Get
            Return _TC
        End Get
        Set(value As Decimal)
            _TC = value
        End Set
    End Property

    Public Property MontoLimiteC As Decimal
        Get
            Return _MontoLimiteC$
        End Get
        Set(value As Decimal)
            _MontoLimiteC$ = value
        End Set
    End Property
    Public Property MontoLimiteU As Decimal
        Get
            Return _MontoLimiteU
        End Get
        Set(value As Decimal)
            _MontoLimiteU = value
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

    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(ByVal value As Boolean)
            _Activo = value
        End Set
    End Property
#End Region
End Class
