<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfSelectFacturasPagarRet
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfSelectFacturasPagarRet))
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.glueCliente = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCliente = New DevExpress.XtraGrid.Views.Grid.GridView()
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
        Me.teReferencia = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.sbProveedor = New DevExpress.XtraEditors.SimpleButton()
        Me.glueRet = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevRet = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.teIdROC = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.tROC = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.ceME = New DevExpress.XtraEditors.CheckEdit()
        Me.glueFormaPago = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevFormaPago = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.glueCaja = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCaja = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl17 = New DevExpress.XtraEditors.LabelControl()
        Me.tTCP = New DevExpress.XtraEditors.TextEdit()
        Me.deFecha = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl()
        Me.tTC = New DevExpress.XtraEditors.TextEdit()
        CType(Me.glueCliente.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCliente, System.ComponentModel.ISupportInitialize).BeginInit()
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
        CType(Me.teReferencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueRet.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevRet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdROC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tROC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ceME.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueFormaPago.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevFormaPago, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCaja.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCaja, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tTCP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(10, 28)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(115, 15)
        Me.LabelControl5.TabIndex = 0
        Me.LabelControl5.Text = "Seleccione el Cliente:"
        '
        'glueCliente
        '
        Me.glueCliente.Location = New System.Drawing.Point(142, 23)
        Me.glueCliente.Name = "glueCliente"
        Me.glueCliente.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!)
        Me.glueCliente.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.glueCliente.Properties.Appearance.Options.UseFont = True
        Me.glueCliente.Properties.Appearance.Options.UseForeColor = True
        Me.glueCliente.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCliente.Properties.PopupView = Me.gluevCliente
        Me.glueCliente.Size = New System.Drawing.Size(310, 24)
        Me.glueCliente.TabIndex = 1
        '
        'gluevCliente
        '
        Me.gluevCliente.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCliente.Name = "gluevCliente"
        Me.gluevCliente.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCliente.OptionsView.ShowGroupPanel = False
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
        Me.sbAceptar.Location = New System.Drawing.Point(964, 31)
        Me.sbAceptar.Name = "sbAceptar"
        Me.sbAceptar.Size = New System.Drawing.Size(112, 37)
        Me.sbAceptar.TabIndex = 8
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
        Me.sbSalir.Location = New System.Drawing.Point(964, 74)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 9
        Me.sbSalir.Text = "Salir"
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.gcRegistros)
        Me.GroupControl2.Controls.Add(Me.gcValores)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1090, 472)
        Me.GroupControl2.TabIndex = 0
        Me.GroupControl2.Text = "Detalle de Registro de Información de la Retención Aplicada a las Facturas "
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Font = New System.Drawing.Font("Cambria", 8.0!)
        Me.gcRegistros.Location = New System.Drawing.Point(2, 197)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritgTotalCordobas, Me.ritTotalDolares, Me.ritPagoActualC, Me.ritPagoActualD})
        Me.gcRegistros.Size = New System.Drawing.Size(1086, 273)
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
        Me.gcValores.Controls.Add(Me.teReferencia)
        Me.gcValores.Controls.Add(Me.LabelControl6)
        Me.gcValores.Controls.Add(Me.sbProveedor)
        Me.gcValores.Controls.Add(Me.glueRet)
        Me.gcValores.Controls.Add(Me.LabelControl9)
        Me.gcValores.Controls.Add(Me.teIdROC)
        Me.gcValores.Controls.Add(Me.LabelControl4)
        Me.gcValores.Controls.Add(Me.tROC)
        Me.gcValores.Controls.Add(Me.LabelControl8)
        Me.gcValores.Controls.Add(Me.LabelControl3)
        Me.gcValores.Controls.Add(Me.ceME)
        Me.gcValores.Controls.Add(Me.glueFormaPago)
        Me.gcValores.Controls.Add(Me.LabelControl2)
        Me.gcValores.Controls.Add(Me.glueCaja)
        Me.gcValores.Controls.Add(Me.LabelControl1)
        Me.gcValores.Controls.Add(Me.sbSalir)
        Me.gcValores.Controls.Add(Me.sbAceptar)
        Me.gcValores.Controls.Add(Me.glueCliente)
        Me.gcValores.Controls.Add(Me.LabelControl5)
        Me.gcValores.Controls.Add(Me.LabelControl11)
        Me.gcValores.Controls.Add(Me.LabelControl17)
        Me.gcValores.Controls.Add(Me.tTCP)
        Me.gcValores.Controls.Add(Me.deFecha)
        Me.gcValores.Controls.Add(Me.LabelControl20)
        Me.gcValores.Controls.Add(Me.tTC)
        Me.gcValores.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcValores.Location = New System.Drawing.Point(2, 20)
        Me.gcValores.Name = "gcValores"
        Me.gcValores.Size = New System.Drawing.Size(1086, 177)
        Me.gcValores.TabIndex = 0
        Me.gcValores.Text = "Valor de la Transacción"
        '
        'teReferencia
        '
        Me.teReferencia.Location = New System.Drawing.Point(142, 143)
        Me.teReferencia.Name = "teReferencia"
        Me.teReferencia.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teReferencia.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teReferencia.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.teReferencia.Properties.Appearance.Options.UseBackColor = True
        Me.teReferencia.Properties.Appearance.Options.UseFont = True
        Me.teReferencia.Properties.Appearance.Options.UseForeColor = True
        Me.teReferencia.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teReferencia.Size = New System.Drawing.Size(310, 24)
        Me.teReferencia.TabIndex = 24
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(48, 147)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(80, 15)
        Me.LabelControl6.TabIndex = 23
        Me.LabelControl6.Text = "No Referencia:"
        '
        'sbProveedor
        '
        Me.sbProveedor.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbProveedor.Appearance.Options.UseFont = True
        Me.sbProveedor.ImageOptions.Image = CType(resources.GetObject("sbProveedor.ImageOptions.Image"), System.Drawing.Image)
        Me.sbProveedor.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.sbProveedor.Location = New System.Drawing.Point(728, 115)
        Me.sbProveedor.Name = "sbProveedor"
        Me.sbProveedor.Size = New System.Drawing.Size(21, 21)
        Me.sbProveedor.TabIndex = 22
        '
        'glueRet
        '
        Me.glueRet.Location = New System.Drawing.Point(142, 113)
        Me.glueRet.Name = "glueRet"
        Me.glueRet.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueRet.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.glueRet.Properties.Appearance.Options.UseFont = True
        Me.glueRet.Properties.Appearance.Options.UseForeColor = True
        Me.glueRet.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueRet.Properties.PopupView = Me.gluevRet
        Me.glueRet.Size = New System.Drawing.Size(580, 24)
        Me.glueRet.TabIndex = 21
        '
        'gluevRet
        '
        Me.gluevRet.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevRet.Name = "gluevRet"
        Me.gluevRet.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevRet.OptionsView.ShowGroupPanel = False
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.LabelControl9.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Appearance.Options.UseForeColor = True
        Me.LabelControl9.Location = New System.Drawing.Point(16, 118)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(109, 15)
        Me.LabelControl9.TabIndex = 20
        Me.LabelControl9.Text = "Retención Aplicada:"
        '
        'teIdROC
        '
        Me.teIdROC.Location = New System.Drawing.Point(808, 26)
        Me.teIdROC.Name = "teIdROC"
        Me.teIdROC.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teIdROC.Properties.Appearance.Options.UseFont = True
        Me.teIdROC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teIdROC.Properties.ReadOnly = True
        Me.teIdROC.Size = New System.Drawing.Size(128, 20)
        Me.teIdROC.TabIndex = 19
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(766, 29)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(38, 13)
        Me.LabelControl4.TabIndex = 18
        Me.LabelControl4.Text = "Id ROC:"
        '
        'tROC
        '
        Me.tROC.Location = New System.Drawing.Point(808, 52)
        Me.tROC.Name = "tROC"
        Me.tROC.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tROC.Properties.Appearance.Options.UseFont = True
        Me.tROC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tROC.Size = New System.Drawing.Size(128, 20)
        Me.tROC.TabIndex = 17
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(766, 55)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl8.TabIndex = 16
        Me.LabelControl8.Text = "# ROC:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(465, 55)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(88, 13)
        Me.LabelControl3.TabIndex = 14
        Me.LabelControl3.Text = "Moneda de Pago: "
        '
        'ceME
        '
        Me.ceME.Location = New System.Drawing.Point(559, 52)
        Me.ceME.Name = "ceME"
        Me.ceME.Properties.Caption = "Vacío = C$ - Marcado = USD$"
        Me.ceME.Size = New System.Drawing.Size(175, 19)
        Me.ceME.TabIndex = 15
        '
        'glueFormaPago
        '
        Me.glueFormaPago.Location = New System.Drawing.Point(142, 83)
        Me.glueFormaPago.Name = "glueFormaPago"
        Me.glueFormaPago.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!)
        Me.glueFormaPago.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.glueFormaPago.Properties.Appearance.Options.UseFont = True
        Me.glueFormaPago.Properties.Appearance.Options.UseForeColor = True
        Me.glueFormaPago.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueFormaPago.Properties.PopupView = Me.gluevFormaPago
        Me.glueFormaPago.Size = New System.Drawing.Size(310, 24)
        Me.glueFormaPago.TabIndex = 13
        '
        'gluevFormaPago
        '
        Me.gluevFormaPago.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevFormaPago.Name = "gluevFormaPago"
        Me.gluevFormaPago.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevFormaPago.OptionsView.ShowGroupPanel = False
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(43, 88)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(84, 15)
        Me.LabelControl2.TabIndex = 12
        Me.LabelControl2.Text = "Forma de Pago:"
        '
        'glueCaja
        '
        Me.glueCaja.Location = New System.Drawing.Point(142, 53)
        Me.glueCaja.Name = "glueCaja"
        Me.glueCaja.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!)
        Me.glueCaja.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.glueCaja.Properties.Appearance.Options.UseFont = True
        Me.glueCaja.Properties.Appearance.Options.UseForeColor = True
        Me.glueCaja.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCaja.Properties.PopupView = Me.gluevCaja
        Me.glueCaja.Size = New System.Drawing.Size(310, 24)
        Me.glueCaja.TabIndex = 11
        '
        'gluevCaja
        '
        Me.gluevCaja.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCaja.Name = "gluevCaja"
        Me.gluevCaja.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCaja.OptionsView.ShowGroupPanel = False
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(27, 58)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(99, 15)
        Me.LabelControl1.TabIndex = 10
        Me.LabelControl1.Text = "Seleccione la Caja:"
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Location = New System.Drawing.Point(744, 81)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl11.TabIndex = 6
        Me.LabelControl11.Text = "TC Paralelo:"
        '
        'LabelControl17
        '
        Me.LabelControl17.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl17.Appearance.Options.UseFont = True
        Me.LabelControl17.Location = New System.Drawing.Point(517, 30)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl17.TabIndex = 2
        Me.LabelControl17.Text = "Fecha: "
        '
        'tTCP
        '
        Me.tTCP.Location = New System.Drawing.Point(808, 78)
        Me.tTCP.Name = "tTCP"
        Me.tTCP.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tTCP.Properties.Appearance.Options.UseFont = True
        Me.tTCP.Properties.Appearance.Options.UseTextOptions = True
        Me.tTCP.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tTCP.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tTCP.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tTCP.Properties.Mask.EditMask = "n4"
        Me.tTCP.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tTCP.Size = New System.Drawing.Size(128, 20)
        Me.tTCP.TabIndex = 7
        '
        'deFecha
        '
        Me.deFecha.EditValue = Nothing
        Me.deFecha.Location = New System.Drawing.Point(559, 26)
        Me.deFecha.Name = "deFecha"
        Me.deFecha.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deFecha.Properties.Appearance.Options.UseFont = True
        Me.deFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.ReadOnly = True
        Me.deFecha.Size = New System.Drawing.Size(163, 20)
        Me.deFecha.TabIndex = 3
        '
        'LabelControl20
        '
        Me.LabelControl20.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl20.Appearance.Options.UseFont = True
        Me.LabelControl20.Location = New System.Drawing.Point(504, 80)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(49, 13)
        Me.LabelControl20.TabIndex = 4
        Me.LabelControl20.Text = "TC Oficial:"
        '
        'tTC
        '
        Me.tTC.Location = New System.Drawing.Point(559, 78)
        Me.tTC.Name = "tTC"
        Me.tTC.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tTC.Properties.Appearance.Options.UseFont = True
        Me.tTC.Properties.Appearance.Options.UseTextOptions = True
        Me.tTC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tTC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tTC.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tTC.Properties.Mask.EditMask = "n4"
        Me.tTC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tTC.Size = New System.Drawing.Size(163, 20)
        Me.tTC.TabIndex = 5
        '
        'xfSelectFacturasPagarRet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1090, 472)
        Me.Controls.Add(Me.GroupControl2)
        Me.MaximizeBox = False
        Me.Name = "xfSelectFacturasPagarRet"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Grabación de Retenciones Aplicadas en Ingresos por ROC"
        Me.TopMost = True
        CType(Me.glueCliente.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCliente, System.ComponentModel.ISupportInitialize).EndInit()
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
        CType(Me.teReferencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueRet.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevRet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdROC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tROC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ceME.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueFormaPago.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevFormaPago, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCaja.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCaja, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tTCP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcValores As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl17 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tTCP As DevExpress.XtraEditors.TextEdit
    Friend WithEvents deFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tTC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueCliente As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCliente As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ritgTotalCordobas As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritTotalDolares As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritPagoActualC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritPagoActualD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents glueCaja As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCaja As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueFormaPago As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevFormaPago As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ceME As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents tROC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teIdROC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbProveedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents glueRet As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevRet As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Public WithEvents teReferencia As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
End Class
