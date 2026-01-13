<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class xfColaboradorAcademicos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfColaboradorAcademicos))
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
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.tInstructor = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.tInstitucion = New DevExpress.XtraEditors.TextEdit()
        Me.meC = New DevExpress.XtraEditors.MemoEdit()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl()
        Me.tTitulo = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.deFN = New DevExpress.XtraEditors.DateEdit()
        Me.tC = New DevExpress.XtraEditors.TextEdit()
        Me.glueEmpleado = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevEmpleado = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.tIdCapac = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcConsulta.SuspendLayout()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcBotones.SuspendLayout()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tInstructor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tInstitucion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.meC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tTitulo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFN.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueEmpleado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevEmpleado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdCapac.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.gcConsulta.Location = New System.Drawing.Point(0, 307)
        Me.gcConsulta.Name = "gcConsulta"
        Me.gcConsulta.Size = New System.Drawing.Size(904, 260)
        Me.gcConsulta.TabIndex = 7
        Me.gcConsulta.Text = "Consulta de Datos"
        '
        'gcDatos
        '
        Me.gcDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatos.Location = New System.Drawing.Point(2, 20)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.Size = New System.Drawing.Size(900, 238)
        Me.gcDatos.TabIndex = 21
        Me.gcDatos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatos})
        '
        'gvDatos
        '
        Me.gvDatos.GridControl = Me.gcDatos
        Me.gvDatos.Name = "gvDatos"
        Me.gvDatos.OptionsBehavior.Editable = False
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
        Me.gcBotones.Location = New System.Drawing.Point(0, 242)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(904, 65)
        Me.gcBotones.TabIndex = 6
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
        Me.sbSalir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.AppearanceHovered.Options.UseBackColor = True
        Me.sbSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbSalir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbSalir.ImageOptions.Image = CType(resources.GetObject("sbSalir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbSalir.Location = New System.Drawing.Point(588, 22)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 4
        Me.sbSalir.Text = "Salir"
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
        Me.sbImprimir.Location = New System.Drawing.Point(470, 22)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(112, 37)
        Me.sbImprimir.TabIndex = 3
        Me.sbImprimir.Text = "Imprimir"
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
        Me.sbCancelar.Location = New System.Drawing.Point(352, 22)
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
        Me.sbGuardar.Location = New System.Drawing.Point(234, 22)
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
        Me.sbCrear.Location = New System.Drawing.Point(123, 22)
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
        Me.gcControles.Controls.Add(Me.tRS)
        Me.gcControles.Controls.Add(Me.LabelControl11)
        Me.gcControles.Controls.Add(Me.tEmpresa)
        Me.gcControles.Controls.Add(Me.LabelControl4)
        Me.gcControles.Controls.Add(Me.tInstructor)
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.tInstitucion)
        Me.gcControles.Controls.Add(Me.meC)
        Me.gcControles.Controls.Add(Me.LabelControl8)
        Me.gcControles.Controls.Add(Me.LabelControl10)
        Me.gcControles.Controls.Add(Me.tTitulo)
        Me.gcControles.Controls.Add(Me.LabelControl7)
        Me.gcControles.Controls.Add(Me.LabelControl5)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.deFN)
        Me.gcControles.Controls.Add(Me.tC)
        Me.gcControles.Controls.Add(Me.glueEmpleado)
        Me.gcControles.Controls.Add(Me.tIdCapac)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(904, 242)
        Me.gcControles.TabIndex = 5
        Me.gcControles.Text = "Controles de Ingreso de Información"
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(222, 30)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.Mask.EditMask = "(\d|J)\d\d\d\d\d\d\d\d\d\d\d\d\d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tRS.Size = New System.Drawing.Size(624, 20)
        Me.tRS.TabIndex = 32
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl11.Appearance.Options.UseForeColor = True
        Me.LabelControl11.Location = New System.Drawing.Point(30, 33)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl11.TabIndex = 30
        Me.LabelControl11.Text = "Id Empresa:"
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(148, 30)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Size = New System.Drawing.Size(68, 20)
        Me.tEmpresa.TabIndex = 31
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(30, 155)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(52, 13)
        Me.LabelControl4.TabIndex = 28
        Me.LabelControl4.Text = "Instructor:"
        '
        'tInstructor
        '
        Me.tInstructor.Location = New System.Drawing.Point(148, 152)
        Me.tInstructor.Name = "tInstructor"
        Me.tInstructor.Size = New System.Drawing.Size(698, 20)
        Me.tInstructor.TabIndex = 29
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(30, 131)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(54, 13)
        Me.LabelControl3.TabIndex = 26
        Me.LabelControl3.Text = "Institución:"
        '
        'tInstitucion
        '
        Me.tInstitucion.Location = New System.Drawing.Point(148, 128)
        Me.tInstitucion.Name = "tInstitucion"
        Me.tInstitucion.Size = New System.Drawing.Size(698, 20)
        Me.tInstitucion.TabIndex = 27
        '
        'meC
        '
        Me.meC.Location = New System.Drawing.Point(148, 176)
        Me.meC.Name = "meC"
        Me.meC.Properties.MaxLength = 250
        Me.meC.Size = New System.Drawing.Size(698, 57)
        Me.meC.TabIndex = 25
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl8.Appearance.Options.UseForeColor = True
        Me.LabelControl8.Location = New System.Drawing.Point(30, 179)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(64, 13)
        Me.LabelControl8.TabIndex = 24
        Me.LabelControl8.Text = "Comentarios:"
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl10.Appearance.Options.UseForeColor = True
        Me.LabelControl10.Location = New System.Drawing.Point(251, 106)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(94, 13)
        Me.LabelControl10.TabIndex = 20
        Me.LabelControl10.Text = "Título o Certificado:"
        '
        'tTitulo
        '
        Me.tTitulo.Location = New System.Drawing.Point(351, 103)
        Me.tTitulo.Name = "tTitulo"
        Me.tTitulo.Size = New System.Drawing.Size(495, 20)
        Me.tTitulo.TabIndex = 21
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl7.Appearance.Options.UseForeColor = True
        Me.LabelControl7.Location = New System.Drawing.Point(30, 107)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(33, 13)
        Me.LabelControl7.TabIndex = 14
        Me.LabelControl7.Text = "Fecha:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(30, 83)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl5.TabIndex = 10
        Me.LabelControl5.Text = "Descripción:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(694, 59)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(78, 13)
        Me.LabelControl2.TabIndex = 2
        Me.LabelControl2.Text = "Id Capacitación:"
        '
        'deFN
        '
        Me.deFN.EditValue = Nothing
        Me.deFN.Location = New System.Drawing.Point(148, 104)
        Me.deFN.Name = "deFN"
        Me.deFN.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFN.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFN.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFN.Size = New System.Drawing.Size(95, 20)
        Me.deFN.TabIndex = 15
        '
        'tC
        '
        Me.tC.Location = New System.Drawing.Point(148, 80)
        Me.tC.Name = "tC"
        Me.tC.Size = New System.Drawing.Size(698, 20)
        Me.tC.TabIndex = 11
        '
        'glueEmpleado
        '
        Me.glueEmpleado.Location = New System.Drawing.Point(148, 56)
        Me.glueEmpleado.Name = "glueEmpleado"
        Me.glueEmpleado.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueEmpleado.Properties.PopupView = Me.gluevEmpleado
        Me.glueEmpleado.Size = New System.Drawing.Size(529, 20)
        Me.glueEmpleado.TabIndex = 1
        '
        'gluevEmpleado
        '
        Me.gluevEmpleado.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevEmpleado.Name = "gluevEmpleado"
        Me.gluevEmpleado.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevEmpleado.OptionsView.ShowGroupPanel = False
        '
        'tIdCapac
        '
        Me.tIdCapac.Enabled = False
        Me.tIdCapac.Location = New System.Drawing.Point(778, 56)
        Me.tIdCapac.Name = "tIdCapac"
        Me.tIdCapac.Size = New System.Drawing.Size(68, 20)
        Me.tIdCapac.TabIndex = 3
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(30, 59)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(96, 13)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Elija el Colaborador:"
        '
        'xfColaboradorAcademicos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(904, 567)
        Me.ControlBox = False
        Me.Controls.Add(Me.gcConsulta)
        Me.Controls.Add(Me.gcBotones)
        Me.Controls.Add(Me.gcControles)
        Me.Name = "xfColaboradorAcademicos"
        Me.Text = "Catálogo de Conocimientos Academicos Adquiridos"
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcConsulta.ResumeLayout(False)
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tInstructor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tInstitucion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.meC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tTitulo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFN.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueEmpleado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevEmpleado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdCapac.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents meC As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tTitulo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFN As DevExpress.XtraEditors.DateEdit
    Friend WithEvents tC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents glueEmpleado As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevEmpleado As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents tIdCapac As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tInstructor As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tInstitucion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
End Class
