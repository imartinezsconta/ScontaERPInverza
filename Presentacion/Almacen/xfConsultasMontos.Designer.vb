<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfConsultasMontos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfConsultasMontos))
        Me.xtcPestañas = New DevExpress.XtraTab.XtraTabControl()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.tenumeropolizas = New DevExpress.XtraEditors.TextEdit()
        Me.grptotalmontosegurofletes = New DevExpress.XtraEditors.GroupControl()
        Me.gcDatosMontosegurosfletes = New DevExpress.XtraGrid.GridControl()
        Me.gvDatosMontosegurofletes = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.grpDetalleMontoPoliza = New DevExpress.XtraEditors.GroupControl()
        Me.gcDatosMontoPolizas = New DevExpress.XtraGrid.GridControl()
        Me.gvDatosMontoPolizas = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.WindowsUIButtonPanel1 = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtcPestañas.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.tenumeropolizas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grptotalmontosegurofletes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grptotalmontosegurofletes.SuspendLayout()
        CType(Me.gcDatosMontosegurosfletes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatosMontosegurofletes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grpDetalleMontoPoliza, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpDetalleMontoPoliza.SuspendLayout()
        CType(Me.gcDatosMontoPolizas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatosMontoPolizas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'xtcPestañas
        '
        Me.xtcPestañas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcPestañas.Location = New System.Drawing.Point(0, 0)
        Me.xtcPestañas.Name = "xtcPestañas"
        Me.xtcPestañas.SelectedTabPage = Me.XtraTabPage1
        Me.xtcPestañas.Size = New System.Drawing.Size(431, 566)
        Me.xtcPestañas.TabIndex = 0
        Me.xtcPestañas.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.AutoScroll = True
        Me.XtraTabPage1.Controls.Add(Me.WindowsUIButtonPanel1)
        Me.XtraTabPage1.Controls.Add(Me.grptotalmontosegurofletes)
        Me.XtraTabPage1.Controls.Add(Me.grpDetalleMontoPoliza)
        Me.XtraTabPage1.Controls.Add(Me.tenumeropolizas)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(425, 538)
        Me.XtraTabPage1.Text = "Consulta"
        '
        'tenumeropolizas
        '
        Me.tenumeropolizas.Location = New System.Drawing.Point(107, 491)
        Me.tenumeropolizas.Name = "tenumeropolizas"
        Me.tenumeropolizas.Size = New System.Drawing.Size(100, 20)
        Me.tenumeropolizas.TabIndex = 2
        '
        'grptotalmontosegurofletes
        '
        Me.grptotalmontosegurofletes.Controls.Add(Me.gcDatosMontosegurosfletes)
        Me.grptotalmontosegurofletes.Dock = System.Windows.Forms.DockStyle.Top
        Me.grptotalmontosegurofletes.Location = New System.Drawing.Point(0, 286)
        Me.grptotalmontosegurofletes.Name = "grptotalmontosegurofletes"
        Me.grptotalmontosegurofletes.Size = New System.Drawing.Size(425, 199)
        Me.grptotalmontosegurofletes.TabIndex = 1
        Me.grptotalmontosegurofletes.Text = "Total Monto Seguros - Fletes"
        '
        'gcDatosMontosegurosfletes
        '
        Me.gcDatosMontosegurosfletes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatosMontosegurosfletes.Location = New System.Drawing.Point(2, 20)
        Me.gcDatosMontosegurosfletes.MainView = Me.gvDatosMontosegurofletes
        Me.gcDatosMontosegurosfletes.Name = "gcDatosMontosegurosfletes"
        Me.gcDatosMontosegurosfletes.Size = New System.Drawing.Size(421, 177)
        Me.gcDatosMontosegurosfletes.TabIndex = 1
        Me.gcDatosMontosegurosfletes.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatosMontosegurofletes})
        '
        'gvDatosMontosegurofletes
        '
        Me.gvDatosMontosegurofletes.GridControl = Me.gcDatosMontosegurosfletes
        Me.gvDatosMontosegurofletes.Name = "gvDatosMontosegurofletes"
        Me.gvDatosMontosegurofletes.OptionsView.ShowFooter = True
        '
        'grpDetalleMontoPoliza
        '
        Me.grpDetalleMontoPoliza.Controls.Add(Me.gcDatosMontoPolizas)
        Me.grpDetalleMontoPoliza.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpDetalleMontoPoliza.Location = New System.Drawing.Point(0, 0)
        Me.grpDetalleMontoPoliza.Name = "grpDetalleMontoPoliza"
        Me.grpDetalleMontoPoliza.Size = New System.Drawing.Size(425, 286)
        Me.grpDetalleMontoPoliza.TabIndex = 0
        Me.grpDetalleMontoPoliza.Text = "Detalle Monto *  Polizas"
        '
        'gcDatosMontoPolizas
        '
        Me.gcDatosMontoPolizas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatosMontoPolizas.Location = New System.Drawing.Point(2, 20)
        Me.gcDatosMontoPolizas.MainView = Me.gvDatosMontoPolizas
        Me.gcDatosMontoPolizas.Name = "gcDatosMontoPolizas"
        Me.gcDatosMontoPolizas.Size = New System.Drawing.Size(421, 264)
        Me.gcDatosMontoPolizas.TabIndex = 0
        Me.gcDatosMontoPolizas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatosMontoPolizas})
        '
        'gvDatosMontoPolizas
        '
        Me.gvDatosMontoPolizas.GridControl = Me.gcDatosMontoPolizas
        Me.gvDatosMontoPolizas.Name = "gvDatosMontoPolizas"
        Me.gvDatosMontoPolizas.OptionsView.ShowFooter = True
        '
        'WindowsUIButtonPanel1
        '
        Me.WindowsUIButtonPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer))
        WindowsUIButtonImageOptions1.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.WindowsUIButtonPanel1.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Regresar", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Regresar", -1, False)})
        Me.WindowsUIButtonPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.WindowsUIButtonPanel1.ForeColor = System.Drawing.Color.White
        Me.WindowsUIButtonPanel1.Location = New System.Drawing.Point(0, 485)
        Me.WindowsUIButtonPanel1.Name = "WindowsUIButtonPanel1"
        Me.WindowsUIButtonPanel1.Size = New System.Drawing.Size(425, 53)
        Me.WindowsUIButtonPanel1.TabIndex = 3
        Me.WindowsUIButtonPanel1.Text = "WindowsUIButtonPanel1"
        '
        'xfConsultasMontos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(431, 566)
        Me.ControlBox = False
        Me.Controls.Add(Me.xtcPestañas)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfConsultasMontos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Consulta de Montos"
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtcPestañas.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.tenumeropolizas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grptotalmontosegurofletes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grptotalmontosegurofletes.ResumeLayout(False)
        CType(Me.gcDatosMontosegurosfletes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatosMontosegurofletes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grpDetalleMontoPoliza, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpDetalleMontoPoliza.ResumeLayout(False)
        CType(Me.gcDatosMontoPolizas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatosMontoPolizas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents xtcPestañas As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents grpDetalleMontoPoliza As DevExpress.XtraEditors.GroupControl
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents grptotalmontosegurofletes As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcDatosMontoPolizas As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatosMontoPolizas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcDatosMontosegurosfletes As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatosMontosegurofletes As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents tenumeropolizas As DevExpress.XtraEditors.TextEdit
    Friend WithEvents WindowsUIButtonPanel1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
End Class
