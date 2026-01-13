Public Class eInventarioFisico
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdInventario As Integer
    Private _IdBodega As Integer
    Private _Fecha As Date
    Private _Descripcion As String
    Private _PrimerConteo As Boolean
    Private _SegundoConteo As Boolean
    Private _CCSobrante As String
    Private _CCFaltante As String
    Private _Finalizado As Boolean
    Private _Contabilizado As Boolean
    Private _IdAsientoContable As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dciInventarioFisico()
        IdEmpresa = 0
        IdInventario = 0
        IdBodega = 0
        Fecha = Now
        Descripcion = String.Empty
        PrimerConteo = False
        SegundoConteo = False
        CCSobrante = String.Empty
        CCFaltante = String.Empty
        Finalizado = False
        Contabilizado = False
        IdAsientoContable = String.Empty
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

    Public Property IdInventario As Integer
        Get
            Return _IdInventario
        End Get
        Set(value As Integer)
            _IdInventario = value
        End Set
    End Property

    Public Property Fecha As Date
        Get
            Return _Fecha
        End Get
        Set(value As Date)
            _Fecha = value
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

    Public Property PrimerConteo As Boolean
        Get
            Return _PrimerConteo
        End Get
        Set(value As Boolean)
            _PrimerConteo = value
        End Set
    End Property

    Public Property SegundoConteo As Boolean
        Get
            Return _SegundoConteo
        End Get
        Set(value As Boolean)
            _SegundoConteo = value
        End Set
    End Property

    Public Property CCSobrante As String
        Get
            Return _CCSobrante
        End Get
        Set(value As String)
            _CCSobrante = value
        End Set
    End Property

    Public Property CCFaltante As String
        Get
            Return _CCFaltante
        End Get
        Set(value As String)
            _CCFaltante = value
        End Set
    End Property

    Public Property Finalizado As Boolean
        Get
            Return _Finalizado
        End Get
        Set(value As Boolean)
            _Finalizado = value
        End Set
    End Property

    Public Property Contabilizado As Boolean
        Get
            Return _Contabilizado
        End Get
        Set(value As Boolean)
            _Contabilizado = value
        End Set
    End Property

    Public Property IdAsientoContable As String
        Get
            Return _IdAsientoContable
        End Get
        Set(value As String)
            _IdAsientoContable = value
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

    Public Property IdBodega As Integer
        Get
            Return _IdBodega
        End Get
        Set(value As Integer)
            _IdBodega = value
        End Set
    End Property
#End Region

End Class
