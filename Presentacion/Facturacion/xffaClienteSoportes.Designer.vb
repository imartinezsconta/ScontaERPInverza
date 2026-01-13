<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xffaClienteSoportes
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xffaClienteSoportes))
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl()
        Me.xtpGS = New DevExpress.XtraTab.XtraTabPage()
        Me.gcConsulta = New DevExpress.XtraEditors.GroupControl()
        Me.gallcSoportes = New DevExpress.XtraBars.Ribbon.GalleryControl()
        Me.GalleryControlClient1 = New DevExpress.XtraBars.Ribbon.GalleryControlClient()
        Me.xtpNS = New DevExpress.XtraTab.XtraTabPage()
        Me.gcBotones = New DevExpress.XtraEditors.GroupControl()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.tIdSoporte = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.tIdCliente = New DevExpress.XtraEditors.TextEdit()
        Me.sbQuitarFoto = New DevExpress.XtraEditors.SimpleButton()
        Me.sbFoto = New DevExpress.XtraEditors.SimpleButton()
        Me.peLogo = New DevExpress.XtraEditors.PictureEdit()
        Me.LabelControl48 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.tNA = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl()
        Me.tDescripcion = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.teRazonSocial = New DevExpress.XtraEditors.TextEdit()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.glueCSC = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCSC = New DevExpress.XtraGrid.Views.Grid.GridView()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.xtpGS.SuspendLayout()
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcConsulta.SuspendLayout()
        CType(Me.gallcSoportes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gallcSoportes.SuspendLayout()
        Me.xtpNS.SuspendLayout()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcBotones.SuspendLayout()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.tIdSoporte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdCliente.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.peLogo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tNA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teRazonSocial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCSC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCSC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraTabControl1.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.xtpGS
        Me.XtraTabControl1.Size = New System.Drawing.Size(942, 529)
        Me.XtraTabControl1.TabIndex = 0
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.xtpGS, Me.xtpNS})
        '
        'xtpGS
        '
        Me.xtpGS.Controls.Add(Me.gcConsulta)
        Me.xtpGS.Name = "xtpGS"
        Me.xtpGS.Size = New System.Drawing.Size(936, 501)
        Me.xtpGS.Text = "Galería de Soportes"
        '
        'gcConsulta
        '
        Me.gcConsulta.Controls.Add(Me.gallcSoportes)
        Me.gcConsulta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcConsulta.Location = New System.Drawing.Point(0, 0)
        Me.gcConsulta.Name = "gcConsulta"
        Me.gcConsulta.Size = New System.Drawing.Size(936, 501)
        Me.gcConsulta.TabIndex = 8
        Me.gcConsulta.Text = "Galería de Soportes"
        '
        'gallcSoportes
        '
        Me.gallcSoportes.Controls.Add(Me.GalleryControlClient1)
        Me.gallcSoportes.Dock = System.Windows.Forms.DockStyle.Fill
        '
        '
        '
        Me.gallcSoportes.Gallery.ColumnCount = 3
        Me.gallcSoportes.Gallery.DistanceBetweenItems = 10
        Me.gallcSoportes.Gallery.DistanceItemCaptionToDescription = 2
        Me.gallcSoportes.Gallery.DistanceItemImageToText = 2
        Me.gallcSoportes.Gallery.ImageSize = New System.Drawing.Size(200, 175)
        Me.gallcSoportes.Gallery.ShowItemText = True
        Me.gallcSoportes.Gallery.StretchItems = True
        Me.gallcSoportes.Location = New System.Drawing.Point(2, 20)
        Me.gallcSoportes.Name = "gallcSoportes"
        Me.gallcSoportes.Size = New System.Drawing.Size(932, 479)
        Me.gallcSoportes.TabIndex = 0
        Me.gallcSoportes.Text = "Soportes Grabados"
        '
        'GalleryControlClient1
        '
        Me.GalleryControlClient1.GalleryControl = Me.gallcSoportes
        Me.GalleryControlClient1.Location = New System.Drawing.Point(2, 2)
        Me.GalleryControlClient1.Size = New System.Drawing.Size(911, 475)
        '
        'xtpNS
        '
        Me.xtpNS.Controls.Add(Me.gcBotones)
        Me.xtpNS.Controls.Add(Me.gcControles)
        Me.xtpNS.Name = "xtpNS"
        Me.xtpNS.Size = New System.Drawing.Size(936, 501)
        Me.xtpNS.Text = "Administrar Soportes"
        '
        'gcBotones
        '
        Me.gcBotones.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcBotones.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcBotones.Appearance.ForeColor = System.Drawing.Color.White
        Me.gcBotones.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcBotones.Appearance.Options.UseBackColor = True
        Me.gcBotones.Appearance.Options.UseForeColor = True
        Me.gcBotones.Controls.Add(Me.sbImprimir)
        Me.gcBotones.Controls.Add(Me.sbSalir)
        Me.gcBotones.Controls.Add(Me.sbCancelar)
        Me.gcBotones.Controls.Add(Me.sbGuardar)
        Me.gcBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.gcBotones.Location = New System.Drawing.Point(0, 436)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(936, 65)
        Me.gcBotones.TabIndex = 1
        Me.gcBotones.Text = "Botones de Acción"
        '
        'sbImprimir
        '
        Me.sbImprimir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbImprimir.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.sbImprimir.Location = New System.Drawing.Point(242, 21)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(112, 37)
        Me.sbImprimir.TabIndex = 33
        Me.sbImprimir.Text = "Imprimir"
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
        Me.sbSalir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.AppearanceHovered.Options.UseBackColor = True
        Me.sbSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbSalir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbSalir.ImageOptions.Image = CType(resources.GetObject("sbSalir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbSalir.Location = New System.Drawing.Point(360, 21)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 32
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
        Me.sbCancelar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCancelar.AppearanceHovered.Options.UseBackColor = True
        Me.sbCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCancelar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCancelar.ImageOptions.Image = CType(resources.GetObject("sbCancelar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCancelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCancelar.Location = New System.Drawing.Point(124, 22)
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
        Me.sbGuardar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbGuardar.AppearanceHovered.Options.UseBackColor = True
        Me.sbGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbGuardar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbGuardar.ImageOptions.Image = CType(resources.GetObject("sbGuardar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbGuardar.Location = New System.Drawing.Point(6, 22)
        Me.sbGuardar.Name = "sbGuardar"
        Me.sbGuardar.Size = New System.Drawing.Size(112, 37)
        Me.sbGuardar.TabIndex = 1
        Me.sbGuardar.Text = "Guardar"
        '
        'gcControles
        '
        Me.gcControles.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcControles.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcControles.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcControles.Appearance.Options.UseBackColor = True
        Me.gcControles.Controls.Add(Me.LabelControl6)
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.tIdSoporte)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Controls.Add(Me.tIdCliente)
        Me.gcControles.Controls.Add(Me.sbQuitarFoto)
        Me.gcControles.Controls.Add(Me.sbFoto)
        Me.gcControles.Controls.Add(Me.peLogo)
        Me.gcControles.Controls.Add(Me.LabelControl48)
        Me.gcControles.Controls.Add(Me.LabelControl4)
        Me.gcControles.Controls.Add(Me.tNA)
        Me.gcControles.Controls.Add(Me.LabelControl10)
        Me.gcControles.Controls.Add(Me.tDescripcion)
        Me.gcControles.Controls.Add(Me.LabelControl5)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.teRazonSocial)
        Me.gcControles.Controls.Add(Me.tEmpresa)
        Me.gcControles.Controls.Add(Me.glueCSC)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(936, 501)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Controles de Ingreso de Información"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(210, 53)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(80, 13)
        Me.LabelControl6.TabIndex = 16
        Me.LabelControl6.Text = "Tipo de Soporte:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(718, 54)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(55, 13)
        Me.LabelControl3.TabIndex = 6
        Me.LabelControl3.Text = "Id Soporte:"
        '
        'tIdSoporte
        '
        Me.tIdSoporte.Enabled = False
        Me.tIdSoporte.Location = New System.Drawing.Point(779, 50)
        Me.tIdSoporte.Name = "tIdSoporte"
        Me.tIdSoporte.Size = New System.Drawing.Size(150, 20)
        Me.tIdSoporte.TabIndex = 7
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(5, 53)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(50, 13)
        Me.LabelControl1.TabIndex = 4
        Me.LabelControl1.Text = "Id Cliente:"
        '
        'tIdCliente
        '
        Me.tIdCliente.Enabled = False
        Me.tIdCliente.Location = New System.Drawing.Point(96, 49)
        Me.tIdCliente.Name = "tIdCliente"
        Me.tIdCliente.Size = New System.Drawing.Size(99, 20)
        Me.tIdCliente.TabIndex = 5
        '
        'sbQuitarFoto
        '
        Me.sbQuitarFoto.Location = New System.Drawing.Point(9, 218)
        Me.sbQuitarFoto.Name = "sbQuitarFoto"
        Me.sbQuitarFoto.Size = New System.Drawing.Size(75, 23)
        Me.sbQuitarFoto.TabIndex = 15
        Me.sbQuitarFoto.Text = "Quitar"
        '
        'sbFoto
        '
        Me.sbFoto.Location = New System.Drawing.Point(9, 195)
        Me.sbFoto.Name = "sbFoto"
        Me.sbFoto.Size = New System.Drawing.Size(75, 23)
        Me.sbFoto.TabIndex = 14
        Me.sbFoto.Text = "Cargar"
        '
        'peLogo
        '
        Me.peLogo.Location = New System.Drawing.Point(96, 127)
        Me.peLogo.Name = "peLogo"
        Me.peLogo.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch
        Me.peLogo.Size = New System.Drawing.Size(833, 303)
        Me.peLogo.TabIndex = 13
        '
        'LabelControl48
        '
        Me.LabelControl48.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl48.Appearance.Options.UseForeColor = True
        Me.LabelControl48.Location = New System.Drawing.Point(5, 142)
        Me.LabelControl48.Name = "LabelControl48"
        Me.LabelControl48.Size = New System.Drawing.Size(81, 13)
        Me.LabelControl48.TabIndex = 12
        Me.LabelControl48.Text = "Imagen Soporte:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(5, 103)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(80, 13)
        Me.LabelControl4.TabIndex = 10
        Me.LabelControl4.Text = "Nombre Archivo:"
        '
        'tNA
        '
        Me.tNA.Location = New System.Drawing.Point(96, 100)
        Me.tNA.Name = "tNA"
        Me.tNA.Size = New System.Drawing.Size(833, 20)
        Me.tNA.TabIndex = 11
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl10.Appearance.Options.UseForeColor = True
        Me.LabelControl10.Location = New System.Drawing.Point(5, 77)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl10.TabIndex = 8
        Me.LabelControl10.Text = "Descripción:"
        '
        'tDescripcion
        '
        Me.tDescripcion.Location = New System.Drawing.Point(96, 74)
        Me.tDescripcion.Name = "tDescripcion"
        Me.tDescripcion.Size = New System.Drawing.Size(833, 20)
        Me.tDescripcion.TabIndex = 9
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(226, 27)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(64, 13)
        Me.LabelControl5.TabIndex = 2
        Me.LabelControl5.Text = "Razón Social:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(5, 27)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl2.TabIndex = 0
        Me.LabelControl2.Text = "Id Empresa:"
        '
        'teRazonSocial
        '
        Me.teRazonSocial.Enabled = False
        Me.teRazonSocial.Location = New System.Drawing.Point(296, 24)
        Me.teRazonSocial.Name = "teRazonSocial"
        Me.teRazonSocial.Size = New System.Drawing.Size(633, 20)
        Me.teRazonSocial.TabIndex = 3
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(96, 23)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Size = New System.Drawing.Size(99, 20)
        Me.tEmpresa.TabIndex = 1
        '
        'glueCSC
        '
        Me.glueCSC.Location = New System.Drawing.Point(296, 49)
        Me.glueCSC.Name = "glueCSC"
        Me.glueCSC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCSC.Properties.NullText = ""
        Me.glueCSC.Properties.PopupView = Me.gluevCSC
        Me.glueCSC.Size = New System.Drawing.Size(379, 20)
        Me.glueCSC.TabIndex = 17
        '
        'gluevCSC
        '
        Me.gluevCSC.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCSC.Name = "gluevCSC"
        Me.gluevCSC.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCSC.OptionsView.ShowGroupPanel = False
        '
        'xffaClienteSoportes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(942, 529)
        Me.ControlBox = False
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Name = "xffaClienteSoportes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pantalla de Grabación de Soportes para Clientes"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.xtpGS.ResumeLayout(False)
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcConsulta.ResumeLayout(False)
        CType(Me.gallcSoportes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gallcSoportes.ResumeLayout(False)
        Me.xtpNS.ResumeLayout(False)
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.tIdSoporte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdCliente.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.peLogo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tNA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teRazonSocial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCSC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCSC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents xtpGS As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents xtpNS As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gcConsulta As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gallcSoportes As DevExpress.XtraBars.Ribbon.GalleryControl
    Friend WithEvents GalleryControlClient1 As DevExpress.XtraBars.Ribbon.GalleryControlClient
    Friend WithEvents gcBotones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbQuitarFoto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbFoto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents peLogo As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents LabelControl48 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tNA As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tDescripcion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teRazonSocial As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tIdSoporte As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tIdCliente As DevExpress.XtraEditors.TextEdit
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueCSC As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCSC As DevExpress.XtraGrid.Views.Grid.GridView
End Class
