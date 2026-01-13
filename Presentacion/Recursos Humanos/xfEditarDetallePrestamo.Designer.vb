<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xfEditarDetallePrestamo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfEditarDetallePrestamo))
        Me.layoutControl = New DevExpress.XtraLayout.LayoutControl()
        Me.deFechaPrestamo = New DevExpress.XtraEditors.DateEdit()
        Me.teIdPrestamo = New DevExpress.XtraEditors.TextEdit()
        Me.WindowsUIButtonPanel1 = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.lcTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.gcDetallePrestamo = New DevExpress.XtraGrid.GridControl()
        Me.gcvDetallePrestamo = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riteMontoCuota = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.teDeduccion = New DevExpress.XtraEditors.TextEdit()
        Me.teIdColaborador = New DevExpress.XtraEditors.TextEdit()
        Me.teNombreCompleto = New DevExpress.XtraEditors.TextEdit()
        Me.teTipoPrestamo = New DevExpress.XtraEditors.TextEdit()
        Me.teTipoCuota = New DevExpress.XtraEditors.TextEdit()
        Me.teMoneda = New DevExpress.XtraEditors.TextEdit()
        Me.teMontoPrestamo = New DevExpress.XtraEditors.TextEdit()
        Me.teSaldoPrestamo = New DevExpress.XtraEditors.TextEdit()
        Me.teMontoCuotas = New DevExpress.XtraEditors.TextEdit()
        Me.layoutControlGroup = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.itemLabel = New DevExpress.XtraLayout.LayoutControlItem()
        Me.itemGrid = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem3 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem4 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem5 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem6 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem8 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem9 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem10 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem11 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem12 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem7 = New DevExpress.XtraLayout.LayoutControlItem()
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.layoutControl.SuspendLayout()
        CType(Me.deFechaPrestamo.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaPrestamo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdPrestamo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcDetallePrestamo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcvDetallePrestamo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riteMontoCuota, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teDeduccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdColaborador.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teNombreCompleto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teTipoPrestamo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teTipoCuota.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teMoneda.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teMontoPrestamo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teSaldoPrestamo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teMontoCuotas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutControlGroup, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.itemLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.itemGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem7, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'layoutControl
        '
        Me.layoutControl.AllowCustomization = False
        Me.layoutControl.Controls.Add(Me.deFechaPrestamo)
        Me.layoutControl.Controls.Add(Me.teIdPrestamo)
        Me.layoutControl.Controls.Add(Me.WindowsUIButtonPanel1)
        Me.layoutControl.Controls.Add(Me.lcTitulo)
        Me.layoutControl.Controls.Add(Me.gcDetallePrestamo)
        Me.layoutControl.Controls.Add(Me.teDeduccion)
        Me.layoutControl.Controls.Add(Me.teIdColaborador)
        Me.layoutControl.Controls.Add(Me.teNombreCompleto)
        Me.layoutControl.Controls.Add(Me.teTipoPrestamo)
        Me.layoutControl.Controls.Add(Me.teTipoCuota)
        Me.layoutControl.Controls.Add(Me.teMoneda)
        Me.layoutControl.Controls.Add(Me.teMontoPrestamo)
        Me.layoutControl.Controls.Add(Me.teSaldoPrestamo)
        Me.layoutControl.Controls.Add(Me.teMontoCuotas)
        Me.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.layoutControl.Location = New System.Drawing.Point(0, 0)
        Me.layoutControl.Name = "layoutControl"
        Me.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(836, 309, 650, 400)
        Me.layoutControl.Root = Me.layoutControlGroup
        Me.layoutControl.Size = New System.Drawing.Size(786, 579)
        Me.layoutControl.TabIndex = 1
        '
        'deFechaPrestamo
        '
        Me.deFechaPrestamo.EditValue = Nothing
        Me.deFechaPrestamo.Location = New System.Drawing.Point(626, 113)
        Me.deFechaPrestamo.Name = "deFechaPrestamo"
        Me.deFechaPrestamo.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaPrestamo.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaPrestamo.Properties.ReadOnly = True
        Me.deFechaPrestamo.Size = New System.Drawing.Size(153, 20)
        Me.deFechaPrestamo.StyleController = Me.layoutControl
        Me.deFechaPrestamo.TabIndex = 8
        '
        'teIdPrestamo
        '
        Me.teIdPrestamo.Location = New System.Drawing.Point(104, 41)
        Me.teIdPrestamo.Name = "teIdPrestamo"
        Me.teIdPrestamo.Properties.ReadOnly = True
        Me.teIdPrestamo.Size = New System.Drawing.Size(50, 20)
        Me.teIdPrestamo.StyleController = Me.layoutControl
        Me.teIdPrestamo.TabIndex = 7
        '
        'WindowsUIButtonPanel1
        '
        Me.WindowsUIButtonPanel1.BackColor = System.Drawing.SystemColors.WindowFrame
        WindowsUIButtonImageOptions1.EnableTransparency = True
        WindowsUIButtonImageOptions1.Image = CType(resources.GetObject("WindowsUIButtonImageOptions1.Image"), System.Drawing.Image)
        WindowsUIButtonImageOptions1.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.WindowsUIButtonPanel1.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Cerrar", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, Nothing, -1, False)})
        Me.WindowsUIButtonPanel1.ForeColor = System.Drawing.Color.GhostWhite
        Me.WindowsUIButtonPanel1.Location = New System.Drawing.Point(7, 517)
        Me.WindowsUIButtonPanel1.Name = "WindowsUIButtonPanel1"
        Me.WindowsUIButtonPanel1.Size = New System.Drawing.Size(772, 55)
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
        Me.lcTitulo.Location = New System.Drawing.Point(10, 5)
        Me.lcTitulo.Name = "lcTitulo"
        Me.lcTitulo.Padding = New System.Windows.Forms.Padding(0, 3, 13, 6)
        Me.lcTitulo.Size = New System.Drawing.Size(766, 34)
        Me.lcTitulo.StyleController = Me.layoutControl
        Me.lcTitulo.TabIndex = 4
        Me.lcTitulo.Text = "Edición de Cuotas de Préstamos"
        '
        'gcDetallePrestamo
        '
        Me.gcDetallePrestamo.Location = New System.Drawing.Point(10, 161)
        Me.gcDetallePrestamo.MainView = Me.gcvDetallePrestamo
        Me.gcDetallePrestamo.Name = "gcDetallePrestamo"
        Me.gcDetallePrestamo.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.riteMontoCuota})
        Me.gcDetallePrestamo.Size = New System.Drawing.Size(766, 354)
        Me.gcDetallePrestamo.TabIndex = 2
        Me.gcDetallePrestamo.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gcvDetallePrestamo})
        '
        'gcvDetallePrestamo
        '
        Me.gcvDetallePrestamo.GridControl = Me.gcDetallePrestamo
        Me.gcvDetallePrestamo.Name = "gcvDetallePrestamo"
        Me.gcvDetallePrestamo.OptionsCustomization.AllowColumnMoving = False
        Me.gcvDetallePrestamo.OptionsCustomization.AllowGroup = False
        Me.gcvDetallePrestamo.OptionsCustomization.AllowQuickHideColumns = False
        Me.gcvDetallePrestamo.OptionsMenu.EnableColumnMenu = False
        Me.gcvDetallePrestamo.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gcvDetallePrestamo.OptionsView.ShowAutoFilterRow = True
        Me.gcvDetallePrestamo.OptionsView.ShowGroupPanel = False
        Me.gcvDetallePrestamo.OptionsView.ShowIndicator = False
        '
        'riteMontoCuota
        '
        Me.riteMontoCuota.AutoHeight = False
        Me.riteMontoCuota.Name = "riteMontoCuota"
        '
        'teDeduccion
        '
        Me.teDeduccion.Location = New System.Drawing.Point(255, 41)
        Me.teDeduccion.Name = "teDeduccion"
        Me.teDeduccion.Properties.ReadOnly = True
        Me.teDeduccion.Size = New System.Drawing.Size(524, 20)
        Me.teDeduccion.StyleController = Me.layoutControl
        Me.teDeduccion.TabIndex = 7
        '
        'teIdColaborador
        '
        Me.teIdColaborador.Location = New System.Drawing.Point(104, 65)
        Me.teIdColaborador.Name = "teIdColaborador"
        Me.teIdColaborador.Properties.ReadOnly = True
        Me.teIdColaborador.Size = New System.Drawing.Size(50, 20)
        Me.teIdColaborador.StyleController = Me.layoutControl
        Me.teIdColaborador.TabIndex = 7
        '
        'teNombreCompleto
        '
        Me.teNombreCompleto.Location = New System.Drawing.Point(255, 65)
        Me.teNombreCompleto.Name = "teNombreCompleto"
        Me.teNombreCompleto.Properties.ReadOnly = True
        Me.teNombreCompleto.Size = New System.Drawing.Size(524, 20)
        Me.teNombreCompleto.StyleController = Me.layoutControl
        Me.teNombreCompleto.TabIndex = 7
        '
        'teTipoPrestamo
        '
        Me.teTipoPrestamo.Location = New System.Drawing.Point(104, 89)
        Me.teTipoPrestamo.Name = "teTipoPrestamo"
        Me.teTipoPrestamo.Properties.ReadOnly = True
        Me.teTipoPrestamo.Size = New System.Drawing.Size(675, 20)
        Me.teTipoPrestamo.StyleController = Me.layoutControl
        Me.teTipoPrestamo.TabIndex = 7
        '
        'teTipoCuota
        '
        Me.teTipoCuota.Location = New System.Drawing.Point(104, 113)
        Me.teTipoCuota.Name = "teTipoCuota"
        Me.teTipoCuota.Properties.ReadOnly = True
        Me.teTipoCuota.Size = New System.Drawing.Size(150, 20)
        Me.teTipoCuota.StyleController = Me.layoutControl
        Me.teTipoCuota.TabIndex = 7
        '
        'teMoneda
        '
        Me.teMoneda.Location = New System.Drawing.Point(355, 113)
        Me.teMoneda.Name = "teMoneda"
        Me.teMoneda.Properties.ReadOnly = True
        Me.teMoneda.Size = New System.Drawing.Size(170, 20)
        Me.teMoneda.StyleController = Me.layoutControl
        Me.teMoneda.TabIndex = 7
        '
        'teMontoPrestamo
        '
        Me.teMontoPrestamo.Location = New System.Drawing.Point(104, 137)
        Me.teMontoPrestamo.Name = "teMontoPrestamo"
        Me.teMontoPrestamo.Properties.Appearance.Options.UseTextOptions = True
        Me.teMontoPrestamo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teMontoPrestamo.Properties.DisplayFormat.FormatString = "n2"
        Me.teMontoPrestamo.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoPrestamo.Properties.EditFormat.FormatString = "n2"
        Me.teMontoPrestamo.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoPrestamo.Properties.Mask.EditMask = "n2"
        Me.teMontoPrestamo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teMontoPrestamo.Properties.ReadOnly = True
        Me.teMontoPrestamo.Size = New System.Drawing.Size(150, 20)
        Me.teMontoPrestamo.StyleController = Me.layoutControl
        Me.teMontoPrestamo.TabIndex = 7
        '
        'teSaldoPrestamo
        '
        Me.teSaldoPrestamo.Location = New System.Drawing.Point(355, 137)
        Me.teSaldoPrestamo.Name = "teSaldoPrestamo"
        Me.teSaldoPrestamo.Properties.Appearance.Options.UseTextOptions = True
        Me.teSaldoPrestamo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teSaldoPrestamo.Properties.DisplayFormat.FormatString = "n2"
        Me.teSaldoPrestamo.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teSaldoPrestamo.Properties.EditFormat.FormatString = "n2"
        Me.teSaldoPrestamo.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teSaldoPrestamo.Properties.Mask.EditMask = "n2"
        Me.teSaldoPrestamo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teSaldoPrestamo.Properties.ReadOnly = True
        Me.teSaldoPrestamo.Size = New System.Drawing.Size(170, 20)
        Me.teSaldoPrestamo.StyleController = Me.layoutControl
        Me.teSaldoPrestamo.TabIndex = 7
        '
        'teMontoCuotas
        '
        Me.teMontoCuotas.Location = New System.Drawing.Point(626, 137)
        Me.teMontoCuotas.Name = "teMontoCuotas"
        Me.teMontoCuotas.Properties.Appearance.Options.UseTextOptions = True
        Me.teMontoCuotas.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teMontoCuotas.Properties.DisplayFormat.FormatString = "n2"
        Me.teMontoCuotas.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoCuotas.Properties.EditFormat.FormatString = "n2"
        Me.teMontoCuotas.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoCuotas.Properties.Mask.EditMask = "n2"
        Me.teMontoCuotas.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teMontoCuotas.Properties.ReadOnly = True
        Me.teMontoCuotas.Size = New System.Drawing.Size(153, 20)
        Me.teMontoCuotas.StyleController = Me.layoutControl
        Me.teMontoCuotas.TabIndex = 7
        '
        'layoutControlGroup
        '
        Me.layoutControlGroup.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.layoutControlGroup.GroupBordersVisible = False
        Me.layoutControlGroup.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.itemLabel, Me.itemGrid, Me.LayoutControlItem1, Me.LayoutControlItem3, Me.LayoutControlItem4, Me.LayoutControlItem5, Me.LayoutControlItem6, Me.LayoutControlItem9, Me.LayoutControlItem10, Me.LayoutControlItem7, Me.LayoutControlItem2, Me.LayoutControlItem11, Me.LayoutControlItem12, Me.LayoutControlItem8})
        Me.layoutControlGroup.Name = "Root"
        Me.layoutControlGroup.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5)
        Me.layoutControlGroup.Size = New System.Drawing.Size(786, 579)
        Me.layoutControlGroup.TextVisible = False
        '
        'itemLabel
        '
        Me.itemLabel.Control = Me.lcTitulo
        Me.itemLabel.Location = New System.Drawing.Point(0, 0)
        Me.itemLabel.MinSize = New System.Drawing.Size(18, 34)
        Me.itemLabel.Name = "itemLabel"
        Me.itemLabel.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 0, 0)
        Me.itemLabel.Size = New System.Drawing.Size(776, 34)
        Me.itemLabel.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.itemLabel.TextSize = New System.Drawing.Size(0, 0)
        Me.itemLabel.TextVisible = False
        '
        'itemGrid
        '
        Me.itemGrid.Control = Me.gcDetallePrestamo
        Me.itemGrid.Location = New System.Drawing.Point(0, 154)
        Me.itemGrid.MinSize = New System.Drawing.Size(100, 20)
        Me.itemGrid.Name = "itemGrid"
        Me.itemGrid.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 5, 2, 0)
        Me.itemGrid.Size = New System.Drawing.Size(776, 356)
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
        Me.LayoutControlItem1.Size = New System.Drawing.Size(776, 59)
        Me.LayoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem1.TextVisible = False
        '
        'LayoutControlItem3
        '
        Me.LayoutControlItem3.Control = Me.teIdPrestamo
        Me.LayoutControlItem3.Location = New System.Drawing.Point(0, 34)
        Me.LayoutControlItem3.Name = "LayoutControlItem3"
        Me.LayoutControlItem3.Size = New System.Drawing.Size(151, 24)
        Me.LayoutControlItem3.Text = "Id Préstamo:"
        Me.LayoutControlItem3.TextSize = New System.Drawing.Size(94, 13)
        '
        'LayoutControlItem4
        '
        Me.LayoutControlItem4.Control = Me.teDeduccion
        Me.LayoutControlItem4.CustomizationFormText = "Id Préstamo:"
        Me.LayoutControlItem4.Location = New System.Drawing.Point(151, 34)
        Me.LayoutControlItem4.Name = "LayoutControlItem4"
        Me.LayoutControlItem4.Size = New System.Drawing.Size(625, 24)
        Me.LayoutControlItem4.Text = "Deducción:"
        Me.LayoutControlItem4.TextSize = New System.Drawing.Size(94, 13)
        '
        'LayoutControlItem5
        '
        Me.LayoutControlItem5.Control = Me.teIdColaborador
        Me.LayoutControlItem5.CustomizationFormText = "Id Préstamo:"
        Me.LayoutControlItem5.Location = New System.Drawing.Point(0, 58)
        Me.LayoutControlItem5.Name = "LayoutControlItem5"
        Me.LayoutControlItem5.Size = New System.Drawing.Size(151, 24)
        Me.LayoutControlItem5.Text = "Id Colaborador:"
        Me.LayoutControlItem5.TextSize = New System.Drawing.Size(94, 13)
        '
        'LayoutControlItem6
        '
        Me.LayoutControlItem6.Control = Me.teNombreCompleto
        Me.LayoutControlItem6.CustomizationFormText = "Id Préstamo:"
        Me.LayoutControlItem6.Location = New System.Drawing.Point(151, 58)
        Me.LayoutControlItem6.Name = "LayoutControlItem6"
        Me.LayoutControlItem6.Size = New System.Drawing.Size(625, 24)
        Me.LayoutControlItem6.Text = "Nombres Completo:"
        Me.LayoutControlItem6.TextSize = New System.Drawing.Size(94, 13)
        '
        'LayoutControlItem8
        '
        Me.LayoutControlItem8.Control = Me.deFechaPrestamo
        Me.LayoutControlItem8.Location = New System.Drawing.Point(522, 106)
        Me.LayoutControlItem8.Name = "LayoutControlItem8"
        Me.LayoutControlItem8.Size = New System.Drawing.Size(254, 24)
        Me.LayoutControlItem8.Text = "Fecha Préstamo:"
        Me.LayoutControlItem8.TextSize = New System.Drawing.Size(94, 13)
        '
        'LayoutControlItem9
        '
        Me.LayoutControlItem9.Control = Me.teTipoCuota
        Me.LayoutControlItem9.CustomizationFormText = "Id Préstamo:"
        Me.LayoutControlItem9.Location = New System.Drawing.Point(0, 106)
        Me.LayoutControlItem9.Name = "LayoutControlItem9"
        Me.LayoutControlItem9.Size = New System.Drawing.Size(251, 24)
        Me.LayoutControlItem9.Text = "Tipo Cuota:"
        Me.LayoutControlItem9.TextSize = New System.Drawing.Size(94, 13)
        '
        'LayoutControlItem10
        '
        Me.LayoutControlItem10.Control = Me.teMoneda
        Me.LayoutControlItem10.CustomizationFormText = "Id Préstamo:"
        Me.LayoutControlItem10.Location = New System.Drawing.Point(251, 106)
        Me.LayoutControlItem10.Name = "LayoutControlItem10"
        Me.LayoutControlItem10.Size = New System.Drawing.Size(271, 24)
        Me.LayoutControlItem10.Text = "Moneda:"
        Me.LayoutControlItem10.TextSize = New System.Drawing.Size(94, 13)
        '
        'LayoutControlItem2
        '
        Me.LayoutControlItem2.Control = Me.teMontoPrestamo
        Me.LayoutControlItem2.CustomizationFormText = "Id Préstamo:"
        Me.LayoutControlItem2.Location = New System.Drawing.Point(0, 130)
        Me.LayoutControlItem2.Name = "LayoutControlItem2"
        Me.LayoutControlItem2.Size = New System.Drawing.Size(251, 24)
        Me.LayoutControlItem2.Text = "Monto Préstamo:"
        Me.LayoutControlItem2.TextSize = New System.Drawing.Size(94, 13)
        '
        'LayoutControlItem11
        '
        Me.LayoutControlItem11.Control = Me.teSaldoPrestamo
        Me.LayoutControlItem11.CustomizationFormText = "Id Préstamo:"
        Me.LayoutControlItem11.Location = New System.Drawing.Point(251, 130)
        Me.LayoutControlItem11.Name = "LayoutControlItem11"
        Me.LayoutControlItem11.Size = New System.Drawing.Size(271, 24)
        Me.LayoutControlItem11.Text = "Saldo Préstamo:"
        Me.LayoutControlItem11.TextSize = New System.Drawing.Size(94, 13)
        '
        'LayoutControlItem12
        '
        Me.LayoutControlItem12.Control = Me.teMontoCuotas
        Me.LayoutControlItem12.CustomizationFormText = "Id Préstamo:"
        Me.LayoutControlItem12.Location = New System.Drawing.Point(522, 130)
        Me.LayoutControlItem12.Name = "LayoutControlItem12"
        Me.LayoutControlItem12.Size = New System.Drawing.Size(254, 24)
        Me.LayoutControlItem12.Text = "Monto Cuota:"
        Me.LayoutControlItem12.TextSize = New System.Drawing.Size(94, 13)
        '
        'LayoutControlItem7
        '
        Me.LayoutControlItem7.Control = Me.teTipoPrestamo
        Me.LayoutControlItem7.CustomizationFormText = "Id Préstamo:"
        Me.LayoutControlItem7.Location = New System.Drawing.Point(0, 82)
        Me.LayoutControlItem7.Name = "LayoutControlItem7"
        Me.LayoutControlItem7.Size = New System.Drawing.Size(776, 24)
        Me.LayoutControlItem7.Text = "Tipo Préstamo:"
        Me.LayoutControlItem7.TextSize = New System.Drawing.Size(94, 13)
        '
        'xfEditarDetallePrestamo
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(786, 579)
        Me.ControlBox = False
        Me.Controls.Add(Me.layoutControl)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfEditarDetallePrestamo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.layoutControl.ResumeLayout(False)
        CType(Me.deFechaPrestamo.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaPrestamo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdPrestamo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcDetallePrestamo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcvDetallePrestamo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riteMontoCuota, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teDeduccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdColaborador.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teNombreCompleto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teTipoPrestamo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teTipoCuota.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teMoneda.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teMontoPrestamo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teSaldoPrestamo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teMontoCuotas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutControlGroup, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.itemLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.itemGrid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem7, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private WithEvents layoutControl As DevExpress.XtraLayout.LayoutControl
    Private WithEvents lcTitulo As DevExpress.XtraEditors.LabelControl
    Private WithEvents gcDetallePrestamo As DevExpress.XtraGrid.GridControl
    Private WithEvents gcvDetallePrestamo As DevExpress.XtraGrid.Views.Grid.GridView
    Private WithEvents layoutControlGroup As DevExpress.XtraLayout.LayoutControlGroup
    Private WithEvents itemLabel As DevExpress.XtraLayout.LayoutControlItem
    Private WithEvents itemGrid As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents WindowsUIButtonPanel1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents teIdPrestamo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem3 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents deFechaPrestamo As DevExpress.XtraEditors.DateEdit
    Friend WithEvents teDeduccion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teIdColaborador As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teNombreCompleto As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teTipoPrestamo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem4 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem5 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem6 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem7 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem8 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents teTipoCuota As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teMoneda As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem9 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem10 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents teMontoPrestamo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teSaldoPrestamo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teMontoCuotas As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem2 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem11 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem12 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents riteMontoCuota As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
End Class
