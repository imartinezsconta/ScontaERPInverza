<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xfConfiguraDepartamentoIngreso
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
        Dim WindowsUIButtonImageOptions1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfConfiguraDepartamentoIngreso))
        Me.layoutControl = New DevExpress.XtraLayout.LayoutControl()
        Me.cbTipoOperacion = New System.Windows.Forms.ComboBox()
        Me.WindowsUIButtonPanel1 = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.lcTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.gcIngresoPorDepartamento = New DevExpress.XtraGrid.GridControl()
        Me.gcvIngresoPorDepartamento = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.glueCC = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.gluevCC = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riglueCentroCosto = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevCentroCosto = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.layoutControlGroup = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.itemLabel = New DevExpress.XtraLayout.LayoutControlItem()
        Me.itemGrid = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.layoutControl.SuspendLayout()
        CType(Me.gcIngresoPorDepartamento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcvIngresoPorDepartamento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueCentroCosto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevCentroCosto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutControlGroup, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.itemLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.itemGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'layoutControl
        '
        Me.layoutControl.AllowCustomization = False
        Me.layoutControl.Controls.Add(Me.cbTipoOperacion)
        Me.layoutControl.Controls.Add(Me.WindowsUIButtonPanel1)
        Me.layoutControl.Controls.Add(Me.lcTitulo)
        Me.layoutControl.Controls.Add(Me.gcIngresoPorDepartamento)
        Me.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.layoutControl.Location = New System.Drawing.Point(0, 0)
        Me.layoutControl.Name = "layoutControl"
        Me.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(836, 309, 650, 400)
        Me.layoutControl.Root = Me.layoutControlGroup
        Me.layoutControl.Size = New System.Drawing.Size(826, 579)
        Me.layoutControl.TabIndex = 1
        '
        'cbTipoOperacion
        '
        Me.cbTipoOperacion.FormattingEnabled = True
        Me.cbTipoOperacion.Items.AddRange(New Object() {"Ingreso", "Deducción"})
        Me.cbTipoOperacion.Location = New System.Drawing.Point(109, 43)
        Me.cbTipoOperacion.Name = "cbTipoOperacion"
        Me.cbTipoOperacion.Size = New System.Drawing.Size(217, 21)
        Me.cbTipoOperacion.TabIndex = 6
        '
        'WindowsUIButtonPanel1
        '
        Me.WindowsUIButtonPanel1.BackColor = System.Drawing.SystemColors.WindowFrame
        WindowsUIButtonImageOptions1.EnableTransparency = True
        WindowsUIButtonImageOptions1.Image = CType(resources.GetObject("WindowsUIButtonImageOptions1.Image"), System.Drawing.Image)
        WindowsUIButtonImageOptions1.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.WindowsUIButtonPanel1.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Cerrar", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, Nothing, -1, False)})
        Me.WindowsUIButtonPanel1.ForeColor = System.Drawing.Color.GhostWhite
        Me.WindowsUIButtonPanel1.Location = New System.Drawing.Point(2, 512)
        Me.WindowsUIButtonPanel1.Name = "WindowsUIButtonPanel1"
        Me.WindowsUIButtonPanel1.Size = New System.Drawing.Size(822, 65)
        Me.WindowsUIButtonPanel1.TabIndex = 5
        Me.WindowsUIButtonPanel1.Text = "WindowsUIButtonPanel1"
        '
        'lcTitulo
        '
        Me.lcTitulo.AllowHtmlString = True
        Me.lcTitulo.Appearance.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lcTitulo.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(140, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.lcTitulo.Appearance.Options.UseFont = True
        Me.lcTitulo.Appearance.Options.UseForeColor = True
        Me.lcTitulo.Appearance.Options.UseTextOptions = True
        Me.lcTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.lcTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
        Me.lcTitulo.Location = New System.Drawing.Point(30, 0)
        Me.lcTitulo.Name = "lcTitulo"
        Me.lcTitulo.Padding = New System.Windows.Forms.Padding(0, 3, 13, 6)
        Me.lcTitulo.Size = New System.Drawing.Size(766, 41)
        Me.lcTitulo.StyleController = Me.layoutControl
        Me.lcTitulo.TabIndex = 4
        Me.lcTitulo.Text = "Configuar Cuentas"
        '
        'gcIngresoPorDepartamento
        '
        Me.gcIngresoPorDepartamento.Location = New System.Drawing.Point(5, 68)
        Me.gcIngresoPorDepartamento.MainView = Me.gcvIngresoPorDepartamento
        Me.gcIngresoPorDepartamento.Name = "gcIngresoPorDepartamento"
        Me.gcIngresoPorDepartamento.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.glueCC, Me.riglueCentroCosto})
        Me.gcIngresoPorDepartamento.Size = New System.Drawing.Size(816, 442)
        Me.gcIngresoPorDepartamento.TabIndex = 2
        Me.gcIngresoPorDepartamento.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gcvIngresoPorDepartamento})
        '
        'gcvIngresoPorDepartamento
        '
        Me.gcvIngresoPorDepartamento.GridControl = Me.gcIngresoPorDepartamento
        Me.gcvIngresoPorDepartamento.Name = "gcvIngresoPorDepartamento"
        Me.gcvIngresoPorDepartamento.OptionsCustomization.AllowColumnMoving = False
        Me.gcvIngresoPorDepartamento.OptionsCustomization.AllowGroup = False
        Me.gcvIngresoPorDepartamento.OptionsCustomization.AllowQuickHideColumns = False
        Me.gcvIngresoPorDepartamento.OptionsMenu.EnableColumnMenu = False
        Me.gcvIngresoPorDepartamento.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gcvIngresoPorDepartamento.OptionsView.ShowAutoFilterRow = True
        Me.gcvIngresoPorDepartamento.OptionsView.ShowGroupPanel = False
        Me.gcvIngresoPorDepartamento.OptionsView.ShowIndicator = False
        '
        'glueCC
        '
        Me.glueCC.AutoHeight = False
        Me.glueCC.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCC.Name = "glueCC"
        Me.glueCC.PopupView = Me.gluevCC
        '
        'gluevCC
        '
        Me.gluevCC.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCC.Name = "gluevCC"
        Me.gluevCC.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCC.OptionsView.ShowAutoFilterRow = True
        Me.gluevCC.OptionsView.ShowGroupPanel = False
        Me.gluevCC.PreviewFieldName = "prueba"
        '
        'riglueCentroCosto
        '
        Me.riglueCentroCosto.AutoHeight = False
        Me.riglueCentroCosto.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.riglueCentroCosto.Name = "riglueCentroCosto"
        Me.riglueCentroCosto.PopupView = Me.rigluevCentroCosto
        '
        'rigluevCentroCosto
        '
        Me.rigluevCentroCosto.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.rigluevCentroCosto.Name = "rigluevCentroCosto"
        Me.rigluevCentroCosto.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.rigluevCentroCosto.OptionsView.ShowAutoFilterRow = True
        Me.rigluevCentroCosto.OptionsView.ShowGroupPanel = False
        '
        'layoutControlGroup
        '
        Me.layoutControlGroup.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.layoutControlGroup.GroupBordersVisible = False
        Me.layoutControlGroup.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.itemLabel, Me.itemGrid, Me.LayoutControlItem1, Me.LayoutControlItem2})
        Me.layoutControlGroup.Name = "Root"
        Me.layoutControlGroup.Padding = New DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0)
        Me.layoutControlGroup.Size = New System.Drawing.Size(826, 579)
        Me.layoutControlGroup.TextVisible = False
        '
        'itemLabel
        '
        Me.itemLabel.Control = Me.lcTitulo
        Me.itemLabel.Location = New System.Drawing.Point(0, 0)
        Me.itemLabel.MinSize = New System.Drawing.Size(18, 34)
        Me.itemLabel.Name = "itemLabel"
        Me.itemLabel.Padding = New DevExpress.XtraLayout.Utils.Padding(30, 30, 0, 0)
        Me.itemLabel.Size = New System.Drawing.Size(826, 41)
        Me.itemLabel.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.itemLabel.TextSize = New System.Drawing.Size(0, 0)
        Me.itemLabel.TextVisible = False
        '
        'itemGrid
        '
        Me.itemGrid.Control = Me.gcIngresoPorDepartamento
        Me.itemGrid.Location = New System.Drawing.Point(0, 66)
        Me.itemGrid.MinSize = New System.Drawing.Size(100, 20)
        Me.itemGrid.Name = "itemGrid"
        Me.itemGrid.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 2, 0)
        Me.itemGrid.Size = New System.Drawing.Size(826, 444)
        Me.itemGrid.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.itemGrid.TextSize = New System.Drawing.Size(0, 0)
        Me.itemGrid.TextVisible = False
        '
        'LayoutControlItem1
        '
        Me.LayoutControlItem1.Control = Me.WindowsUIButtonPanel1
        Me.LayoutControlItem1.Location = New System.Drawing.Point(0, 510)
        Me.LayoutControlItem1.MinSize = New System.Drawing.Size(4, 59)
        Me.LayoutControlItem1.Name = "LayoutControlItem1"
        Me.LayoutControlItem1.Size = New System.Drawing.Size(826, 69)
        Me.LayoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem1.TextVisible = False
        '
        'LayoutControlItem2
        '
        Me.LayoutControlItem2.Control = Me.cbTipoOperacion
        Me.LayoutControlItem2.Location = New System.Drawing.Point(0, 41)
        Me.LayoutControlItem2.MinSize = New System.Drawing.Size(103, 25)
        Me.LayoutControlItem2.Name = "LayoutControlItem2"
        Me.LayoutControlItem2.Padding = New DevExpress.XtraLayout.Utils.Padding(30, 500, 2, 2)
        Me.LayoutControlItem2.Size = New System.Drawing.Size(826, 25)
        Me.LayoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.LayoutControlItem2.Text = "Tipo Operación:"
        Me.LayoutControlItem2.TextLocation = DevExpress.Utils.Locations.Left
        Me.LayoutControlItem2.TextSize = New System.Drawing.Size(76, 13)
        '
        'xfConfiguraDepartamentoIngreso
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(826, 579)
        Me.ControlBox = False
        Me.Controls.Add(Me.layoutControl)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfConfiguraDepartamentoIngreso"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.layoutControl.ResumeLayout(False)
        CType(Me.gcIngresoPorDepartamento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcvIngresoPorDepartamento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueCentroCosto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevCentroCosto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutControlGroup, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.itemLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.itemGrid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private WithEvents layoutControl As DevExpress.XtraLayout.LayoutControl
    Private WithEvents lcTitulo As DevExpress.XtraEditors.LabelControl
    Private WithEvents gcIngresoPorDepartamento As DevExpress.XtraGrid.GridControl
    Private WithEvents gcvIngresoPorDepartamento As DevExpress.XtraGrid.Views.Grid.GridView
    Private WithEvents layoutControlGroup As DevExpress.XtraLayout.LayoutControlGroup
    Private WithEvents itemLabel As DevExpress.XtraLayout.LayoutControlItem
    Private WithEvents itemGrid As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents glueCC As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents gluevCC As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents WindowsUIButtonPanel1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents cbTipoOperacion As ComboBox
    Friend WithEvents LayoutControlItem2 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents riglueCentroCosto As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevCentroCosto As DevExpress.XtraGrid.Views.Grid.GridView
End Class
