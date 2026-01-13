Public Class E_Colaborador
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEmpleado As Integer
    Private _Apellidos As String
    Private _Nombres As String
    Private _IdDepartamento As Integer
    Private _EstadoEmpleado As String
    Private _TipoEmpleado As Integer
    Private _IdNomina As Integer
    Private _IdPuesto As Integer
    Private _FechaIngreso As Date
    Private _FechaSalida As Date
    Private _Indemnizacion As Boolean
    Private _SalarioMensual As Double
    Private _SalarioMensualD As Double
    Private _FormaPago As String
    Private _Banco As String
    Private _NoCuenta As String
    Private _NoCedula As String
    Private _NoINSS As String
    Private _EstadoCivil As String
    Private _FechaNacimiento As Date
    Private _LugarNacimiento As String
    Private _Nacionalidad As String
    Private _Sexo As String
    Private _Direccion As String
    Private _TelefonoDomicilio As String
    Private _TelefonoCelular As String
    Private _TelefonoOficina As String
    Private _IdNA As Integer
    Private _Comentarios As String
    Private _Fotografia As Byte()
    Private _DiasVacaciones As Double
    Private _DiasAguinaldo As Double
    Private _SaldoAguinaldo As Double
    Private _SaldoIndemnizacion As Double
    Private _TipoSangre As String
    Private _Estatura As String
    Private _ColorPiel As String
    Private _ColorOjos As String
    Private _ColorPelo As String
    Private _CorreoElectronico As String
    Private _NoPasaporte As String
    Private _NoLicenciaConducir As String
    Private _HorasExtras As Boolean
    Private _Alergias As String
    Private _Padecimientos As String
    Private _Foto As Byte()
    Private _Comision As Boolean
    Private _SalarioDolares As Boolean
    Private _Administracion As Boolean
    Private _Vacaciones
    Private _BonificacionC As Double
    Private _BonificacionD As Double
    Private _uc As String
    Private _um As String
    Private _IdDepartamentoGeografico As Integer
    Private _IdMunicipio As Integer
    Private _CCPrestamos As String
    Private _IdEA As Integer
    Private _PorcentajeEA As Double
    Private _IdEJ As Integer
    Private _PorcentajeEJ As Double
    Private _IdNominaINSS As Integer
    Private _TipoEmpleo As String
#End Region

