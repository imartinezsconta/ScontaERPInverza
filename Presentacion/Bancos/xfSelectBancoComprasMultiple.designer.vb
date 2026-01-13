<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfSelectBancoComprasMultiple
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfSelectBancoComprasMultiple))
        Me.glueBanco = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevBanco = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.tCuentaB = New DevExpress.XtraEditors.TextEdit()
        Me.tCuentaC = New DevExpress.XtraEditors.TextEdit()
        Me.tMoneda = New DevExpress.XtraEditors.TextEdit()
        Me.sbDesmarcarTodo = New DevExpress.XtraEditors.SimpleButton()
        Me.sbMarcarTodo = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCargarFacturas = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCargarFacturasRet = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.teNumRetencion = New DevExpress.XtraEditors.TextEdit()
        Me.sbGuardarRet = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.glueRetencion = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevRetencion = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.sbAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.gcRegistros = New DevExpress.XtraGrid.GridControl()
        Me.gvRegistros = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ritgTotalCordobas = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritTotalDolares = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritPagoActualC = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.ritPagoActualD = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.riglueCentroCosto = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevCentroCosto = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcValores = New DevExpress.XtraEditors.GroupControl()
        Me.ceCajaChicabanco = New DevExpress.XtraEditors.CheckEdit()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.glueCatEncargado = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCatEncargado = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcPagar = New DevExpress.XtraEditors.GroupControl()
        Me.gcRetenciones = New DevExpress.XtraEditors.GroupControl()
        Me.tBeneficiario = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.lbTransaccion = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl17 = New DevExpress.XtraEditors.LabelControl()
        Me.tTCP = New DevExpress.XtraEditors.TextEdit()
        Me.deFecha = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl()
        Me.tTC = New DevExpress.XtraEditors.TextEdit()
        CType(Me.glueBanco.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevBanco, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tCuentaB.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tCuentaC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tMoneda.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teNumRetencion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueRetencion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevRetencion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritgTotalCordobas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritTotalDolares, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritPagoActualC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ritPagoActualD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueCentroCosto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevCentroCosto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcValores, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcValores.SuspendLayout()
        CType(Me.ceCajaChicabanco.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCatEncargado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCatEncargado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcPagar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcPagar.SuspendLayout()
        CType(Me.gcRetenciones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcRetenciones.SuspendLayout()
        CType(Me.tBeneficiario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tTCP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'glueBanco
        '
        Me.glueBanco.Location = New System.Drawing.Point(5, 75)
        Me.glueBanco.Name = "glueBanco"
        Me.glueBanco.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueBanco.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueBanco.Properties.Appearance.Options.UseFont = True
        Me.glueBanco.Properties.Appearance.Options.UseForeColor = True
        Me.glueBanco.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueBanco.Properties.PopupView = Me.gluevBanco
        Me.glueBanco.Size = New System.Drawing.Size(456, 22)
        Me.glueBanco.TabIndex = 1
        '
        'gluevBanco
        '
        Me.gluevBanco.Appearance.Row.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gluevBanco.Appearance.Row.Options.UseFont = True
        Me.gluevBanco.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevBanco.Name = "gluevBanco"
        Me.gluevBanco.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevBanco.OptionsView.ShowGroupPanel = False
        '
        'tCuentaB
        '
        Me.tCuentaB.Location = New System.Drawing.Point(4, 103)
        Me.tCuentaB.Name = "tCuentaB"
        Me.tCuentaB.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCuentaB.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tCuentaB.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tCuentaB.Properties.Appearance.Options.UseBackColor = True
        Me.tCuentaB.Properties.Appearance.Options.UseFont = True
        Me.tCuentaB.Properties.Appearance.Options.UseForeColor = True
        Me.tCuentaB.Properties.ReadOnly = True
        Me.tCuentaB.Size = New System.Drawing.Size(457, 22)
        Me.tCuentaB.TabIndex = 2
        '
        'tCuentaC
        '
        Me.tCuentaC.Location = New System.Drawing.Point(5, 130)
        Me.tCuentaC.Name = "tCuentaC"
        Me.tCuentaC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCuentaC.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tCuentaC.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tCuentaC.Properties.Appearance.Options.UseBackColor = True
        Me.tCuentaC.Properties.Appearance.Options.UseFont = True
        Me.tCuentaC.Properties.Appearance.Options.UseForeColor = True
        Me.tCuentaC.Properties.ReadOnly = True
        Me.tCuentaC.Size = New System.Drawing.Size(456, 22)
        Me.tCuentaC.TabIndex = 3
        '
        'tMoneda
        '
        Me.tMoneda.Location = New System.Drawing.Point(5, 158)
        Me.tMoneda.Name = "tMoneda"
        Me.tMoneda.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tMoneda.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tMoneda.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tMoneda.Properties.Appearance.Options.UseBackColor = True
        Me.tMoneda.Properties.Appearance.Options.UseFont = True
        Me.tMoneda.Properties.Appearance.Options.UseForeColor = True
        Me.tMoneda.Properties.ReadOnly = True
        Me.tMoneda.Size = New System.Drawing.Size(259, 22)
        Me.tMoneda.TabIndex = 4
        '
        'sbDesmarcarTodo
        '
        Me.sbDesmarcarTodo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbDesmarcarTodo.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbDesmarcarTodo.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbDesmarcarTodo.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbDesmarcarTodo.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbDesmarcarTodo.Appearance.Options.UseBackColor = True
        Me.sbDesmarcarTodo.Appearance.Options.UseFont = True
        Me.sbDesmarcarTodo.Appearance.Options.UseForeColor = True
        Me.sbDesmarcarTodo.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbDesmarcarTodo.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbDesmarcarTodo.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbDesmarcarTodo.AppearanceHovered.Options.UseBackColor = True
        Me.sbDesmarcarTodo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbDesmarcarTodo.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbDesmarcarTodo.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.hidedetail_32x32
        Me.sbDesmarcarTodo.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbDesmarcarTodo.Location = New System.Drawing.Point(1129, 154)
        Me.sbDesmarcarTodo.Name = "sbDesmarcarTodo"
        Me.sbDesmarcarTodo.Size = New System.Drawing.Size(126, 30)
        Me.sbDesmarcarTodo.TabIndex = 17
        Me.sbDesmarcarTodo.Text = "Limpiar Pago"
        '
        'sbMarcarTodo
        '
        Me.sbMarcarTodo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbMarcarTodo.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbMarcarTodo.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbMarcarTodo.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbMarcarTodo.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbMarcarTodo.Appearance.Options.UseBackColor = True
        Me.sbMarcarTodo.Appearance.Options.UseFont = True
        Me.sbMarcarTodo.Appearance.Options.UseForeColor = True
        Me.sbMarcarTodo.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbMarcarTodo.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbMarcarTodo.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbMarcarTodo.AppearanceHovered.Options.UseBackColor = True
        Me.sbMarcarTodo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbMarcarTodo.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbMarcarTodo.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.grouprows_32x32
        Me.sbMarcarTodo.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbMarcarTodo.Location = New System.Drawing.Point(997, 154)
        Me.sbMarcarTodo.Name = "sbMarcarTodo"
        Me.sbMarcarTodo.Size = New System.Drawing.Size(126, 30)
        Me.sbMarcarTodo.TabIndex = 16
        Me.sbMarcarTodo.Text = "Calcular Pago"
        '
        'sbCargarFacturas
        '
        Me.sbCargarFacturas.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCargarFacturas.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCargarFacturas.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbCargarFacturas.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbCargarFacturas.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCargarFacturas.Appearance.Options.UseBackColor = True
        Me.sbCargarFacturas.Appearance.Options.UseFont = True
        Me.sbCargarFacturas.Appearance.Options.UseForeColor = True
        Me.sbCargarFacturas.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCargarFacturas.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCargarFacturas.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCargarFacturas.AppearanceHovered.Options.UseBackColor = True
        Me.sbCargarFacturas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCargarFacturas.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbCargarFacturas.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.adateoccurring_32x32
        Me.sbCargarFacturas.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCargarFacturas.Location = New System.Drawing.Point(5, 22)
        Me.sbCargarFacturas.Name = "sbCargarFacturas"
        Me.sbCargarFacturas.Size = New System.Drawing.Size(167, 31)
        Me.sbCargarFacturas.TabIndex = 15
        Me.sbCargarFacturas.Text = "Ver Facturas a Pagar"
        '
        'sbCargarFacturasRet
        '
        Me.sbCargarFacturasRet.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCargarFacturasRet.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCargarFacturasRet.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbCargarFacturasRet.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbCargarFacturasRet.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCargarFacturasRet.Appearance.Options.UseBackColor = True
        Me.sbCargarFacturasRet.Appearance.Options.UseFont = True
        Me.sbCargarFacturasRet.Appearance.Options.UseForeColor = True
        Me.sbCargarFacturasRet.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbCargarFacturasRet.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbCargarFacturasRet.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbCargarFacturasRet.AppearanceHovered.Options.UseBackColor = True
        Me.sbCargarFacturasRet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbCargarFacturasRet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbCargarFacturasRet.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.adateoccurring_32x32
        Me.sbCargarFacturasRet.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCargarFacturasRet.Location = New System.Drawing.Point(5, 22)
        Me.sbCargarFacturasRet.Name = "sbCargarFacturasRet"
        Me.sbCargarFacturasRet.Size = New System.Drawing.Size(181, 31)
        Me.sbCargarFacturasRet.TabIndex = 14
        Me.sbCargarFacturasRet.Text = "Ver Facturas a Retener"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(861, 134)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(93, 15)
        Me.LabelControl3.TabIndex = 9
        Me.LabelControl3.Text = "N° de Retención:"
        '
        'teNumRetencion
        '
        Me.teNumRetencion.Location = New System.Drawing.Point(1006, 127)
        Me.teNumRetencion.Name = "teNumRetencion"
        Me.teNumRetencion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teNumRetencion.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.teNumRetencion.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.teNumRetencion.Properties.Appearance.Options.UseBackColor = True
        Me.teNumRetencion.Properties.Appearance.Options.UseFont = True
        Me.teNumRetencion.Properties.Appearance.Options.UseForeColor = True
        Me.teNumRetencion.Properties.Appearance.Options.UseTextOptions = True
        Me.teNumRetencion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teNumRetencion.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teNumRetencion.Size = New System.Drawing.Size(192, 22)
        Me.teNumRetencion.TabIndex = 10
        '
        'sbGuardarRet
        '
        Me.sbGuardarRet.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbGuardarRet.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbGuardarRet.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbGuardarRet.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbGuardarRet.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbGuardarRet.Appearance.Options.UseBackColor = True
        Me.sbGuardarRet.Appearance.Options.UseFont = True
        Me.sbGuardarRet.Appearance.Options.UseForeColor = True
        Me.sbGuardarRet.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbGuardarRet.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbGuardarRet.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbGuardarRet.AppearanceHovered.Options.UseBackColor = True
        Me.sbGuardarRet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbGuardarRet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.sbGuardarRet.Enabled = False
        'Me.sbGuardarRet.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.exportmodeldifferences_32x322
        Me.sbGuardarRet.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbGuardarRet.Location = New System.Drawing.Point(5, 58)
        Me.sbGuardarRet.Name = "sbGuardarRet"
        Me.sbGuardarRet.Size = New System.Drawing.Size(181, 30)
        Me.sbGuardarRet.TabIndex = 12
        Me.sbGuardarRet.Text = "RETENER"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(858, 109)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(139, 15)
        Me.LabelControl2.TabIndex = 7
        Me.LabelControl2.Text = "Seleccione la Retención:"
        '
        'glueRetencion
        '
        Me.glueRetencion.Enabled = False
        Me.glueRetencion.Location = New System.Drawing.Point(1006, 101)
        Me.glueRetencion.Name = "glueRetencion"
        Me.glueRetencion.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.glueRetencion.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueRetencion.Properties.Appearance.Options.UseFont = True
        Me.glueRetencion.Properties.Appearance.Options.UseForeColor = True
        Me.glueRetencion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueRetencion.Properties.PopupView = Me.gluevRetencion
        Me.glueRetencion.Size = New System.Drawing.Size(192, 22)
        Me.glueRetencion.TabIndex = 8
        '
        'gluevRetencion
        '
        Me.gluevRetencion.Appearance.Row.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gluevRetencion.Appearance.Row.Options.UseFont = True
        Me.gluevRetencion.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevRetencion.Name = "gluevRetencion"
        Me.gluevRetencion.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevRetencion.OptionsView.ShowAutoFilterRow = True
        Me.gluevRetencion.OptionsView.ShowGroupPanel = False
        '
        'sbAceptar
        '
        Me.sbAceptar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbAceptar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbAceptar.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbAceptar.Appearance.ForeColor = System.Drawing.Color.White
        Me.sbAceptar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbAceptar.Appearance.Options.UseBackColor = True
        Me.sbAceptar.Appearance.Options.UseFont = True
        Me.sbAceptar.Appearance.Options.UseForeColor = True
        Me.sbAceptar.AppearanceHovered.BackColor = System.Drawing.Color.SteelBlue
        Me.sbAceptar.AppearanceHovered.BackColor2 = System.Drawing.Color.LightSteelBlue
        Me.sbAceptar.AppearanceHovered.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.sbAceptar.AppearanceHovered.Options.UseBackColor = True
        Me.sbAceptar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.sbAceptar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        'Me.sbAceptar.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.exportmodeldifferences_32x322
        Me.sbAceptar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbAceptar.Location = New System.Drawing.Point(5, 58)
        Me.sbAceptar.Name = "sbAceptar"
        Me.sbAceptar.Size = New System.Drawing.Size(167, 30)
        Me.sbAceptar.TabIndex = 11
        Me.sbAceptar.Text = "PAGAR"
        '
        'sbSalir
        '
        Me.sbSalir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbSalir.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.sbSalir.Location = New System.Drawing.Point(865, 154)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(126, 30)
        Me.sbSalir.TabIndex = 13
        Me.sbSalir.Text = "REGRESAR"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(4, 54)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(114, 15)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Elija Banco y Cuenta"
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.Controls.Add(Me.gcRegistros)
        Me.GroupControl2.Controls.Add(Me.gcValores)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1269, 563)
        Me.GroupControl2.TabIndex = 1
        Me.GroupControl2.Text = "Detalle de Facturas de Compras x Pagar"
        '
        'gcRegistros
        '
        Me.gcRegistros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcRegistros.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.gcRegistros.Location = New System.Drawing.Point(2, 221)
        Me.gcRegistros.MainView = Me.gvRegistros
        Me.gcRegistros.Name = "gcRegistros"
        Me.gcRegistros.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ritgTotalCordobas, Me.ritTotalDolares, Me.ritPagoActualC, Me.ritPagoActualD, Me.riglueCentroCosto})
        Me.gcRegistros.Size = New System.Drawing.Size(1265, 340)
        Me.gcRegistros.TabIndex = 1
        Me.gcRegistros.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRegistros})
        '
        'gvRegistros
        '
        Me.gvRegistros.Appearance.ColumnFilterButton.Font = New System.Drawing.Font("Cambria", 6.0!)
        Me.gvRegistros.Appearance.ColumnFilterButton.Options.UseFont = True
        Me.gvRegistros.Appearance.FooterPanel.Font = New System.Drawing.Font("Cambria", 8.0!)
        Me.gvRegistros.Appearance.FooterPanel.Options.UseFont = True
        Me.gvRegistros.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvRegistros.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvRegistros.Appearance.Row.Font = New System.Drawing.Font("Cambria", 8.0!)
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
        Me.gvRegistros.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.Click
        Me.gvRegistros.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvRegistros.OptionsSelection.MultiSelect = True
        Me.gvRegistros.OptionsView.ColumnAutoWidth = False
        Me.gvRegistros.OptionsView.ShowAutoFilterRow = True
        Me.gvRegistros.OptionsView.ShowFooter = True
        Me.gvRegistros.OptionsView.ShowGroupPanel = False
        '
        'ritgTotalCordobas
        '
        Me.ritgTotalCordobas.AllowMouseWheel = False
        Me.ritgTotalCordobas.AutoHeight = False
        Me.ritgTotalCordobas.DisplayFormat.FormatString = "n2"
        Me.ritgTotalCordobas.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritgTotalCordobas.EditFormat.FormatString = "n2"
        Me.ritgTotalCordobas.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritgTotalCordobas.Mask.EditMask = "n2"
        Me.ritgTotalCordobas.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritgTotalCordobas.Name = "ritgTotalCordobas"
        '
        'ritTotalDolares
        '
        Me.ritTotalDolares.AllowMouseWheel = False
        Me.ritTotalDolares.AutoHeight = False
        Me.ritTotalDolares.DisplayFormat.FormatString = "n2"
        Me.ritTotalDolares.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritTotalDolares.EditFormat.FormatString = "n2"
        Me.ritTotalDolares.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.ritTotalDolares.Mask.EditMask = "n2"
        Me.ritTotalDolares.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.ritTotalDolares.Name = "ritTotalDolares"
        '
        'ritPagoActualC
        '
        Me.ritPagoActualC.AllowMouseWheel = False
        Me.ritPagoActualC.AutoHeight = False
        Me.ritPagoActualC.Name = "ritPagoActualC"
        '
        'ritPagoActualD
        '
        Me.ritPagoActualD.AllowMouseWheel = False
        Me.ritPagoActualD.AutoHeight = False
        Me.ritPagoActualD.Name = "ritPagoActualD"
        '
        'riglueCentroCosto
        '
        Me.riglueCentroCosto.AutoHeight = False
        Me.riglueCentroCosto.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.riglueCentroCosto.Name = "riglueCentroCosto"
        Me.riglueCentroCosto.PopupView = Me.rigluevCentroCosto
        '
        'rigluevCentroCosto
        '
        Me.rigluevCentroCosto.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.rigluevCentroCosto.Name = "rigluevCentroCosto"
        Me.rigluevCentroCosto.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.rigluevCentroCosto.OptionsView.ShowAutoFilterRow = True
        Me.rigluevCentroCosto.OptionsView.ShowGroupPanel = False
        '
        'gcValores
        '
        Me.gcValores.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcValores.AppearanceCaption.Options.UseFont = True
        Me.gcValores.Controls.Add(Me.ceCajaChicabanco)
        Me.gcValores.Controls.Add(Me.LabelControl5)
        Me.gcValores.Controls.Add(Me.glueCatEncargado)
        Me.gcValores.Controls.Add(Me.gcPagar)
        Me.gcValores.Controls.Add(Me.gcRetenciones)
        Me.gcValores.Controls.Add(Me.LabelControl3)
        Me.gcValores.Controls.Add(Me.sbSalir)
        Me.gcValores.Controls.Add(Me.sbDesmarcarTodo)
        Me.gcValores.Controls.Add(Me.teNumRetencion)
        Me.gcValores.Controls.Add(Me.tMoneda)
        Me.gcValores.Controls.Add(Me.LabelControl1)
        Me.gcValores.Controls.Add(Me.tCuentaC)
        Me.gcValores.Controls.Add(Me.tCuentaB)
        Me.gcValores.Controls.Add(Me.tBeneficiario)
        Me.gcValores.Controls.Add(Me.glueBanco)
        Me.gcValores.Controls.Add(Me.sbMarcarTodo)
        Me.gcValores.Controls.Add(Me.glueRetencion)
        Me.gcValores.Controls.Add(Me.LabelControl2)
        Me.gcValores.Controls.Add(Me.LabelControl4)
        Me.gcValores.Controls.Add(Me.lbTransaccion)
        Me.gcValores.Controls.Add(Me.LabelControl11)
        Me.gcValores.Controls.Add(Me.LabelControl17)
        Me.gcValores.Controls.Add(Me.tTCP)
        Me.gcValores.Controls.Add(Me.deFecha)
        Me.gcValores.Controls.Add(Me.LabelControl20)
        Me.gcValores.Controls.Add(Me.tTC)
        Me.gcValores.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcValores.Location = New System.Drawing.Point(2, 21)
        Me.gcValores.Name = "gcValores"
        Me.gcValores.Size = New System.Drawing.Size(1265, 200)
        Me.gcValores.TabIndex = 0
        Me.gcValores.Text = "Valor de la Transacción"
        '
        'ceCajaChicabanco
        '
        Me.ceCajaChicabanco.Enabled = False
        Me.ceCajaChicabanco.Location = New System.Drawing.Point(5, 30)
        Me.ceCajaChicabanco.Name = "ceCajaChicabanco"
        Me.ceCajaChicabanco.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.ceCajaChicabanco.Properties.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.ceCajaChicabanco.Properties.Appearance.Options.UseFont = True
        Me.ceCajaChicabanco.Properties.Appearance.Options.UseForeColor = True
        Me.ceCajaChicabanco.Properties.Caption = "Vacío = Sin Caja Chica - Marcado = Con Caja Chica"
        Me.ceCajaChicabanco.Size = New System.Drawing.Size(456, 19)
        Me.ceCajaChicabanco.TabIndex = 82
        Me.ceCajaChicabanco.Visible = False
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(473, 24)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(67, 15)
        Me.LabelControl5.TabIndex = 69
        Me.LabelControl5.Text = "Encargado: "
        Me.LabelControl5.Visible = False
        '
        'glueCatEncargado
        '
        Me.glueCatEncargado.Location = New System.Drawing.Point(554, 21)
        Me.glueCatEncargado.Name = "glueCatEncargado"
        Me.glueCatEncargado.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueCatEncargado.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueCatEncargado.Properties.Appearance.Options.UseFont = True
        Me.glueCatEncargado.Properties.Appearance.Options.UseForeColor = True
        Me.glueCatEncargado.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCatEncargado.Properties.PopupView = Me.gluevCatEncargado
        Me.glueCatEncargado.Size = New System.Drawing.Size(644, 22)
        Me.glueCatEncargado.TabIndex = 68
        Me.glueCatEncargado.Visible = False
        '
        'gluevCatEncargado
        '
        Me.gluevCatEncargado.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCatEncargado.Name = "gluevCatEncargado"
        Me.gluevCatEncargado.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCatEncargado.OptionsView.ShowAutoFilterRow = True
        Me.gluevCatEncargado.OptionsView.ShowGroupPanel = False
        '
        'gcPagar
        '
        Me.gcPagar.AppearanceCaption.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.gcPagar.AppearanceCaption.Options.UseFont = True
        Me.gcPagar.Controls.Add(Me.sbCargarFacturas)
        Me.gcPagar.Controls.Add(Me.sbAceptar)
        Me.gcPagar.GroupStyle = DevExpress.Utils.GroupStyle.Card
        Me.gcPagar.Location = New System.Drawing.Point(671, 96)
        Me.gcPagar.Name = "gcPagar"
        Me.gcPagar.Size = New System.Drawing.Size(177, 94)
        Me.gcPagar.TabIndex = 52
        Me.gcPagar.Text = "Registros para Pagar"
        '
        'gcRetenciones
        '
        Me.gcRetenciones.AppearanceCaption.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.gcRetenciones.AppearanceCaption.Options.UseFont = True
        Me.gcRetenciones.Controls.Add(Me.sbCargarFacturasRet)
        Me.gcRetenciones.Controls.Add(Me.sbGuardarRet)
        Me.gcRetenciones.GroupStyle = DevExpress.Utils.GroupStyle.Card
        Me.gcRetenciones.Location = New System.Drawing.Point(473, 96)
        Me.gcRetenciones.Name = "gcRetenciones"
        Me.gcRetenciones.Size = New System.Drawing.Size(192, 94)
        Me.gcRetenciones.TabIndex = 51
        Me.gcRetenciones.Text = "Registros para Retener"
        '
        'tBeneficiario
        '
        Me.tBeneficiario.EditValue = ""
        Me.tBeneficiario.Location = New System.Drawing.Point(554, 71)
        Me.tBeneficiario.Name = "tBeneficiario"
        Me.tBeneficiario.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tBeneficiario.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tBeneficiario.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.tBeneficiario.Properties.Appearance.Options.UseBackColor = True
        Me.tBeneficiario.Properties.Appearance.Options.UseFont = True
        Me.tBeneficiario.Properties.Appearance.Options.UseForeColor = True
        Me.tBeneficiario.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tBeneficiario.Size = New System.Drawing.Size(294, 22)
        Me.tBeneficiario.TabIndex = 50
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
        Me.LabelControl4.Location = New System.Drawing.Point(474, 75)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(78, 15)
        Me.LabelControl4.TabIndex = 49
        Me.LabelControl4.Text = "Beneficiario:"
        '
        'lbTransaccion
        '
        Me.lbTransaccion.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTransaccion.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.lbTransaccion.Appearance.Options.UseFont = True
        Me.lbTransaccion.Appearance.Options.UseForeColor = True
        Me.lbTransaccion.Location = New System.Drawing.Point(657, 49)
        Me.lbTransaccion.Name = "lbTransaccion"
        Me.lbTransaccion.Size = New System.Drawing.Size(48, 15)
        Me.lbTransaccion.TabIndex = 2
        Me.lbTransaccion.Text = "ROTULO"
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Appearance.Options.UseForeColor = True
        Me.LabelControl11.Location = New System.Drawing.Point(857, 82)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(68, 15)
        Me.LabelControl11.TabIndex = 5
        Me.LabelControl11.Text = "TC Paralelo:"
        '
        'LabelControl17
        '
        Me.LabelControl17.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl17.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl17.Appearance.Options.UseFont = True
        Me.LabelControl17.Appearance.Options.UseForeColor = True
        Me.LabelControl17.Location = New System.Drawing.Point(474, 50)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(40, 15)
        Me.LabelControl17.TabIndex = 0
        Me.LabelControl17.Text = "Fecha: "
        '
        'tTCP
        '
        Me.tTCP.Location = New System.Drawing.Point(1006, 73)
        Me.tTCP.Name = "tTCP"
        Me.tTCP.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tTCP.Properties.Appearance.Options.UseFont = True
        Me.tTCP.Properties.Appearance.Options.UseTextOptions = True
        Me.tTCP.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tTCP.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tTCP.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tTCP.Properties.DisplayFormat.FormatString = "n8"
        Me.tTCP.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.tTCP.Properties.EditFormat.FormatString = "n8"
        Me.tTCP.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.tTCP.Properties.Mask.EditMask = "n8"
        Me.tTCP.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tTCP.Size = New System.Drawing.Size(192, 22)
        Me.tTCP.TabIndex = 6
        '
        'deFecha
        '
        Me.deFecha.EditValue = Nothing
        Me.deFecha.Location = New System.Drawing.Point(554, 46)
        Me.deFecha.Name = "deFecha"
        Me.deFecha.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.deFecha.Properties.Appearance.Options.UseFont = True
        Me.deFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFecha.Size = New System.Drawing.Size(92, 22)
        Me.deFecha.TabIndex = 1
        '
        'LabelControl20
        '
        Me.LabelControl20.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl20.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl20.Appearance.Options.UseFont = True
        Me.LabelControl20.Appearance.Options.UseForeColor = True
        Me.LabelControl20.Location = New System.Drawing.Point(857, 57)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(57, 15)
        Me.LabelControl20.TabIndex = 3
        Me.LabelControl20.Text = "TC Oficial:"
        '
        'tTC
        '
        Me.tTC.Location = New System.Drawing.Point(1006, 47)
        Me.tTC.Name = "tTC"
        Me.tTC.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tTC.Properties.Appearance.Options.UseFont = True
        Me.tTC.Properties.Appearance.Options.UseTextOptions = True
        Me.tTC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tTC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tTC.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tTC.Properties.Mask.EditMask = "n4"
        Me.tTC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tTC.Properties.ReadOnly = True
        Me.tTC.Size = New System.Drawing.Size(192, 22)
        Me.tTC.TabIndex = 4
        '
        'xfSelectBancoComprasMultiple
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1269, 563)
        Me.Controls.Add(Me.GroupControl2)
        Me.Name = "xfSelectBancoComprasMultiple"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Seleccionar banco y cuenta para Elaborar Cheque x Pago "
        Me.TopMost = True
        CType(Me.glueBanco.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevBanco, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCuentaB.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCuentaC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tMoneda.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teNumRetencion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueRetencion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevRetencion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.gcRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRegistros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritgTotalCordobas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritTotalDolares, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritPagoActualC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ritPagoActualD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueCentroCosto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevCentroCosto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcValores, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcValores.ResumeLayout(False)
        Me.gcValores.PerformLayout()
        CType(Me.ceCajaChicabanco.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCatEncargado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCatEncargado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcPagar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcPagar.ResumeLayout(False)
        CType(Me.gcRetenciones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcRetenciones.ResumeLayout(False)
        CType(Me.tBeneficiario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tTCP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents glueBanco As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevBanco As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents tCuentaB As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tCuentaC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tMoneda As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcValores As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl17 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tTCP As DevExpress.XtraEditors.TextEdit
    Friend WithEvents deFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tTC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents gcRegistros As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvRegistros As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ritgTotalCordobas As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritTotalDolares As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritPagoActualC As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents ritPagoActualD As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueRetencion As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevRetencion As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lbTransaccion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbGuardarRet As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teNumRetencion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tBeneficiario As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbCargarFacturasRet As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCargarFacturas As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbDesmarcarTodo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbMarcarTodo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcRetenciones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcPagar As DevExpress.XtraEditors.GroupControl
    Friend WithEvents riglueCentroCosto As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevCentroCosto As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueCatEncargado As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCatEncargado As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ceCajaChicabanco As DevExpress.XtraEditors.CheckEdit
End Class
