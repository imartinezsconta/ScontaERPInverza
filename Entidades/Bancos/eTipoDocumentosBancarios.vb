Public Class eTipoDocumentosBancarios
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTipoDocumento As Integer
    Private _Descripcion As String
    Private _Activo As Boolean
    Private _Ingreso As Boolean
    Private _Cheque As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dTipoDocumentosBancarios()
        IdEmpresa = 0
        IdTipoDocumento = 0
        Descripcion = String.Empty
        Activo = False
        Ingreso = False
        _Cheque = False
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

    Public Property IdTipoDocumento As Integer
        Get
            Return _IdTipoDocumento
        End Get
        Set(value As Integer)
            _IdTipoDocumento = value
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

    Public Property Ingreso As Boolean
        Get
            Return _Ingreso
        End Get
        Set(value As Boolean)
            _Ingreso = value
        End Set
    End Property

    Public Property Cheque As Boolean
        Get
            Return _Cheque
        End Get
        Set(value As Boolean)
            _Cheque = value
        End Set
    End Property
#End Region
End Class
