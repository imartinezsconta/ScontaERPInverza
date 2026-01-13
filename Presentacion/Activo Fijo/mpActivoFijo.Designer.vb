<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class mpActivoFijo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(mpActivoFijo))
        Me.RibbonControl = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.bbiBajassAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAsignarAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiBajaAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAsignacionesDetalleAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiDepreciarAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTrasladosAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiReporteLibrosAF = New DevExpress.XtraBars.BarButtonItem()
        Me.rgbiFormas = New DevExpress.XtraBars.RibbonGalleryBarItem()
        Me.bbiFichaGeneralAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiDetalleAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiActivoFijo = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiClasificacionAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiDepartamentosAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiCargosAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiColaboradoresAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTipoDocumentoAF = New DevExpress.XtraBars.BarButtonItem()
        Me.BarEditItem1 = New DevExpress.XtraBars.BarEditItem()
        Me.RepositoryItemTextEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.beiInfo = New DevExpress.XtraBars.BarEditItem()
        Me.ritbeiInfo = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.bbiCargaMasivaAF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiCambiarPassword = New DevExpress.XtraBars.BarButtonItem()
        Me.SkinDropDownButtonItem1 = New DevExpress.XtraBars.SkinDropDownButtonItem()
        Me.rgbiFormasAF = New DevExpress.XtraBars.SkinRibbonGalleryBarItem()
        Me.bbiDistxCC = New DevExpress.XtraBars.BarButtonItem()
        Me.rbCatalogos = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup2 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpMenu = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpReportes = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.rpOpciones = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup3 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.XtraTabbedMdiManager1 = New DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(Me.components)
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.bei = New DevExpress.XtraBars.BarEditItem()
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritbeiInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RibbonControl
        '
        Me.RibbonControl.ApplicationButtonImageOptions.Image = CType(resources.GetObject("RibbonControl.ApplicationButtonImageOptions.Image"), System.Drawing.Image)
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.bbiBajassAF, Me.bbiAsignarAF, Me.bbiBajaAF, Me.bbiAsignacionesDetalleAF, Me.bbiDepreciarAF, Me.bbiTrasladosAF, Me.bbiReporteLibrosAF, Me.rgbiFormas, Me.bbiFichaGeneralAF, Me.bbiDetalleAF, Me.bbiActivoFijo, Me.bbiClasificacionAF, Me.bbiDepartamentosAF, Me.bbiCargosAF, Me.bbiColaboradoresAF, Me.bbiTipoDocumentoAF, Me.BarEditItem1, Me.beiInfo, Me.bbiCargaMasivaAF, Me.bbiCambiarPassword, Me.SkinDropDownButtonItem1, Me.rgbiFormasAF, Me.bbiDistxCC})
        Me.RibbonControl.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl.MaxItemId = 27
        Me.RibbonControl.Name = "RibbonControl"
        Me.RibbonControl.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.rbCatalogos, Me.rpMenu, Me.rpReportes, Me.RibbonPage1})
        Me.RibbonControl.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemTextEdit2, Me.ritbeiInfo})
        Me.RibbonControl.Size = New System.Drawing.Size(1235, 158)
        Me.RibbonControl.StatusBar = Me.RibbonStatusBar
        '
        'bbiBajassAF
        '
        Me.bbiBajassAF.Caption = "Bajas de Activos Fijos"
        Me.bbiBajassAF.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiBajassAF.Enabled = False
        Me.bbiBajassAF.Id = 1
        Me.bbiBajassAF.ImageOptions.Image = CType(resources.GetObject("bbiBajassAF.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiBajassAF.ImageOptions.LargeImage = CType(resources.GetObject("bbiBajassAF.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiBajassAF.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiBajassAF.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiBajassAF.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiBajassAF.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiBajassAF.LargeWidth = 120
        Me.bbiBajassAF.Name = "bbiBajassAF"
        '
        'bbiAsignarAF
        '
        Me.bbiAsignarAF.Caption = "Asignar Activos Fijos"
        Me.bbiAsignarAF.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiAsignarAF.Enabled = False
        Me.bbiAsignarAF.Id = 2
        Me.bbiAsignarAF.ImageOptions.Image = CType(resources.GetObject("bbiAsignarAF.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAsignarAF.ImageOptions.LargeImage = CType(resources.GetObject("bbiAsignarAF.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAsignarAF.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiAsignarAF.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiAsignarAF.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiAsignarAF.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiAsignarAF.LargeWidth = 120
        Me.bbiAsignarAF.Name = "bbiAsignarAF"
        '
        'bbiBajaAF
        '
        Me.bbiBajaAF.Caption = "Actas de Baja"
        Me.bbiBajaAF.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiBajaAF.Enabled = False
        Me.bbiBajaAF.Id = 3
        Me.bbiBajaAF.ImageOptions.Image = CType(resources.GetObject("bbiBajaAF.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiBajaAF.ImageOptions.LargeImage = CType(resources.GetObject("bbiBajaAF.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiBajaAF.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiBajaAF.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiBajaAF.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiBajaAF.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiBajaAF.LargeWidth = 120
        Me.bbiBajaAF.Name = "bbiBajaAF"
        Me.bbiBajaAF.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiAsignacionesDetalleAF
        '
        Me.bbiAsignacionesDetalleAF.Caption = "Detalle de Asignaciones"
        Me.bbiAsignacionesDetalleAF.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiAsignacionesDetalleAF.Enabled = False
        Me.bbiAsignacionesDetalleAF.Id = 4
        Me.bbiAsignacionesDetalleAF.ImageOptions.Image = CType(resources.GetObject("bbiAsignacionesDetalleAF.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAsignacionesDetalleAF.ImageOptions.LargeImage = CType(resources.GetObject("bbiAsignacionesDetalleAF.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAsignacionesDetalleAF.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiAsignacionesDetalleAF.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiAsignacionesDetalleAF.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiAsignacionesDetalleAF.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiAsignacionesDetalleAF.LargeWidth = 120
        Me.bbiAsignacionesDetalleAF.Name = "bbiAsignacionesDetalleAF"
        '
        'bbiDepreciarAF
        '
        Me.bbiDepreciarAF.Caption = "Depreciación"
        Me.bbiDepreciarAF.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiDepreciarAF.Enabled = False
        Me.bbiDepreciarAF.Id = 5
        Me.bbiDepreciarAF.ImageOptions.Image = CType(resources.GetObject("bbiDepreciarAF.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiDepreciarAF.ImageOptions.LargeImage = CType(resources.GetObject("bbiDepreciarAF.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiDepreciarAF.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiDepreciarAF.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiDepreciarAF.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiDepreciarAF.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiDepreciarAF.LargeWidth = 120
        Me.bbiDepreciarAF.Name = "bbiDepreciarAF"
        '
        'bbiTrasladosAF
        '
        Me.bbiTrasladosAF.Caption = "Traslados de Activos Fijos"
        Me.bbiTrasladosAF.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiTrasladosAF.Enabled = False
        Me.bbiTrasladosAF.Id = 6
        Me.bbiTrasladosAF.ImageOptions.Image = CType(resources.GetObject("bbiTrasladosAF.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiTrasladosAF.ImageOptions.LargeImage = CType(resources.GetObject("bbiTrasladosAF.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiTrasladosAF.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiTrasladosAF.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTrasladosAF.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiTrasladosAF.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiTrasladosAF.LargeWidth = 120
        Me.bbiTrasladosAF.Name = "bbiTrasladosAF"
        '
        'bbiReporteLibrosAF
        '
        Me.bbiReporteLibrosAF.Caption = "Reporte de Libros de Activos Fijos"
        Me.bbiReporteLibrosAF.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiReporteLibrosAF.Enabled = False
        Me.bbiReporteLibrosAF.Id = 7
        Me.bbiReporteLibrosAF.ImageOptions.Image = CType(resources.GetObject("bbiReporteLibrosAF.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiReporteLibrosAF.ImageOptions.LargeImage = CType(resources.GetObject("bbiReporteLibrosAF.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiReporteLibrosAF.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiReporteLibrosAF.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiReporteLibrosAF.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiReporteLibrosAF.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiReporteLibrosAF.LargeWidth = 120
        Me.bbiReporteLibrosAF.Name = "bbiReporteLibrosAF"
        '
        'rgbiFormas
        '
        Me.rgbiFormas.Caption = "Formas"
        Me.rgbiFormas.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.rgbiFormas.Id = 8
        Me.rgbiFormas.Name = "rgbiFormas"
        '
        'bbiFichaGeneralAF
        '
        Me.bbiFichaGeneralAF.Caption = "Ficha General de Activo Fijo"
        Me.bbiFichaGeneralAF.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiFichaGeneralAF.Enabled = False
        Me.bbiFichaGeneralAF.Id = 9
        Me.bbiFichaGeneralAF.ImageOptions.Image = CType(resources.GetObject("bbiFichaGeneralAF.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiFichaGeneralAF.ImageOptions.LargeImage = CType(resources.GetObject("bbiFichaGeneralAF.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiFichaGeneralAF.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiFichaGeneralAF.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiFichaGeneralAF.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiFichaGeneralAF.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiFichaGeneralAF.LargeWidth = 120
        Me.bbiFichaGeneralAF.Name = "bbiFichaGeneralAF"
        '
        'bbiDetalleAF
        '
        Me.bbiDetalleAF.Caption = "Detalle de Compra de Activos Fijos"
        Me.bbiDetalleAF.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiDetalleAF.Enabled = False
        Me.bbiDetalleAF.Id = 10
        Me.bbiDetalleAF.ImageOptions.Image = CType(resources.GetObject("bbiDetalleAF.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiDetalleAF.ImageOptions.LargeImage = CType(resources.GetObject("bbiDetalleAF.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiDetalleAF.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiDetalleAF.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiDetalleAF.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiDetalleAF.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiDetalleAF.LargeWidth = 120
        Me.bbiDetalleAF.Name = "bbiDetalleAF"
        '
        'bbiActivoFijo
        '
        Me.bbiActivoFijo.Caption = "Compras de Activo Fijo"
        Me.bbiActivoFijo.Enabled = False
        Me.bbiActivoFijo.Id = 12
        Me.bbiActivoFijo.ImageOptions.Image = CType(resources.GetObject("bbiActivoFijo.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiActivoFijo.ImageOptions.LargeImage = CType(resources.GetObject("bbiActivoFijo.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiActivoFijo.LargeWidth = 100
        Me.bbiActivoFijo.Name = "bbiActivoFijo"
        '
        'bbiClasificacionAF
        '
        Me.bbiClasificacionAF.Caption = "Clasificación de Activo Fijo"
        Me.bbiClasificacionAF.Enabled = False
        Me.bbiClasificacionAF.Id = 13
        Me.bbiClasificacionAF.ImageOptions.SvgImage = CType(resources.GetObject("bbiClasificacionAF.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiClasificacionAF.LargeWidth = 100
        Me.bbiClasificacionAF.Name = "bbiClasificacionAF"
        '
        'bbiDepartamentosAF
        '
        Me.bbiDepartamentosAF.Caption = "Departamentos"
        Me.bbiDepartamentosAF.Enabled = False
        Me.bbiDepartamentosAF.Id = 14
        Me.bbiDepartamentosAF.ImageOptions.SvgImage = CType(resources.GetObject("bbiDepartamentosAF.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiDepartamentosAF.LargeWidth = 100
        Me.bbiDepartamentosAF.Name = "bbiDepartamentosAF"
        '
        'bbiCargosAF
        '
        Me.bbiCargosAF.Caption = "Cargos"
        Me.bbiCargosAF.Enabled = False
        Me.bbiCargosAF.Id = 15
        Me.bbiCargosAF.ImageOptions.SvgImage = CType(resources.GetObject("bbiCargosAF.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiCargosAF.LargeWidth = 100
        Me.bbiCargosAF.Name = "bbiCargosAF"
        '
        'bbiColaboradoresAF
        '
        Me.bbiColaboradoresAF.Caption = "Colaboradores"
        Me.bbiColaboradoresAF.Enabled = False
        Me.bbiColaboradoresAF.Id = 16
        Me.bbiColaboradoresAF.ImageOptions.SvgImage = CType(resources.GetObject("bbiColaboradoresAF.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiColaboradoresAF.LargeWidth = 100
        Me.bbiColaboradoresAF.Name = "bbiColaboradoresAF"
        '
        'bbiTipoDocumentoAF
        '
        Me.bbiTipoDocumentoAF.Caption = "Tipo de Documento"
        Me.bbiTipoDocumentoAF.Enabled = False
        Me.bbiTipoDocumentoAF.Id = 17
        Me.bbiTipoDocumentoAF.ImageOptions.SvgImage = CType(resources.GetObject("bbiTipoDocumentoAF.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiTipoDocumentoAF.LargeWidth = 100
        Me.bbiTipoDocumentoAF.Name = "bbiTipoDocumentoAF"
        Me.bbiTipoDocumentoAF.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'BarEditItem1
        '
        Me.BarEditItem1.Caption = "BarEditItem1"
        Me.BarEditItem1.Edit = Me.RepositoryItemTextEdit2
        Me.BarEditItem1.Id = 20
        Me.BarEditItem1.Name = "BarEditItem1"
        '
        'RepositoryItemTextEdit2
        '
        Me.RepositoryItemTextEdit2.AutoHeight = False
        Me.RepositoryItemTextEdit2.Name = "RepositoryItemTextEdit2"
        '
        'beiInfo
        '
        Me.beiInfo.Edit = Me.ritbeiInfo
        Me.beiInfo.EditWidth = 900
        Me.beiInfo.Id = 21
        Me.beiInfo.Name = "beiInfo"
        '
        'ritbeiInfo
        '
        Me.ritbeiInfo.AutoHeight = False
        Me.ritbeiInfo.Name = "ritbeiInfo"
        '
        'bbiCargaMasivaAF
        '
        Me.bbiCargaMasivaAF.Caption = "Carga Masiva de Activo Fijo"
        Me.bbiCargaMasivaAF.Enabled = False
        Me.bbiCargaMasivaAF.Id = 22
        Me.bbiCargaMasivaAF.ImageOptions.Image = CType(resources.GetObject("bbiCargaMasivaAF.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiCargaMasivaAF.ImageOptions.LargeImage = CType(resources.GetObject("bbiCargaMasivaAF.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiCargaMasivaAF.LargeWidth = 120
        Me.bbiCargaMasivaAF.Name = "bbiCargaMasivaAF"
        '
        'bbiCambiarPassword
        '
        Me.bbiCambiarPassword.Caption = "Cambiar Contraseña"
        Me.bbiCambiarPassword.Id = 23
        Me.bbiCambiarPassword.ImageOptions.SvgImage = CType(resources.GetObject("bbiCambiarPassword.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiCambiarPassword.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiCambiarPassword.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiCambiarPassword.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiCambiarPassword.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiCambiarPassword.LargeWidth = 120
        Me.bbiCambiarPassword.Name = "bbiCambiarPassword"
        '
        'SkinDropDownButtonItem1
        '
        Me.SkinDropDownButtonItem1.Id = 24
        Me.SkinDropDownButtonItem1.Name = "SkinDropDownButtonItem1"
        '
        'rgbiFormasAF
        '
        Me.rgbiFormasAF.Caption = "SkinRibbonGalleryBarItem1"
        Me.rgbiFormasAF.Id = 25
        Me.rgbiFormasAF.Name = "rgbiFormasAF"
        '
        'bbiDistxCC
        '
        Me.bbiDistxCC.Caption = "Distribución por Centros de Costos"
        Me.bbiDistxCC.Enabled = False
        Me.bbiDistxCC.Id = 26
        Me.bbiDistxCC.ImageOptions.Image = CType(resources.GetObject("bbiDistxCC.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiDistxCC.ImageOptions.LargeImage = CType(resources.GetObject("bbiDistxCC.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiDistxCC.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiDistxCC.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiDistxCC.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiDistxCC.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiDistxCC.LargeWidth = 120
        Me.bbiDistxCC.Name = "bbiDistxCC"
        '
        'rbCatalogos
        '
        Me.rbCatalogos.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup2})
        Me.rbCatalogos.Name = "rbCatalogos"
        Me.rbCatalogos.Text = "Catálogos"
        '
        'RibbonPageGroup2
        '
        Me.RibbonPageGroup2.ItemLinks.Add(Me.bbiClasificacionAF)
        Me.RibbonPageGroup2.ItemLinks.Add(Me.bbiDepartamentosAF)
        Me.RibbonPageGroup2.ItemLinks.Add(Me.bbiCargosAF)
        Me.RibbonPageGroup2.ItemLinks.Add(Me.bbiColaboradoresAF)
        Me.RibbonPageGroup2.ItemLinks.Add(Me.bbiTipoDocumentoAF)
        Me.RibbonPageGroup2.Name = "RibbonPageGroup2"
        Me.RibbonPageGroup2.Text = "Opciones"
        '
        'rpMenu
        '
        Me.rpMenu.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup1})
        Me.rpMenu.Name = "rpMenu"
        Me.rpMenu.Text = "Procesos"
        '
        'RibbonPageGroup1
        '
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiActivoFijo)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiCargaMasivaAF)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiDistxCC)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiAsignarAF)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiTrasladosAF)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiBajassAF)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiDepreciarAF)
        Me.RibbonPageGroup1.Name = "RibbonPageGroup1"
        Me.RibbonPageGroup1.Text = "Opciones"
        '
        'rpReportes
        '
        Me.rpReportes.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.rpOpciones})
        Me.rpReportes.Name = "rpReportes"
        Me.rpReportes.Text = "Reportes"
        '
        'rpOpciones
        '
        Me.rpOpciones.ItemLinks.Add(Me.bbiFichaGeneralAF)
        Me.rpOpciones.ItemLinks.Add(Me.bbiAsignacionesDetalleAF)
        Me.rpOpciones.ItemLinks.Add(Me.bbiBajaAF)
        Me.rpOpciones.ItemLinks.Add(Me.bbiReporteLibrosAF)
        Me.rpOpciones.ItemLinks.Add(Me.bbiDetalleAF)
        Me.rpOpciones.Name = "rpOpciones"
        Me.rpOpciones.Text = "Opciones"
        '
        'RibbonPage1
        '
        Me.RibbonPage1.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup3})
        Me.RibbonPage1.Name = "RibbonPage1"
        Me.RibbonPage1.Text = "Apariencia"
        '
        'RibbonPageGroup3
        '
        Me.RibbonPageGroup3.ItemLinks.Add(Me.rgbiFormasAF)
        Me.RibbonPageGroup3.ItemLinks.Add(Me.bbiCambiarPassword)
        Me.RibbonPageGroup3.Name = "RibbonPageGroup3"
        Me.RibbonPageGroup3.Text = "Personalizar"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.ItemLinks.Add(Me.beiInfo)
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 425)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(1235, 24)
        '
        'XtraTabbedMdiManager1
        '
        Me.XtraTabbedMdiManager1.Appearance.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.XtraTabbedMdiManager1.Appearance.Options.UseBackColor = True
        Me.XtraTabbedMdiManager1.AppearancePage.Header.Image = CType(resources.GetObject("XtraTabbedMdiManager1.AppearancePage.Header.Image"), System.Drawing.Image)
        Me.XtraTabbedMdiManager1.AppearancePage.Header.Options.UseImage = True
        Me.XtraTabbedMdiManager1.MdiParent = Me
        Me.XtraTabbedMdiManager1.PageImagePosition = DevExpress.XtraTab.TabPageImagePosition.Center
        '
        'bei
        '
        Me.bei.Edit = Nothing
        Me.bei.EditWidth = 900
        Me.bei.Id = 44
        Me.bei.ItemAppearance.Normal.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!)
        Me.bei.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Navy
        Me.bei.ItemAppearance.Normal.Options.UseFont = True
        Me.bei.ItemAppearance.Normal.Options.UseForeColor = True
        Me.bei.Name = "bei"
        '
        'mpActivoFijo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1235, 449)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.IconOptions.Icon = CType(resources.GetObject("mpActivoFijo.IconOptions.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.Name = "mpActivoFijo"
        Me.Ribbon = Me.RibbonControl
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.StatusBar = Me.RibbonStatusBar
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritbeiInfo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RibbonControl As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents rpMenu As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup1 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonStatusBar As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents bbiBajassAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAsignarAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiBajaAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAsignacionesDetalleAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiDepreciarAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTrasladosAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiReporteLibrosAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rgbiFormas As DevExpress.XtraBars.RibbonGalleryBarItem
    Friend WithEvents XtraTabbedMdiManager1 As DevExpress.XtraTabbedMdi.XtraTabbedMdiManager
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents bbiFichaGeneralAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiDetalleAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rbCatalogos As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup2 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents bbiActivoFijo As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiClasificacionAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiDepartamentosAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiCargosAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiColaboradoresAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTipoDocumentoAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rpReportes As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents rpOpciones As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents bei As DevExpress.XtraBars.BarEditItem
    Friend WithEvents BarEditItem1 As DevExpress.XtraBars.BarEditItem
    Friend WithEvents RepositoryItemTextEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents beiInfo As DevExpress.XtraBars.BarEditItem
    Friend WithEvents ritbeiInfo As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents bbiCargaMasivaAF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiCambiarPassword As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents SkinDropDownButtonItem1 As DevExpress.XtraBars.SkinDropDownButtonItem
    Friend WithEvents rgbiFormasAF As DevExpress.XtraBars.SkinRibbonGalleryBarItem
    Friend WithEvents RibbonPage1 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup3 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents bbiDistxCC As DevExpress.XtraBars.BarButtonItem
End Class
