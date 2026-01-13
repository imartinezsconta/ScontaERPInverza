<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class xfInputBox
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
        Me.sbAceptar = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.tContraseña = New DevExpress.XtraEditors.TextEdit
        CType(Me.tContraseña.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'sbAceptar
        '
        Me.sbAceptar.Location = New System.Drawing.Point(74, 57)
        Me.sbAceptar.Name = "sbAceptar"
        Me.sbAceptar.Size = New System.Drawing.Size(59, 23)
        Me.sbAceptar.TabIndex = 0
        Me.sbAceptar.Text = "Aceptar"
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(17, 12)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(148, 13)
        Me.LabelControl1.TabIndex = 2
        Me.LabelControl1.Text = "Por favor digite la Contraseña:"
        '
        'tContraseña
        '
        Me.tContraseña.Location = New System.Drawing.Point(17, 31)
        Me.tContraseña.Name = "tContraseña"
        Me.tContraseña.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.tContraseña.Size = New System.Drawing.Size(177, 20)
        Me.tContraseña.TabIndex = 3
        '
        'xfInputBox
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(210, 92)
        Me.ControlBox = False
        Me.Controls.Add(Me.tContraseña)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.sbAceptar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "xfInputBox"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "xfInputBox"
        CType(Me.tContraseña.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents sbAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tContraseña As DevExpress.XtraEditors.TextEdit
End Class
