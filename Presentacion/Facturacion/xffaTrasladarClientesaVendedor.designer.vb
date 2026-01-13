<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xffaTrasladarClientesaVendedor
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xffaTrasladarClientesaVendedor))
        Me.tVendedor = New DevExpress.XtraEditors.TextEdit()
        Me.tIdVendedor = New DevExpress.XtraEditors.TextEdit()
        Me.sbDesmarcarTodo = New DevExpress.XtraEditors.SimpleButton()
        Me.sbMarcarTodo = New DevExpress.XtraEditors.SimpleButton()
        Me.sbListarClientes = New DevExpress.XtraEditors.SimpleButton()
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
        Me.riglueCentroCosto = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevCentroCosto = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcValores = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.glueVendedores = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevVendedores = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.tVendedor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdVendedor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritgTotalCordobas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritTotalDolares, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritPagoActualC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritPagoActualD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueCentroCosto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevCentroCosto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcValores, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcValores.SuspendLayout()
        CType(Me.glueVendedores.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevVendedores, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tVendedor
        '
        Me.tVendedor.Location = New System.Drawing.Point(231, 21)
        Me.tVendedor.Name = "tVendedor"
        Me.tVendedor.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tVendedor.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tVendedor.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tVendedor.Properties.Appearance.Options.UseBackColor = True
        Me.tVendedor.Properties.Appearance.Options.UseFont = True
        Me.tVendedor.Properties.Appearance.Options.UseForeColor = True
        Me.tVendedor.Properties.ReadOnly = True
        Me.tVendedor.Size = New System.Drawing.Size(511, 22)
        Me.tVendedor.TabIndex = 3
        '
        'tIdVendedor
        '
        Me.tIdVendedor.Location = New System.Drawing.Point(147, 21)
        Me.tIdVendedor.Name = "tIdVendedor"
        Me.tIdVendedor.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tIdVendedor.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tIdVendedor.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tIdVendedor.Properties.Appearance.Options.UseBackColor = True
        Me.tIdVendedor.Properties.Appearance.Options.UseFont = True
        Me.tIdVendedor.Properties.Appearance.Options.UseForeColor = True
        Me.tIdVendedor.Properties.ReadOnly = True
        Me.tIdVendedor.Size = New System.Drawing.Size(78, 22)
        Me.tIdVendedor.TabIndex = 4
        '
        'sbDesmarcarTodo
        '
        Me.sbDesmarcarTodo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbDesmarcarTodo.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbDesmarcarTodo.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbDesmarcarTodo.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbDesmarcarTodo.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbDesmarcarTodo.Appearance.Options.UseBackColor = True
        Me.sbDesmarcarTodo.Appearance.Options.UseFont = True
        Me.sbDesmarcarTodo.Appearance.Options.UseForeColor = True
        Me.sbDesmarcarTodo.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbDesmarcarTodo.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbDesmarcarTodo.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbDesmarcarTodo.AppearanceHovered.Options.UseBackColor = True
        Me.sbDesmarcarTodo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbDesmarcarTodo.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbDesmarcarTodo.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.hidedetail_32x32
        Me.sbDesmarcarTodo.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbDesmarcarTodo.Location = New System.Drawing.Point(280, 80)
        Me.sbDesmarcarTodo.Name = "sbDesmarcarTodo"
        Me.sbDesmarcarTodo.Size = New System.Drawing.Size(126, 30)
        Me.sbDesmarcarTodo.TabIndex = 17
        Me.sbDesmarcarTodo.Text = "Limpiar Todo"
        '
        'sbMarcarTodo
        '
        Me.sbMarcarTodo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbMarcarTodo.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbMarcarTodo.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbMarcarTodo.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbMarcarTodo.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbMarcarTodo.Appearance.Options.UseBackColor = True
        Me.sbMarcarTodo.Appearance.Options.UseFont = True
        Me.sbMarcarTodo.Appearance.Options.UseForeColor = True
        Me.sbMarcarTodo.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbMarcarTodo.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbMarcarTodo.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbMarcarTodo.AppearanceHovered.Options.UseBackColor = True
        Me.sbMarcarTodo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbMarcarTodo.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbMarcarTodo.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.grouprows_32x32
        Me.sbMarcarTodo.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbMarcarTodo.Location = New System.Drawing.Point(148, 80)
        Me.sbMarcarTodo.Name = "sbMarcarTodo"
        Me.sbMarcarTodo.Size = New System.Drawing.Size(126, 30)
        Me.sbMarcarTodo.TabIndex = 16
        Me.sbMarcarTodo.Text = "Marcar Todo"
        '
        'sbListarClientes
        '
        Me.sbListarClientes.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbListarClientes.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbListarClientes.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbListarClientes.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbListarClientes.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbListarClientes.Appearance.Options.UseBackColor = True
        Me.sbListarClientes.Appearance.Options.UseFont = True
        Me.sbListarClientes.Appearance.Options.UseForeColor = True
        Me.sbListarClientes.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbListarClientes.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbListarClientes.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbListarClientes.AppearanceHovered.Options.UseBackColor = True
        Me.sbListarClientes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbListarClientes.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbListarClientes.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.adateoccurring_32x32
        Me.sbListarClientes.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbListarClientes.Location = New System.Drawing.Point(11, 80)
        Me.sbListarClientes.Name = "sbListarClientes"
        Me.sbListarClientes.Size = New System.Drawing.Size(126, 30)
        Me.sbListarClientes.TabIndex = 15
        Me.sbListarClientes.Text = "Ver Clientes"
        '
        'sbAceptar
        '
        Me.sbAceptar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbAceptar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbAceptar.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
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
        Me.sbAceptar.Location = New System.Drawing.Point(412, 80)
        Me.sbAceptar.Name = "sbAceptar"
        Me.sbAceptar.Size = New System.Drawing.Size(126, 30)
        Me.sbAceptar.TabIndex = 11
        Me.sbAceptar.Text = "Actualizar"
        '
        'sbSalir
        '
        Me.sbSalir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbSalir.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.sbSalir.Location = New System.Drawing.Point(544, 80)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(126, 30)
        Me.sbSalir.TabIndex = 13
        Me.sbSalir.Text = "REGRESAR"
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.Controls.Add(Me.gcRegistros)
        Me.GroupControl2.Controls.Add(Me.gcValores)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1269, 563)
        Me.GroupControl2.TabIndex = 1
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.gcRegistros.Location = New System.Drawing.Point(2, 146)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritgTotalCordobas, Me.ritTotalDolares, Me.ritPagoActualC, Me.ritPagoActualD, Me.riglueCentroCosto})
        Me.gcRegistros.Size = New System.Drawing.Size(1265, 415)
        Me.gcRegistros.TabIndex = 1
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros})
        '
        'gvRegistros
        '
        Me.gvRegistros.Appearance.ColumnFilterButton.Font = New System.Drawing.Font("Cambria", 6.0!)
        Me.gvRegistros.Appearance.ColumnFilterButton.Options.UseFont = True
        Me.gvRegistros.Appearance.FooterPanel.Font = New System.Drawing.Font("Cambria", 8.0!)
        Me.gvRegistros.Appearance.FooterPanel.Options.UseFont = True
        Me.gvRegistros.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvRegistros.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvRegistros.Appearance.Row.Font = New System.Drawing.Font("Cambria", 8.0!)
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
        Me.gvRegistros.OptionsView.ShowAutoFilterRow = True
        Me.gvRegistros.OptionsView.ShowFooter = True
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
        '
        'ritgTotalCordobas
        '
        Me.ritgTotalCordobas.AllowMouseWheel = False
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
        Me.ritTotalDolares.AllowMouseWheel = False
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
        Me.ritPagoActualC.AllowMouseWheel = False
        Me.ritPagoActualC.AutoHeight = False
        Me.ritPagoActualC.Name = "ritPagoActualC"
        '
        'ritPagoActualD
        '
        Me.ritPagoActualD.AllowMouseWheel = False
        Me.ritPagoActualD.AutoHeight = False
        Me.ritPagoActualD.Name = "ritPagoActualD"
        '
        'riglueCentroCosto
        '
        Me.riglueCentroCosto.AutoHeight = False
        Me.riglueCentroCosto.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.riglueCentroCosto.Name = "riglueCentroCosto"
        Me.riglueCentroCosto.PopupView = Me.rigluevCentroCosto
        '
        'rigluevCentroCosto
        '
        Me.rigluevCentroCosto.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.rigluevCentroCosto.Name = "rigluevCentroCosto"
        Me.rigluevCentroCosto.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.rigluevCentroCosto.OptionsView.ShowAutoFilterRow = True
        Me.rigluevCentroCosto.OptionsView.ShowGroupPanel = False
        '
        'gcValores
        '
        Me.gcValores.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcValores.AppearanceCaption.Options.UseFont = True
        Me.gcValores.Controls.Add(Me.sbAceptar)
        Me.gcValores.Controls.Add(Me.sbListarClientes)
        Me.gcValores.Controls.Add(Me.LabelControl1)
        Me.gcValores.Controls.Add(Me.LabelControl6)
        Me.gcValores.Controls.Add(Me.glueVendedores)
        Me.gcValores.Controls.Add(Me.sbSalir)
        Me.gcValores.Controls.Add(Me.sbDesmarcarTodo)
        Me.gcValores.Controls.Add(Me.tIdVendedor)
        Me.gcValores.Controls.Add(Me.tVendedor)
        Me.gcValores.Controls.Add(Me.sbMarcarTodo)
        Me.gcValores.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcValores.Location = New System.Drawing.Point(2, 21)
        Me.gcValores.Name = "gcValores"
        Me.gcValores.Size = New System.Drawing.Size(1265, 125)
        Me.gcValores.TabIndex = 0
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(10, 24)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(103, 15)
        Me.LabelControl6.TabIndex = 69
        Me.LabelControl6.Text = "Vendedor destino:"
        '
        'glueVendedores
        '
        Me.glueVendedores.Location = New System.Drawing.Point(147, 49)
        Me.glueVendedores.Name = "glueVendedores"
        Me.glueVendedores.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueVendedores.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueVendedores.Properties.Appearance.Options.UseFont = True
        Me.glueVendedores.Properties.Appearance.Options.UseForeColor = True
        Me.glueVendedores.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueVendedores.Properties.PopupView = Me.gluevVendedores
        Me.glueVendedores.Size = New System.Drawing.Size(595, 22)
        Me.glueVendedores.TabIndex = 68
        '
        'gluevVendedores
        '
        Me.gluevVendedores.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevVendedores.Name = "gluevVendedores"
        Me.gluevVendedores.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevVendedores.OptionsView.ShowAutoFilterRow = True
        Me.gluevVendedores.OptionsView.ShowGroupPanel = False
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(10, 52)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(97, 15)
        Me.LabelControl1.TabIndex = 69
        Me.LabelControl1.Text = "Vendedor origen:"
        '
        'xffaTrasladarClientesaVendedor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1269, 563)
        Me.Controls.Add(Me.GroupControl2)
        Me.Name = "xffaTrasladarClientesaVendedor"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Traslado de Clientes a Vendedores"
        Me.TopMost = True
        CType(Me.tVendedor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdVendedor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritgTotalCordobas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritTotalDolares, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritPagoActualC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritPagoActualD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueCentroCosto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevCentroCosto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcValores, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcValores.ResumeLayout(False)
        Me.gcValores.PerformLayout()
        CType(Me.glueVendedores.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevVendedores, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents tVendedor As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tIdVendedor As DevExpress.XtraEditors.TextEdit
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcValores As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ritgTotalCordobas As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritTotalDolares As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritPagoActualC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritPagoActualD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents sbListarClientes As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbDesmarcarTodo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbMarcarTodo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents riglueCentroCosto As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevCentroCosto As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents glueVendedores As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevVendedores As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
End Class
