<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xffaCopiarCotizacion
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
        Dim WindowsUIButtonImageOptions3 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xffaCopiarCotizacion))
        Dim WindowsUIButtonImageOptions4 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.teValidez = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.deFC = New DevExpress.XtraEditors.DateEdit()
        Me.deFN = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.teIdC = New DevExpress.XtraEditors.TextEdit()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.teNuevaCotizacion = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.deFV = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.wuiBotones = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.teDescripcion = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.teValidez.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFC.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFN.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.teNuevaCotizacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFV.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFV.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'teValidez
        '
        Me.teValidez.Enabled = False
        Me.teValidez.Location = New System.Drawing.Point(104, 49)
        Me.teValidez.Name = "teValidez"
        Me.teValidez.Properties.DisplayFormat.FormatString = "d"
        Me.teValidez.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.teValidez.Properties.EditFormat.FormatString = "d"
        Me.teValidez.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.teValidez.Properties.Mask.EditMask = "d"
        Me.teValidez.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.teValidez.Size = New System.Drawing.Size(125, 20)
        Me.teValidez.TabIndex = 1
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(266, 26)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(85, 13)
        Me.LabelControl3.TabIndex = 4
        Me.LabelControl3.Text = "Fecha Cotización:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(10, 26)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(69, 13)
        Me.LabelControl4.TabIndex = 6
        Me.LabelControl4.Text = "No Cotización:"
        '
        'deFC
        '
        Me.deFC.EditValue = Nothing
        Me.deFC.Location = New System.Drawing.Point(360, 23)
        Me.deFC.Name = "deFC"
        Me.deFC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFC.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFC.Properties.ReadOnly = True
        Me.deFC.Size = New System.Drawing.Size(125, 20)
        Me.deFC.TabIndex = 5
        '
        'deFN
        '
        Me.deFN.EditValue = Nothing
        Me.deFN.Location = New System.Drawing.Point(360, 75)
        Me.deFN.Name = "deFN"
        Me.deFN.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFN.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFN.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFN.Size = New System.Drawing.Size(125, 20)
        Me.deFN.TabIndex = 7
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(10, 52)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(67, 13)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Validez (días):"
        '
        'teIdC
        '
        Me.teIdC.Enabled = False
        Me.teIdC.Location = New System.Drawing.Point(104, 23)
        Me.teIdC.Name = "teIdC"
        Me.teIdC.Properties.DisplayFormat.FormatString = "d"
        Me.teIdC.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.teIdC.Properties.EditFormat.FormatString = "d"
        Me.teIdC.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.teIdC.Properties.Mask.EditMask = "d"
        Me.teIdC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.teIdC.Size = New System.Drawing.Size(125, 20)
        Me.teIdC.TabIndex = 2
        '
        'gcControles
        '
        Me.gcControles.Controls.Add(Me.LabelControl6)
        Me.gcControles.Controls.Add(Me.teDescripcion)
        Me.gcControles.Controls.Add(Me.teNuevaCotizacion)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.LabelControl7)
        Me.gcControles.Controls.Add(Me.deFV)
        Me.gcControles.Controls.Add(Me.LabelControl5)
        Me.gcControles.Controls.Add(Me.teIdC)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Controls.Add(Me.deFN)
        Me.gcControles.Controls.Add(Me.deFC)
        Me.gcControles.Controls.Add(Me.LabelControl4)
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.teValidez)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(520, 203)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Parámetros del Reporte"
        '
        'teNuevaCotizacion
        '
        Me.teNuevaCotizacion.Enabled = False
        Me.teNuevaCotizacion.Location = New System.Drawing.Point(104, 75)
        Me.teNuevaCotizacion.Name = "teNuevaCotizacion"
        Me.teNuevaCotizacion.Properties.DisplayFormat.FormatString = "d"
        Me.teNuevaCotizacion.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.teNuevaCotizacion.Properties.EditFormat.FormatString = "d"
        Me.teNuevaCotizacion.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.teNuevaCotizacion.Properties.Mask.EditMask = "d"
        Me.teNuevaCotizacion.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.teNuevaCotizacion.Size = New System.Drawing.Size(125, 20)
        Me.teNuevaCotizacion.TabIndex = 17
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(10, 78)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(87, 13)
        Me.LabelControl2.TabIndex = 18
        Me.LabelControl2.Text = "Nueva Cotización:"
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl7.Appearance.Options.UseForeColor = True
        Me.LabelControl7.Location = New System.Drawing.Point(266, 52)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(93, 13)
        Me.LabelControl7.TabIndex = 16
        Me.LabelControl7.Text = "Fecha Vencimiento:"
        '
        'deFV
        '
        Me.deFV.EditValue = Nothing
        Me.deFV.Location = New System.Drawing.Point(360, 49)
        Me.deFV.Name = "deFV"
        Me.deFV.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFV.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFV.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFV.Properties.ReadOnly = True
        Me.deFV.Size = New System.Drawing.Size(125, 20)
        Me.deFV.TabIndex = 15
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(266, 78)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(67, 13)
        Me.LabelControl5.TabIndex = 14
        Me.LabelControl5.Text = "Nueva Fecha:"
        '
        'wuiBotones
        '
        Me.wuiBotones.AppearanceButton.Hovered.BackColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Hovered.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseBackColor = True
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseForeColor = True
        Me.wuiBotones.AppearanceButton.Pressed.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseBackColor = True
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseForeColor = True
        Me.wuiBotones.BackColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer))
        WindowsUIButtonImageOptions3.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions3.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions4.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions4.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.wuiBotones.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Copiar Cotización", True, WindowsUIButtonImageOptions3, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Copiar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Regresar", True, WindowsUIButtonImageOptions4, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Regresar", -1, False)})
        Me.wuiBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.wuiBotones.EnableImageTransparency = True
        Me.wuiBotones.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.wuiBotones.ForeColor = System.Drawing.Color.White
        Me.wuiBotones.Location = New System.Drawing.Point(0, 143)
        Me.wuiBotones.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.wuiBotones.MaximumSize = New System.Drawing.Size(0, 60)
        Me.wuiBotones.MinimumSize = New System.Drawing.Size(60, 60)
        Me.wuiBotones.Name = "wuiBotones"
        Me.wuiBotones.Size = New System.Drawing.Size(520, 60)
        Me.wuiBotones.TabIndex = 17
        Me.wuiBotones.Text = "windowsUIButtonPanelMain"
        '
        'teDescripcion
        '
        Me.teDescripcion.Location = New System.Drawing.Point(104, 101)
        Me.teDescripcion.Name = "teDescripcion"
        Me.teDescripcion.Properties.DisplayFormat.FormatString = "d"
        Me.teDescripcion.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.teDescripcion.Properties.EditFormat.FormatString = "d"
        Me.teDescripcion.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.teDescripcion.Size = New System.Drawing.Size(381, 20)
        Me.teDescripcion.TabIndex = 19
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(10, 104)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl6.TabIndex = 20
        Me.LabelControl6.Text = "Descripción:"
        '
        'xffaCopiarCotizacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(520, 203)
        Me.ControlBox = False
        Me.Controls.Add(Me.wuiBotones)
        Me.Controls.Add(Me.gcControles)
        Me.Name = "xffaCopiarCotizacion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ventana para Copiar Cotización"
        CType(Me.teValidez.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFC.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFN.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.teNuevaCotizacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFV.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFV.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents teValidez As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFC As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFN As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teIdC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Private WithEvents wuiBotones As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFV As DevExpress.XtraEditors.DateEdit
    Friend WithEvents teNuevaCotizacion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teDescripcion As DevExpress.XtraEditors.TextEdit
End Class
