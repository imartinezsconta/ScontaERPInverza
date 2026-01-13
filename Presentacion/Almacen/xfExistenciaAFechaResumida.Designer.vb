<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xfExistenciaAFechaResumida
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfExistenciaAFechaResumida))
        Dim WindowsUIButtonImageOptions2 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions3 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions4 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.layoutControl = New DevExpress.XtraLayout.LayoutControl()
        Me.glueBodegas = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevBodegas = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.cbTipoOperacion = New System.Windows.Forms.ComboBox()
        Me.WindowsUIButtonPanel1 = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.lcTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.gcExistenciaResumida = New DevExpress.XtraGrid.GridControl()
        Me.gcvExistenciaResumida = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.glueCC = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.gluevCC = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.deFechaInicio = New DevExpress.XtraEditors.DateEdit()
        Me.deFechaFin = New DevExpress.XtraEditors.DateEdit()
        Me.glueProductos = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevProductos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.layoutControlGroup = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.itemLabel = New DevExpress.XtraLayout.LayoutControlItem()
        Me.itemGrid = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem3 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lciFechaFin = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lciBodegas = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lciProductos = New DevExpress.XtraLayout.LayoutControlItem()
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.layoutControl.SuspendLayout()
        CType(Me.glueBodegas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevBodegas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcExistenciaResumida, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcvExistenciaResumida, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaInicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaInicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueProductos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutControlGroup, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.itemLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.itemGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lciFechaFin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lciBodegas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lciProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'layoutControl
        '
        Me.layoutControl.AllowCustomization = False
        Me.layoutControl.Controls.Add(Me.glueBodegas)
        Me.layoutControl.Controls.Add(Me.cbTipoOperacion)
        Me.layoutControl.Controls.Add(Me.WindowsUIButtonPanel1)
        Me.layoutControl.Controls.Add(Me.lcTitulo)
        Me.layoutControl.Controls.Add(Me.gcExistenciaResumida)
        Me.layoutControl.Controls.Add(Me.deFechaInicio)
        Me.layoutControl.Controls.Add(Me.deFechaFin)
        Me.layoutControl.Controls.Add(Me.glueProductos)
        Me.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.layoutControl.Location = New System.Drawing.Point(0, 0)
        Me.layoutControl.Name = "layoutControl"
        Me.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(650, 266, 650, 400)
        Me.layoutControl.Root = Me.layoutControlGroup
        Me.layoutControl.Size = New System.Drawing.Size(1040, 586)
        Me.layoutControl.TabIndex = 1
        '
        'glueBodegas
        '
        Me.glueBodegas.Location = New System.Drawing.Point(81, 57)
        Me.glueBodegas.Name = "glueBodegas"
        Me.glueBodegas.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.glueBodegas.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueBodegas.Properties.PopupView = Me.gluevBodegas
        Me.glueBodegas.Size = New System.Drawing.Size(395, 20)
        Me.glueBodegas.StyleController = Me.layoutControl
        Me.glueBodegas.TabIndex = 9
        '
        'gluevBodegas
        '
        Me.gluevBodegas.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevBodegas.Name = "gluevBodegas"
        Me.gluevBodegas.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevBodegas.OptionsView.ShowGroupPanel = False
        '
        'cbTipoOperacion
        '
        Me.cbTipoOperacion.FormattingEnabled = True
        Me.cbTipoOperacion.Items.AddRange(New Object() {"Existencia a fecha", "Reporte de existencia para toma física", "Valuación", "Utilidad", "Utilidad por Producto", "Movimientos", "Detalle de Movimiento", "Utilidad por Producto Análisis C$", "Utilidad por Producto Análisis U$"})
        Me.cbTipoOperacion.Location = New System.Drawing.Point(81, 32)
        Me.cbTipoOperacion.Name = "cbTipoOperacion"
        Me.cbTipoOperacion.Size = New System.Drawing.Size(313, 21)
        Me.cbTipoOperacion.TabIndex = 6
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
        Me.WindowsUIButtonPanel1.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Buscar", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "aceptar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Imprimir", True, WindowsUIButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "imprimir", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Imprimir por Grupo", True, WindowsUIButtonImageOptions3, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Imprimir Grupo", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Cerrar", True, WindowsUIButtonImageOptions4, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, Nothing, -1, False)})
        Me.WindowsUIButtonPanel1.ForeColor = System.Drawing.Color.GhostWhite
        Me.WindowsUIButtonPanel1.Location = New System.Drawing.Point(2, 523)
        Me.WindowsUIButtonPanel1.Name = "WindowsUIButtonPanel1"
        Me.WindowsUIButtonPanel1.Size = New System.Drawing.Size(1036, 61)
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
        Me.lcTitulo.Size = New System.Drawing.Size(980, 30)
        Me.lcTitulo.StyleController = Me.layoutControl
        Me.lcTitulo.TabIndex = 4
        Me.lcTitulo.Text = "Reporte inventario"
        '
        'gcExistenciaResumida
        '
        Me.gcExistenciaResumida.Location = New System.Drawing.Point(30, 81)
        Me.gcExistenciaResumida.MainView = Me.gcvExistenciaResumida
        Me.gcExistenciaResumida.Name = "gcExistenciaResumida"
        Me.gcExistenciaResumida.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.glueCC})
        Me.gcExistenciaResumida.Size = New System.Drawing.Size(980, 440)
        Me.gcExistenciaResumida.TabIndex = 2
        Me.gcExistenciaResumida.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gcvExistenciaResumida})
        '
        'gcvExistenciaResumida
        '
        Me.gcvExistenciaResumida.GridControl = Me.gcExistenciaResumida
        Me.gcvExistenciaResumida.Name = "gcvExistenciaResumida"
        Me.gcvExistenciaResumida.OptionsCustomization.AllowColumnMoving = False
        Me.gcvExistenciaResumida.OptionsCustomization.AllowQuickHideColumns = False
        Me.gcvExistenciaResumida.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gcvExistenciaResumida.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gcvExistenciaResumida.OptionsSelection.MultiSelect = True
        Me.gcvExistenciaResumida.OptionsView.ShowAutoFilterRow = True
        Me.gcvExistenciaResumida.OptionsView.ShowChildrenInGroupPanel = True
        Me.gcvExistenciaResumida.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways
        Me.gcvExistenciaResumida.OptionsView.ShowFooter = True
        Me.gcvExistenciaResumida.OptionsView.ShowIndicator = False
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
        Me.deFechaInicio.Location = New System.Drawing.Point(477, 32)
        Me.deFechaInicio.Name = "deFechaInicio"
        Me.deFechaInicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaInicio.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaInicio.Properties.CalendarTimeProperties.Mask.UseMaskAsDisplayFormat = True
        Me.deFechaInicio.Properties.CalendarView = DevExpress.XtraEditors.Repository.CalendarView.Vista
        Me.deFechaInicio.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered
        Me.deFechaInicio.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFechaInicio.Properties.VistaDisplayMode = DevExpress.Utils.DefaultBoolean.[True]
        Me.deFechaInicio.Size = New System.Drawing.Size(239, 20)
        Me.deFechaInicio.StyleController = Me.layoutControl
        Me.deFechaInicio.TabIndex = 7
        '
        'deFechaFin
        '
        Me.deFechaFin.EditValue = Nothing
        Me.deFechaFin.Location = New System.Drawing.Point(799, 32)
        Me.deFechaFin.Name = "deFechaFin"
        Me.deFechaFin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaFin.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaFin.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered
        Me.deFechaFin.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFechaFin.Size = New System.Drawing.Size(239, 20)
        Me.deFechaFin.StyleController = Me.layoutControl
        Me.deFechaFin.TabIndex = 8
        '
        'glueProductos
        '
        Me.glueProductos.Location = New System.Drawing.Point(559, 57)
        Me.glueProductos.Name = "glueProductos"
        Me.glueProductos.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.glueProductos.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueProductos.Properties.PopupView = Me.gluevProductos
        Me.glueProductos.Size = New System.Drawing.Size(479, 20)
        Me.glueProductos.StyleController = Me.layoutControl
        Me.glueProductos.TabIndex = 9
        '
        'gluevProductos
        '
        Me.gluevProductos.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevProductos.Name = "gluevProductos"
        Me.gluevProductos.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevProductos.OptionsView.ShowAutoFilterRow = True
        Me.gluevProductos.OptionsView.ShowGroupPanel = False
        '
        'layoutControlGroup
        '
        Me.layoutControlGroup.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.layoutControlGroup.GroupBordersVisible = False
        Me.layoutControlGroup.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.itemLabel, Me.itemGrid, Me.LayoutControlItem1, Me.LayoutControlItem2, Me.LayoutControlItem3, Me.lciFechaFin, Me.lciBodegas, Me.lciProductos})
        Me.layoutControlGroup.Name = "Root"
        Me.layoutControlGroup.Padding = New DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0)
        Me.layoutControlGroup.Size = New System.Drawing.Size(1040, 586)
        Me.layoutControlGroup.TextVisible = False
        '
        'itemLabel
        '
        Me.itemLabel.Control = Me.lcTitulo
        Me.itemLabel.Location = New System.Drawing.Point(0, 0)
        Me.itemLabel.MinSize = New System.Drawing.Size(78, 30)
        Me.itemLabel.Name = "itemLabel"
        Me.itemLabel.Padding = New DevExpress.XtraLayout.Utils.Padding(30, 30, 0, 0)
        Me.itemLabel.Size = New System.Drawing.Size(1040, 30)
        Me.itemLabel.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.itemLabel.TextSize = New System.Drawing.Size(0, 0)
        Me.itemLabel.TextVisible = False
        '
        'itemGrid
        '
        Me.itemGrid.Control = Me.gcExistenciaResumida
        Me.itemGrid.Location = New System.Drawing.Point(0, 79)
        Me.itemGrid.MinSize = New System.Drawing.Size(100, 20)
        Me.itemGrid.Name = "itemGrid"
        Me.itemGrid.Padding = New DevExpress.XtraLayout.Utils.Padding(30, 30, 2, 0)
        Me.itemGrid.Size = New System.Drawing.Size(1040, 442)
        Me.itemGrid.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.itemGrid.TextSize = New System.Drawing.Size(0, 0)
        Me.itemGrid.TextVisible = False
        '
        'LayoutControlItem1
        '
        Me.LayoutControlItem1.Control = Me.WindowsUIButtonPanel1
        Me.LayoutControlItem1.Location = New System.Drawing.Point(0, 521)
        Me.LayoutControlItem1.MinSize = New System.Drawing.Size(4, 59)
        Me.LayoutControlItem1.Name = "LayoutControlItem1"
        Me.LayoutControlItem1.Size = New System.Drawing.Size(1040, 65)
        Me.LayoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem1.TextVisible = False
        '
        'LayoutControlItem2
        '
        Me.LayoutControlItem2.Control = Me.cbTipoOperacion
        Me.LayoutControlItem2.Location = New System.Drawing.Point(0, 30)
        Me.LayoutControlItem2.MinSize = New System.Drawing.Size(103, 25)
        Me.LayoutControlItem2.Name = "LayoutControlItem2"
        Me.LayoutControlItem2.Size = New System.Drawing.Size(396, 25)
        Me.LayoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.LayoutControlItem2.Text = "Tipo Operación:"
        Me.LayoutControlItem2.TextLocation = DevExpress.Utils.Locations.Left
        Me.LayoutControlItem2.TextSize = New System.Drawing.Size(76, 13)
        Me.LayoutControlItem2.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never
        '
        'LayoutControlItem3
        '
        Me.LayoutControlItem3.Control = Me.deFechaInicio
        Me.LayoutControlItem3.CustomizationFormText = "Fecha"
        Me.LayoutControlItem3.Location = New System.Drawing.Point(396, 30)
        Me.LayoutControlItem3.Name = "LayoutControlItem3"
        Me.LayoutControlItem3.Size = New System.Drawing.Size(322, 25)
        Me.LayoutControlItem3.Text = "Fecha:"
        Me.LayoutControlItem3.TextSize = New System.Drawing.Size(76, 13)
        '
        'lciFechaFin
        '
        Me.lciFechaFin.Control = Me.deFechaFin
        Me.lciFechaFin.Location = New System.Drawing.Point(718, 30)
        Me.lciFechaFin.Name = "lciFechaFin"
        Me.lciFechaFin.Size = New System.Drawing.Size(322, 25)
        Me.lciFechaFin.Text = "Fecha Fin:"
        Me.lciFechaFin.TextSize = New System.Drawing.Size(76, 13)
        '
        'lciBodegas
        '
        Me.lciBodegas.ContentVisible = False
        Me.lciBodegas.Control = Me.glueBodegas
        Me.lciBodegas.Location = New System.Drawing.Point(0, 55)
        Me.lciBodegas.Name = "lciBodegas"
        Me.lciBodegas.Size = New System.Drawing.Size(478, 24)
        Me.lciBodegas.Text = "Bodega:"
        Me.lciBodegas.TextSize = New System.Drawing.Size(76, 13)
        '
        'lciProductos
        '
        Me.lciProductos.ContentVisible = False
        Me.lciProductos.Control = Me.glueProductos
        Me.lciProductos.CustomizationFormText = "Bodega:"
        Me.lciProductos.Location = New System.Drawing.Point(478, 55)
        Me.lciProductos.Name = "lciProductos"
        Me.lciProductos.Size = New System.Drawing.Size(562, 24)
        Me.lciProductos.Text = "Productos:"
        Me.lciProductos.TextSize = New System.Drawing.Size(76, 13)
        '
        'xfExistenciaAFechaResumida
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1040, 586)
        Me.ControlBox = False
        Me.Controls.Add(Me.layoutControl)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfExistenciaAFechaResumida"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Reportes Centralizados"
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.layoutControl.ResumeLayout(False)
        CType(Me.glueBodegas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevBodegas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcExistenciaResumida, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcvExistenciaResumida, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaInicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaInicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueProductos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevProductos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutControlGroup, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.itemLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.itemGrid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lciFechaFin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lciBodegas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lciProductos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private WithEvents layoutControl As DevExpress.XtraLayout.LayoutControl
    Private WithEvents lcTitulo As DevExpress.XtraEditors.LabelControl
    Private WithEvents gcExistenciaResumida As DevExpress.XtraGrid.GridControl
    Private WithEvents gcvExistenciaResumida As DevExpress.XtraGrid.Views.Grid.GridView
    Private WithEvents layoutControlGroup As DevExpress.XtraLayout.LayoutControlGroup
    Private WithEvents itemLabel As DevExpress.XtraLayout.LayoutControlItem
    Private WithEvents itemGrid As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents glueCC As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents gluevCC As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents WindowsUIButtonPanel1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents cbTipoOperacion As ComboBox
    Friend WithEvents deFechaInicio As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFechaFin As DevExpress.XtraEditors.DateEdit
    Friend WithEvents lciFechaFin As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem2 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem3 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents glueBodegas As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevBodegas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lciBodegas As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents glueProductos As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevProductos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lciProductos As DevExpress.XtraLayout.LayoutControlItem
End Class
