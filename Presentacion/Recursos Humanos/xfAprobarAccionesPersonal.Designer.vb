<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class xfAprobarAccionesPersonal
    Inherits DevExpress.XtraEditors.XtraForm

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfAprobarAccionesPersonal))
        Me.xtcOpciones = New DevExpress.XtraTab.XtraTabControl()
        Me.xtpDatos = New DevExpress.XtraTab.XtraTabPage()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcEncabezado = New DevExpress.XtraEditors.GroupControl()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.sbAplicar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbConsulta = New DevExpress.XtraEditors.SimpleButton()
        Me.deFF = New DevExpress.XtraEditors.DateEdit()
        Me.deFI = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl()
        CType(Me.xtcOpciones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtcOpciones.SuspendLayout()
        Me.xtpDatos.SuspendLayout()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcEncabezado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcEncabezado.SuspendLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'xtcOpciones
        '
        Me.xtcOpciones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcOpciones.Location = New System.Drawing.Point(0, 104)
        Me.xtcOpciones.Name = "xtcOpciones"
        Me.xtcOpciones.SelectedTabPage = Me.xtpDatos
        Me.xtcOpciones.Size = New System.Drawing.Size(856, 411)
        Me.xtcOpciones.TabIndex = 21
        Me.xtcOpciones.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.xtpDatos})
        '
        'xtpDatos
        '
        Me.xtpDatos.Controls.Add(Me.gcDatos)
        Me.xtpDatos.Name = "xtpDatos"
        Me.xtpDatos.Size = New System.Drawing.Size(850, 383)
        Me.xtpDatos.Text = "Días Trabajados x Rango de Fecha / Horas Extras"
        '
        'gcDatos
        '
        Me.gcDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatos.Location = New System.Drawing.Point(0, 0)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.Size = New System.Drawing.Size(850, 383)
        Me.gcDatos.TabIndex = 0
        Me.gcDatos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatos})
        '
        'gvDatos
        '
        Me.gvDatos.GridControl = Me.gcDatos
        Me.gvDatos.Name = "gvDatos"
        Me.gvDatos.OptionsBehavior.Editable = False
        Me.gvDatos.OptionsSelection.MultiSelect = True
        Me.gvDatos.OptionsView.ColumnAutoWidth = False
        Me.gvDatos.OptionsView.ShowFooter = True
        Me.gvDatos.OptionsView.ShowGroupPanel = False
        '
        'gcEncabezado
        '
        Me.gcEncabezado.Controls.Add(Me.tRS)
        Me.gcEncabezado.Controls.Add(Me.LabelControl11)
        Me.gcEncabezado.Controls.Add(Me.tEmpresa)
        Me.gcEncabezado.Controls.Add(Me.sbAplicar)
        Me.gcEncabezado.Controls.Add(Me.sbConsulta)
        Me.gcEncabezado.Controls.Add(Me.deFF)
        Me.gcEncabezado.Controls.Add(Me.deFI)
        Me.gcEncabezado.Controls.Add(Me.LabelControl4)
        Me.gcEncabezado.Controls.Add(Me.LabelControl3)
        Me.gcEncabezado.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcEncabezado.Location = New System.Drawing.Point(0, 0)
        Me.gcEncabezado.Name = "gcEncabezado"
        Me.gcEncabezado.Size = New System.Drawing.Size(856, 104)
        Me.gcEncabezado.TabIndex = 20
        Me.gcEncabezado.Text = "Seleccione el Colaborador y el Tipo de Acción a Aplicar"
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(150, 23)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.Mask.EditMask = "(\d|J)\d\d\d\d\d\d\d\d\d\d\d\d\d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tRS.Size = New System.Drawing.Size(701, 20)
        Me.tRS.TabIndex = 23
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl11.Appearance.Options.UseForeColor = True
        Me.LabelControl11.Location = New System.Drawing.Point(12, 26)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl11.TabIndex = 21
        Me.LabelControl11.Text = "Id Empresa:"
        Me.LabelControl11.Visible = False
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(76, 23)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Size = New System.Drawing.Size(68, 20)
        Me.tEmpresa.TabIndex = 22
        '
        'sbAplicar
        '
        Me.sbAplicar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbAplicar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbAplicar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbAplicar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbAplicar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbAplicar.Appearance.Options.UseBackColor = True
        Me.sbAplicar.Appearance.Options.UseFont = True
        Me.sbAplicar.Appearance.Options.UseForeColor = True
        Me.sbAplicar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbAplicar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbAplicar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbAplicar.AppearanceHovered.Options.UseBackColor = True
        Me.sbAplicar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbAplicar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbAplicar.ImageOptions.Image = CType(resources.GetObject("sbAplicar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbAplicar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbAplicar.Location = New System.Drawing.Point(529, 49)
        Me.sbAplicar.Name = "sbAplicar"
        Me.sbAplicar.Size = New System.Drawing.Size(112, 37)
        Me.sbAplicar.TabIndex = 14
        Me.sbAplicar.Text = "Aplicar"
        '
        'sbConsulta
        '
        Me.sbConsulta.ImageOptions.Image = CType(resources.GetObject("sbConsulta.ImageOptions.Image"), System.Drawing.Image)
        Me.sbConsulta.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.sbConsulta.Location = New System.Drawing.Point(493, 49)
        Me.sbConsulta.Name = "sbConsulta"
        Me.sbConsulta.Size = New System.Drawing.Size(30, 29)
        Me.sbConsulta.TabIndex = 10
        Me.sbConsulta.ToolTipTitle = "Haga click para refrescar los datos de la consulta"
        '
        'deFF
        '
        Me.deFF.EditValue = Nothing
        Me.deFF.Location = New System.Drawing.Point(349, 49)
        Me.deFF.Name = "deFF"
        Me.deFF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFF.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFF.Size = New System.Drawing.Size(138, 20)
        Me.deFF.TabIndex = 9
        '
        'deFI
        '
        Me.deFI.EditValue = Nothing
        Me.deFI.Location = New System.Drawing.Point(150, 49)
        Me.deFI.Name = "deFI"
        Me.deFI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFI.Size = New System.Drawing.Size(117, 20)
        Me.deFI.TabIndex = 8
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(285, 52)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl4.TabIndex = 7
        Me.LabelControl4.Text = "Fecha Final:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(81, 52)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(63, 13)
        Me.LabelControl3.TabIndex = 6
        Me.LabelControl3.Text = "Fecha Inicial:"
        '
        'xfAprobarAccionesPersonal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(856, 515)
        Me.Controls.Add(Me.xtcOpciones)
        Me.Controls.Add(Me.gcEncabezado)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfAprobarAccionesPersonal"
        Me.Text = "Pantalla de Aprobación de Acciones de Personal"
        CType(Me.xtcOpciones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtcOpciones.ResumeLayout(False)
        Me.xtpDatos.ResumeLayout(False)
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcEncabezado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcEncabezado.ResumeLayout(False)
        Me.gcEncabezado.PerformLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents xtcOpciones As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents xtpDatos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gcDatos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcEncabezado As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbAplicar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbConsulta As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents deFF As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
End Class
