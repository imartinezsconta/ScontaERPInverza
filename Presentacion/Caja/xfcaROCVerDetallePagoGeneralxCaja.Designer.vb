<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xfcaROCVerDetallePagoGeneralxCaja
    Inherits DevExpress.XtraEditors.XtraForm
    ''' <summary>
    ''' Required designer variable.
    ''' </summary>
    Private components As System.ComponentModel.IContainer = Nothing

    ''' <summary>
    ''' Clean up any resources being used.
    ''' </summary>
    ''' <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso (components IsNot Nothing) Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

#Region "Windows Form Designer generated code"

    ''' <summary>
    ''' Required method for Designer support - do not modify
    ''' the contents of this method with the code editor.
    ''' </summary>
    '''
    Private Sub InitializeComponent()
        Dim WindowsUIButtonImageOptions3 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfcaROCVerDetallePagoGeneralxCaja))
        Dim WindowsUIButtonImageOptions4 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.dataLayoutControl1 = New DevExpress.XtraDataLayout.DataLayoutControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riteAncho = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritePosicionX = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritePosicionY = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.riteLetra = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.RepositoryItemTextEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.glueCaja = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCaja = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.lcgMain = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.LayoutControlItem13 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem11 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.wuiBotones = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        CType(Me.dataLayoutControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.dataLayoutControl1.SuspendLayout()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riteAncho, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritePosicionX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritePosicionY, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riteLetra, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCaja.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCaja, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lcgMain, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem11, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dataLayoutControl1
        '
        Me.dataLayoutControl1.AllowCustomization = False
        Me.dataLayoutControl1.Controls.Add(Me.GroupControl1)
        Me.dataLayoutControl1.Controls.Add(Me.glueCaja)
        Me.dataLayoutControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dataLayoutControl1.Location = New System.Drawing.Point(0, 0)
        Me.dataLayoutControl1.Name = "dataLayoutControl1"
        Me.dataLayoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(716, 192, 650, 400)
        Me.dataLayoutControl1.Root = Me.lcgMain
        Me.dataLayoutControl1.Size = New System.Drawing.Size(1147, 455)
        Me.dataLayoutControl1.TabIndex = 0
        '
        'GroupControl1
        '
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 12.0!)
        Me.GroupControl1.AppearanceCaption.ForeColor = System.Drawing.Color.Navy
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.AppearanceCaption.Options.UseForeColor = True
        Me.GroupControl1.Controls.Add(Me.gcDatos)
        Me.GroupControl1.Location = New System.Drawing.Point(12, 42)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1123, 401)
        Me.GroupControl1.TabIndex = 21
        Me.GroupControl1.Text = "Lista de Registros"
        '
        'gcDatos
        '
        Me.gcDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatos.Font = New System.Drawing.Font("Arial Narrow", 12.0!)
        Me.gcDatos.Location = New System.Drawing.Point(2, 27)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.riteAncho, Me.ritePosicionX, Me.ritePosicionY, Me.riteLetra, Me.RepositoryItemTextEdit2})
        Me.gcDatos.Size = New System.Drawing.Size(1119, 372)
        Me.gcDatos.TabIndex = 0
        Me.gcDatos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatos})
        '
        'gvDatos
        '
        Me.gvDatos.GridControl = Me.gcDatos
        Me.gvDatos.Name = "gvDatos"
        Me.gvDatos.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.Click
        Me.gvDatos.OptionsEditForm.ShowOnDoubleClick = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvDatos.OptionsSelection.MultiSelect = True
        Me.gvDatos.OptionsView.ShowAutoFilterRow = True
        Me.gvDatos.OptionsView.ShowFooter = True
        Me.gvDatos.OptionsView.ShowGroupPanel = False
        '
        'riteAncho
        '
        Me.riteAncho.AutoHeight = False
        Me.riteAncho.Name = "riteAncho"
        '
        'ritePosicionX
        '
        Me.ritePosicionX.AutoHeight = False
        Me.ritePosicionX.Name = "ritePosicionX"
        '
        'ritePosicionY
        '
        Me.ritePosicionY.AutoHeight = False
        Me.ritePosicionY.Name = "ritePosicionY"
        '
        'riteLetra
        '
        Me.riteLetra.AutoHeight = False
        Me.riteLetra.Name = "riteLetra"
        '
        'RepositoryItemTextEdit2
        '
        Me.RepositoryItemTextEdit2.AutoHeight = False
        Me.RepositoryItemTextEdit2.Name = "RepositoryItemTextEdit2"
        '
        'glueCaja
        '
        Me.glueCaja.Location = New System.Drawing.Point(107, 12)
        Me.glueCaja.Name = "glueCaja"
        Me.glueCaja.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueCaja.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.glueCaja.Properties.Appearance.Options.UseFont = True
        Me.glueCaja.Properties.Appearance.Options.UseForeColor = True
        Me.glueCaja.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCaja.Properties.PopupView = Me.gluevCaja
        Me.glueCaja.Size = New System.Drawing.Size(1028, 26)
        Me.glueCaja.StyleController = Me.dataLayoutControl1
        Me.glueCaja.TabIndex = 19
        '
        'gluevCaja
        '
        Me.gluevCaja.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCaja.Name = "gluevCaja"
        Me.gluevCaja.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCaja.OptionsView.ShowAutoFilterRow = True
        Me.gluevCaja.OptionsView.ShowGroupPanel = False
        '
        'lcgMain
        '
        Me.lcgMain.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.lcgMain.GroupBordersVisible = False
        Me.lcgMain.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.LayoutControlItem13, Me.LayoutControlItem11})
        Me.lcgMain.Name = "Root"
        Me.lcgMain.Size = New System.Drawing.Size(1147, 455)
        Me.lcgMain.TextVisible = False
        '
        'LayoutControlItem13
        '
        Me.LayoutControlItem13.Control = Me.GroupControl1
        Me.LayoutControlItem13.Location = New System.Drawing.Point(0, 30)
        Me.LayoutControlItem13.Name = "LayoutControlItem13"
        Me.LayoutControlItem13.Size = New System.Drawing.Size(1127, 405)
        Me.LayoutControlItem13.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem13.TextVisible = False
        '
        'LayoutControlItem11
        '
        Me.LayoutControlItem11.AppearanceItemCaption.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold)
        Me.LayoutControlItem11.AppearanceItemCaption.ForeColor = System.Drawing.Color.Navy
        Me.LayoutControlItem11.AppearanceItemCaption.Options.UseFont = True
        Me.LayoutControlItem11.AppearanceItemCaption.Options.UseForeColor = True
        Me.LayoutControlItem11.Control = Me.glueCaja
        Me.LayoutControlItem11.CustomizationFormText = "Id Caja:"
        Me.LayoutControlItem11.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlItem11.Name = "LayoutControlItem11"
        Me.LayoutControlItem11.Size = New System.Drawing.Size(1127, 30)
        Me.LayoutControlItem11.Text = "Id Caja:"
        Me.LayoutControlItem11.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.LayoutControlItem11.TextSize = New System.Drawing.Size(90, 20)
        Me.LayoutControlItem11.TextToControlDistance = 5
        '
        'wuiBotones
        '
        Me.wuiBotones.AppearanceButton.Hovered.BackColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Hovered.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.wuiBotones.AppearanceButton.Hovered.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseBackColor = True
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseFont = True
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseForeColor = True
        Me.wuiBotones.AppearanceButton.Normal.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.wuiBotones.AppearanceButton.Normal.Options.UseFont = True
        Me.wuiBotones.AppearanceButton.Pressed.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Pressed.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.wuiBotones.AppearanceButton.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseBackColor = True
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseFont = True
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseForeColor = True
        Me.wuiBotones.BackColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer))
        WindowsUIButtonImageOptions3.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions3.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions4.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions4.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.wuiBotones.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Borrar Pago", True, WindowsUIButtonImageOptions3, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, False, "Borrar Pago", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Regresar", True, WindowsUIButtonImageOptions4, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Regresar", -1, False)})
        Me.wuiBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.wuiBotones.EnableImageTransparency = True
        Me.wuiBotones.ForeColor = System.Drawing.Color.White
        Me.wuiBotones.Location = New System.Drawing.Point(0, 455)
        Me.wuiBotones.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.wuiBotones.MaximumSize = New System.Drawing.Size(0, 80)
        Me.wuiBotones.MinimumSize = New System.Drawing.Size(60, 60)
        Me.wuiBotones.Name = "wuiBotones"
        Me.wuiBotones.Size = New System.Drawing.Size(1147, 60)
        Me.wuiBotones.TabIndex = 3
        Me.wuiBotones.Text = "windowsUIButtonPanelMain"
        '
        'xfcaROCVerDetallePagoGeneralxCaja
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange
        Me.ClientSize = New System.Drawing.Size(1147, 515)
        Me.ControlBox = False
        Me.Controls.Add(Me.dataLayoutControl1)
        Me.Controls.Add(Me.wuiBotones)
        Me.Name = "xfcaROCVerDetallePagoGeneralxCaja"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Visualizar Detalle General de Formas de Pago por Caja"
        CType(Me.dataLayoutControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.dataLayoutControl1.ResumeLayout(False)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riteAncho, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritePosicionX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritePosicionY, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riteLetra, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCaja.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCaja, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lcgMain, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem11, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private WithEvents dataLayoutControl1 As DevExpress.XtraDataLayout.DataLayoutControl
    Private WithEvents lcgMain As DevExpress.XtraLayout.LayoutControlGroup
    Private WithEvents wuiBotones As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcDatos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LayoutControlItem13 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents riteAncho As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritePosicionX As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritePosicionY As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents riteLetra As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents RepositoryItemTextEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents glueCaja As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCaja As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LayoutControlItem11 As DevExpress.XtraLayout.LayoutControlItem
End Class
