<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfContabilizarFacturasCreditoCosto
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfContabilizarFacturasCreditoCosto))
        Me.gvDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ritSubTotalC = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritDescuentoC = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritIVAC = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritTotalFacturaC = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritSubTotalD = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritDescuentoD = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritIVAD = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritTotalFacturaD = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.xtcPestañas = New DevExpress.XtraTab.XtraTabControl()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.group = New DevExpress.XtraEditors.GroupControl()
        Me.sbRecalcularCP = New DevExpress.XtraEditors.SimpleButton()
        Me.sbConsulta = New DevExpress.XtraEditors.SimpleButton()
        Me.sbDescontabilizar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbContabilizar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCargar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.deFf = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.deFi = New DevExpress.XtraEditors.DateEdit()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritSubTotalC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritDescuentoC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritIVAC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritTotalFacturaC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritSubTotalD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritDescuentoD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritIVAD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritTotalFacturaD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.xtcPestañas.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.group, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.group.SuspendLayout()
        CType(Me.deFf.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFf.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFi.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFi.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.gcRegistros.Cursor = System.Windows.Forms.Cursors.Default
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Location = New System.Drawing.Point(0, 115)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritSubTotalC, Me.ritDescuentoC, Me.ritIVAC, Me.ritTotalFacturaC, Me.ritSubTotalD, Me.ritDescuentoD, Me.ritIVAD, Me.ritTotalFacturaD})
        Me.gcRegistros.Size = New System.Drawing.Size(1131, 356)
        Me.gcRegistros.TabIndex = 3
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros, Me.gvDetalle})
        '
        'gvRegistros
        '
        Me.gvRegistros.Appearance.HeaderPanel.Font = New System.Drawing.Font("Century Schoolbook", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvRegistros.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvRegistros.Appearance.Row.Font = New System.Drawing.Font("Century Schoolbook", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvRegistros.Appearance.Row.Options.UseFont = True
        Me.gvRegistros.Appearance.SelectedRow.BackColor = System.Drawing.Color.Teal
        Me.gvRegistros.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvRegistros.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvRegistros.AppearancePrint.Row.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvRegistros.AppearancePrint.Row.Options.UseFont = True
        Me.gvRegistros.GridControl = Me.gcRegistros
        Me.gvRegistros.Name = "gvRegistros"
        Me.gvRegistros.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvRegistros.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvRegistros.OptionsBehavior.AutoExpandAllGroups = True
        Me.gvRegistros.OptionsBehavior.Editable = False
        Me.gvRegistros.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.ShowAutoFilterRow = True
        Me.gvRegistros.OptionsView.ShowFooter = True
        '
        'ritSubTotalC
        '
        Me.ritSubTotalC.Appearance.Font = New System.Drawing.Font("Century Schoolbook", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ritSubTotalC.Appearance.Options.UseFont = True
        Me.ritSubTotalC.AutoHeight = False
        Me.ritSubTotalC.DisplayFormat.FormatString = "n2"
        Me.ritSubTotalC.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritSubTotalC.EditFormat.FormatString = "n2"
        Me.ritSubTotalC.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritSubTotalC.Mask.EditMask = "n2"
        Me.ritSubTotalC.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritSubTotalC.Name = "ritSubTotalC"
        '
        'ritDescuentoC
        '
        Me.ritDescuentoC.AppearanceDisabled.Font = New System.Drawing.Font("Century Schoolbook", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ritDescuentoC.AppearanceDisabled.Options.UseFont = True
        Me.ritDescuentoC.AutoHeight = False
        Me.ritDescuentoC.DisplayFormat.FormatString = "n2"
        Me.ritDescuentoC.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritDescuentoC.EditFormat.FormatString = "n2"
        Me.ritDescuentoC.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritDescuentoC.Mask.EditMask = "n2"
        Me.ritDescuentoC.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritDescuentoC.Name = "ritDescuentoC"
        '
        'ritIVAC
        '
        Me.ritIVAC.Appearance.Font = New System.Drawing.Font("Century Schoolbook", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ritIVAC.Appearance.Options.UseFont = True
        Me.ritIVAC.AutoHeight = False
        Me.ritIVAC.DisplayFormat.FormatString = "n2"
        Me.ritIVAC.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritIVAC.EditFormat.FormatString = "n2"
        Me.ritIVAC.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritIVAC.Mask.EditMask = "n2"
        Me.ritIVAC.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritIVAC.Name = "ritIVAC"
        '
        'ritTotalFacturaC
        '
        Me.ritTotalFacturaC.AutoHeight = False
        Me.ritTotalFacturaC.DisplayFormat.FormatString = "n2"
        Me.ritTotalFacturaC.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritTotalFacturaC.EditFormat.FormatString = "n2"
        Me.ritTotalFacturaC.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritTotalFacturaC.Mask.EditMask = "n2"
        Me.ritTotalFacturaC.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritTotalFacturaC.Name = "ritTotalFacturaC"
        '
        'ritSubTotalD
        '
        Me.ritSubTotalD.AutoHeight = False
        Me.ritSubTotalD.DisplayFormat.FormatString = "n2"
        Me.ritSubTotalD.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritSubTotalD.EditFormat.FormatString = "n2"
        Me.ritSubTotalD.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritSubTotalD.Mask.EditMask = "n2"
        Me.ritSubTotalD.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritSubTotalD.Name = "ritSubTotalD"
        '
        'ritDescuentoD
        '
        Me.ritDescuentoD.AutoHeight = False
        Me.ritDescuentoD.DisplayFormat.FormatString = "n2"
        Me.ritDescuentoD.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritDescuentoD.EditFormat.FormatString = "n2"
        Me.ritDescuentoD.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritDescuentoD.Mask.EditMask = "n2"
        Me.ritDescuentoD.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritDescuentoD.Name = "ritDescuentoD"
        '
        'ritIVAD
        '
        Me.ritIVAD.AutoHeight = False
        Me.ritIVAD.DisplayFormat.FormatString = "n2"
        Me.ritIVAD.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritIVAD.EditFormat.FormatString = "n2"
        Me.ritIVAD.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritIVAD.Mask.EditMask = "n2"
        Me.ritIVAD.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritIVAD.Name = "ritIVAD"
        '
        'ritTotalFacturaD
        '
        Me.ritTotalFacturaD.AutoHeight = False
        Me.ritTotalFacturaD.DisplayFormat.FormatString = "n2"
        Me.ritTotalFacturaD.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritTotalFacturaD.EditFormat.FormatString = "n2"
        Me.ritTotalFacturaD.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritTotalFacturaD.Mask.EditMask = "n2"
        Me.ritTotalFacturaD.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritTotalFacturaD.Name = "ritTotalFacturaD"
        '
        'xtcPestañas
        '
        Me.xtcPestañas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xtcPestañas.Location = New System.Drawing.Point(0, 0)
        Me.xtcPestañas.Name = "xtcPestañas"
        Me.xtcPestañas.SelectedTabPage = Me.XtraTabPage1
        Me.xtcPestañas.Size = New System.Drawing.Size(1137, 499)
        Me.xtcPestañas.TabIndex = 0
        Me.xtcPestañas.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.AutoScroll = True
        Me.XtraTabPage1.Controls.Add(Me.gcRegistros)
        Me.XtraTabPage1.Controls.Add(Me.group)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1131, 471)
        Me.XtraTabPage1.Text = "Consulta"
        '
        'group
        '
        Me.group.Controls.Add(Me.sbRecalcularCP)
        Me.group.Controls.Add(Me.sbConsulta)
        Me.group.Controls.Add(Me.sbDescontabilizar)
        Me.group.Controls.Add(Me.sbContabilizar)
        Me.group.Controls.Add(Me.sbSalir)
        Me.group.Controls.Add(Me.sbImprimir)
        Me.group.Controls.Add(Me.sbCargar)
        Me.group.Controls.Add(Me.LabelControl2)
        Me.group.Controls.Add(Me.deFf)
        Me.group.Controls.Add(Me.LabelControl1)
        Me.group.Controls.Add(Me.deFi)
        Me.group.Dock = System.Windows.Forms.DockStyle.Top
        Me.group.Location = New System.Drawing.Point(0, 0)
        Me.group.Name = "group"
        Me.group.Size = New System.Drawing.Size(1131, 115)
        Me.group.TabIndex = 0
        Me.group.Text = "Buscar por rango de Fechas"
        '
        'sbRecalcularCP
        '
        Me.sbRecalcularCP.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbRecalcularCP.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbRecalcularCP.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbRecalcularCP.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbRecalcularCP.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbRecalcularCP.Appearance.Options.UseBackColor = True
        Me.sbRecalcularCP.Appearance.Options.UseFont = True
        Me.sbRecalcularCP.Appearance.Options.UseForeColor = True
        Me.sbRecalcularCP.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbRecalcularCP.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbRecalcularCP.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbRecalcularCP.AppearanceHovered.Options.UseBackColor = True
        Me.sbRecalcularCP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbRecalcularCP.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbRecalcularCP.ImageOptions.Image = CType(resources.GetObject("sbRecalcularCP.ImageOptions.Image"), System.Drawing.Image)
        Me.sbRecalcularCP.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbRecalcularCP.Location = New System.Drawing.Point(455, 69)
        Me.sbRecalcularCP.Name = "sbRecalcularCP"
        Me.sbRecalcularCP.Size = New System.Drawing.Size(289, 37)
        Me.sbRecalcularCP.TabIndex = 94
        Me.sbRecalcularCP.Text = "Recalcular Costo Promedio"
        '
        'sbConsulta
        '
        Me.sbConsulta.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbConsulta.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbConsulta.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbConsulta.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbConsulta.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbConsulta.Appearance.Options.UseBackColor = True
        Me.sbConsulta.Appearance.Options.UseFont = True
        Me.sbConsulta.Appearance.Options.UseForeColor = True
        Me.sbConsulta.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbConsulta.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbConsulta.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbConsulta.AppearanceHovered.Options.UseBackColor = True
        Me.sbConsulta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbConsulta.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbConsulta.ImageOptions.Image = CType(resources.GetObject("sbConsulta.ImageOptions.Image"), System.Drawing.Image)
        Me.sbConsulta.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbConsulta.Location = New System.Drawing.Point(859, 26)
        Me.sbConsulta.Name = "sbConsulta"
        Me.sbConsulta.Size = New System.Drawing.Size(115, 37)
        Me.sbConsulta.TabIndex = 93
        Me.sbConsulta.Text = "Consulta"
        '
        'sbDescontabilizar
        '
        Me.sbDescontabilizar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbDescontabilizar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbDescontabilizar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbDescontabilizar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbDescontabilizar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbDescontabilizar.Appearance.Options.UseBackColor = True
        Me.sbDescontabilizar.Appearance.Options.UseFont = True
        Me.sbDescontabilizar.Appearance.Options.UseForeColor = True
        Me.sbDescontabilizar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbDescontabilizar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbDescontabilizar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbDescontabilizar.AppearanceHovered.Options.UseBackColor = True
        Me.sbDescontabilizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbDescontabilizar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbDescontabilizar.ImageOptions.Image = CType(resources.GetObject("sbDescontabilizar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbDescontabilizar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbDescontabilizar.Location = New System.Drawing.Point(592, 26)
        Me.sbDescontabilizar.Name = "sbDescontabilizar"
        Me.sbDescontabilizar.Size = New System.Drawing.Size(152, 37)
        Me.sbDescontabilizar.TabIndex = 92
        Me.sbDescontabilizar.Text = "Descontabilizar"
        '
        'sbContabilizar
        '
        Me.sbContabilizar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbContabilizar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbContabilizar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbContabilizar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbContabilizar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbContabilizar.Appearance.Options.UseBackColor = True
        Me.sbContabilizar.Appearance.Options.UseFont = True
        Me.sbContabilizar.Appearance.Options.UseForeColor = True
        Me.sbContabilizar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbContabilizar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbContabilizar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbContabilizar.AppearanceHovered.Options.UseBackColor = True
        Me.sbContabilizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbContabilizar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbContabilizar.ImageOptions.Image = CType(resources.GetObject("sbContabilizar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbContabilizar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbContabilizar.Location = New System.Drawing.Point(455, 26)
        Me.sbContabilizar.Name = "sbContabilizar"
        Me.sbContabilizar.Size = New System.Drawing.Size(131, 37)
        Me.sbContabilizar.TabIndex = 91
        Me.sbContabilizar.Text = "Contabilizar"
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
        Me.sbSalir.Location = New System.Drawing.Point(980, 26)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(122, 37)
        Me.sbSalir.TabIndex = 90
        Me.sbSalir.Text = "Regresar"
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
        Me.sbImprimir.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbImprimir.AppearanceHovered.Options.UseBackColor = True
        Me.sbImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbImprimir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbImprimir.ImageOptions.Image = CType(resources.GetObject("sbImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.sbImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbImprimir.Location = New System.Drawing.Point(750, 26)
        Me.sbImprimir.Name = "sbImprimir"
        Me.sbImprimir.Size = New System.Drawing.Size(103, 37)
        Me.sbImprimir.TabIndex = 88
        Me.sbImprimir.Text = "Imprimir"
        '
        'sbCargar
        '
        Me.sbCargar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCargar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCargar.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbCargar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbCargar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCargar.Appearance.Options.UseBackColor = True
        Me.sbCargar.Appearance.Options.UseFont = True
        Me.sbCargar.Appearance.Options.UseForeColor = True
        Me.sbCargar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCargar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCargar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCargar.AppearanceHovered.Options.UseBackColor = True
        Me.sbCargar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCargar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbCargar.ImageOptions.Image = CType(resources.GetObject("sbCargar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCargar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCargar.Location = New System.Drawing.Point(412, 26)
        Me.sbCargar.Name = "sbCargar"
        Me.sbCargar.Size = New System.Drawing.Size(37, 37)
        Me.sbCargar.TabIndex = 87
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(221, 38)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(60, 16)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Fecha Fin:"
        '
        'deFf
        '
        Me.deFf.EditValue = Nothing
        Me.deFf.Location = New System.Drawing.Point(287, 35)
        Me.deFf.Name = "deFf"
        Me.deFf.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deFf.Properties.Appearance.Options.UseFont = True
        Me.deFf.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFf.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFf.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFf.Size = New System.Drawing.Size(110, 22)
        Me.deFf.TabIndex = 2
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(11, 38)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(73, 16)
        Me.LabelControl1.TabIndex = 1
        Me.LabelControl1.Text = "Fecha Inicio:"
        '
        'deFi
        '
        Me.deFi.EditValue = Nothing
        Me.deFi.Location = New System.Drawing.Point(90, 35)
        Me.deFi.Name = "deFi"
        Me.deFi.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deFi.Properties.Appearance.Options.UseFont = True
        Me.deFi.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFi.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFi.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFi.Size = New System.Drawing.Size(110, 22)
        Me.deFi.TabIndex = 0
        '
        'xfContabilizarFacturasCreditoCosto
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1137, 499)
        Me.ControlBox = False
        Me.Controls.Add(Me.xtcPestañas)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfContabilizarFacturasCreditoCosto"
        Me.Text = "Consulta de Facturas x Venta (Costos)"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.gvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritSubTotalC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritDescuentoC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritIVAC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritTotalFacturaC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritSubTotalD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritDescuentoD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritIVAD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritTotalFacturaD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xtcPestañas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.xtcPestañas.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.group, System.ComponentModel.ISupportInitialize).EndInit()
        Me.group.ResumeLayout(False)
        Me.group.PerformLayout()
        CType(Me.deFf.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFf.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFi.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFi.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents xtcPestañas As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents group As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFf As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFi As DevExpress.XtraEditors.DateEdit
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCargar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents ritSubTotalC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritDescuentoC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritIVAC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents sbContabilizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbDescontabilizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbConsulta As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ritTotalFacturaC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritSubTotalD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritDescuentoD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritIVAD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritTotalFacturaD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents sbRecalcularCP As DevExpress.XtraEditors.SimpleButton
End Class
