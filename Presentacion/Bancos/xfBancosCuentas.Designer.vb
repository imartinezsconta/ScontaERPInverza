<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfBancosCuentas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfBancosCuentas))
        Me.gvDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.xtcPestañas = New DevExpress.XtraTab.XtraTabControl()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.group = New DevExpress.XtraEditors.GroupControl()
        Me.sbCrear = New DevExpress.XtraEditors.SimpleButton()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.XtraTabPage3 = New DevExpress.XtraTab.XtraTabPage()
        Me.gcDetalle = New DevExpress.XtraEditors.GroupControl()
        Me.gcBancosDetalle = New DevExpress.XtraGrid.GridControl()
        Me.gvBancosDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riglueCC = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.RepositoryItemGridLookUpEdit1View = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riteSI = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.riceME = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.riceActiva = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.riteNoCheque = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.gcMaestro = New DevExpress.XtraEditors.GroupControl()
        Me.sbCC = New DevExpress.XtraEditors.SimpleButton()
        Me.teRazonSocial = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.sbFinalizar = New DevExpress.XtraEditors.SimpleButton()
        Me.tDescripcion = New DevExpress.XtraEditors.TextEdit()
        Me.tID = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.ceAutorizado = New DevExpress.XtraEditors.CheckEdit()
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtcPestañas.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.group, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.group.SuspendLayout()
        Me.XtraTabPage3.SuspendLayout()
        CType(Me.gcDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcDetalle.SuspendLayout()
        CType(Me.gcBancosDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvBancosDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueCC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemGridLookUpEdit1View, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riteSI, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riceME, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riceActiva, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riteNoCheque, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcMaestro, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcMaestro.SuspendLayout()
        CType(Me.teRazonSocial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tID.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ceAutorizado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gvDetalle
        '
        Me.gvDetalle.GridControl = Me.gcRegistros
        Me.gvDetalle.Name = "gvDetalle"
        Me.gvDetalle.OptionsView.ColumnAutoWidth = False
        Me.gvDetalle.OptionsView.ShowFooter = True
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Location = New System.Drawing.Point(0, 66)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.Size = New System.Drawing.Size(974, 347)
        Me.gcRegistros.TabIndex = 7
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros, Me.gvDetalle})
        '
        'gvRegistros
        '
        Me.gvRegistros.Appearance.SelectedRow.BackColor = System.Drawing.Color.Teal
        Me.gvRegistros.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvRegistros.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvRegistros.GridControl = Me.gcRegistros
        Me.gvRegistros.Name = "gvRegistros"
        Me.gvRegistros.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvRegistros.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvRegistros.OptionsBehavior.Editable = False
        Me.gvRegistros.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
        '
        'xtcPestañas
        '
        Me.xtcPestañas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcPestañas.Location = New System.Drawing.Point(0, 0)
        Me.xtcPestañas.Name = "xtcPestañas"
        Me.xtcPestañas.SelectedTabPage = Me.XtraTabPage1
        Me.xtcPestañas.Size = New System.Drawing.Size(980, 441)
        Me.xtcPestañas.TabIndex = 0
        Me.xtcPestañas.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage3})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.gcRegistros)
        Me.XtraTabPage1.Controls.Add(Me.group)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(974, 413)
        Me.XtraTabPage1.Text = "Lista de Bancos y Cuentas"
        '
        'group
        '
        Me.group.Controls.Add(Me.sbCrear)
        Me.group.Controls.Add(Me.sbImprimir)
        Me.group.Controls.Add(Me.sbSalir)
        Me.group.Dock = System.Windows.Forms.DockStyle.Top
        Me.group.Location = New System.Drawing.Point(0, 0)
        Me.group.Name = "group"
        Me.group.Size = New System.Drawing.Size(974, 66)
        Me.group.TabIndex = 6
        Me.group.Text = "Buscar por rango de Fechas"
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
        'Me.sbCrear.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.addnewdatasource_32x326
        Me.sbCrear.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCrear.Location = New System.Drawing.Point(441, 23)
        Me.sbCrear.Name = "sbCrear"
        Me.sbCrear.Size = New System.Drawing.Size(112, 37)
        Me.sbCrear.TabIndex = 92
        Me.sbCrear.Text = "Crear"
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
        Me.sbImprimir.Location = New System.Drawing.Point(332, 23)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(103, 37)
        Me.sbImprimir.TabIndex = 91
        Me.sbImprimir.Text = "Imprimir"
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
        Me.sbSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbSalir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbSalir.ImageOptions.Image = CType(resources.GetObject("sbSalir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbSalir.Location = New System.Drawing.Point(559, 23)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 90
        Me.sbSalir.Text = "Salir"
        '
        'XtraTabPage3
        '
        Me.XtraTabPage3.Controls.Add(Me.gcDetalle)
        Me.XtraTabPage3.Controls.Add(Me.gcMaestro)
        Me.XtraTabPage3.Name = "XtraTabPage3"
        Me.XtraTabPage3.Size = New System.Drawing.Size(974, 413)
        Me.XtraTabPage3.Text = "Ingreso de Bancos y Cuentas"
        '
        'gcDetalle
        '
        Me.gcDetalle.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcDetalle.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcDetalle.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcDetalle.Appearance.Options.UseBackColor = True
        Me.gcDetalle.Controls.Add(Me.gcBancosDetalle)
        Me.gcDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDetalle.Location = New System.Drawing.Point(0, 158)
        Me.gcDetalle.Name = "gcDetalle"
        Me.gcDetalle.Size = New System.Drawing.Size(974, 255)
        Me.gcDetalle.TabIndex = 1
        Me.gcDetalle.Text = "Consulta de Datos"
        '
        'gcBancosDetalle
        '
        Me.gcBancosDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcBancosDetalle.Location = New System.Drawing.Point(2, 20)
        Me.gcBancosDetalle.MainView = Me.gvBancosDetalle
        Me.gcBancosDetalle.Name = "gcBancosDetalle"
        Me.gcBancosDetalle.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.riglueCC, Me.riteSI, Me.riceME, Me.riceActiva, Me.riteNoCheque})
        Me.gcBancosDetalle.Size = New System.Drawing.Size(970, 233)
        Me.gcBancosDetalle.TabIndex = 0
        Me.gcBancosDetalle.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvBancosDetalle})
        '
        'gvBancosDetalle
        '
        Me.gvBancosDetalle.Appearance.SelectedRow.BackColor = System.Drawing.Color.Teal
        Me.gvBancosDetalle.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvBancosDetalle.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvBancosDetalle.GridControl = Me.gcBancosDetalle
        Me.gvBancosDetalle.Name = "gvBancosDetalle"
        Me.gvBancosDetalle.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvBancosDetalle.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvBancosDetalle.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvBancosDetalle.OptionsSelection.MultiSelect = True
        Me.gvBancosDetalle.OptionsView.ColumnAutoWidth = False
        Me.gvBancosDetalle.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top
        Me.gvBancosDetalle.OptionsView.ShowFooter = True
        Me.gvBancosDetalle.OptionsView.ShowGroupPanel = False
        '
        'riglueCC
        '
        Me.riglueCC.AutoHeight = False
        Me.riglueCC.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.riglueCC.Name = "riglueCC"
        Me.riglueCC.PopupView = Me.RepositoryItemGridLookUpEdit1View
        '
        'RepositoryItemGridLookUpEdit1View
        '
        Me.RepositoryItemGridLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.RepositoryItemGridLookUpEdit1View.Name = "RepositoryItemGridLookUpEdit1View"
        Me.RepositoryItemGridLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.RepositoryItemGridLookUpEdit1View.OptionsView.ShowGroupPanel = False
        '
        'riteSI
        '
        Me.riteSI.AutoHeight = False
        Me.riteSI.Mask.EditMask = "n2"
        Me.riteSI.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.riteSI.Name = "riteSI"
        '
        'riceME
        '
        Me.riceME.AutoHeight = False
        Me.riceME.Name = "riceME"
        '
        'riceActiva
        '
        Me.riceActiva.AutoHeight = False
        Me.riceActiva.Name = "riceActiva"
        '
        'riteNoCheque
        '
        Me.riteNoCheque.AutoHeight = False
        Me.riteNoCheque.Name = "riteNoCheque"
        '
        'gcMaestro
        '
        Me.gcMaestro.Controls.Add(Me.sbCC)
        Me.gcMaestro.Controls.Add(Me.teRazonSocial)
        Me.gcMaestro.Controls.Add(Me.LabelControl1)
        Me.gcMaestro.Controls.Add(Me.tEmpresa)
        Me.gcMaestro.Controls.Add(Me.LabelControl9)
        Me.gcMaestro.Controls.Add(Me.sbFinalizar)
        Me.gcMaestro.Controls.Add(Me.tDescripcion)
        Me.gcMaestro.Controls.Add(Me.tID)
        Me.gcMaestro.Controls.Add(Me.LabelControl5)
        Me.gcMaestro.Controls.Add(Me.LabelControl3)
        Me.gcMaestro.Controls.Add(Me.ceAutorizado)
        Me.gcMaestro.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcMaestro.Location = New System.Drawing.Point(0, 0)
        Me.gcMaestro.Name = "gcMaestro"
        Me.gcMaestro.Size = New System.Drawing.Size(974, 158)
        Me.gcMaestro.TabIndex = 0
        '
        'sbCC
        '
        Me.sbCC.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.sbCC.Appearance.Options.UseFont = True
        'Me.sbCC.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.botask_32x322
        Me.sbCC.Location = New System.Drawing.Point(389, 107)
        Me.sbCC.Name = "sbCC"
        Me.sbCC.Size = New System.Drawing.Size(145, 36)
        Me.sbCC.TabIndex = 9
        Me.sbCC.Text = "Catálogo Contable"
        '
        'teRazonSocial
        '
        Me.teRazonSocial.Enabled = False
        Me.teRazonSocial.Location = New System.Drawing.Point(205, 23)
        Me.teRazonSocial.Name = "teRazonSocial"
        Me.teRazonSocial.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teRazonSocial.Properties.Appearance.Options.UseFont = True
        Me.teRazonSocial.Size = New System.Drawing.Size(466, 22)
        Me.teRazonSocial.TabIndex = 2
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(22, 26)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(70, 16)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Id Empresa:"
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(131, 23)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.tEmpresa.Properties.Appearance.Options.UseFont = True
        Me.tEmpresa.Size = New System.Drawing.Size(68, 22)
        Me.tEmpresa.TabIndex = 1
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(22, 111)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(39, 16)
        Me.LabelControl9.TabIndex = 7
        Me.LabelControl9.Text = "Activo:"
        '
        'sbFinalizar
        '
        Me.sbFinalizar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbFinalizar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbFinalizar.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!, System.Drawing.FontStyle.Bold)
        Me.sbFinalizar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbFinalizar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbFinalizar.Appearance.Options.UseBackColor = True
        Me.sbFinalizar.Appearance.Options.UseFont = True
        Me.sbFinalizar.Appearance.Options.UseForeColor = True
        Me.sbFinalizar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbFinalizar.ImageOptions.Image = CType(resources.GetObject("sbFinalizar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbFinalizar.Location = New System.Drawing.Point(540, 107)
        Me.sbFinalizar.Name = "sbFinalizar"
        Me.sbFinalizar.Size = New System.Drawing.Size(131, 36)
        Me.sbFinalizar.TabIndex = 10
        Me.sbFinalizar.Text = "Finalizar"
        '
        'tDescripcion
        '
        Me.tDescripcion.Location = New System.Drawing.Point(131, 79)
        Me.tDescripcion.Name = "tDescripcion"
        Me.tDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tDescripcion.Properties.Appearance.Options.UseFont = True
        Me.tDescripcion.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tDescripcion.Size = New System.Drawing.Size(540, 22)
        Me.tDescripcion.TabIndex = 6
        '
        'tID
        '
        Me.tID.Enabled = False
        Me.tID.Location = New System.Drawing.Point(131, 51)
        Me.tID.Name = "tID"
        Me.tID.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tID.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tID.Properties.Appearance.Options.UseBackColor = True
        Me.tID.Properties.Appearance.Options.UseFont = True
        Me.tID.Properties.ReadOnly = True
        Me.tID.Size = New System.Drawing.Size(68, 22)
        Me.tID.TabIndex = 4
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(22, 80)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(74, 16)
        Me.LabelControl5.TabIndex = 5
        Me.LabelControl5.Text = "Descripción :"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(22, 54)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(54, 16)
        Me.LabelControl3.TabIndex = 3
        Me.LabelControl3.Text = "Id Banco:"
        '
        'ceAutorizado
        '
        Me.ceAutorizado.EditValue = Nothing
        Me.ceAutorizado.Location = New System.Drawing.Point(131, 109)
        Me.ceAutorizado.Name = "ceAutorizado"
        Me.ceAutorizado.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ceAutorizado.Properties.Appearance.Options.UseFont = True
        Me.ceAutorizado.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.[Default]
        Me.ceAutorizado.Properties.Caption = "Check = Activo, Vacío = Inactivo"
        Me.ceAutorizado.Size = New System.Drawing.Size(232, 20)
        Me.ceAutorizado.TabIndex = 8
        '
        'xfBancosCuentas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(980, 441)
        Me.Controls.Add(Me.xtcPestañas)
        Me.Name = "xfBancosCuentas"
        Me.Text = "Administración de Bancos y Cuentas x Banco"
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtcPestañas.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.group, System.ComponentModel.ISupportInitialize).EndInit()
        Me.group.ResumeLayout(False)
        Me.XtraTabPage3.ResumeLayout(False)
        CType(Me.gcDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcDetalle.ResumeLayout(False)
        CType(Me.gcBancosDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvBancosDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueCC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemGridLookUpEdit1View, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riteSI, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riceME, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riceActiva, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riteNoCheque, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcMaestro, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcMaestro.ResumeLayout(False)
        Me.gcMaestro.PerformLayout()
        CType(Me.teRazonSocial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tID.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ceAutorizado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents xtcPestañas As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents group As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents XtraTabPage3 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gcDetalle As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcBancosDetalle As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvBancosDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcMaestro As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbFinalizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents tDescripcion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tID As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ceAutorizado As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCrear As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents riglueCC As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents RepositoryItemGridLookUpEdit1View As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents riteSI As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents riceME As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents riceActiva As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents riteNoCheque As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teRazonSocial As DevExpress.XtraEditors.TextEdit
    Friend WithEvents sbCC As DevExpress.XtraEditors.SimpleButton
End Class
