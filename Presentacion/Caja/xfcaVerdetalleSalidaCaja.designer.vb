<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfcaVerdetalleSalidaCaja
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
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ritgTotalCordobas = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritTotalDolares = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritPagoActualC = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritPagoActualD = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.gcValores = New DevExpress.XtraEditors.GroupControl()
        Me.lcInfo = New DevExpress.XtraLayout.LayoutControl()
        Me.teIdDocBanco = New DevExpress.XtraEditors.TextEdit()
        Me.teIdAsiento = New DevExpress.XtraEditors.TextEdit()
        Me.teSalidaCaja = New DevExpress.XtraEditors.TextEdit()
        Me.teNoCuento = New DevExpress.XtraEditors.TextEdit()
        Me.teIdCaja = New DevExpress.XtraEditors.TextEdit()
        Me.deFecha = New DevExpress.XtraEditors.DateEdit()
        Me.Root = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem3 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem5 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem4 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem6 = New DevExpress.XtraLayout.LayoutControlItem()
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
        CType(Me.lcInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.lcInfo.SuspendLayout()
        CType(Me.teIdDocBanco.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdAsiento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teSalidaCaja.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teNoCuento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdCaja.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Root, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem6, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Font = New System.Drawing.Font("Cambria", 8.0!)
        Me.gcRegistros.Location = New System.Drawing.Point(2, 150)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritgTotalCordobas, Me.ritTotalDolares, Me.ritPagoActualC, Me.ritPagoActualD})
        Me.gcRegistros.Size = New System.Drawing.Size(1086, 320)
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
        Me.gcValores.Controls.Add(Me.lcInfo)
        Me.gcValores.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcValores.Location = New System.Drawing.Point(2, 20)
        Me.gcValores.Name = "gcValores"
        Me.gcValores.Size = New System.Drawing.Size(1086, 130)
        Me.gcValores.TabIndex = 0
        Me.gcValores.Text = "Valor de la Transacción"
        '
        'lcInfo
        '
        Me.lcInfo.Controls.Add(Me.teIdDocBanco)
        Me.lcInfo.Controls.Add(Me.teIdAsiento)
        Me.lcInfo.Controls.Add(Me.teSalidaCaja)
        Me.lcInfo.Controls.Add(Me.teNoCuento)
        Me.lcInfo.Controls.Add(Me.teIdCaja)
        Me.lcInfo.Controls.Add(Me.deFecha)
        Me.lcInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lcInfo.Location = New System.Drawing.Point(2, 20)
        Me.lcInfo.Name = "lcInfo"
        Me.lcInfo.Root = Me.Root
        Me.lcInfo.Size = New System.Drawing.Size(1082, 108)
        Me.lcInfo.TabIndex = 25
        Me.lcInfo.Text = "LayoutControl1"
        '
        'teIdDocBanco
        '
        Me.teIdDocBanco.Location = New System.Drawing.Point(608, 40)
        Me.teIdDocBanco.Name = "teIdDocBanco"
        Me.teIdDocBanco.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!)
        Me.teIdDocBanco.Properties.Appearance.Options.UseFont = True
        Me.teIdDocBanco.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teIdDocBanco.Properties.ReadOnly = True
        Me.teIdDocBanco.Size = New System.Drawing.Size(462, 24)
        Me.teIdDocBanco.StyleController = Me.lcInfo
        Me.teIdDocBanco.TabIndex = 19
        '
        'teIdAsiento
        '
        Me.teIdAsiento.Location = New System.Drawing.Point(108, 68)
        Me.teIdAsiento.Name = "teIdAsiento"
        Me.teIdAsiento.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teIdAsiento.Properties.Appearance.Options.UseFont = True
        Me.teIdAsiento.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teIdAsiento.Properties.ReadOnly = True
        Me.teIdAsiento.Size = New System.Drawing.Size(400, 24)
        Me.teIdAsiento.StyleController = Me.lcInfo
        Me.teIdAsiento.TabIndex = 17
        '
        'teSalidaCaja
        '
        Me.teSalidaCaja.Location = New System.Drawing.Point(108, 12)
        Me.teSalidaCaja.Name = "teSalidaCaja"
        Me.teSalidaCaja.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.teSalidaCaja.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teSalidaCaja.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.teSalidaCaja.Properties.Appearance.Options.UseBackColor = True
        Me.teSalidaCaja.Properties.Appearance.Options.UseFont = True
        Me.teSalidaCaja.Properties.Appearance.Options.UseForeColor = True
        Me.teSalidaCaja.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teSalidaCaja.Properties.ReadOnly = True
        Me.teSalidaCaja.Size = New System.Drawing.Size(400, 24)
        Me.teSalidaCaja.StyleController = Me.lcInfo
        Me.teSalidaCaja.TabIndex = 24
        '
        'teNoCuento
        '
        Me.teNoCuento.Location = New System.Drawing.Point(608, 68)
        Me.teNoCuento.Name = "teNoCuento"
        Me.teNoCuento.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.teNoCuento.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teNoCuento.Properties.Appearance.Options.UseBackColor = True
        Me.teNoCuento.Properties.Appearance.Options.UseFont = True
        Me.teNoCuento.Properties.Appearance.Options.UseTextOptions = True
        Me.teNoCuento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teNoCuento.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teNoCuento.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.teNoCuento.Properties.ReadOnly = True
        Me.teNoCuento.Size = New System.Drawing.Size(462, 24)
        Me.teNoCuento.StyleController = Me.lcInfo
        Me.teNoCuento.TabIndex = 7
        '
        'teIdCaja
        '
        Me.teIdCaja.Location = New System.Drawing.Point(608, 12)
        Me.teIdCaja.Name = "teIdCaja"
        Me.teIdCaja.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teIdCaja.Properties.Appearance.Options.UseFont = True
        Me.teIdCaja.Properties.Appearance.Options.UseTextOptions = True
        Me.teIdCaja.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teIdCaja.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teIdCaja.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.teIdCaja.Properties.Mask.EditMask = "n4"
        Me.teIdCaja.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teIdCaja.Properties.ReadOnly = True
        Me.teIdCaja.Size = New System.Drawing.Size(462, 24)
        Me.teIdCaja.StyleController = Me.lcInfo
        Me.teIdCaja.TabIndex = 5
        '
        'deFecha
        '
        Me.deFecha.EditValue = Nothing
        Me.deFecha.Location = New System.Drawing.Point(108, 40)
        Me.deFecha.Name = "deFecha"
        Me.deFecha.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deFecha.Properties.Appearance.Options.UseFont = True
        Me.deFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.ReadOnly = True
        Me.deFecha.Size = New System.Drawing.Size(400, 24)
        Me.deFecha.StyleController = Me.lcInfo
        Me.deFecha.TabIndex = 3
        '
        'Root
        '
        Me.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.Root.GroupBordersVisible = False
        Me.Root.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.LayoutControlItem1, Me.LayoutControlItem3, Me.LayoutControlItem5, Me.LayoutControlItem2, Me.LayoutControlItem4, Me.LayoutControlItem6})
        Me.Root.Name = "Root"
        Me.Root.Size = New System.Drawing.Size(1082, 108)
        Me.Root.TextVisible = False
        '
        'LayoutControlItem1
        '
        Me.LayoutControlItem1.Control = Me.teSalidaCaja
        Me.LayoutControlItem1.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlItem1.Name = "LayoutControlItem1"
        Me.LayoutControlItem1.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem1.Size = New System.Drawing.Size(500, 28)
        Me.LayoutControlItem1.Text = "Id Salida Caja:"
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(90, 13)
        '
        'LayoutControlItem3
        '
        Me.LayoutControlItem3.Control = Me.deFecha
        Me.LayoutControlItem3.Location = New System.Drawing.Point(0, 28)
        Me.LayoutControlItem3.Name = "LayoutControlItem3"
        Me.LayoutControlItem3.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem3.Size = New System.Drawing.Size(500, 28)
        Me.LayoutControlItem3.Text = "Fecha:"
        Me.LayoutControlItem3.TextSize = New System.Drawing.Size(90, 13)
        '
        'LayoutControlItem5
        '
        Me.LayoutControlItem5.Control = Me.teIdAsiento
        Me.LayoutControlItem5.Location = New System.Drawing.Point(0, 56)
        Me.LayoutControlItem5.Name = "LayoutControlItem5"
        Me.LayoutControlItem5.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem5.Size = New System.Drawing.Size(500, 32)
        Me.LayoutControlItem5.Text = "Asiento Contable:"
        Me.LayoutControlItem5.TextSize = New System.Drawing.Size(90, 13)
        '
        'LayoutControlItem2
        '
        Me.LayoutControlItem2.Control = Me.teIdCaja
        Me.LayoutControlItem2.Location = New System.Drawing.Point(500, 0)
        Me.LayoutControlItem2.Name = "LayoutControlItem2"
        Me.LayoutControlItem2.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem2.Size = New System.Drawing.Size(562, 28)
        Me.LayoutControlItem2.Text = "Id Caja:"
        Me.LayoutControlItem2.TextSize = New System.Drawing.Size(90, 13)
        '
        'LayoutControlItem4
        '
        Me.LayoutControlItem4.Control = Me.teIdDocBanco
        Me.LayoutControlItem4.Location = New System.Drawing.Point(500, 28)
        Me.LayoutControlItem4.Name = "LayoutControlItem4"
        Me.LayoutControlItem4.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem4.Size = New System.Drawing.Size(562, 28)
        Me.LayoutControlItem4.Text = "Documento Banco:"
        Me.LayoutControlItem4.TextSize = New System.Drawing.Size(90, 13)
        '
        'LayoutControlItem6
        '
        Me.LayoutControlItem6.Control = Me.teNoCuento
        Me.LayoutControlItem6.Location = New System.Drawing.Point(500, 56)
        Me.LayoutControlItem6.Name = "LayoutControlItem6"
        Me.LayoutControlItem6.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem6.Size = New System.Drawing.Size(562, 32)
        Me.LayoutControlItem6.Text = "Cuenta Banco:"
        Me.LayoutControlItem6.TextSize = New System.Drawing.Size(90, 13)
        '
        'xfcaVerdetalleSalidaCaja
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1090, 472)
        Me.Controls.Add(Me.GroupControl2)
        Me.MaximizeBox = False
        Me.Name = "xfcaVerdetalleSalidaCaja"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Visualización del detalle de salida de caja"
        Me.TopMost = True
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
        CType(Me.lcInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.lcInfo.ResumeLayout(False)
        CType(Me.teIdDocBanco.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdAsiento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teSalidaCaja.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teNoCuento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdCaja.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Root, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem6, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcValores As DevExpress.XtraEditors.GroupControl
    Friend WithEvents teNoCuento As DevExpress.XtraEditors.TextEdit
    Friend WithEvents deFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents teIdCaja As DevExpress.XtraEditors.TextEdit
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ritgTotalCordobas As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritTotalDolares As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritPagoActualC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritPagoActualD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents teIdAsiento As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teIdDocBanco As DevExpress.XtraEditors.TextEdit
    Public WithEvents teSalidaCaja As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lcInfo As DevExpress.XtraLayout.LayoutControl
    Friend WithEvents Root As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem2 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem3 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem4 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem5 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem6 As DevExpress.XtraLayout.LayoutControlItem
End Class
