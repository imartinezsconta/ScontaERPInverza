<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfInformeINSS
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfInformeINSS))
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.sbComprobar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbInforme = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCargar = New DevExpress.XtraEditors.SimpleButton()
        Me.deFF = New DevExpress.XtraEditors.DateEdit()
        Me.deFI = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.tIdEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.glueCC = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCC = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcGrid = New DevExpress.XtraEditors.GroupControl()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ritINSS = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritCINSS = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcGrid.SuspendLayout()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritINSS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritCINSS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gcControles
        '
        Me.gcControles.Controls.Add(Me.sbComprobar)
        Me.gcControles.Controls.Add(Me.sbInforme)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.tRS)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Controls.Add(Me.sbSalir)
        Me.gcControles.Controls.Add(Me.sbCargar)
        Me.gcControles.Controls.Add(Me.deFF)
        Me.gcControles.Controls.Add(Me.deFI)
        Me.gcControles.Controls.Add(Me.LabelControl4)
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.tIdEmpresa)
        Me.gcControles.Controls.Add(Me.glueCC)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(775, 170)
        Me.gcControles.TabIndex = 3
        Me.gcControles.Text = "Parámetros del Reporte"
        '
        'sbComprobar
        '
        Me.sbComprobar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbComprobar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbComprobar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbComprobar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbComprobar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbComprobar.Appearance.Options.UseBackColor = True
        Me.sbComprobar.Appearance.Options.UseFont = True
        Me.sbComprobar.Appearance.Options.UseForeColor = True
        Me.sbComprobar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbComprobar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbComprobar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbComprobar.AppearanceHovered.Options.UseBackColor = True
        Me.sbComprobar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbComprobar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbComprobar.ImageOptions.Image = CType(resources.GetObject("sbComprobar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbComprobar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbComprobar.Location = New System.Drawing.Point(497, 127)
        Me.sbComprobar.Name = "sbComprobar"
        Me.sbComprobar.Size = New System.Drawing.Size(155, 37)
        Me.sbComprobar.TabIndex = 49
        Me.sbComprobar.Text = "Comprobación"
        '
        'sbInforme
        '
        Me.sbInforme.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbInforme.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbInforme.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbInforme.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbInforme.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbInforme.Appearance.Options.UseBackColor = True
        Me.sbInforme.Appearance.Options.UseFont = True
        Me.sbInforme.Appearance.Options.UseForeColor = True
        Me.sbInforme.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbInforme.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbInforme.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbInforme.AppearanceHovered.Options.UseBackColor = True
        Me.sbInforme.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbInforme.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbInforme.ImageOptions.Image = CType(resources.GetObject("sbInforme.ImageOptions.Image"), System.Drawing.Image)
        Me.sbInforme.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbInforme.Location = New System.Drawing.Point(261, 127)
        Me.sbInforme.Name = "sbInforme"
        Me.sbInforme.Size = New System.Drawing.Size(112, 37)
        Me.sbInforme.TabIndex = 48
        Me.sbInforme.Text = "Informe"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(83, 89)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(82, 13)
        Me.LabelControl2.TabIndex = 45
        Me.LabelControl2.Text = "Nóminas Activas:"
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(253, 34)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.DisplayFormat.FormatString = "d"
        Me.tRS.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.EditFormat.FormatString = "d"
        Me.tRS.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.Mask.EditMask = "d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tRS.Size = New System.Drawing.Size(281, 20)
        Me.tRS.TabIndex = 44
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(120, 37)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl1.TabIndex = 40
        Me.LabelControl1.Text = "Id Empresa:"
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
        Me.sbSalir.Location = New System.Drawing.Point(379, 127)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 39
        Me.sbSalir.Text = "Regresar"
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
        Me.sbCargar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCargar.AppearanceHovered.Options.UseBackColor = True
        Me.sbCargar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCargar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCargar.ImageOptions.Image = CType(resources.GetObject("sbCargar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCargar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCargar.Location = New System.Drawing.Point(143, 127)
        Me.sbCargar.Name = "sbCargar"
        Me.sbCargar.Size = New System.Drawing.Size(112, 37)
        Me.sbCargar.TabIndex = 38
        Me.sbCargar.Text = "Cargar"
        '
        'deFF
        '
        Me.deFF.EditValue = Nothing
        Me.deFF.Location = New System.Drawing.Point(353, 60)
        Me.deFF.Name = "deFF"
        Me.deFF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFF.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFF.Size = New System.Drawing.Size(98, 20)
        Me.deFF.TabIndex = 36
        '
        'deFI
        '
        Me.deFI.EditValue = Nothing
        Me.deFI.Location = New System.Drawing.Point(185, 60)
        Me.deFI.Name = "deFI"
        Me.deFI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFI.Size = New System.Drawing.Size(98, 20)
        Me.deFI.TabIndex = 35
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(289, 63)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl4.TabIndex = 34
        Me.LabelControl4.Text = "Fecha Final:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(115, 63)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(63, 13)
        Me.LabelControl3.TabIndex = 33
        Me.LabelControl3.Text = "Fecha Inicial:"
        '
        'tIdEmpresa
        '
        Me.tIdEmpresa.Enabled = False
        Me.tIdEmpresa.Location = New System.Drawing.Point(185, 34)
        Me.tIdEmpresa.Name = "tIdEmpresa"
        Me.tIdEmpresa.Properties.DisplayFormat.FormatString = "d"
        Me.tIdEmpresa.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tIdEmpresa.Properties.EditFormat.FormatString = "d"
        Me.tIdEmpresa.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tIdEmpresa.Properties.Mask.EditMask = "d"
        Me.tIdEmpresa.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tIdEmpresa.Size = New System.Drawing.Size(62, 20)
        Me.tIdEmpresa.TabIndex = 41
        '
        'glueCC
        '
        Me.glueCC.Location = New System.Drawing.Point(185, 86)
        Me.glueCC.Name = "glueCC"
        Me.glueCC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCC.Properties.NullText = ""
        Me.glueCC.Properties.PopupView = Me.gluevCC
        Me.glueCC.Size = New System.Drawing.Size(349, 20)
        Me.glueCC.TabIndex = 46
        '
        'gluevCC
        '
        Me.gluevCC.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCC.Name = "gluevCC"
        Me.gluevCC.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCC.OptionsView.ShowAutoFilterRow = True
        Me.gluevCC.OptionsView.ShowGroupPanel = False
        '
        'gcGrid
        '
        Me.gcGrid.Controls.Add(Me.gcRegistros)
        Me.gcGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcGrid.Location = New System.Drawing.Point(0, 170)
        Me.gcGrid.Name = "gcGrid"
        Me.gcGrid.Size = New System.Drawing.Size(775, 222)
        Me.gcGrid.TabIndex = 4
        Me.gcGrid.Text = "Datos del Auxiliar Contable"
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Location = New System.Drawing.Point(2, 20)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritINSS, Me.ritCINSS})
        Me.gcRegistros.Size = New System.Drawing.Size(771, 200)
        Me.gcRegistros.TabIndex = 1
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros})
        '
        'gvRegistros
        '
        Me.gvRegistros.GridControl = Me.gcRegistros
        Me.gvRegistros.Name = "gvRegistros"
        Me.gvRegistros.OptionsBehavior.Editable = False
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.ShowAutoFilterRow = True
        Me.gvRegistros.OptionsView.ShowFooter = True
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
        '
        'ritINSS
        '
        Me.ritINSS.AutoHeight = False
        Me.ritINSS.DisplayFormat.FormatString = "n2"
        Me.ritINSS.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritINSS.EditFormat.FormatString = "n2"
        Me.ritINSS.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritINSS.Mask.EditMask = "n2"
        Me.ritINSS.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritINSS.Name = "ritINSS"
        '
        'ritCINSS
        '
        Me.ritCINSS.AutoHeight = False
        Me.ritCINSS.DisplayFormat.FormatString = "n2"
        Me.ritCINSS.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritCINSS.EditFormat.FormatString = "n2"
        Me.ritCINSS.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritCINSS.Mask.EditMask = "n2"
        Me.ritCINSS.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritCINSS.Name = "ritCINSS"
        '
        'xfInformeINSS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(775, 392)
        Me.ControlBox = False
        Me.Controls.Add(Me.gcGrid)
        Me.Controls.Add(Me.gcControles)
        Me.Name = "xfInformeINSS"
        Me.Text = "Ventana de generación del reporte mensual INSS"
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcGrid.ResumeLayout(False)
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritINSS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritCINSS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCargar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents deFF As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tIdEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents gcGrid As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueCC As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCC As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents ritSaldoInicial As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritDebe As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritHaber As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritSaldoFinal As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents sbInforme As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbComprobar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ritINSS As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritCINSS As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
End Class
