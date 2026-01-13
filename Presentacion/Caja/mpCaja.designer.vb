<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class mpCaja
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(mpCaja))
        Me.RibbonControl = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.bbiRecibos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiRealizarPagos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiCerrarCaja = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiArqueoCaja = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAperturaCaja = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiFinalizarVenta = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiFormasPago = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTipoEgreso = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiPuntoVenta = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAperturaCajaUSD = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiROCC = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiROCD = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiRetencionesIndep = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiRetencionesIndepD = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiListadoROC = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiListadoRet = New DevExpress.XtraBars.BarButtonItem()
        Me.beiInfo = New DevExpress.XtraBars.BarEditItem()
        Me.riteInfo = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.bbiConfigurarROC = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTipoPagoROC = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiROCLocal = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiSalidaCaja = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiEgresosPago = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiROCCM = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAplicarROCCM = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiDesaplicarROCCM = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiCajasxUsuarios = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAnularROC = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiSalidaEfectivoCaja = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiEstadoCuentaCliente = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiListadoRocRetenciones = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiListadoRetenciones = New DevExpress.XtraBars.BarButtonItem()
        Me.bbilistadoderecibos = New DevExpress.XtraBars.BarButtonItem()
        Me.rpCatalogos = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.rpgCatalogos = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpTransacciones = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpReportesCaja = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.rpgReportesCG = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.XtraTabbedMdiManager1 = New DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(Me.components)
        Me.BarButtonItem1 = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPage3 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riteInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RibbonControl
        '
        Me.RibbonControl.ApplicationButtonImageOptions.Image = CType(resources.GetObject("RibbonControl.ApplicationButtonImageOptions.Image"), System.Drawing.Image)
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.bbiRecibos, Me.bbiRealizarPagos, Me.bbiCerrarCaja, Me.bbiArqueoCaja, Me.bbiAperturaCaja, Me.bbiFinalizarVenta, Me.bbiFormasPago, Me.bbiTipoEgreso, Me.bbiPuntoVenta, Me.bbiAperturaCajaUSD, Me.bbiROCC, Me.bbiROCD, Me.bbiRetencionesIndep, Me.bbiRetencionesIndepD, Me.bbiListadoROC, Me.bbiListadoRet, Me.beiInfo, Me.bbiConfigurarROC, Me.bbiTipoPagoROC, Me.bbiROCLocal, Me.bbiSalidaCaja, Me.bbiEgresosPago, Me.bbiROCCM, Me.bbiAplicarROCCM, Me.bbiDesaplicarROCCM, Me.bbiCajasxUsuarios, Me.bbiAnularROC, Me.bbiSalidaEfectivoCaja, Me.bbiEstadoCuentaCliente, Me.bbiListadoRocRetenciones, Me.bbiListadoRetenciones, Me.bbilistadoderecibos})
        Me.RibbonControl.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl.MaxItemId = 44
        Me.RibbonControl.Name = "RibbonControl"
        Me.RibbonControl.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.rpCatalogos, Me.rpTransacciones, Me.rpReportesCaja})
        Me.RibbonControl.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.riteInfo})
        Me.RibbonControl.Size = New System.Drawing.Size(1175, 158)
        Me.RibbonControl.StatusBar = Me.RibbonStatusBar
        '
        'bbiRecibos
        '
        Me.bbiRecibos.Caption = "Ingresos"
        Me.bbiRecibos.Enabled = False
        Me.bbiRecibos.Id = 1
        Me.bbiRecibos.ImageOptions.Image = CType(resources.GetObject("bbiRecibos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiRecibos.ImageOptions.LargeImage = CType(resources.GetObject("bbiRecibos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiRecibos.ItemAppearance.Normal.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiRecibos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiRecibos.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiRecibos.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiRecibos.LargeWidth = 130
        Me.bbiRecibos.MergeOrder = 1
        Me.bbiRecibos.Name = "bbiRecibos"
        Me.bbiRecibos.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiRealizarPagos
        '
        Me.bbiRealizarPagos.Caption = "Realizar Pagos"
        Me.bbiRealizarPagos.Enabled = False
        Me.bbiRealizarPagos.Id = 3
        Me.bbiRealizarPagos.ImageOptions.Image = CType(resources.GetObject("bbiRealizarPagos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiRealizarPagos.ImageOptions.LargeImage = CType(resources.GetObject("bbiRealizarPagos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiRealizarPagos.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiRealizarPagos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiRealizarPagos.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiRealizarPagos.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiRealizarPagos.LargeWidth = 130
        Me.bbiRealizarPagos.MergeOrder = 1
        Me.bbiRealizarPagos.Name = "bbiRealizarPagos"
        Me.bbiRealizarPagos.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiCerrarCaja
        '
        Me.bbiCerrarCaja.Caption = "Abrir Caja"
        Me.bbiCerrarCaja.Enabled = False
        Me.bbiCerrarCaja.Id = 4
        Me.bbiCerrarCaja.ImageOptions.Image = CType(resources.GetObject("bbiCerrarCaja.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiCerrarCaja.ImageOptions.LargeImage = CType(resources.GetObject("bbiCerrarCaja.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiCerrarCaja.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiCerrarCaja.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiCerrarCaja.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiCerrarCaja.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiCerrarCaja.LargeWidth = 100
        Me.bbiCerrarCaja.MergeOrder = 1
        Me.bbiCerrarCaja.Name = "bbiCerrarCaja"
        Me.bbiCerrarCaja.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiArqueoCaja
        '
        Me.bbiArqueoCaja.Caption = "Arqueo de Caja"
        Me.bbiArqueoCaja.Enabled = False
        Me.bbiArqueoCaja.Id = 5
        Me.bbiArqueoCaja.ImageOptions.Image = CType(resources.GetObject("bbiArqueoCaja.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiArqueoCaja.ImageOptions.LargeImage = CType(resources.GetObject("bbiArqueoCaja.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiArqueoCaja.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiArqueoCaja.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiArqueoCaja.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiArqueoCaja.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiArqueoCaja.LargeWidth = 100
        Me.bbiArqueoCaja.Name = "bbiArqueoCaja"
        '
        'bbiAperturaCaja
        '
        Me.bbiAperturaCaja.Caption = "Apertura de Caja"
        Me.bbiAperturaCaja.Enabled = False
        Me.bbiAperturaCaja.Id = 13
        Me.bbiAperturaCaja.ImageOptions.Image = CType(resources.GetObject("bbiAperturaCaja.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAperturaCaja.ImageOptions.LargeImage = CType(resources.GetObject("bbiAperturaCaja.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAperturaCaja.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiAperturaCaja.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiAperturaCaja.LargeWidth = 110
        Me.bbiAperturaCaja.Name = "bbiAperturaCaja"
        '
        'bbiFinalizarVenta
        '
        Me.bbiFinalizarVenta.Caption = "Finalizar Venta"
        Me.bbiFinalizarVenta.Enabled = False
        Me.bbiFinalizarVenta.Id = 14
        Me.bbiFinalizarVenta.ImageOptions.LargeImage = CType(resources.GetObject("bbiFinalizarVenta.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiFinalizarVenta.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiFinalizarVenta.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiFinalizarVenta.LargeWidth = 130
        Me.bbiFinalizarVenta.Name = "bbiFinalizarVenta"
        Me.bbiFinalizarVenta.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiFormasPago
        '
        Me.bbiFormasPago.Caption = "Formas de Pago"
        Me.bbiFormasPago.Enabled = False
        Me.bbiFormasPago.Id = 17
        Me.bbiFormasPago.ImageOptions.LargeImage = CType(resources.GetObject("bbiFormasPago.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiFormasPago.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiFormasPago.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiFormasPago.LargeWidth = 110
        Me.bbiFormasPago.Name = "bbiFormasPago"
        '
        'bbiTipoEgreso
        '
        Me.bbiTipoEgreso.Caption = "Tipos de Egreso"
        Me.bbiTipoEgreso.Enabled = False
        Me.bbiTipoEgreso.Id = 18
        Me.bbiTipoEgreso.ImageOptions.Image = CType(resources.GetObject("bbiTipoEgreso.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiTipoEgreso.ImageOptions.LargeImage = CType(resources.GetObject("bbiTipoEgreso.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiTipoEgreso.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiTipoEgreso.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTipoEgreso.LargeWidth = 130
        Me.bbiTipoEgreso.Name = "bbiTipoEgreso"
        '
        'bbiPuntoVenta
        '
        Me.bbiPuntoVenta.Caption = "Puntos de Ventas"
        Me.bbiPuntoVenta.Enabled = False
        Me.bbiPuntoVenta.Id = 19
        Me.bbiPuntoVenta.ImageOptions.Image = CType(resources.GetObject("bbiPuntoVenta.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiPuntoVenta.ImageOptions.LargeImage = CType(resources.GetObject("bbiPuntoVenta.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiPuntoVenta.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiPuntoVenta.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiPuntoVenta.LargeWidth = 100
        Me.bbiPuntoVenta.Name = "bbiPuntoVenta"
        Me.bbiPuntoVenta.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiAperturaCajaUSD
        '
        Me.bbiAperturaCajaUSD.Caption = "Apertura de Caja USD$"
        Me.bbiAperturaCajaUSD.Enabled = False
        Me.bbiAperturaCajaUSD.Id = 20
        Me.bbiAperturaCajaUSD.ImageOptions.Image = CType(resources.GetObject("bbiAperturaCajaUSD.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAperturaCajaUSD.ImageOptions.LargeImage = CType(resources.GetObject("bbiAperturaCajaUSD.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAperturaCajaUSD.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiAperturaCajaUSD.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiAperturaCajaUSD.LargeWidth = 100
        Me.bbiAperturaCajaUSD.Name = "bbiAperturaCajaUSD"
        Me.bbiAperturaCajaUSD.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiROCC
        '
        Me.bbiROCC.Caption = "ROC"
        Me.bbiROCC.Enabled = False
        Me.bbiROCC.Id = 21
        Me.bbiROCC.ImageOptions.Image = CType(resources.GetObject("bbiROCC.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiROCC.ImageOptions.LargeImage = CType(resources.GetObject("bbiROCC.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiROCC.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiROCC.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiROCC.LargeWidth = 100
        Me.bbiROCC.Name = "bbiROCC"
        '
        'bbiROCD
        '
        Me.bbiROCD.Caption = "ROC Dólares"
        Me.bbiROCD.Enabled = False
        Me.bbiROCD.Id = 22
        Me.bbiROCD.ImageOptions.Image = CType(resources.GetObject("bbiROCD.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiROCD.ImageOptions.LargeImage = CType(resources.GetObject("bbiROCD.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiROCD.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiROCD.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiROCD.LargeWidth = 100
        Me.bbiROCD.Name = "bbiROCD"
        Me.bbiROCD.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiRetencionesIndep
        '
        Me.bbiRetencionesIndep.Caption = "Retenciones Indpendientes"
        Me.bbiRetencionesIndep.Enabled = False
        Me.bbiRetencionesIndep.Id = 23
        Me.bbiRetencionesIndep.ImageOptions.Image = CType(resources.GetObject("bbiRetencionesIndep.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiRetencionesIndep.ImageOptions.LargeImage = CType(resources.GetObject("bbiRetencionesIndep.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiRetencionesIndep.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiRetencionesIndep.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiRetencionesIndep.LargeWidth = 100
        Me.bbiRetencionesIndep.Name = "bbiRetencionesIndep"
        '
        'bbiRetencionesIndepD
        '
        Me.bbiRetencionesIndepD.Caption = "Retenciones Independientes USD$"
        Me.bbiRetencionesIndepD.Enabled = False
        Me.bbiRetencionesIndepD.Id = 24
        Me.bbiRetencionesIndepD.ImageOptions.Image = CType(resources.GetObject("bbiRetencionesIndepD.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiRetencionesIndepD.ImageOptions.LargeImage = CType(resources.GetObject("bbiRetencionesIndepD.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiRetencionesIndepD.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiRetencionesIndepD.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiRetencionesIndepD.LargeWidth = 120
        Me.bbiRetencionesIndepD.Name = "bbiRetencionesIndepD"
        Me.bbiRetencionesIndepD.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiListadoROC
        '
        Me.bbiListadoROC.Caption = "Listado de ROC"
        Me.bbiListadoROC.Enabled = False
        Me.bbiListadoROC.Id = 26
        Me.bbiListadoROC.ImageOptions.Image = CType(resources.GetObject("bbiListadoROC.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiListadoROC.ImageOptions.LargeImage = CType(resources.GetObject("bbiListadoROC.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiListadoROC.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiListadoROC.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiListadoROC.LargeWidth = 120
        Me.bbiListadoROC.Name = "bbiListadoROC"
        Me.bbiListadoROC.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiListadoRet
        '
        Me.bbiListadoRet.Caption = "Listado de Retenciones"
        Me.bbiListadoRet.Enabled = False
        Me.bbiListadoRet.Id = 27
        Me.bbiListadoRet.ImageOptions.Image = CType(resources.GetObject("bbiListadoRet.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiListadoRet.ImageOptions.LargeImage = CType(resources.GetObject("bbiListadoRet.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiListadoRet.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiListadoRet.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiListadoRet.LargeWidth = 120
        Me.bbiListadoRet.Name = "bbiListadoRet"
        Me.bbiListadoRet.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'beiInfo
        '
        Me.beiInfo.Edit = Me.riteInfo
        Me.beiInfo.EditWidth = 900
        Me.beiInfo.Id = 28
        Me.beiInfo.Name = "beiInfo"
        '
        'riteInfo
        '
        Me.riteInfo.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.riteInfo.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.riteInfo.Appearance.Options.UseFont = True
        Me.riteInfo.Appearance.Options.UseForeColor = True
        Me.riteInfo.AutoHeight = False
        Me.riteInfo.Name = "riteInfo"
        '
        'bbiConfigurarROC
        '
        Me.bbiConfigurarROC.Caption = "Configurar Plantilla de ROC"
        Me.bbiConfigurarROC.Enabled = False
        Me.bbiConfigurarROC.Id = 29
        Me.bbiConfigurarROC.ImageOptions.Image = CType(resources.GetObject("bbiConfigurarROC.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiConfigurarROC.ImageOptions.LargeImage = CType(resources.GetObject("bbiConfigurarROC.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiConfigurarROC.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiConfigurarROC.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiConfigurarROC.LargeWidth = 120
        Me.bbiConfigurarROC.Name = "bbiConfigurarROC"
        '
        'bbiTipoPagoROC
        '
        Me.bbiTipoPagoROC.Caption = "Tipos de Pago a ROC Locales"
        Me.bbiTipoPagoROC.Enabled = False
        Me.bbiTipoPagoROC.Id = 30
        Me.bbiTipoPagoROC.ImageOptions.SvgImage = CType(resources.GetObject("bbiTipoPagoROC.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiTipoPagoROC.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiTipoPagoROC.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTipoPagoROC.LargeWidth = 110
        Me.bbiTipoPagoROC.Name = "bbiTipoPagoROC"
        '
        'bbiROCLocal
        '
        Me.bbiROCLocal.Caption = "ROC Local"
        Me.bbiROCLocal.Enabled = False
        Me.bbiROCLocal.Id = 31
        Me.bbiROCLocal.ImageOptions.SvgImage = CType(resources.GetObject("bbiROCLocal.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiROCLocal.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiROCLocal.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiROCLocal.LargeWidth = 100
        Me.bbiROCLocal.Name = "bbiROCLocal"
        Me.bbiROCLocal.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiSalidaCaja
        '
        Me.bbiSalidaCaja.Caption = "Salida de Caja"
        Me.bbiSalidaCaja.Enabled = False
        Me.bbiSalidaCaja.Id = 32
        Me.bbiSalidaCaja.ImageOptions.Image = CType(resources.GetObject("bbiSalidaCaja.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiSalidaCaja.ImageOptions.LargeImage = CType(resources.GetObject("bbiSalidaCaja.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiSalidaCaja.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiSalidaCaja.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiSalidaCaja.LargeWidth = 100
        Me.bbiSalidaCaja.Name = "bbiSalidaCaja"
        '
        'bbiEgresosPago
        '
        Me.bbiEgresosPago.Caption = "Egresos de Caja"
        Me.bbiEgresosPago.Enabled = False
        Me.bbiEgresosPago.Id = 33
        Me.bbiEgresosPago.ImageOptions.Image = CType(resources.GetObject("bbiEgresosPago.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiEgresosPago.ImageOptions.LargeImage = CType(resources.GetObject("bbiEgresosPago.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiEgresosPago.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiEgresosPago.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiEgresosPago.LargeWidth = 100
        Me.bbiEgresosPago.Name = "bbiEgresosPago"
        '
        'bbiROCCM
        '
        Me.bbiROCCM.Caption = "Conversión de Moneda (ROC)"
        Me.bbiROCCM.Enabled = False
        Me.bbiROCCM.Id = 34
        Me.bbiROCCM.ImageOptions.Image = CType(resources.GetObject("bbiROCCM.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiROCCM.ImageOptions.LargeImage = CType(resources.GetObject("bbiROCCM.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiROCCM.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiROCCM.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiROCCM.LargeWidth = 120
        Me.bbiROCCM.Name = "bbiROCCM"
        '
        'bbiAplicarROCCM
        '
        Me.bbiAplicarROCCM.Caption = "Aplicar Conversión de Moneda"
        Me.bbiAplicarROCCM.Enabled = False
        Me.bbiAplicarROCCM.Id = 35
        Me.bbiAplicarROCCM.ImageOptions.Image = CType(resources.GetObject("bbiAplicarROCCM.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAplicarROCCM.ImageOptions.LargeImage = CType(resources.GetObject("bbiAplicarROCCM.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAplicarROCCM.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiAplicarROCCM.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiAplicarROCCM.LargeWidth = 130
        Me.bbiAplicarROCCM.Name = "bbiAplicarROCCM"
        Me.bbiAplicarROCCM.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiDesaplicarROCCM
        '
        Me.bbiDesaplicarROCCM.Caption = "Desaplicar Conversión de Moneda"
        Me.bbiDesaplicarROCCM.Enabled = False
        Me.bbiDesaplicarROCCM.Id = 36
        Me.bbiDesaplicarROCCM.ImageOptions.Image = CType(resources.GetObject("bbiDesaplicarROCCM.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiDesaplicarROCCM.ImageOptions.LargeImage = CType(resources.GetObject("bbiDesaplicarROCCM.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiDesaplicarROCCM.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiDesaplicarROCCM.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiDesaplicarROCCM.LargeWidth = 120
        Me.bbiDesaplicarROCCM.Name = "bbiDesaplicarROCCM"
        Me.bbiDesaplicarROCCM.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiCajasxUsuarios
        '
        Me.bbiCajasxUsuarios.Caption = "Cajas por Usuarios"
        Me.bbiCajasxUsuarios.Enabled = False
        Me.bbiCajasxUsuarios.Id = 37
        Me.bbiCajasxUsuarios.ImageOptions.Image = CType(resources.GetObject("bbiCajasxUsuarios.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiCajasxUsuarios.ImageOptions.LargeImage = CType(resources.GetObject("bbiCajasxUsuarios.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiCajasxUsuarios.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiCajasxUsuarios.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiCajasxUsuarios.LargeWidth = 120
        Me.bbiCajasxUsuarios.Name = "bbiCajasxUsuarios"
        '
        'bbiAnularROC
        '
        Me.bbiAnularROC.Caption = "Anular ROC"
        Me.bbiAnularROC.Enabled = False
        Me.bbiAnularROC.Id = 38
        Me.bbiAnularROC.ImageOptions.Image = CType(resources.GetObject("bbiAnularROC.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiAnularROC.ImageOptions.LargeImage = CType(resources.GetObject("bbiAnularROC.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiAnularROC.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiAnularROC.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiAnularROC.LargeWidth = 100
        Me.bbiAnularROC.Name = "bbiAnularROC"
        '
        'bbiSalidaEfectivoCaja
        '
        Me.bbiSalidaEfectivoCaja.Caption = "Salida de Efectivo de Caja"
        Me.bbiSalidaEfectivoCaja.Enabled = False
        Me.bbiSalidaEfectivoCaja.Id = 39
        Me.bbiSalidaEfectivoCaja.ImageOptions.Image = CType(resources.GetObject("bbiSalidaEfectivoCaja.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiSalidaEfectivoCaja.ImageOptions.LargeImage = CType(resources.GetObject("bbiSalidaEfectivoCaja.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiSalidaEfectivoCaja.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.bbiSalidaEfectivoCaja.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiSalidaEfectivoCaja.LargeWidth = 120
        Me.bbiSalidaEfectivoCaja.Name = "bbiSalidaEfectivoCaja"
        Me.bbiSalidaEfectivoCaja.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiEstadoCuentaCliente
        '
        Me.bbiEstadoCuentaCliente.Caption = "Estado de Cuenta Cliente"
        Me.bbiEstadoCuentaCliente.Enabled = False
        Me.bbiEstadoCuentaCliente.Id = 40
        Me.bbiEstadoCuentaCliente.ImageOptions.SvgImage = CType(resources.GetObject("bbiEstadoCuentaCliente.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiEstadoCuentaCliente.LargeWidth = 120
        Me.bbiEstadoCuentaCliente.Name = "bbiEstadoCuentaCliente"
        '
        'bbiListadoRocRetenciones
        '
        Me.bbiListadoRocRetenciones.Caption = "Listado ROC y Retenciones"
        Me.bbiListadoRocRetenciones.Enabled = False
        Me.bbiListadoRocRetenciones.Id = 41
        Me.bbiListadoRocRetenciones.ImageOptions.SvgImage = CType(resources.GetObject("bbiListadoRocRetenciones.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiListadoRocRetenciones.LargeWidth = 120
        Me.bbiListadoRocRetenciones.Name = "bbiListadoRocRetenciones"
        '
        'bbiListadoRetenciones
        '
        Me.bbiListadoRetenciones.Caption = "Repote Listado de Retenciones"
        Me.bbiListadoRetenciones.Enabled = False
        Me.bbiListadoRetenciones.Id = 42
        Me.bbiListadoRetenciones.ImageOptions.Image = CType(resources.GetObject("bbiListadoRetenciones.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiListadoRetenciones.ImageOptions.LargeImage = CType(resources.GetObject("bbiListadoRetenciones.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiListadoRetenciones.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.bbiListadoRetenciones.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiListadoRetenciones.LargeWidth = 120
        Me.bbiListadoRetenciones.Name = "bbiListadoRetenciones"
        Me.bbiListadoRetenciones.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbilistadoderecibos
        '
        Me.bbilistadoderecibos.Caption = "Repote Listado de Recibos"
        Me.bbilistadoderecibos.Enabled = False
        Me.bbilistadoderecibos.Id = 43
        Me.bbilistadoderecibos.ImageOptions.Image = CType(resources.GetObject("bbilistadoderecibos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbilistadoderecibos.ImageOptions.LargeImage = CType(resources.GetObject("bbilistadoderecibos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbilistadoderecibos.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.bbilistadoderecibos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbilistadoderecibos.LargeWidth = 120
        Me.bbilistadoderecibos.Name = "bbilistadoderecibos"
        Me.bbilistadoderecibos.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'rpCatalogos
        '
        Me.rpCatalogos.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.rpgCatalogos})
        Me.rpCatalogos.Name = "rpCatalogos"
        Me.rpCatalogos.Text = "Catálogos"
        '
        'rpgCatalogos
        '
        Me.rpgCatalogos.ItemLinks.Add(Me.bbiFormasPago)
        Me.rpgCatalogos.ItemLinks.Add(Me.bbiTipoPagoROC)
        Me.rpgCatalogos.ItemLinks.Add(Me.bbiAperturaCaja)
        Me.rpgCatalogos.ItemLinks.Add(Me.bbiCajasxUsuarios)
        Me.rpgCatalogos.Name = "rpgCatalogos"
        Me.rpgCatalogos.Text = "Opciones"
        '
        'rpTransacciones
        '
        Me.rpTransacciones.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup1})
        Me.rpTransacciones.Name = "rpTransacciones"
        Me.rpTransacciones.Text = "Transacciones"
        '
        'RibbonPageGroup1
        '
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiROCC)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiRetencionesIndep)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiROCLocal)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiAnularROC)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiSalidaEfectivoCaja)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiSalidaCaja)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiEgresosPago)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiROCCM)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiAplicarROCCM)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiDesaplicarROCCM)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiArqueoCaja)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiCerrarCaja)
        Me.RibbonPageGroup1.Name = "RibbonPageGroup1"
        Me.RibbonPageGroup1.Text = "Opciones"
        '
        'rpReportesCaja
        '
        Me.rpReportesCaja.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.rpgReportesCG})
        Me.rpReportesCaja.Name = "rpReportesCaja"
        Me.rpReportesCaja.Text = "Reportes"
        '
        'rpgReportesCG
        '
        Me.rpgReportesCG.ItemLinks.Add(Me.bbiConfigurarROC)
        Me.rpgReportesCG.ItemLinks.Add(Me.bbiEstadoCuentaCliente)
        Me.rpgReportesCG.ItemLinks.Add(Me.bbiListadoRocRetenciones)
        Me.rpgReportesCG.Name = "rpgReportesCG"
        Me.rpgReportesCG.Text = "Reportes de Caja General"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.ItemLinks.Add(Me.beiInfo)
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 482)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(1175, 24)
        '
        'XtraTabbedMdiManager1
        '
        Me.XtraTabbedMdiManager1.Appearance.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.XtraTabbedMdiManager1.Appearance.Options.UseBackColor = True
        Me.XtraTabbedMdiManager1.AppearancePage.Header.Image = CType(resources.GetObject("XtraTabbedMdiManager1.AppearancePage.Header.Image"), System.Drawing.Image)
        Me.XtraTabbedMdiManager1.AppearancePage.Header.Options.UseImage = True
        Me.XtraTabbedMdiManager1.MdiParent = Me
        '
        'BarButtonItem1
        '
        Me.BarButtonItem1.Caption = "Reportes de Caja"
        Me.BarButtonItem1.Enabled = False
        Me.BarButtonItem1.Id = 8
        Me.BarButtonItem1.ImageOptions.LargeImage = CType(resources.GetObject("BarButtonItem1.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.BarButtonItem1.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.BarButtonItem1.ItemAppearance.Normal.Options.UseFont = True
        Me.BarButtonItem1.LargeWidth = 130
        Me.BarButtonItem1.Name = "BarButtonItem1"
        '
        'RibbonPage3
        '
        Me.RibbonPage3.Name = "RibbonPage3"
        Me.RibbonPage3.Text = "RibbonPage3"
        '
        'mpCaja
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1175, 506)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.IconOptions.Icon = CType(resources.GetObject("mpCaja.IconOptions.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.Name = "mpCaja"
        Me.Ribbon = Me.RibbonControl
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "Control y Administración de Caja"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riteInfo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RibbonControl As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents rpTransacciones As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup1 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonStatusBar As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents bbiRecibos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents rgbiFormas As DevExpress.XtraBars.RibbonGalleryBarItem
    Friend WithEvents XtraTabbedMdiManager1 As DevExpress.XtraTabbedMdi.XtraTabbedMdiManager
    Friend WithEvents bbiRealizarPagos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiCerrarCaja As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiArqueoCaja As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem1 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAperturaCaja As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiFinalizarVenta As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiFormasPago As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTipoEgreso As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiPuntoVenta As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAperturaCajaUSD As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiROCC As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiROCD As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiRetencionesIndep As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiRetencionesIndepD As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiListadoROC As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiListadoRet As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rpReportesCaja As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents rpgReportesCG As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents beiInfo As DevExpress.XtraBars.BarEditItem
    Friend WithEvents riteInfo As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents bbiConfigurarROC As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTipoPagoROC As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiROCLocal As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiSalidaCaja As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiEgresosPago As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiROCCM As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAplicarROCCM As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiDesaplicarROCCM As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiCajasxUsuarios As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAnularROC As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiSalidaEfectivoCaja As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiEstadoCuentaCliente As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiListadoRocRetenciones As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiListadoRetenciones As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbilistadoderecibos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rpCatalogos As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents rpgCatalogos As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonPage3 As DevExpress.XtraBars.Ribbon.RibbonPage
End Class
