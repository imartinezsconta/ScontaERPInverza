<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class xfHeredarCC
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfHeredarCC))
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.tIdEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.seNivel = New DevExpress.XtraEditors.SpinEdit()
        Me.glueEmpresas = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevEmpresas = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seNivel.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueEmpresas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevEmpresas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gcControles
        '
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.tRS)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Controls.Add(Me.sbSalir)
        Me.gcControles.Controls.Add(Me.sbImprimir)
        Me.gcControles.Controls.Add(Me.tIdEmpresa)
        Me.gcControles.Controls.Add(Me.seNivel)
        Me.gcControles.Controls.Add(Me.glueEmpresas)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(553, 156)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Parámetros del Reporte"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(12, 63)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(84, 13)
        Me.LabelControl3.TabIndex = 5
        Me.LabelControl3.Text = "Empresa Destino:"
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(168, 34)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.DisplayFormat.FormatString = "d"
        Me.tRS.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.EditFormat.FormatString = "d"
        Me.tRS.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.Mask.EditMask = "d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tRS.Size = New System.Drawing.Size(281, 20)
        Me.tRS.TabIndex = 2
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(456, 37)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(27, 13)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Nivel:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(12, 37)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(80, 13)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Empresa Origen:"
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
        Me.sbSalir.Location = New System.Drawing.Point(279, 99)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 8
        Me.sbSalir.Text = "Salir"
        '
        'sbImprimir
        '
        Me.sbImprimir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbImprimir.Appearance.Font = New System.Drawing.Font("Tw Cen MT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.sbImprimir.Location = New System.Drawing.Point(161, 99)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(112, 37)
        Me.sbImprimir.TabIndex = 7
        Me.sbImprimir.Text = "Copiar"
        '
        'tIdEmpresa
        '
        Me.tIdEmpresa.Enabled = False
        Me.tIdEmpresa.Location = New System.Drawing.Point(103, 34)
        Me.tIdEmpresa.Name = "tIdEmpresa"
        Me.tIdEmpresa.Properties.DisplayFormat.FormatString = "d"
        Me.tIdEmpresa.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tIdEmpresa.Properties.EditFormat.FormatString = "d"
        Me.tIdEmpresa.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tIdEmpresa.Properties.Mask.EditMask = "d"
        Me.tIdEmpresa.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tIdEmpresa.Size = New System.Drawing.Size(62, 20)
        Me.tIdEmpresa.TabIndex = 1
        '
        'seNivel
        '
        Me.seNivel.EditValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.seNivel.Location = New System.Drawing.Point(489, 34)
        Me.seNivel.Name = "seNivel"
        Me.seNivel.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.seNivel.Properties.DisplayFormat.FormatString = "n0"
        Me.seNivel.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.seNivel.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.seNivel.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.[Default]
        Me.seNivel.Properties.Mask.EditMask = "n0"
        Me.seNivel.Properties.MaxValue = New Decimal(New Integer() {7, 0, 0, 0})
        Me.seNivel.Size = New System.Drawing.Size(42, 20)
        Me.seNivel.TabIndex = 4
        '
        'glueEmpresas
        '
        Me.glueEmpresas.Location = New System.Drawing.Point(103, 60)
        Me.glueEmpresas.Name = "glueEmpresas"
        Me.glueEmpresas.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueEmpresas.Properties.NullText = ""
        Me.glueEmpresas.Properties.PopupView = Me.gluevEmpresas
        Me.glueEmpresas.Size = New System.Drawing.Size(428, 20)
        Me.glueEmpresas.TabIndex = 6
        '
        'gluevEmpresas
        '
        Me.gluevEmpresas.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevEmpresas.Name = "gluevEmpresas"
        Me.gluevEmpresas.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevEmpresas.OptionsView.ShowGroupPanel = False
        '
        'xfHeredarCC
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(553, 156)
        Me.ControlBox = False
        Me.Controls.Add(Me.gcControles)
        Me.Name = "xfHeredarCC"
        Me.Text = "Pantalla para Heredar Catálogo Contable"
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seNivel.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueEmpresas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevEmpresas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents tIdEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents seNivel As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueEmpresas As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevEmpresas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
End Class
