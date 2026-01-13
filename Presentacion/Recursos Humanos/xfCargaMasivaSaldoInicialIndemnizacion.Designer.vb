<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xfCargaMasivaSaldoInicialIndemnizacion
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
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim WindowsUIButtonImageOptions1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfCargaMasivaVacaciones))
        Dim WindowsUIButtonImageOptions2 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions3 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions4 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions5 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions6 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.gvDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.dataLayoutControl1 = New DevExpress.XtraDataLayout.DataLayoutControl()
        Me.LayoutControl1 = New DevExpress.XtraLayout.LayoutControl()
        Me.gcConsulta = New DevExpress.XtraEditors.GroupControl()
        Me.Root = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.LayoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.layoutControlGroup1 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.wuiBotones = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.deFIC = New DevExpress.XtraEditors.DateEdit()
        Me.LayoutControlItem21 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.EmptySpaceItem1 = New DevExpress.XtraLayout.EmptySpaceItem()
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dataLayoutControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.dataLayoutControl1.SuspendLayout()
        CType(Me.LayoutControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LayoutControl1.SuspendLayout()
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcConsulta.SuspendLayout()
        CType(Me.Root, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutControlGroup1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFIC.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFIC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem21, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmptySpaceItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gvDetalle
        '
        Me.gvDetalle.GridControl = Me.gcRegistros
        Me.gvDetalle.Name = "gvDetalle"
        Me.gvDetalle.OptionsView.ColumnAutoWidth = False
        Me.gvDetalle.OptionsView.ShowFooter = True
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        GridLevelNode1.LevelTemplate = Me.gvDetalle
        GridLevelNode1.RelationName = "Detalle"
        Me.gcRegistros.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.gcRegistros.Location = New System.Drawing.Point(2, 20)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.Size = New System.Drawing.Size(1022, 431)
        Me.gcRegistros.TabIndex = 4
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros, Me.gvDetalle})
        '
        'gvRegistros
        '
        Me.gvRegistros.Appearance.FocusedCell.BackColor = System.Drawing.Color.LightSteelBlue
        Me.gvRegistros.Appearance.FocusedCell.BackColor2 = System.Drawing.Color.SteelBlue
        Me.gvRegistros.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvRegistros.Appearance.FocusedRow.BackColor = System.Drawing.Color.LightSteelBlue
        Me.gvRegistros.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.SteelBlue
        Me.gvRegistros.Appearance.FocusedRow.Options.UseBackColor = True
        Me.gvRegistros.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.gvRegistros.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvRegistros.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.gvRegistros.Appearance.Row.Options.UseFont = True
        Me.gvRegistros.Appearance.SelectedRow.BackColor = System.Drawing.Color.Teal
        Me.gvRegistros.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvRegistros.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvRegistros.AppearancePrint.Row.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvRegistros.AppearancePrint.Row.Options.UseFont = True
        Me.gvRegistros.GridControl = Me.gcRegistros
        Me.gvRegistros.Name = "gvRegistros"
        Me.gvRegistros.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvRegistros.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvRegistros.OptionsBehavior.Editable = False
        Me.gvRegistros.OptionsClipboard.AllowExcelFormat = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvRegistros.OptionsClipboard.ClipboardMode = DevExpress.Export.ClipboardMode.Formatted
        Me.gvRegistros.OptionsClipboard.PasteMode = DevExpress.Export.PasteMode.Append
        Me.gvRegistros.OptionsClipboard.ShowProgress = DevExpress.Export.ProgressMode.Always
        Me.gvRegistros.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
        '
        'dataLayoutControl1
        '
        Me.dataLayoutControl1.AllowCustomization = False
        Me.dataLayoutControl1.Controls.Add(Me.LayoutControl1)
        Me.dataLayoutControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dataLayoutControl1.Location = New System.Drawing.Point(0, 0)
        Me.dataLayoutControl1.Name = "dataLayoutControl1"
        Me.dataLayoutControl1.Root = Me.layoutControlGroup1
        Me.dataLayoutControl1.Size = New System.Drawing.Size(1074, 525)
        Me.dataLayoutControl1.TabIndex = 0
        '
        'LayoutControl1
        '
        Me.LayoutControl1.Controls.Add(Me.gcConsulta)
        Me.LayoutControl1.Controls.Add(Me.deFIC)
        Me.LayoutControl1.Location = New System.Drawing.Point(12, 12)
        Me.LayoutControl1.Name = "LayoutControl1"
        Me.LayoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(1113, 261, 650, 400)
        Me.LayoutControl1.Root = Me.Root
        Me.LayoutControl1.Size = New System.Drawing.Size(1050, 501)
        Me.LayoutControl1.TabIndex = 4
        Me.LayoutControl1.Text = "LayoutControl1"
        '
        'gcConsulta
        '
        Me.gcConsulta.Controls.Add(Me.gcRegistros)
        Me.gcConsulta.Location = New System.Drawing.Point(12, 36)
        Me.gcConsulta.Name = "gcConsulta"
        Me.gcConsulta.Size = New System.Drawing.Size(1026, 453)
        Me.gcConsulta.TabIndex = 39
        Me.gcConsulta.Text = "Datos de los Productos"
        '
        'Root
        '
        Me.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.Root.GroupBordersVisible = False
        Me.Root.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.LayoutControlItem2, Me.LayoutControlItem21, Me.EmptySpaceItem1})
        Me.Root.Name = "Root"
        Me.Root.Size = New System.Drawing.Size(1050, 501)
        Me.Root.TextVisible = False
        '
        'LayoutControlItem2
        '
        Me.LayoutControlItem2.Control = Me.gcConsulta
        Me.LayoutControlItem2.Location = New System.Drawing.Point(0, 24)
        Me.LayoutControlItem2.Name = "LayoutControlItem2"
        Me.LayoutControlItem2.Size = New System.Drawing.Size(1030, 457)
        Me.LayoutControlItem2.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem2.TextVisible = False
        '
        'layoutControlGroup1
        '
        Me.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.layoutControlGroup1.GroupBordersVisible = False
        Me.layoutControlGroup1.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.LayoutControlItem1})
        Me.layoutControlGroup1.Name = "Root"
        Me.layoutControlGroup1.Size = New System.Drawing.Size(1074, 525)
        Me.layoutControlGroup1.TextVisible = False
        '
        'LayoutControlItem1
        '
        Me.LayoutControlItem1.Control = Me.LayoutControl1
        Me.LayoutControlItem1.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlItem1.Name = "LayoutControlItem1"
        Me.LayoutControlItem1.Size = New System.Drawing.Size(1054, 505)
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem1.TextVisible = False
        '
        'wuiBotones
        '
        Me.wuiBotones.AppearanceButton.Hovered.BackColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Hovered.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseBackColor = True
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseForeColor = True
        Me.wuiBotones.AppearanceButton.Pressed.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseBackColor = True
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseForeColor = True
        Me.wuiBotones.BackColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer))
        WindowsUIButtonImageOptions1.ImageUri.Uri = "Save;Size32x32;GrayScaled"
        WindowsUIButtonImageOptions1.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions2.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions2.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions3.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions3.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions4.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions4.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions5.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions5.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions6.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions6.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.wuiBotones.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Copiar", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Copiar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Pegar", True, WindowsUIButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Pegar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Limpiar", True, WindowsUIButtonImageOptions3, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Limpiar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Validar", True, WindowsUIButtonImageOptions4, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Validar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Guardar", True, WindowsUIButtonImageOptions5, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Guardar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Regresar", True, WindowsUIButtonImageOptions6, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Regresar", -1, False)})
        Me.wuiBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.wuiBotones.EnableImageTransparency = True
        Me.wuiBotones.ForeColor = System.Drawing.Color.White
        Me.wuiBotones.Location = New System.Drawing.Point(0, 525)
        Me.wuiBotones.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.wuiBotones.MaximumSize = New System.Drawing.Size(0, 60)
        Me.wuiBotones.MinimumSize = New System.Drawing.Size(60, 60)
        Me.wuiBotones.Name = "wuiBotones"
        Me.wuiBotones.Size = New System.Drawing.Size(1074, 60)
        Me.wuiBotones.TabIndex = 3
        Me.wuiBotones.Text = "windowsUIButtonPanelMain"
        '
        'deFIC
        '
        Me.deFIC.EditValue = Nothing
        Me.deFIC.EnterMoveNextControl = True
        Me.deFIC.Location = New System.Drawing.Point(167, 12)
        Me.deFIC.Name = "deFIC"
        Me.deFIC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFIC.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFIC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFIC.Size = New System.Drawing.Size(139, 20)
        Me.deFIC.StyleController = Me.LayoutControl1
        Me.deFIC.TabIndex = 45
        '
        'LayoutControlItem21
        '
        Me.LayoutControlItem21.Control = Me.deFIC
        Me.LayoutControlItem21.CustomizationFormText = "Fecha de corte de Saldo Inicial:"
        Me.LayoutControlItem21.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlItem21.Name = "LayoutControlItem21"
        Me.LayoutControlItem21.Size = New System.Drawing.Size(298, 24)
        Me.LayoutControlItem21.Text = "Fecha de corte de Saldo Inicial:"
        Me.LayoutControlItem21.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.LayoutControlItem21.TextSize = New System.Drawing.Size(150, 20)
        Me.LayoutControlItem21.TextToControlDistance = 5
        '
        'EmptySpaceItem1
        '
        Me.EmptySpaceItem1.AllowHotTrack = False
        Me.EmptySpaceItem1.Location = New System.Drawing.Point(298, 0)
        Me.EmptySpaceItem1.Name = "EmptySpaceItem1"
        Me.EmptySpaceItem1.Size = New System.Drawing.Size(732, 24)
        Me.EmptySpaceItem1.TextSize = New System.Drawing.Size(0, 0)
        '
        'xfCargaMasivaSaldoInicialIndemnizacion
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange
        Me.ClientSize = New System.Drawing.Size(1074, 585)
        Me.Controls.Add(Me.dataLayoutControl1)
        Me.Controls.Add(Me.wuiBotones)
        Me.Name = "xfCargaMasivaSaldoInicialIndemnizacion"
        Me.Text = "Carga Masiva de Saldo Inicial por Indemnización"
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dataLayoutControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.dataLayoutControl1.ResumeLayout(False)
        CType(Me.LayoutControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LayoutControl1.ResumeLayout(False)
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcConsulta.ResumeLayout(False)
        CType(Me.Root, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutControlGroup1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFIC.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFIC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem21, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmptySpaceItem1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private WithEvents dataLayoutControl1 As DevExpress.XtraDataLayout.DataLayoutControl
    Private WithEvents layoutControlGroup1 As DevExpress.XtraLayout.LayoutControlGroup
    Private WithEvents wuiBotones As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents LayoutControl1 As DevExpress.XtraLayout.LayoutControl
    Friend WithEvents Root As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents gcConsulta As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LayoutControlItem2 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents deFIC As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LayoutControlItem21 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents EmptySpaceItem1 As DevExpress.XtraLayout.EmptySpaceItem
End Class
