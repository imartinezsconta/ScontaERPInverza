<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class xfRevertirAsientos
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
        Dim GridLevelNode2 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfRevertirAsientos))
        Me.gvDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.xtcAsientos = New DevExpress.XtraTab.XtraTabControl()
        Me.xtpConsulta = New DevExpress.XtraTab.XtraTabPage()
        Me.gcConsulta = New DevExpress.XtraEditors.GroupControl()
        Me.gcReg = New DevExpress.XtraEditors.GroupControl()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.meNota = New DevExpress.XtraEditors.MemoEdit()
        Me.tAsientoOriginal = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.sbFinalizar = New DevExpress.XtraEditors.SimpleButton()
        Me.tTC = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl12 = New DevExpress.XtraEditors.LabelControl()
        Me.tIdAsiento = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl15 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl16 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl17 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl18 = New DevExpress.XtraEditors.LabelControl()
        Me.tDescripcion = New DevExpress.XtraEditors.TextEdit()
        Me.tEmpresa = New DevExpress.XtraEditors.TextEdit()
        Me.deFecha = New DevExpress.XtraEditors.DateEdit()
        Me.glueTipoAsiento = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevTipoAsiento = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.glueDocumento = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevDocumento = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcBotones = New DevExpress.XtraEditors.GroupControl()
        Me.sbCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.deFF = New DevExpress.XtraEditors.DateEdit()
        Me.deFI = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.sbActualizar = New DevExpress.XtraEditors.SimpleButton()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl()
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xtcAsientos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtcAsientos.SuspendLayout()
        Me.xtpConsulta.SuspendLayout()
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcConsulta.SuspendLayout()
        CType(Me.gcReg, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcReg.SuspendLayout()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.meNota.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tAsientoOriginal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tIdAsiento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueTipoAsiento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevTipoAsiento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevDocumento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcBotones.SuspendLayout()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        GridLevelNode2.LevelTemplate = Me.gvDetalle
        GridLevelNode2.RelationName = "Detalle"
        Me.gcRegistros.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode2})
        Me.gcRegistros.Location = New System.Drawing.Point(2, 20)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.Size = New System.Drawing.Size(1040, 225)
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
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
        '
        'xtcAsientos
        '
        Me.xtcAsientos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcAsientos.Location = New System.Drawing.Point(0, 0)
        Me.xtcAsientos.Name = "xtcAsientos"
        Me.xtcAsientos.SelectedTabPage = Me.xtpConsulta
        Me.xtcAsientos.Size = New System.Drawing.Size(1054, 541)
        Me.xtcAsientos.TabIndex = 1
        Me.xtcAsientos.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.xtpConsulta})
        '
        'xtpConsulta
        '
        Me.xtpConsulta.Controls.Add(Me.gcConsulta)
        Me.xtpConsulta.Controls.Add(Me.gcBotones)
        Me.xtpConsulta.Name = "xtpConsulta"
        Me.xtpConsulta.Size = New System.Drawing.Size(1048, 513)
        Me.xtpConsulta.Text = "Rerversión de Asientos"
        '
        'gcConsulta
        '
        Me.gcConsulta.Controls.Add(Me.gcReg)
        Me.gcConsulta.Controls.Add(Me.gcControles)
        Me.gcConsulta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcConsulta.Location = New System.Drawing.Point(0, 68)
        Me.gcConsulta.Name = "gcConsulta"
        Me.gcConsulta.Size = New System.Drawing.Size(1048, 445)
        Me.gcConsulta.TabIndex = 7
        '
        'gcReg
        '
        Me.gcReg.Controls.Add(Me.gcRegistros)
        Me.gcReg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcReg.Location = New System.Drawing.Point(2, 196)
        Me.gcReg.Name = "gcReg"
        Me.gcReg.Size = New System.Drawing.Size(1044, 247)
        Me.gcReg.TabIndex = 25
        '
        'gcControles
        '
        Me.gcControles.Appearance.BackColor = System.Drawing.Color.Teal
        Me.gcControles.Appearance.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gcControles.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.gcControles.Appearance.Options.UseBackColor = True
        Me.gcControles.Controls.Add(Me.meNota)
        Me.gcControles.Controls.Add(Me.tAsientoOriginal)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Controls.Add(Me.LabelControl11)
        Me.gcControles.Controls.Add(Me.sbFinalizar)
        Me.gcControles.Controls.Add(Me.tTC)
        Me.gcControles.Controls.Add(Me.LabelControl12)
        Me.gcControles.Controls.Add(Me.tIdAsiento)
        Me.gcControles.Controls.Add(Me.LabelControl14)
        Me.gcControles.Controls.Add(Me.LabelControl15)
        Me.gcControles.Controls.Add(Me.LabelControl16)
        Me.gcControles.Controls.Add(Me.LabelControl17)
        Me.gcControles.Controls.Add(Me.LabelControl18)
        Me.gcControles.Controls.Add(Me.tDescripcion)
        Me.gcControles.Controls.Add(Me.tEmpresa)
        Me.gcControles.Controls.Add(Me.deFecha)
        Me.gcControles.Controls.Add(Me.glueTipoAsiento)
        Me.gcControles.Controls.Add(Me.glueDocumento)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcControles.Location = New System.Drawing.Point(2, 20)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(1044, 176)
        Me.gcControles.TabIndex = 24
        Me.gcControles.Text = "Controles de Ingreso de Información"
        '
        'meNota
        '
        Me.meNota.EditValue = resources.GetString("meNota.EditValue")
        Me.meNota.Enabled = False
        Me.meNota.Location = New System.Drawing.Point(229, 76)
        Me.meNota.Name = "meNota"
        Me.meNota.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.meNota.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.meNota.Properties.Appearance.Options.UseBackColor = True
        Me.meNota.Properties.Appearance.Options.UseFont = True
        Me.meNota.Properties.Appearance.Options.UseTextOptions = True
        Me.meNota.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.meNota.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.meNota.Size = New System.Drawing.Size(660, 95)
        Me.meNota.TabIndex = 26
        '
        'tAsientoOriginal
        '
        Me.tAsientoOriginal.Enabled = False
        Me.tAsientoOriginal.Location = New System.Drawing.Point(107, 76)
        Me.tAsientoOriginal.Name = "tAsientoOriginal"
        Me.tAsientoOriginal.Properties.Mask.EditMask = "(\d|J)\d\d\d\d\d\d\d\d\d\d\d\d\d"
        Me.tAsientoOriginal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tAsientoOriginal.Size = New System.Drawing.Size(115, 20)
        Me.tAsientoOriginal.TabIndex = 24
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(5, 79)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(88, 13)
        Me.LabelControl1.TabIndex = 23
        Me.LabelControl1.Text = "Id Asiento Origen:"
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl11.Appearance.Options.UseForeColor = True
        Me.LabelControl11.Location = New System.Drawing.Point(495, 27)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(80, 13)
        Me.LabelControl11.TabIndex = 13
        Me.LabelControl11.Text = "Tasa de Cambio:"
        '
        'sbFinalizar
        '
        Me.sbFinalizar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.sbFinalizar.Appearance.Options.UseFont = True
        'Me.sbFinalizar.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.exportmodeldifferences_32x323
        Me.sbFinalizar.Location = New System.Drawing.Point(107, 102)
        Me.sbFinalizar.Name = "sbFinalizar"
        Me.sbFinalizar.Size = New System.Drawing.Size(115, 38)
        Me.sbFinalizar.TabIndex = 22
        Me.sbFinalizar.Text = "Finalizar"
        '
        'tTC
        '
        Me.tTC.Enabled = False
        Me.tTC.Location = New System.Drawing.Point(584, 24)
        Me.tTC.Name = "tTC"
        Me.tTC.Properties.Mask.EditMask = "n2"
        Me.tTC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tTC.Size = New System.Drawing.Size(94, 20)
        Me.tTC.TabIndex = 14
        '
        'LabelControl12
        '
        Me.LabelControl12.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl12.Appearance.Options.UseForeColor = True
        Me.LabelControl12.Location = New System.Drawing.Point(3, 53)
        Me.LabelControl12.Name = "LabelControl12"
        Me.LabelControl12.Size = New System.Drawing.Size(96, 13)
        Me.LabelControl12.TabIndex = 11
        Me.LabelControl12.Text = "Tipo de Documento:"
        '
        'tIdAsiento
        '
        Me.tIdAsiento.Enabled = False
        Me.tIdAsiento.Location = New System.Drawing.Point(217, 24)
        Me.tIdAsiento.Name = "tIdAsiento"
        Me.tIdAsiento.Properties.Mask.EditMask = "(\d|J)\d\d\d\d\d\d\d\d\d\d\d\d\d"
        Me.tIdAsiento.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tIdAsiento.Size = New System.Drawing.Size(140, 20)
        Me.tIdAsiento.TabIndex = 4
        '
        'LabelControl14
        '
        Me.LabelControl14.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl14.Appearance.Options.UseForeColor = True
        Me.LabelControl14.Location = New System.Drawing.Point(158, 27)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(53, 13)
        Me.LabelControl14.TabIndex = 3
        Me.LabelControl14.Text = "Id Asiento:"
        '
        'LabelControl15
        '
        Me.LabelControl15.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl15.Appearance.Options.UseForeColor = True
        Me.LabelControl15.Location = New System.Drawing.Point(366, 27)
        Me.LabelControl15.Name = "LabelControl15"
        Me.LabelControl15.Size = New System.Drawing.Size(33, 13)
        Me.LabelControl15.TabIndex = 5
        Me.LabelControl15.Text = "Fecha:"
        '
        'LabelControl16
        '
        Me.LabelControl16.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl16.Appearance.Options.UseForeColor = True
        Me.LabelControl16.Location = New System.Drawing.Point(686, 27)
        Me.LabelControl16.Name = "LabelControl16"
        Me.LabelControl16.Size = New System.Drawing.Size(78, 13)
        Me.LabelControl16.TabIndex = 9
        Me.LabelControl16.Text = "Tipo de Asiento:"
        '
        'LabelControl17
        '
        Me.LabelControl17.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl17.Appearance.Options.UseForeColor = True
        Me.LabelControl17.Location = New System.Drawing.Point(229, 53)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl17.TabIndex = 7
        Me.LabelControl17.Text = "Descripción:"
        '
        'LabelControl18
        '
        Me.LabelControl18.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl18.Appearance.Options.UseForeColor = True
        Me.LabelControl18.Location = New System.Drawing.Point(5, 27)
        Me.LabelControl18.Name = "LabelControl18"
        Me.LabelControl18.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl18.TabIndex = 1
        Me.LabelControl18.Text = "Id Empresa:"
        '
        'tDescripcion
        '
        Me.tDescripcion.Enabled = False
        Me.tDescripcion.Location = New System.Drawing.Point(293, 50)
        Me.tDescripcion.Name = "tDescripcion"
        Me.tDescripcion.Size = New System.Drawing.Size(596, 20)
        Me.tDescripcion.TabIndex = 8
        '
        'tEmpresa
        '
        Me.tEmpresa.Enabled = False
        Me.tEmpresa.Location = New System.Drawing.Point(69, 24)
        Me.tEmpresa.Name = "tEmpresa"
        Me.tEmpresa.Size = New System.Drawing.Size(83, 20)
        Me.tEmpresa.TabIndex = 2
        '
        'deFecha
        '
        Me.deFecha.EditValue = Nothing
        Me.deFecha.Location = New System.Drawing.Point(405, 24)
        Me.deFecha.Name = "deFecha"
        Me.deFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFecha.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFecha.Size = New System.Drawing.Size(83, 20)
        Me.deFecha.TabIndex = 6
        '
        'glueTipoAsiento
        '
        Me.glueTipoAsiento.Location = New System.Drawing.Point(774, 24)
        Me.glueTipoAsiento.Name = "glueTipoAsiento"
        Me.glueTipoAsiento.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueTipoAsiento.Properties.NullText = ""
        Me.glueTipoAsiento.Properties.PopupView = Me.gluevTipoAsiento
        Me.glueTipoAsiento.Size = New System.Drawing.Size(115, 20)
        Me.glueTipoAsiento.TabIndex = 10
        '
        'gluevTipoAsiento
        '
        Me.gluevTipoAsiento.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevTipoAsiento.Name = "gluevTipoAsiento"
        Me.gluevTipoAsiento.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevTipoAsiento.OptionsView.ShowGroupPanel = False
        '
        'glueDocumento
        '
        Me.glueDocumento.Location = New System.Drawing.Point(107, 50)
        Me.glueDocumento.Name = "glueDocumento"
        Me.glueDocumento.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueDocumento.Properties.NullText = ""
        Me.glueDocumento.Properties.PopupView = Me.gluevDocumento
        Me.glueDocumento.Size = New System.Drawing.Size(115, 20)
        Me.glueDocumento.TabIndex = 12
        '
        'gluevDocumento
        '
        Me.gluevDocumento.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevDocumento.Name = "gluevDocumento"
        Me.gluevDocumento.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevDocumento.OptionsView.ShowGroupPanel = False
        '
        'gcBotones
        '
        Me.gcBotones.Controls.Add(Me.sbCancelar)
        Me.gcBotones.Controls.Add(Me.sbSalir)
        Me.gcBotones.Controls.Add(Me.sbImprimir)
        Me.gcBotones.Controls.Add(Me.deFF)
        Me.gcBotones.Controls.Add(Me.deFI)
        Me.gcBotones.Controls.Add(Me.LabelControl4)
        Me.gcBotones.Controls.Add(Me.LabelControl3)
        Me.gcBotones.Controls.Add(Me.sbActualizar)
        Me.gcBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcBotones.Location = New System.Drawing.Point(0, 0)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(1048, 68)
        Me.gcBotones.TabIndex = 6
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
        Me.sbCancelar.Location = New System.Drawing.Point(430, 26)
        Me.sbCancelar.Name = "sbCancelar"
        Me.sbCancelar.Size = New System.Drawing.Size(112, 37)
        Me.sbCancelar.TabIndex = 32
        Me.sbCancelar.Text = "Cancelar"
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
        Me.sbSalir.Location = New System.Drawing.Point(666, 26)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 31
        Me.sbSalir.Text = "Salir"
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
        Me.sbImprimir.Location = New System.Drawing.Point(548, 26)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(112, 37)
        Me.sbImprimir.TabIndex = 30
        Me.sbImprimir.Text = "Imprimir"
        '
        'deFF
        '
        Me.deFF.EditValue = Nothing
        Me.deFF.Location = New System.Drawing.Point(266, 33)
        Me.deFF.Name = "deFF"
        Me.deFF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFF.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFF.Size = New System.Drawing.Size(110, 20)
        Me.deFF.TabIndex = 26
        '
        'deFI
        '
        Me.deFI.EditValue = Nothing
        Me.deFI.Location = New System.Drawing.Point(77, 33)
        Me.deFI.Name = "deFI"
        Me.deFI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.deFI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFI.Size = New System.Drawing.Size(110, 20)
        Me.deFI.TabIndex = 25
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(202, 36)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(58, 13)
        Me.LabelControl4.TabIndex = 24
        Me.LabelControl4.Text = "Fecha Final:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(7, 36)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(63, 13)
        Me.LabelControl3.TabIndex = 23
        Me.LabelControl3.Text = "Fecha Inicial:"
        '
        'sbActualizar
        '
        Me.sbActualizar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbActualizar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbActualizar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.sbActualizar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbActualizar.Appearance.Options.UseBackColor = True
        Me.sbActualizar.Appearance.Options.UseFont = True
        Me.sbActualizar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbActualizar.ImageOptions.Image = CType(resources.GetObject("sbActualizar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbActualizar.Location = New System.Drawing.Point(383, 25)
        Me.sbActualizar.Name = "sbActualizar"
        Me.sbActualizar.Size = New System.Drawing.Size(41, 37)
        Me.sbActualizar.TabIndex = 22
        '
        'xfRevertirAsientos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1054, 541)
        Me.ControlBox = False
        Me.Controls.Add(Me.xtcAsientos)
        Me.Name = "xfRevertirAsientos"
        Me.Text = "Ventana de Creación de Comprobantes de Reversión"
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xtcAsientos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtcAsientos.ResumeLayout(False)
        Me.xtpConsulta.ResumeLayout(False)
        CType(Me.gcConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcConsulta.ResumeLayout(False)
        CType(Me.gcReg, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcReg.ResumeLayout(False)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.meNota.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tAsientoOriginal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tIdAsiento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueTipoAsiento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevTipoAsiento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevDocumento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        Me.gcBotones.PerformLayout()
        CType(Me.deFF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents xtcAsientos As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents xtpConsulta As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gcConsulta As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbFinalizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents tTC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl12 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tIdAsiento As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl15 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl16 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl17 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl18 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tDescripcion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tEmpresa As DevExpress.XtraEditors.TextEdit
    Friend WithEvents deFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents glueTipoAsiento As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevTipoAsiento As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents glueDocumento As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevDocumento As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcBotones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents deFF As DevExpress.XtraEditors.DateEdit
    Friend WithEvents deFI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbActualizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents tAsientoOriginal As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents sbCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents meNota As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents gcReg As DevExpress.XtraEditors.GroupControl
End Class
