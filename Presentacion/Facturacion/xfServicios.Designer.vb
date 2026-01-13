<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfServicios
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfServicios))
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.lblFiltro = New DevExpress.XtraEditors.LabelControl()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage()
        Me.gcBotones = New DevExpress.XtraEditors.GroupControl()
        Me.sbTrasladar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbEliminar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCrear = New DevExpress.XtraEditors.SimpleButton()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.rgOpc = New DevExpress.XtraEditors.RadioGroup()
        Me.ceActivo = New DevExpress.XtraEditors.CheckEdit()
        Me.LabelControl18 = New DevExpress.XtraEditors.LabelControl()
        Me.gcControlesAdicionales = New DevExpress.XtraEditors.GroupControl()
        Me.tUM = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl23 = New DevExpress.XtraEditors.LabelControl()
        Me.ceTipoCuenta = New DevExpress.XtraEditors.CheckEdit()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.ceTransaccional = New DevExpress.XtraEditors.CheckEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.sbQuitarFoto = New DevExpress.XtraEditors.SimpleButton()
        Me.sbFoto = New DevExpress.XtraEditors.SimpleButton()
        Me.peFoto = New DevExpress.XtraEditors.PictureEdit()
        Me.LabelControl16 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl()
        Me.tAplicaciones = New DevExpress.XtraEditors.MemoEdit()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.tDescripcion = New DevExpress.XtraEditors.TextEdit()
        Me.tIdEP = New DevExpress.XtraEditors.TextEdit()
        Me.glueCuentaPadre = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCuentaPadre = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcBotones.SuspendLayout()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.rgOpc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ceActivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcControlesAdicionales, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControlesAdicionales.SuspendLayout()
        CType(Me.tUM.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ceTipoCuenta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ceTransaccional.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.peFoto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tAplicaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdEP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCuentaPadre.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCuentaPadre, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraTabControl1.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(866, 487)
        Me.XtraTabControl1.TabIndex = 0
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.GroupControl2)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1076, 459)
        Me.XtraTabPage1.Text = "Consulta"
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.SimpleButton1)
        Me.GroupControl2.Controls.Add(Me.lblFiltro)
        Me.GroupControl2.Controls.Add(Me.gcDatos)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1076, 459)
        Me.GroupControl2.TabIndex = 8
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.SimpleButton1.Appearance.Options.UseFont = True
        Me.SimpleButton1.Location = New System.Drawing.Point(504, 27)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(88, 29)
        Me.SimpleButton1.TabIndex = 3
        Me.SimpleButton1.Text = "Imprimir"
        '
        'lblFiltro
        '
        Me.lblFiltro.Location = New System.Drawing.Point(498, 35)
        Me.lblFiltro.Name = "lblFiltro"
        Me.lblFiltro.Size = New System.Drawing.Size(0, 13)
        Me.lblFiltro.TabIndex = 2
        '
        'gcDatos
        '
        Me.gcDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatos.Location = New System.Drawing.Point(2, 20)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.Size = New System.Drawing.Size(1072, 437)
        Me.gcDatos.TabIndex = 1
        Me.gcDatos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDatos})
        '
        'gvDatos
        '
        Me.gvDatos.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvDatos.Appearance.Row.Options.UseFont = True
        Me.gvDatos.DetailHeight = 200
        Me.gvDatos.GridControl = Me.gcDatos
        Me.gvDatos.Name = "gvDatos"
        Me.gvDatos.OptionsBehavior.Editable = False
        Me.gvDatos.OptionsFind.AlwaysVisible = True
        Me.gvDatos.OptionsPrint.PrintFilterInfo = True
        Me.gvDatos.OptionsPrint.PrintPreview = True
        Me.gvDatos.OptionsSelection.MultiSelect = True
        Me.gvDatos.OptionsView.ShowGroupPanel = False
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.gcBotones)
        Me.XtraTabPage2.Controls.Add(Me.gcControles)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(860, 459)
        Me.XtraTabPage2.Text = "Datos"
        '
        'gcBotones
        '
        Me.gcBotones.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gcBotones.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcBotones.Appearance.ForeColor = System.Drawing.Color.White
        Me.gcBotones.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcBotones.Appearance.Options.UseBackColor = True
        Me.gcBotones.Appearance.Options.UseForeColor = True
        Me.gcBotones.Controls.Add(Me.sbTrasladar)
        Me.gcBotones.Controls.Add(Me.sbEliminar)
        Me.gcBotones.Controls.Add(Me.sbSalir)
        Me.gcBotones.Controls.Add(Me.sbImprimir)
        Me.gcBotones.Controls.Add(Me.sbCancelar)
        Me.gcBotones.Controls.Add(Me.sbGuardar)
        Me.gcBotones.Controls.Add(Me.sbCrear)
        Me.gcBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcBotones.Location = New System.Drawing.Point(0, 388)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(860, 65)
        Me.gcBotones.TabIndex = 1
        Me.gcBotones.Text = "Botones de Acción"
        '
        'sbTrasladar
        '
        Me.sbTrasladar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbTrasladar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbTrasladar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbTrasladar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbTrasladar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbTrasladar.Appearance.Options.UseBackColor = True
        Me.sbTrasladar.Appearance.Options.UseFont = True
        Me.sbTrasladar.Appearance.Options.UseForeColor = True
        Me.sbTrasladar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbTrasladar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbTrasladar.AppearanceHovered.Options.UseBackColor = True
        Me.sbTrasladar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbTrasladar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbTrasladar.ImageOptions.Image = CType(resources.GetObject("sbTrasladar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbTrasladar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbTrasladar.Location = New System.Drawing.Point(136, 23)
        Me.sbTrasladar.Name = "sbTrasladar"
        Me.sbTrasladar.Size = New System.Drawing.Size(112, 37)
        Me.sbTrasladar.TabIndex = 1
        Me.sbTrasladar.Text = "Trasladar"
        '
        'sbEliminar
        '
        Me.sbEliminar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbEliminar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbEliminar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbEliminar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbEliminar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbEliminar.Appearance.Options.UseBackColor = True
        Me.sbEliminar.Appearance.Options.UseFont = True
        Me.sbEliminar.Appearance.Options.UseForeColor = True
        Me.sbEliminar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbEliminar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbEliminar.AppearanceHovered.Options.UseBackColor = True
        Me.sbEliminar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbEliminar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbEliminar.ImageOptions.Image = CType(resources.GetObject("sbEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbEliminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbEliminar.Location = New System.Drawing.Point(372, 23)
        Me.sbEliminar.Name = "sbEliminar"
        Me.sbEliminar.Size = New System.Drawing.Size(108, 37)
        Me.sbEliminar.TabIndex = 3
        Me.sbEliminar.Text = "Eliminar"
        '
        'sbSalir
        '
        Me.sbSalir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbSalir.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbSalir.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbSalir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.Appearance.Options.UseBackColor = True
        Me.sbSalir.Appearance.Options.UseFont = True
        Me.sbSalir.Appearance.Options.UseForeColor = True
        Me.sbSalir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbSalir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.AppearanceHovered.Options.UseBackColor = True
        Me.sbSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbSalir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbSalir.ImageOptions.Image = CType(resources.GetObject("sbSalir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbSalir.Location = New System.Drawing.Point(709, 23)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 6
        Me.sbSalir.Text = "Salir"
        '
        'sbImprimir
        '
        Me.sbImprimir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbImprimir.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbImprimir.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbImprimir.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.Appearance.Options.UseBackColor = True
        Me.sbImprimir.Appearance.Options.UseFont = True
        Me.sbImprimir.Appearance.Options.UseForeColor = True
        Me.sbImprimir.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbImprimir.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbImprimir.AppearanceHovered.Options.UseBackColor = True
        Me.sbImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbImprimir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbImprimir.ImageOptions.Image = CType(resources.GetObject("sbImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbImprimir.Location = New System.Drawing.Point(604, 23)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(99, 37)
        Me.sbImprimir.TabIndex = 5
        Me.sbImprimir.Text = "Imprimir"
        '
        'sbCancelar
        '
        Me.sbCancelar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCancelar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCancelar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbCancelar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbCancelar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCancelar.Appearance.Options.UseBackColor = True
        Me.sbCancelar.Appearance.Options.UseFont = True
        Me.sbCancelar.Appearance.Options.UseForeColor = True
        Me.sbCancelar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCancelar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCancelar.AppearanceHovered.Options.UseBackColor = True
        Me.sbCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCancelar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbCancelar.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.reset2_32x321
        Me.sbCancelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCancelar.Location = New System.Drawing.Point(486, 23)
        Me.sbCancelar.Name = "sbCancelar"
        Me.sbCancelar.Size = New System.Drawing.Size(112, 37)
        Me.sbCancelar.TabIndex = 4
        Me.sbCancelar.Text = "Cancelar"
        '
        'sbGuardar
        '
        Me.sbGuardar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbGuardar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbGuardar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbGuardar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbGuardar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbGuardar.Appearance.Options.UseBackColor = True
        Me.sbGuardar.Appearance.Options.UseFont = True
        Me.sbGuardar.Appearance.Options.UseForeColor = True
        Me.sbGuardar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbGuardar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbGuardar.AppearanceHovered.Options.UseBackColor = True
        Me.sbGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbGuardar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbGuardar.ImageOptions.Image = CType(resources.GetObject("sbGuardar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbGuardar.Location = New System.Drawing.Point(254, 23)
        Me.sbGuardar.Name = "sbGuardar"
        Me.sbGuardar.Size = New System.Drawing.Size(112, 37)
        Me.sbGuardar.TabIndex = 2
        Me.sbGuardar.Text = "Guardar"
        '
        'sbCrear
        '
        Me.sbCrear.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCrear.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCrear.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbCrear.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbCrear.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCrear.Appearance.Options.UseBackColor = True
        Me.sbCrear.Appearance.Options.UseFont = True
        Me.sbCrear.Appearance.Options.UseForeColor = True
        Me.sbCrear.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCrear.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCrear.AppearanceHovered.Options.UseBackColor = True
        Me.sbCrear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCrear.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbCrear.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.addnewdatasource_32x324
        Me.sbCrear.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCrear.Location = New System.Drawing.Point(36, 23)
        Me.sbCrear.Name = "sbCrear"
        Me.sbCrear.Size = New System.Drawing.Size(94, 37)
        Me.sbCrear.TabIndex = 0
        Me.sbCrear.Text = "Crear"
        '
        'gcControles
        '
        Me.gcControles.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcControles.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcControles.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcControles.Appearance.Options.UseBackColor = True
        Me.gcControles.Controls.Add(Me.rgOpc)
        Me.gcControles.Controls.Add(Me.ceActivo)
        Me.gcControles.Controls.Add(Me.LabelControl18)
        Me.gcControles.Controls.Add(Me.gcControlesAdicionales)
        Me.gcControles.Controls.Add(Me.LabelControl7)
        Me.gcControles.Controls.Add(Me.LabelControl5)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.tDescripcion)
        Me.gcControles.Controls.Add(Me.tIdEP)
        Me.gcControles.Controls.Add(Me.glueCuentaPadre)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(860, 388)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Controles de Ingreso de Información"
        '
        'rgOpc
        '
        Me.rgOpc.Location = New System.Drawing.Point(306, 24)
        Me.rgOpc.Name = "rgOpc"
        Me.rgOpc.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.rgOpc.Properties.Appearance.Options.UseFont = True
        Me.rgOpc.Properties.Columns = 3
        Me.rgOpc.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(False, "Categoría"), New DevExpress.XtraEditors.Controls.RadioGroupItem(False, "Sub Categoría"), New DevExpress.XtraEditors.Controls.RadioGroupItem(False, "Servicio")})
        Me.rgOpc.Size = New System.Drawing.Size(424, 24)
        Me.rgOpc.TabIndex = 2
        '
        'ceActivo
        '
        Me.ceActivo.Enabled = False
        Me.ceActivo.Location = New System.Drawing.Point(99, 105)
        Me.ceActivo.Name = "ceActivo"
        Me.ceActivo.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ceActivo.Properties.Appearance.Options.UseFont = True
        Me.ceActivo.Properties.Caption = "Check : Habilitado\ Vacio: Deshabilitado"
        Me.ceActivo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ceActivo.Size = New System.Drawing.Size(218, 19)
        Me.ceActivo.TabIndex = 10
        '
        'LabelControl18
        '
        Me.LabelControl18.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl18.Appearance.Options.UseFont = True
        Me.LabelControl18.Location = New System.Drawing.Point(5, 108)
        Me.LabelControl18.Name = "LabelControl18"
        Me.LabelControl18.Size = New System.Drawing.Size(50, 13)
        Me.LabelControl18.TabIndex = 9
        Me.LabelControl18.Text = "Habilitado:"
        '
        'gcControlesAdicionales
        '
        Me.gcControlesAdicionales.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcControlesAdicionales.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcControlesAdicionales.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcControlesAdicionales.Appearance.Options.UseBackColor = True
        Me.gcControlesAdicionales.Controls.Add(Me.tUM)
        Me.gcControlesAdicionales.Controls.Add(Me.LabelControl23)
        Me.gcControlesAdicionales.Controls.Add(Me.ceTipoCuenta)
        Me.gcControlesAdicionales.Controls.Add(Me.LabelControl8)
        Me.gcControlesAdicionales.Controls.Add(Me.ceTransaccional)
        Me.gcControlesAdicionales.Controls.Add(Me.LabelControl4)
        Me.gcControlesAdicionales.Controls.Add(Me.sbQuitarFoto)
        Me.gcControlesAdicionales.Controls.Add(Me.sbFoto)
        Me.gcControlesAdicionales.Controls.Add(Me.peFoto)
        Me.gcControlesAdicionales.Controls.Add(Me.LabelControl16)
        Me.gcControlesAdicionales.Controls.Add(Me.LabelControl14)
        Me.gcControlesAdicionales.Controls.Add(Me.tAplicaciones)
        Me.gcControlesAdicionales.Location = New System.Drawing.Point(11, 139)
        Me.gcControlesAdicionales.Name = "gcControlesAdicionales"
        Me.gcControlesAdicionales.Size = New System.Drawing.Size(823, 220)
        Me.gcControlesAdicionales.TabIndex = 11
        Me.gcControlesAdicionales.Text = "Controles de Ingreso de Información"
        '
        'tUM
        '
        Me.tUM.Location = New System.Drawing.Point(88, 27)
        Me.tUM.Name = "tUM"
        Me.tUM.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tUM.Properties.Appearance.Options.UseFont = True
        Me.tUM.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tUM.Size = New System.Drawing.Size(524, 20)
        Me.tUM.TabIndex = 15
        '
        'LabelControl23
        '
        Me.LabelControl23.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl23.Appearance.Options.UseFont = True
        Me.LabelControl23.Location = New System.Drawing.Point(7, 30)
        Me.LabelControl23.Name = "LabelControl23"
        Me.LabelControl23.Size = New System.Drawing.Size(75, 13)
        Me.LabelControl23.TabIndex = 14
        Me.LabelControl23.Text = "Unidad Medida:"
        '
        'ceTipoCuenta
        '
        Me.ceTipoCuenta.Location = New System.Drawing.Point(463, 166)
        Me.ceTipoCuenta.Name = "ceTipoCuenta"
        Me.ceTipoCuenta.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ceTipoCuenta.Properties.Appearance.Options.UseFont = True
        Me.ceTipoCuenta.Properties.Caption = "Check=Hija, Vacía=Padre"
        Me.ceTipoCuenta.Size = New System.Drawing.Size(148, 19)
        Me.ceTipoCuenta.TabIndex = 25
        Me.ceTipoCuenta.Visible = False
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Appearance.Options.UseForeColor = True
        Me.LabelControl8.Location = New System.Drawing.Point(381, 169)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(76, 13)
        Me.LabelControl8.TabIndex = 24
        Me.LabelControl8.Text = "Tipo de Cuenta:"
        Me.LabelControl8.Visible = False
        '
        'ceTransaccional
        '
        Me.ceTransaccional.Location = New System.Drawing.Point(88, 166)
        Me.ceTransaccional.Name = "ceTransaccional"
        Me.ceTransaccional.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ceTransaccional.Properties.Appearance.Options.UseFont = True
        Me.ceTransaccional.Properties.Caption = "Check=Si, Vacía=No"
        Me.ceTransaccional.Size = New System.Drawing.Size(153, 19)
        Me.ceTransaccional.TabIndex = 17
        Me.ceTransaccional.Visible = False
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(7, 169)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(70, 13)
        Me.LabelControl4.TabIndex = 16
        Me.LabelControl4.Text = "Transaccional:"
        Me.LabelControl4.Visible = False
        '
        'sbQuitarFoto
        '
        Me.sbQuitarFoto.Location = New System.Drawing.Point(734, 188)
        Me.sbQuitarFoto.Name = "sbQuitarFoto"
        Me.sbQuitarFoto.Size = New System.Drawing.Size(75, 23)
        Me.sbQuitarFoto.TabIndex = 27
        Me.sbQuitarFoto.Text = "Quitar"
        '
        'sbFoto
        '
        Me.sbFoto.Location = New System.Drawing.Point(617, 188)
        Me.sbFoto.Name = "sbFoto"
        Me.sbFoto.Size = New System.Drawing.Size(75, 23)
        Me.sbFoto.TabIndex = 26
        Me.sbFoto.Text = "Cargar"
        '
        'peFoto
        '
        Me.peFoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.peFoto.Cursor = System.Windows.Forms.Cursors.Default
        Me.peFoto.Location = New System.Drawing.Point(618, 48)
        Me.peFoto.Name = "peFoto"
        Me.peFoto.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.peFoto.Properties.Appearance.Options.UseFont = True
        Me.peFoto.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch
        Me.peFoto.Size = New System.Drawing.Size(191, 134)
        Me.peFoto.TabIndex = 23
        '
        'LabelControl16
        '
        Me.LabelControl16.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl16.Appearance.Options.UseFont = True
        Me.LabelControl16.Location = New System.Drawing.Point(639, 30)
        Me.LabelControl16.Name = "LabelControl16"
        Me.LabelControl16.Size = New System.Drawing.Size(41, 13)
        Me.LabelControl16.TabIndex = 22
        Me.LabelControl16.Text = "Imagen :"
        '
        'LabelControl14
        '
        Me.LabelControl14.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl14.Appearance.Options.UseFont = True
        Me.LabelControl14.Location = New System.Drawing.Point(7, 55)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(66, 13)
        Me.LabelControl14.TabIndex = 20
        Me.LabelControl14.Text = "Aplicaciones :"
        '
        'tAplicaciones
        '
        Me.tAplicaciones.Location = New System.Drawing.Point(88, 53)
        Me.tAplicaciones.Name = "tAplicaciones"
        Me.tAplicaciones.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tAplicaciones.Properties.Appearance.Options.UseFont = True
        Me.tAplicaciones.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tAplicaciones.Size = New System.Drawing.Size(523, 107)
        Me.tAplicaciones.TabIndex = 21
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Appearance.Options.UseForeColor = True
        Me.LabelControl7.Location = New System.Drawing.Point(5, 53)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(89, 13)
        Me.LabelControl7.TabIndex = 3
        Me.LabelControl7.Text = "Id Producto Padre:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(5, 82)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(59, 13)
        Me.LabelControl5.TabIndex = 5
        Me.LabelControl5.Text = "Descripción:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(5, 27)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl2.TabIndex = 0
        Me.LabelControl2.Text = "Id Producto:"
        '
        'tDescripcion
        '
        Me.tDescripcion.Enabled = False
        Me.tDescripcion.Location = New System.Drawing.Point(100, 79)
        Me.tDescripcion.Name = "tDescripcion"
        Me.tDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tDescripcion.Properties.Appearance.Options.UseFont = True
        Me.tDescripcion.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tDescripcion.Size = New System.Drawing.Size(734, 20)
        Me.tDescripcion.TabIndex = 6
        '
        'tIdEP
        '
        Me.tIdEP.Enabled = False
        Me.tIdEP.Location = New System.Drawing.Point(100, 28)
        Me.tIdEP.Name = "tIdEP"
        Me.tIdEP.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tIdEP.Properties.Appearance.Options.UseFont = True
        Me.tIdEP.Size = New System.Drawing.Size(135, 20)
        Me.tIdEP.TabIndex = 1
        '
        'glueCuentaPadre
        '
        Me.glueCuentaPadre.Enabled = False
        Me.glueCuentaPadre.Location = New System.Drawing.Point(100, 53)
        Me.glueCuentaPadre.Name = "glueCuentaPadre"
        Me.glueCuentaPadre.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueCuentaPadre.Properties.Appearance.Options.UseFont = True
        Me.glueCuentaPadre.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCuentaPadre.Properties.NullText = ""
        Me.glueCuentaPadre.Properties.PopupView = Me.gluevCuentaPadre
        Me.glueCuentaPadre.Size = New System.Drawing.Size(734, 20)
        Me.glueCuentaPadre.TabIndex = 4
        '
        'gluevCuentaPadre
        '
        Me.gluevCuentaPadre.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCuentaPadre.Name = "gluevCuentaPadre"
        Me.gluevCuentaPadre.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCuentaPadre.OptionsView.ShowGroupPanel = False
        '
        'xfCatalogoEP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(866, 487)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfServicios"
        Me.Text = "Pantalla de Administración del Catálogo de Servicios"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.rgOpc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ceActivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcControlesAdicionales, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControlesAdicionales.ResumeLayout(False)
        Me.gcControlesAdicionales.PerformLayout()
        CType(Me.tUM.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ceTipoCuenta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ceTransaccional.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.peFoto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tAplicaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdEP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCuentaPadre.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCuentaPadre, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gcBotones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbTrasladar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbEliminar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCrear As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcControlesAdicionales As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tAplicaciones As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents ceTipoCuenta As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ceTransaccional As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tDescripcion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tIdEP As DevExpress.XtraEditors.TextEdit
    Friend WithEvents glueCuentaPadre As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCuentaPadre As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcDatos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ceActivo As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents LabelControl18 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents sbQuitarFoto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbFoto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents peFoto As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents LabelControl16 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tUM As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl23 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents rgOpc As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents lblFiltro As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
End Class
