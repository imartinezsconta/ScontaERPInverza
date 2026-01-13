<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xfRecuperacionCartera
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfRecuperacionCartera))
        Dim WindowsUIButtonImageOptions2 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions3 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.layoutControl = New DevExpress.XtraLayout.LayoutControl()
        Me.cbTipoOperacion = New System.Windows.Forms.ComboBox()
        Me.WindowsUIButtonPanel1 = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.gcExistencia = New DevExpress.XtraGrid.GridControl()
        Me.gcvExistencia = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.glueCC = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.gluevCC = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.deFechaInicio = New DevExpress.XtraEditors.DateEdit()
        Me.deFechaFin = New DevExpress.XtraEditors.DateEdit()
        Me.layoutControlGroup = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.itemGrid = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem3 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lciFechaFin = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.layoutControl.SuspendLayout()
        CType(Me.gcExistencia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcvExistencia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaInicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaInicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutControlGroup, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.itemGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lciFechaFin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'layoutControl
        '
        Me.layoutControl.AllowCustomization = False
        Me.layoutControl.Controls.Add(Me.cbTipoOperacion)
        Me.layoutControl.Controls.Add(Me.WindowsUIButtonPanel1)
        Me.layoutControl.Controls.Add(Me.gcExistencia)
        Me.layoutControl.Controls.Add(Me.deFechaInicio)
        Me.layoutControl.Controls.Add(Me.deFechaFin)
        Me.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.layoutControl.Location = New System.Drawing.Point(0, 0)
        Me.layoutControl.Name = "layoutControl"
        Me.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(650, 266, 650, 400)
        Me.layoutControl.Padding = New System.Windows.Forms.Padding(5)
        Me.layoutControl.Root = Me.layoutControlGroup
        Me.layoutControl.Size = New System.Drawing.Size(1040, 586)
        Me.layoutControl.TabIndex = 1
        '
        'cbTipoOperacion
        '
        Me.cbTipoOperacion.FormattingEnabled = True
        Me.cbTipoOperacion.Items.AddRange(New Object() {"Detalle de Recuperación", "Resumen de Recuperación por zona geográfica", "Resumen de Recuperación por vendedor"})
        Me.cbTipoOperacion.Location = New System.Drawing.Point(566, 10)
        Me.cbTipoOperacion.Name = "cbTipoOperacion"
        Me.cbTipoOperacion.Size = New System.Drawing.Size(464, 21)
        Me.cbTipoOperacion.TabIndex = 6
        '
        'WindowsUIButtonPanel1
        '
        Me.WindowsUIButtonPanel1.BackColor = System.Drawing.SystemColors.WindowFrame
        WindowsUIButtonImageOptions1.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions2.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions2.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions3.EnableTransparency = True
        WindowsUIButtonImageOptions3.Image = CType(resources.GetObject("WindowsUIButtonImageOptions3.Image"), System.Drawing.Image)
        WindowsUIButtonImageOptions3.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions3.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.WindowsUIButtonPanel1.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Buscar", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "aceptar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Imprimir", True, WindowsUIButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "imprimir", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Cerrar", True, WindowsUIButtonImageOptions3, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, Nothing, -1, False)})
        Me.WindowsUIButtonPanel1.ForeColor = System.Drawing.Color.GhostWhite
        Me.WindowsUIButtonPanel1.Location = New System.Drawing.Point(2, 523)
        Me.WindowsUIButtonPanel1.Name = "WindowsUIButtonPanel1"
        Me.WindowsUIButtonPanel1.Size = New System.Drawing.Size(1036, 61)
        Me.WindowsUIButtonPanel1.TabIndex = 5
        Me.WindowsUIButtonPanel1.Text = "WindowsUIButtonPanel1"
        '
        'gcExistencia
        '
        Me.gcExistencia.Location = New System.Drawing.Point(10, 50)
        Me.gcExistencia.MainView = Me.gcvExistencia
        Me.gcExistencia.Name = "gcExistencia"
        Me.gcExistencia.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.glueCC})
        Me.gcExistencia.Size = New System.Drawing.Size(1020, 461)
        Me.gcExistencia.TabIndex = 2
        Me.gcExistencia.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gcvExistencia})
        '
        'gcvExistencia
        '
        Me.gcvExistencia.GridControl = Me.gcExistencia
        Me.gcvExistencia.Name = "gcvExistencia"
        Me.gcvExistencia.OptionsCustomization.AllowColumnMoving = False
        Me.gcvExistencia.OptionsCustomization.AllowQuickHideColumns = False
        Me.gcvExistencia.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gcvExistencia.OptionsSelection.MultiSelect = True
        Me.gcvExistencia.OptionsView.ShowAutoFilterRow = True
        Me.gcvExistencia.OptionsView.ShowChildrenInGroupPanel = True
        Me.gcvExistencia.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways
        Me.gcvExistencia.OptionsView.ShowFooter = True
        Me.gcvExistencia.OptionsView.ShowIndicator = False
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
        Me.deFechaInicio.Location = New System.Drawing.Point(63, 10)
        Me.deFechaInicio.Name = "deFechaInicio"
        Me.deFechaInicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaInicio.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaInicio.Properties.CalendarTimeProperties.Mask.UseMaskAsDisplayFormat = True
        Me.deFechaInicio.Properties.CalendarView = DevExpress.XtraEditors.Repository.CalendarView.Vista
        Me.deFechaInicio.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered
        Me.deFechaInicio.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFechaInicio.Properties.VistaDisplayMode = DevExpress.Utils.DefaultBoolean.[True]
        Me.deFechaInicio.Size = New System.Drawing.Size(178, 20)
        Me.deFechaInicio.StyleController = Me.layoutControl
        Me.deFechaInicio.TabIndex = 7
        '
        'deFechaFin
        '
        Me.deFechaFin.EditValue = Nothing
        Me.deFechaFin.Location = New System.Drawing.Point(314, 10)
        Me.deFechaFin.Name = "deFechaFin"
        Me.deFechaFin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaFin.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaFin.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered
        Me.deFechaFin.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFechaFin.Size = New System.Drawing.Size(179, 20)
        Me.deFechaFin.StyleController = Me.layoutControl
        Me.deFechaFin.TabIndex = 8
        '
        'layoutControlGroup
        '
        Me.layoutControlGroup.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.layoutControlGroup.GroupBordersVisible = False
        Me.layoutControlGroup.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.itemGrid, Me.LayoutControlItem1, Me.LayoutControlItem3, Me.lciFechaFin, Me.LayoutControlItem2})
        Me.layoutControlGroup.Name = "Root"
        Me.layoutControlGroup.Padding = New DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0)
        Me.layoutControlGroup.Size = New System.Drawing.Size(1040, 586)
        Me.layoutControlGroup.TextVisible = False
        '
        'itemGrid
        '
        Me.itemGrid.Control = Me.gcExistencia
        Me.itemGrid.Location = New System.Drawing.Point(0, 40)
        Me.itemGrid.MinSize = New System.Drawing.Size(100, 20)
        Me.itemGrid.Name = "itemGrid"
        Me.itemGrid.Padding = New DevExpress.XtraLayout.Utils.Padding(10, 10, 10, 10)
        Me.itemGrid.Size = New System.Drawing.Size(1040, 481)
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
        'LayoutControlItem3
        '
        Me.LayoutControlItem3.Control = Me.deFechaInicio
        Me.LayoutControlItem3.CustomizationFormText = "Fecha"
        Me.LayoutControlItem3.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlItem3.Name = "LayoutControlItem3"
        Me.LayoutControlItem3.Padding = New DevExpress.XtraLayout.Utils.Padding(10, 10, 10, 10)
        Me.LayoutControlItem3.Size = New System.Drawing.Size(251, 40)
        Me.LayoutControlItem3.Text = "Fecha:"
        Me.LayoutControlItem3.TextSize = New System.Drawing.Size(50, 13)
        '
        'lciFechaFin
        '
        Me.lciFechaFin.Control = Me.deFechaFin
        Me.lciFechaFin.Location = New System.Drawing.Point(251, 0)
        Me.lciFechaFin.Name = "lciFechaFin"
        Me.lciFechaFin.Padding = New DevExpress.XtraLayout.Utils.Padding(10, 10, 10, 10)
        Me.lciFechaFin.Size = New System.Drawing.Size(252, 40)
        Me.lciFechaFin.Text = "Fecha Fin:"
        Me.lciFechaFin.TextSize = New System.Drawing.Size(50, 13)
        '
        'LayoutControlItem2
        '
        Me.LayoutControlItem2.Control = Me.cbTipoOperacion
        Me.LayoutControlItem2.Location = New System.Drawing.Point(503, 0)
        Me.LayoutControlItem2.MinSize = New System.Drawing.Size(103, 25)
        Me.LayoutControlItem2.Name = "LayoutControlItem2"
        Me.LayoutControlItem2.Padding = New DevExpress.XtraLayout.Utils.Padding(10, 10, 10, 10)
        Me.LayoutControlItem2.Size = New System.Drawing.Size(537, 40)
        Me.LayoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom
        Me.LayoutControlItem2.Text = "Lista:"
        Me.LayoutControlItem2.TextLocation = DevExpress.Utils.Locations.Left
        Me.LayoutControlItem2.TextSize = New System.Drawing.Size(50, 13)
        '
        'xfRecuperacionCartera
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
        Me.Name = "xfRecuperacionCartera"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Reportes sobre recuperación de cartera"
        CType(Me.layoutControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.layoutControl.ResumeLayout(False)
        CType(Me.gcExistencia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcvExistencia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaInicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaInicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutControlGroup, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.itemGrid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lciFechaFin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private WithEvents layoutControl As DevExpress.XtraLayout.LayoutControl
    Private WithEvents gcExistencia As DevExpress.XtraGrid.GridControl
    Private WithEvents gcvExistencia As DevExpress.XtraGrid.Views.Grid.GridView
    Private WithEvents layoutControlGroup As DevExpress.XtraLayout.LayoutControlGroup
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
End Class
