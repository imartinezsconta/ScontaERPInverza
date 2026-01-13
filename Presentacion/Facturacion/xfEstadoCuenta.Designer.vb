<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfEstadoCuenta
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfEstadoCuenta))
        Me.xtcPestañas = New DevExpress.XtraTab.XtraTabControl()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.DashboardDesigner1 = New DevExpress.DashboardWin.DashboardDesigner()
        Me.group = New DevExpress.XtraEditors.GroupControl()
        Me.sbCargar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.deFF = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.deFI = New DevExpress.XtraEditors.DateEdit()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtcPestañas.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.DashboardDesigner1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.group, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.group.SuspendLayout()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'xtcPestañas
        '
        Me.xtcPestañas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcPestañas.Location = New System.Drawing.Point(0, 0)
        Me.xtcPestañas.Name = "xtcPestañas"
        Me.xtcPestañas.SelectedTabPage = Me.XtraTabPage1
        Me.xtcPestañas.Size = New System.Drawing.Size(1248, 549)
        Me.xtcPestañas.TabIndex = 4
        Me.xtcPestañas.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.DashboardDesigner1)
        Me.XtraTabPage1.Controls.Add(Me.group)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1242, 521)
        Me.XtraTabPage1.Text = "Parámetros para Generar Estados de Cuenta"
        '
        'DashboardDesigner1
        '
        Me.DashboardDesigner1.AllowMaximizeAnimation = True
        Me.DashboardDesigner1.AllowMaximizeDashboardItems = True
        Me.DashboardDesigner1.AllowPrintDashboard = True
        Me.DashboardDesigner1.AllowPrintDashboardItems = True
        Me.DashboardDesigner1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DashboardDesigner1.Location = New System.Drawing.Point(0, 66)
        Me.DashboardDesigner1.Name = "DashboardDesigner1"
        Me.DashboardDesigner1.Size = New System.Drawing.Size(1242, 455)
        Me.DashboardDesigner1.TabIndex = 7
        '
        'group
        '
        Me.group.Controls.Add(Me.sbCargar)
        Me.group.Controls.Add(Me.LabelControl2)
        Me.group.Controls.Add(Me.deFF)
        Me.group.Controls.Add(Me.LabelControl1)
        Me.group.Controls.Add(Me.deFI)
        Me.group.Dock = System.Windows.Forms.DockStyle.Top
        Me.group.Location = New System.Drawing.Point(0, 0)
        Me.group.Name = "group"
        Me.group.Size = New System.Drawing.Size(1242, 66)
        Me.group.TabIndex = 6
        Me.group.Text = "Buscar por rango de Fechas"
        '
        'sbCargar
        '
        Me.sbCargar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCargar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCargar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbCargar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCargar.Appearance.Options.UseBackColor = True
        Me.sbCargar.Appearance.Options.UseFont = True
        Me.sbCargar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCargar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCargar.AppearanceHovered.Options.UseBackColor = True
        Me.sbCargar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCargar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCargar.ImageOptions.Image = CType(resources.GetObject("sbCargar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCargar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCargar.ImageOptions.SvgImage = CType(resources.GetObject("sbCargar.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.sbCargar.Location = New System.Drawing.Point(492, 24)
        Me.sbCargar.Name = "sbCargar"
        Me.sbCargar.Size = New System.Drawing.Size(105, 37)
        Me.sbCargar.TabIndex = 87
        Me.sbCargar.Text = "Cargar"
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(232, 38)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(50, 13)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Fecha Fin:"
        '
        'deFF
        '
        Me.deFF.EditValue = Nothing
        Me.deFF.Location = New System.Drawing.Point(288, 35)
        Me.deFF.Name = "deFF"
        Me.deFF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Size = New System.Drawing.Size(130, 20)
        Me.deFF.TabIndex = 2
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(10, 38)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(61, 13)
        Me.LabelControl1.TabIndex = 1
        Me.LabelControl1.Text = "Fecha Inicio:"
        '
        'deFI
        '
        Me.deFI.EditValue = Nothing
        Me.deFI.Location = New System.Drawing.Point(77, 35)
        Me.deFI.Name = "deFI"
        Me.deFI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Size = New System.Drawing.Size(130, 20)
        Me.deFI.TabIndex = 0
        '
        'xfEstadoCuenta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1248, 549)
        Me.Controls.Add(Me.xtcPestañas)
        Me.Name = "xfEstadoCuenta"
        Me.Text = "Informe de Estados de Cuenta de Clientes"
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtcPestañas.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.DashboardDesigner1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.group, System.ComponentModel.ISupportInitialize).EndInit()
        Me.group.ResumeLayout(False)
        Me.group.PerformLayout()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents xtcPestañas As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents group As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbCargar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFF As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents DashboardDesigner1 As DevExpress.DashboardWin.DashboardDesigner
End Class
