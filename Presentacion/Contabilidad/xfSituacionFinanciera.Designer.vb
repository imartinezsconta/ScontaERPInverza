<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class xfSituacionFinanciera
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfSituacionFinanciera))
        Dim WindowsUIButtonImageOptions1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions2 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl()
        Me.seNivel = New DevExpress.XtraEditors.SpinEdit()
        Me.tIdEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.deFI = New DevExpress.XtraEditors.DateEdit()
        Me.deFF = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.rgOpciones = New DevExpress.XtraEditors.RadioGroup()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.chlConversionDolar = New DevExpress.XtraEditors.CheckEdit()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.wuiBotones = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.ceSCAnual = New DevExpress.XtraEditors.CheckEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.seNivel.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rgOpciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.chlConversionDolar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ceSCAnual.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'seNivel
        '
        Me.seNivel.EditValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.seNivel.Location = New System.Drawing.Point(418, 173)
        Me.seNivel.Name = "seNivel"
        Me.seNivel.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.seNivel.Properties.DisplayFormat.FormatString = "n0"
        Me.seNivel.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.seNivel.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.seNivel.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.[Default]
        Me.seNivel.Properties.Mask.EditMask = "n0"
        Me.seNivel.Properties.MaxValue = New Decimal(New Integer() {7, 0, 0, 0})
        Me.seNivel.Size = New System.Drawing.Size(42, 20)
        Me.seNivel.TabIndex = 9
        '
        'tIdEmpresa
        '
        Me.tIdEmpresa.Enabled = False
        Me.tIdEmpresa.Location = New System.Drawing.Point(76, 34)
        Me.tIdEmpresa.Name = "tIdEmpresa"
        Me.tIdEmpresa.Properties.DisplayFormat.FormatString = "d"
        Me.tIdEmpresa.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tIdEmpresa.Properties.EditFormat.FormatString = "d"
        Me.tIdEmpresa.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tIdEmpresa.Properties.Mask.EditMask = "d"
        Me.tIdEmpresa.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tIdEmpresa.Size = New System.Drawing.Size(40, 20)
        Me.tIdEmpresa.TabIndex = 1
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(10, 176)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(63, 13)
        Me.LabelControl3.TabIndex = 4
        Me.LabelControl3.Text = "Fecha Inicial:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(205, 176)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl4.TabIndex = 6
        Me.LabelControl4.Text = "Fecha Final:"
        '
        'deFI
        '
        Me.deFI.EditValue = Nothing
        Me.deFI.Location = New System.Drawing.Point(80, 173)
        Me.deFI.Name = "deFI"
        Me.deFI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFI.Size = New System.Drawing.Size(110, 20)
        Me.deFI.TabIndex = 5
        '
        'deFF
        '
        Me.deFF.EditValue = Nothing
        Me.deFF.Location = New System.Drawing.Point(269, 173)
        Me.deFF.Name = "deFF"
        Me.deFF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFF.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFF.Size = New System.Drawing.Size(110, 20)
        Me.deFF.TabIndex = 7
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(12, 37)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Id Empresa:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(385, 176)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(27, 13)
        Me.LabelControl2.TabIndex = 8
        Me.LabelControl2.Text = "Nivel:"
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(122, 34)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.DisplayFormat.FormatString = "d"
        Me.tRS.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.EditFormat.FormatString = "d"
        Me.tRS.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.Mask.EditMask = "d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tRS.Size = New System.Drawing.Size(338, 20)
        Me.tRS.TabIndex = 2
        '
        'rgOpciones
        '
        Me.rgOpciones.Location = New System.Drawing.Point(39, 60)
        Me.rgOpciones.Name = "rgOpciones"
        Me.rgOpciones.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(False, "Mensual"), New DevExpress.XtraEditors.Controls.RadioGroupItem(False, "Mensual Comparativo Mes Anterior"), New DevExpress.XtraEditors.Controls.RadioGroupItem(False, "Comparativo Mes Año Anterior")})
        Me.rgOpciones.Size = New System.Drawing.Size(214, 96)
        Me.rgOpciones.TabIndex = 3
        '
        'gcControles
        '
        Me.gcControles.Controls.Add(Me.ceSCAnual)
        Me.gcControles.Controls.Add(Me.LabelControl6)
        Me.gcControles.Controls.Add(Me.chlConversionDolar)
        Me.gcControles.Controls.Add(Me.rgOpciones)
        Me.gcControles.Controls.Add(Me.tRS)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Controls.Add(Me.sbImprimir)
        Me.gcControles.Controls.Add(Me.deFF)
        Me.gcControles.Controls.Add(Me.deFI)
        Me.gcControles.Controls.Add(Me.LabelControl4)
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.tIdEmpresa)
        Me.gcControles.Controls.Add(Me.seNivel)
        Me.gcControles.Controls.Add(Me.sbSalir)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(520, 295)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Parámetros del Reporte"
        '
        'chlConversionDolar
        '
        Me.chlConversionDolar.Location = New System.Drawing.Point(279, 98)
        Me.chlConversionDolar.Name = "chlConversionDolar"
        Me.chlConversionDolar.Properties.Caption = "Conversion Dolar"
        Me.chlConversionDolar.Properties.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.SvgToggle1
        Me.chlConversionDolar.Size = New System.Drawing.Size(112, 22)
        Me.chlConversionDolar.TabIndex = 14
        '
        'sbImprimir
        '
        Me.sbImprimir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbImprimir.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbImprimir.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbImprimir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.Appearance.Options.UseBackColor = True
        Me.sbImprimir.Appearance.Options.UseFont = True
        Me.sbImprimir.Appearance.Options.UseForeColor = True
        Me.sbImprimir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbImprimir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.AppearanceHovered.Options.UseBackColor = True
        Me.sbImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbImprimir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbImprimir.ImageOptions.Image = CType(resources.GetObject("sbImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbImprimir.Location = New System.Drawing.Point(207, 71)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(10, 10)
        Me.sbImprimir.TabIndex = 10
        Me.sbImprimir.Text = "Imprimir"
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
        Me.sbSalir.Location = New System.Drawing.Point(223, 71)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(10, 10)
        Me.sbSalir.TabIndex = 11
        Me.sbSalir.Text = "Regresar"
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
        WindowsUIButtonImageOptions1.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions2.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions2.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.wuiBotones.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Imprimir", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Imprimir", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Regresar", True, WindowsUIButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Regresar", -1, False)})
        Me.wuiBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.wuiBotones.EnableImageTransparency = True
        Me.wuiBotones.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.wuiBotones.ForeColor = System.Drawing.Color.White
        Me.wuiBotones.Location = New System.Drawing.Point(0, 235)
        Me.wuiBotones.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.wuiBotones.MaximumSize = New System.Drawing.Size(0, 60)
        Me.wuiBotones.MinimumSize = New System.Drawing.Size(60, 60)
        Me.wuiBotones.Name = "wuiBotones"
        Me.wuiBotones.Size = New System.Drawing.Size(520, 60)
        Me.wuiBotones.TabIndex = 17
        Me.wuiBotones.Text = "windowsUIButtonPanelMain"
        '
        'ceSCAnual
        '
        Me.ceSCAnual.Location = New System.Drawing.Point(122, 199)
        Me.ceSCAnual.Name = "ceSCAnual"
        Me.ceSCAnual.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ceSCAnual.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ceSCAnual.Properties.Appearance.Options.UseBackColor = True
        Me.ceSCAnual.Properties.Appearance.Options.UseFont = True
        Me.ceSCAnual.Properties.Caption = "Sin/Cierre Anual"
        Me.ceSCAnual.Properties.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.SvgLock1
        Me.ceSCAnual.Size = New System.Drawing.Size(134, 22)
        Me.ceSCAnual.TabIndex = 16
        Me.ceSCAnual.Visible = False
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(10, 202)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(104, 16)
        Me.LabelControl6.TabIndex = 15
        Me.LabelControl6.Text = "Tipo de Situación:"
        Me.LabelControl6.Visible = False
        '
        'xfSituacionFinanciera
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(520, 295)
        Me.ControlBox = False
        Me.Controls.Add(Me.wuiBotones)
        Me.Controls.Add(Me.gcControles)
        Me.Name = "xfSituacionFinanciera"
        Me.Text = "Ventana para la Configuración del Informe de Situación Financiera"
        CType(Me.seNivel.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rgOpciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.chlConversionDolar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ceSCAnual.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents seNivel As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents tIdEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFF As DevExpress.XtraEditors.DateEdit
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents rgOpciones As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Private WithEvents wuiBotones As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents chlConversionDolar As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents ceSCAnual As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
End Class
