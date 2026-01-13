Public Class eClientesApp
#Region "Atributos"
    Private _IdCliente As Integer
    Private _RUCCedula As String
    Private _RazonSocial As String
    Private _GerenteGeneral As String
    Private _Direccion As String
    Private _Telefono As String
    Private _Celular As String
    Private _Correo As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dClientesRentas()
        _IdCliente = 0
        _RUCCedula = String.Empty
        _RazonSocial = String.Empty
        GerenteGeneral = String.Empty
        _Direccion = String.Empty
        _Telefono = String.Empty
        _Celular = String.Empty
        _Correo = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Celular As String
        Get
            Return _Celular
        End Get
        Set(ByVal value As String)
            _Celular = value
        End Set
    End Property
    Public Property Correo As String
        Get
            Return _Correo
        End Get
        Set(ByVal value As String)
            _Correo = value
        End Set
    End Property
    Public Property Direccion As String
        Get
            Return _Direccion
        End Get
        Set(ByVal value As String)
            _Direccion = value
        End Set
    End Property
    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(ByVal value As Integer)
            _IdCliente = value
        End Set
    End Property
    Public Property RazonSocial As String
        Get
            Return _RazonSocial
        End Get
        Set(ByVal value As String)
            _RazonSocial = value
        End Set
    End Property
    Public Property RUCCedula As String
        Get
            Return _RUCCedula
        End Get
        Set(ByVal value As String)
            _RUCCedula = value
        End Set
    End Property
    Public Property Telefono As String
        Get
            Return _Telefono
        End Get
        Set(ByVal value As String)
            _Telefono = value
        End Set
    End Property
    Public Property Uc As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property
    Public Property Um As String
        Get
            Return _um
        End Get
        Set(ByVal value As String)
            _um = value
        End Set
    End Property

    Public Property GerenteGeneral As String
        Get
            Return _GerenteGeneral
        End Get
        Set(value As String)
            _GerenteGeneral = value
        End Set
    End Property
#End Region
End Class
