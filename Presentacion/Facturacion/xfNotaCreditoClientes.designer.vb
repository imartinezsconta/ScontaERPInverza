<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfNotaCreditoClientes
    Inherits DevExpress.XtraEditors.XtraForm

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
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfNotaCreditoClientes))
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject1 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject2 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject3 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject4 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim WindowsUIButtonImageOptions1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions2 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions3 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions4 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions5 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions6 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions7 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions8 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.gvDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.glueProveedor = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevProveedor = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.sbAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcIdFactura = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcNoFactura = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcFecha = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcTipoCambio = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcTipoFactura = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcDiasCredito = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcFechaVencimiento = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcDescripcion = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcMoneda = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcSaldoCordobas = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcSaldoDolares = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcAPacarC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcAPagarD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcCentroCosto = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcAccion = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ritbtnProductos = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.ritgTotalCordobas = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritTotalDolares = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritPagoActualC = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritPagoActualD = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.riglueCC = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevCC = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcValores = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.gluePuntoVenta = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevPuntoVenta = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.teDescripcion = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.glueTipoNC = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevTipoNC = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.tNoNC = New DevExpress.XtraEditors.TextEdit()
        Me.teRazonSocial = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl21 = New DevExpress.XtraEditors.LabelControl()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl17 = New DevExpress.XtraEditors.LabelControl()
        Me.deFecha = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl()
        Me.tTC = New DevExpress.XtraEditors.TextEdit()
        Me.xtcFormulario = New DevExpress.XtraTab.XtraTabControl()
        Me.xtpDatos = New DevExpress.XtraTab.XtraTabPage()
        Me.wuiBotones = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.group = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.deFF = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.deFI = New DevExpress.XtraEditors.DateEdit()
        Me.xtpDetalle = New DevExpress.XtraTab.XtraTabPage()
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueProveedor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevProveedor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritbtnProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritgTotalCordobas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritTotalDolares, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritPagoActualC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritPagoActualD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcValores, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcValores.SuspendLayout()
        CType(Me.gluePuntoVenta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevPuntoVenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueTipoNC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevTipoNC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tNoNC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teRazonSocial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xtcFormulario, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtcFormulario.SuspendLayout()
        Me.xtpDatos.SuspendLayout()
        CType(Me.group, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.group.SuspendLayout()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtpDetalle.SuspendLayout()
        Me.SuspendLayout()
        '
        'gvDetalle
        '
        Me.gvDetalle.GridControl = Me.gcDatos
        Me.gvDetalle.Name = "gvDetalle"
        Me.gvDetalle.OptionsView.ColumnAutoWidth = False
        Me.gvDetalle.OptionsView.ShowFooter = True
        '
        'gcDatos
        '
        Me.gcDatos.Dock = System.Windows.Forms.DockStyle.Fill
        GridLevelNode1.LevelTemplate = Me.gvDetalle
        GridLevelNode1.RelationName = "Detalle"
        Me.gcDatos.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.gcDatos.Location = New System.Drawing.Point(0, 81)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.Size = New System.Drawing.Size(1156, 386)
        Me.gcDatos.TabIndex = 9
        Me.gcDatos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatos, Me.gvDetalle})
        '
        'gvDatos
        '
        Me.gvDatos.Appearance.HeaderPanel.Font = New System.Drawing.Font("Arial Narrow", 8.25!)
        Me.gvDatos.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvDatos.Appearance.Row.Font = New System.Drawing.Font("Arial Narrow", 8.25!)
        Me.gvDatos.Appearance.Row.Options.UseFont = True
        Me.gvDatos.Appearance.SelectedRow.BackColor = System.Drawing.Color.Teal
        Me.gvDatos.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvDatos.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvDatos.GridControl = Me.gcDatos
        Me.gvDatos.Name = "gvDatos"
        Me.gvDatos.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvDatos.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvDatos.OptionsBehavior.Editable = False
        Me.gvDatos.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvDatos.OptionsSelection.MultiSelect = True
        Me.gvDatos.OptionsView.ColumnAutoWidth = False
        Me.gvDatos.OptionsView.ShowAutoFilterRow = True
        Me.gvDatos.OptionsView.ShowGroupPanel = False
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(11, 61)
        Me.LabelControl5.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(100, 16)
        Me.LabelControl5.TabIndex = 3
        Me.LabelControl5.Text = "Seleccione el Cliente:"
        '
        'glueProveedor
        '
        Me.glueProveedor.Location = New System.Drawing.Point(119, 58)
        Me.glueProveedor.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.glueProveedor.Name = "glueProveedor"
        Me.glueProveedor.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueProveedor.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueProveedor.Properties.Appearance.Options.UseFont = True
        Me.glueProveedor.Properties.Appearance.Options.UseForeColor = True
        Me.glueProveedor.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueProveedor.Properties.PopupView = Me.gluevProveedor
        Me.glueProveedor.Size = New System.Drawing.Size(813, 22)
        Me.glueProveedor.TabIndex = 4
        '
        'gluevProveedor
        '
        Me.gluevProveedor.Appearance.Row.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gluevProveedor.Appearance.Row.Options.UseFont = True
        Me.gluevProveedor.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevProveedor.Name = "gluevProveedor"
        Me.gluevProveedor.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevProveedor.OptionsView.ShowAutoFilterRow = True
        Me.gluevProveedor.OptionsView.ShowGroupPanel = False
        '
        'sbAceptar
        '
        Me.sbAceptar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbAceptar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbAceptar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbAceptar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbAceptar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbAceptar.Appearance.Options.UseBackColor = True
        Me.sbAceptar.Appearance.Options.UseFont = True
        Me.sbAceptar.Appearance.Options.UseForeColor = True
        Me.sbAceptar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbAceptar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbAceptar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbAceptar.AppearanceHovered.Options.UseBackColor = True
        Me.sbAceptar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbAceptar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbAceptar.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.exportmodeldifferences_32x322
        Me.sbAceptar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbAceptar.Location = New System.Drawing.Point(957, 33)
        Me.sbAceptar.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.sbAceptar.Name = "sbAceptar"
        Me.sbAceptar.Size = New System.Drawing.Size(112, 37)
        Me.sbAceptar.TabIndex = 17
        Me.sbAceptar.Text = "Aceptar"
        '
        'sbSalir
        '
        Me.sbSalir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbSalir.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbSalir.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbSalir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.Appearance.Options.UseBackColor = True
        Me.sbSalir.Appearance.Options.UseFont = True
        Me.sbSalir.Appearance.Options.UseForeColor = True
        Me.sbSalir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbSalir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.AppearanceHovered.Options.UseBackColor = True
        Me.sbSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbSalir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbSalir.ImageOptions.Image = CType(resources.GetObject("sbSalir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbSalir.Location = New System.Drawing.Point(957, 76)
        Me.sbSalir.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 18
        Me.sbSalir.Text = "Regresar"
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.GroupControl2.Controls.Add(Me.gcRegistros)
        Me.GroupControl2.Controls.Add(Me.gcValores)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.GroupStyle = DevExpress.Utils.GroupStyle.Light
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1156, 527)
        Me.GroupControl2.TabIndex = 0
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.gcRegistros.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcRegistros.Location = New System.Drawing.Point(2, 198)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritgTotalCordobas, Me.ritTotalDolares, Me.ritPagoActualC, Me.ritPagoActualD, Me.riglueCC, Me.ritbtnProductos})
        Me.gcRegistros.Size = New System.Drawing.Size(1152, 327)
        Me.gcRegistros.TabIndex = 0
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros})
        '
        'gvRegistros
        '
        Me.gvRegistros.Appearance.ColumnFilterButton.Font = New System.Drawing.Font("Cambria", 6.0!)
        Me.gvRegistros.Appearance.ColumnFilterButton.Options.UseFont = True
        Me.gvRegistros.Appearance.FooterPanel.Font = New System.Drawing.Font("Cambria", 8.0!)
        Me.gvRegistros.Appearance.FooterPanel.Options.UseFont = True
        Me.gvRegistros.Appearance.HeaderPanel.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.gvRegistros.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvRegistros.Appearance.Row.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.gvRegistros.Appearance.Row.Options.UseFont = True
        Me.gvRegistros.Appearance.SelectedRow.BackColor = System.Drawing.Color.Teal
        Me.gvRegistros.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvRegistros.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvRegistros.AppearancePrint.Row.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvRegistros.AppearancePrint.Row.Options.UseFont = True
        Me.gvRegistros.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.gcIdFactura, Me.gcNoFactura, Me.gcFecha, Me.gcTipoCambio, Me.gcTipoFactura, Me.gcDiasCredito, Me.gcFechaVencimiento, Me.gcDescripcion, Me.gcMoneda, Me.gcSaldoCordobas, Me.gcSaldoDolares, Me.gcAPacarC, Me.gcAPagarD, Me.gcCentroCosto, Me.gcAccion})
        Me.gvRegistros.GridControl = Me.gcRegistros
        Me.gvRegistros.Name = "gvRegistros"
        Me.gvRegistros.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvRegistros.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvRegistros.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.Click
        Me.gvRegistros.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.ShowAutoFilterRow = True
        Me.gvRegistros.OptionsView.ShowFooter = True
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
        '
        'gcIdFactura
        '
        Me.gcIdFactura.Caption = "IdFactura"
        Me.gcIdFactura.Name = "gcIdFactura"
        Me.gcIdFactura.Visible = True
        Me.gcIdFactura.VisibleIndex = 0
        '
        'gcNoFactura
        '
        Me.gcNoFactura.Caption = "NoFactura"
        Me.gcNoFactura.Name = "gcNoFactura"
        Me.gcNoFactura.Visible = True
        Me.gcNoFactura.VisibleIndex = 1
        '
        'gcFecha
        '
        Me.gcFecha.Caption = "Fecha"
        Me.gcFecha.Name = "gcFecha"
        Me.gcFecha.Visible = True
        Me.gcFecha.VisibleIndex = 2
        '
        'gcTipoCambio
        '
        Me.gcTipoCambio.Caption = "Tipo Cambio"
        Me.gcTipoCambio.Name = "gcTipoCambio"
        Me.gcTipoCambio.Visible = True
        Me.gcTipoCambio.VisibleIndex = 3
        '
        'gcTipoFactura
        '
        Me.gcTipoFactura.Caption = "Tipo Factura"
        Me.gcTipoFactura.Name = "gcTipoFactura"
        Me.gcTipoFactura.Visible = True
        Me.gcTipoFactura.VisibleIndex = 4
        '
        'gcDiasCredito
        '
        Me.gcDiasCredito.Caption = "Dias Credito"
        Me.gcDiasCredito.Name = "gcDiasCredito"
        Me.gcDiasCredito.Visible = True
        Me.gcDiasCredito.VisibleIndex = 5
        '
        'gcFechaVencimiento
        '
        Me.gcFechaVencimiento.Caption = "Fecha Vencimiento"
        Me.gcFechaVencimiento.Name = "gcFechaVencimiento"
        Me.gcFechaVencimiento.Visible = True
        Me.gcFechaVencimiento.VisibleIndex = 6
        '
        'gcDescripcion
        '
        Me.gcDescripcion.Caption = "Descripcion"
        Me.gcDescripcion.Name = "gcDescripcion"
        Me.gcDescripcion.Visible = True
        Me.gcDescripcion.VisibleIndex = 7
        '
        'gcMoneda
        '
        Me.gcMoneda.Caption = "Moneda"
        Me.gcMoneda.Name = "gcMoneda"
        Me.gcMoneda.Visible = True
        Me.gcMoneda.VisibleIndex = 8
        '
        'gcSaldoCordobas
        '
        Me.gcSaldoCordobas.Caption = "Saldo Cordobas"
        Me.gcSaldoCordobas.Name = "gcSaldoCordobas"
        Me.gcSaldoCordobas.Visible = True
        Me.gcSaldoCordobas.VisibleIndex = 9
        '
        'gcSaldoDolares
        '
        Me.gcSaldoDolares.Caption = "Saldo Dolares"
        Me.gcSaldoDolares.Name = "gcSaldoDolares"
        Me.gcSaldoDolares.Visible = True
        Me.gcSaldoDolares.VisibleIndex = 10
        '
        'gcAPacarC
        '
        Me.gcAPacarC.Caption = "A Pagar C$"
        Me.gcAPacarC.Name = "gcAPacarC"
        Me.gcAPacarC.Visible = True
        Me.gcAPacarC.VisibleIndex = 11
        '
        'gcAPagarD
        '
        Me.gcAPagarD.Caption = "A Pagar USD$"
        Me.gcAPagarD.Name = "gcAPagarD"
        Me.gcAPagarD.Visible = True
        Me.gcAPagarD.VisibleIndex = 12
        '
        'gcCentroCosto
        '
        Me.gcCentroCosto.Caption = "Centro Costo"
        Me.gcCentroCosto.Name = "gcCentroCosto"
        Me.gcCentroCosto.Visible = True
        Me.gcCentroCosto.VisibleIndex = 13
        '
        'gcAccion
        '
        Me.gcAccion.Caption = "Accion"
        Me.gcAccion.ColumnEdit = Me.ritbtnProductos
        Me.gcAccion.FieldName = "Accion"
        Me.gcAccion.Name = "gcAccion"
        Me.gcAccion.Visible = True
        Me.gcAccion.VisibleIndex = 14
        '
        'ritbtnProductos
        '
        Me.ritbtnProductos.AutoHeight = False
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        EditorButtonImageOptions1.SvgImage = CType(resources.GetObject("EditorButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.ritbtnProductos.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, True, False, EditorButtonImageOptions1, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject1, SerializableAppearanceObject2, SerializableAppearanceObject3, SerializableAppearanceObject4, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.ritbtnProductos.Name = "ritbtnProductos"
        Me.ritbtnProductos.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
        '
        'ritgTotalCordobas
        '
        Me.ritgTotalCordobas.AutoHeight = False
        Me.ritgTotalCordobas.DisplayFormat.FormatString = "n2"
        Me.ritgTotalCordobas.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritgTotalCordobas.EditFormat.FormatString = "n2"
        Me.ritgTotalCordobas.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritgTotalCordobas.Mask.EditMask = "n2"
        Me.ritgTotalCordobas.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritgTotalCordobas.Name = "ritgTotalCordobas"
        '
        'ritTotalDolares
        '
        Me.ritTotalDolares.AutoHeight = False
        Me.ritTotalDolares.DisplayFormat.FormatString = "n2"
        Me.ritTotalDolares.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritTotalDolares.EditFormat.FormatString = "n2"
        Me.ritTotalDolares.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritTotalDolares.Mask.EditMask = "n2"
        Me.ritTotalDolares.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritTotalDolares.Name = "ritTotalDolares"
        '
        'ritPagoActualC
        '
        Me.ritPagoActualC.AutoHeight = False
        Me.ritPagoActualC.Name = "ritPagoActualC"
        '
        'ritPagoActualD
        '
        Me.ritPagoActualD.AutoHeight = False
        Me.ritPagoActualD.Name = "ritPagoActualD"
        '
        'riglueCC
        '
        Me.riglueCC.AutoHeight = False
        Me.riglueCC.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.riglueCC.Name = "riglueCC"
        Me.riglueCC.PopupView = Me.rigluevCC
        '
        'rigluevCC
        '
        Me.rigluevCC.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.rigluevCC.Name = "rigluevCC"
        Me.rigluevCC.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.rigluevCC.OptionsView.ShowAutoFilterRow = True
        Me.rigluevCC.OptionsView.ShowGroupPanel = False
        '
        'gcValores
        '
        Me.gcValores.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcValores.AppearanceCaption.Options.UseFont = True
        Me.gcValores.Controls.Add(Me.LabelControl7)
        Me.gcValores.Controls.Add(Me.gluePuntoVenta)
        Me.gcValores.Controls.Add(Me.teDescripcion)
        Me.gcValores.Controls.Add(Me.LabelControl6)
        Me.gcValores.Controls.Add(Me.LabelControl4)
        Me.gcValores.Controls.Add(Me.glueTipoNC)
        Me.gcValores.Controls.Add(Me.LabelControl3)
        Me.gcValores.Controls.Add(Me.tNoNC)
        Me.gcValores.Controls.Add(Me.teRazonSocial)
        Me.gcValores.Controls.Add(Me.LabelControl21)
        Me.gcValores.Controls.Add(Me.tEmpresa)
        Me.gcValores.Controls.Add(Me.sbAceptar)
        Me.gcValores.Controls.Add(Me.LabelControl5)
        Me.gcValores.Controls.Add(Me.sbSalir)
        Me.gcValores.Controls.Add(Me.glueProveedor)
        Me.gcValores.Controls.Add(Me.LabelControl17)
        Me.gcValores.Controls.Add(Me.deFecha)
        Me.gcValores.Controls.Add(Me.LabelControl20)
        Me.gcValores.Controls.Add(Me.tTC)
        Me.gcValores.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcValores.Location = New System.Drawing.Point(2, 23)
        Me.gcValores.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.gcValores.Name = "gcValores"
        Me.gcValores.Size = New System.Drawing.Size(1152, 175)
        Me.gcValores.TabIndex = 1
        Me.gcValores.Text = "Aplicación de Nota de Crédito a Clientes"
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Appearance.Options.UseForeColor = True
        Me.LabelControl7.Location = New System.Drawing.Point(539, 88)
        Me.LabelControl7.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(75, 16)
        Me.LabelControl7.TabIndex = 7
        Me.LabelControl7.Text = "Punto de Venta:"
        '
        'gluePuntoVenta
        '
        Me.gluePuntoVenta.Location = New System.Drawing.Point(618, 85)
        Me.gluePuntoVenta.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.gluePuntoVenta.Name = "gluePuntoVenta"
        Me.gluePuntoVenta.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.gluePuntoVenta.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gluePuntoVenta.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.gluePuntoVenta.Properties.Appearance.Options.UseFont = True
        Me.gluePuntoVenta.Properties.Appearance.Options.UseForeColor = True
        Me.gluePuntoVenta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.gluePuntoVenta.Properties.NullText = "-1"
        Me.gluePuntoVenta.Properties.PopupView = Me.gluevPuntoVenta
        Me.gluePuntoVenta.Size = New System.Drawing.Size(314, 22)
        Me.gluePuntoVenta.TabIndex = 8
        '
        'gluevPuntoVenta
        '
        Me.gluevPuntoVenta.Appearance.Row.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gluevPuntoVenta.Appearance.Row.Options.UseFont = True
        Me.gluevPuntoVenta.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevPuntoVenta.Name = "gluevPuntoVenta"
        Me.gluevPuntoVenta.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevPuntoVenta.OptionsView.ShowAutoFilterRow = True
        Me.gluevPuntoVenta.OptionsView.ShowGroupPanel = False
        '
        'teDescripcion
        '
        Me.teDescripcion.Location = New System.Drawing.Point(119, 141)
        Me.teDescripcion.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.teDescripcion.Name = "teDescripcion"
        Me.teDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teDescripcion.Properties.Appearance.Options.UseFont = True
        Me.teDescripcion.Size = New System.Drawing.Size(813, 22)
        Me.teDescripcion.TabIndex = 16
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(11, 144)
        Me.LabelControl6.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(58, 16)
        Me.LabelControl6.TabIndex = 15
        Me.LabelControl6.Text = "Descripción:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(11, 89)
        Me.LabelControl4.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(86, 16)
        Me.LabelControl4.TabIndex = 5
        Me.LabelControl4.Text = "Tipo Nota Crédito:"
        '
        'glueTipoNC
        '
        Me.glueTipoNC.Location = New System.Drawing.Point(119, 85)
        Me.glueTipoNC.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.glueTipoNC.Name = "glueTipoNC"
        Me.glueTipoNC.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueTipoNC.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueTipoNC.Properties.Appearance.Options.UseFont = True
        Me.glueTipoNC.Properties.Appearance.Options.UseForeColor = True
        Me.glueTipoNC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueTipoNC.Properties.PopupView = Me.gluevTipoNC
        Me.glueTipoNC.Size = New System.Drawing.Size(369, 22)
        Me.glueTipoNC.TabIndex = 6
        '
        'gluevTipoNC
        '
        Me.gluevTipoNC.Appearance.Row.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gluevTipoNC.Appearance.Row.Options.UseFont = True
        Me.gluevTipoNC.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevTipoNC.Name = "gluevTipoNC"
        Me.gluevTipoNC.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevTipoNC.OptionsView.ShowAutoFilterRow = True
        Me.gluevTipoNC.OptionsView.ShowGroupPanel = False
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(506, 115)
        Me.LabelControl3.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(108, 16)
        Me.LabelControl3.TabIndex = 13
        Me.LabelControl3.Text = "N° de Nota de Crédito:"
        '
        'tNoNC
        '
        Me.tNoNC.Location = New System.Drawing.Point(618, 113)
        Me.tNoNC.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.tNoNC.Name = "tNoNC"
        Me.tNoNC.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tNoNC.Properties.Appearance.Options.UseFont = True
        Me.tNoNC.Properties.Appearance.Options.UseTextOptions = True
        Me.tNoNC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tNoNC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tNoNC.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tNoNC.Size = New System.Drawing.Size(314, 22)
        Me.tNoNC.TabIndex = 14
        '
        'teRazonSocial
        '
        Me.teRazonSocial.Enabled = False
        Me.teRazonSocial.Location = New System.Drawing.Point(181, 30)
        Me.teRazonSocial.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.teRazonSocial.Name = "teRazonSocial"
        Me.teRazonSocial.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teRazonSocial.Properties.Appearance.Options.UseFont = True
        Me.teRazonSocial.Size = New System.Drawing.Size(751, 22)
        Me.teRazonSocial.TabIndex = 2
        '
        'LabelControl21
        '
        Me.LabelControl21.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl21.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl21.Appearance.Options.UseFont = True
        Me.LabelControl21.Appearance.Options.UseForeColor = True
        Me.LabelControl21.Location = New System.Drawing.Point(11, 33)
        Me.LabelControl21.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl21.Name = "LabelControl21"
        Me.LabelControl21.Size = New System.Drawing.Size(57, 16)
        Me.LabelControl21.TabIndex = 0
        Me.LabelControl21.Text = "Id Empresa:"
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(119, 30)
        Me.tEmpresa.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tEmpresa.Properties.Appearance.Options.UseFont = True
        Me.tEmpresa.Size = New System.Drawing.Size(56, 22)
        Me.tEmpresa.TabIndex = 1
        '
        'LabelControl17
        '
        Me.LabelControl17.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl17.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl17.Appearance.Options.UseFont = True
        Me.LabelControl17.Appearance.Options.UseForeColor = True
        Me.LabelControl17.Location = New System.Drawing.Point(11, 116)
        Me.LabelControl17.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(36, 16)
        Me.LabelControl17.TabIndex = 9
        Me.LabelControl17.Text = "Fecha: "
        '
        'deFecha
        '
        Me.deFecha.EditValue = Nothing
        Me.deFecha.Location = New System.Drawing.Point(119, 113)
        Me.deFecha.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.deFecha.Name = "deFecha"
        Me.deFecha.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deFecha.Properties.Appearance.Options.UseFont = True
        Me.deFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFecha.Size = New System.Drawing.Size(130, 22)
        Me.deFecha.TabIndex = 10
        '
        'LabelControl20
        '
        Me.LabelControl20.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl20.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl20.Appearance.Options.UseFont = True
        Me.LabelControl20.Appearance.Options.UseForeColor = True
        Me.LabelControl20.Location = New System.Drawing.Point(306, 116)
        Me.LabelControl20.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(48, 16)
        Me.LabelControl20.TabIndex = 11
        Me.LabelControl20.Text = "TC Oficial:"
        '
        'tTC
        '
        Me.tTC.Location = New System.Drawing.Point(358, 113)
        Me.tTC.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.tTC.Name = "tTC"
        Me.tTC.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tTC.Properties.Appearance.Options.UseFont = True
        Me.tTC.Properties.Appearance.Options.UseTextOptions = True
        Me.tTC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tTC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tTC.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tTC.Properties.Mask.EditMask = "n4"
        Me.tTC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tTC.Properties.ReadOnly = True
        Me.tTC.Size = New System.Drawing.Size(130, 22)
        Me.tTC.TabIndex = 12
        '
        'xtcFormulario
        '
        Me.xtcFormulario.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcFormulario.Location = New System.Drawing.Point(0, 0)
        Me.xtcFormulario.Name = "xtcFormulario"
        Me.xtcFormulario.SelectedTabPage = Me.xtpDatos
        Me.xtcFormulario.Size = New System.Drawing.Size(1162, 555)
        Me.xtcFormulario.TabIndex = 0
        Me.xtcFormulario.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.xtpDatos, Me.xtpDetalle})
        '
        'xtpDatos
        '
        Me.xtpDatos.Controls.Add(Me.gcDatos)
        Me.xtpDatos.Controls.Add(Me.wuiBotones)
        Me.xtpDatos.Controls.Add(Me.group)
        Me.xtpDatos.Name = "xtpDatos"
        Me.xtpDatos.Size = New System.Drawing.Size(1156, 527)
        Me.xtpDatos.Text = "Datos"
        '
        'wuiBotones
        '
        Me.wuiBotones.AppearanceButton.Hovered.BackColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Hovered.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseBackColor = True
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseForeColor = True
        Me.wuiBotones.AppearanceButton.Pressed.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseBackColor = True
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseForeColor = True
        Me.wuiBotones.BackColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer))
        WindowsUIButtonImageOptions1.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions2.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions2.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions3.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions3.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions4.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions4.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions5.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions5.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions6.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions6.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions7.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions7.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions8.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions8.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.wuiBotones.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Actualizar", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Actualizar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Crear", True, WindowsUIButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Crear", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Borrar", True, WindowsUIButtonImageOptions3, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Borrar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Contabilizar", True, WindowsUIButtonImageOptions4, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Contabilizar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Descontabilizar", True, WindowsUIButtonImageOptions5, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Descontabilizar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Imprimir", True, WindowsUIButtonImageOptions6, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Imprimir", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Impresión Individual", True, WindowsUIButtonImageOptions7, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Impresión Individual", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Regresar", True, WindowsUIButtonImageOptions8, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Regresar", -1, False)})
        Me.wuiBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.wuiBotones.EnableImageTransparency = True
        Me.wuiBotones.ForeColor = System.Drawing.Color.White
        Me.wuiBotones.Location = New System.Drawing.Point(0, 467)
        Me.wuiBotones.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.wuiBotones.MaximumSize = New System.Drawing.Size(0, 60)
        Me.wuiBotones.MinimumSize = New System.Drawing.Size(60, 60)
        Me.wuiBotones.Name = "wuiBotones"
        Me.wuiBotones.Size = New System.Drawing.Size(1156, 60)
        Me.wuiBotones.TabIndex = 10
        Me.wuiBotones.Text = "windowsUIButtonPanelMain"
        '
        'group
        '
        Me.group.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.group.AppearanceCaption.ForeColor = System.Drawing.Color.Navy
        Me.group.AppearanceCaption.Options.UseFont = True
        Me.group.AppearanceCaption.Options.UseForeColor = True
        Me.group.Controls.Add(Me.LabelControl2)
        Me.group.Controls.Add(Me.deFF)
        Me.group.Controls.Add(Me.LabelControl1)
        Me.group.Controls.Add(Me.deFI)
        Me.group.Dock = System.Windows.Forms.DockStyle.Top
        Me.group.Location = New System.Drawing.Point(0, 0)
        Me.group.Name = "group"
        Me.group.Size = New System.Drawing.Size(1156, 81)
        Me.group.TabIndex = 8
        Me.group.Text = "Buscar por rango de Fechas"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(181, 31)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(51, 16)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Fecha Fin:"
        '
        'deFF
        '
        Me.deFF.EditValue = Nothing
        Me.deFF.Location = New System.Drawing.Point(181, 53)
        Me.deFF.Name = "deFF"
        Me.deFF.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.deFF.Properties.Appearance.Options.UseFont = True
        Me.deFF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFF.Size = New System.Drawing.Size(165, 22)
        Me.deFF.TabIndex = 2
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(11, 31)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(60, 16)
        Me.LabelControl1.TabIndex = 1
        Me.LabelControl1.Text = "Fecha Inicio:"
        '
        'deFI
        '
        Me.deFI.EditValue = Nothing
        Me.deFI.Location = New System.Drawing.Point(11, 53)
        Me.deFI.Name = "deFI"
        Me.deFI.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.deFI.Properties.Appearance.Options.UseFont = True
        Me.deFI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFI.Size = New System.Drawing.Size(165, 22)
        Me.deFI.TabIndex = 0
        '
        'xtpDetalle
        '
        Me.xtpDetalle.Controls.Add(Me.GroupControl2)
        Me.xtpDetalle.Name = "xtpDetalle"
        Me.xtpDetalle.Size = New System.Drawing.Size(1156, 527)
        Me.xtpDetalle.Text = "Detalle de Registros"
        '
        'xfNotaCreditoClientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1162, 555)
        Me.Controls.Add(Me.xtcFormulario)
        Me.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Name = "xfNotaCreditoClientes"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pantalla de Elaboración de Notas de Crédito"
        Me.TopMost = True
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueProveedor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevProveedor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritbtnProductos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritgTotalCordobas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritTotalDolares, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritPagoActualC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritPagoActualD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcValores, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcValores.ResumeLayout(False)
        Me.gcValores.PerformLayout()
        CType(Me.gluePuntoVenta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevPuntoVenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueTipoNC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevTipoNC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tNoNC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teRazonSocial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xtcFormulario, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtcFormulario.ResumeLayout(False)
        Me.xtpDatos.ResumeLayout(False)
        CType(Me.group, System.ComponentModel.ISupportInitialize).EndInit()
        Me.group.ResumeLayout(False)
        Me.group.PerformLayout()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtpDetalle.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcValores As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl17 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tTC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueProveedor As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevProveedor As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ritgTotalCordobas As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritTotalDolares As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritPagoActualC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritPagoActualD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents teRazonSocial As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl21 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents xtcFormulario As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents xtpDatos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents xtpDetalle As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gcDatos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gvDatos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents group As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFF As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tNoNC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueTipoNC As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevTipoNC As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents teDescripcion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents riglueCC As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevCC As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gluePuntoVenta As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevPuntoVenta As DevExpress.XtraGrid.Views.Grid.GridView
    Private WithEvents wuiBotones As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents ritbtnProductos As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents gcIdFactura As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcNoFactura As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcFecha As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcTipoCambio As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcTipoFactura As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcDiasCredito As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcFechaVencimiento As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcDescripcion As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcMoneda As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcSaldoCordobas As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcSaldoDolares As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcAPacarC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcAPagarD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcCentroCosto As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcAccion As DevExpress.XtraGrid.Columns.GridColumn
End Class
