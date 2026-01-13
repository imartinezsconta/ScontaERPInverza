<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfSelectBancoAnticipoCompras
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfSelectBancoAnticipoCompras))
        Me.glueBanco = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevBanco = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.tCuentaB = New DevExpress.XtraEditors.TextEdit()
        Me.tCuentaC = New DevExpress.XtraEditors.TextEdit()
        Me.tMoneda = New DevExpress.XtraEditors.TextEdit()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.glueProveedor = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevProveedor = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.sbAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.glueBanco.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevBanco, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tCuentaB.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tCuentaC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tMoneda.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.glueProveedor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevProveedor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'glueBanco
        '
        Me.glueBanco.Location = New System.Drawing.Point(8, 49)
        Me.glueBanco.Name = "glueBanco"
        Me.glueBanco.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold)
        Me.glueBanco.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueBanco.Properties.Appearance.Options.UseFont = True
        Me.glueBanco.Properties.Appearance.Options.UseForeColor = True
        Me.glueBanco.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueBanco.Properties.PopupView = Me.gluevBanco
        Me.glueBanco.Size = New System.Drawing.Size(508, 24)
        Me.glueBanco.TabIndex = 0
        '
        'gluevBanco
        '
        Me.gluevBanco.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevBanco.Name = "gluevBanco"
        Me.gluevBanco.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevBanco.OptionsView.ShowGroupPanel = False
        '
        'tCuentaB
        '
        Me.tCuentaB.Location = New System.Drawing.Point(8, 79)
        Me.tCuentaB.Name = "tCuentaB"
        Me.tCuentaB.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCuentaB.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold)
        Me.tCuentaB.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tCuentaB.Properties.Appearance.Options.UseBackColor = True
        Me.tCuentaB.Properties.Appearance.Options.UseFont = True
        Me.tCuentaB.Properties.Appearance.Options.UseForeColor = True
        Me.tCuentaB.Properties.ReadOnly = True
        Me.tCuentaB.Size = New System.Drawing.Size(238, 24)
        Me.tCuentaB.TabIndex = 2
        '
        'tCuentaC
        '
        Me.tCuentaC.Location = New System.Drawing.Point(8, 109)
        Me.tCuentaC.Name = "tCuentaC"
        Me.tCuentaC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCuentaC.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold)
        Me.tCuentaC.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tCuentaC.Properties.Appearance.Options.UseBackColor = True
        Me.tCuentaC.Properties.Appearance.Options.UseFont = True
        Me.tCuentaC.Properties.Appearance.Options.UseForeColor = True
        Me.tCuentaC.Properties.ReadOnly = True
        Me.tCuentaC.Size = New System.Drawing.Size(238, 24)
        Me.tCuentaC.TabIndex = 3
        '
        'tMoneda
        '
        Me.tMoneda.Location = New System.Drawing.Point(8, 139)
        Me.tMoneda.Name = "tMoneda"
        Me.tMoneda.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tMoneda.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold)
        Me.tMoneda.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tMoneda.Properties.Appearance.Options.UseBackColor = True
        Me.tMoneda.Properties.Appearance.Options.UseFont = True
        Me.tMoneda.Properties.Appearance.Options.UseForeColor = True
        Me.tMoneda.Properties.ReadOnly = True
        Me.tMoneda.Size = New System.Drawing.Size(135, 24)
        Me.tMoneda.TabIndex = 4
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.LabelControl5)
        Me.GroupControl1.Controls.Add(Me.glueProveedor)
        Me.GroupControl1.Controls.Add(Me.sbAceptar)
        Me.GroupControl1.Controls.Add(Me.sbSalir)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Controls.Add(Me.glueBanco)
        Me.GroupControl1.Controls.Add(Me.tMoneda)
        Me.GroupControl1.Controls.Add(Me.tCuentaB)
        Me.GroupControl1.Controls.Add(Me.tCuentaC)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Left
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(529, 287)
        Me.GroupControl1.TabIndex = 5
        Me.GroupControl1.Text = "Seleccionar Banco y Numero de cuenta"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(8, 174)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(147, 15)
        Me.LabelControl5.TabIndex = 36
        Me.LabelControl5.Text = "Seleccione el Proveedor:"
        '
        'glueProveedor
        '
        Me.glueProveedor.Location = New System.Drawing.Point(9, 199)
        Me.glueProveedor.Name = "glueProveedor"
        Me.glueProveedor.Properties.Appearance.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold)
        Me.glueProveedor.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueProveedor.Properties.Appearance.Options.UseFont = True
        Me.glueProveedor.Properties.Appearance.Options.UseForeColor = True
        Me.glueProveedor.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueProveedor.Properties.PopupView = Me.gluevProveedor
        Me.glueProveedor.Size = New System.Drawing.Size(507, 24)
        Me.glueProveedor.TabIndex = 35
        '
        'gluevProveedor
        '
        Me.gluevProveedor.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevProveedor.Name = "gluevProveedor"
        Me.gluevProveedor.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevProveedor.OptionsView.ShowGroupPanel = False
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
        'Me.sbAceptar.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.exportmodeldifferences_32x322
        Me.sbAceptar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbAceptar.Location = New System.Drawing.Point(149, 238)
        Me.sbAceptar.Name = "sbAceptar"
        Me.sbAceptar.Size = New System.Drawing.Size(112, 37)
        Me.sbAceptar.TabIndex = 33
        Me.sbAceptar.Text = "Aceptar"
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
        Me.sbSalir.Location = New System.Drawing.Point(267, 238)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 34
        Me.sbSalir.Text = "Salir"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(9, 29)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(121, 15)
        Me.LabelControl1.TabIndex = 6
        Me.LabelControl1.Text = "Elija Banco y Cuenta"
        '
        'xfSelectBancoAnticipoCompras
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(528, 287)
        Me.Controls.Add(Me.GroupControl1)
        Me.Name = "xfSelectBancoAnticipoCompras"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Seleccionar banco y cuenta para Elaborar Cheque"
        Me.TopMost = True
        CType(Me.glueBanco.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevBanco, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCuentaB.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCuentaC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tMoneda.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.glueProveedor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevProveedor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents glueBanco As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevBanco As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents tCuentaB As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tCuentaC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tMoneda As DevExpress.XtraEditors.TextEdit
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueProveedor As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevProveedor As DevExpress.XtraGrid.Views.Grid.GridView
End Class
