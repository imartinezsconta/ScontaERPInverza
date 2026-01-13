<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfAplicarAnticiposProveedores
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
        Me.components = New System.ComponentModel.Container()
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfAplicarAnticiposProveedores))
        Me.gvDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.glueProveedor = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevProveedor = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.sbAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ritgTotalCordobas = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritTotalDolares = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritPagoActualC = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritPagoActualD = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.gcValores = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.tMontoGD = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.tMontoGC = New DevExpress.XtraEditors.TextEdit()
        Me.teRazonSocial = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl21 = New DevExpress.XtraEditors.LabelControl()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl17 = New DevExpress.XtraEditors.LabelControl()
        Me.deFecha = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl()
        Me.tTC = New DevExpress.XtraEditors.TextEdit()
        Me.xtcFormulario = New DevExpress.XtraTab.XtraTabControl()
        Me.xtpDatos = New DevExpress.XtraTab.XtraTabPage()
        Me.group = New DevExpress.XtraEditors.GroupControl()
        Me.sbEliminar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCrear = New DevExpress.XtraEditors.SimpleButton()
        Me.sbRegresarMP = New DevExpress.XtraEditors.SimpleButton()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCargar = New DevExpress.XtraEditors.SimpleButton()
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
        CType(Me.ritgTotalCordobas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritTotalDolares, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritPagoActualC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritPagoActualD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcValores, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcValores.SuspendLayout()
        CType(Me.tMontoGD.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tMontoGC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.gcDatos.Location = New System.Drawing.Point(0, 66)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.Size = New System.Drawing.Size(1089, 358)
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
        Me.LabelControl5.Size = New System.Drawing.Size(104, 16)
        Me.LabelControl5.TabIndex = 3
        Me.LabelControl5.Text = "Seleccione el Anticipo:"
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
        Me.sbAceptar.TabIndex = 11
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
        Me.sbSalir.TabIndex = 12
        Me.sbSalir.Text = "Salir"
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.Controls.Add(Me.gcRegistros)
        Me.GroupControl2.Controls.Add(Me.gcValores)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1089, 424)
        Me.GroupControl2.TabIndex = 0
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.gcRegistros.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcRegistros.Location = New System.Drawing.Point(2, 147)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritgTotalCordobas, Me.ritTotalDolares, Me.ritPagoActualC, Me.ritPagoActualD})
        Me.gcRegistros.Size = New System.Drawing.Size(1085, 275)
        Me.gcRegistros.TabIndex = 1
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
        Me.gvRegistros.GridControl = Me.gcRegistros
        Me.gvRegistros.Name = "gvRegistros"
        Me.gvRegistros.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvRegistros.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvRegistros.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.Click
        Me.gvRegistros.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.ShowFooter = True
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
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
        'gcValores
        '
        Me.gcValores.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcValores.AppearanceCaption.Options.UseFont = True
        Me.gcValores.Controls.Add(Me.LabelControl4)
        Me.gcValores.Controls.Add(Me.tMontoGD)
        Me.gcValores.Controls.Add(Me.LabelControl3)
        Me.gcValores.Controls.Add(Me.tMontoGC)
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
        Me.gcValores.Size = New System.Drawing.Size(1085, 124)
        Me.gcValores.TabIndex = 0
        Me.gcValores.Text = "Aplicación de Anticipos por Proveedor"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(724, 88)
        Me.LabelControl4.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(64, 16)
        Me.LabelControl4.TabIndex = 15
        Me.LabelControl4.Text = "Monto USD$:"
        '
        'tMontoGD
        '
        Me.tMontoGD.Location = New System.Drawing.Point(792, 86)
        Me.tMontoGD.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.tMontoGD.Name = "tMontoGD"
        Me.tMontoGD.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tMontoGD.Properties.Appearance.Options.UseFont = True
        Me.tMontoGD.Properties.Appearance.Options.UseTextOptions = True
        Me.tMontoGD.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tMontoGD.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tMontoGD.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tMontoGD.Properties.Mask.EditMask = "n2"
        Me.tMontoGD.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tMontoGD.Properties.ReadOnly = True
        Me.tMontoGD.Size = New System.Drawing.Size(140, 22)
        Me.tMontoGD.TabIndex = 16
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(505, 88)
        Me.LabelControl3.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(49, 16)
        Me.LabelControl3.TabIndex = 13
        Me.LabelControl3.Text = "Monto C$:"
        '
        'tMontoGC
        '
        Me.tMontoGC.Location = New System.Drawing.Point(558, 86)
        Me.tMontoGC.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.tMontoGC.Name = "tMontoGC"
        Me.tMontoGC.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tMontoGC.Properties.Appearance.Options.UseFont = True
        Me.tMontoGC.Properties.Appearance.Options.UseTextOptions = True
        Me.tMontoGC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tMontoGC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tMontoGC.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tMontoGC.Properties.Mask.EditMask = "n2"
        Me.tMontoGC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tMontoGC.Properties.ReadOnly = True
        Me.tMontoGC.Size = New System.Drawing.Size(148, 22)
        Me.tMontoGC.TabIndex = 14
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
        Me.LabelControl17.Location = New System.Drawing.Point(10, 89)
        Me.LabelControl17.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(36, 16)
        Me.LabelControl17.TabIndex = 5
        Me.LabelControl17.Text = "Fecha: "
        '
        'deFecha
        '
        Me.deFecha.EditValue = Nothing
        Me.deFecha.Location = New System.Drawing.Point(118, 86)
        Me.deFecha.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.deFecha.Name = "deFecha"
        Me.deFecha.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deFecha.Properties.Appearance.Options.UseFont = True
        Me.deFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFecha.Size = New System.Drawing.Size(130, 22)
        Me.deFecha.TabIndex = 6
        '
        'LabelControl20
        '
        Me.LabelControl20.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl20.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl20.Appearance.Options.UseFont = True
        Me.LabelControl20.Appearance.Options.UseForeColor = True
        Me.LabelControl20.Location = New System.Drawing.Point(292, 88)
        Me.LabelControl20.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(60, 16)
        Me.LabelControl20.TabIndex = 7
        Me.LabelControl20.Text = "TC Paralelo:"
        '
        'tTC
        '
        Me.tTC.Location = New System.Drawing.Point(356, 85)
        Me.tTC.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.tTC.Name = "tTC"
        Me.tTC.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tTC.Properties.Appearance.Options.UseFont = True
        Me.tTC.Properties.Appearance.Options.UseTextOptions = True
        Me.tTC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tTC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tTC.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tTC.Properties.DisplayFormat.FormatString = "n8"
        Me.tTC.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.tTC.Properties.EditFormat.FormatString = "n8"
        Me.tTC.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.tTC.Properties.Mask.EditMask = "n8"
        Me.tTC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tTC.Size = New System.Drawing.Size(130, 22)
        Me.tTC.TabIndex = 8
        '
        'xtcFormulario
        '
        Me.xtcFormulario.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcFormulario.Location = New System.Drawing.Point(0, 0)
        Me.xtcFormulario.Name = "xtcFormulario"
        Me.xtcFormulario.SelectedTabPage = Me.xtpDatos
        Me.xtcFormulario.Size = New System.Drawing.Size(1095, 452)
        Me.xtcFormulario.TabIndex = 1
        Me.xtcFormulario.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.xtpDatos, Me.xtpDetalle})
        '
        'xtpDatos
        '
        Me.xtpDatos.Controls.Add(Me.gcDatos)
        Me.xtpDatos.Controls.Add(Me.group)
        Me.xtpDatos.Name = "xtpDatos"
        Me.xtpDatos.Size = New System.Drawing.Size(1089, 424)
        Me.xtpDatos.Text = "Datos"
        '
        'group
        '
        Me.group.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.group.AppearanceCaption.ForeColor = System.Drawing.Color.Navy
        Me.group.AppearanceCaption.Options.UseFont = True
        Me.group.AppearanceCaption.Options.UseForeColor = True
        Me.group.Controls.Add(Me.sbEliminar)
        Me.group.Controls.Add(Me.sbCrear)
        Me.group.Controls.Add(Me.sbRegresarMP)
        Me.group.Controls.Add(Me.sbImprimir)
        Me.group.Controls.Add(Me.sbCargar)
        Me.group.Controls.Add(Me.LabelControl2)
        Me.group.Controls.Add(Me.deFF)
        Me.group.Controls.Add(Me.LabelControl1)
        Me.group.Controls.Add(Me.deFI)
        Me.group.Dock = System.Windows.Forms.DockStyle.Top
        Me.group.Location = New System.Drawing.Point(0, 0)
        Me.group.Name = "group"
        Me.group.Size = New System.Drawing.Size(1089, 66)
        Me.group.TabIndex = 8
        Me.group.Text = "Buscar por rango de Fechas"
        '
        'sbEliminar
        '
        Me.sbEliminar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbEliminar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbEliminar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbEliminar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbEliminar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbEliminar.Appearance.Options.UseBackColor = True
        Me.sbEliminar.Appearance.Options.UseFont = True
        Me.sbEliminar.Appearance.Options.UseForeColor = True
        Me.sbEliminar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbEliminar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbEliminar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbEliminar.AppearanceHovered.Options.UseBackColor = True
        Me.sbEliminar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbEliminar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbEliminar.ImageOptions.Image = CType(resources.GetObject("sbEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbEliminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbEliminar.Location = New System.Drawing.Point(579, 25)
        Me.sbEliminar.Name = "sbEliminar"
        Me.sbEliminar.Size = New System.Drawing.Size(90, 37)
        Me.sbEliminar.TabIndex = 94
        Me.sbEliminar.Text = "Borrar"
        '
        'sbCrear
        '
        Me.sbCrear.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCrear.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCrear.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbCrear.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbCrear.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCrear.Appearance.Options.UseBackColor = True
        Me.sbCrear.Appearance.Options.UseFont = True
        Me.sbCrear.Appearance.Options.UseForeColor = True
        Me.sbCrear.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCrear.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCrear.AppearanceHovered.Options.UseBackColor = True
        Me.sbCrear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCrear.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCrear.ImageOptions.Image = CType(resources.GetObject("sbCrear.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCrear.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCrear.Location = New System.Drawing.Point(484, 25)
        Me.sbCrear.Name = "sbCrear"
        Me.sbCrear.Size = New System.Drawing.Size(89, 37)
        Me.sbCrear.TabIndex = 92
        Me.sbCrear.Text = "Crear"
        '
        'sbRegresarMP
        '
        Me.sbRegresarMP.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbRegresarMP.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbRegresarMP.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbRegresarMP.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbRegresarMP.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbRegresarMP.Appearance.Options.UseBackColor = True
        Me.sbRegresarMP.Appearance.Options.UseFont = True
        Me.sbRegresarMP.Appearance.Options.UseForeColor = True
        Me.sbRegresarMP.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbRegresarMP.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbRegresarMP.AppearanceHovered.Options.UseBackColor = True
        Me.sbRegresarMP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbRegresarMP.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbRegresarMP.ImageOptions.Image = CType(resources.GetObject("sbRegresarMP.ImageOptions.Image"), System.Drawing.Image)
        Me.sbRegresarMP.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbRegresarMP.Location = New System.Drawing.Point(675, 25)
        Me.sbRegresarMP.Name = "sbRegresarMP"
        Me.sbRegresarMP.Size = New System.Drawing.Size(122, 37)
        Me.sbRegresarMP.TabIndex = 90
        Me.sbRegresarMP.Text = "Regresar"
        '
        'sbImprimir
        '
        Me.sbImprimir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbImprimir.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbImprimir.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbImprimir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.Appearance.Options.UseBackColor = True
        Me.sbImprimir.Appearance.Options.UseFont = True
        Me.sbImprimir.Appearance.Options.UseForeColor = True
        Me.sbImprimir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbImprimir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.AppearanceHovered.Options.UseBackColor = True
        Me.sbImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbImprimir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbImprimir.ImageOptions.Image = CType(resources.GetObject("sbImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbImprimir.Location = New System.Drawing.Point(803, 25)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(108, 37)
        Me.sbImprimir.TabIndex = 88
        Me.sbImprimir.Text = "Imprimir"
        Me.sbImprimir.Visible = False
        '
        'sbCargar
        '
        Me.sbCargar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCargar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCargar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbCargar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbCargar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCargar.Appearance.Options.UseBackColor = True
        Me.sbCargar.Appearance.Options.UseFont = True
        Me.sbCargar.Appearance.Options.UseForeColor = True
        Me.sbCargar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCargar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCargar.AppearanceHovered.Options.UseBackColor = True
        Me.sbCargar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCargar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCargar.ImageOptions.Image = CType(resources.GetObject("sbCargar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCargar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCargar.Location = New System.Drawing.Point(439, 24)
        Me.sbCargar.Name = "sbCargar"
        Me.sbCargar.Size = New System.Drawing.Size(39, 37)
        Me.sbCargar.TabIndex = 87
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(221, 36)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(51, 16)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Fecha Fin:"
        '
        'deFF
        '
        Me.deFF.EditValue = Nothing
        Me.deFF.Location = New System.Drawing.Point(278, 33)
        Me.deFF.Name = "deFF"
        Me.deFF.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.deFF.Properties.Appearance.Options.UseFont = True
        Me.deFF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFF.Size = New System.Drawing.Size(120, 22)
        Me.deFF.TabIndex = 2
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(11, 36)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(60, 16)
        Me.LabelControl1.TabIndex = 1
        Me.LabelControl1.Text = "Fecha Inicio:"
        '
        'deFI
        '
        Me.deFI.EditValue = Nothing
        Me.deFI.Location = New System.Drawing.Point(77, 33)
        Me.deFI.Name = "deFI"
        Me.deFI.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!)
        Me.deFI.Properties.Appearance.Options.UseFont = True
        Me.deFI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFI.Size = New System.Drawing.Size(120, 22)
        Me.deFI.TabIndex = 0
        '
        'xtpDetalle
        '
        Me.xtpDetalle.Controls.Add(Me.GroupControl2)
        Me.xtpDetalle.Name = "xtpDetalle"
        Me.xtpDetalle.Size = New System.Drawing.Size(1089, 424)
        Me.xtpDetalle.Text = "Detalle de Registros"
        '
        'xfAplicarAnticiposProveedores
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1095, 452)
        Me.Controls.Add(Me.xtcFormulario)
        Me.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Name = "xfAplicarAnticiposProveedores"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Aplicación de Anticipos a Proveedores"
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
        CType(Me.ritgTotalCordobas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritTotalDolares, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritPagoActualC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritPagoActualD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcValores, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcValores.ResumeLayout(False)
        Me.gcValores.PerformLayout()
        CType(Me.tMontoGD.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tMontoGC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents sbCrear As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbRegresarMP As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCargar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFF As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents sbEliminar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tMontoGD As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tMontoGC As DevExpress.XtraEditors.TextEdit
End Class
