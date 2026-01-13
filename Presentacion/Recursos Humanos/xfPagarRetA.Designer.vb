<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class xfPagarRetA
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfPagarRetA))
        Me.gcConsulta = New DevExpress.XtraEditors.GroupControl()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcBotones = New DevExpress.XtraEditors.GroupControl()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCrear = New DevExpress.XtraEditors.SimpleButton()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.tePagarseA = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.sbProveedor = New DevExpress.XtraEditors.SimpleButton()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.teConcepto = New DevExpress.XtraEditors.TextEdit()
        Me.teDireccion = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.teNombre = New DevExpress.XtraEditors.TextEdit()
        Me.teIdPRA = New DevExpress.XtraEditors.TextEdit()
        Me.glueCC = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCC = New DevExpress.XtraGrid.Views.Grid.GridView()
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcConsulta.SuspendLayout()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcBotones.SuspendLayout()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.tePagarseA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teConcepto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teDireccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teNombre.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdPRA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gcConsulta
        '
        Me.gcConsulta.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcConsulta.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcConsulta.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcConsulta.Appearance.Options.UseBackColor = True
        Me.gcConsulta.Controls.Add(Me.gcDatos)
        Me.gcConsulta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcConsulta.Location = New System.Drawing.Point(0, 253)
        Me.gcConsulta.Name = "gcConsulta"
        Me.gcConsulta.Size = New System.Drawing.Size(704, 174)
        Me.gcConsulta.TabIndex = 2
        Me.gcConsulta.Text = "Consulta de Datos"
        '
        'gcDatos
        '
        Me.gcDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatos.Location = New System.Drawing.Point(2, 20)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.Size = New System.Drawing.Size(700, 152)
        Me.gcDatos.TabIndex = 0
        Me.gcDatos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatos})
        '
        'gvDatos
        '
        Me.gvDatos.GridControl = Me.gcDatos
        Me.gvDatos.Name = "gvDatos"
        Me.gvDatos.OptionsBehavior.Editable = False
        Me.gvDatos.OptionsSelection.MultiSelect = True
        Me.gvDatos.OptionsView.ShowGroupPanel = False
        '
        'gcBotones
        '
        Me.gcBotones.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcBotones.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcBotones.Appearance.ForeColor = System.Drawing.Color.White
        Me.gcBotones.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcBotones.Appearance.Options.UseBackColor = True
        Me.gcBotones.Appearance.Options.UseForeColor = True
        Me.gcBotones.Controls.Add(Me.sbSalir)
        Me.gcBotones.Controls.Add(Me.sbImprimir)
        Me.gcBotones.Controls.Add(Me.sbCancelar)
        Me.gcBotones.Controls.Add(Me.sbGuardar)
        Me.gcBotones.Controls.Add(Me.sbCrear)
        Me.gcBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcBotones.Location = New System.Drawing.Point(0, 193)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(704, 60)
        Me.gcBotones.TabIndex = 1
        Me.gcBotones.Text = "Botones de Acción"
        '
        'sbSalir
        '
        Me.sbSalir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbSalir.Appearance.Font = New System.Drawing.Font("Tw Cen MT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbSalir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.Appearance.Options.UseBackColor = True
        Me.sbSalir.Appearance.Options.UseFont = True
        Me.sbSalir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbSalir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.AppearanceHovered.Options.UseBackColor = True
        Me.sbSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbSalir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbSalir.ImageOptions.Image = CType(resources.GetObject("sbSalir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbSalir.Location = New System.Drawing.Point(411, 20)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 4
        Me.sbSalir.Text = "Salir"
        '
        'sbImprimir
        '
        Me.sbImprimir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbImprimir.Appearance.Font = New System.Drawing.Font("Tw Cen MT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbImprimir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.Appearance.Options.UseBackColor = True
        Me.sbImprimir.Appearance.Options.UseFont = True
        Me.sbImprimir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbImprimir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.AppearanceHovered.Options.UseBackColor = True
        Me.sbImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbImprimir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbImprimir.ImageOptions.Image = CType(resources.GetObject("sbImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbImprimir.Location = New System.Drawing.Point(529, 20)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(112, 37)
        Me.sbImprimir.TabIndex = 3
        Me.sbImprimir.Text = "Imprimir"
        Me.sbImprimir.Visible = False
        '
        'sbCancelar
        '
        Me.sbCancelar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCancelar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCancelar.Appearance.Font = New System.Drawing.Font("Tw Cen MT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbCancelar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCancelar.Appearance.Options.UseBackColor = True
        Me.sbCancelar.Appearance.Options.UseFont = True
        Me.sbCancelar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCancelar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCancelar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCancelar.AppearanceHovered.Options.UseBackColor = True
        Me.sbCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCancelar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCancelar.ImageOptions.Image = CType(resources.GetObject("sbCancelar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCancelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCancelar.Location = New System.Drawing.Point(293, 20)
        Me.sbCancelar.Name = "sbCancelar"
        Me.sbCancelar.Size = New System.Drawing.Size(112, 37)
        Me.sbCancelar.TabIndex = 2
        Me.sbCancelar.Text = "Cancelar"
        '
        'sbGuardar
        '
        Me.sbGuardar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbGuardar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbGuardar.Appearance.Font = New System.Drawing.Font("Tw Cen MT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbGuardar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbGuardar.Appearance.Options.UseBackColor = True
        Me.sbGuardar.Appearance.Options.UseFont = True
        Me.sbGuardar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbGuardar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbGuardar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbGuardar.AppearanceHovered.Options.UseBackColor = True
        Me.sbGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbGuardar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbGuardar.ImageOptions.Image = CType(resources.GetObject("sbGuardar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbGuardar.Location = New System.Drawing.Point(175, 20)
        Me.sbGuardar.Name = "sbGuardar"
        Me.sbGuardar.Size = New System.Drawing.Size(112, 37)
        Me.sbGuardar.TabIndex = 1
        Me.sbGuardar.Text = "Guardar"
        '
        'sbCrear
        '
        Me.sbCrear.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCrear.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCrear.Appearance.Font = New System.Drawing.Font("Tw Cen MT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbCrear.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCrear.Appearance.Options.UseBackColor = True
        Me.sbCrear.Appearance.Options.UseFont = True
        Me.sbCrear.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCrear.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCrear.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCrear.AppearanceHovered.Options.UseBackColor = True
        Me.sbCrear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCrear.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCrear.ImageOptions.Image = CType(resources.GetObject("sbCrear.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCrear.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCrear.Location = New System.Drawing.Point(64, 20)
        Me.sbCrear.Name = "sbCrear"
        Me.sbCrear.Size = New System.Drawing.Size(105, 37)
        Me.sbCrear.TabIndex = 0
        Me.sbCrear.Text = "Crear"
        '
        'gcControles
        '
        Me.gcControles.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcControles.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcControles.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcControles.Appearance.Options.UseBackColor = True
        Me.gcControles.Controls.Add(Me.tePagarseA)
        Me.gcControles.Controls.Add(Me.LabelControl4)
        Me.gcControles.Controls.Add(Me.sbProveedor)
        Me.gcControles.Controls.Add(Me.tRS)
        Me.gcControles.Controls.Add(Me.LabelControl11)
        Me.gcControles.Controls.Add(Me.tEmpresa)
        Me.gcControles.Controls.Add(Me.LabelControl6)
        Me.gcControles.Controls.Add(Me.teConcepto)
        Me.gcControles.Controls.Add(Me.teDireccion)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.LabelControl5)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.teNombre)
        Me.gcControles.Controls.Add(Me.teIdPRA)
        Me.gcControles.Controls.Add(Me.glueCC)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(704, 193)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Controles de Ingreso de Información"
        '
        'tePagarseA
        '
        Me.tePagarseA.Location = New System.Drawing.Point(100, 104)
        Me.tePagarseA.Name = "tePagarseA"
        Me.tePagarseA.Size = New System.Drawing.Size(599, 20)
        Me.tePagarseA.TabIndex = 11
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(5, 107)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(53, 13)
        Me.LabelControl4.TabIndex = 10
        Me.LabelControl4.Text = "Pagarse A:"
        '
        'sbProveedor
        '
        Me.sbProveedor.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbProveedor.Appearance.Options.UseFont = True
        Me.sbProveedor.ImageOptions.Image = CType(resources.GetObject("sbProveedor.ImageOptions.Image"), System.Drawing.Image)
        Me.sbProveedor.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.sbProveedor.Location = New System.Drawing.Point(666, 75)
        Me.sbProveedor.Name = "sbProveedor"
        Me.sbProveedor.Size = New System.Drawing.Size(33, 25)
        Me.sbProveedor.TabIndex = 9
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(181, 26)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.Mask.EditMask = "(\d|J)\d\d\d\d\d\d\d\d\d\d\d\d\d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tRS.Size = New System.Drawing.Size(518, 20)
        Me.tRS.TabIndex = 2
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl11.Appearance.Options.UseForeColor = True
        Me.LabelControl11.Location = New System.Drawing.Point(5, 29)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl11.TabIndex = 0
        Me.LabelControl11.Text = "Id Empresa:"
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(100, 26)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Size = New System.Drawing.Size(75, 20)
        Me.tEmpresa.TabIndex = 1
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(5, 159)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(50, 13)
        Me.LabelControl6.TabIndex = 14
        Me.LabelControl6.Text = "Concepto:"
        '
        'teConcepto
        '
        Me.teConcepto.Location = New System.Drawing.Point(100, 156)
        Me.teConcepto.Name = "teConcepto"
        Me.teConcepto.Size = New System.Drawing.Size(599, 20)
        Me.teConcepto.TabIndex = 15
        '
        'teDireccion
        '
        Me.teDireccion.Location = New System.Drawing.Point(100, 130)
        Me.teDireccion.Name = "teDireccion"
        Me.teDireccion.Size = New System.Drawing.Size(599, 20)
        Me.teDireccion.TabIndex = 13
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(5, 133)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(47, 13)
        Me.LabelControl1.TabIndex = 12
        Me.LabelControl1.Text = "Dirección:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(5, 81)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(85, 13)
        Me.LabelControl3.TabIndex = 7
        Me.LabelControl3.Text = "Cuenta Contable:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(181, 55)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(113, 13)
        Me.LabelControl5.TabIndex = 5
        Me.LabelControl5.Text = "Nombre o Razón Social:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(5, 55)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(72, 13)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Id Beneficiario:"
        '
        'teNombre
        '
        Me.teNombre.Location = New System.Drawing.Point(300, 52)
        Me.teNombre.Name = "teNombre"
        Me.teNombre.Size = New System.Drawing.Size(399, 20)
        Me.teNombre.TabIndex = 6
        '
        'teIdPRA
        '
        Me.teIdPRA.Enabled = False
        Me.teIdPRA.Location = New System.Drawing.Point(100, 52)
        Me.teIdPRA.Name = "teIdPRA"
        Me.teIdPRA.Size = New System.Drawing.Size(75, 20)
        Me.teIdPRA.TabIndex = 4
        '
        'glueCC
        '
        Me.glueCC.Location = New System.Drawing.Point(100, 78)
        Me.glueCC.Name = "glueCC"
        Me.glueCC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCC.Properties.NullText = ""
        Me.glueCC.Properties.PopupView = Me.gluevCC
        Me.glueCC.Size = New System.Drawing.Size(563, 20)
        Me.glueCC.TabIndex = 8
        '
        'gluevCC
        '
        Me.gluevCC.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCC.Name = "gluevCC"
        Me.gluevCC.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCC.OptionsView.ShowGroupPanel = False
        '
        'xfPagarRetA
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(704, 427)
        Me.ControlBox = False
        Me.Controls.Add(Me.gcConsulta)
        Me.Controls.Add(Me.gcBotones)
        Me.Controls.Add(Me.gcControles)
        Me.Name = "xfPagarRetA"
        Me.Text = "Catálogo de Instituciones o Personas para emitir Pagos de Retenciones"
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcConsulta.ResumeLayout(False)
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.tePagarseA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teConcepto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teDireccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teNombre.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdPRA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gcConsulta As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcDatos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcBotones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCrear As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teNombre As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teIdPRA As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teConcepto As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teDireccion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents glueCC As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCC As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents sbProveedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents tePagarseA As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
End Class
