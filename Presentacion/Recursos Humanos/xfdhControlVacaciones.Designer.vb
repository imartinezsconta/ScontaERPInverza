<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xfdhControlVacaciones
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfdhControlVacaciones))
        Dim WindowsUIButtonImageOptions2 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions3 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions4 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.layoutControl = New DevExpress.XtraLayout.LayoutControl()
        Me.WindowsUIButtonPanel1 = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.lcTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.gcAltasBajas = New DevExpress.XtraGrid.GridControl()
        Me.gcvAltasBajas = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.glueCC = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.gluevCC = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.deFechaInicio = New DevExpress.XtraEditors.DateEdit()
        Me.deFechaFin = New DevExpress.XtraEditors.DateEdit()
        Me.layoutControlGroup = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.itemLabel = New DevExpress.XtraLayout.LayoutControlItem()
        Me.itemGrid = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lcFechaInicial = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lcFechaFinal = New DevExpress.XtraLayout.LayoutControlItem()
        Me.EmptySpaceItem1 = New DevExpress.XtraLayout.EmptySpaceItem()
        Me.EmptySpaceItem2 = New DevExpress.XtraLayout.EmptySpaceItem()
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.layoutControl.SuspendLayout()
        CType(Me.gcAltasBajas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcvAltasBajas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaInicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaInicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutControlGroup, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.itemLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.itemGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lcFechaInicial, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lcFechaFinal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmptySpaceItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmptySpaceItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'layoutControl
        '
        Me.layoutControl.AllowCustomization = False
        Me.layoutControl.Controls.Add(Me.WindowsUIButtonPanel1)
        Me.layoutControl.Controls.Add(Me.lcTitulo)
        Me.layoutControl.Controls.Add(Me.gcAltasBajas)
        Me.layoutControl.Controls.Add(Me.deFechaInicio)
        Me.layoutControl.Controls.Add(Me.deFechaFin)
        Me.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.layoutControl.Location = New System.Drawing.Point(0, 0)
        Me.layoutControl.Name = "layoutControl"
        Me.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(836, 309, 650, 400)
        Me.layoutControl.Root = Me.layoutControlGroup
        Me.layoutControl.Size = New System.Drawing.Size(960, 579)
        Me.layoutControl.TabIndex = 1
        '
        'WindowsUIButtonPanel1
        '
        Me.WindowsUIButtonPanel1.BackColor = System.Drawing.SystemColors.WindowFrame
        WindowsUIButtonImageOptions1.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions2.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions2.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions3.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions3.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions4.EnableTransparency = True
        WindowsUIButtonImageOptions4.Image = CType(resources.GetObject("WindowsUIButtonImageOptions4.Image"), System.Drawing.Image)
        WindowsUIButtonImageOptions4.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions4.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.WindowsUIButtonPanel1.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Buscar", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "aceptar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Impresión Individual", True, WindowsUIButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "imprimir", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Impresión Global", True, WindowsUIButtonImageOptions3, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Impresión Global", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Cerrar", True, WindowsUIButtonImageOptions4, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, Nothing, -1, False)})
        Me.WindowsUIButtonPanel1.ForeColor = System.Drawing.Color.GhostWhite
        Me.WindowsUIButtonPanel1.Location = New System.Drawing.Point(2, 515)
        Me.WindowsUIButtonPanel1.Name = "WindowsUIButtonPanel1"
        Me.WindowsUIButtonPanel1.Size = New System.Drawing.Size(956, 62)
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
        Me.lcTitulo.Size = New System.Drawing.Size(900, 34)
        Me.lcTitulo.StyleController = Me.layoutControl
        Me.lcTitulo.TabIndex = 4
        Me.lcTitulo.Text = "Seleccione el Colaborador"
        '
        'gcAltasBajas
        '
        Me.gcAltasBajas.Location = New System.Drawing.Point(5, 60)
        Me.gcAltasBajas.MainView = Me.gcvAltasBajas
        Me.gcAltasBajas.Name = "gcAltasBajas"
        Me.gcAltasBajas.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.glueCC})
        Me.gcAltasBajas.Size = New System.Drawing.Size(950, 453)
        Me.gcAltasBajas.TabIndex = 2
        Me.gcAltasBajas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gcvAltasBajas})
        '
        'gcvAltasBajas
        '
        Me.gcvAltasBajas.GridControl = Me.gcAltasBajas
        Me.gcvAltasBajas.Name = "gcvAltasBajas"
        Me.gcvAltasBajas.OptionsCustomization.AllowColumnMoving = False
        Me.gcvAltasBajas.OptionsCustomization.AllowGroup = False
        Me.gcvAltasBajas.OptionsCustomization.AllowQuickHideColumns = False
        Me.gcvAltasBajas.OptionsMenu.EnableColumnMenu = False
        Me.gcvAltasBajas.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gcvAltasBajas.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never
        Me.gcvAltasBajas.OptionsView.ShowGroupPanel = False
        Me.gcvAltasBajas.OptionsView.ShowIndicator = False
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
        Me.gluevCC.OptionsView.ShowGroupPanel = False
        Me.gluevCC.PreviewFieldName = "prueba"
        '
        'deFechaInicio
        '
        Me.deFechaInicio.EditValue = Nothing
        Me.deFechaInicio.Location = New System.Drawing.Point(100, 36)
        Me.deFechaInicio.Name = "deFechaInicio"
        Me.deFechaInicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaInicio.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaInicio.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFechaInicio.Size = New System.Drawing.Size(339, 20)
        Me.deFechaInicio.StyleController = Me.layoutControl
        Me.deFechaInicio.TabIndex = 7
        '
        'deFechaFin
        '
        Me.deFechaFin.EditValue = Nothing
        Me.deFechaFin.Location = New System.Drawing.Point(503, 36)
        Me.deFechaFin.Name = "deFechaFin"
        Me.deFechaFin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaFin.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaFin.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFechaFin.Size = New System.Drawing.Size(417, 20)
        Me.deFechaFin.StyleController = Me.layoutControl
        Me.deFechaFin.TabIndex = 8
        '
        'layoutControlGroup
        '
        Me.layoutControlGroup.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.layoutControlGroup.GroupBordersVisible = False
        Me.layoutControlGroup.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.itemLabel, Me.itemGrid, Me.LayoutControlItem1, Me.lcFechaInicial, Me.lcFechaFinal, Me.EmptySpaceItem1, Me.EmptySpaceItem2})
        Me.layoutControlGroup.Name = "Root"
        Me.layoutControlGroup.Padding = New DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0)
        Me.layoutControlGroup.Size = New System.Drawing.Size(960, 579)
        Me.layoutControlGroup.TextVisible = False
        '
        'itemLabel
        '
        Me.itemLabel.Control = Me.lcTitulo
        Me.itemLabel.Location = New System.Drawing.Point(0, 0)
        Me.itemLabel.MinSize = New System.Drawing.Size(18, 34)
        Me.itemLabel.Name = "itemLabel"
        Me.itemLabel.Padding = New DevExpress.XtraLayout.Utils.Padding(30, 30, 0, 0)
        Me.itemLabel.Size = New System.Drawing.Size(960, 34)
        Me.itemLabel.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.itemLabel.TextSize = New System.Drawing.Size(0, 0)
        Me.itemLabel.TextVisible = False
        '
        'itemGrid
        '
        Me.itemGrid.Control = Me.gcAltasBajas
        Me.itemGrid.Location = New System.Drawing.Point(0, 58)
        Me.itemGrid.MinSize = New System.Drawing.Size(100, 20)
        Me.itemGrid.Name = "itemGrid"
        Me.itemGrid.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 2, 0)
        Me.itemGrid.Size = New System.Drawing.Size(960, 455)
        Me.itemGrid.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.itemGrid.TextSize = New System.Drawing.Size(0, 0)
        Me.itemGrid.TextVisible = False
        '
        'LayoutControlItem1
        '
        Me.LayoutControlItem1.Control = Me.WindowsUIButtonPanel1
        Me.LayoutControlItem1.Location = New System.Drawing.Point(0, 513)
        Me.LayoutControlItem1.MinSize = New System.Drawing.Size(4, 59)
        Me.LayoutControlItem1.Name = "LayoutControlItem1"
        Me.LayoutControlItem1.Size = New System.Drawing.Size(960, 66)
        Me.LayoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem1.TextVisible = False
        '
        'lcFechaInicial
        '
        Me.lcFechaInicial.Control = Me.deFechaInicio
        Me.lcFechaInicial.Location = New System.Drawing.Point(38, 34)
        Me.lcFechaInicial.Name = "lcFechaInicial"
        Me.lcFechaInicial.Size = New System.Drawing.Size(403, 24)
        Me.lcFechaInicial.Text = "Fecha Inicio"
        Me.lcFechaInicial.TextSize = New System.Drawing.Size(57, 13)
        '
        'lcFechaFinal
        '
        Me.lcFechaFinal.Control = Me.deFechaFin
        Me.lcFechaFinal.Location = New System.Drawing.Point(441, 34)
        Me.lcFechaFinal.Name = "lcFechaFinal"
        Me.lcFechaFinal.Size = New System.Drawing.Size(481, 24)
        Me.lcFechaFinal.Text = "Fecha Fin"
        Me.lcFechaFinal.TextSize = New System.Drawing.Size(57, 13)
        '
        'EmptySpaceItem1
        '
        Me.EmptySpaceItem1.AllowHotTrack = False
        Me.EmptySpaceItem1.Location = New System.Drawing.Point(0, 34)
        Me.EmptySpaceItem1.Name = "EmptySpaceItem1"
        Me.EmptySpaceItem1.Size = New System.Drawing.Size(38, 24)
        Me.EmptySpaceItem1.TextSize = New System.Drawing.Size(0, 0)
        '
        'EmptySpaceItem2
        '
        Me.EmptySpaceItem2.AllowHotTrack = False
        Me.EmptySpaceItem2.Location = New System.Drawing.Point(922, 34)
        Me.EmptySpaceItem2.Name = "EmptySpaceItem2"
        Me.EmptySpaceItem2.Size = New System.Drawing.Size(38, 24)
        Me.EmptySpaceItem2.TextSize = New System.Drawing.Size(0, 0)
        '
        'xfdhControlVacaciones
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(960, 579)
        Me.Controls.Add(Me.layoutControl)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfdhControlVacaciones"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pantalla de Reporte de Vacaciones"
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.layoutControl.ResumeLayout(False)
        CType(Me.gcAltasBajas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcvAltasBajas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaInicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaInicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutControlGroup, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.itemLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.itemGrid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lcFechaInicial, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lcFechaFinal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmptySpaceItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmptySpaceItem2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private WithEvents layoutControl As DevExpress.XtraLayout.LayoutControl
    Private WithEvents lcTitulo As DevExpress.XtraEditors.LabelControl
    Private WithEvents gcAltasBajas As DevExpress.XtraGrid.GridControl
    Private WithEvents gcvAltasBajas As DevExpress.XtraGrid.Views.Grid.GridView
    Private WithEvents layoutControlGroup As DevExpress.XtraLayout.LayoutControlGroup
    Private WithEvents itemLabel As DevExpress.XtraLayout.LayoutControlItem
    Private WithEvents itemGrid As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents glueCC As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents gluevCC As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents WindowsUIButtonPanel1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents deFechaInicio As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFechaFin As DevExpress.XtraEditors.DateEdit
    Friend WithEvents lcFechaFinal As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lcFechaInicial As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents EmptySpaceItem1 As DevExpress.XtraLayout.EmptySpaceItem
    Friend WithEvents EmptySpaceItem2 As DevExpress.XtraLayout.EmptySpaceItem
End Class
