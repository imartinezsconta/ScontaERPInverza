<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfConfigurarCC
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfConfigurarCC))
        Me.gcConsulta = New DevExpress.XtraEditors.GroupControl()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcBotones = New DevExpress.XtraEditors.GroupControl()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCrear = New DevExpress.XtraEditors.SimpleButton()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.RichTextBox1 = New System.Windows.Forms.RichTextBox()
        Me.tlCC = New DevExpress.XtraTreeList.TreeList()
        Me.gcNiveles = New DevExpress.XtraEditors.GroupControl()
        Me.seNivel6 = New DevExpress.XtraEditors.SpinEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.seNivel5 = New DevExpress.XtraEditors.SpinEdit()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.seNivel4 = New DevExpress.XtraEditors.SpinEdit()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.seNivel3 = New DevExpress.XtraEditors.SpinEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.seNivel2 = New DevExpress.XtraEditors.SpinEdit()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.seNivel1 = New DevExpress.XtraEditors.SpinEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.tRS = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.cbeSeparador = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcConsulta.SuspendLayout()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcBotones.SuspendLayout()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.tlCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcNiveles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcNiveles.SuspendLayout()
        CType(Me.seNivel6.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seNivel5.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seNivel4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seNivel3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seNivel2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seNivel1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbeSeparador.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gcConsulta
        '
        Me.gcConsulta.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcConsulta.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcConsulta.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcConsulta.Appearance.Options.UseBackColor = True
        Me.gcConsulta.Controls.Add(Me.gcRegistros)
        Me.gcConsulta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcConsulta.Location = New System.Drawing.Point(0, 273)
        Me.gcConsulta.Name = "gcConsulta"
        Me.gcConsulta.Size = New System.Drawing.Size(1116, 208)
        Me.gcConsulta.TabIndex = 14
        Me.gcConsulta.Text = "Consulta de Datos"
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Location = New System.Drawing.Point(2, 20)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.Size = New System.Drawing.Size(1112, 186)
        Me.gcRegistros.TabIndex = 0
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros})
        '
        'gvRegistros
        '
        Me.gvRegistros.GridControl = Me.gcRegistros
        Me.gvRegistros.Name = "gvRegistros"
        Me.gvRegistros.OptionsBehavior.Editable = False
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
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
        Me.gcBotones.Location = New System.Drawing.Point(0, 204)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(1116, 69)
        Me.gcBotones.TabIndex = 13
        Me.gcBotones.Text = "Botones de Acción"
        '
        'sbSalir
        '
        Me.sbSalir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbSalir.Appearance.Font = New System.Drawing.Font("Tw Cen MT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbSalir.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbSalir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.Appearance.Options.UseBackColor = True
        Me.sbSalir.Appearance.Options.UseFont = True
        Me.sbSalir.Appearance.Options.UseForeColor = True
        Me.sbSalir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbSalir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.AppearanceHovered.Options.UseBackColor = True
        Me.sbSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbSalir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbSalir.ImageOptions.Image = CType(resources.GetObject("sbSalir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbSalir.Location = New System.Drawing.Point(359, 20)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 4
        Me.sbSalir.Text = "Regresar"
        '
        'sbImprimir
        '
        Me.sbImprimir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbImprimir.Appearance.Font = New System.Drawing.Font("Tw Cen MT", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbImprimir.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbImprimir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.Appearance.Options.UseBackColor = True
        Me.sbImprimir.Appearance.Options.UseFont = True
        Me.sbImprimir.Appearance.Options.UseForeColor = True
        Me.sbImprimir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbImprimir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.AppearanceHovered.Options.UseBackColor = True
        Me.sbImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbImprimir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbImprimir.ImageOptions.Image = CType(resources.GetObject("sbImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbImprimir.Location = New System.Drawing.Point(477, 20)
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
        Me.sbCancelar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbCancelar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCancelar.Appearance.Options.UseBackColor = True
        Me.sbCancelar.Appearance.Options.UseFont = True
        Me.sbCancelar.Appearance.Options.UseForeColor = True
        Me.sbCancelar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCancelar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCancelar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCancelar.AppearanceHovered.Options.UseBackColor = True
        Me.sbCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCancelar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCancelar.ImageOptions.Image = CType(resources.GetObject("sbCancelar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCancelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCancelar.Location = New System.Drawing.Point(241, 20)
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
        Me.sbGuardar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbGuardar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbGuardar.Appearance.Options.UseBackColor = True
        Me.sbGuardar.Appearance.Options.UseFont = True
        Me.sbGuardar.Appearance.Options.UseForeColor = True
        Me.sbGuardar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbGuardar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbGuardar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbGuardar.AppearanceHovered.Options.UseBackColor = True
        Me.sbGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbGuardar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbGuardar.ImageOptions.Image = CType(resources.GetObject("sbGuardar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbGuardar.Location = New System.Drawing.Point(123, 20)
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
        Me.sbCrear.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbCrear.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCrear.Appearance.Options.UseBackColor = True
        Me.sbCrear.Appearance.Options.UseFont = True
        Me.sbCrear.Appearance.Options.UseForeColor = True
        Me.sbCrear.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCrear.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCrear.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCrear.AppearanceHovered.Options.UseBackColor = True
        Me.sbCrear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCrear.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbCrear.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.addnewdatasource_32x326
        Me.sbCrear.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCrear.Location = New System.Drawing.Point(12, 20)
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
        Me.gcControles.Controls.Add(Me.RichTextBox1)
        Me.gcControles.Controls.Add(Me.tlCC)
        Me.gcControles.Controls.Add(Me.gcNiveles)
        Me.gcControles.Controls.Add(Me.tRS)
        Me.gcControles.Controls.Add(Me.LabelControl5)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.tEmpresa)
        Me.gcControles.Controls.Add(Me.cbeSeparador)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(1116, 204)
        Me.gcControles.TabIndex = 12
        Me.gcControles.Text = "Controles de Ingreso de Información"
        '
        'RichTextBox1
        '
        Me.RichTextBox1.AutoWordSelection = True
        Me.RichTextBox1.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.RichTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.RichTextBox1.Font = New System.Drawing.Font("Franklin Gothic Book", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RichTextBox1.ForeColor = System.Drawing.SystemColors.Menu
        Me.RichTextBox1.Location = New System.Drawing.Point(778, 22)
        Me.RichTextBox1.Margin = New System.Windows.Forms.Padding(10)
        Me.RichTextBox1.Name = "RichTextBox1"
        Me.RichTextBox1.ReadOnly = True
        Me.RichTextBox1.Size = New System.Drawing.Size(334, 173)
        Me.RichTextBox1.TabIndex = 51
        Me.RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        '
        'tlCC
        '
        Me.tlCC.Location = New System.Drawing.Point(380, 47)
        Me.tlCC.Name = "tlCC"
        Me.tlCC.Size = New System.Drawing.Size(392, 148)
        Me.tlCC.TabIndex = 50
        '
        'gcNiveles
        '
        Me.gcNiveles.Controls.Add(Me.seNivel6)
        Me.gcNiveles.Controls.Add(Me.LabelControl6)
        Me.gcNiveles.Controls.Add(Me.seNivel5)
        Me.gcNiveles.Controls.Add(Me.LabelControl7)
        Me.gcNiveles.Controls.Add(Me.seNivel4)
        Me.gcNiveles.Controls.Add(Me.LabelControl8)
        Me.gcNiveles.Controls.Add(Me.seNivel3)
        Me.gcNiveles.Controls.Add(Me.LabelControl4)
        Me.gcNiveles.Controls.Add(Me.seNivel2)
        Me.gcNiveles.Controls.Add(Me.LabelControl3)
        Me.gcNiveles.Controls.Add(Me.seNivel1)
        Me.gcNiveles.Controls.Add(Me.LabelControl1)
        Me.gcNiveles.Location = New System.Drawing.Point(5, 76)
        Me.gcNiveles.Name = "gcNiveles"
        Me.gcNiveles.Size = New System.Drawing.Size(369, 119)
        Me.gcNiveles.TabIndex = 49
        Me.gcNiveles.Text = "Por favor elija con cuidado la longitud de los Niveles del Catálogo"
        '
        'seNivel6
        '
        Me.seNivel6.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.seNivel6.Location = New System.Drawing.Point(265, 78)
        Me.seNivel6.Name = "seNivel6"
        Me.seNivel6.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.seNivel6.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.[Default]
        Me.seNivel6.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        Me.seNivel6.Properties.MaxValue = New Decimal(New Integer() {9, 0, 0, 0})
        Me.seNivel6.Size = New System.Drawing.Size(68, 20)
        Me.seNivel6.TabIndex = 14
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(201, 81)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(43, 13)
        Me.LabelControl6.TabIndex = 13
        Me.LabelControl6.Text = "Nivel-06:"
        '
        'seNivel5
        '
        Me.seNivel5.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.seNivel5.Location = New System.Drawing.Point(265, 52)
        Me.seNivel5.Name = "seNivel5"
        Me.seNivel5.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.seNivel5.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.[Default]
        Me.seNivel5.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        Me.seNivel5.Properties.MaxValue = New Decimal(New Integer() {9, 0, 0, 0})
        Me.seNivel5.Size = New System.Drawing.Size(68, 20)
        Me.seNivel5.TabIndex = 12
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl7.Appearance.Options.UseForeColor = True
        Me.LabelControl7.Location = New System.Drawing.Point(201, 55)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(43, 13)
        Me.LabelControl7.TabIndex = 11
        Me.LabelControl7.Text = "Nivel-05:"
        '
        'seNivel4
        '
        Me.seNivel4.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.seNivel4.Location = New System.Drawing.Point(265, 26)
        Me.seNivel4.Name = "seNivel4"
        Me.seNivel4.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.seNivel4.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.[Default]
        Me.seNivel4.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        Me.seNivel4.Properties.MaxValue = New Decimal(New Integer() {9, 0, 0, 0})
        Me.seNivel4.Size = New System.Drawing.Size(68, 20)
        Me.seNivel4.TabIndex = 10
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl8.Appearance.Options.UseForeColor = True
        Me.LabelControl8.Location = New System.Drawing.Point(201, 29)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(43, 13)
        Me.LabelControl8.TabIndex = 9
        Me.LabelControl8.Text = "Nivel-04:"
        '
        'seNivel3
        '
        Me.seNivel3.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.seNivel3.Location = New System.Drawing.Point(78, 78)
        Me.seNivel3.Name = "seNivel3"
        Me.seNivel3.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.seNivel3.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.[Default]
        Me.seNivel3.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        Me.seNivel3.Properties.MaxValue = New Decimal(New Integer() {9, 0, 0, 0})
        Me.seNivel3.Size = New System.Drawing.Size(68, 20)
        Me.seNivel3.TabIndex = 8
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(14, 81)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(43, 13)
        Me.LabelControl4.TabIndex = 7
        Me.LabelControl4.Text = "Nivel-03:"
        '
        'seNivel2
        '
        Me.seNivel2.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.seNivel2.Location = New System.Drawing.Point(78, 52)
        Me.seNivel2.Name = "seNivel2"
        Me.seNivel2.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.seNivel2.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.[Default]
        Me.seNivel2.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        Me.seNivel2.Properties.MaxValue = New Decimal(New Integer() {9, 0, 0, 0})
        Me.seNivel2.Size = New System.Drawing.Size(68, 20)
        Me.seNivel2.TabIndex = 6
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(14, 55)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(43, 13)
        Me.LabelControl3.TabIndex = 5
        Me.LabelControl3.Text = "Nivel-02:"
        '
        'seNivel1
        '
        Me.seNivel1.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.seNivel1.Location = New System.Drawing.Point(78, 26)
        Me.seNivel1.Name = "seNivel1"
        Me.seNivel1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.seNivel1.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.[Default]
        Me.seNivel1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        Me.seNivel1.Properties.MaxValue = New Decimal(New Integer() {9, 0, 0, 0})
        Me.seNivel1.Size = New System.Drawing.Size(68, 20)
        Me.seNivel1.TabIndex = 4
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(14, 29)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(43, 13)
        Me.LabelControl1.TabIndex = 3
        Me.LabelControl1.Text = "Nivel-01:"
        '
        'tRS
        '
        Me.tRS.Enabled = False
        Me.tRS.Location = New System.Drawing.Point(157, 24)
        Me.tRS.Name = "tRS"
        Me.tRS.Properties.DisplayFormat.FormatString = "d"
        Me.tRS.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.EditFormat.FormatString = "d"
        Me.tRS.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.tRS.Properties.Mask.EditMask = "d"
        Me.tRS.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime
        Me.tRS.Size = New System.Drawing.Size(615, 20)
        Me.tRS.TabIndex = 48
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(5, 53)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(54, 13)
        Me.LabelControl5.TabIndex = 7
        Me.LabelControl5.Text = "Separador:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(5, 27)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl2.TabIndex = 1
        Me.LabelControl2.Text = "Id Empresa:"
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(83, 24)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Size = New System.Drawing.Size(68, 20)
        Me.tEmpresa.TabIndex = 2
        '
        'cbeSeparador
        '
        Me.cbeSeparador.Location = New System.Drawing.Point(83, 50)
        Me.cbeSeparador.Name = "cbeSeparador"
        Me.cbeSeparador.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cbeSeparador.Properties.Items.AddRange(New Object() {"#", "-", ".", "_"})
        Me.cbeSeparador.Size = New System.Drawing.Size(68, 20)
        Me.cbeSeparador.TabIndex = 8
        '
        'xfConfigurarCC
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1116, 481)
        Me.ControlBox = False
        Me.Controls.Add(Me.gcConsulta)
        Me.Controls.Add(Me.gcBotones)
        Me.Controls.Add(Me.gcControles)
        Me.Name = "xfConfigurarCC"
        Me.Text = "Ventana de Configuración del Catálogo Contable de la Empresa"
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcConsulta.ResumeLayout(False)
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.tlCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcNiveles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcNiveles.ResumeLayout(False)
        Me.gcNiveles.PerformLayout()
        CType(Me.seNivel6.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seNivel5.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seNivel4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seNivel3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seNivel2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seNivel1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbeSeparador.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gcConsulta As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcBotones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCrear As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents tRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents cbeSeparador As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents tlCC As DevExpress.XtraTreeList.TreeList
    Friend WithEvents gcNiveles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents seNivel6 As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents seNivel5 As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents seNivel4 As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents seNivel3 As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents seNivel2 As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents seNivel1 As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents RichTextBox1 As RichTextBox
End Class
