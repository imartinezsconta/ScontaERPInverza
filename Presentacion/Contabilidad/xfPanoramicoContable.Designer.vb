<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfPanoramicoContable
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
        Dim WindowsUIButtonImageOptions1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfPanoramicoContable))
        Dim WindowsUIButtonImageOptions2 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.glueCC = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCC = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.wuiBotones = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.rgOpciones = New DevExpress.XtraEditors.RadioGroup()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.deFI = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.tIdEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.seNivel = New DevExpress.XtraEditors.SpinEdit()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.ceTodosCC = New DevExpress.XtraEditors.CheckEdit()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.glueCC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rgOpciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seNivel.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ceTodosCC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gcControles
        '
        Me.gcControles.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.gcControles.AppearanceCaption.Options.UseFont = True
        Me.gcControles.Controls.Add(Me.ceTodosCC)
        Me.gcControles.Controls.Add(Me.LabelControl5)
        Me.gcControles.Controls.Add(Me.glueCC)
        Me.gcControles.Controls.Add(Me.wuiBotones)
        Me.gcControles.Controls.Add(Me.rgOpciones)
        Me.gcControles.Controls.Add(Me.tRS)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Controls.Add(Me.sbSalir)
        Me.gcControles.Controls.Add(Me.deFI)
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.tIdEmpresa)
        Me.gcControles.Controls.Add(Me.seNivel)
        Me.gcControles.Controls.Add(Me.sbImprimir)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(474, 268)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Parámetros del Reporte"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(9, 146)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(97, 16)
        Me.LabelControl5.TabIndex = 19
        Me.LabelControl5.Text = "Centro de Costo:"
        '
        'glueCC
        '
        Me.glueCC.Location = New System.Drawing.Point(113, 143)
        Me.glueCC.Name = "glueCC"
        Me.glueCC.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.glueCC.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.glueCC.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueCC.Properties.Appearance.Options.UseFont = True
        Me.glueCC.Properties.Appearance.Options.UseForeColor = True
        Me.glueCC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCC.Properties.PopupView = Me.gluevCC
        Me.glueCC.Size = New System.Drawing.Size(347, 22)
        Me.glueCC.TabIndex = 18
        Me.glueCC.ToolTip = "Utilizar las teclas CTRL+SUPR para colocar el valor null"
        '
        'gluevCC
        '
        Me.gluevCC.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCC.Name = "gluevCC"
        Me.gluevCC.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCC.OptionsView.ShowAutoFilterRow = True
        Me.gluevCC.OptionsView.ShowGroupPanel = False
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
        Me.wuiBotones.Location = New System.Drawing.Point(2, 206)
        Me.wuiBotones.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.wuiBotones.MaximumSize = New System.Drawing.Size(0, 60)
        Me.wuiBotones.MinimumSize = New System.Drawing.Size(60, 60)
        Me.wuiBotones.Name = "wuiBotones"
        Me.wuiBotones.Size = New System.Drawing.Size(470, 60)
        Me.wuiBotones.TabIndex = 17
        Me.wuiBotones.Text = "windowsUIButtonPanelMain"
        '
        'rgOpciones
        '
        Me.rgOpciones.Location = New System.Drawing.Point(113, 93)
        Me.rgOpciones.Name = "rgOpciones"
        Me.rgOpciones.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.rgOpciones.Properties.Appearance.Options.UseFont = True
        Me.rgOpciones.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(False, "Conversion Cordoba"), New DevExpress.XtraEditors.Controls.RadioGroupItem(False, "Conversion Dolar")})
        Me.rgOpciones.Size = New System.Drawing.Size(154, 44)
        Me.rgOpciones.TabIndex = 12
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(181, 37)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.tRS.Properties.Appearance.Options.UseFont = True
        Me.tRS.Properties.DisplayFormat.FormatString = "d"
        Me.tRS.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.EditFormat.FormatString = "d"
        Me.tRS.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.Mask.EditMask = "d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tRS.Size = New System.Drawing.Size(281, 22)
        Me.tRS.TabIndex = 2
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(385, 69)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(32, 16)
        Me.LabelControl2.TabIndex = 8
        Me.LabelControl2.Text = "Nivel:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(9, 40)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(70, 16)
        Me.LabelControl1.TabIndex = 0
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
        Me.sbSalir.Location = New System.Drawing.Point(407, 43)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(10, 10)
        Me.sbSalir.TabIndex = 11
        Me.sbSalir.Text = "Regresar"
        '
        'deFI
        '
        Me.deFI.EditValue = Nothing
        Me.deFI.Location = New System.Drawing.Point(113, 64)
        Me.deFI.Name = "deFI"
        Me.deFI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.deFI.Properties.Appearance.Options.UseFont = True
        Me.deFI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFI.Size = New System.Drawing.Size(154, 22)
        Me.deFI.TabIndex = 5
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(10, 67)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(39, 16)
        Me.LabelControl3.TabIndex = 4
        Me.LabelControl3.Text = "Fecha:"
        '
        'tIdEmpresa
        '
        Me.tIdEmpresa.Enabled = False
        Me.tIdEmpresa.Location = New System.Drawing.Point(113, 37)
        Me.tIdEmpresa.Name = "tIdEmpresa"
        Me.tIdEmpresa.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.tIdEmpresa.Properties.Appearance.Options.UseFont = True
        Me.tIdEmpresa.Properties.DisplayFormat.FormatString = "d"
        Me.tIdEmpresa.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tIdEmpresa.Properties.EditFormat.FormatString = "d"
        Me.tIdEmpresa.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tIdEmpresa.Properties.Mask.EditMask = "d"
        Me.tIdEmpresa.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tIdEmpresa.Size = New System.Drawing.Size(62, 22)
        Me.tIdEmpresa.TabIndex = 1
        '
        'seNivel
        '
        Me.seNivel.EditValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.seNivel.Location = New System.Drawing.Point(420, 64)
        Me.seNivel.Name = "seNivel"
        Me.seNivel.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.seNivel.Properties.Appearance.Options.UseFont = True
        Me.seNivel.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.seNivel.Properties.DisplayFormat.FormatString = "n0"
        Me.seNivel.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.seNivel.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.seNivel.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.[Default]
        Me.seNivel.Properties.Mask.EditMask = "n0"
        Me.seNivel.Properties.MaxValue = New Decimal(New Integer() {7, 0, 0, 0})
        Me.seNivel.Size = New System.Drawing.Size(42, 22)
        Me.seNivel.TabIndex = 9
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
        Me.sbImprimir.Location = New System.Drawing.Point(358, 40)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(10, 10)
        Me.sbImprimir.TabIndex = 10
        Me.sbImprimir.Text = "Imprimir"
        '
        'ceTodosCC
        '
        Me.ceTodosCC.Location = New System.Drawing.Point(9, 172)
        Me.ceTodosCC.Name = "ceTodosCC"
        Me.ceTodosCC.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.ceTodosCC.Properties.Appearance.Options.UseFont = True
        Me.ceTodosCC.Properties.Caption = "Marcar = Todos los Centros de Costos / Vacío = Un Centro de Costo"
        Me.ceTodosCC.Size = New System.Drawing.Size(451, 20)
        Me.ceTodosCC.TabIndex = 20
        '
        'xfPanoramicoContable
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(474, 268)
        Me.ControlBox = False
        Me.Controls.Add(Me.gcControles)
        Me.Name = "xfPanoramicoContable"
        Me.Text = "Ventana para generar el Informe Panorámico Contable"
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.glueCC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rgOpciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seNivel.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ceTodosCC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents deFI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tIdEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents seNivel As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents rgOpciones As DevExpress.XtraEditors.RadioGroup
    Private WithEvents wuiBotones As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueCC As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCC As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ceTodosCC As DevExpress.XtraEditors.CheckEdit
End Class
