<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xfClasificacionPrestamos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfClasificacionPrestamos))
        Dim WindowsUIButtonImageOptions2 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions3 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions4 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.dataLayoutControl1 = New DevExpress.XtraDataLayout.DataLayoutControl()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.glueCC = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCC = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.ceAplicada = New DevExpress.XtraEditors.CheckEdit()
        Me.teDescripcion = New DevExpress.XtraEditors.TextEdit()
        Me.teIdTP = New DevExpress.XtraEditors.TextEdit()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.layoutControlGroup1 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.gcConsultaitem = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.gcDatositem = New DevExpress.XtraLayout.LayoutControlItem()
        Me.lcgControles = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.tEmpresaitem = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.teDescripcionitem = New DevExpress.XtraLayout.LayoutControlItem()
        Me.teIdTPitem = New DevExpress.XtraLayout.LayoutControlItem()
        Me.glueCCitem = New DevExpress.XtraLayout.LayoutControlItem()
        Me.ceAplicadaitem = New DevExpress.XtraLayout.LayoutControlItem()
        Me.wuiPanel = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        CType(Me.dataLayoutControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.dataLayoutControl1.SuspendLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ceAplicada.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdTP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutControlGroup1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcConsultaitem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcDatositem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lcgControles, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresaitem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teDescripcionitem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdTPitem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCCitem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ceAplicadaitem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dataLayoutControl1
        '
        Me.dataLayoutControl1.AllowCustomization = False
        Me.dataLayoutControl1.Controls.Add(Me.tRS)
        Me.dataLayoutControl1.Controls.Add(Me.glueCC)
        Me.dataLayoutControl1.Controls.Add(Me.tEmpresa)
        Me.dataLayoutControl1.Controls.Add(Me.ceAplicada)
        Me.dataLayoutControl1.Controls.Add(Me.teDescripcion)
        Me.dataLayoutControl1.Controls.Add(Me.teIdTP)
        Me.dataLayoutControl1.Controls.Add(Me.gcDatos)
        Me.dataLayoutControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dataLayoutControl1.Location = New System.Drawing.Point(0, 0)
        Me.dataLayoutControl1.Name = "dataLayoutControl1"
        Me.dataLayoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(836, 166, 650, 400)
        Me.dataLayoutControl1.Root = Me.layoutControlGroup1
        Me.dataLayoutControl1.Size = New System.Drawing.Size(784, 515)
        Me.dataLayoutControl1.TabIndex = 0
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(227, 42)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.Mask.EditMask = "(\d|J)\d\d\d\d\d\d\d\d\d\d\d\d\d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tRS.Size = New System.Drawing.Size(533, 20)
        Me.tRS.StyleController = Me.dataLayoutControl1
        Me.tRS.TabIndex = 37
        '
        'glueCC
        '
        Me.glueCC.Location = New System.Drawing.Point(168, 90)
        Me.glueCC.Name = "glueCC"
        Me.glueCC.Properties.AutoHeight = False
        Me.glueCC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCC.Properties.NullText = ""
        Me.glueCC.Properties.PopupView = Me.gluevCC
        Me.glueCC.Size = New System.Drawing.Size(592, 20)
        Me.glueCC.StyleController = Me.dataLayoutControl1
        Me.glueCC.TabIndex = 36
        '
        'gluevCC
        '
        Me.gluevCC.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCC.Name = "gluevCC"
        Me.gluevCC.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCC.OptionsView.ShowAutoFilterRow = True
        Me.gluevCC.OptionsView.ShowGroupPanel = False
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(168, 42)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Size = New System.Drawing.Size(55, 20)
        Me.tEmpresa.StyleController = Me.dataLayoutControl1
        Me.tEmpresa.TabIndex = 1
        '
        'ceAplicada
        '
        Me.ceAplicada.Location = New System.Drawing.Point(168, 114)
        Me.ceAplicada.Name = "ceAplicada"
        Me.ceAplicada.Properties.Caption = "Check = Activa"
        Me.ceAplicada.Size = New System.Drawing.Size(592, 19)
        Me.ceAplicada.StyleController = Me.dataLayoutControl1
        Me.ceAplicada.TabIndex = 6
        '
        'teDescripcion
        '
        Me.teDescripcion.Location = New System.Drawing.Point(371, 66)
        Me.teDescripcion.Name = "teDescripcion"
        Me.teDescripcion.Size = New System.Drawing.Size(389, 20)
        Me.teDescripcion.StyleController = Me.dataLayoutControl1
        Me.teDescripcion.TabIndex = 12
        '
        'teIdTP
        '
        Me.teIdTP.Enabled = False
        Me.teIdTP.Location = New System.Drawing.Point(168, 66)
        Me.teIdTP.Name = "teIdTP"
        Me.teIdTP.Size = New System.Drawing.Size(55, 20)
        Me.teIdTP.StyleController = Me.dataLayoutControl1
        Me.teIdTP.TabIndex = 4
        '
        'gcDatos
        '
        Me.gcDatos.Location = New System.Drawing.Point(24, 179)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.Size = New System.Drawing.Size(736, 312)
        Me.gcDatos.TabIndex = 0
        Me.gcDatos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatos})
        '
        'gvDatos
        '
        Me.gvDatos.GridControl = Me.gcDatos
        Me.gvDatos.Name = "gvDatos"
        Me.gvDatos.OptionsBehavior.Editable = False
        Me.gvDatos.OptionsSelection.MultiSelect = True
        Me.gvDatos.OptionsView.ShowAutoFilterRow = True
        Me.gvDatos.OptionsView.ShowGroupPanel = False
        '
        'layoutControlGroup1
        '
        Me.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.layoutControlGroup1.GroupBordersVisible = False
        Me.layoutControlGroup1.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.gcConsultaitem, Me.lcgControles})
        Me.layoutControlGroup1.Name = "Root"
        Me.layoutControlGroup1.Size = New System.Drawing.Size(784, 515)
        Me.layoutControlGroup1.TextVisible = False
        '
        'gcConsultaitem
        '
        Me.gcConsultaitem.CustomizationFormText = "Consulta de Datos"
        Me.gcConsultaitem.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.gcDatositem})
        Me.gcConsultaitem.Location = New System.Drawing.Point(0, 137)
        Me.gcConsultaitem.Name = "gcConsultaitem"
        Me.gcConsultaitem.Size = New System.Drawing.Size(764, 358)
        Me.gcConsultaitem.Text = "Consulta de Datos"
        '
        'gcDatositem
        '
        Me.gcDatositem.Control = Me.gcDatos
        Me.gcDatositem.CustomizationFormText = "gcDatositem"
        Me.gcDatositem.Location = New System.Drawing.Point(0, 0)
        Me.gcDatositem.Name = "gcDatositem"
        Me.gcDatositem.Size = New System.Drawing.Size(740, 316)
        Me.gcDatositem.TextSize = New System.Drawing.Size(0, 0)
        Me.gcDatositem.TextVisible = False
        '
        'lcgControles
        '
        Me.lcgControles.Enabled = False
        Me.lcgControles.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.tEmpresaitem, Me.LayoutControlItem1, Me.teDescripcionitem, Me.teIdTPitem, Me.glueCCitem, Me.ceAplicadaitem})
        Me.lcgControles.Location = New System.Drawing.Point(0, 0)
        Me.lcgControles.Name = "lcgControles"
        Me.lcgControles.Size = New System.Drawing.Size(764, 137)
        Me.lcgControles.Text = "Datos del Formulario"
        '
        'tEmpresaitem
        '
        Me.tEmpresaitem.Control = Me.tEmpresa
        Me.tEmpresaitem.CustomizationFormText = "Id Empresa:"
        Me.tEmpresaitem.Location = New System.Drawing.Point(0, 0)
        Me.tEmpresaitem.Name = "tEmpresaitem"
        Me.tEmpresaitem.Size = New System.Drawing.Size(203, 24)
        Me.tEmpresaitem.Text = "Id Empresa:"
        Me.tEmpresaitem.TextLocation = DevExpress.Utils.Locations.Left
        Me.tEmpresaitem.TextSize = New System.Drawing.Size(141, 13)
        '
        'LayoutControlItem1
        '
        Me.LayoutControlItem1.Control = Me.tRS
        Me.LayoutControlItem1.Location = New System.Drawing.Point(203, 0)
        Me.LayoutControlItem1.Name = "LayoutControlItem1"
        Me.LayoutControlItem1.Size = New System.Drawing.Size(537, 24)
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem1.TextVisible = False
        '
        'teDescripcionitem
        '
        Me.teDescripcionitem.Control = Me.teDescripcion
        Me.teDescripcionitem.CustomizationFormText = "Descripción:"
        Me.teDescripcionitem.Location = New System.Drawing.Point(203, 24)
        Me.teDescripcionitem.Name = "teDescripcionitem"
        Me.teDescripcionitem.Size = New System.Drawing.Size(537, 24)
        Me.teDescripcionitem.Text = "Descripción:"
        Me.teDescripcionitem.TextLocation = DevExpress.Utils.Locations.Left
        Me.teDescripcionitem.TextSize = New System.Drawing.Size(141, 13)
        '
        'teIdTPitem
        '
        Me.teIdTPitem.Control = Me.teIdTP
        Me.teIdTPitem.CustomizationFormText = "Id Deducción:"
        Me.teIdTPitem.Location = New System.Drawing.Point(0, 24)
        Me.teIdTPitem.Name = "teIdTPitem"
        Me.teIdTPitem.Size = New System.Drawing.Size(203, 24)
        Me.teIdTPitem.Text = "Id Deducción:"
        Me.teIdTPitem.TextLocation = DevExpress.Utils.Locations.Left
        Me.teIdTPitem.TextSize = New System.Drawing.Size(141, 13)
        '
        'glueCCitem
        '
        Me.glueCCitem.Control = Me.glueCC
        Me.glueCCitem.CustomizationFormText = "Cuenta Contable (Préstamo):"
        Me.glueCCitem.Location = New System.Drawing.Point(0, 48)
        Me.glueCCitem.Name = "glueCCitem"
        Me.glueCCitem.Size = New System.Drawing.Size(740, 24)
        Me.glueCCitem.Text = "Cuenta Contable (Préstamo):"
        Me.glueCCitem.TextLocation = DevExpress.Utils.Locations.Left
        Me.glueCCitem.TextSize = New System.Drawing.Size(141, 13)
        '
        'ceAplicadaitem
        '
        Me.ceAplicadaitem.Control = Me.ceAplicada
        Me.ceAplicadaitem.CustomizationFormText = "Activa:"
        Me.ceAplicadaitem.Location = New System.Drawing.Point(0, 72)
        Me.ceAplicadaitem.Name = "ceAplicadaitem"
        Me.ceAplicadaitem.Size = New System.Drawing.Size(740, 23)
        Me.ceAplicadaitem.Text = "Activa:"
        Me.ceAplicadaitem.TextLocation = DevExpress.Utils.Locations.Left
        Me.ceAplicadaitem.TextSize = New System.Drawing.Size(141, 13)
        '
        'wuiPanel
        '
        Me.wuiPanel.AppearanceButton.Hovered.BackColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiPanel.AppearanceButton.Hovered.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.wuiPanel.AppearanceButton.Hovered.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiPanel.AppearanceButton.Hovered.Options.UseBackColor = True
        Me.wuiPanel.AppearanceButton.Hovered.Options.UseFont = True
        Me.wuiPanel.AppearanceButton.Hovered.Options.UseForeColor = True
        Me.wuiPanel.AppearanceButton.Normal.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.wuiPanel.AppearanceButton.Normal.Options.UseFont = True
        Me.wuiPanel.AppearanceButton.Pressed.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiPanel.AppearanceButton.Pressed.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.wuiPanel.AppearanceButton.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiPanel.AppearanceButton.Pressed.Options.UseBackColor = True
        Me.wuiPanel.AppearanceButton.Pressed.Options.UseFont = True
        Me.wuiPanel.AppearanceButton.Pressed.Options.UseForeColor = True
        Me.wuiPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer))
        WindowsUIButtonImageOptions1.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions1.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions2.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions2.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        WindowsUIButtonImageOptions3.ImageUri.Uri = "Reset;Size32x32;GrayScaled"
        WindowsUIButtonImageOptions4.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions4.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.wuiPanel.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Crear", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Crear", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Guardar", True, WindowsUIButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Guardar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Cancelar", True, WindowsUIButtonImageOptions3, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Cancelar", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Regresar", True, WindowsUIButtonImageOptions4, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Regresar", -1, False)})
        Me.wuiPanel.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.wuiPanel.EnableImageTransparency = True
        Me.wuiPanel.ForeColor = System.Drawing.Color.White
        Me.wuiPanel.Location = New System.Drawing.Point(0, 515)
        Me.wuiPanel.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.wuiPanel.MaximumSize = New System.Drawing.Size(0, 60)
        Me.wuiPanel.MinimumSize = New System.Drawing.Size(60, 60)
        Me.wuiPanel.Name = "wuiPanel"
        Me.wuiPanel.Size = New System.Drawing.Size(784, 60)
        Me.wuiPanel.TabIndex = 3
        Me.wuiPanel.Text = "Panel de Botones de Acción"
        '
        'xfClasificacionPrestamos
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange
        Me.ClientSize = New System.Drawing.Size(784, 575)
        Me.ControlBox = False
        Me.Controls.Add(Me.dataLayoutControl1)
        Me.Controls.Add(Me.wuiPanel)
        Me.Name = "xfClasificacionPrestamos"
        Me.Text = "Administración y Creación de Tipos de Préstamos"
        CType(Me.dataLayoutControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.dataLayoutControl1.ResumeLayout(False)
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ceAplicada.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdTP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutControlGroup1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcConsultaitem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcDatositem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lcgControles, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresaitem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teDescripcionitem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdTPitem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCCitem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ceAplicadaitem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private WithEvents dataLayoutControl1 As DevExpress.XtraDataLayout.DataLayoutControl
    Private WithEvents layoutControlGroup1 As DevExpress.XtraLayout.LayoutControlGroup
    Private WithEvents wuiPanel As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents glueCC As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCC As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents ceAplicada As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents teDescripcion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teIdTP As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tEmpresaitem As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents ceAplicadaitem As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents teDescripcionitem As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents teIdTPitem As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents glueCCitem As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents gcDatos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcConsultaitem As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents gcDatositem As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lcgControles As DevExpress.XtraLayout.LayoutControlGroup
End Class
