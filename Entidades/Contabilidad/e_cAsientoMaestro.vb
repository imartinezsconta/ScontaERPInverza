Public Class e_cAsientoMaestro
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdAsiento As String
    Private _Fecha As String
    Private _Descripcion As String
    Private _TipoAsiento As Integer
    Private _TipoDocumento As Integer
    Private _TasaCambio As Double
    Private _Aplicado As Boolean
    Private _Declarado As Boolean
    Private _Revertido As Boolean
    Private _AsientoReversion As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub c_cAsientoMaestro()
        _IdEmpresa = 0
        _IdAsiento = String.Empty
        _Fecha = String.Empty
        _Descripcion = String.Empty
        _TipoAsiento = 0
        _TipoDocumento = 0
        _TasaCambio = 0
        _Aplicado = False
        _Declarado = False
        _Revertido = False
        _AsientoReversion = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpresa() As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
        End Set
    End Property
    Public Property IdAsiento() As String
        Get
            Return _IdAsiento
        End Get
        Set(ByVal value As String)
            _IdAsiento = value
        End Set
    End Property
    Public Property Fecha() As String
        Get
            Return _Fecha
        End Get
        Set(ByVal value As String)
            _Fecha = value
        End Set
    End Property
    Public Property Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property TipoAsiento() As Integer
        Get
            Return _TipoAsiento
        End Get
        Set(ByVal value As Integer)
            _TipoAsiento = value
        End Set
    End Property
    Public Property TipoDocumento() As Integer
        Get
            Return _TipoDocumento
        End Get
        Set(ByVal value As Integer)
            _TipoDocumento = value
        End Set
    End Property
    Public Property TasaCambio() As Double
        Get
            Return _TasaCambio
        End Get
        Set(ByVal value As Double)
            _TasaCambio = value
        End Set
    End Property
    Public Property Aplicado() As Boolean
        Get
            Return _Aplicado
        End Get
        Set(ByVal value As Boolean)
            _Aplicado = value
        End Set
    End Property
    Public Property Declarado() As Boolean
        Get
            Return _Declarado
        End Get
        Set(ByVal value As Boolean)
            _Declarado = value
        End Set
    End Property
    Public Property Revertido() As Boolean
        Get
            Return _Revertido
        End Get
        Set(ByVal value As Boolean)
            _Revertido = value
        End Set
    End Property
    Public Property AsientoReversion() As String
        Get
            Return _AsientoReversion
        End Get
        Set(ByVal value As String)
            _AsientoReversion = value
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
