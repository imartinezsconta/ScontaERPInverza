<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class xfUbicacion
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
        Me.LueBodegas = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.LuevBodegas = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.CheckEdit1 = New DevExpress.XtraEditors.CheckEdit()
        Me.sbAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.LueBodegas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LuevBodegas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CheckEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LueBodegas
        '
        Me.LueBodegas.Location = New System.Drawing.Point(27, 34)
        Me.LueBodegas.Name = "LueBodegas"
        Me.LueBodegas.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.LueBodegas.Properties.Appearance.Options.UseFont = True
        Me.LueBodegas.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.LueBodegas.Properties.NullText = ""
        Me.LueBodegas.Properties.View = Me.LuevBodegas
        Me.LueBodegas.Size = New System.Drawing.Size(267, 22)
        Me.LueBodegas.TabIndex = 89
        '
        'LuevBodegas
        '
        Me.LuevBodegas.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.LuevBodegas.Name = "LuevBodegas"
        Me.LuevBodegas.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.LuevBodegas.OptionsView.ShowGroupPanel = False
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Location = New System.Drawing.Point(87, 12)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(150, 16)
        Me.LabelControl1.TabIndex = 90
        Me.LabelControl1.Text = "Seleccion de Productos"
        '
        'CheckEdit1
        '
        Me.CheckEdit1.Location = New System.Drawing.Point(126, 62)
        Me.CheckEdit1.Name = "CheckEdit1"
        Me.CheckEdit1.Properties.Caption = "Todos"
        Me.CheckEdit1.Size = New System.Drawing.Size(75, 19)
        Me.CheckEdit1.TabIndex = 91
        '
        'sbAceptar
        '
        Me.sbAceptar.Location = New System.Drawing.Point(78, 87)
        Me.sbAceptar.Name = "sbAceptar"
        Me.sbAceptar.Size = New System.Drawing.Size(75, 23)
        Me.sbAceptar.TabIndex = 92
        Me.sbAceptar.Text = "Aceptar"
        '
        'sbSalir
        '
        Me.sbSalir.Location = New System.Drawing.Point(159, 87)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(75, 23)
        Me.sbSalir.TabIndex = 93
        Me.sbSalir.Text = "Salir"
        '
        'xfUbicacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(315, 121)
        Me.ControlBox = False
        Me.Controls.Add(Me.sbSalir)
        Me.Controls.Add(Me.sbAceptar)
        Me.Controls.Add(Me.CheckEdit1)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.LueBodegas)
        Me.Name = "xfUbicacion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ubicación de Productos"
        CType(Me.LueBodegas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LuevBodegas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CheckEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LueBodegas As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents LuevBodegas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CheckEdit1 As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents sbAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
End Class
