<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xfSegundoConteo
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
        Dim WindowsUIButtonImageOptions6 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfPrimerConteo))
        Me.dataLayoutControl1 = New DevExpress.XtraDataLayout.DataLayoutControl()
        Me.teProducto = New DevExpress.XtraEditors.TextEdit()
        Me.teIdInventario = New DevExpress.XtraEditors.TextEdit()
        Me.teIdMarbete = New DevExpress.XtraEditors.TextEdit()
        Me.teIdProducto = New DevExpress.XtraEditors.TextEdit()
        Me.teCodigoAlterno = New DevExpress.XtraEditors.TextEdit()
        Me.teCantidad = New DevExpress.XtraEditors.TextEdit()
        Me.layoutControlGroup1 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.lcgControles = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.LayoutControlItem6 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem3 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem4 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem5 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.EmptySpaceItem1 = New DevExpress.XtraLayout.EmptySpaceItem()
        Me.wuiBotones = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        CType(Me.dataLayoutControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.dataLayoutControl1.SuspendLayout()
        CType(Me.teProducto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdInventario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdMarbete.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdProducto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teCodigoAlterno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teCantidad.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutControlGroup1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lcgControles, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmptySpaceItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dataLayoutControl1
        '
        Me.dataLayoutControl1.AllowCustomization = False
        Me.dataLayoutControl1.Controls.Add(Me.teProducto)
        Me.dataLayoutControl1.Controls.Add(Me.teIdInventario)
        Me.dataLayoutControl1.Controls.Add(Me.teIdMarbete)
        Me.dataLayoutControl1.Controls.Add(Me.teIdProducto)
        Me.dataLayoutControl1.Controls.Add(Me.teCodigoAlterno)
        Me.dataLayoutControl1.Controls.Add(Me.teCantidad)
        Me.dataLayoutControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dataLayoutControl1.Location = New System.Drawing.Point(0, 0)
        Me.dataLayoutControl1.Name = "dataLayoutControl1"
        Me.dataLayoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(1093, 249, 650, 400)
        Me.dataLayoutControl1.Root = Me.layoutControlGroup1
        Me.dataLayoutControl1.Size = New System.Drawing.Size(1433, 210)
        Me.dataLayoutControl1.TabIndex = 0
        '
        'teProducto
        '
        Me.teProducto.Location = New System.Drawing.Point(166, 120)
        Me.teProducto.Name = "teProducto"
        Me.teProducto.Properties.Appearance.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.teProducto.Properties.Appearance.Options.UseFont = True
        Me.teProducto.Properties.ReadOnly = True
        Me.teProducto.Size = New System.Drawing.Size(1243, 30)
        Me.teProducto.StyleController = Me.dataLayoutControl1
        Me.teProducto.TabIndex = 42
        '
        'teIdInventario
        '
        Me.teIdInventario.Location = New System.Drawing.Point(166, 86)
        Me.teIdInventario.Name = "teIdInventario"
        Me.teIdInventario.Properties.Appearance.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.teIdInventario.Properties.Appearance.Options.UseFont = True
        Me.teIdInventario.Properties.ReadOnly = True
        Me.teIdInventario.Size = New System.Drawing.Size(206, 30)
        Me.teIdInventario.StyleController = Me.dataLayoutControl1
        Me.teIdInventario.TabIndex = 4
        '
        'teIdMarbete
        '
        Me.teIdMarbete.Location = New System.Drawing.Point(166, 52)
        Me.teIdMarbete.Name = "teIdMarbete"
        Me.teIdMarbete.Properties.Appearance.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.teIdMarbete.Properties.Appearance.Options.UseFont = True
        Me.teIdMarbete.Properties.Appearance.Options.UseTextOptions = True
        Me.teIdMarbete.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.teIdMarbete.Size = New System.Drawing.Size(1243, 30)
        Me.teIdMarbete.StyleController = Me.dataLayoutControl1
        Me.teIdMarbete.TabIndex = 4
        '
        'teIdProducto
        '
        Me.teIdProducto.Location = New System.Drawing.Point(518, 86)
        Me.teIdProducto.Name = "teIdProducto"
        Me.teIdProducto.Properties.Appearance.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.teIdProducto.Properties.Appearance.Options.UseFont = True
        Me.teIdProducto.Properties.ReadOnly = True
        Me.teIdProducto.Size = New System.Drawing.Size(371, 30)
        Me.teIdProducto.StyleController = Me.dataLayoutControl1
        Me.teIdProducto.TabIndex = 4
        '
        'teCodigoAlterno
        '
        Me.teCodigoAlterno.Location = New System.Drawing.Point(1035, 86)
        Me.teCodigoAlterno.Name = "teCodigoAlterno"
        Me.teCodigoAlterno.Properties.Appearance.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.teCodigoAlterno.Properties.Appearance.Options.UseFont = True
        Me.teCodigoAlterno.Properties.ReadOnly = True
        Me.teCodigoAlterno.Size = New System.Drawing.Size(374, 30)
        Me.teCodigoAlterno.StyleController = Me.dataLayoutControl1
        Me.teCodigoAlterno.TabIndex = 4
        '
        'teCantidad
        '
        Me.teCantidad.Location = New System.Drawing.Point(166, 154)
        Me.teCantidad.Name = "teCantidad"
        Me.teCantidad.Properties.Appearance.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.teCantidad.Properties.Appearance.Options.UseFont = True
        Me.teCantidad.Properties.Appearance.Options.UseTextOptions = True
        Me.teCantidad.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teCantidad.Properties.Mask.EditMask = "n2"
        Me.teCantidad.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teCantidad.Size = New System.Drawing.Size(548, 30)
        Me.teCantidad.StyleController = Me.dataLayoutControl1
        Me.teCantidad.TabIndex = 4
        '
        'layoutControlGroup1
        '
        Me.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.layoutControlGroup1.GroupBordersVisible = False
        Me.layoutControlGroup1.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.lcgControles})
        Me.layoutControlGroup1.Name = "Root"
        Me.layoutControlGroup1.Size = New System.Drawing.Size(1433, 210)
        Me.layoutControlGroup1.TextVisible = False
        '
        'lcgControles
        '
        Me.lcgControles.AppearanceGroup.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.lcgControles.AppearanceGroup.Options.UseFont = True
        Me.lcgControles.AppearanceItemCaption.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.lcgControles.AppearanceItemCaption.Options.UseFont = True
        Me.lcgControles.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.LayoutControlItem6, Me.LayoutControlItem1, Me.LayoutControlItem3, Me.LayoutControlItem2, Me.LayoutControlItem4, Me.LayoutControlItem5, Me.EmptySpaceItem1})
        Me.lcgControles.Location = New System.Drawing.Point(0, 0)
        Me.lcgControles.Name = "lcgControles"
        Me.lcgControles.Size = New System.Drawing.Size(1413, 190)
        Me.lcgControles.Text = "Datos a Ingresar"
        '
        'LayoutControlItem6
        '
        Me.LayoutControlItem6.AppearanceItemCaption.Font = New System.Drawing.Font("Tahoma", 15.0!)
        Me.LayoutControlItem6.AppearanceItemCaption.Options.UseFont = True
        Me.LayoutControlItem6.Control = Me.teProducto
        Me.LayoutControlItem6.Location = New System.Drawing.Point(0, 68)
        Me.LayoutControlItem6.Name = "LayoutControlItem6"
        Me.LayoutControlItem6.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem6.Size = New System.Drawing.Size(1389, 34)
        Me.LayoutControlItem6.Text = "Producto:"
        Me.LayoutControlItem6.TextSize = New System.Drawing.Size(136, 24)
        '
        'LayoutControlItem1
        '
        Me.LayoutControlItem1.AppearanceItemCaption.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.LayoutControlItem1.AppearanceItemCaption.Options.UseFont = True
        Me.LayoutControlItem1.Control = Me.teIdMarbete
        Me.LayoutControlItem1.CustomizationFormText = "Id Marbete"
        Me.LayoutControlItem1.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlItem1.Name = "LayoutControlItem1"
        Me.LayoutControlItem1.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem1.Size = New System.Drawing.Size(1389, 34)
        Me.LayoutControlItem1.Text = "Id Marbete:"
        Me.LayoutControlItem1.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(136, 23)
        Me.LayoutControlItem1.TextToControlDistance = 3
        '
        'LayoutControlItem3
        '
        Me.LayoutControlItem3.AppearanceItemCaption.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.LayoutControlItem3.AppearanceItemCaption.Options.UseFont = True
        Me.LayoutControlItem3.Control = Me.teIdInventario
        Me.LayoutControlItem3.Location = New System.Drawing.Point(0, 34)
        Me.LayoutControlItem3.Name = "LayoutControlItem3"
        Me.LayoutControlItem3.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem3.Size = New System.Drawing.Size(352, 34)
        Me.LayoutControlItem3.Text = "Id Inventario:"
        Me.LayoutControlItem3.TextSize = New System.Drawing.Size(136, 23)
        '
        'LayoutControlItem2
        '
        Me.LayoutControlItem2.AppearanceItemCaption.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.LayoutControlItem2.AppearanceItemCaption.Options.UseFont = True
        Me.LayoutControlItem2.Control = Me.teIdProducto
        Me.LayoutControlItem2.CustomizationFormText = "Id Producto:"
        Me.LayoutControlItem2.Location = New System.Drawing.Point(352, 34)
        Me.LayoutControlItem2.Name = "LayoutControlItem2"
        Me.LayoutControlItem2.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem2.Size = New System.Drawing.Size(517, 34)
        Me.LayoutControlItem2.Text = "Id Producto:"
        Me.LayoutControlItem2.TextSize = New System.Drawing.Size(136, 23)
        '
        'LayoutControlItem4
        '
        Me.LayoutControlItem4.AppearanceItemCaption.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.LayoutControlItem4.AppearanceItemCaption.Options.UseFont = True
        Me.LayoutControlItem4.Control = Me.teCodigoAlterno
        Me.LayoutControlItem4.CustomizationFormText = "Código Alterno:"
        Me.LayoutControlItem4.Location = New System.Drawing.Point(869, 34)
        Me.LayoutControlItem4.Name = "LayoutControlItem4"
        Me.LayoutControlItem4.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem4.Size = New System.Drawing.Size(520, 34)
        Me.LayoutControlItem4.Text = "Código Alterno:"
        Me.LayoutControlItem4.TextSize = New System.Drawing.Size(136, 23)
        '
        'LayoutControlItem5
        '
        Me.LayoutControlItem5.AppearanceItemCaption.Font = New System.Drawing.Font("Arial", 15.0!)
        Me.LayoutControlItem5.AppearanceItemCaption.Options.UseFont = True
        Me.LayoutControlItem5.Control = Me.teCantidad
        Me.LayoutControlItem5.CustomizationFormText = "Cantidad:"
        Me.LayoutControlItem5.Location = New System.Drawing.Point(0, 102)
        Me.LayoutControlItem5.Name = "LayoutControlItem5"
        Me.LayoutControlItem5.Padding = New DevExpress.XtraLayout.Utils.Padding(5, 2, 2, 2)
        Me.LayoutControlItem5.Size = New System.Drawing.Size(694, 36)
        Me.LayoutControlItem5.Text = "Cantidad:"
        Me.LayoutControlItem5.TextSize = New System.Drawing.Size(136, 23)
        '
        'EmptySpaceItem1
        '
        Me.EmptySpaceItem1.AllowHotTrack = False
        Me.EmptySpaceItem1.Location = New System.Drawing.Point(694, 102)
        Me.EmptySpaceItem1.Name = "EmptySpaceItem1"
        Me.EmptySpaceItem1.Size = New System.Drawing.Size(695, 36)
        Me.EmptySpaceItem1.TextSize = New System.Drawing.Size(0, 0)
        '
        'wuiBotones
        '
        Me.wuiBotones.AppearanceButton.Hovered.BackColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Hovered.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.wuiBotones.AppearanceButton.Hovered.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseBackColor = True
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseFont = True
        Me.wuiBotones.AppearanceButton.Hovered.Options.UseForeColor = True
        Me.wuiBotones.AppearanceButton.Normal.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.wuiBotones.AppearanceButton.Normal.Options.UseFont = True
        Me.wuiBotones.AppearanceButton.Pressed.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Pressed.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.wuiBotones.AppearanceButton.Pressed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(159, Byte), Integer))
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseBackColor = True
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseFont = True
        Me.wuiBotones.AppearanceButton.Pressed.Options.UseForeColor = True
        Me.wuiBotones.BackColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(63, Byte), Integer))
        WindowsUIButtonImageOptions6.SvgImage = CType(resources.GetObject("WindowsUIButtonImageOptions6.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.wuiBotones.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Regresar", True, WindowsUIButtonImageOptions6, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "Regresar", -1, False)})
        Me.wuiBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.wuiBotones.EnableImageTransparency = True
        Me.wuiBotones.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.wuiBotones.ForeColor = System.Drawing.Color.White
        Me.wuiBotones.Location = New System.Drawing.Point(0, 210)
        Me.wuiBotones.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.wuiBotones.MaximumSize = New System.Drawing.Size(0, 60)
        Me.wuiBotones.MinimumSize = New System.Drawing.Size(60, 60)
        Me.wuiBotones.Name = "wuiBotones"
        Me.wuiBotones.Size = New System.Drawing.Size(1433, 60)
        Me.wuiBotones.TabIndex = 3
        Me.wuiBotones.Text = "Botones de Acción"
        '
        'xfSegundoConteo
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange
        Me.ClientSize = New System.Drawing.Size(1433, 270)
        Me.ControlBox = False
        Me.Controls.Add(Me.dataLayoutControl1)
        Me.Controls.Add(Me.wuiBotones)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfSegundoConteo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ingreso del Segundo Conteo de la toma de Inventario Físico"
        CType(Me.dataLayoutControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.dataLayoutControl1.ResumeLayout(False)
        CType(Me.teProducto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdInventario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdMarbete.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdProducto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teCodigoAlterno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teCantidad.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutControlGroup1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lcgControles, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmptySpaceItem1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private WithEvents dataLayoutControl1 As DevExpress.XtraDataLayout.DataLayoutControl
    Private WithEvents layoutControlGroup1 As DevExpress.XtraLayout.LayoutControlGroup
    Private WithEvents wuiBotones As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents teIdInventario As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem3 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lcgControles As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents teProducto As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem6 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents teIdMarbete As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents teIdProducto As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teCodigoAlterno As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem4 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem2 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents teCantidad As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LayoutControlItem5 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents EmptySpaceItem1 As DevExpress.XtraLayout.EmptySpaceItem
End Class
