<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfConsultaListadodeRetenciones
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
        Dim WindowsUIButtonImageOptions4 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfConsultaListadodeRetenciones))
        Dim WindowsUIButtonImageOptions5 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions6 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.gvDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ritCantidad = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritCosto = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritTE = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.xtcPestañas = New DevExpress.XtraTab.XtraTabControl()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.WindowsUIButtonPanel1 = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.group = New DevExpress.XtraEditors.GroupControl()
        Me.chkxSeleccion = New System.Windows.Forms.CheckBox()
        Me.glueCliente = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCliente = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.deFf = New DevExpress.XtraEditors.DateEdit()
        Me.deFi = New DevExpress.XtraEditors.DateEdit()
        Me.lbltitulo = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.glueRetencion = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevretencion = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritCantidad, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritCosto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritTE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtcPestañas.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.group, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.group.SuspendLayout()
        CType(Me.glueCliente.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCliente, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFf.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFf.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFi.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFi.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueRetencion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevretencion, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.gcRegistros.Cursor = System.Windows.Forms.Cursors.Default
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Location = New System.Drawing.Point(0, 88)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritCantidad, Me.ritCosto, Me.ritTE})
        Me.gcRegistros.Size = New System.Drawing.Size(1074, 310)
        Me.gcRegistros.TabIndex = 3
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros, Me.gvDetalle})
        '
        'gvRegistros
        '
        Me.gvRegistros.Appearance.HeaderPanel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvRegistros.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvRegistros.Appearance.Row.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.gvRegistros.OptionsBehavior.AutoExpandAllGroups = True
        Me.gvRegistros.OptionsBehavior.Editable = False
        Me.gvRegistros.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.ShowAutoFilterRow = True
        Me.gvRegistros.OptionsView.ShowFooter = True
        '
        'ritCantidad
        '
        Me.ritCantidad.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ritCantidad.Appearance.Options.UseFont = True
        Me.ritCantidad.AutoHeight = False
        Me.ritCantidad.Mask.EditMask = "n2"
        Me.ritCantidad.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritCantidad.Name = "ritCantidad"
        '
        'ritCosto
        '
        Me.ritCosto.AppearanceDisabled.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ritCosto.AppearanceDisabled.Options.UseFont = True
        Me.ritCosto.AutoHeight = False
        Me.ritCosto.Mask.EditMask = "n2"
        Me.ritCosto.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritCosto.Name = "ritCosto"
        '
        'ritTE
        '
        Me.ritTE.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ritTE.Appearance.Options.UseFont = True
        Me.ritTE.AutoHeight = False
        Me.ritTE.Mask.EditMask = "n2"
        Me.ritTE.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritTE.Name = "ritTE"
        '
        'xtcPestañas
        '
        Me.xtcPestañas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcPestañas.Location = New System.Drawing.Point(0, 0)
        Me.xtcPestañas.Name = "xtcPestañas"
        Me.xtcPestañas.SelectedTabPage = Me.XtraTabPage1
        Me.xtcPestañas.Size = New System.Drawing.Size(1080, 499)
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
        Me.XtraTabPage1.Size = New System.Drawing.Size(1074, 471)
        Me.XtraTabPage1.Text = "Consulta"
        '
        'WindowsUIButtonPanel1
        '
        Me.WindowsUIButtonPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer))
        WindowsUIButtonImageOptions4.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions4.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions5.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions5.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions6.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions6.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.WindowsUIButtonPanel1.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Imprimir", True, WindowsUIButtonImageOptions4, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Imprimir", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Regresar", True, WindowsUIButtonImageOptions5, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Regresar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Visualizar", True, WindowsUIButtonImageOptions6, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Visualizar", -1, False)})
        Me.WindowsUIButtonPanel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.WindowsUIButtonPanel1.ForeColor = System.Drawing.Color.White
        Me.WindowsUIButtonPanel1.Location = New System.Drawing.Point(0, 398)
        Me.WindowsUIButtonPanel1.Name = "WindowsUIButtonPanel1"
        Me.WindowsUIButtonPanel1.Size = New System.Drawing.Size(1074, 73)
        Me.WindowsUIButtonPanel1.TabIndex = 4
        Me.WindowsUIButtonPanel1.Text = "WindowsUIButtonPanel1"
        '
        'group
        '
        Me.group.Controls.Add(Me.glueRetencion)
        Me.group.Controls.Add(Me.LabelControl3)
        Me.group.Controls.Add(Me.chkxSeleccion)
        Me.group.Controls.Add(Me.glueCliente)
        Me.group.Controls.Add(Me.deFf)
        Me.group.Controls.Add(Me.deFi)
        Me.group.Controls.Add(Me.lbltitulo)
        Me.group.Controls.Add(Me.LabelControl2)
        Me.group.Controls.Add(Me.LabelControl1)
        Me.group.Dock = System.Windows.Forms.DockStyle.Top
        Me.group.Location = New System.Drawing.Point(0, 0)
        Me.group.Name = "group"
        Me.group.Size = New System.Drawing.Size(1074, 88)
        Me.group.TabIndex = 0
        Me.group.Text = "Filtros"
        '
        'chkxSeleccion
        '
        Me.chkxSeleccion.BackColor = System.Drawing.Color.Transparent
        Me.chkxSeleccion.Checked = True
        Me.chkxSeleccion.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkxSeleccion.ForeColor = System.Drawing.Color.Black
        Me.chkxSeleccion.Location = New System.Drawing.Point(976, 27)
        Me.chkxSeleccion.Name = "chkxSeleccion"
        Me.chkxSeleccion.Size = New System.Drawing.Size(93, 20)
        Me.chkxSeleccion.TabIndex = 100
        Me.chkxSeleccion.Text = "Mostrar Todo"
        Me.chkxSeleccion.UseVisualStyleBackColor = False
        '
        'glueCliente
        '
        Me.glueCliente.Location = New System.Drawing.Point(557, 26)
        Me.glueCliente.Name = "glueCliente"
        Me.glueCliente.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.glueCliente.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueCliente.Properties.Appearance.Options.UseFont = True
        Me.glueCliente.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCliente.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.glueCliente.Properties.NullText = ""
        Me.glueCliente.Properties.PopupView = Me.gluevCliente
        Me.glueCliente.Size = New System.Drawing.Size(413, 22)
        Me.glueCliente.TabIndex = 99
        '
        'gluevCliente
        '
        Me.gluevCliente.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCliente.Name = "gluevCliente"
        Me.gluevCliente.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCliente.OptionsView.ShowAutoFilterRow = True
        Me.gluevCliente.OptionsView.ShowGroupPanel = False
        '
        'deFf
        '
        Me.deFf.EditValue = Nothing
        Me.deFf.Location = New System.Drawing.Point(342, 28)
        Me.deFf.Name = "deFf"
        Me.deFf.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.deFf.Properties.Appearance.Options.UseFont = True
        Me.deFf.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFf.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFf.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFf.Size = New System.Drawing.Size(149, 22)
        Me.deFf.TabIndex = 97
        '
        'deFi
        '
        Me.deFi.EditValue = Nothing
        Me.deFi.Location = New System.Drawing.Point(109, 29)
        Me.deFi.Name = "deFi"
        Me.deFi.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.deFi.Properties.Appearance.Options.UseFont = True
        Me.deFi.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFi.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFi.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFi.Size = New System.Drawing.Size(140, 22)
        Me.deFi.TabIndex = 96
        '
        'lbltitulo
        '
        Me.lbltitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitulo.Appearance.Options.UseFont = True
        Me.lbltitulo.Location = New System.Drawing.Point(503, 31)
        Me.lbltitulo.Name = "lbltitulo"
        Me.lbltitulo.Size = New System.Drawing.Size(48, 16)
        Me.lbltitulo.TabIndex = 50
        Me.lbltitulo.Text = "Cliente :"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(266, 32)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(60, 16)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Fecha Fin:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(30, 31)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(73, 16)
        Me.LabelControl1.TabIndex = 1
        Me.LabelControl1.Text = "Fecha Inicio:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(122, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Label1"
        '
        'glueRetencion
        '
        Me.glueRetencion.Location = New System.Drawing.Point(557, 54)
        Me.glueRetencion.Name = "glueRetencion"
        Me.glueRetencion.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.glueRetencion.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueRetencion.Properties.Appearance.Options.UseFont = True
        Me.glueRetencion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueRetencion.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.glueRetencion.Properties.NullText = ""
        Me.glueRetencion.Properties.PopupView = Me.gluevretencion
        Me.glueRetencion.Size = New System.Drawing.Size(413, 22)
        Me.glueRetencion.TabIndex = 104
        '
        'gluevretencion
        '
        Me.gluevretencion.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevretencion.Name = "gluevretencion"
        Me.gluevretencion.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevretencion.OptionsView.ShowAutoFilterRow = True
        Me.gluevretencion.OptionsView.ShowGroupPanel = False
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(457, 56)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(94, 16)
        Me.LabelControl3.TabIndex = 103
        Me.LabelControl3.Text = "Tipo Retencion :"
        '
        'xfConsultaListadodeRetenciones
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1080, 499)
        Me.ControlBox = False
        Me.Controls.Add(Me.xtcPestañas)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfConsultaListadodeRetenciones"
        Me.Text = "Consulta Listado de Retenciones"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritCantidad, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritCosto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritTE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtcPestañas.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.group, System.ComponentModel.ISupportInitialize).EndInit()
        Me.group.ResumeLayout(False)
        Me.group.PerformLayout()
        CType(Me.glueCliente.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCliente, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFf.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFf.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFi.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFi.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueRetencion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevretencion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents xtcPestañas As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents group As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents ritCantidad As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritCosto As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritTE As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents WindowsUIButtonPanel1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents lbltitulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Label1 As Label
    Friend WithEvents deFi As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFf As DevExpress.XtraEditors.DateEdit
    Friend WithEvents glueCliente As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCliente As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents chkxSeleccion As CheckBox
    Friend WithEvents glueRetencion As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevretencion As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
End Class
