<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class mpSeguridad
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(mpSeguridad))
        Me.RibbonControl = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.bbiModulos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiUsuarios = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiEmpresa = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiOpciones = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiOpcionesxRol = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiUxR = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiClientes = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiTCC = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiRetenciones = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiConfiguraReporte = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiReporteArchivos = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiFirmas = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.XtraTabbedMdiManager1 = New DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(Me.components)
        Me.bbiRoles = New DevExpress.XtraBars.BarButtonItem()
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RibbonControl
        '
        Me.RibbonControl.ApplicationButtonImageOptions.Image = CType(resources.GetObject("RibbonControl.ApplicationButtonImageOptions.Image"), System.Drawing.Image)
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.bbiModulos, Me.bbiUsuarios, Me.bbiEmpresa, Me.bbiOpciones, Me.bbiOpcionesxRol, Me.bbiUxR, Me.bbiClientes, Me.bbiTCC, Me.bbiRetenciones, Me.bbiConfiguraReporte, Me.bbiReporteArchivos, Me.bbiFirmas})
        Me.RibbonControl.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl.MaxItemId = 20
        Me.RibbonControl.Name = "RibbonControl"
        Me.RibbonControl.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.RibbonPage1})
        Me.RibbonControl.Size = New System.Drawing.Size(1189, 143)
        Me.RibbonControl.StatusBar = Me.RibbonStatusBar
        '
        'bbiModulos
        '
        Me.bbiModulos.Caption = "Módulos Implementados"
        Me.bbiModulos.Enabled = False
        Me.bbiModulos.Id = 1
        Me.bbiModulos.ImageOptions.Image = CType(resources.GetObject("bbiModulos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiModulos.ImageOptions.LargeImage = CType(resources.GetObject("bbiModulos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiModulos.ItemAppearance.Normal.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiModulos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiModulos.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiModulos.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiModulos.LargeWidth = 120
        Me.bbiModulos.MergeOrder = 1
        Me.bbiModulos.Name = "bbiModulos"
        '
        'bbiUsuarios
        '
        Me.bbiUsuarios.Caption = "Usuarios"
        Me.bbiUsuarios.Enabled = False
        Me.bbiUsuarios.Id = 5
        Me.bbiUsuarios.ImageOptions.Image = CType(resources.GetObject("bbiUsuarios.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiUsuarios.ImageOptions.LargeImage = CType(resources.GetObject("bbiUsuarios.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiUsuarios.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiUsuarios.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiUsuarios.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiUsuarios.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiUsuarios.LargeWidth = 120
        Me.bbiUsuarios.Name = "bbiUsuarios"
        '
        'bbiEmpresa
        '
        Me.bbiEmpresa.Caption = "Datos de la Empresa"
        Me.bbiEmpresa.Enabled = False
        Me.bbiEmpresa.Id = 8
        Me.bbiEmpresa.ImageOptions.Image = CType(resources.GetObject("bbiEmpresa.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiEmpresa.ImageOptions.LargeImage = CType(resources.GetObject("bbiEmpresa.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiEmpresa.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiEmpresa.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiEmpresa.LargeWidth = 120
        Me.bbiEmpresa.Name = "bbiEmpresa"
        '
        'bbiOpciones
        '
        Me.bbiOpciones.Caption = "Opciones de Menú"
        Me.bbiOpciones.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiOpciones.Enabled = False
        Me.bbiOpciones.Id = 11
        Me.bbiOpciones.ImageOptions.Image = CType(resources.GetObject("bbiOpciones.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiOpciones.ImageOptions.LargeImage = CType(resources.GetObject("bbiOpciones.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiOpciones.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiOpciones.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiOpciones.LargeWidth = 120
        Me.bbiOpciones.Name = "bbiOpciones"
        '
        'bbiOpcionesxRol
        '
        Me.bbiOpcionesxRol.Caption = "Roles y Opciones"
        Me.bbiOpcionesxRol.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.bbiOpcionesxRol.Enabled = False
        Me.bbiOpcionesxRol.Id = 12
        Me.bbiOpcionesxRol.ImageOptions.Image = CType(resources.GetObject("bbiOpcionesxRol.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiOpcionesxRol.ImageOptions.LargeImage = CType(resources.GetObject("bbiOpcionesxRol.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiOpcionesxRol.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiOpcionesxRol.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiOpcionesxRol.LargeWidth = 120
        Me.bbiOpcionesxRol.Name = "bbiOpcionesxRol"
        '
        'bbiUxR
        '
        Me.bbiUxR.Caption = "Usuarios x Empresa y Rol"
        Me.bbiUxR.Enabled = False
        Me.bbiUxR.Id = 13
        Me.bbiUxR.ImageOptions.Image = CType(resources.GetObject("bbiUxR.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiUxR.ImageOptions.LargeImage = CType(resources.GetObject("bbiUxR.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiUxR.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiUxR.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiUxR.LargeWidth = 120
        Me.bbiUxR.Name = "bbiUxR"
        '
        'bbiClientes
        '
        Me.bbiClientes.Caption = "Clientes ScontA"
        Me.bbiClientes.Enabled = False
        Me.bbiClientes.Id = 14
        Me.bbiClientes.ImageOptions.Image = CType(resources.GetObject("bbiClientes.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiClientes.ImageOptions.LargeImage = CType(resources.GetObject("bbiClientes.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiClientes.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bbiClientes.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiClientes.LargeWidth = 120
        Me.bbiClientes.Name = "bbiClientes"
        '
        'bbiTCC
        '
        Me.bbiTCC.Caption = "Tipos de Cuenta Contable"
        Me.bbiTCC.Enabled = False
        Me.bbiTCC.Id = 15
        Me.bbiTCC.ImageOptions.Image = CType(resources.GetObject("bbiTCC.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiTCC.ImageOptions.LargeImage = CType(resources.GetObject("bbiTCC.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiTCC.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiTCC.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiTCC.LargeWidth = 120
        Me.bbiTCC.Name = "bbiTCC"
        '
        'bbiRetenciones
        '
        Me.bbiRetenciones.Caption = "Catálogo de Retenciones del IR"
        Me.bbiRetenciones.Enabled = False
        Me.bbiRetenciones.Id = 16
        Me.bbiRetenciones.ImageOptions.Image = CType(resources.GetObject("bbiRetenciones.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiRetenciones.ImageOptions.LargeImage = CType(resources.GetObject("bbiRetenciones.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiRetenciones.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiRetenciones.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiRetenciones.LargeWidth = 120
        Me.bbiRetenciones.Name = "bbiRetenciones"
        Me.bbiRetenciones.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bbiConfiguraReporte
        '
        Me.bbiConfiguraReporte.Caption = "Agregar Plantilla de Reportes"
        Me.bbiConfiguraReporte.Enabled = False
        Me.bbiConfiguraReporte.Id = 17
        Me.bbiConfiguraReporte.ImageOptions.SvgImage = CType(resources.GetObject("bbiConfiguraReporte.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.bbiConfiguraReporte.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiConfiguraReporte.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiConfiguraReporte.LargeWidth = 120
        Me.bbiConfiguraReporte.Name = "bbiConfiguraReporte"
        '
        'bbiReporteArchivos
        '
        Me.bbiReporteArchivos.Caption = "Archivos para Reportes"
        Me.bbiReporteArchivos.Enabled = False
        Me.bbiReporteArchivos.Id = 18
        Me.bbiReporteArchivos.ImageOptions.Image = CType(resources.GetObject("bbiReporteArchivos.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiReporteArchivos.ImageOptions.LargeImage = CType(resources.GetObject("bbiReporteArchivos.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiReporteArchivos.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiReporteArchivos.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiReporteArchivos.LargeWidth = 120
        Me.bbiReporteArchivos.Name = "bbiReporteArchivos"
        '
        'bbiFirmas
        '
        Me.bbiFirmas.Caption = "Registrar Firmas por Módulo"
        Me.bbiFirmas.Enabled = False
        Me.bbiFirmas.Id = 19
        Me.bbiFirmas.ImageOptions.Image = CType(resources.GetObject("bbiFirmas.ImageOptions.Image"), System.Drawing.Image)
        Me.bbiFirmas.ImageOptions.LargeImage = CType(resources.GetObject("bbiFirmas.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiFirmas.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiFirmas.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiFirmas.LargeWidth = 120
        Me.bbiFirmas.Name = "bbiFirmas"
        '
        'RibbonPage1
        '
        Me.RibbonPage1.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup1})
        Me.RibbonPage1.Name = "RibbonPage1"
        Me.RibbonPage1.Text = "Opciones"
        '
        'RibbonPageGroup1
        '
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiModulos)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiOpciones)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiOpcionesxRol)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiUsuarios)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiUxR)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiRetenciones)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiClientes)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiEmpresa)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiTCC)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiConfiguraReporte)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiReporteArchivos)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.bbiFirmas)
        Me.RibbonPageGroup1.Name = "RibbonPageGroup1"
        Me.RibbonPageGroup1.Text = "Configuración de Seguridad"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 475)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(1189, 31)
        '
        'XtraTabbedMdiManager1
        '
        Me.XtraTabbedMdiManager1.Appearance.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.XtraTabbedMdiManager1.Appearance.Options.UseBackColor = True
        Me.XtraTabbedMdiManager1.AppearancePage.Header.Image = CType(resources.GetObject("XtraTabbedMdiManager1.AppearancePage.Header.Image"), System.Drawing.Image)
        Me.XtraTabbedMdiManager1.AppearancePage.Header.Options.UseImage = True
        Me.XtraTabbedMdiManager1.MdiParent = Me
        '
        'bbiRoles
        '
        Me.bbiRoles.Caption = "Roles y Opciones"
        Me.bbiRoles.Enabled = False
        Me.bbiRoles.Id = 4
        Me.bbiRoles.ImageOptions.LargeImage = CType(resources.GetObject("bbiRoles.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.bbiRoles.ItemAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiRoles.ItemAppearance.Normal.Options.UseFont = True
        Me.bbiRoles.ItemInMenuAppearance.Normal.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.bbiRoles.ItemInMenuAppearance.Normal.Options.UseFont = True
        Me.bbiRoles.LargeWidth = 120
        Me.bbiRoles.MergeOrder = 1
        Me.bbiRoles.Name = "bbiRoles"
        '
        'mpSeguridad
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1189, 506)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.Name = "mpSeguridad"
        Me.Ribbon = Me.RibbonControl
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "Centinela - Módulo de Seguridad"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RibbonControl As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents RibbonPage1 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup1 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonStatusBar As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents bbiModulos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents rgbiFormas As DevExpress.XtraBars.RibbonGalleryBarItem
    Friend WithEvents XtraTabbedMdiManager1 As DevExpress.XtraTabbedMdi.XtraTabbedMdiManager
    Friend WithEvents bbiUsuarios As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiEmpresa As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiOpciones As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiRoles As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiOpcionesxRol As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiUxR As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiClientes As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiTCC As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiRetenciones As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiConfiguraReporte As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiReporteArchivos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiFirmas As DevExpress.XtraBars.BarButtonItem
End Class
