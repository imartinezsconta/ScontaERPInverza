<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfConfigurarER
    Inherits DevExpress.XtraBars.TabForm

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
        Me.TabFormDefaultManager1 = New DevExpress.XtraBars.TabFormDefaultManager()
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.beiFecha = New DevExpress.XtraBars.BarEditItem()
        Me.RepositoryItemDateEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
        Me.reiFec = New DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
        Me.ribGTC = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.tfcTC = New DevExpress.XtraBars.TabFormControl()
        Me.tfpGeneral = New DevExpress.XtraBars.TabFormPage()
        Me.XtraScrollableControl1 = New DevExpress.XtraEditors.XtraScrollableControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ritCuenta = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritOrden = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritFormula = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritglueCatalogo = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.ritgluevCatalogo = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcBotones = New DevExpress.XtraEditors.GroupControl()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.tIdEmpresa = New DevExpress.XtraEditors.TextEdit()
        CType(Me.TabFormDefaultManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemDateEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemDateEdit1.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.reiFec, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.reiFec.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ribGTC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tfcTC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraScrollableControl1.SuspendLayout()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritCuenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritOrden, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritFormula, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritglueCatalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritgluevCatalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcBotones.SuspendLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TabFormDefaultManager1
        '
        Me.TabFormDefaultManager1.DockControls.Add(Me.barDockControlTop)
        Me.TabFormDefaultManager1.DockControls.Add(Me.barDockControlBottom)
        Me.TabFormDefaultManager1.DockControls.Add(Me.barDockControlLeft)
        Me.TabFormDefaultManager1.DockControls.Add(Me.barDockControlRight)
        Me.TabFormDefaultManager1.DockingEnabled = False
        Me.TabFormDefaultManager1.Form = Me
        Me.TabFormDefaultManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.beiFecha})
        Me.TabFormDefaultManager1.MaxItemId = 3
        Me.TabFormDefaultManager1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemDateEdit1, Me.reiFec, Me.ribGTC})
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Manager = Nothing
        Me.barDockControlTop.Size = New System.Drawing.Size(763, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 430)
        Me.barDockControlBottom.Manager = Nothing
        Me.barDockControlBottom.Size = New System.Drawing.Size(763, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Manager = Nothing
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 430)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(763, 0)
        Me.barDockControlRight.Manager = Nothing
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 430)
        '
        'beiFecha
        '
        Me.beiFecha.Caption = "Fecha Seleccionada"
        Me.beiFecha.Edit = Me.RepositoryItemDateEdit1
        Me.beiFecha.Id = 0
        Me.beiFecha.Name = "beiFecha"
        '
        'RepositoryItemDateEdit1
        '
        Me.RepositoryItemDateEdit1.AutoHeight = False
        Me.RepositoryItemDateEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemDateEdit1.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemDateEdit1.Name = "RepositoryItemDateEdit1"
        '
        'reiFec
        '
        Me.reiFec.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.reiFec.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.reiFec.Name = "reiFec"
        '
        'ribGTC
        '
        Me.ribGTC.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.ribGTC.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.ribGTC.Name = "ribGTC"
        '
        'tfcTC
        '
        Me.tfcTC.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.beiFecha})
        Me.tfcTC.Location = New System.Drawing.Point(0, 0)
        Me.tfcTC.Manager = Me.TabFormDefaultManager1
        Me.tfcTC.Name = "tfcTC"
        Me.tfcTC.Pages.Add(Me.tfpGeneral)
        Me.tfcTC.SelectedPage = Me.tfpGeneral
        Me.tfcTC.ShowAddPageButton = False
        Me.tfcTC.ShowTabCloseButtons = False
        Me.tfcTC.Size = New System.Drawing.Size(763, 50)
        Me.tfcTC.TabForm = Me
        Me.tfcTC.TabIndex = 4
        Me.tfcTC.TabStop = False
        '
        'tfpGeneral
        '
        Me.tfpGeneral.ContentContainer = Me.XtraScrollableControl1
        Me.tfpGeneral.Name = "tfpGeneral"
        Me.tfpGeneral.Text = "Datos de Configuración"
        '
        'XtraScrollableControl1
        '
        Me.XtraScrollableControl1.Controls.Add(Me.GroupControl1)
        Me.XtraScrollableControl1.Controls.Add(Me.gcBotones)
        Me.XtraScrollableControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraScrollableControl1.Location = New System.Drawing.Point(0, 50)
        Me.XtraScrollableControl1.Name = "XtraScrollableControl1"
        Me.XtraScrollableControl1.Size = New System.Drawing.Size(763, 380)
        Me.XtraScrollableControl1.TabIndex = 5
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gcRegistros)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 70)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(763, 310)
        Me.GroupControl1.TabIndex = 4
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Location = New System.Drawing.Point(2, 20)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritCuenta, Me.ritOrden, Me.ritFormula, Me.ritglueCatalogo})
        Me.gcRegistros.Size = New System.Drawing.Size(759, 288)
        Me.gcRegistros.TabIndex = 2
        Me.gcRegistros.UseEmbeddedNavigator = True
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros})
        '
        'gvRegistros
        '
        Me.gvRegistros.Appearance.SelectedRow.BackColor = System.Drawing.Color.Teal
        Me.gvRegistros.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvRegistros.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvRegistros.GridControl = Me.gcRegistros
        Me.gvRegistros.Name = "gvRegistros"
        Me.gvRegistros.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvRegistros.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvRegistros.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
        '
        'ritCuenta
        '
        Me.ritCuenta.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.ritCuenta.AutoHeight = False
        Me.ritCuenta.Mask.EditMask = "n0"
        Me.ritCuenta.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritCuenta.Name = "ritCuenta"
        Me.ritCuenta.NullValuePromptShowForEmptyValue = True
        '
        'ritOrden
        '
        Me.ritOrden.AutoHeight = False
        Me.ritOrden.Mask.EditMask = "n0"
        Me.ritOrden.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritOrden.Name = "ritOrden"
        '
        'ritFormula
        '
        Me.ritFormula.AutoHeight = False
        Me.ritFormula.Name = "ritFormula"
        '
        'ritglueCatalogo
        '
        Me.ritglueCatalogo.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.ritglueCatalogo.AutoHeight = False
        Me.ritglueCatalogo.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.ritglueCatalogo.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.ritglueCatalogo.Name = "ritglueCatalogo"
        Me.ritglueCatalogo.PopupView = Me.ritgluevCatalogo
        Me.ritglueCatalogo.ShowNullValuePromptWhenFocused = True
        Me.ritglueCatalogo.ViewType = DevExpress.XtraEditors.Repository.GridLookUpViewType.GridView
        '
        'ritgluevCatalogo
        '
        Me.ritgluevCatalogo.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.ritgluevCatalogo.Name = "ritgluevCatalogo"
        Me.ritgluevCatalogo.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.ritgluevCatalogo.OptionsView.ColumnAutoWidth = False
        Me.ritgluevCatalogo.OptionsView.ShowAutoFilterRow = True
        Me.ritgluevCatalogo.OptionsView.ShowFooter = True
        Me.ritgluevCatalogo.OptionsView.ShowGroupPanel = False
        '
        'gcBotones
        '
        Me.gcBotones.Controls.Add(Me.tRS)
        Me.gcBotones.Controls.Add(Me.LabelControl1)
        Me.gcBotones.Controls.Add(Me.tIdEmpresa)
        Me.gcBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcBotones.Location = New System.Drawing.Point(0, 0)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(763, 70)
        Me.gcBotones.TabIndex = 3
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(215, 23)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.DisplayFormat.FormatString = "d"
        Me.tRS.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.EditFormat.FormatString = "d"
        Me.tRS.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.Mask.EditMask = "d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tRS.Size = New System.Drawing.Size(441, 20)
        Me.tRS.TabIndex = 47
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(76, 26)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl1.TabIndex = 45
        Me.LabelControl1.Text = "Id Empresa:"
        '
        'tIdEmpresa
        '
        Me.tIdEmpresa.Enabled = False
        Me.tIdEmpresa.Location = New System.Drawing.Point(147, 23)
        Me.tIdEmpresa.Name = "tIdEmpresa"
        Me.tIdEmpresa.Properties.DisplayFormat.FormatString = "d"
        Me.tIdEmpresa.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tIdEmpresa.Properties.EditFormat.FormatString = "d"
        Me.tIdEmpresa.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tIdEmpresa.Properties.Mask.EditMask = "d"
        Me.tIdEmpresa.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tIdEmpresa.Size = New System.Drawing.Size(62, 20)
        Me.tIdEmpresa.TabIndex = 46
        '
        'xfConfigurarER
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(763, 430)
        Me.Controls.Add(Me.XtraScrollableControl1)
        Me.Controls.Add(Me.tfcTC)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfConfigurarER"
        Me.TabFormControl = Me.tfcTC
        Me.Text = "Ventana para Configurar el informe del Estado de Resultado"
        CType(Me.TabFormDefaultManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemDateEdit1.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemDateEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.reiFec.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.reiFec, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ribGTC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tfcTC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraScrollableControl1.ResumeLayout(False)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritCuenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritOrden, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritFormula, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritglueCatalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritgluevCatalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        Me.gcBotones.PerformLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents tfcTC As DevExpress.XtraBars.TabFormControl
    Friend WithEvents beiFecha As DevExpress.XtraBars.BarEditItem
    Friend WithEvents RepositoryItemDateEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemDateEdit
    Friend WithEvents TabFormDefaultManager1 As DevExpress.XtraBars.TabFormDefaultManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents XtraScrollableControl1 As DevExpress.XtraEditors.XtraScrollableControl
    Friend WithEvents tfpGeneral As DevExpress.XtraBars.TabFormPage
    Friend WithEvents reiFec As DevExpress.XtraEditors.Repository.RepositoryItemDateEdit
    Friend WithEvents ribGTC As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcBotones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tIdEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents ritCuenta As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritOrden As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritFormula As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritglueCatalogo As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents ritgluevCatalogo As DevExpress.XtraGrid.Views.Grid.GridView
End Class
