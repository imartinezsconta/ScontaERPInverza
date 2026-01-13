<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfRubrosProvision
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
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfRubrosProvision))
        Me.gvDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riglueCuenta = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevCuenta = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.xtcAsientos = New DevExpress.XtraTab.XtraTabControl()
        Me.xtpConsulta = New DevExpress.XtraTab.XtraTabPage()
        Me.gcConsulta = New DevExpress.XtraEditors.GroupControl()
        Me.gcBotones = New DevExpress.XtraEditors.GroupControl()
        Me.sbEliminar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCrear = New DevExpress.XtraEditors.SimpleButton()
        Me.xtpDatos = New DevExpress.XtraTab.XtraTabPage()
        Me.gcDetalle = New DevExpress.XtraEditors.GroupControl()
        Me.gcDetalleAsiento = New DevExpress.XtraGrid.GridControl()
        Me.gvDetalleAsiento = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riglueIngresos = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevIngresos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcMaestro = New DevExpress.XtraEditors.GroupControl()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.sbEliminarDAC = New DevExpress.XtraEditors.SimpleButton()
        Me.glueCCPagar = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCCPagar = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.teRazonSocial = New DevExpress.XtraEditors.TextEdit()
        Me.sbRefrescarTD = New DevExpress.XtraEditors.SimpleButton()
        Me.sbFinalizar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.tId = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.glueCCGasto = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCCGasto = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.tDescripcion = New DevExpress.XtraEditors.MemoEdit()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueCuenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevCuenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xtcAsientos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtcAsientos.SuspendLayout()
        Me.xtpConsulta.SuspendLayout()
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcConsulta.SuspendLayout()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcBotones.SuspendLayout()
        Me.xtpDatos.SuspendLayout()
        CType(Me.gcDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcDetalle.SuspendLayout()
        CType(Me.gcDetalleAsiento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDetalleAsiento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueIngresos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevIngresos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcMaestro, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcMaestro.SuspendLayout()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.glueCCPagar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCCPagar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teRazonSocial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tId.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCCGasto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCCGasto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        GridLevelNode1.LevelTemplate = Me.gvDetalle
        GridLevelNode1.RelationName = "Detalle"
        Me.gcRegistros.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.gcRegistros.Location = New System.Drawing.Point(2, 20)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.riglueCuenta})
        Me.gcRegistros.Size = New System.Drawing.Size(858, 411)
        Me.gcRegistros.TabIndex = 2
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
        Me.gvRegistros.OptionsView.ShowAutoFilterRow = True
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
        '
        'riglueCuenta
        '
        Me.riglueCuenta.AutoHeight = False
        Me.riglueCuenta.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.riglueCuenta.Name = "riglueCuenta"
        Me.riglueCuenta.PopupView = Me.rigluevCuenta
        '
        'rigluevCuenta
        '
        Me.rigluevCuenta.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.rigluevCuenta.Name = "rigluevCuenta"
        Me.rigluevCuenta.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.rigluevCuenta.OptionsView.ShowAutoFilterRow = True
        Me.rigluevCuenta.OptionsView.ShowGroupPanel = False
        '
        'xtcAsientos
        '
        Me.xtcAsientos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcAsientos.Location = New System.Drawing.Point(0, 0)
        Me.xtcAsientos.Name = "xtcAsientos"
        Me.xtcAsientos.SelectedTabPage = Me.xtpConsulta
        Me.xtcAsientos.Size = New System.Drawing.Size(868, 529)
        Me.xtcAsientos.TabIndex = 0
        Me.xtcAsientos.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.xtpConsulta, Me.xtpDatos})
        '
        'xtpConsulta
        '
        Me.xtpConsulta.Controls.Add(Me.gcConsulta)
        Me.xtpConsulta.Controls.Add(Me.gcBotones)
        Me.xtpConsulta.Name = "xtpConsulta"
        Me.xtpConsulta.Size = New System.Drawing.Size(862, 501)
        Me.xtpConsulta.Text = "Consulta x Fecha"
        '
        'gcConsulta
        '
        Me.gcConsulta.Controls.Add(Me.gcRegistros)
        Me.gcConsulta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcConsulta.Location = New System.Drawing.Point(0, 68)
        Me.gcConsulta.Name = "gcConsulta"
        Me.gcConsulta.Size = New System.Drawing.Size(862, 433)
        Me.gcConsulta.TabIndex = 7
        '
        'gcBotones
        '
        Me.gcBotones.Controls.Add(Me.sbEliminar)
        Me.gcBotones.Controls.Add(Me.sbSalir)
        Me.gcBotones.Controls.Add(Me.sbCrear)
        Me.gcBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcBotones.Location = New System.Drawing.Point(0, 0)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(862, 68)
        Me.gcBotones.TabIndex = 6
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
        Me.sbEliminar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbEliminar.AppearanceHovered.Options.UseBackColor = True
        Me.sbEliminar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbEliminar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbEliminar.ImageOptions.Image = CType(resources.GetObject("sbEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbEliminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbEliminar.Location = New System.Drawing.Point(135, 23)
        Me.sbEliminar.Name = "sbEliminar"
        Me.sbEliminar.Size = New System.Drawing.Size(118, 37)
        Me.sbEliminar.TabIndex = 33
        Me.sbEliminar.Text = "Borrar"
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
        Me.sbSalir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbSalir.AppearanceHovered.Options.UseBackColor = True
        Me.sbSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbSalir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbSalir.ImageOptions.Image = CType(resources.GetObject("sbSalir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbSalir.Location = New System.Drawing.Point(259, 23)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(139, 37)
        Me.sbSalir.TabIndex = 31
        Me.sbSalir.Text = "Regresar"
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
        Me.sbCrear.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCrear.AppearanceHovered.Options.UseBackColor = True
        Me.sbCrear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCrear.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCrear.ImageOptions.Image = CType(resources.GetObject("sbCrear.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCrear.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCrear.Location = New System.Drawing.Point(6, 23)
        Me.sbCrear.Name = "sbCrear"
        Me.sbCrear.Size = New System.Drawing.Size(123, 37)
        Me.sbCrear.TabIndex = 27
        Me.sbCrear.Text = "Crear"
        '
        'xtpDatos
        '
        Me.xtpDatos.Controls.Add(Me.gcDetalle)
        Me.xtpDatos.Controls.Add(Me.gcMaestro)
        Me.xtpDatos.Name = "xtpDatos"
        Me.xtpDatos.Size = New System.Drawing.Size(862, 501)
        Me.xtpDatos.Text = "Crear y Modificar Provisión"
        '
        'gcDetalle
        '
        Me.gcDetalle.Controls.Add(Me.gcDetalleAsiento)
        Me.gcDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDetalle.Location = New System.Drawing.Point(0, 210)
        Me.gcDetalle.Name = "gcDetalle"
        Me.gcDetalle.Size = New System.Drawing.Size(862, 291)
        Me.gcDetalle.TabIndex = 5
        '
        'gcDetalleAsiento
        '
        Me.gcDetalleAsiento.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDetalleAsiento.Location = New System.Drawing.Point(2, 20)
        Me.gcDetalleAsiento.MainView = Me.gvDetalleAsiento
        Me.gcDetalleAsiento.Name = "gcDetalleAsiento"
        Me.gcDetalleAsiento.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.riglueIngresos})
        Me.gcDetalleAsiento.Size = New System.Drawing.Size(858, 269)
        Me.gcDetalleAsiento.TabIndex = 2
        Me.gcDetalleAsiento.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDetalleAsiento})
        '
        'gvDetalleAsiento
        '
        Me.gvDetalleAsiento.Appearance.SelectedRow.BackColor = System.Drawing.Color.Teal
        Me.gvDetalleAsiento.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvDetalleAsiento.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvDetalleAsiento.GridControl = Me.gcDetalleAsiento
        Me.gvDetalleAsiento.Name = "gvDetalleAsiento"
        Me.gvDetalleAsiento.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvDetalleAsiento.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvDetalleAsiento.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvDetalleAsiento.OptionsSelection.MultiSelect = True
        Me.gvDetalleAsiento.OptionsView.ColumnAutoWidth = False
        Me.gvDetalleAsiento.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top
        Me.gvDetalleAsiento.OptionsView.ShowAutoFilterRow = True
        Me.gvDetalleAsiento.OptionsView.ShowFooter = True
        Me.gvDetalleAsiento.OptionsView.ShowGroupPanel = False
        '
        'riglueIngresos
        '
        Me.riglueIngresos.AutoHeight = False
        Me.riglueIngresos.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.riglueIngresos.Name = "riglueIngresos"
        Me.riglueIngresos.PopupView = Me.rigluevIngresos
        '
        'rigluevIngresos
        '
        Me.rigluevIngresos.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.rigluevIngresos.Name = "rigluevIngresos"
        Me.rigluevIngresos.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.rigluevIngresos.OptionsView.ShowGroupPanel = False
        '
        'gcMaestro
        '
        Me.gcMaestro.Controls.Add(Me.gcControles)
        Me.gcMaestro.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcMaestro.Location = New System.Drawing.Point(0, 0)
        Me.gcMaestro.Name = "gcMaestro"
        Me.gcMaestro.Size = New System.Drawing.Size(862, 210)
        Me.gcMaestro.TabIndex = 4
        '
        'gcControles
        '
        Me.gcControles.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcControles.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcControles.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcControles.Appearance.Options.UseBackColor = True
        Me.gcControles.Controls.Add(Me.SimpleButton1)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Controls.Add(Me.sbEliminarDAC)
        Me.gcControles.Controls.Add(Me.glueCCPagar)
        Me.gcControles.Controls.Add(Me.teRazonSocial)
        Me.gcControles.Controls.Add(Me.sbRefrescarTD)
        Me.gcControles.Controls.Add(Me.sbFinalizar)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.tId)
        Me.gcControles.Controls.Add(Me.LabelControl5)
        Me.gcControles.Controls.Add(Me.LabelControl7)
        Me.gcControles.Controls.Add(Me.LabelControl8)
        Me.gcControles.Controls.Add(Me.tEmpresa)
        Me.gcControles.Controls.Add(Me.glueCCGasto)
        Me.gcControles.Controls.Add(Me.tDescripcion)
        Me.gcControles.Location = New System.Drawing.Point(11, 22)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(841, 180)
        Me.gcControles.TabIndex = 23
        Me.gcControles.Text = "Controles de Ingreso de Información"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.SimpleButton1.Appearance.Options.UseFont = True
        Me.SimpleButton1.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.SimpleButton1.Location = New System.Drawing.Point(654, 101)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(28, 20)
        Me.SimpleButton1.TabIndex = 31
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(5, 105)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(79, 13)
        Me.LabelControl1.TabIndex = 29
        Me.LabelControl1.Text = "Cuenta x Pagar:"
        '
        'sbEliminarDAC
        '
        Me.sbEliminarDAC.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.sbEliminarDAC.Appearance.Options.UseFont = True
        'Me.sbEliminarDAC.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.clear_32x321
        Me.sbEliminarDAC.Location = New System.Drawing.Point(688, 59)
        Me.sbEliminarDAC.Name = "sbEliminarDAC"
        Me.sbEliminarDAC.Size = New System.Drawing.Size(145, 31)
        Me.sbEliminarDAC.TabIndex = 23
        Me.sbEliminarDAC.Text = "Remover Detalle"
        '
        'glueCCPagar
        '
        Me.glueCCPagar.Location = New System.Drawing.Point(93, 102)
        Me.glueCCPagar.Name = "glueCCPagar"
        Me.glueCCPagar.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCCPagar.Properties.NullText = ""
        Me.glueCCPagar.Properties.PopupView = Me.gluevCCPagar
        Me.glueCCPagar.Size = New System.Drawing.Size(555, 20)
        Me.glueCCPagar.TabIndex = 30
        '
        'gluevCCPagar
        '
        Me.gluevCCPagar.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCCPagar.Name = "gluevCCPagar"
        Me.gluevCCPagar.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCCPagar.OptionsView.ShowGroupPanel = False
        '
        'teRazonSocial
        '
        Me.teRazonSocial.Enabled = False
        Me.teRazonSocial.Location = New System.Drawing.Point(167, 24)
        Me.teRazonSocial.Name = "teRazonSocial"
        Me.teRazonSocial.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teRazonSocial.Properties.Appearance.Options.UseFont = True
        Me.teRazonSocial.Size = New System.Drawing.Size(515, 20)
        Me.teRazonSocial.TabIndex = 28
        '
        'sbRefrescarTD
        '
        Me.sbRefrescarTD.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.sbRefrescarTD.Appearance.Options.UseFont = True
        Me.sbRefrescarTD.ImageOptions.Image = CType(resources.GetObject("sbRefrescarTD.ImageOptions.Image"), System.Drawing.Image)
        Me.sbRefrescarTD.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.sbRefrescarTD.Location = New System.Drawing.Point(654, 75)
        Me.sbRefrescarTD.Name = "sbRefrescarTD"
        Me.sbRefrescarTD.Size = New System.Drawing.Size(28, 20)
        Me.sbRefrescarTD.TabIndex = 26
        '
        'sbFinalizar
        '
        Me.sbFinalizar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.sbFinalizar.Appearance.Options.UseFont = True
        'Me.sbFinalizar.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.saveto_32x32
        Me.sbFinalizar.Location = New System.Drawing.Point(688, 23)
        Me.sbFinalizar.Name = "sbFinalizar"
        Me.sbFinalizar.Size = New System.Drawing.Size(145, 31)
        Me.sbFinalizar.TabIndex = 22
        Me.sbFinalizar.Text = "Finalizar Edición"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(5, 79)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(70, 13)
        Me.LabelControl2.TabIndex = 11
        Me.LabelControl2.Text = "Cuenta Gasto:"
        '
        'tId
        '
        Me.tId.Enabled = False
        Me.tId.Location = New System.Drawing.Point(93, 50)
        Me.tId.Name = "tId"
        Me.tId.Properties.Mask.EditMask = "(\d|J)\d\d\d\d\d\d\d\d\d\d\d\d\d"
        Me.tId.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tId.Size = New System.Drawing.Size(68, 20)
        Me.tId.TabIndex = 4
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(5, 53)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(14, 13)
        Me.LabelControl5.TabIndex = 3
        Me.LabelControl5.Text = "Id:"
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl7.Appearance.Options.UseForeColor = True
        Me.LabelControl7.Location = New System.Drawing.Point(5, 130)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(41, 13)
        Me.LabelControl7.TabIndex = 7
        Me.LabelControl7.Text = "Nombre:"
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl8.Appearance.Options.UseForeColor = True
        Me.LabelControl8.Location = New System.Drawing.Point(5, 27)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl8.TabIndex = 1
        Me.LabelControl8.Text = "Id Empresa:"
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(93, 24)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Size = New System.Drawing.Size(68, 20)
        Me.tEmpresa.TabIndex = 2
        '
        'glueCCGasto
        '
        Me.glueCCGasto.Location = New System.Drawing.Point(93, 76)
        Me.glueCCGasto.Name = "glueCCGasto"
        Me.glueCCGasto.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCCGasto.Properties.NullText = ""
        Me.glueCCGasto.Properties.PopupView = Me.gluevCCGasto
        Me.glueCCGasto.Size = New System.Drawing.Size(555, 20)
        Me.glueCCGasto.TabIndex = 12
        '
        'gluevCCGasto
        '
        Me.gluevCCGasto.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCCGasto.Name = "gluevCCGasto"
        Me.gluevCCGasto.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCCGasto.OptionsView.ShowGroupPanel = False
        '
        'tDescripcion
        '
        Me.tDescripcion.Location = New System.Drawing.Point(93, 128)
        Me.tDescripcion.Name = "tDescripcion"
        Me.tDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.tDescripcion.Properties.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.tDescripcion.Size = New System.Drawing.Size(589, 39)
        Me.tDescripcion.TabIndex = 8
        '
        'xfRubrosProvision
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(868, 529)
        Me.ControlBox = False
        Me.Controls.Add(Me.xtcAsientos)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfRubrosProvision"
        Me.Text = "Ventana de Creación y Administración de Rubros de Provisión"
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueCuenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevCuenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xtcAsientos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtcAsientos.ResumeLayout(False)
        Me.xtpConsulta.ResumeLayout(False)
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcConsulta.ResumeLayout(False)
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        Me.xtpDatos.ResumeLayout(False)
        CType(Me.gcDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcDetalle.ResumeLayout(False)
        CType(Me.gcDetalleAsiento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDetalleAsiento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueIngresos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevIngresos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcMaestro, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcMaestro.ResumeLayout(False)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.glueCCPagar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCCPagar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teRazonSocial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tId.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCCGasto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCCGasto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents xtcAsientos As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents xtpConsulta As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents xtpDatos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents gcConsulta As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcBotones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcDetalle As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcDetalleAsiento As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalleAsiento As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcMaestro As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbFinalizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCrear As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tId As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents glueCCGasto As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCCGasto As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents sbEliminarDAC As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbEliminar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents riglueIngresos As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevIngresos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents riglueCuenta As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevCuenta As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents tDescripcion As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents teRazonSocial As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueCCPagar As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCCPagar As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbRefrescarTD As DevExpress.XtraEditors.SimpleButton
End Class
