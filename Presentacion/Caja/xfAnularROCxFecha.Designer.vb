<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfAnularROCxFecha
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfAnularROCxFecha))
        Me.gvDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ritteMontoC = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritteMontoD = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.gcParametros = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl()
        Me.tTC = New DevExpress.XtraEditors.TextEdit()
        Me.deFA = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.deFF = New DevExpress.XtraEditors.DateEdit()
        Me.deFI = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.sbActualizar = New DevExpress.XtraEditors.SimpleButton()
        Me.gcConsulta = New DevExpress.XtraEditors.GroupControl()
        Me.tRazonAnulacion = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritteMontoC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritteMontoD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcParametros, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcParametros.SuspendLayout()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFA.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcConsulta.SuspendLayout()
        CType(Me.tRazonAnulacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        GridLevelNode1.LevelTemplate = Me.gvDetalle
        GridLevelNode1.RelationName = "Detalle"
        Me.gcRegistros.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.gcRegistros.Location = New System.Drawing.Point(2, 20)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritteMontoC, Me.ritteMontoD})
        Me.gcRegistros.Size = New System.Drawing.Size(1021, 238)
        Me.gcRegistros.TabIndex = 4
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
        Me.gvRegistros.Appearance.SelectedRow.Font = New System.Drawing.Font("Cambria", 8.25!)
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
        Me.sbSalir.Location = New System.Drawing.Point(871, 23)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 36
        Me.sbSalir.Text = "Salir"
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
        Me.sbAceptar.ImageOptions.Image = CType(resources.GetObject("sbAceptar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbAceptar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbAceptar.Location = New System.Drawing.Point(753, 23)
        Me.sbAceptar.Name = "sbAceptar"
        Me.sbAceptar.Size = New System.Drawing.Size(112, 37)
        Me.sbAceptar.TabIndex = 35
        Me.sbAceptar.Text = "Anular"
        '
        'gcParametros
        '
        Me.gcParametros.Controls.Add(Me.LabelControl1)
        Me.gcParametros.Controls.Add(Me.tRazonAnulacion)
        Me.gcParametros.Controls.Add(Me.LabelControl20)
        Me.gcParametros.Controls.Add(Me.tTC)
        Me.gcParametros.Controls.Add(Me.deFA)
        Me.gcParametros.Controls.Add(Me.LabelControl7)
        Me.gcParametros.Controls.Add(Me.deFF)
        Me.gcParametros.Controls.Add(Me.deFI)
        Me.gcParametros.Controls.Add(Me.LabelControl5)
        Me.gcParametros.Controls.Add(Me.LabelControl6)
        Me.gcParametros.Controls.Add(Me.sbActualizar)
        Me.gcParametros.Controls.Add(Me.sbSalir)
        Me.gcParametros.Controls.Add(Me.sbAceptar)
        Me.gcParametros.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcParametros.Location = New System.Drawing.Point(0, 0)
        Me.gcParametros.Name = "gcParametros"
        Me.gcParametros.Size = New System.Drawing.Size(1025, 158)
        Me.gcParametros.TabIndex = 37
        Me.gcParametros.Text = "Parámetros de la Anulación"
        '
        'LabelControl20
        '
        Me.LabelControl20.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl20.Appearance.Options.UseFont = True
        Me.LabelControl20.Location = New System.Drawing.Point(480, 60)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(60, 16)
        Me.LabelControl20.TabIndex = 44
        Me.LabelControl20.Text = "TC Oficial:"
        '
        'tTC
        '
        Me.tTC.Location = New System.Drawing.Point(546, 57)
        Me.tTC.Name = "tTC"
        Me.tTC.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tTC.Properties.Appearance.Options.UseFont = True
        Me.tTC.Properties.Appearance.Options.UseTextOptions = True
        Me.tTC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tTC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tTC.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tTC.Properties.Mask.EditMask = "n4"
        Me.tTC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tTC.Properties.ReadOnly = True
        Me.tTC.Size = New System.Drawing.Size(138, 22)
        Me.tTC.TabIndex = 45
        '
        'deFA
        '
        Me.deFA.EditValue = Nothing
        Me.deFA.Location = New System.Drawing.Point(546, 29)
        Me.deFA.Name = "deFA"
        Me.deFA.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.deFA.Properties.Appearance.Options.UseFont = True
        Me.deFA.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFA.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFA.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFA.Size = New System.Drawing.Size(138, 22)
        Me.deFA.TabIndex = 43
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Appearance.Options.UseForeColor = True
        Me.LabelControl7.Location = New System.Drawing.Point(442, 32)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(98, 16)
        Me.LabelControl7.TabIndex = 42
        Me.LabelControl7.Text = "Fecha Anulación:"
        '
        'deFF
        '
        Me.deFF.EditValue = Nothing
        Me.deFF.Location = New System.Drawing.Point(298, 29)
        Me.deFF.Name = "deFF"
        Me.deFF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.deFF.Properties.Appearance.Options.UseFont = True
        Me.deFF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFF.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFF.Size = New System.Drawing.Size(138, 22)
        Me.deFF.TabIndex = 41
        '
        'deFI
        '
        Me.deFI.EditValue = Nothing
        Me.deFI.Location = New System.Drawing.Point(95, 29)
        Me.deFI.Name = "deFI"
        Me.deFI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.deFI.Properties.Appearance.Options.UseFont = True
        Me.deFI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFI.Size = New System.Drawing.Size(121, 22)
        Me.deFI.TabIndex = 40
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(222, 32)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(70, 16)
        Me.LabelControl5.TabIndex = 39
        Me.LabelControl5.Text = "Fecha Final:"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(13, 32)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(76, 16)
        Me.LabelControl6.TabIndex = 38
        Me.LabelControl6.Text = "Fecha Inicial:"
        '
        'sbActualizar
        '
        Me.sbActualizar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.sbActualizar.Appearance.Options.UseFont = True
        Me.sbActualizar.ImageOptions.Image = CType(resources.GetObject("sbActualizar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbActualizar.Location = New System.Drawing.Point(706, 22)
        Me.sbActualizar.Name = "sbActualizar"
        Me.sbActualizar.Size = New System.Drawing.Size(41, 38)
        Me.sbActualizar.TabIndex = 37
        '
        'gcConsulta
        '
        Me.gcConsulta.Controls.Add(Me.gcRegistros)
        Me.gcConsulta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcConsulta.Location = New System.Drawing.Point(0, 158)
        Me.gcConsulta.Name = "gcConsulta"
        Me.gcConsulta.Size = New System.Drawing.Size(1025, 260)
        Me.gcConsulta.TabIndex = 38
        Me.gcConsulta.Text = "Consulta de Cheques"
        '
        'tRazonAnulacion
        '
        Me.tRazonAnulacion.Location = New System.Drawing.Point(13, 85)
        Me.tRazonAnulacion.Name = "tRazonAnulacion"
        Me.tRazonAnulacion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tRazonAnulacion.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tRazonAnulacion.Properties.Appearance.Options.UseBackColor = True
        Me.tRazonAnulacion.Properties.Appearance.Options.UseFont = True
        Me.tRazonAnulacion.Properties.AutoHeight = False
        Me.tRazonAnulacion.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tRazonAnulacion.Size = New System.Drawing.Size(970, 59)
        Me.tRazonAnulacion.TabIndex = 46
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(13, 63)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(135, 16)
        Me.LabelControl1.TabIndex = 47
        Me.LabelControl1.Text = "Concepto de Anulación:"
        '
        'xfAnularROCxFecha
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1025, 418)
        Me.ControlBox = False
        Me.Controls.Add(Me.gcConsulta)
        Me.Controls.Add(Me.gcParametros)
        Me.MinimizeBox = False
        Me.Name = "xfAnularROCxFecha"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Anular ROC de Caja"
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritteMontoC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritteMontoD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcParametros, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcParametros.ResumeLayout(False)
        Me.gcParametros.PerformLayout()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFA.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcConsulta.ResumeLayout(False)
        CType(Me.tRazonAnulacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents gcParametros As DevExpress.XtraEditors.GroupControl
    Friend WithEvents deFF As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbActualizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents deFA As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gcConsulta As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tTC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents ritteMontoC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritteMontoD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tRazonAnulacion As DevExpress.XtraEditors.TextEdit
End Class
