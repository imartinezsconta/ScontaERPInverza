<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfConsultaDetallePagosMxCheques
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
        Dim WindowsUIButtonImageOptions1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfConsultaDetallePagosMxCheques))
        Dim WindowsUIButtonImageOptions2 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions3 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions4 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.gvDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ritteMontoC = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritteMontoD = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.xtcPestañas = New DevExpress.XtraTab.XtraTabControl()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.WindowsUIButtonPanel1 = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.group = New DevExpress.XtraEditors.GroupControl()
        Me.chkEncargado = New System.Windows.Forms.CheckBox()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.glueEncargado = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevEncargado = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.deFf = New DevExpress.XtraEditors.DateEdit()
        Me.deFi = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritteMontoC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritteMontoD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtcPestañas.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.group, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.group.SuspendLayout()
        CType(Me.glueEncargado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevEncargado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFf.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFf.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFi.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFi.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gvDetalle
        '
        Me.gvDetalle.GridControl = Me.gcRegistros
        Me.gvDetalle.Name = "gvDetalle"
        Me.gvDetalle.OptionsView.ColumnAutoWidth = False
        Me.gvDetalle.OptionsView.ShowFooter = True
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Font = New System.Drawing.Font("Arial", 9.0!)
        GridLevelNode1.LevelTemplate = Me.gvDetalle
        GridLevelNode1.RelationName = "Detalle"
        Me.gcRegistros.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.gcRegistros.Location = New System.Drawing.Point(0, 75)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritteMontoC, Me.ritteMontoD})
        Me.gcRegistros.Size = New System.Drawing.Size(923, 323)
        Me.gcRegistros.TabIndex = 5
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros, Me.gvDetalle})
        '
        'gvRegistros
        '
        Me.gvRegistros.Appearance.HeaderPanel.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.gvRegistros.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvRegistros.Appearance.Row.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.gvRegistros.Appearance.Row.Options.UseFont = True
        Me.gvRegistros.Appearance.SelectedRow.BackColor = System.Drawing.Color.Teal
        Me.gvRegistros.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvRegistros.Appearance.SelectedRow.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.gvRegistros.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvRegistros.Appearance.SelectedRow.Options.UseFont = True
        Me.gvRegistros.AppearancePrint.Row.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvRegistros.AppearancePrint.Row.Options.UseFont = True
        Me.gvRegistros.GridControl = Me.gcRegistros
        Me.gvRegistros.Name = "gvRegistros"
        Me.gvRegistros.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvRegistros.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvRegistros.OptionsBehavior.Editable = False
        Me.gvRegistros.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.ShowAutoFilterRow = True
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
        '
        'ritteMontoC
        '
        Me.ritteMontoC.AutoHeight = False
        Me.ritteMontoC.DisplayFormat.FormatString = "n2"
        Me.ritteMontoC.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritteMontoC.EditFormat.FormatString = "n2"
        Me.ritteMontoC.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritteMontoC.Mask.EditMask = "n2"
        Me.ritteMontoC.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritteMontoC.Name = "ritteMontoC"
        '
        'ritteMontoD
        '
        Me.ritteMontoD.AutoHeight = False
        Me.ritteMontoD.DisplayFormat.FormatString = "n2"
        Me.ritteMontoD.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritteMontoD.EditFormat.FormatString = "n2"
        Me.ritteMontoD.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritteMontoD.Mask.EditMask = "n2"
        Me.ritteMontoD.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritteMontoD.Name = "ritteMontoD"
        '
        'xtcPestañas
        '
        Me.xtcPestañas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcPestañas.Location = New System.Drawing.Point(0, 0)
        Me.xtcPestañas.Name = "xtcPestañas"
        Me.xtcPestañas.SelectedTabPage = Me.XtraTabPage1
        Me.xtcPestañas.Size = New System.Drawing.Size(929, 499)
        Me.xtcPestañas.TabIndex = 0
        Me.xtcPestañas.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.AutoScroll = True
        Me.XtraTabPage1.Controls.Add(Me.gcRegistros)
        Me.XtraTabPage1.Controls.Add(Me.WindowsUIButtonPanel1)
        Me.XtraTabPage1.Controls.Add(Me.group)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(923, 471)
        Me.XtraTabPage1.Text = "Consulta"
        '
        'WindowsUIButtonPanel1
        '
        Me.WindowsUIButtonPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer))
        WindowsUIButtonImageOptions1.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions2.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions2.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions3.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions3.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions4.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions4.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.WindowsUIButtonPanel1.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Imprimir", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Imprimir", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Regresar", True, WindowsUIButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Regresar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Visualizar", True, WindowsUIButtonImageOptions3, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Visualizar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Borrar", True, WindowsUIButtonImageOptions4, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Borrar", -1, False)})
        Me.WindowsUIButtonPanel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.WindowsUIButtonPanel1.ForeColor = System.Drawing.Color.White
        Me.WindowsUIButtonPanel1.Location = New System.Drawing.Point(0, 398)
        Me.WindowsUIButtonPanel1.Name = "WindowsUIButtonPanel1"
        Me.WindowsUIButtonPanel1.Size = New System.Drawing.Size(923, 73)
        Me.WindowsUIButtonPanel1.TabIndex = 4
        Me.WindowsUIButtonPanel1.Text = "WindowsUIButtonPanel1"
        '
        'group
        '
        Me.group.Controls.Add(Me.chkEncargado)
        Me.group.Controls.Add(Me.LabelControl3)
        Me.group.Controls.Add(Me.glueEncargado)
        Me.group.Controls.Add(Me.deFf)
        Me.group.Controls.Add(Me.deFi)
        Me.group.Controls.Add(Me.LabelControl2)
        Me.group.Controls.Add(Me.LabelControl1)
        Me.group.Dock = System.Windows.Forms.DockStyle.Top
        Me.group.Location = New System.Drawing.Point(0, 0)
        Me.group.Name = "group"
        Me.group.Size = New System.Drawing.Size(923, 75)
        Me.group.TabIndex = 0
        Me.group.Text = "Buscar por rango de Fechas"
        '
        'chkEncargado
        '
        Me.chkEncargado.BackColor = System.Drawing.Color.Transparent
        Me.chkEncargado.Checked = True
        Me.chkEncargado.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkEncargado.ForeColor = System.Drawing.Color.Black
        Me.chkEncargado.Location = New System.Drawing.Point(831, 34)
        Me.chkEncargado.Name = "chkEncargado"
        Me.chkEncargado.Size = New System.Drawing.Size(86, 20)
        Me.chkEncargado.TabIndex = 95
        Me.chkEncargado.Text = "Encargado"
        Me.chkEncargado.UseVisualStyleBackColor = False
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(359, 37)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(69, 16)
        Me.LabelControl3.TabIndex = 50
        Me.LabelControl3.Text = "Encargado :"
        '
        'glueEncargado
        '
        Me.glueEncargado.EditValue = "----------------------------------------------------------Seleccionar -----------" &
    "---------------------"
        Me.glueEncargado.Location = New System.Drawing.Point(430, 34)
        Me.glueEncargado.Name = "glueEncargado"
        Me.glueEncargado.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueEncargado.Properties.Appearance.Options.UseFont = True
        Me.glueEncargado.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueEncargado.Properties.NullText = "------------------------------------------------Seleccionar ---------------------" &
    "---------------------------------"
        Me.glueEncargado.Properties.PopupView = Me.gluevEncargado
        Me.glueEncargado.Size = New System.Drawing.Size(394, 20)
        Me.glueEncargado.TabIndex = 49
        '
        'gluevEncargado
        '
        Me.gluevEncargado.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevEncargado.Name = "gluevEncargado"
        Me.gluevEncargado.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevEncargado.OptionsView.ShowAutoFilterRow = True
        Me.gluevEncargado.OptionsView.ShowGroupPanel = False
        '
        'deFf
        '
        Me.deFf.EditValue = Nothing
        Me.deFf.Location = New System.Drawing.Point(257, 37)
        Me.deFf.Name = "deFf"
        Me.deFf.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFf.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFf.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFf.Size = New System.Drawing.Size(96, 20)
        Me.deFf.TabIndex = 7
        '
        'deFi
        '
        Me.deFi.EditValue = Nothing
        Me.deFi.Location = New System.Drawing.Point(90, 37)
        Me.deFi.Name = "deFi"
        Me.deFi.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFi.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFi.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFi.Size = New System.Drawing.Size(96, 20)
        Me.deFi.TabIndex = 6
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(192, 39)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(60, 16)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Fecha Fin:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(11, 38)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(73, 16)
        Me.LabelControl1.TabIndex = 1
        Me.LabelControl1.Text = "Fecha Inicio:"
        '
        'xfConsultaDetallePagosMxCheques
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(929, 499)
        Me.ControlBox = False
        Me.Controls.Add(Me.xtcPestañas)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfConsultaDetallePagosMxCheques"
        Me.Text = "Consulta Detalle Pagos Multiples x Cheques Encargados"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritteMontoC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritteMontoD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtcPestañas.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.group, System.ComponentModel.ISupportInitialize).EndInit()
        Me.group.ResumeLayout(False)
        Me.group.PerformLayout()
        CType(Me.glueEncargado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevEncargado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFf.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFf.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFi.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFi.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents xtcPestañas As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents group As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents WindowsUIButtonPanel1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents deFi As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFf As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueEncargado As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevEncargado As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents chkEncargado As CheckBox
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ritteMontoC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritteMontoD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
End Class
