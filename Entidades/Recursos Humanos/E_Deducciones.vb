Public Class E_Deducciones
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdDeduccion As Integer
    Private _Descripcion As String
    Private _Activa As Boolean
    Private _IdPagarA As Integer
    Private _AP As Boolean
    Private _Proporcion As Double
    Private _ValorBase As Double
    Private _AntesINSS As Boolean
    Private _AfectarAguinaldo As Boolean
    Private _TotalizarLiquidacion As Boolean
    Private _CargaMasiva As Boolean
    Private _Clasificacion As String
    Private _TipoNovedad As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_Deducciones()
        IdEmpresa = 0
        _IdDeduccion = 0
        _Descripcion = String.Empty
        _Activa = False
        _IdPagarA = 0
        _AP = False
        _Proporcion = 0
        _ValorBase = 0
        AntesINSS = False
        AfectarAguinaldo = False
        TotalizarLiquidacion = False
        CargaMasiva = False
        Clasificacion = String.Empty
        TipoNovedad = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdDeduccion() As Integer
        Get
            Return _IdDeduccion
        End Get
        Set(ByVal value As Integer)
            _IdDeduccion = value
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
    Public Property Activa() As Boolean
        Get
            Return _Activa
        End Get
        Set(ByVal value As Boolean)
            _Activa = value
        End Set
    End Property
    Public Property IdPagarA() As Integer
        Get
            Return _IdPagarA
        End Get
        Set(ByVal value As Integer)
            _IdPagarA = value
        End Set
    End Property
    Public Property AP() As Boolean
        Get
            Return _AP
        End Get
        Set(ByVal value As Boolean)
            _AP = value
        End Set
    End Property
    Public Property Proporcion() As Double
        Get
            Return _Proporcion
        End Get
        Set(ByVal value As Double)
            _Proporcion = value
        End Set
    End Property
    Public Property ValorBase() As Double
        Get
            Return _ValorBase
        End Get
        Set(ByVal value As Double)
            _ValorBase = value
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

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property AntesINSS As Boolean
        Get
            Return _AntesINSS
        End Get
        Set(value As Boolean)
            _AntesINSS = value
        End Set
    End Property

    Public Property AfectarAguinaldo As Boolean
        Get
            Return _AfectarAguinaldo
        End Get
        Set(value As Boolean)
            _AfectarAguinaldo = value
        End Set
    End Property

    Public Property TotalizarLiquidacion As Boolean
        Get
            Return _TotalizarLiquidacion
        End Get
        Set(value As Boolean)
            _TotalizarLiquidacion = value
        End Set
    End Property

    Public Property CargaMasiva As Boolean
        Get
            Return _CargaMasiva
        End Get
        Set(value As Boolean)
            _CargaMasiva = value
        End Set
    End Property

    Public Property Clasificacion As String
        Get
            Return _Clasificacion
        End Get
        Set(value As String)
            _Clasificacion = value
        End Set
    End Property

    Public Property TipoNovedad As String
        Get
            Return _TipoNovedad
        End Get
        Set(value As String)
            _TipoNovedad = value
        End Set
    End Property
#End Region
End Class
