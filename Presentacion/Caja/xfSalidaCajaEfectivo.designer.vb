<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfSalidaCajaEfectivo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfSalidaCajaEfectivo))
        Me.glueBanco = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevBanco = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.tCuentaB = New DevExpress.XtraEditors.TextEdit()
        Me.tCuentaC = New DevExpress.XtraEditors.TextEdit()
        Me.tMoneda = New DevExpress.XtraEditors.TextEdit()
        Me.sbCargarFacturas = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.teReferencia = New DevExpress.XtraEditors.TextEdit()
        Me.sbAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.gcValores = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl15 = New DevExpress.XtraEditors.LabelControl()
        Me.teMontoPagarD = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl()
        Me.teMontoOriginalC = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl()
        Me.teMontoPagarC = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.teMontoOriginalD = New DevExpress.XtraEditors.TextEdit()
        Me.glueCaja = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevCaja = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.glueFormaPago = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevFormaPago = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.gcPagar = New DevExpress.XtraEditors.GroupControl()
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
        CType(Me.teReferencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.gcValores, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcValores.SuspendLayout()
        CType(Me.teMontoPagarD.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teMontoOriginalC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teMontoPagarC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teMontoOriginalD.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueCaja.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevCaja, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueFormaPago.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevFormaPago, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcPagar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcPagar.SuspendLayout()
        CType(Me.tBeneficiario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tTCP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tTC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'glueBanco
        '
        Me.glueBanco.Location = New System.Drawing.Point(5, 48)
        Me.glueBanco.Name = "glueBanco"
        Me.glueBanco.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueBanco.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueBanco.Properties.Appearance.Options.UseFont = True
        Me.glueBanco.Properties.Appearance.Options.UseForeColor = True
        Me.glueBanco.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueBanco.Properties.PopupView = Me.gluevBanco
        Me.glueBanco.Size = New System.Drawing.Size(298, 22)
        Me.glueBanco.TabIndex = 9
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
        Me.tCuentaB.Location = New System.Drawing.Point(5, 74)
        Me.tCuentaB.Name = "tCuentaB"
        Me.tCuentaB.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCuentaB.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tCuentaB.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tCuentaB.Properties.Appearance.Options.UseBackColor = True
        Me.tCuentaB.Properties.Appearance.Options.UseFont = True
        Me.tCuentaB.Properties.Appearance.Options.UseForeColor = True
        Me.tCuentaB.Properties.ReadOnly = True
        Me.tCuentaB.Size = New System.Drawing.Size(298, 22)
        Me.tCuentaB.TabIndex = 10
        '
        'tCuentaC
        '
        Me.tCuentaC.Location = New System.Drawing.Point(5, 101)
        Me.tCuentaC.Name = "tCuentaC"
        Me.tCuentaC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCuentaC.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tCuentaC.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tCuentaC.Properties.Appearance.Options.UseBackColor = True
        Me.tCuentaC.Properties.Appearance.Options.UseFont = True
        Me.tCuentaC.Properties.Appearance.Options.UseForeColor = True
        Me.tCuentaC.Properties.ReadOnly = True
        Me.tCuentaC.Size = New System.Drawing.Size(298, 22)
        Me.tCuentaC.TabIndex = 11
        '
        'tMoneda
        '
        Me.tMoneda.Location = New System.Drawing.Point(5, 128)
        Me.tMoneda.Name = "tMoneda"
        Me.tMoneda.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tMoneda.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tMoneda.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tMoneda.Properties.Appearance.Options.UseBackColor = True
        Me.tMoneda.Properties.Appearance.Options.UseFont = True
        Me.tMoneda.Properties.Appearance.Options.UseForeColor = True
        Me.tMoneda.Properties.ReadOnly = True
        Me.tMoneda.Size = New System.Drawing.Size(298, 22)
        Me.tMoneda.TabIndex = 12
        '
        'sbCargarFacturas
        '
        Me.sbCargarFacturas.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbCargarFacturas.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbCargarFacturas.Appearance.Font = New System.Drawing.Font("Cambria", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.sbCargarFacturas.Location = New System.Drawing.Point(5, 7)
        Me.sbCargarFacturas.Name = "sbCargarFacturas"
        Me.sbCargarFacturas.Size = New System.Drawing.Size(139, 36)
        Me.sbCargarFacturas.TabIndex = 0
        Me.sbCargarFacturas.Text = "Obtener Valores"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(358, 104)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(80, 16)
        Me.LabelControl3.TabIndex = 33
        Me.LabelControl3.Text = "N° de Referencia:"
        '
        'teReferencia
        '
        Me.teReferencia.Location = New System.Drawing.Point(444, 104)
        Me.teReferencia.Name = "teReferencia"
        Me.teReferencia.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teReferencia.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teReferencia.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.teReferencia.Properties.Appearance.Options.UseBackColor = True
        Me.teReferencia.Properties.Appearance.Options.UseFont = True
        Me.teReferencia.Properties.Appearance.Options.UseForeColor = True
        Me.teReferencia.Properties.Appearance.Options.UseTextOptions = True
        Me.teReferencia.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teReferencia.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teReferencia.Size = New System.Drawing.Size(622, 22)
        Me.teReferencia.TabIndex = 0
        '
        'sbAceptar
        '
        Me.sbAceptar.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbAceptar.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbAceptar.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.sbAceptar.Location = New System.Drawing.Point(5, 50)
        Me.sbAceptar.Name = "sbAceptar"
        Me.sbAceptar.Size = New System.Drawing.Size(139, 35)
        Me.sbAceptar.TabIndex = 1
        Me.sbAceptar.Text = "PAGAR"
        '
        'sbSalir
        '
        Me.sbSalir.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.sbSalir.Appearance.BackColor2 = System.Drawing.Color.SteelBlue
        Me.sbSalir.Appearance.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.sbSalir.Location = New System.Drawing.Point(5, 92)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(139, 38)
        Me.sbSalir.TabIndex = 6
        Me.sbSalir.Text = "Regresar"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(5, 27)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(95, 16)
        Me.LabelControl1.TabIndex = 8
        Me.LabelControl1.Text = "Elija Banco y Cuenta"
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.Controls.Add(Me.gcValores)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1230, 283)
        Me.GroupControl2.TabIndex = 0
        Me.GroupControl2.Text = "Detalle de ROC"
        '
        'gcValores
        '
        Me.gcValores.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcValores.AppearanceCaption.Options.UseFont = True
        Me.gcValores.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.gcValores.Controls.Add(Me.LabelControl15)
        Me.gcValores.Controls.Add(Me.teMontoPagarD)
        Me.gcValores.Controls.Add(Me.LabelControl14)
        Me.gcValores.Controls.Add(Me.teMontoOriginalC)
        Me.gcValores.Controls.Add(Me.LabelControl13)
        Me.gcValores.Controls.Add(Me.teMontoPagarC)
        Me.gcValores.Controls.Add(Me.LabelControl9)
        Me.gcValores.Controls.Add(Me.teMontoOriginalD)
        Me.gcValores.Controls.Add(Me.glueCaja)
        Me.gcValores.Controls.Add(Me.LabelControl2)
        Me.gcValores.Controls.Add(Me.glueFormaPago)
        Me.gcValores.Controls.Add(Me.LabelControl5)
        Me.gcValores.Controls.Add(Me.gcPagar)
        Me.gcValores.Controls.Add(Me.LabelControl3)
        Me.gcValores.Controls.Add(Me.teReferencia)
        Me.gcValores.Controls.Add(Me.tMoneda)
        Me.gcValores.Controls.Add(Me.LabelControl1)
        Me.gcValores.Controls.Add(Me.tCuentaC)
        Me.gcValores.Controls.Add(Me.tCuentaB)
        Me.gcValores.Controls.Add(Me.tBeneficiario)
        Me.gcValores.Controls.Add(Me.glueBanco)
        Me.gcValores.Controls.Add(Me.LabelControl4)
        Me.gcValores.Controls.Add(Me.lbTransaccion)
        Me.gcValores.Controls.Add(Me.LabelControl11)
        Me.gcValores.Controls.Add(Me.LabelControl17)
        Me.gcValores.Controls.Add(Me.tTCP)
        Me.gcValores.Controls.Add(Me.deFecha)
        Me.gcValores.Controls.Add(Me.LabelControl20)
        Me.gcValores.Controls.Add(Me.tTC)
        Me.gcValores.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcValores.Location = New System.Drawing.Point(2, 23)
        Me.gcValores.Name = "gcValores"
        Me.gcValores.Size = New System.Drawing.Size(1226, 256)
        Me.gcValores.TabIndex = 1
        Me.gcValores.Text = "Valor de la Transacción"
        '
        'LabelControl15
        '
        Me.LabelControl15.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl15.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl15.Appearance.Options.UseFont = True
        Me.LabelControl15.Appearance.Options.UseForeColor = True
        Me.LabelControl15.Location = New System.Drawing.Point(894, 192)
        Me.LabelControl15.Name = "LabelControl15"
        Me.LabelControl15.Size = New System.Drawing.Size(104, 16)
        Me.LabelControl15.TabIndex = 41
        Me.LabelControl15.Text = "Monto Obtenido USD$"
        '
        'teMontoPagarD
        '
        Me.teMontoPagarD.Location = New System.Drawing.Point(894, 214)
        Me.teMontoPagarD.Name = "teMontoPagarD"
        Me.teMontoPagarD.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teMontoPagarD.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teMontoPagarD.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.teMontoPagarD.Properties.Appearance.Options.UseBackColor = True
        Me.teMontoPagarD.Properties.Appearance.Options.UseFont = True
        Me.teMontoPagarD.Properties.Appearance.Options.UseForeColor = True
        Me.teMontoPagarD.Properties.Appearance.Options.UseTextOptions = True
        Me.teMontoPagarD.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teMontoPagarD.Properties.DisplayFormat.FormatString = "n2"
        Me.teMontoPagarD.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoPagarD.Properties.EditFormat.FormatString = "n2"
        Me.teMontoPagarD.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoPagarD.Properties.Mask.EditMask = "n2"
        Me.teMontoPagarD.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teMontoPagarD.Size = New System.Drawing.Size(172, 22)
        Me.teMontoPagarD.TabIndex = 40
        '
        'LabelControl14
        '
        Me.LabelControl14.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl14.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl14.Appearance.Options.UseFont = True
        Me.LabelControl14.Appearance.Options.UseForeColor = True
        Me.LabelControl14.Location = New System.Drawing.Point(711, 139)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(90, 16)
        Me.LabelControl14.TabIndex = 39
        Me.LabelControl14.Text = "Monto Obtenido C$"
        '
        'teMontoOriginalC
        '
        Me.teMontoOriginalC.Location = New System.Drawing.Point(711, 161)
        Me.teMontoOriginalC.Name = "teMontoOriginalC"
        Me.teMontoOriginalC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teMontoOriginalC.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teMontoOriginalC.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.teMontoOriginalC.Properties.Appearance.Options.UseBackColor = True
        Me.teMontoOriginalC.Properties.Appearance.Options.UseFont = True
        Me.teMontoOriginalC.Properties.Appearance.Options.UseForeColor = True
        Me.teMontoOriginalC.Properties.Appearance.Options.UseTextOptions = True
        Me.teMontoOriginalC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teMontoOriginalC.Properties.DisplayFormat.FormatString = "n2"
        Me.teMontoOriginalC.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoOriginalC.Properties.EditFormat.FormatString = "n2"
        Me.teMontoOriginalC.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoOriginalC.Properties.Mask.EditMask = "n2"
        Me.teMontoOriginalC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teMontoOriginalC.Properties.ReadOnly = True
        Me.teMontoOriginalC.Size = New System.Drawing.Size(172, 22)
        Me.teMontoOriginalC.TabIndex = 38
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl13.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Appearance.Options.UseForeColor = True
        Me.LabelControl13.Location = New System.Drawing.Point(713, 192)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(82, 16)
        Me.LabelControl13.TabIndex = 37
        Me.LabelControl13.Text = "Monto a Pagar C$"
        '
        'teMontoPagarC
        '
        Me.teMontoPagarC.Location = New System.Drawing.Point(713, 214)
        Me.teMontoPagarC.Name = "teMontoPagarC"
        Me.teMontoPagarC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teMontoPagarC.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teMontoPagarC.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.teMontoPagarC.Properties.Appearance.Options.UseBackColor = True
        Me.teMontoPagarC.Properties.Appearance.Options.UseFont = True
        Me.teMontoPagarC.Properties.Appearance.Options.UseForeColor = True
        Me.teMontoPagarC.Properties.Appearance.Options.UseTextOptions = True
        Me.teMontoPagarC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teMontoPagarC.Properties.DisplayFormat.FormatString = "n2"
        Me.teMontoPagarC.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoPagarC.Properties.EditFormat.FormatString = "n2"
        Me.teMontoPagarC.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoPagarC.Properties.Mask.EditMask = "n2"
        Me.teMontoPagarC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teMontoPagarC.Size = New System.Drawing.Size(172, 22)
        Me.teMontoPagarC.TabIndex = 36
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Appearance.Options.UseForeColor = True
        Me.LabelControl9.Location = New System.Drawing.Point(895, 139)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(104, 16)
        Me.LabelControl9.TabIndex = 35
        Me.LabelControl9.Text = "Monto Obtenido USD$"
        '
        'teMontoOriginalD
        '
        Me.teMontoOriginalD.Location = New System.Drawing.Point(895, 161)
        Me.teMontoOriginalD.Name = "teMontoOriginalD"
        Me.teMontoOriginalD.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teMontoOriginalD.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teMontoOriginalD.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.teMontoOriginalD.Properties.Appearance.Options.UseBackColor = True
        Me.teMontoOriginalD.Properties.Appearance.Options.UseFont = True
        Me.teMontoOriginalD.Properties.Appearance.Options.UseForeColor = True
        Me.teMontoOriginalD.Properties.Appearance.Options.UseTextOptions = True
        Me.teMontoOriginalD.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teMontoOriginalD.Properties.DisplayFormat.FormatString = "n2"
        Me.teMontoOriginalD.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoOriginalD.Properties.EditFormat.FormatString = "n2"
        Me.teMontoOriginalD.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoOriginalD.Properties.Mask.EditMask = "n2"
        Me.teMontoOriginalD.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teMontoOriginalD.Properties.ReadOnly = True
        Me.teMontoOriginalD.Size = New System.Drawing.Size(172, 22)
        Me.teMontoOriginalD.TabIndex = 34
        '
        'glueCaja
        '
        Me.glueCaja.Location = New System.Drawing.Point(808, 51)
        Me.glueCaja.Name = "glueCaja"
        Me.glueCaja.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueCaja.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueCaja.Properties.Appearance.Options.UseFont = True
        Me.glueCaja.Properties.Appearance.Options.UseForeColor = True
        Me.glueCaja.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueCaja.Properties.PopupView = Me.gluevCaja
        Me.glueCaja.Size = New System.Drawing.Size(258, 22)
        Me.glueCaja.TabIndex = 20
        '
        'gluevCaja
        '
        Me.gluevCaja.Appearance.Row.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gluevCaja.Appearance.Row.Options.UseFont = True
        Me.gluevCaja.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevCaja.Name = "gluevCaja"
        Me.gluevCaja.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevCaja.OptionsView.ShowAutoFilterRow = True
        Me.gluevCaja.OptionsView.ShowGroupPanel = False
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(715, 54)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(87, 16)
        Me.LabelControl2.TabIndex = 19
        Me.LabelControl2.Text = "Seleccione la Caja:"
        '
        'glueFormaPago
        '
        Me.glueFormaPago.Location = New System.Drawing.Point(444, 76)
        Me.glueFormaPago.Name = "glueFormaPago"
        Me.glueFormaPago.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueFormaPago.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueFormaPago.Properties.Appearance.Options.UseFont = True
        Me.glueFormaPago.Properties.Appearance.Options.UseForeColor = True
        Me.glueFormaPago.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueFormaPago.Properties.PopupView = Me.gluevFormaPago
        Me.glueFormaPago.Size = New System.Drawing.Size(622, 22)
        Me.glueFormaPago.TabIndex = 22
        '
        'gluevFormaPago
        '
        Me.gluevFormaPago.Appearance.Row.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gluevFormaPago.Appearance.Row.Options.UseFont = True
        Me.gluevFormaPago.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevFormaPago.Name = "gluevFormaPago"
        Me.gluevFormaPago.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevFormaPago.OptionsView.ShowAutoFilterRow = True
        Me.gluevFormaPago.OptionsView.ShowGroupPanel = False
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(311, 79)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(127, 16)
        Me.LabelControl5.TabIndex = 21
        Me.LabelControl5.Text = "Seleccione Forma de Pago:"
        '
        'gcPagar
        '
        Me.gcPagar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.gcPagar.Controls.Add(Me.sbCargarFacturas)
        Me.gcPagar.Controls.Add(Me.sbAceptar)
        Me.gcPagar.Controls.Add(Me.sbSalir)
        Me.gcPagar.GroupStyle = DevExpress.Utils.GroupStyle.Card
        Me.gcPagar.Location = New System.Drawing.Point(1072, 6)
        Me.gcPagar.Name = "gcPagar"
        Me.gcPagar.Size = New System.Drawing.Size(149, 142)
        Me.gcPagar.TabIndex = 3
        Me.gcPagar.Text = "Enviar a Bancos"
        '
        'tBeneficiario
        '
        Me.tBeneficiario.EditValue = ""
        Me.tBeneficiario.Location = New System.Drawing.Point(444, 51)
        Me.tBeneficiario.Name = "tBeneficiario"
        Me.tBeneficiario.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tBeneficiario.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tBeneficiario.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.tBeneficiario.Properties.Appearance.Options.UseBackColor = True
        Me.tBeneficiario.Properties.Appearance.Options.UseFont = True
        Me.tBeneficiario.Properties.Appearance.Options.UseForeColor = True
        Me.tBeneficiario.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tBeneficiario.Size = New System.Drawing.Size(262, 22)
        Me.tBeneficiario.TabIndex = 16
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
        Me.LabelControl4.Location = New System.Drawing.Point(369, 54)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(69, 16)
        Me.LabelControl4.TabIndex = 15
        Me.LabelControl4.Text = "Beneficiario:"
        '
        'lbTransaccion
        '
        Me.lbTransaccion.Appearance.Font = New System.Drawing.Font("Arial Narrow", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lbTransaccion.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.lbTransaccion.Appearance.Options.UseFont = True
        Me.lbTransaccion.Appearance.Options.UseForeColor = True
        Me.lbTransaccion.Location = New System.Drawing.Point(562, 29)
        Me.lbTransaccion.Name = "lbTransaccion"
        Me.lbTransaccion.Size = New System.Drawing.Size(45, 16)
        Me.lbTransaccion.TabIndex = 2
        Me.lbTransaccion.Text = "ROTULO"
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Appearance.Options.UseForeColor = True
        Me.LabelControl11.Location = New System.Drawing.Point(928, 29)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(58, 16)
        Me.LabelControl11.TabIndex = 1
        Me.LabelControl11.Text = "TC Paralelo:"
        '
        'LabelControl17
        '
        Me.LabelControl17.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl17.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl17.Appearance.Options.UseFont = True
        Me.LabelControl17.Appearance.Options.UseForeColor = True
        Me.LabelControl17.Location = New System.Drawing.Point(369, 27)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(33, 16)
        Me.LabelControl17.TabIndex = 13
        Me.LabelControl17.Text = "Fecha: "
        '
        'tTCP
        '
        Me.tTCP.Location = New System.Drawing.Point(992, 26)
        Me.tTCP.Name = "tTCP"
        Me.tTCP.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tTCP.Properties.Appearance.Options.UseFont = True
        Me.tTCP.Properties.Appearance.Options.UseTextOptions = True
        Me.tTCP.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tTCP.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tTCP.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tTCP.Properties.Mask.EditMask = "n4"
        Me.tTCP.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tTCP.Size = New System.Drawing.Size(74, 22)
        Me.tTCP.TabIndex = 2
        '
        'deFecha
        '
        Me.deFecha.EditValue = Nothing
        Me.deFecha.Location = New System.Drawing.Point(444, 26)
        Me.deFecha.Name = "deFecha"
        Me.deFecha.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deFecha.Properties.Appearance.Options.UseFont = True
        Me.deFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Size = New System.Drawing.Size(112, 22)
        Me.deFecha.TabIndex = 14
        '
        'LabelControl20
        '
        Me.LabelControl20.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl20.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl20.Appearance.Options.UseFont = True
        Me.LabelControl20.Appearance.Options.UseForeColor = True
        Me.LabelControl20.Location = New System.Drawing.Point(790, 29)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(50, 16)
        Me.LabelControl20.TabIndex = 3
        Me.LabelControl20.Text = "TC Oficial:"
        '
        'tTC
        '
        Me.tTC.Location = New System.Drawing.Point(846, 26)
        Me.tTC.Name = "tTC"
        Me.tTC.Properties.Appearance.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tTC.Properties.Appearance.Options.UseFont = True
        Me.tTC.Properties.Appearance.Options.UseTextOptions = True
        Me.tTC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tTC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tTC.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far
        Me.tTC.Properties.Mask.EditMask = "n4"
        Me.tTC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tTC.Properties.ReadOnly = True
        Me.tTC.Size = New System.Drawing.Size(74, 22)
        Me.tTC.TabIndex = 6
        '
        'xfSalidaCajaEfectivo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1230, 283)
        Me.Controls.Add(Me.GroupControl2)
        Me.Name = "xfSalidaCajaEfectivo"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Seleccionar banco y cuenta para Elaborar Salida de Efectivo de Caja"
        Me.TopMost = True
        CType(Me.glueBanco.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevBanco, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCuentaB.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCuentaC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tMoneda.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teReferencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.gcValores, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcValores.ResumeLayout(False)
        Me.gcValores.PerformLayout()
        CType(Me.teMontoPagarD.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teMontoOriginalC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teMontoPagarC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teMontoOriginalD.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueCaja.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevCaja, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueFormaPago.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevFormaPago, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcPagar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcPagar.ResumeLayout(False)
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
    Friend WithEvents lbTransaccion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teReferencia As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tBeneficiario As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbCargarFacturas As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcPagar As DevExpress.XtraEditors.GroupControl
    Friend WithEvents glueFormaPago As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevFormaPago As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueCaja As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevCaja As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teMontoOriginalD As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teMontoPagarC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teMontoOriginalC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl15 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teMontoPagarD As DevExpress.XtraEditors.TextEdit
End Class
