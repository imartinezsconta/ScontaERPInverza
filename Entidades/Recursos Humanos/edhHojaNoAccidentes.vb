Public Class edhHojaNoAccidentes
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdHojaNA As Integer
    Private _Mes As Integer
    Private _Ano As Integer
    Private _Fecha As DateTime
    Private _CodigoEmpresa As String
    Private _RazonSocial As String
    Private _Direccion As String
    Private _Trabajadores As Integer
    Private _Trabajadoras As Integer
    Private _IdDepartamento As Integer
    Private _IdMunicipio As Integer
    Private _RepresentanteLegal As String
    Private _CargoEmpresa As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub ddhHojaNoAccidentes()
        IdEmpresa = 0
        IdHojaNA = 0
        Mes = 0
        Ano = 0
        Fecha = String.Empty
        CodigoEmpresa = String.Empty
        RazonSocial = String.Empty
        Direccion = String.Empty
        Trabajadores = 0
        Trabajadoras = 0
        IdDepartamento = 0
        IdMunicipio = 0
        RepresentanteLegal = String.Empty
        CargoEmpresa = String.Empty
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

    Public Property IdHojaNA As Integer
        Get
            Return _IdHojaNA
        End Get
        Set(value As Integer)
            _IdHojaNA = value
        End Set
    End Property

    Public Property Mes As Integer
        Get
            Return _Mes
        End Get
        Set(value As Integer)
            _Mes = value
        End Set
    End Property

    Public Property Ano As Integer
        Get
            Return _Ano
        End Get
        Set(value As Integer)
            _Ano = value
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

    Public Property CodigoEmpresa As String
        Get
            Return _CodigoEmpresa
        End Get
        Set(value As String)
            _CodigoEmpresa = value
        End Set
    End Property

    Public Property RazonSocial As String
        Get
            Return _RazonSocial
        End Get
        Set(value As String)
            _RazonSocial = value
        End Set
    End Property

    Public Property Direccion As String
        Get
            Return _Direccion
        End Get
        Set(value As String)
            _Direccion = value
        End Set
    End Property

    Public Property Trabajadores As Integer
        Get
            Return _Trabajadores
        End Get
        Set(value As Integer)
            _Trabajadores = value
        End Set
    End Property

    Public Property Trabajadoras As Integer
        Get
            Return _Trabajadoras
        End Get
        Set(value As Integer)
            _Trabajadoras = value
        End Set
    End Property

    Public Property IdDepartamento As Integer
        Get
            Return _IdDepartamento
        End Get
        Set(value As Integer)
            _IdDepartamento = value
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

    Public Property RepresentanteLegal As String
        Get
            Return _RepresentanteLegal
        End Get
        Set(value As String)
            _RepresentanteLegal = value
        End Set
    End Property

    Public Property CargoEmpresa As String
        Get
            Return _CargoEmpresa
        End Get
        Set(value As String)
            _CargoEmpresa = value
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
