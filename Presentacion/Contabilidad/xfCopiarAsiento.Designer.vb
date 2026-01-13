<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfCopiarAsiento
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfCopiarAsiento))
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.ceMoneda = New DevExpress.XtraEditors.CheckEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.deFecha = New DevExpress.XtraEditors.DateEdit()
        Me.teAsientoNuevo = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbGenerar = New DevExpress.XtraEditors.SimpleButton()
        Me.tIdAsiento = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.ceMoneda.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teAsientoNuevo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdAsiento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gcControles
        '
        Me.gcControles.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcControles.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcControles.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcControles.Appearance.Options.UseBackColor = True
        Me.gcControles.Controls.Add(Me.ceMoneda)
        Me.gcControles.Controls.Add(Me.LabelControl6)
        Me.gcControles.Controls.Add(Me.deFecha)
        Me.gcControles.Controls.Add(Me.teAsientoNuevo)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Controls.Add(Me.tRS)
        Me.gcControles.Controls.Add(Me.sbSalir)
        Me.gcControles.Controls.Add(Me.sbGenerar)
        Me.gcControles.Controls.Add(Me.tIdAsiento)
        Me.gcControles.Controls.Add(Me.LabelControl5)
        Me.gcControles.Controls.Add(Me.LabelControl13)
        Me.gcControles.Controls.Add(Me.LabelControl8)
        Me.gcControles.Controls.Add(Me.tEmpresa)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(620, 179)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Controles de Ingreso de Información"
        '
        'ceMoneda
        '
        Me.ceMoneda.Location = New System.Drawing.Point(118, 102)
        Me.ceMoneda.Name = "ceMoneda"
        Me.ceMoneda.Properties.Caption = "Check=USD$ / Vacío=C$"
        Me.ceMoneda.Size = New System.Drawing.Size(144, 19)
        Me.ceMoneda.TabIndex = 26
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(5, 105)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(103, 13)
        Me.LabelControl6.TabIndex = 25
        Me.LabelControl6.Text = "Moneda para Detalle:"
        '
        'deFecha
        '
        Me.deFecha.EditValue = Nothing
        Me.deFecha.Location = New System.Drawing.Point(118, 76)
        Me.deFecha.Name = "deFecha"
        Me.deFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFecha.Size = New System.Drawing.Size(148, 20)
        Me.deFecha.TabIndex = 8
        '
        'teAsientoNuevo
        '
        Me.teAsientoNuevo.Enabled = False
        Me.teAsientoNuevo.Location = New System.Drawing.Point(460, 50)
        Me.teAsientoNuevo.Name = "teAsientoNuevo"
        Me.teAsientoNuevo.Properties.Mask.EditMask = "(\d|J)\d\d\d\d\d\d\d\d\d\d\d\d\d"
        Me.teAsientoNuevo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.teAsientoNuevo.Size = New System.Drawing.Size(148, 20)
        Me.teAsientoNuevo.TabIndex = 6
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(367, 53)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(87, 13)
        Me.LabelControl1.TabIndex = 5
        Me.LabelControl1.Text = "Id Asiento Nuevo:"
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(192, 24)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.DisplayFormat.FormatString = "d"
        Me.tRS.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.EditFormat.FormatString = "d"
        Me.tRS.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.Mask.EditMask = "d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tRS.Size = New System.Drawing.Size(416, 20)
        Me.tRS.TabIndex = 2
        '
        'sbSalir
        '
        Me.sbSalir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbSalir.Appearance.Font = New System.Drawing.Font("Tw Cen MT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.sbSalir.Location = New System.Drawing.Point(337, 128)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 10
        Me.sbSalir.Text = "Regresar"
        '
        'sbGenerar
        '
        Me.sbGenerar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbGenerar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbGenerar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.sbGenerar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbGenerar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbGenerar.Appearance.Options.UseBackColor = True
        Me.sbGenerar.Appearance.Options.UseFont = True
        Me.sbGenerar.Appearance.Options.UseForeColor = True
        Me.sbGenerar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbGenerar.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.addnewdatasource_32x324
        Me.sbGenerar.Location = New System.Drawing.Point(192, 128)
        Me.sbGenerar.Name = "sbGenerar"
        Me.sbGenerar.Size = New System.Drawing.Size(139, 37)
        Me.sbGenerar.TabIndex = 9
        Me.sbGenerar.Text = "Generar Asiento"
        '
        'tIdAsiento
        '
        Me.tIdAsiento.Enabled = False
        Me.tIdAsiento.Location = New System.Drawing.Point(118, 50)
        Me.tIdAsiento.Name = "tIdAsiento"
        Me.tIdAsiento.Properties.Mask.EditMask = "(\d|J)\d\d\d\d\d\d\d\d\d\d\d\d\d"
        Me.tIdAsiento.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tIdAsiento.Size = New System.Drawing.Size(148, 20)
        Me.tIdAsiento.TabIndex = 4
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(5, 53)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(88, 13)
        Me.LabelControl5.TabIndex = 3
        Me.LabelControl5.Text = "Id Asiento Origen:"
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl13.Appearance.Options.UseForeColor = True
        Me.LabelControl13.Location = New System.Drawing.Point(5, 79)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(33, 13)
        Me.LabelControl13.TabIndex = 7
        Me.LabelControl13.Text = "Fecha:"
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl8.Appearance.Options.UseForeColor = True
        Me.LabelControl8.Location = New System.Drawing.Point(5, 27)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl8.TabIndex = 0
        Me.LabelControl8.Text = "Id Empresa:"
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(118, 24)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Size = New System.Drawing.Size(68, 20)
        Me.tEmpresa.TabIndex = 1
        '
        'xfCopiarAsiento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(620, 179)
        Me.ControlBox = False
        Me.Controls.Add(Me.gcControles)
        Me.Name = "xfCopiarAsiento"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Ventana para Copiar un Asiento de Diario"
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.ceMoneda.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teAsientoNuevo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdAsiento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbGenerar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents tIdAsiento As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents teAsientoNuevo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents deFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents ceMoneda As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
End Class
