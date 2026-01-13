Public Class edhTipoContrato
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTipoContrato As Integer
    Private _Descripcion As String
    Private _Profesion As String
    Private _EstadoCivil As String
    Private _Contrato As Byte()
    Private _Activo As Boolean
    Private _IdDepartamentoGeografico As Integer
    Private _IdMunicipio As Integer
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub ddhTipoContrato()
        IdEmpresa = 0
        IdTipoContrato = 0
        Descripcion = String.Empty
        Profesion = String.Empty
        EstadoCivil = String.Empty
        Contrato = Nothing
        Activo = False
        IdDepartamentoGeografico = 0
        IdMunicipio = 0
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

    Public Property IdTipoContrato As Integer
        Get
            Return _IdTipoContrato
        End Get
        Set(value As Integer)
            _IdTipoContrato = value
        End Set
    End Property

    Public Property Contrato As Byte()
        Get
            Return _Contrato
        End Get
        Set(value As Byte())
            _Contrato = value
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

    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property Profesion As String
        Get
            Return _Profesion
        End Get
        Set(value As String)
            _Profesion = value
        End Set
    End Property

    Public Property EstadoCivil As String
        Get
            Return _EstadoCivil
        End Get
        Set(value As String)
            _EstadoCivil = value
        End Set
    End Property

    Public Property IdDepartamentoGeografico As Integer
        Get
            Return _IdDepartamentoGeografico
        End Get
        Set(value As Integer)
            _IdDepartamentoGeografico = value
        End Set
    End Property

    Public Property IdMunicipio As Integer
        Get
            Return _IdMunicipio
        End Get
        Set(value As Integer)
            _IdMunicipio = value
        End Set
    End Property
#End Region

End Class
