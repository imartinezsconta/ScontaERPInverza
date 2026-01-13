Public Class efaEncargado

#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEncargado As Integer
    Private _IdEmpleado As Integer
    Private _Encargado As String
    Private _Fecha_Inicio As Date
    Private _Moneda As String
    Private _FondoAsignado As Decimal
    Private _CtaContableActivo As String
    Private _CtaContablePasivo As String
    Private _CtaContableCxC As String
    Private _uc As String
    Private _um As String
#End Region


#Region "Constructor"
    Public Sub efaEncargado()
        IdEmpresa = 0
        IdEncargado = 0
        IdEmpleado = 0
        Encargado = String.Empty
        Fecha_Inicio = Date.Now
        Moneda = String.Empty
        FondoAsignado = 0.00
        CtaContableActivo = String.Empty
        CtaContablePasivo = String.Empty
        CtaContableCxC = String.Empty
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
    Public Property IdEncargado As Integer
        Get
            Return _IdEncargado
        End Get
        Set(value As Integer)
            _IdEncargado = value
        End Set
    End Property
    Public Property IdEmpleado As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(value As Integer)
            _IdEmpleado = value
        End Set
    End Property
    Public Property Encargado As String
        Get
            Return _Encargado
        End Get
        Set(value As String)
            _Encargado = value
        End Set
    End Property
    Public Property Fecha_Inicio As Date
        Get
            Return _Fecha_Inicio
        End Get
        Set(value As Date)
            _Fecha_Inicio = value
        End Set
    End Property

    Public Property Moneda As String
        Get
            Return _Moneda
        End Get
        Set(value As String)
            _Moneda = value
        End Set
    End Property

    Public Property FondoAsignado As Decimal
        Get
            Return _FondoAsignado
        End Get
        Set(value As Decimal)
            _FondoAsignado = value
        End Set
    End Property
    Public Property CtaContableActivo As String
        Get
            Return _CtaContableActivo
        End Get
        Set(value As String)
            _CtaContableActivo = value
        End Set
    End Property
    Public Property CtaContablePasivo As String
        Get
            Return _CtaContablePasivo
        End Get
        Set(value As String)
            _CtaContablePasivo = value
        End Set
    End Property
    Public Property CtaContableCxC As String
        Get
            Return _CtaContableCxC
        End Get
        Set(value As String)
            _CtaContableCxC = value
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
