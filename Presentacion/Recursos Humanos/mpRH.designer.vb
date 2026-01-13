<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class mpRH
    Inherits DevExpress.XtraBars.Ribbon.RibbonForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(mpRH))
        Me.rcMenuDH = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.rgbiFormas = New DevExpress.XtraBars.RibbonGalleryBarItem()
        Me.bbiTipoAusencias = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTipoAccidente = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiCargos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiHorarios = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiDepartamento = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiNivelAcademico = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiEstadoColaborador = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiEmpleado = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiNAxEmpleado = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiFamiliares = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiContratos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiOcupacion = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiCambiarPassRH = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiMovVacas = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiControldeVac = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiConstanciaCol = New DevExpress.XtraBars.BarButtonItem()
        Me.beiInfo = New DevExpress.XtraBars.BarEditItem()
        Me.RepositoryItemTextEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.bbiAPD = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAPI = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAPDev = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAPxEmpleado = New DevExpress.XtraBars.BarButtonItem()
        Me.bbDesAprobarAP = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiPrestamos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiIngresosGlobales = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiEmpleadosxDepartamento = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiImprimirColaboradorxSexo = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiImprimirColaboradorPorEdad = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiImprimirColaboradorPorRegion = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTiposPrestamo = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiColaboradorTraslado = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiDeduccionesMasivas = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiReportesColaborador = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTipoContrato = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiNoAccidentes = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiCancelarPrestamoManual = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiCargaMasivaVacaciones = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTipoAP = New DevExpress.XtraBars.BarButtonItem()
        Me.rpCatalogoRH = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.rpgCatalogoColaboradores = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpColaboradores = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.rpgExpedientes = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpAccionesPersonalRH = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.rpgAPRH = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpReportes = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.rpgReportes = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpApariencia = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.rpgPersonalizar = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.XtraTabbedMdiManager1 = New DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(Me.components)
        Me.BarButtonItem1 = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem2 = New DevExpress.XtraBars.BarButtonItem()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.bbiCambiarPass = New DevExpress.XtraBars.BarButtonItem()
        CType(Me.rcMenuDH, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'rcMenuDH
        '
        Me.rcMenuDH.ApplicationButtonImageOptions.Image = CType(resources.GetObject("rcMenuDH.ApplicationButtonImageOptions.Image"), System.Drawing.Image)
        Me.rcMenuDH.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.rcMenuDH.ExpandCollapseItem.Id = 0
        Me.rcMenuDH.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.rcMenuDH.ExpandCollapseItem, Me.rgbiFormas, Me.bbiTipoAusencias, Me.bbiTipoAccidente, Me.bbiCargos, Me.bbiHorarios, Me.bbiDepartamento, Me.bbiNivelAcademico, Me.bbiEstadoColaborador, Me.bbiEmpleado, Me.bbiNAxEmpleado, Me.bbiFamiliares, Me.bbiContratos, Me.bbiOcupacion, Me.bbiCambiarPassRH, Me.bbiMovVacas, Me.bbiControldeVac, Me.bbiConstanciaCol, Me.beiInfo, Me.bbiAPD, Me.bbiAPI, Me.bbiAPDev, Me.bbiAPxEmpleado, Me.bbDesAprobarAP, Me.bbiPrestamos, Me.bbiIngresosGlobales, Me.bbiEmpleadosxDepartamento, Me.bbiImprimirColaboradorxSexo, Me.bbiImprimirColaboradorPorEdad, Me.bbiImprimirColaboradorPorRegion, Me.bbiTiposPrestamo, Me.bbiColaboradorTraslado, Me.bbiDeduccionesMasivas, Me.bbiReportesColaborador, Me.bbiTipoContrato, Me.bbiNoAccidentes, Me.bbiCancelarPrestamoManual, Me.bbiCargaMasivaVacaciones, Me.bbiTipoAP})
        Me.rcMenuDH.Location = New System.Drawing.Point(0, 0)
        Me.rcMenuDH.MaxItemId = 75
        Me.rcMenuDH.Name = "rcMenuDH"
        Me.rcMenuDH.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.rpCatalogoRH, Me.rpColaboradores, Me.rpAccionesPersonalRH, Me.rpReportes, Me.rpApariencia})
        Me.rcMenuDH.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemTextEdit1})
        Me.rcMenuDH.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2007
        Me.rcMenuDH.Size = New System.Drawing.Size(1304, 143)
        Me.rcMenuDH.StatusBar = Me.RibbonStatusBar
        '
        'rgbiFormas
        '
        Me.rgbiFormas.Caption = "Formas"
        '
        '
        '
        Me.rgbiFormas.Gallery.ColumnCount = 12
        Me.rgbiFormas.Gallery.RowCount = 4
        Me.rgbiFormas.Id = 1
        Me.rgbiFormas.Name = "rgbiFormas"
        '
        'bbiTipoAusencias
        '
        Me.bbiTipoAusencias.Caption = "Tipos de Ausencia"
        Me.bbiTipoAusencias.Enabled = False
        Me.bbiTipoAusencias.Id = 11
        Me.bbiTipoAusencias.ImageOptions.Image = CType(resources.GetObject("bbiTipoAusencias.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiTipoAusencias.ImageOptions.LargeImage = CType(resources.GetObject("bbiTipoAusencias.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiTipoAusencias.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.bbiTipoAusencias.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiTipoAusencias.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiTipoAusencias.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiTipoAusencias.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTipoAusencias.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiTipoAusencias.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiTipoAusencias.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiTipoAusencias.LargeWidth = 100
        Me.bbiTipoAusencias.Name = "bbiTipoAusencias"
        '
        'bbiTipoAccidente
        '
        Me.bbiTipoAccidente.Caption = "Tipos de Accidentes"
        Me.bbiTipoAccidente.Enabled = False
        Me.bbiTipoAccidente.Id = 14
        Me.bbiTipoAccidente.ImageOptions.Image = CType(resources.GetObject("bbiTipoAccidente.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiTipoAccidente.ImageOptions.LargeImage = CType(resources.GetObject("bbiTipoAccidente.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiTipoAccidente.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Gray
        Me.bbiTipoAccidente.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiTipoAccidente.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiTipoAccidente.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiTipoAccidente.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTipoAccidente.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiTipoAccidente.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiTipoAccidente.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiTipoAccidente.LargeWidth = 100
        Me.bbiTipoAccidente.Name = "bbiTipoAccidente"
        '
        'bbiCargos
        '
        Me.bbiCargos.Caption = "Cargos"
        Me.bbiCargos.Enabled = False
        Me.bbiCargos.Id = 15
        Me.bbiCargos.ImageOptions.Image = CType(resources.GetObject("bbiCargos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiCargos.ImageOptions.LargeImage = CType(resources.GetObject("bbiCargos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiCargos.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Gray
        Me.bbiCargos.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiCargos.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiCargos.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiCargos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiCargos.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiCargos.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiCargos.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiCargos.LargeWidth = 100
        Me.bbiCargos.Name = "bbiCargos"
        '
        'bbiHorarios
        '
        Me.bbiHorarios.Caption = "Tipos de Horarios"
        Me.bbiHorarios.Enabled = False
        Me.bbiHorarios.Id = 16
        Me.bbiHorarios.ImageOptions.Image = CType(resources.GetObject("bbiHorarios.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiHorarios.ImageOptions.LargeImage = CType(resources.GetObject("bbiHorarios.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiHorarios.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Gray
        Me.bbiHorarios.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiHorarios.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiHorarios.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiHorarios.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiHorarios.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiHorarios.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiHorarios.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiHorarios.LargeWidth = 100
        Me.bbiHorarios.Name = "bbiHorarios"
        Me.bbiHorarios.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiDepartamento
        '
        Me.bbiDepartamento.Caption = "Departamentos"
        Me.bbiDepartamento.Enabled = False
        Me.bbiDepartamento.Id = 17
        Me.bbiDepartamento.ImageOptions.Image = CType(resources.GetObject("bbiDepartamento.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiDepartamento.ImageOptions.LargeImage = CType(resources.GetObject("bbiDepartamento.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiDepartamento.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Gray
        Me.bbiDepartamento.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiDepartamento.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiDepartamento.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiDepartamento.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiDepartamento.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiDepartamento.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiDepartamento.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiDepartamento.LargeWidth = 100
        Me.bbiDepartamento.Name = "bbiDepartamento"
        '
        'bbiNivelAcademico
        '
        Me.bbiNivelAcademico.Caption = "Nivel Academico"
        Me.bbiNivelAcademico.Enabled = False
        Me.bbiNivelAcademico.Id = 19
        Me.bbiNivelAcademico.ImageOptions.Image = CType(resources.GetObject("bbiNivelAcademico.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiNivelAcademico.ImageOptions.LargeImage = CType(resources.GetObject("bbiNivelAcademico.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiNivelAcademico.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Gray
        Me.bbiNivelAcademico.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiNivelAcademico.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiNivelAcademico.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiNivelAcademico.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiNivelAcademico.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiNivelAcademico.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiNivelAcademico.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiNivelAcademico.LargeWidth = 100
        Me.bbiNivelAcademico.Name = "bbiNivelAcademico"
        '
        'bbiEstadoColaborador
        '
        Me.bbiEstadoColaborador.Caption = "Estado del Colaborador"
        Me.bbiEstadoColaborador.Enabled = False
        Me.bbiEstadoColaborador.Id = 20
        Me.bbiEstadoColaborador.ImageOptions.Image = CType(resources.GetObject("bbiEstadoColaborador.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiEstadoColaborador.ImageOptions.LargeImage = CType(resources.GetObject("bbiEstadoColaborador.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiEstadoColaborador.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Gray
        Me.bbiEstadoColaborador.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiEstadoColaborador.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiEstadoColaborador.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiEstadoColaborador.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiEstadoColaborador.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiEstadoColaborador.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiEstadoColaborador.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiEstadoColaborador.LargeWidth = 100
        Me.bbiEstadoColaborador.Name = "bbiEstadoColaborador"
        '
        'bbiEmpleado
        '
        Me.bbiEmpleado.Caption = "Generales del Colaborador"
        Me.bbiEmpleado.Enabled = False
        Me.bbiEmpleado.Id = 26
        Me.bbiEmpleado.ImageOptions.Image = CType(resources.GetObject("bbiEmpleado.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiEmpleado.ImageOptions.LargeImage = CType(resources.GetObject("bbiEmpleado.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiEmpleado.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Gray
        Me.bbiEmpleado.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiEmpleado.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiEmpleado.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiEmpleado.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiEmpleado.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiEmpleado.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiEmpleado.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiEmpleado.LargeWidth = 100
        Me.bbiEmpleado.Name = "bbiEmpleado"
        '
        'bbiNAxEmpleado
        '
        Me.bbiNAxEmpleado.Caption = "Estudios Realizados"
        Me.bbiNAxEmpleado.Enabled = False
        Me.bbiNAxEmpleado.Id = 27
        Me.bbiNAxEmpleado.ImageOptions.Image = CType(resources.GetObject("bbiNAxEmpleado.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiNAxEmpleado.ImageOptions.LargeImage = CType(resources.GetObject("bbiNAxEmpleado.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiNAxEmpleado.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Gray
        Me.bbiNAxEmpleado.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiNAxEmpleado.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiNAxEmpleado.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiNAxEmpleado.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiNAxEmpleado.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiNAxEmpleado.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiNAxEmpleado.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiNAxEmpleado.LargeWidth = 100
        Me.bbiNAxEmpleado.Name = "bbiNAxEmpleado"
        '
        'bbiFamiliares
        '
        Me.bbiFamiliares.Caption = "Familiares"
        Me.bbiFamiliares.Enabled = False
        Me.bbiFamiliares.Id = 28
        Me.bbiFamiliares.ImageOptions.Image = CType(resources.GetObject("bbiFamiliares.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiFamiliares.ImageOptions.LargeImage = CType(resources.GetObject("bbiFamiliares.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiFamiliares.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Gray
        Me.bbiFamiliares.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiFamiliares.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiFamiliares.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiFamiliares.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiFamiliares.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiFamiliares.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiFamiliares.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiFamiliares.LargeWidth = 100
        Me.bbiFamiliares.Name = "bbiFamiliares"
        '
        'bbiContratos
        '
        Me.bbiContratos.Caption = "Contratos Celebrados"
        Me.bbiContratos.Enabled = False
        Me.bbiContratos.Id = 29
        Me.bbiContratos.ImageOptions.Image = CType(resources.GetObject("bbiContratos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiContratos.ImageOptions.LargeImage = CType(resources.GetObject("bbiContratos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiContratos.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.Gray
        Me.bbiContratos.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.bbiContratos.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiContratos.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiContratos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiContratos.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiContratos.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiContratos.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiContratos.LargeWidth = 100
        Me.bbiContratos.Name = "bbiContratos"
        '
        'bbiOcupacion
        '
        Me.bbiOcupacion.Caption = "Ocupación"
        Me.bbiOcupacion.Enabled = False
        Me.bbiOcupacion.Id = 40
        Me.bbiOcupacion.ImageOptions.Image = CType(resources.GetObject("bbiOcupacion.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiOcupacion.ImageOptions.LargeImage = CType(resources.GetObject("bbiOcupacion.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiOcupacion.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiOcupacion.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiOcupacion.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiOcupacion.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiOcupacion.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiOcupacion.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiOcupacion.LargeWidth = 100
        Me.bbiOcupacion.Name = "bbiOcupacion"
        '
        'bbiCambiarPassRH
        '
        Me.bbiCambiarPassRH.Caption = "Cambiar Contraseña"
        Me.bbiCambiarPassRH.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiCambiarPassRH.Id = 49
        Me.bbiCambiarPassRH.ImageOptions.SvgImage = CType(resources.GetObject("bbiCambiarPassRH.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiCambiarPassRH.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiCambiarPassRH.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Maroon
        Me.bbiCambiarPassRH.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiCambiarPassRH.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiCambiarPassRH.ItemAppearance.Pressed.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiCambiarPassRH.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.bbiCambiarPassRH.ItemAppearance.Pressed.Options.UseFont = True
        Me.bbiCambiarPassRH.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiCambiarPassRH.LargeWidth = 120
        Me.bbiCambiarPassRH.Name = "bbiCambiarPassRH"
        '
        'bbiMovVacas
        '
        Me.bbiMovVacas.Caption = "Movimiento de Vacaciones"
        Me.bbiMovVacas.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiMovVacas.Enabled = False
        Me.bbiMovVacas.Id = 52
        Me.bbiMovVacas.ImageOptions.Image = CType(resources.GetObject("bbiMovVacas.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiMovVacas.ImageOptions.LargeImage = CType(resources.GetObject("bbiMovVacas.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiMovVacas.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiMovVacas.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiMovVacas.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiMovVacas.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiMovVacas.LargeWidth = 100
        Me.bbiMovVacas.Name = "bbiMovVacas"
        '
        'bbiControldeVac
        '
        Me.bbiControldeVac.Caption = "Control de Vacaciones"
        Me.bbiControldeVac.Id = 53
        Me.bbiControldeVac.ImageOptions.Image = CType(resources.GetObject("bbiControldeVac.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiControldeVac.ImageOptions.LargeImage = CType(resources.GetObject("bbiControldeVac.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiControldeVac.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.bbiControldeVac.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiControldeVac.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiControldeVac.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiControldeVac.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiControldeVac.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiControldeVac.LargeWidth = 120
        Me.bbiControldeVac.Name = "bbiControldeVac"
        '
        'bbiConstanciaCol
        '
        Me.bbiConstanciaCol.Caption = "Constancia de Colaborador"
        Me.bbiConstanciaCol.Enabled = False
        Me.bbiConstanciaCol.Id = 54
        Me.bbiConstanciaCol.ImageOptions.Image = CType(resources.GetObject("bbiConstanciaCol.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiConstanciaCol.ImageOptions.LargeImage = CType(resources.GetObject("bbiConstanciaCol.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiConstanciaCol.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiConstanciaCol.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiConstanciaCol.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiConstanciaCol.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiConstanciaCol.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiConstanciaCol.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiConstanciaCol.LargeWidth = 120
        Me.bbiConstanciaCol.Name = "bbiConstanciaCol"
        Me.bbiConstanciaCol.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'beiInfo
        '
        Me.beiInfo.Edit = Me.RepositoryItemTextEdit1
        Me.beiInfo.EditWidth = 900
        Me.beiInfo.Id = 55
        Me.beiInfo.Name = "beiInfo"
        '
        'RepositoryItemTextEdit1
        '
        Me.RepositoryItemTextEdit1.AutoHeight = False
        Me.RepositoryItemTextEdit1.Name = "RepositoryItemTextEdit1"
        '
        'bbiAPD
        '
        Me.bbiAPD.Caption = "Acciones de Personal x Documentos"
        Me.bbiAPD.Enabled = False
        Me.bbiAPD.Id = 57
        Me.bbiAPD.ImageOptions.Image = CType(resources.GetObject("bbiAPD.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAPD.ImageOptions.LargeImage = CType(resources.GetObject("bbiAPD.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAPD.LargeWidth = 140
        Me.bbiAPD.Name = "bbiAPD"
        '
        'bbiAPI
        '
        Me.bbiAPI.Caption = "Acciones de Personal x Ingresos"
        Me.bbiAPI.Enabled = False
        Me.bbiAPI.Id = 58
        Me.bbiAPI.ImageOptions.Image = CType(resources.GetObject("bbiAPI.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAPI.ImageOptions.LargeImage = CType(resources.GetObject("bbiAPI.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAPI.LargeWidth = 140
        Me.bbiAPI.Name = "bbiAPI"
        '
        'bbiAPDev
        '
        Me.bbiAPDev.Caption = "Acciones de Personal x Deducciones"
        Me.bbiAPDev.Enabled = False
        Me.bbiAPDev.Id = 59
        Me.bbiAPDev.ImageOptions.Image = CType(resources.GetObject("bbiAPDev.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAPDev.ImageOptions.LargeImage = CType(resources.GetObject("bbiAPDev.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAPDev.LargeWidth = 140
        Me.bbiAPDev.Name = "bbiAPDev"
        '
        'bbiAPxEmpleado
        '
        Me.bbiAPxEmpleado.Caption = "Aprobar Acciones de Personal"
        Me.bbiAPxEmpleado.Enabled = False
        Me.bbiAPxEmpleado.Id = 60
        Me.bbiAPxEmpleado.ImageOptions.Image = CType(resources.GetObject("bbiAPxEmpleado.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAPxEmpleado.ImageOptions.LargeImage = CType(resources.GetObject("bbiAPxEmpleado.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAPxEmpleado.LargeWidth = 140
        Me.bbiAPxEmpleado.Name = "bbiAPxEmpleado"
        '
        'bbDesAprobarAP
        '
        Me.bbDesAprobarAP.Caption = "Desaprobar Acciones de Personal"
        Me.bbDesAprobarAP.Enabled = False
        Me.bbDesAprobarAP.Id = 61
        Me.bbDesAprobarAP.ImageOptions.Image = CType(resources.GetObject("bbDesAprobarAP.ImageOptions.Image"), System.Drawing.Image)
        Me.bbDesAprobarAP.ImageOptions.LargeImage = CType(resources.GetObject("bbDesAprobarAP.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbDesAprobarAP.LargeWidth = 140
        Me.bbDesAprobarAP.Name = "bbDesAprobarAP"
        '
        'bbiPrestamos
        '
        Me.bbiPrestamos.Caption = "Préstamos Personales"
        Me.bbiPrestamos.Enabled = False
        Me.bbiPrestamos.Id = 62
        Me.bbiPrestamos.ImageOptions.Image = CType(resources.GetObject("bbiPrestamos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiPrestamos.ImageOptions.LargeImage = CType(resources.GetObject("bbiPrestamos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiPrestamos.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiPrestamos.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiPrestamos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiPrestamos.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiPrestamos.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiPrestamos.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiPrestamos.LargeWidth = 100
        Me.bbiPrestamos.Name = "bbiPrestamos"
        '
        'bbiIngresosGlobales
        '
        Me.bbiIngresosGlobales.Caption = "Generar Ingresos Globales"
        Me.bbiIngresosGlobales.Enabled = False
        Me.bbiIngresosGlobales.Id = 63
        'Me.bbiIngresosGlobales.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.botask_16x162
        'Me.bbiIngresosGlobales.ImageOptions.LargeImage = Global.SCONTA.My.Resources.Resources.botask_32x325
        Me.bbiIngresosGlobales.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiIngresosGlobales.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiIngresosGlobales.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiIngresosGlobales.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiIngresosGlobales.LargeWidth = 140
        Me.bbiIngresosGlobales.Name = "bbiIngresosGlobales"
        '
        'bbiEmpleadosxDepartamento
        '
        Me.bbiEmpleadosxDepartamento.Caption = "Colaboradores por Departamento"
        Me.bbiEmpleadosxDepartamento.Enabled = False
        Me.bbiEmpleadosxDepartamento.Id = 64
        Me.bbiEmpleadosxDepartamento.ImageOptions.Image = CType(resources.GetObject("bbiEmpleadosxDepartamento.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiEmpleadosxDepartamento.ImageOptions.LargeImage = CType(resources.GetObject("bbiEmpleadosxDepartamento.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiEmpleadosxDepartamento.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiEmpleadosxDepartamento.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiEmpleadosxDepartamento.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiEmpleadosxDepartamento.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiEmpleadosxDepartamento.LargeWidth = 120
        Me.bbiEmpleadosxDepartamento.Name = "bbiEmpleadosxDepartamento"
        '
        'bbiImprimirColaboradorxSexo
        '
        Me.bbiImprimirColaboradorxSexo.Caption = "Colaboradores por sexo"
        Me.bbiImprimirColaboradorxSexo.Enabled = False
        Me.bbiImprimirColaboradorxSexo.Id = 65
        Me.bbiImprimirColaboradorxSexo.ImageOptions.Image = CType(resources.GetObject("bbiImprimirColaboradorxSexo.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiImprimirColaboradorxSexo.ImageOptions.LargeImage = CType(resources.GetObject("bbiImprimirColaboradorxSexo.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiImprimirColaboradorxSexo.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiImprimirColaboradorxSexo.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiImprimirColaboradorxSexo.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiImprimirColaboradorxSexo.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiImprimirColaboradorxSexo.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiImprimirColaboradorxSexo.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiImprimirColaboradorxSexo.LargeWidth = 120
        Me.bbiImprimirColaboradorxSexo.Name = "bbiImprimirColaboradorxSexo"
        '
        'bbiImprimirColaboradorPorEdad
        '
        Me.bbiImprimirColaboradorPorEdad.Caption = "Colaborador por edad"
        Me.bbiImprimirColaboradorPorEdad.Enabled = False
        Me.bbiImprimirColaboradorPorEdad.Id = 66
        Me.bbiImprimirColaboradorPorEdad.ImageOptions.Image = CType(resources.GetObject("bbiImprimirColaboradorPorEdad.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiImprimirColaboradorPorEdad.ImageOptions.LargeImage = CType(resources.GetObject("bbiImprimirColaboradorPorEdad.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiImprimirColaboradorPorEdad.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiImprimirColaboradorPorEdad.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiImprimirColaboradorPorEdad.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiImprimirColaboradorPorEdad.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiImprimirColaboradorPorEdad.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiImprimirColaboradorPorEdad.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiImprimirColaboradorPorEdad.LargeWidth = 120
        Me.bbiImprimirColaboradorPorEdad.Name = "bbiImprimirColaboradorPorEdad"
        '
        'bbiImprimirColaboradorPorRegion
        '
        Me.bbiImprimirColaboradorPorRegion.Caption = "Colaborador por Región Geográfica"
        Me.bbiImprimirColaboradorPorRegion.Enabled = False
        Me.bbiImprimirColaboradorPorRegion.Id = 67
        Me.bbiImprimirColaboradorPorRegion.ImageOptions.Image = CType(resources.GetObject("bbiImprimirColaboradorPorRegion.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiImprimirColaboradorPorRegion.ImageOptions.LargeImage = CType(resources.GetObject("bbiImprimirColaboradorPorRegion.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiImprimirColaboradorPorRegion.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiImprimirColaboradorPorRegion.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiImprimirColaboradorPorRegion.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiImprimirColaboradorPorRegion.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiImprimirColaboradorPorRegion.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiImprimirColaboradorPorRegion.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiImprimirColaboradorPorRegion.LargeWidth = 120
        Me.bbiImprimirColaboradorPorRegion.Name = "bbiImprimirColaboradorPorRegion"
        '
        'bbiTiposPrestamo
        '
        Me.bbiTiposPrestamo.Caption = "Clasificación de Préstamos"
        Me.bbiTiposPrestamo.Enabled = False
        Me.bbiTiposPrestamo.Id = 68
        'Me.bbiTiposPrestamo.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.topbottomrules_16x16
        'Me.bbiTiposPrestamo.ImageOptions.LargeImage = Global.SCONTA.My.Resources.Resources.topbottomrules_32x32
        Me.bbiTiposPrestamo.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiTiposPrestamo.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiTiposPrestamo.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTiposPrestamo.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiTiposPrestamo.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiTiposPrestamo.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiTiposPrestamo.LargeWidth = 100
        Me.bbiTiposPrestamo.Name = "bbiTiposPrestamo"
        '
        'bbiColaboradorTraslado
        '
        Me.bbiColaboradorTraslado.Caption = "Traslados de Colaborador"
        Me.bbiColaboradorTraslado.Enabled = False
        Me.bbiColaboradorTraslado.Id = 69
        'Me.bbiColaboradorTraslado.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.bochangehistory_16x16
        'Me.bbiColaboradorTraslado.ImageOptions.LargeImage = Global.SCONTA.My.Resources.Resources.bochangehistory_32x32
        Me.bbiColaboradorTraslado.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiColaboradorTraslado.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiColaboradorTraslado.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiColaboradorTraslado.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiColaboradorTraslado.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiColaboradorTraslado.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiColaboradorTraslado.LargeWidth = 100
        Me.bbiColaboradorTraslado.Name = "bbiColaboradorTraslado"
        Me.bbiColaboradorTraslado.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiDeduccionesMasivas
        '
        Me.bbiDeduccionesMasivas.Caption = "Generar Deducciones Globales"
        Me.bbiDeduccionesMasivas.Enabled = False
        Me.bbiDeduccionesMasivas.Id = 70
        Me.bbiDeduccionesMasivas.ImageOptions.Image = CType(resources.GetObject("bbiDeduccionesMasivas.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiDeduccionesMasivas.ImageOptions.LargeImage = CType(resources.GetObject("bbiDeduccionesMasivas.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiDeduccionesMasivas.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiDeduccionesMasivas.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiDeduccionesMasivas.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiDeduccionesMasivas.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiDeduccionesMasivas.LargeWidth = 140
        Me.bbiDeduccionesMasivas.Name = "bbiDeduccionesMasivas"
        '
        'bbiReportesColaborador
        '
        Me.bbiReportesColaborador.Caption = "Reportes de Colaboradores"
        Me.bbiReportesColaborador.Enabled = False
        Me.bbiReportesColaborador.Id = 69
        Me.bbiReportesColaborador.ImageOptions.Image = CType(resources.GetObject("bbiReportesColaborador.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiReportesColaborador.ImageOptions.LargeImage = CType(resources.GetObject("bbiReportesColaborador.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiReportesColaborador.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.bbiReportesColaborador.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiReportesColaborador.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiReportesColaborador.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiReportesColaborador.LargeWidth = 120
        Me.bbiReportesColaborador.Name = "bbiReportesColaborador"
        '
        'bbiTipoContrato
        '
        Me.bbiTipoContrato.Caption = "Tipos de Contrato"
        Me.bbiTipoContrato.Enabled = False
        Me.bbiTipoContrato.Id = 70
        Me.bbiTipoContrato.ImageOptions.Image = CType(resources.GetObject("bbiTipoContrato.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiTipoContrato.ImageOptions.LargeImage = CType(resources.GetObject("bbiTipoContrato.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiTipoContrato.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiTipoContrato.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiTipoContrato.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTipoContrato.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiTipoContrato.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiTipoContrato.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiTipoContrato.LargeWidth = 100
        Me.bbiTipoContrato.Name = "bbiTipoContrato"
        '
        'bbiNoAccidentes
        '
        Me.bbiNoAccidentes.Caption = "Hoja de NO ACCIDENTES"
        Me.bbiNoAccidentes.Enabled = False
        Me.bbiNoAccidentes.Id = 71
        Me.bbiNoAccidentes.ImageOptions.Image = CType(resources.GetObject("bbiNoAccidentes.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiNoAccidentes.ImageOptions.LargeImage = CType(resources.GetObject("bbiNoAccidentes.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiNoAccidentes.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiNoAccidentes.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiNoAccidentes.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiNoAccidentes.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiNoAccidentes.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiNoAccidentes.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiNoAccidentes.LargeWidth = 120
        Me.bbiNoAccidentes.Name = "bbiNoAccidentes"
        '
        'bbiCancelarPrestamoManual
        '
        Me.bbiCancelarPrestamoManual.Caption = "Cancelación Manual de Préstamo"
        Me.bbiCancelarPrestamoManual.Enabled = False
        Me.bbiCancelarPrestamoManual.Id = 72
        Me.bbiCancelarPrestamoManual.ImageOptions.Image = CType(resources.GetObject("bbiCancelarPrestamoManual.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiCancelarPrestamoManual.ImageOptions.LargeImage = CType(resources.GetObject("bbiCancelarPrestamoManual.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiCancelarPrestamoManual.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiCancelarPrestamoManual.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiCancelarPrestamoManual.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiCancelarPrestamoManual.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiCancelarPrestamoManual.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiCancelarPrestamoManual.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiCancelarPrestamoManual.LargeWidth = 120
        Me.bbiCancelarPrestamoManual.Name = "bbiCancelarPrestamoManual"
        '
        'bbiCargaMasivaVacaciones
        '
        Me.bbiCargaMasivaVacaciones.Caption = "Carga Masiva Vacaciones"
        Me.bbiCargaMasivaVacaciones.Enabled = False
        Me.bbiCargaMasivaVacaciones.Id = 73
        Me.bbiCargaMasivaVacaciones.ImageOptions.Image = CType(resources.GetObject("bbiCargaMasivaVacaciones.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiCargaMasivaVacaciones.ImageOptions.LargeImage = CType(resources.GetObject("bbiCargaMasivaVacaciones.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiCargaMasivaVacaciones.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiCargaMasivaVacaciones.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bbiCargaMasivaVacaciones.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiCargaMasivaVacaciones.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiCargaMasivaVacaciones.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.bbiCargaMasivaVacaciones.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiCargaMasivaVacaciones.LargeWidth = 100
        Me.bbiCargaMasivaVacaciones.Name = "bbiCargaMasivaVacaciones"
        '
        'bbiTipoAP
        '
        Me.bbiTipoAP.Caption = "Tipos de Acciones de Personal"
        Me.bbiTipoAP.Enabled = False
        Me.bbiTipoAP.Id = 74
        Me.bbiTipoAP.ImageOptions.Image = CType(resources.GetObject("bbiTipoAP.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiTipoAP.ImageOptions.LargeImage = CType(resources.GetObject("bbiTipoAP.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiTipoAP.LargeWidth = 120
        Me.bbiTipoAP.Name = "bbiTipoAP"
        '
        'rpCatalogoRH
        '
        Me.rpCatalogoRH.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.rpgCatalogoColaboradores})
        Me.rpCatalogoRH.Name = "rpCatalogoRH"
        Me.rpCatalogoRH.Text = "Catálogos"
        '
        'rpgCatalogoColaboradores
        '
        Me.rpgCatalogoColaboradores.ItemLinks.Add(Me.bbiCargos)
        Me.rpgCatalogoColaboradores.ItemLinks.Add(Me.bbiNivelAcademico)
        Me.rpgCatalogoColaboradores.ItemLinks.Add(Me.bbiTipoContrato)
        Me.rpgCatalogoColaboradores.ItemLinks.Add(Me.bbiEstadoColaborador)
        Me.rpgCatalogoColaboradores.ItemLinks.Add(Me.bbiOcupacion)
        Me.rpgCatalogoColaboradores.ItemLinks.Add(Me.bbiDepartamento)
        Me.rpgCatalogoColaboradores.ItemLinks.Add(Me.bbiHorarios)
        Me.rpgCatalogoColaboradores.ItemLinks.Add(Me.bbiTipoAusencias)
        Me.rpgCatalogoColaboradores.ItemLinks.Add(Me.bbiTipoAccidente)
        Me.rpgCatalogoColaboradores.ItemLinks.Add(Me.bbiTiposPrestamo)
        Me.rpgCatalogoColaboradores.Name = "rpgCatalogoColaboradores"
        Me.rpgCatalogoColaboradores.Text = "Información"
        '
        'rpColaboradores
        '
        Me.rpColaboradores.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.rpgExpedientes})
        Me.rpColaboradores.Name = "rpColaboradores"
        Me.rpColaboradores.Text = "Colaboradores"
        '
        'rpgExpedientes
        '
        Me.rpgExpedientes.ItemLinks.Add(Me.bbiEmpleado)
        Me.rpgExpedientes.ItemLinks.Add(Me.bbiCargaMasivaVacaciones)
        Me.rpgExpedientes.ItemLinks.Add(Me.bbiNAxEmpleado)
        Me.rpgExpedientes.ItemLinks.Add(Me.bbiFamiliares)
        Me.rpgExpedientes.ItemLinks.Add(Me.bbiContratos)
        Me.rpgExpedientes.ItemLinks.Add(Me.bbiMovVacas)
        Me.rpgExpedientes.ItemLinks.Add(Me.bbiPrestamos)
        Me.rpgExpedientes.ItemLinks.Add(Me.bbiCancelarPrestamoManual)
        Me.rpgExpedientes.ItemLinks.Add(Me.bbiColaboradorTraslado)
        Me.rpgExpedientes.Name = "rpgExpedientes"
        Me.rpgExpedientes.Text = "Expediente sobre Colaboradores"
        '
        'rpAccionesPersonalRH
        '
        Me.rpAccionesPersonalRH.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.rpgAPRH})
        Me.rpAccionesPersonalRH.Name = "rpAccionesPersonalRH"
        Me.rpAccionesPersonalRH.Text = "Administración de Acciones de Personal"
        '
        'rpgAPRH
        '
        Me.rpgAPRH.ItemLinks.Add(Me.bbiTipoAP)
        Me.rpgAPRH.ItemLinks.Add(Me.bbiAPD)
        Me.rpgAPRH.ItemLinks.Add(Me.bbiAPI)
        Me.rpgAPRH.ItemLinks.Add(Me.bbiAPDev)
        Me.rpgAPRH.ItemLinks.Add(Me.bbiAPxEmpleado)
        Me.rpgAPRH.ItemLinks.Add(Me.bbDesAprobarAP)
        Me.rpgAPRH.ItemLinks.Add(Me.bbiIngresosGlobales)
        Me.rpgAPRH.ItemLinks.Add(Me.bbiDeduccionesMasivas)
        Me.rpgAPRH.Name = "rpgAPRH"
        Me.rpgAPRH.Text = "Administración de Acciones de Personal"
        '
        'rpReportes
        '
        Me.rpReportes.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.rpgReportes})
        Me.rpReportes.Name = "rpReportes"
        Me.rpReportes.Text = "Reportes"
        '
        'rpgReportes
        '
        Me.rpgReportes.ItemLinks.Add(Me.bbiControldeVac)
        Me.rpgReportes.ItemLinks.Add(Me.bbiConstanciaCol)
        Me.rpgReportes.ItemLinks.Add(Me.bbiEmpleadosxDepartamento)
        Me.rpgReportes.ItemLinks.Add(Me.bbiImprimirColaboradorxSexo)
        Me.rpgReportes.ItemLinks.Add(Me.bbiImprimirColaboradorPorEdad)
        Me.rpgReportes.ItemLinks.Add(Me.bbiImprimirColaboradorPorRegion)
        Me.rpgReportes.ItemLinks.Add(Me.bbiReportesColaborador)
        Me.rpgReportes.ItemLinks.Add(Me.bbiNoAccidentes)
        Me.rpgReportes.Name = "rpgReportes"
        Me.rpgReportes.Text = "Opciones"
        '
        'rpApariencia
        '
        Me.rpApariencia.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.rpgPersonalizar})
        Me.rpApariencia.Name = "rpApariencia"
        Me.rpApariencia.Text = "Apariencia"
        '
        'rpgPersonalizar
        '
        Me.rpgPersonalizar.ItemLinks.Add(Me.rgbiFormas)
        Me.rpgPersonalizar.ItemLinks.Add(Me.bbiCambiarPassRH)
        Me.rpgPersonalizar.Name = "rpgPersonalizar"
        Me.rpgPersonalizar.Text = "Personalizar"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.ItemLinks.Add(Me.beiInfo)
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 521)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.rcMenuDH
        Me.RibbonStatusBar.Size = New System.Drawing.Size(1304, 31)
        '
        'XtraTabbedMdiManager1
        '
        Me.XtraTabbedMdiManager1.Appearance.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.XtraTabbedMdiManager1.Appearance.Options.UseBackColor = True
        Me.XtraTabbedMdiManager1.HeaderButtons = CType((DevExpress.XtraTab.TabButtons.Close Or DevExpress.XtraTab.TabButtons.[Default]), DevExpress.XtraTab.TabButtons)
        Me.XtraTabbedMdiManager1.MdiParent = Me
        Me.XtraTabbedMdiManager1.PageImagePosition = DevExpress.XtraTab.TabPageImagePosition.Center
        '
        'BarButtonItem1
        '
        Me.BarButtonItem1.Caption = "Tipos de Acciones de Personal"
        Me.BarButtonItem1.Id = 9
        Me.BarButtonItem1.ImageOptions.LargeImage = CType(resources.GetObject("BarButtonItem1.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.BarButtonItem1.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.BarButtonItem1.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.BarButtonItem1.ItemAppearance.Normal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.BarButtonItem1.ItemAppearance.Normal.Options.UseForeColor = True
        Me.BarButtonItem1.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.BarButtonItem1.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.BarButtonItem1.Name = "BarButtonItem1"
        Me.BarButtonItem1.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'BarButtonItem2
        '
        Me.BarButtonItem2.Caption = "Tipos de Acciones de Personal"
        Me.BarButtonItem2.Id = 9
        Me.BarButtonItem2.ImageOptions.LargeImage = CType(resources.GetObject("BarButtonItem2.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.BarButtonItem2.ItemAppearance.Disabled.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.BarButtonItem2.ItemAppearance.Disabled.Options.UseForeColor = True
        Me.BarButtonItem2.ItemAppearance.Normal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.BarButtonItem2.ItemAppearance.Normal.Options.UseForeColor = True
        Me.BarButtonItem2.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.BarButtonItem2.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.BarButtonItem2.Name = "BarButtonItem2"
        Me.BarButtonItem2.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiCambiarPass
        '
        Me.bbiCambiarPass.Caption = "Cambiar Contraseña"
        Me.bbiCambiarPass.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiCambiarPass.Id = 27
        Me.bbiCambiarPass.ImageOptions.LargeImage = CType(resources.GetObject("bbiCambiarPass.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiCambiarPass.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiCambiarPass.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Maroon
        Me.bbiCambiarPass.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiCambiarPass.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bbiCambiarPass.ItemAppearance.Pressed.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiCambiarPass.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.bbiCambiarPass.ItemAppearance.Pressed.Options.UseFont = True
        Me.bbiCambiarPass.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiCambiarPass.Name = "bbiCambiarPass"
        '
        'mpRH
        '
        Me.Appearance.BackColor = System.Drawing.Color.Navy
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1304, 552)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.rcMenuDH)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.Name = "mpRH"
        Me.Ribbon = Me.rcMenuDH
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "      "
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.rcMenuDH, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents rcMenuDH As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents RibbonStatusBar As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents rpApariencia As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents rpgPersonalizar As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents rgbiFormas As DevExpress.XtraBars.RibbonGalleryBarItem
    Friend WithEvents XtraTabbedMdiManager1 As DevExpress.XtraTabbedMdi.XtraTabbedMdiManager
    Friend WithEvents bbiTipoAusencias As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem1 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem2 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTipoAccidente As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiCargos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiHorarios As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiDepartamento As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiNivelAcademico As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiEstadoColaborador As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiEmpleado As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiNAxEmpleado As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiFamiliares As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiContratos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiOcupacion As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents bbiCambiarPassRH As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiCambiarPass As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rpReportes As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents rpgReportes As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents bbiMovVacas As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rpColaboradores As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents rpgExpedientes As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents rpgCatalogoColaboradores As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents bbiControldeVac As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiConstanciaCol As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents beiInfo As DevExpress.XtraBars.BarEditItem
    Friend WithEvents RepositoryItemTextEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents rpCatalogoRH As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents rpAccionesPersonalRH As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents bbiAPD As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAPI As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAPDev As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rpgAPRH As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents bbiAPxEmpleado As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbDesAprobarAP As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiPrestamos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiIngresosGlobales As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiEmpleadosxDepartamento As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiImprimirColaboradorxSexo As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiImprimirColaboradorPorEdad As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiImprimirColaboradorPorRegion As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTiposPrestamo As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiColaboradorTraslado As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiDeduccionesMasivas As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiReportesColaborador As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTipoContrato As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiNoAccidentes As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiCancelarPrestamoManual As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiCargaMasivaVacaciones As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTipoAP As DevExpress.XtraBars.BarButtonItem
End Class
