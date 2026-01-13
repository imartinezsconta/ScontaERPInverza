<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class xfEquiposMaq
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfEquiposMaq))
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.tSerie = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.sbQuitarFoto = New DevExpress.XtraEditors.SimpleButton()
        Me.sbFoto = New DevExpress.XtraEditors.SimpleButton()
        Me.peFoto = New DevExpress.XtraEditors.PictureEdit()
        Me.tPlaca = New DevExpress.XtraEditors.TextEdit()
        Me.tEquipo = New DevExpress.XtraEditors.TextEdit()
        Me.tModelo = New DevExpress.XtraEditors.TextEdit()
        Me.tMarca = New DevExpress.XtraEditors.TextEdit()
        Me.tCodigo = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.gcBotones = New DevExpress.XtraEditors.GroupControl()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCrear = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tSerie.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.peFoto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tPlaca.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEquipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tModelo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tMarca.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tCodigo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcBotones.SuspendLayout()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gcControles
        '
        Me.gcControles.Controls.Add(Me.tRS)
        Me.gcControles.Controls.Add(Me.LabelControl11)
        Me.gcControles.Controls.Add(Me.tEmpresa)
        Me.gcControles.Controls.Add(Me.tSerie)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.sbQuitarFoto)
        Me.gcControles.Controls.Add(Me.sbFoto)
        Me.gcControles.Controls.Add(Me.peFoto)
        Me.gcControles.Controls.Add(Me.tPlaca)
        Me.gcControles.Controls.Add(Me.tEquipo)
        Me.gcControles.Controls.Add(Me.tModelo)
        Me.gcControles.Controls.Add(Me.tMarca)
        Me.gcControles.Controls.Add(Me.tCodigo)
        Me.gcControles.Controls.Add(Me.LabelControl8)
        Me.gcControles.Controls.Add(Me.LabelControl7)
        Me.gcControles.Controls.Add(Me.LabelControl6)
        Me.gcControles.Controls.Add(Me.LabelControl4)
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(955, 189)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Informacion"
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(278, 29)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.Mask.EditMask = "(\d|J)\d\d\d\d\d\d\d\d\d\d\d\d\d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tRS.Size = New System.Drawing.Size(264, 20)
        Me.tRS.TabIndex = 27
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl11.Appearance.Options.UseForeColor = True
        Me.LabelControl11.Enabled = False
        Me.LabelControl11.Location = New System.Drawing.Point(12, 32)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl11.TabIndex = 25
        Me.LabelControl11.Text = "Id Empresa:"
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(100, 29)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Size = New System.Drawing.Size(172, 20)
        Me.tEmpresa.TabIndex = 26
        '
        'tSerie
        '
        Me.tSerie.Location = New System.Drawing.Point(100, 154)
        Me.tSerie.Name = "tSerie"
        Me.tSerie.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tSerie.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tSerie.Properties.Appearance.Options.UseBackColor = True
        Me.tSerie.Properties.Appearance.Options.UseFont = True
        Me.tSerie.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tSerie.Size = New System.Drawing.Size(442, 22)
        Me.tSerie.TabIndex = 11
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(12, 157)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(39, 16)
        Me.LabelControl2.TabIndex = 10
        Me.LabelControl2.Text = "Serie :"
        '
        'sbQuitarFoto
        '
        Me.sbQuitarFoto.Location = New System.Drawing.Point(560, 126)
        Me.sbQuitarFoto.Name = "sbQuitarFoto"
        Me.sbQuitarFoto.Size = New System.Drawing.Size(75, 23)
        Me.sbQuitarFoto.TabIndex = 14
        Me.sbQuitarFoto.Text = "Quitar"
        '
        'sbFoto
        '
        Me.sbFoto.Location = New System.Drawing.Point(560, 101)
        Me.sbFoto.Name = "sbFoto"
        Me.sbFoto.Size = New System.Drawing.Size(75, 23)
        Me.sbFoto.TabIndex = 13
        Me.sbFoto.Text = "Cargar"
        '
        'peFoto
        '
        Me.peFoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.peFoto.Location = New System.Drawing.Point(641, 58)
        Me.peFoto.Name = "peFoto"
        Me.peFoto.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch
        Me.peFoto.Size = New System.Drawing.Size(302, 118)
        Me.peFoto.TabIndex = 15
        '
        'tPlaca
        '
        Me.tPlaca.Location = New System.Drawing.Point(323, 55)
        Me.tPlaca.Name = "tPlaca"
        Me.tPlaca.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tPlaca.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tPlaca.Properties.Appearance.Options.UseBackColor = True
        Me.tPlaca.Properties.Appearance.Options.UseFont = True
        Me.tPlaca.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tPlaca.Size = New System.Drawing.Size(219, 22)
        Me.tPlaca.TabIndex = 3
        '
        'tEquipo
        '
        Me.tEquipo.Location = New System.Drawing.Point(100, 80)
        Me.tEquipo.Name = "tEquipo"
        Me.tEquipo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tEquipo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tEquipo.Properties.Appearance.Options.UseBackColor = True
        Me.tEquipo.Properties.Appearance.Options.UseFont = True
        Me.tEquipo.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tEquipo.Size = New System.Drawing.Size(442, 22)
        Me.tEquipo.TabIndex = 5
        '
        'tModelo
        '
        Me.tModelo.Location = New System.Drawing.Point(100, 130)
        Me.tModelo.Name = "tModelo"
        Me.tModelo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tModelo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tModelo.Properties.Appearance.Options.UseBackColor = True
        Me.tModelo.Properties.Appearance.Options.UseFont = True
        Me.tModelo.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tModelo.Size = New System.Drawing.Size(442, 22)
        Me.tModelo.TabIndex = 9
        '
        'tMarca
        '
        Me.tMarca.Location = New System.Drawing.Point(100, 105)
        Me.tMarca.Name = "tMarca"
        Me.tMarca.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tMarca.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tMarca.Properties.Appearance.Options.UseBackColor = True
        Me.tMarca.Properties.Appearance.Options.UseFont = True
        Me.tMarca.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tMarca.Size = New System.Drawing.Size(442, 22)
        Me.tMarca.TabIndex = 7
        '
        'tCodigo
        '
        Me.tCodigo.Location = New System.Drawing.Point(100, 55)
        Me.tCodigo.Name = "tCodigo"
        Me.tCodigo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCodigo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tCodigo.Properties.Appearance.Options.UseBackColor = True
        Me.tCodigo.Properties.Appearance.Options.UseFont = True
        Me.tCodigo.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tCodigo.Size = New System.Drawing.Size(172, 22)
        Me.tCodigo.TabIndex = 1
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(560, 79)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(67, 16)
        Me.LabelControl8.TabIndex = 12
        Me.LabelControl8.Text = "Circulación:"
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(278, 58)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(39, 16)
        Me.LabelControl7.TabIndex = 2
        Me.LabelControl7.Text = "Placa :"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(12, 83)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(47, 16)
        Me.LabelControl6.TabIndex = 4
        Me.LabelControl6.Text = "Equipo :"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(12, 133)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(50, 16)
        Me.LabelControl4.TabIndex = 8
        Me.LabelControl4.Text = "Modelo :"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(12, 108)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(44, 16)
        Me.LabelControl3.TabIndex = 6
        Me.LabelControl3.Text = "Marca :"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(12, 58)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(48, 16)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Código :"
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
        Me.gcBotones.Controls.Add(Me.sbCancelar)
        Me.gcBotones.Controls.Add(Me.sbGuardar)
        Me.gcBotones.Controls.Add(Me.sbCrear)
        Me.gcBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcBotones.Location = New System.Drawing.Point(0, 189)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(955, 75)
        Me.gcBotones.TabIndex = 1
        Me.gcBotones.Text = "Botones de Acción"
        '
        'sbSalir
        '
        Me.sbSalir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbSalir.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbSalir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.Appearance.Options.UseBackColor = True
        Me.sbSalir.Appearance.Options.UseFont = True
        Me.sbSalir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbSalir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.AppearanceHovered.Options.UseBackColor = True
        Me.sbSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbSalir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbSalir.ImageOptions.Image = CType(resources.GetObject("sbSalir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbSalir.Location = New System.Drawing.Point(536, 27)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 4
        Me.sbSalir.Text = "Salir"
        '
        'sbCancelar
        '
        Me.sbCancelar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCancelar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCancelar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbCancelar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCancelar.Appearance.Options.UseBackColor = True
        Me.sbCancelar.Appearance.Options.UseFont = True
        Me.sbCancelar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCancelar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCancelar.AppearanceHovered.Options.UseBackColor = True
        Me.sbCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCancelar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCancelar.ImageOptions.Image = CType(resources.GetObject("sbCancelar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCancelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCancelar.Location = New System.Drawing.Point(418, 27)
        Me.sbCancelar.Name = "sbCancelar"
        Me.sbCancelar.Size = New System.Drawing.Size(112, 37)
        Me.sbCancelar.TabIndex = 2
        Me.sbCancelar.Text = "Cancelar"
        '
        'sbGuardar
        '
        Me.sbGuardar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbGuardar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbGuardar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbGuardar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbGuardar.Appearance.Options.UseBackColor = True
        Me.sbGuardar.Appearance.Options.UseFont = True
        Me.sbGuardar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbGuardar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbGuardar.AppearanceHovered.Options.UseBackColor = True
        Me.sbGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbGuardar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbGuardar.ImageOptions.Image = CType(resources.GetObject("sbGuardar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbGuardar.Location = New System.Drawing.Point(300, 27)
        Me.sbGuardar.Name = "sbGuardar"
        Me.sbGuardar.Size = New System.Drawing.Size(112, 37)
        Me.sbGuardar.TabIndex = 1
        Me.sbGuardar.Text = "Guardar"
        '
        'sbCrear
        '
        Me.sbCrear.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCrear.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCrear.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbCrear.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCrear.Appearance.Options.UseBackColor = True
        Me.sbCrear.Appearance.Options.UseFont = True
        Me.sbCrear.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCrear.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCrear.AppearanceHovered.Options.UseBackColor = True
        Me.sbCrear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCrear.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCrear.ImageOptions.Image = CType(resources.GetObject("sbCrear.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCrear.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCrear.Location = New System.Drawing.Point(189, 27)
        Me.sbCrear.Name = "sbCrear"
        Me.sbCrear.Size = New System.Drawing.Size(105, 37)
        Me.sbCrear.TabIndex = 0
        Me.sbCrear.Text = "Crear"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gcDatos)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 264)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(955, 286)
        Me.GroupControl1.TabIndex = 2
        Me.GroupControl1.Text = "Lista de Proveedores"
        '
        'gcDatos
        '
        Me.gcDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatos.Location = New System.Drawing.Point(2, 20)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.Size = New System.Drawing.Size(951, 264)
        Me.gcDatos.TabIndex = 0
        Me.gcDatos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatos})
        '
        'gvDatos
        '
        Me.gvDatos.GridControl = Me.gcDatos
        Me.gvDatos.Name = "gvDatos"
        Me.gvDatos.OptionsBehavior.Editable = False
        Me.gvDatos.OptionsView.ShowGroupPanel = False
        '
        'xfEquiposMaq
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(955, 550)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.gcBotones)
        Me.Controls.Add(Me.gcControles)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfEquiposMaq"
        Me.Text = "Catalogo de Equipos y Maquinarias"
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tSerie.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.peFoto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tPlaca.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEquipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tModelo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tMarca.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCodigo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents tPlaca As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tEquipo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tModelo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tMarca As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tCodigo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents gcBotones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCrear As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcDatos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents peFoto As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents sbQuitarFoto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbFoto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents tSerie As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
End Class
