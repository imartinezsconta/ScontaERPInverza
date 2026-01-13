<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class xfProduccion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfProduccion))
        Me.gcConsulta = New DevExpress.XtraEditors.GroupControl()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riglueProyectos = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevProyectos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riteDias = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.riteHE = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.glueEmpleado = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevEmpleado = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl25 = New DevExpress.XtraEditors.LabelControl()
        Me.deFF = New DevExpress.XtraEditors.DateEdit()
        Me.deFI = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.sbActualizar = New DevExpress.XtraEditors.SimpleButton()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl()
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcConsulta.SuspendLayout()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueProyectos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevProyectos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riteDias, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riteHE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.glueEmpleado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevEmpleado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gcConsulta
        '
        Me.gcConsulta.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcConsulta.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcConsulta.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcConsulta.Appearance.Options.UseBackColor = True
        Me.gcConsulta.Controls.Add(Me.gcDatos)
        Me.gcConsulta.Controls.Add(Me.GroupControl2)
        Me.gcConsulta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcConsulta.Location = New System.Drawing.Point(0, 0)
        Me.gcConsulta.Name = "gcConsulta"
        Me.gcConsulta.Size = New System.Drawing.Size(1107, 522)
        Me.gcConsulta.TabIndex = 10
        Me.gcConsulta.Text = "Consulta de Datos"
        '
        'gcDatos
        '
        Me.gcDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatos.Location = New System.Drawing.Point(2, 82)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.riglueProyectos, Me.riteDias, Me.riteHE})
        Me.gcDatos.Size = New System.Drawing.Size(1103, 438)
        Me.gcDatos.TabIndex = 23
        Me.gcDatos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatos})
        '
        'gvDatos
        '
        Me.gvDatos.GridControl = Me.gcDatos
        Me.gvDatos.Name = "gvDatos"
        Me.gvDatos.OptionsView.ShowFooter = True
        Me.gvDatos.OptionsView.ShowGroupPanel = False
        '
        'riglueProyectos
        '
        Me.riglueProyectos.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.riglueProyectos.Appearance.Options.UseFont = True
        Me.riglueProyectos.AutoHeight = False
        Me.riglueProyectos.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.riglueProyectos.Name = "riglueProyectos"
        Me.riglueProyectos.PopupView = Me.rigluevProyectos
        '
        'rigluevProyectos
        '
        Me.rigluevProyectos.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.rigluevProyectos.Name = "rigluevProyectos"
        Me.rigluevProyectos.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.rigluevProyectos.OptionsView.ShowGroupPanel = False
        '
        'riteDias
        '
        Me.riteDias.AutoHeight = False
        Me.riteDias.Mask.EditMask = "n2"
        Me.riteDias.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.riteDias.Mask.UseMaskAsDisplayFormat = True
        Me.riteDias.Name = "riteDias"
        '
        'riteHE
        '
        Me.riteHE.AutoHeight = False
        Me.riteHE.Mask.EditMask = "n2"
        Me.riteHE.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.riteHE.Mask.UseMaskAsDisplayFormat = True
        Me.riteHE.Name = "riteHE"
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.sbImprimir)
        Me.GroupControl2.Controls.Add(Me.glueEmpleado)
        Me.GroupControl2.Controls.Add(Me.LabelControl25)
        Me.GroupControl2.Controls.Add(Me.deFF)
        Me.GroupControl2.Controls.Add(Me.deFI)
        Me.GroupControl2.Controls.Add(Me.LabelControl4)
        Me.GroupControl2.Controls.Add(Me.LabelControl3)
        Me.GroupControl2.Controls.Add(Me.sbActualizar)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupControl2.Location = New System.Drawing.Point(2, 20)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1103, 62)
        Me.GroupControl2.TabIndex = 22
        '
        'sbImprimir
        '
        Me.sbImprimir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbImprimir.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbImprimir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.Appearance.Options.UseBackColor = True
        Me.sbImprimir.Appearance.Options.UseFont = True
        Me.sbImprimir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbImprimir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.AppearanceHovered.Options.UseBackColor = True
        Me.sbImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbImprimir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbImprimir.ImageOptions.Image = CType(resources.GetObject("sbImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbImprimir.Location = New System.Drawing.Point(968, 22)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(112, 37)
        Me.sbImprimir.TabIndex = 29
        Me.sbImprimir.Text = "Imprimir"
        '
        'glueEmpleado
        '
        Me.glueEmpleado.Location = New System.Drawing.Point(457, 33)
        Me.glueEmpleado.Name = "glueEmpleado"
        Me.glueEmpleado.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.glueEmpleado.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueEmpleado.Properties.PopupView = Me.gluevEmpleado
        Me.glueEmpleado.Size = New System.Drawing.Size(458, 20)
        Me.glueEmpleado.TabIndex = 28
        '
        'gluevEmpleado
        '
        Me.gluevEmpleado.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevEmpleado.Name = "gluevEmpleado"
        Me.gluevEmpleado.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevEmpleado.OptionsView.ShowGroupPanel = False
        '
        'LabelControl25
        '
        Me.LabelControl25.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl25.Appearance.Options.UseForeColor = True
        Me.LabelControl25.Location = New System.Drawing.Point(355, 36)
        Me.LabelControl25.Name = "LabelControl25"
        Me.LabelControl25.Size = New System.Drawing.Size(96, 13)
        Me.LabelControl25.TabIndex = 27
        Me.LabelControl25.Text = "Elija el Colaborador:"
        '
        'deFF
        '
        Me.deFF.EditValue = Nothing
        Me.deFF.Location = New System.Drawing.Point(245, 33)
        Me.deFF.Name = "deFF"
        Me.deFF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFF.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFF.Size = New System.Drawing.Size(98, 20)
        Me.deFF.TabIndex = 26
        '
        'deFI
        '
        Me.deFI.EditValue = Nothing
        Me.deFI.Location = New System.Drawing.Point(77, 33)
        Me.deFI.Name = "deFI"
        Me.deFI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFI.Size = New System.Drawing.Size(98, 20)
        Me.deFI.TabIndex = 25
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(181, 36)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl4.TabIndex = 24
        Me.LabelControl4.Text = "Fecha Final:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(7, 36)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(63, 13)
        Me.LabelControl3.TabIndex = 23
        Me.LabelControl3.Text = "Fecha Inicial:"
        '
        'sbActualizar
        '
        Me.sbActualizar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.sbActualizar.Appearance.Options.UseFont = True
        Me.sbActualizar.ImageOptions.Image = CType(resources.GetObject("sbActualizar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbActualizar.Location = New System.Drawing.Point(921, 23)
        Me.sbActualizar.Name = "sbActualizar"
        Me.sbActualizar.Size = New System.Drawing.Size(41, 36)
        Me.sbActualizar.TabIndex = 22
        '
        'xfProduccion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1107, 522)
        Me.Controls.Add(Me.gcConsulta)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfProduccion"
        Me.Text = "Registro de Producción Diaria"
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcConsulta.ResumeLayout(False)
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueProyectos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevProyectos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riteDias, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riteHE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.glueEmpleado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevEmpleado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gcConsulta As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcDatos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents deFF As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbActualizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents glueEmpleado As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevEmpleado As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl25 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents riglueProyectos As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevProyectos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents riteDias As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents riteHE As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
End Class
