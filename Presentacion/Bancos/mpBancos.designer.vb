<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class mpBancos
    Inherits DevExpress.XtraBars.Ribbon.RibbonForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(mpBancos))
        Me.RibbonControl = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.bbiCBancos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiDocumentos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiElaborar = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAnular = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTipoDocBancarios = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiIngresosBancarios = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiEgresosBancarios = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTransfxCheque = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTransfBancaria = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAnticipoCkProveedores = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAnticipoTransfProveedores = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiConciliacionCordobas = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiReportesBanco = New DevExpress.XtraBars.BarButtonItem()
        Me.beiInfo = New DevExpress.XtraBars.BarEditItem()
        Me.riteInfo = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.bbiPagoProveedoresCkMultiple = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiPagoMultiplexTransferencia = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiConfiguraCK = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiListadoIngresos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiListadoEgresos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiListadoCheques = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiCambiarPassword = New DevExpress.XtraBars.BarButtonItem()
        Me.rgbiFormasBanco = New DevExpress.XtraBars.SkinRibbonGalleryBarItem()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpCheques = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.rpgCheques = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpOperaciones = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup2 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonPage2 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup3 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.XtraTabbedMdiManager1 = New DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(Me.components)
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riteInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RibbonControl
        '
        Me.RibbonControl.ApplicationButtonImageOptions.Image = CType(resources.GetObject("RibbonControl.ApplicationButtonImageOptions.Image"), System.Drawing.Image)
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.bbiCBancos, Me.bbiDocumentos, Me.bbiElaborar, Me.bbiAnular, Me.bbiTipoDocBancarios, Me.bbiIngresosBancarios, Me.bbiEgresosBancarios, Me.bbiTransfxCheque, Me.bbiTransfBancaria, Me.bbiAnticipoCkProveedores, Me.bbiAnticipoTransfProveedores, Me.bbiConciliacionCordobas, Me.bbiReportesBanco, Me.beiInfo, Me.bbiPagoProveedoresCkMultiple, Me.bbiPagoMultiplexTransferencia, Me.bbiConfiguraCK, Me.bbiListadoIngresos, Me.bbiListadoEgresos, Me.bbiListadoCheques, Me.bbiCambiarPassword, Me.rgbiFormasBanco})
        Me.RibbonControl.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl.MaxItemId = 35
        Me.RibbonControl.Name = "RibbonControl"
        Me.RibbonControl.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.RibbonPage1, Me.rpCheques, Me.rpOperaciones, Me.RibbonPage2})
        Me.RibbonControl.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.riteInfo})
        Me.RibbonControl.Size = New System.Drawing.Size(1372, 143)
        Me.RibbonControl.StatusBar = Me.RibbonStatusBar
        '
        'bbiCBancos
        '
        Me.bbiCBancos.Caption = "Catálogo de Bancos"
        Me.bbiCBancos.Enabled = False
        Me.bbiCBancos.Id = 1
        Me.bbiCBancos.ImageOptions.Image = CType(resources.GetObject("bbiCBancos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiCBancos.ImageOptions.LargeImage = CType(resources.GetObject("bbiCBancos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiCBancos.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiCBancos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiCBancos.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiCBancos.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiCBancos.LargeWidth = 120
        Me.bbiCBancos.MergeOrder = 1
        Me.bbiCBancos.Name = "bbiCBancos"
        '
        'bbiDocumentos
        '
        Me.bbiDocumentos.Caption = "Documentos"
        Me.bbiDocumentos.Enabled = False
        Me.bbiDocumentos.Id = 3
        Me.bbiDocumentos.ImageOptions.Image = CType(resources.GetObject("bbiDocumentos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiDocumentos.ImageOptions.LargeImage = CType(resources.GetObject("bbiDocumentos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiDocumentos.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiDocumentos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiDocumentos.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiDocumentos.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiDocumentos.LargeWidth = 100
        Me.bbiDocumentos.MergeOrder = 1
        Me.bbiDocumentos.Name = "bbiDocumentos"
        '
        'bbiElaborar
        '
        Me.bbiElaborar.Caption = "Elaborar Cheque"
        Me.bbiElaborar.Enabled = False
        Me.bbiElaborar.Id = 4
        Me.bbiElaborar.ImageOptions.Image = CType(resources.GetObject("bbiElaborar.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiElaborar.ImageOptions.LargeImage = CType(resources.GetObject("bbiElaborar.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiElaborar.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiElaborar.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiElaborar.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiElaborar.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiElaborar.LargeWidth = 120
        Me.bbiElaborar.MergeOrder = 1
        Me.bbiElaborar.Name = "bbiElaborar"
        '
        'bbiAnular
        '
        Me.bbiAnular.Caption = "Anular Documento"
        Me.bbiAnular.Enabled = False
        Me.bbiAnular.Id = 5
        Me.bbiAnular.ImageOptions.Image = CType(resources.GetObject("bbiAnular.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAnular.ImageOptions.LargeImage = CType(resources.GetObject("bbiAnular.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAnular.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiAnular.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiAnular.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiAnular.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiAnular.LargeWidth = 120
        Me.bbiAnular.Name = "bbiAnular"
        '
        'bbiTipoDocBancarios
        '
        Me.bbiTipoDocBancarios.Caption = "Clasificación de Documentos"
        Me.bbiTipoDocBancarios.Enabled = False
        Me.bbiTipoDocBancarios.Id = 10
        Me.bbiTipoDocBancarios.ImageOptions.Image = CType(resources.GetObject("bbiTipoDocBancarios.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiTipoDocBancarios.ImageOptions.LargeImage = CType(resources.GetObject("bbiTipoDocBancarios.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiTipoDocBancarios.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiTipoDocBancarios.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTipoDocBancarios.LargeWidth = 120
        Me.bbiTipoDocBancarios.Name = "bbiTipoDocBancarios"
        '
        'bbiIngresosBancarios
        '
        Me.bbiIngresosBancarios.Caption = "Ingresos Bancarios"
        Me.bbiIngresosBancarios.Enabled = False
        Me.bbiIngresosBancarios.Id = 11
        Me.bbiIngresosBancarios.ImageOptions.Image = CType(resources.GetObject("bbiIngresosBancarios.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiIngresosBancarios.ImageOptions.LargeImage = CType(resources.GetObject("bbiIngresosBancarios.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiIngresosBancarios.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiIngresosBancarios.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiIngresosBancarios.LargeWidth = 120
        Me.bbiIngresosBancarios.Name = "bbiIngresosBancarios"
        '
        'bbiEgresosBancarios
        '
        Me.bbiEgresosBancarios.Caption = "Egresos Bancarios"
        Me.bbiEgresosBancarios.Enabled = False
        Me.bbiEgresosBancarios.Id = 12
        Me.bbiEgresosBancarios.ImageOptions.Image = CType(resources.GetObject("bbiEgresosBancarios.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiEgresosBancarios.ImageOptions.LargeImage = CType(resources.GetObject("bbiEgresosBancarios.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiEgresosBancarios.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiEgresosBancarios.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiEgresosBancarios.LargeWidth = 120
        Me.bbiEgresosBancarios.Name = "bbiEgresosBancarios"
        '
        'bbiTransfxCheque
        '
        Me.bbiTransfxCheque.Caption = "Transferencia por Cheque"
        Me.bbiTransfxCheque.Enabled = False
        Me.bbiTransfxCheque.Id = 14
        Me.bbiTransfxCheque.ImageOptions.Image = CType(resources.GetObject("bbiTransfxCheque.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiTransfxCheque.ImageOptions.LargeImage = CType(resources.GetObject("bbiTransfxCheque.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiTransfxCheque.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiTransfxCheque.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTransfxCheque.LargeWidth = 120
        Me.bbiTransfxCheque.Name = "bbiTransfxCheque"
        Me.bbiTransfxCheque.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiTransfBancaria
        '
        Me.bbiTransfBancaria.Caption = "Traslados entre Cuentas"
        Me.bbiTransfBancaria.Enabled = False
        Me.bbiTransfBancaria.Id = 15
        Me.bbiTransfBancaria.ImageOptions.Image = CType(resources.GetObject("bbiTransfBancaria.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiTransfBancaria.ImageOptions.LargeImage = CType(resources.GetObject("bbiTransfBancaria.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiTransfBancaria.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiTransfBancaria.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTransfBancaria.LargeWidth = 120
        Me.bbiTransfBancaria.Name = "bbiTransfBancaria"
        '
        'bbiAnticipoCkProveedores
        '
        Me.bbiAnticipoCkProveedores.Caption = "Anticipo a Proveedores x Cheque"
        Me.bbiAnticipoCkProveedores.Enabled = False
        Me.bbiAnticipoCkProveedores.Id = 18
        Me.bbiAnticipoCkProveedores.ImageOptions.Image = CType(resources.GetObject("bbiAnticipoCkProveedores.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAnticipoCkProveedores.ImageOptions.LargeImage = CType(resources.GetObject("bbiAnticipoCkProveedores.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAnticipoCkProveedores.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiAnticipoCkProveedores.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiAnticipoCkProveedores.LargeWidth = 140
        Me.bbiAnticipoCkProveedores.Name = "bbiAnticipoCkProveedores"
        '
        'bbiAnticipoTransfProveedores
        '
        Me.bbiAnticipoTransfProveedores.Caption = "Anticipo a Proveedores x Transferencia"
        Me.bbiAnticipoTransfProveedores.Enabled = False
        Me.bbiAnticipoTransfProveedores.Id = 19
        Me.bbiAnticipoTransfProveedores.ImageOptions.Image = CType(resources.GetObject("bbiAnticipoTransfProveedores.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAnticipoTransfProveedores.ImageOptions.LargeImage = CType(resources.GetObject("bbiAnticipoTransfProveedores.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAnticipoTransfProveedores.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiAnticipoTransfProveedores.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiAnticipoTransfProveedores.LargeWidth = 140
        Me.bbiAnticipoTransfProveedores.Name = "bbiAnticipoTransfProveedores"
        '
        'bbiConciliacionCordobas
        '
        Me.bbiConciliacionCordobas.Caption = "Conciliación Bancaria"
        Me.bbiConciliacionCordobas.Enabled = False
        Me.bbiConciliacionCordobas.Id = 20
        Me.bbiConciliacionCordobas.ImageOptions.Image = CType(resources.GetObject("bbiConciliacionCordobas.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiConciliacionCordobas.ImageOptions.LargeImage = CType(resources.GetObject("bbiConciliacionCordobas.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiConciliacionCordobas.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiConciliacionCordobas.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiConciliacionCordobas.LargeWidth = 120
        Me.bbiConciliacionCordobas.Name = "bbiConciliacionCordobas"
        '
        'bbiReportesBanco
        '
        Me.bbiReportesBanco.Caption = "Reportes de Bancos"
        Me.bbiReportesBanco.Enabled = False
        Me.bbiReportesBanco.Id = 22
        Me.bbiReportesBanco.ImageOptions.Image = CType(resources.GetObject("bbiReportesBanco.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiReportesBanco.ImageOptions.LargeImage = CType(resources.GetObject("bbiReportesBanco.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiReportesBanco.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiReportesBanco.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiReportesBanco.LargeWidth = 100
        Me.bbiReportesBanco.Name = "bbiReportesBanco"
        '
        'beiInfo
        '
        Me.beiInfo.Edit = Me.riteInfo
        Me.beiInfo.EditWidth = 1200
        Me.beiInfo.Id = 23
        Me.beiInfo.Name = "beiInfo"
        '
        'riteInfo
        '
        Me.riteInfo.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.riteInfo.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.riteInfo.Appearance.Options.UseFont = True
        Me.riteInfo.Appearance.Options.UseForeColor = True
        Me.riteInfo.AutoHeight = False
        Me.riteInfo.Name = "riteInfo"
        '
        'bbiPagoProveedoresCkMultiple
        '
        Me.bbiPagoProveedoresCkMultiple.Caption = "Pagos Múltiples x Cheque"
        Me.bbiPagoProveedoresCkMultiple.Enabled = False
        Me.bbiPagoProveedoresCkMultiple.Id = 24
        Me.bbiPagoProveedoresCkMultiple.ImageOptions.Image = CType(resources.GetObject("bbiPagoProveedoresCkMultiple.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiPagoProveedoresCkMultiple.ImageOptions.LargeImage = CType(resources.GetObject("bbiPagoProveedoresCkMultiple.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiPagoProveedoresCkMultiple.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiPagoProveedoresCkMultiple.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiPagoProveedoresCkMultiple.LargeWidth = 120
        Me.bbiPagoProveedoresCkMultiple.Name = "bbiPagoProveedoresCkMultiple"
        '
        'bbiPagoMultiplexTransferencia
        '
        Me.bbiPagoMultiplexTransferencia.Caption = "Pago Múltiple x Transferencia"
        Me.bbiPagoMultiplexTransferencia.Enabled = False
        Me.bbiPagoMultiplexTransferencia.Id = 25
        Me.bbiPagoMultiplexTransferencia.ImageOptions.Image = CType(resources.GetObject("bbiPagoMultiplexTransferencia.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiPagoMultiplexTransferencia.ImageOptions.LargeImage = CType(resources.GetObject("bbiPagoMultiplexTransferencia.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiPagoMultiplexTransferencia.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiPagoMultiplexTransferencia.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiPagoMultiplexTransferencia.LargeWidth = 120
        Me.bbiPagoMultiplexTransferencia.Name = "bbiPagoMultiplexTransferencia"
        '
        'bbiConfiguraCK
        '
        Me.bbiConfiguraCK.Caption = "Configurar Cheques"
        Me.bbiConfiguraCK.Enabled = False
        Me.bbiConfiguraCK.Id = 26
        Me.bbiConfiguraCK.ImageOptions.SvgImage = CType(resources.GetObject("bbiConfiguraCK.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiConfiguraCK.LargeWidth = 120
        Me.bbiConfiguraCK.Name = "bbiConfiguraCK"
        '
        'bbiListadoIngresos
        '
        Me.bbiListadoIngresos.Caption = "Listado de Ingresos"
        Me.bbiListadoIngresos.Enabled = False
        Me.bbiListadoIngresos.Id = 27
        Me.bbiListadoIngresos.ImageOptions.Image = CType(resources.GetObject("bbiListadoIngresos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiListadoIngresos.ImageOptions.LargeImage = CType(resources.GetObject("bbiListadoIngresos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiListadoIngresos.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiListadoIngresos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiListadoIngresos.LargeWidth = 100
        Me.bbiListadoIngresos.Name = "bbiListadoIngresos"
        '
        'bbiListadoEgresos
        '
        Me.bbiListadoEgresos.Caption = "Listado de Egresos"
        Me.bbiListadoEgresos.Enabled = False
        Me.bbiListadoEgresos.Id = 28
        Me.bbiListadoEgresos.ImageOptions.Image = CType(resources.GetObject("bbiListadoEgresos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiListadoEgresos.ImageOptions.LargeImage = CType(resources.GetObject("bbiListadoEgresos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiListadoEgresos.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiListadoEgresos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiListadoEgresos.LargeWidth = 100
        Me.bbiListadoEgresos.Name = "bbiListadoEgresos"
        '
        'bbiListadoCheques
        '
        Me.bbiListadoCheques.Caption = "Listado de Cheques Emitidos"
        Me.bbiListadoCheques.Enabled = False
        Me.bbiListadoCheques.Id = 29
        Me.bbiListadoCheques.ImageOptions.Image = CType(resources.GetObject("bbiListadoCheques.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiListadoCheques.ImageOptions.LargeImage = CType(resources.GetObject("bbiListadoCheques.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiListadoCheques.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiListadoCheques.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiListadoCheques.LargeWidth = 120
        Me.bbiListadoCheques.Name = "bbiListadoCheques"
        '
        'bbiCambiarPassword
        '
        Me.bbiCambiarPassword.Caption = "Cambiar Contraseña"
        Me.bbiCambiarPassword.Id = 33
        Me.bbiCambiarPassword.ImageOptions.SvgImage = CType(resources.GetObject("bbiCambiarPassword.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiCambiarPassword.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.bbiCambiarPassword.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiCambiarPassword.ItemAppearance.Pressed.ForeColor = System.Drawing.Color.Maroon
        Me.bbiCambiarPassword.ItemAppearance.Pressed.Options.UseForeColor = True
        Me.bbiCambiarPassword.LargeWidth = 120
        Me.bbiCambiarPassword.Name = "bbiCambiarPassword"
        '
        'rgbiFormasBanco
        '
        Me.rgbiFormasBanco.Caption = "SkinRibbonGalleryBarItem1"
        Me.rgbiFormasBanco.Id = 34
        Me.rgbiFormasBanco.Name = "rgbiFormasBanco"
        '
        'RibbonPage1
        '
        Me.RibbonPage1.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup1})
        Me.RibbonPage1.Name = "RibbonPage1"
        Me.RibbonPage1.Text = "Catálogos"
        '
        'RibbonPageGroup1
        '
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiCBancos)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiTipoDocBancarios)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiConfiguraCK)
        Me.RibbonPageGroup1.Name = "RibbonPageGroup1"
        Me.RibbonPageGroup1.Text = "Bancos"
        '
        'rpCheques
        '
        Me.rpCheques.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.rpgCheques})
        Me.rpCheques.Name = "rpCheques"
        Me.rpCheques.Text = "Transacciones"
        '
        'rpgCheques
        '
        Me.rpgCheques.ItemLinks.Add(Me.bbiIngresosBancarios)
        Me.rpgCheques.ItemLinks.Add(Me.bbiElaborar)
        Me.rpgCheques.ItemLinks.Add(Me.bbiPagoProveedoresCkMultiple)
        Me.rpgCheques.ItemLinks.Add(Me.bbiEgresosBancarios)
        Me.rpgCheques.ItemLinks.Add(Me.bbiPagoMultiplexTransferencia)
        Me.rpgCheques.ItemLinks.Add(Me.bbiTransfBancaria)
        Me.rpgCheques.ItemLinks.Add(Me.bbiAnticipoTransfProveedores)
        Me.rpgCheques.ItemLinks.Add(Me.bbiAnticipoCkProveedores)
        Me.rpgCheques.ItemLinks.Add(Me.bbiAnular)
        Me.rpgCheques.ItemLinks.Add(Me.bbiConciliacionCordobas)
        Me.rpgCheques.Name = "rpgCheques"
        Me.rpgCheques.Text = "Operaciones con Cheques y Transferencias"
        '
        'rpOperaciones
        '
        Me.rpOperaciones.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup2})
        Me.rpOperaciones.Name = "rpOperaciones"
        Me.rpOperaciones.Text = "Reportes"
        '
        'RibbonPageGroup2
        '
        Me.RibbonPageGroup2.ItemLinks.Add(Me.bbiDocumentos)
        Me.RibbonPageGroup2.ItemLinks.Add(Me.bbiReportesBanco)
        Me.RibbonPageGroup2.ItemLinks.Add(Me.bbiListadoIngresos)
        Me.RibbonPageGroup2.ItemLinks.Add(Me.bbiListadoEgresos)
        Me.RibbonPageGroup2.ItemLinks.Add(Me.bbiListadoCheques)
        Me.RibbonPageGroup2.Name = "RibbonPageGroup2"
        Me.RibbonPageGroup2.Text = "Reportes"
        '
        'RibbonPage2
        '
        Me.RibbonPage2.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup3})
        Me.RibbonPage2.Name = "RibbonPage2"
        Me.RibbonPage2.Text = "Apariencia"
        '
        'RibbonPageGroup3
        '
        Me.RibbonPageGroup3.ItemLinks.Add(Me.rgbiFormasBanco)
        Me.RibbonPageGroup3.ItemLinks.Add(Me.bbiCambiarPassword)
        Me.RibbonPageGroup3.Name = "RibbonPageGroup3"
        Me.RibbonPageGroup3.Text = "Personalizar"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.ItemLinks.Add(Me.beiInfo)
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 475)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(1372, 31)
        '
        'XtraTabbedMdiManager1
        '
        Me.XtraTabbedMdiManager1.Appearance.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.XtraTabbedMdiManager1.Appearance.Options.UseBackColor = True
        Me.XtraTabbedMdiManager1.AppearancePage.Header.Image = CType(resources.GetObject("XtraTabbedMdiManager1.AppearancePage.Header.Image"), System.Drawing.Image)
        Me.XtraTabbedMdiManager1.AppearancePage.Header.Options.UseImage = True
        Me.XtraTabbedMdiManager1.MdiParent = Me
        '
        'mpBancos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1372, 506)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.Name = "mpBancos"
        Me.Ribbon = Me.RibbonControl
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "Ventana de Administración de Bancos"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riteInfo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RibbonControl As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents RibbonPage1 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup1 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonStatusBar As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents bbiCBancos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents rgbiFormas As DevExpress.XtraBars.RibbonGalleryBarItem
    Friend WithEvents XtraTabbedMdiManager1 As DevExpress.XtraTabbedMdi.XtraTabbedMdiManager
    Friend WithEvents bbiDocumentos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiElaborar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAnular As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RibbonPageGroup2 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents bbiTipoDocBancarios As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiIngresosBancarios As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiEgresosBancarios As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTransfxCheque As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTransfBancaria As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAnticipoCkProveedores As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAnticipoTransfProveedores As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiConciliacionCordobas As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rpCheques As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents rpgCheques As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents rpOperaciones As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents bbiReportesBanco As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents beiInfo As DevExpress.XtraBars.BarEditItem
    Friend WithEvents riteInfo As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents bbiPagoProveedoresCkMultiple As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiPagoMultiplexTransferencia As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiConfiguraCK As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiListadoIngresos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiListadoEgresos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiListadoCheques As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiCambiarPassword As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rgbiFormasBanco As DevExpress.XtraBars.SkinRibbonGalleryBarItem
    Friend WithEvents RibbonPage2 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup3 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
End Class