#Region "Constructor"
    Public Sub L_Colaborador()
        _IdEmpleado = 0
        _IdEmpleado = 0
        _Apellidos = String.Empty
        _Nombres = String.Empty
        _IdDepartamento = 0
        _EstadoEmpleado = String.Empty
        _TipoEmpleado = 0
        _IdNomina = 0
        _IdPuesto = 0
        _FechaIngreso = Now
        _FechaSalida = Now
        _Indemnizacion = False
        _SalarioMensual = 0
        SalarioMensualD = 0
        _FormaPago = String.Empty
        Banco = String.Empty
        _NoCuenta = String.Empty
        _NoCedula = String.Empty
        _NoINSS = String.Empty
        _EstadoCivil = String.Empty
        _FechaNacimiento = Now
        _LugarNacimiento = String.Empty
        _Nacionalidad = String.Empty
        _Sexo = String.Empty
        _Direccion = String.Empty
        _TelefonoDomicilio = String.Empty
        _TelefonoCelular = String.Empty
        _TelefonoOficina = String.Empty
        _IdNA = 0
        _Comentarios = String.Empty
        _Fotografia = Nothing
        _DiasVacaciones = 0
        _DiasAguinaldo = 0
        _SaldoAguinaldo = 0
        _SaldoIndemnizacion = 0
        _TipoSangre = String.Empty
        _Estatura = String.Empty
        _ColorPiel = String.Empty
        _ColorOjos = String.Empty
        _ColorPelo = String.Empty
        _CorreoElectronico = String.Empty
        _NoPasaporte = String.Empty
        _NoLicenciaConducir = String.Empty
        _HorasExtras = False
        _Alergias = String.Empty
        _Padecimientos = String.Empty
        _Comision = False
        SalarioDolares = False
        _Administracion = False
        Vacaciones = 0
        BonificacionC = 0
        BonificacionD = 0
        _uc = String.Empty
        _um = String.Empty
        _IdDepartamentoGeografico = 0
        _IdMunicipio = 0
        CCPrestamos = String.Empty
        IdEA = 0
        PorcentajeEA = 0
        IdEJ = 0
        PorcentajeEJ = 0
        _IdNominaINSS = 0
        TipoEmpleo = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Administracion As Boolean
        Get
            Return _Administracion
        End Get
        Set(ByVal value As Boolean)
            _Administracion = value
        End Set
    End Property
    Public Property Comision As Boolean
        Get
            Return _Comision
        End Get
        Set(ByVal value As Boolean)
            _Comision = value
        End Set
    End Property
    Public Property IdDepartamento As Integer
        Get
            Return _IdDepartamento
        End Get
        Set(ByVal value As Integer)
            _IdDepartamento = value
        End Set
    End Property
    Public Property IdEmpleado() As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(ByVal value As Integer)
            _IdEmpleado = value
        End Set
    End Property

    Public Property Apellidos() As String
        Get
            Return _Apellidos
        End Get
        Set(ByVal value As String)
            _Apellidos = value
        End Set
    End Property
    Public Property Nombres() As String
        Get
            Return _Nombres
        End Get
        Set(ByVal value As String)
            _Nombres = value
        End Set
    End Property
    Public Property EstadoEmpleado() As String
        Get
            Return _EstadoEmpleado
        End Get
        Set(ByVal value As String)
            _EstadoEmpleado = value
        End Set
    End Property
    Public Property TipoEmpleado() As Integer
        Get
            Return _TipoEmpleado
        End Get
        Set(ByVal value As Integer)
            _TipoEmpleado = value
        End Set
    End Property
    Public Property IdNomina() As Integer
        Get
            Return _IdNomina
        End Get
        Set(ByVal value As Integer)
            _IdNomina = value
        End Set
    End Property
    Public Property IdPuesto() As Integer
        Get
            Return _IdPuesto
        End Get
        Set(ByVal value As Integer)
            _IdPuesto = value
        End Set
    End Property
    Public Property FechaIngreso() As Date
        Get
            Return _FechaIngreso
        End Get
        Set(ByVal value As Date)
            _FechaIngreso = value
        End Set
    End Property
    Public Property FechaSalida() As Date
        Get
            Return _FechaSalida
        End Get
        Set(ByVal value As Date)
            _FechaSalida = value
        End Set
    End Property
    Public Property Indemnizacion() As Boolean
        Get
            Return _Indemnizacion
        End Get
        Set(ByVal value As Boolean)
            _Indemnizacion = value
        End Set
    End Property
    Public Property SalarioMensual() As Double
        Get
            Return _SalarioMensual
        End Get
        Set(ByVal value As Double)
            _SalarioMensual = value
        End Set
    End Property
    Public Property FormaPago() As String
        Get
            Return _FormaPago
        End Get
        Set(ByVal value As String)
            _FormaPago = value
        End Set
    End Property
    Public Property NoCuenta() As String
        Get
            Return _NoCuenta
        End Get
        Set(ByVal value As String)
            _NoCuenta = value
        End Set
    End Property
    Public Property NoCedula() As String
        Get
            Return _NoCedula
        End Get
        Set(ByVal value As String)
            _NoCedula = value
        End Set
    End Property
    Public Property NoINSS() As String
        Get
            Return _NoINSS
        End Get
        Set(ByVal value As String)
            _NoINSS = value
        End Set
    End Property
    Public Property EstadoCivil() As String
        Get
            Return _EstadoCivil
        End Get
        Set(ByVal value As String)
            _EstadoCivil = value
        End Set
    End Property
    Public Property FechaNacimiento() As Date
        Get
            Return _FechaNacimiento
        End Get
        Set(ByVal value As Date)
            _FechaNacimiento = value
        End Set
    End Property
    Public Property LugarNacimiento() As String
        Get
            Return _LugarNacimiento
        End Get
        Set(ByVal value As String)
            _LugarNacimiento = value
        End Set
    End Property
    Public Property Nacionalidad() As String
        Get
            Return _Nacionalidad
        End Get
        Set(ByVal value As String)
            _Nacionalidad = value
        End Set
    End Property
    Public Property Sexo() As String
        Get
            Return _Sexo
        End Get
        Set(ByVal value As String)
            _Sexo = value
        End Set
    End Property
    Public Property Direccion() As String
        Get
            Return _Direccion
        End Get
        Set(ByVal value As String)
            _Direccion = value
        End Set
    End Property

    Public Property TelefonoDomicilio() As String
        Get
            Return _TelefonoDomicilio
        End Get
        Set(ByVal value As String)
            _TelefonoDomicilio = value
        End Set
    End Property
    Public Property TelefonoCelular() As String
        Get
            Return _TelefonoCelular
        End Get
        Set(ByVal value As String)
            _TelefonoCelular = value
        End Set
    End Property
    Public Property TelefonoOficina() As String
        Get
            Return _TelefonoOficina
        End Get
        Set(ByVal value As String)
            _TelefonoOficina = value
        End Set
    End Property
    Public Property IdNA() As Integer
        Get
            Return _IdNA
        End Get
        Set(ByVal value As Integer)
            _IdNA = value
        End Set
    End Property
    Public Property Comentarios() As String
        Get
            Return _Comentarios
        End Get
        Set(ByVal value As String)
            _Comentarios = value
        End Set
    End Property
    Public Property Fotografia() As Byte()
        Get
            Return _Fotografia
        End Get
        Set(ByVal value As Byte())
            _Fotografia = value
        End Set
    End Property
    Public Property DiasVacaciones() As Double
        Get
            Return _DiasVacaciones
        End Get
        Set(ByVal value As Double)
            _DiasVacaciones = value
        End Set
    End Property
    Public Property DiasAguinaldo() As Double
        Get
            Return _DiasAguinaldo
        End Get
        Set(ByVal value As Double)
            _DiasAguinaldo = value
        End Set
    End Property
    Public Property SaldoAguinaldo() As Double
        Get
            Return _SaldoAguinaldo
        End Get
        Set(ByVal value As Double)
            _SaldoAguinaldo = value
        End Set
    End Property
    Public Property SaldoIndemnizacion() As Double
        Get
            Return _SaldoIndemnizacion
        End Get
        Set(ByVal value As Double)
            _SaldoIndemnizacion = value
        End Set
    End Property
    Public Property TipoSangre() As String
        Get
            Return _TipoSangre
        End Get
        Set(ByVal value As String)
            _TipoSangre = value
        End Set
    End Property
    Public Property Estatura() As String
        Get
            Return _Estatura
        End Get
        Set(ByVal value As String)
            _Estatura = value
        End Set
    End Property
    Public Property ColorPiel() As String
        Get
            Return _ColorPiel
        End Get
        Set(ByVal value As String)
            _ColorPiel = value
        End Set
    End Property
    Public Property ColorOjos() As String
        Get
            Return _ColorOjos
        End Get
        Set(ByVal value As String)
            _ColorOjos = value
        End Set
    End Property
    Public Property ColorPelo() As String
        Get
            Return _ColorPelo
        End Get
        Set(ByVal value As String)
            _ColorPelo = value
        End Set
    End Property
    Public Property CorreoElectronico() As String
        Get
            Return _CorreoElectronico
        End Get
        Set(ByVal value As String)
            _CorreoElectronico = value
        End Set
    End Property
    Public Property NoPasaporte() As String
        Get
            Return _NoPasaporte
        End Get
        Set(ByVal value As String)
            _NoPasaporte = value
        End Set
    End Property
    Public Property NoLicenciaConducir() As String
        Get
            Return _NoLicenciaConducir
        End Get
        Set(ByVal value As String)
            _NoLicenciaConducir = value
        End Set
    End Property
    Public Property HorasExtras() As Boolean
        Get
            Return _HorasExtras
        End Get
        Set(ByVal value As Boolean)
            _HorasExtras = value
        End Set
    End Property
    Public Property Alergias() As String
        Get
            Return _Alergias
        End Get
        Set(ByVal value As String)
            _Alergias = value
        End Set
    End Property
    Public Property Padecimientos() As String
        Get
            Return _Padecimientos
        End Get
        Set(ByVal value As String)
            _Padecimientos = value
        End Set
    End Property
    Public Property Foto() As Byte()
        Get
            Return _Foto
        End Get
        Set(ByVal value As Byte())
            _Foto = value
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

    Public Property SalarioDolares As Boolean
        Get
            Return _SalarioDolares
        End Get
        Set(value As Boolean)
            _SalarioDolares = value
        End Set
    End Property

    Public Property Vacaciones As Object
        Get
            Return _Vacaciones
        End Get
        Set(value As Object)
            _Vacaciones = value
        End Set
    End Property

    Public Property BonificacionC As Double
        Get
            Return _BonificacionC
        End Get
        Set(value As Double)
            _BonificacionC = value
        End Set
    End Property

    Public Property BonificacionD As Double
        Get
            Return _BonificacionD
        End Get
        Set(value As Double)
            _BonificacionD = value
        End Set
    End Property

    Public Property SalarioMensualD As Double
        Get
            Return _SalarioMensualD
        End Get
        Set(value As Double)
            _SalarioMensualD = value
        End Set
    End Property

    Public Property IdDepartamentoGeografico As Integer
        Get
            Return _IdDepartamentoGeografico
        End Get
        Set(ByVal value As Integer)
            _IdDepartamentoGeografico = value
        End Set
    End Property
    Public Property IdMunicipio As Integer
        Get
            Return _IdMunicipio
        End Get
        Set(ByVal value As Integer)
            _IdMunicipio = value
        End Set
    End Property

    Public Property CCPrestamos As String
        Get
            Return _CCPrestamos
        End Get
        Set(value As String)
            _CCPrestamos = value
        End Set
    End Property

    Public Property IdEA As Integer
        Get
            Return _IdEA
        End Get
        Set(value As Integer)
            _IdEA = value
        End Set
    End Property

    Public Property PorcentajeEA As Double
        Get
            Return _PorcentajeEA
        End Get
        Set(value As Double)
            _PorcentajeEA = value
        End Set
    End Property

    Public Property IdEJ As Integer
        Get
            Return _IdEJ
        End Get
        Set(value As Integer)
            _IdEJ = value
        End Set
    End Property

    Public Property PorcentajeEJ As Double
        Get
            Return _PorcentajeEJ
        End Get
        Set(value As Double)
            _PorcentajeEJ = value
        End Set
    End Property

    Public Property Banco As String
        Get
            Return _Banco
        End Get
        Set(value As String)
            _Banco = value
        End Set
    End Property

    Public Property IdNominaINSS As Integer
        Get
            Return _IdNominaINSS
        End Get
        Set(value As Integer)
            _IdNominaINSS = value
        End Set
    End Property

    Public Property TipoEmpleo As String
        Get
            Return _TipoEmpleo
        End Get
        Set(value As String)
            _TipoEmpleo = value
        End Set
    End Property
#End Region
End Class
