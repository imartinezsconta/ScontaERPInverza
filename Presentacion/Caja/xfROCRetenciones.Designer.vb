<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfROCRetenciones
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfROCRetenciones))
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcBotones = New DevExpress.XtraEditors.GroupControl()
        Me.sbCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCrear = New DevExpress.XtraEditors.SimpleButton()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.teReferencia = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.ceME = New DevExpress.XtraEditors.CheckEdit()
        Me.teMontoRetencion = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.teROC = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.teRS = New DevExpress.XtraEditors.TextEdit()
        Me.teIdE = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl12 = New DevExpress.XtraEditors.LabelControl()
        Me.sbProveedor = New DevExpress.XtraEditors.SimpleButton()
        Me.glueRet = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevRet = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.tID = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcBotones.SuspendLayout()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.teReferencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ceME.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teMontoRetencion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teROC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teRS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teIdE.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueRet.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevRet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tID.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gcDatos)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 222)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(955, 281)
        Me.GroupControl1.TabIndex = 2
        Me.GroupControl1.Text = "Lista de Proveedores"
        '
        'gcDatos
        '
        Me.gcDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatos.Location = New System.Drawing.Point(2, 20)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.Size = New System.Drawing.Size(951, 259)
        Me.gcDatos.TabIndex = 0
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
        Me.gcBotones.Controls.Add(Me.sbCancelar)
        Me.gcBotones.Controls.Add(Me.sbSalir)
        Me.gcBotones.Controls.Add(Me.sbGuardar)
        Me.gcBotones.Controls.Add(Me.sbCrear)
        Me.gcBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcBotones.Location = New System.Drawing.Point(0, 147)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(955, 75)
        Me.gcBotones.TabIndex = 1
        Me.gcBotones.Text = "Botones de Acción"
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
        Me.sbCancelar.ImageOptions.Image = CType(resources.GetObject("sbCancelar.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCancelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCancelar.Location = New System.Drawing.Point(446, 32)
        Me.sbCancelar.Name = "sbCancelar"
        Me.sbCancelar.Size = New System.Drawing.Size(112, 37)
        Me.sbCancelar.TabIndex = 2
        Me.sbCancelar.Text = "Cancelar"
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
        'Me.sbSalir.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.apply_32x32
        Me.sbSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbSalir.Location = New System.Drawing.Point(564, 32)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(112, 37)
        Me.sbSalir.TabIndex = 3
        Me.sbSalir.Text = "Regresar"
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
        Me.sbGuardar.Location = New System.Drawing.Point(328, 32)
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
        Me.sbCrear.ImageOptions.Image = CType(resources.GetObject("sbCrear.ImageOptions.Image"), System.Drawing.Image)
        Me.sbCrear.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCrear.Location = New System.Drawing.Point(217, 32)
        Me.sbCrear.Name = "sbCrear"
        Me.sbCrear.Size = New System.Drawing.Size(105, 37)
        Me.sbCrear.TabIndex = 0
        Me.sbCrear.Text = "Crear"
        '
        'gcControles
        '
        Me.gcControles.Controls.Add(Me.teReferencia)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.ceME)
        Me.gcControles.Controls.Add(Me.teMontoRetencion)
        Me.gcControles.Controls.Add(Me.LabelControl4)
        Me.gcControles.Controls.Add(Me.teROC)
        Me.gcControles.Controls.Add(Me.LabelControl7)
        Me.gcControles.Controls.Add(Me.teRS)
        Me.gcControles.Controls.Add(Me.teIdE)
        Me.gcControles.Controls.Add(Me.LabelControl12)
        Me.gcControles.Controls.Add(Me.sbProveedor)
        Me.gcControles.Controls.Add(Me.glueRet)
        Me.gcControles.Controls.Add(Me.LabelControl9)
        Me.gcControles.Controls.Add(Me.tID)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(955, 147)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Informacion"
        '
        'teReferencia
        '
        Me.teReferencia.Location = New System.Drawing.Point(393, 51)
        Me.teReferencia.Name = "teReferencia"
        Me.teReferencia.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teReferencia.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teReferencia.Properties.Appearance.Options.UseBackColor = True
        Me.teReferencia.Properties.Appearance.Options.UseFont = True
        Me.teReferencia.Size = New System.Drawing.Size(245, 22)
        Me.teReferencia.TabIndex = 8
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(315, 56)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(72, 13)
        Me.LabelControl2.TabIndex = 7
        Me.LabelControl2.Text = "No Referencia:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(653, 57)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(88, 13)
        Me.LabelControl3.TabIndex = 9
        Me.LabelControl3.Text = "Moneda de Pago: "
        '
        'ceME
        '
        Me.ceME.Location = New System.Drawing.Point(747, 54)
        Me.ceME.Name = "ceME"
        Me.ceME.Properties.Caption = "Vacío = C$ - Marcado = USD$"
        Me.ceME.Size = New System.Drawing.Size(175, 19)
        Me.ceME.TabIndex = 10
        '
        'teMontoRetencion
        '
        Me.teMontoRetencion.Location = New System.Drawing.Point(171, 107)
        Me.teMontoRetencion.Name = "teMontoRetencion"
        Me.teMontoRetencion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teMontoRetencion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teMontoRetencion.Properties.Appearance.Options.UseBackColor = True
        Me.teMontoRetencion.Properties.Appearance.Options.UseFont = True
        Me.teMontoRetencion.Properties.Appearance.Options.UseTextOptions = True
        Me.teMontoRetencion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teMontoRetencion.Properties.DisplayFormat.FormatString = "n2"
        Me.teMontoRetencion.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoRetencion.Properties.EditFormat.FormatString = "n2"
        Me.teMontoRetencion.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teMontoRetencion.Properties.Mask.EditMask = "n2"
        Me.teMontoRetencion.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teMontoRetencion.Size = New System.Drawing.Size(112, 22)
        Me.teMontoRetencion.TabIndex = 15
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(71, 110)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(94, 16)
        Me.LabelControl4.TabIndex = 14
        Me.LabelControl4.Text = "Monto Retenido:"
        '
        'teROC
        '
        Me.teROC.Location = New System.Drawing.Point(204, 51)
        Me.teROC.Name = "teROC"
        Me.teROC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teROC.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teROC.Properties.Appearance.Options.UseBackColor = True
        Me.teROC.Properties.Appearance.Options.UseFont = True
        Me.teROC.Properties.Mask.EditMask = "n0"
        Me.teROC.Properties.MaxLength = 5
        Me.teROC.Properties.ReadOnly = True
        Me.teROC.Size = New System.Drawing.Size(91, 22)
        Me.teROC.TabIndex = 6
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(162, 56)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl7.TabIndex = 5
        Me.LabelControl7.Text = "# ROC:"
        '
        'teRS
        '
        Me.teRS.Enabled = False
        Me.teRS.Location = New System.Drawing.Point(160, 23)
        Me.teRS.Name = "teRS"
        Me.teRS.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teRS.Properties.Appearance.Options.UseFont = True
        Me.teRS.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teRS.Size = New System.Drawing.Size(753, 22)
        Me.teRS.TabIndex = 2
        '
        'teIdE
        '
        Me.teIdE.Enabled = False
        Me.teIdE.Location = New System.Drawing.Point(85, 23)
        Me.teIdE.Name = "teIdE"
        Me.teIdE.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.teIdE.Properties.Appearance.Options.UseFont = True
        Me.teIdE.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.teIdE.Size = New System.Drawing.Size(69, 22)
        Me.teIdE.TabIndex = 1
        '
        'LabelControl12
        '
        Me.LabelControl12.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl12.Appearance.Options.UseFont = True
        Me.LabelControl12.Enabled = False
        Me.LabelControl12.Location = New System.Drawing.Point(24, 26)
        Me.LabelControl12.Name = "LabelControl12"
        Me.LabelControl12.Size = New System.Drawing.Size(55, 16)
        Me.LabelControl12.TabIndex = 0
        Me.LabelControl12.Text = "Empresa:"
        '
        'sbProveedor
        '
        Me.sbProveedor.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sbProveedor.Appearance.Options.UseFont = True
        Me.sbProveedor.ImageOptions.Image = CType(resources.GetObject("sbProveedor.ImageOptions.Image"), System.Drawing.Image)
        Me.sbProveedor.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.sbProveedor.Location = New System.Drawing.Point(887, 79)
        Me.sbProveedor.Name = "sbProveedor"
        Me.sbProveedor.Size = New System.Drawing.Size(26, 22)
        Me.sbProveedor.TabIndex = 13
        '
        'glueRet
        '
        Me.glueRet.Location = New System.Drawing.Point(171, 79)
        Me.glueRet.Name = "glueRet"
        Me.glueRet.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.glueRet.Properties.Appearance.Options.UseFont = True
        Me.glueRet.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueRet.Properties.PopupView = Me.gluevRet
        Me.glueRet.Size = New System.Drawing.Size(710, 22)
        Me.glueRet.TabIndex = 12
        '
        'gluevRet
        '
        Me.gluevRet.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevRet.Name = "gluevRet"
        Me.gluevRet.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevRet.OptionsView.ShowGroupPanel = False
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(33, 82)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(132, 16)
        Me.LabelControl9.TabIndex = 11
        Me.LabelControl9.Text = "Retenciones Aplicadas:"
        '
        'tID
        '
        Me.tID.Location = New System.Drawing.Point(85, 51)
        Me.tID.Name = "tID"
        Me.tID.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tID.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tID.Properties.Appearance.Options.UseBackColor = True
        Me.tID.Properties.Appearance.Options.UseFont = True
        Me.tID.Properties.ReadOnly = True
        Me.tID.Size = New System.Drawing.Size(69, 22)
        Me.tID.TabIndex = 4
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(24, 54)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(45, 16)
        Me.LabelControl1.TabIndex = 3
        Me.LabelControl1.Text = "Id ROC:"
        '
        'xfROCRetenciones
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(955, 503)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.gcBotones)
        Me.Controls.Add(Me.gcControles)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "xfROCRetenciones"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Catálogo de Retenciones IR Aplicadas a los Pagos de Clientes"
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.teReferencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ceME.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teMontoRetencion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teROC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teRS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teIdE.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueRet.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevRet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tID.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcDatos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcBotones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCrear As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents sbProveedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents glueRet As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevRet As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teRS As DevExpress.XtraEditors.TextEdit
    Friend WithEvents teIdE As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl12 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teMontoRetencion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ceME As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents sbCancelar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents tID As DevExpress.XtraEditors.TextEdit
    Public WithEvents teROC As DevExpress.XtraEditors.TextEdit
    Public WithEvents teReferencia As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
End Class
