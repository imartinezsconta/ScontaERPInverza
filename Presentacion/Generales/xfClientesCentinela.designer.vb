<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfClientesCentinela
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfClientesCentinela))
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gcDatos = New DevExpress.XtraGrid.GridControl()
        Me.gvDatos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcBotones = New DevExpress.XtraEditors.GroupControl()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCrear = New DevExpress.XtraEditors.SimpleButton()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.tCelular = New DevExpress.XtraEditors.TextEdit()
        Me.tTelefono = New DevExpress.XtraEditors.TextEdit()
        Me.tDireccion = New DevExpress.XtraEditors.TextEdit()
        Me.tCorreo = New DevExpress.XtraEditors.TextEdit()
        Me.tGerenteGeneral = New DevExpress.XtraEditors.TextEdit()
        Me.tRazonSocial = New DevExpress.XtraEditors.TextEdit()
        Me.tRUC = New DevExpress.XtraEditors.TextEdit()
        Me.tID = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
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
        CType(Me.tCelular.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tTelefono.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tDireccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tCorreo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tGerenteGeneral.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tRazonSocial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tRUC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tID.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gcDatos)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 228)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(955, 275)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Lista de Proveedores"
        '
        'gcDatos
        '
        Me.gcDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDatos.Location = New System.Drawing.Point(2, 20)
        Me.gcDatos.MainView = Me.gvDatos
        Me.gcDatos.Name = "gcDatos"
        Me.gcDatos.Size = New System.Drawing.Size(951, 253)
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
        Me.gcBotones.Controls.Add(Me.sbSalir)
        Me.gcBotones.Controls.Add(Me.sbImprimir)
        Me.gcBotones.Controls.Add(Me.sbCancelar)
        Me.gcBotones.Controls.Add(Me.sbGuardar)
        Me.gcBotones.Controls.Add(Me.sbCrear)
        Me.gcBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcBotones.Location = New System.Drawing.Point(0, 153)
        Me.gcBotones.Name = "gcBotones"
        Me.gcBotones.Size = New System.Drawing.Size(955, 75)
        Me.gcBotones.TabIndex = 2
        Me.gcBotones.Text = "Botones de Acción"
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
        Me.sbSalir.Location = New System.Drawing.Point(654, 27)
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
        Me.sbImprimir.Location = New System.Drawing.Point(536, 27)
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
        Me.sbCancelar.Location = New System.Drawing.Point(418, 27)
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
        Me.sbGuardar.Location = New System.Drawing.Point(300, 27)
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
        'Me.sbCrear.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.addnewdatasource_32x325
        Me.sbCrear.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.sbCrear.Location = New System.Drawing.Point(189, 27)
        Me.sbCrear.Name = "sbCrear"
        Me.sbCrear.Size = New System.Drawing.Size(105, 37)
        Me.sbCrear.TabIndex = 0
        Me.sbCrear.Text = "Crear"
        '
        'gcControles
        '
        Me.gcControles.Controls.Add(Me.tCelular)
        Me.gcControles.Controls.Add(Me.tTelefono)
        Me.gcControles.Controls.Add(Me.tDireccion)
        Me.gcControles.Controls.Add(Me.tCorreo)
        Me.gcControles.Controls.Add(Me.tGerenteGeneral)
        Me.gcControles.Controls.Add(Me.tRazonSocial)
        Me.gcControles.Controls.Add(Me.tRUC)
        Me.gcControles.Controls.Add(Me.tID)
        Me.gcControles.Controls.Add(Me.LabelControl8)
        Me.gcControles.Controls.Add(Me.LabelControl7)
        Me.gcControles.Controls.Add(Me.LabelControl6)
        Me.gcControles.Controls.Add(Me.LabelControl5)
        Me.gcControles.Controls.Add(Me.LabelControl4)
        Me.gcControles.Controls.Add(Me.LabelControl3)
        Me.gcControles.Controls.Add(Me.LabelControl2)
        Me.gcControles.Controls.Add(Me.LabelControl1)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcControles.Location = New System.Drawing.Point(0, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(955, 153)
        Me.gcControles.TabIndex = 0
        Me.gcControles.Text = "Informacion"
        '
        'tCelular
        '
        Me.tCelular.Location = New System.Drawing.Point(567, 116)
        Me.tCelular.Name = "tCelular"
        Me.tCelular.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCelular.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tCelular.Properties.Appearance.Options.UseBackColor = True
        Me.tCelular.Properties.Appearance.Options.UseFont = True
        Me.tCelular.Properties.Mask.EditMask = "\d\d\d\d\d\d\d\d"
        Me.tCelular.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Regular
        Me.tCelular.Properties.Mask.SaveLiteral = False
        Me.tCelular.Size = New System.Drawing.Size(130, 22)
        Me.tCelular.TabIndex = 17
        '
        'tTelefono
        '
        Me.tTelefono.Location = New System.Drawing.Point(567, 91)
        Me.tTelefono.Name = "tTelefono"
        Me.tTelefono.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tTelefono.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tTelefono.Properties.Appearance.Options.UseBackColor = True
        Me.tTelefono.Properties.Appearance.Options.UseFont = True
        Me.tTelefono.Properties.Mask.EditMask = "\d\d\d\d\d\d\d\d"
        Me.tTelefono.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Regular
        Me.tTelefono.Size = New System.Drawing.Size(130, 22)
        Me.tTelefono.TabIndex = 15
        '
        'tDireccion
        '
        Me.tDireccion.Location = New System.Drawing.Point(567, 66)
        Me.tDireccion.Name = "tDireccion"
        Me.tDireccion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tDireccion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tDireccion.Properties.Appearance.Options.UseBackColor = True
        Me.tDireccion.Properties.Appearance.Options.UseFont = True
        Me.tDireccion.Size = New System.Drawing.Size(333, 22)
        Me.tDireccion.TabIndex = 13
        '
        'tCorreo
        '
        Me.tCorreo.Location = New System.Drawing.Point(567, 41)
        Me.tCorreo.Name = "tCorreo"
        Me.tCorreo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCorreo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tCorreo.Properties.Appearance.Options.UseBackColor = True
        Me.tCorreo.Properties.Appearance.Options.UseFont = True
        Me.tCorreo.Size = New System.Drawing.Size(333, 22)
        Me.tCorreo.TabIndex = 11
        '
        'tGerenteGeneral
        '
        Me.tGerenteGeneral.Location = New System.Drawing.Point(136, 116)
        Me.tGerenteGeneral.Name = "tGerenteGeneral"
        Me.tGerenteGeneral.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tGerenteGeneral.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tGerenteGeneral.Properties.Appearance.Options.UseBackColor = True
        Me.tGerenteGeneral.Properties.Appearance.Options.UseFont = True
        Me.tGerenteGeneral.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tGerenteGeneral.Size = New System.Drawing.Size(333, 22)
        Me.tGerenteGeneral.TabIndex = 7
        '
        'tRazonSocial
        '
        Me.tRazonSocial.Location = New System.Drawing.Point(136, 91)
        Me.tRazonSocial.Name = "tRazonSocial"
        Me.tRazonSocial.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tRazonSocial.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tRazonSocial.Properties.Appearance.Options.UseBackColor = True
        Me.tRazonSocial.Properties.Appearance.Options.UseFont = True
        Me.tRazonSocial.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tRazonSocial.Size = New System.Drawing.Size(333, 22)
        Me.tRazonSocial.TabIndex = 5
        '
        'tRUC
        '
        Me.tRUC.Location = New System.Drawing.Point(136, 66)
        Me.tRUC.Name = "tRUC"
        Me.tRUC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tRUC.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tRUC.Properties.Appearance.Options.UseBackColor = True
        Me.tRUC.Properties.Appearance.Options.UseFont = True
        Me.tRUC.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tRUC.Properties.Mask.EditMask = "\w{14,16}"
        Me.tRUC.Properties.Mask.IgnoreMaskBlank = False
        Me.tRUC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tRUC.Size = New System.Drawing.Size(137, 22)
        Me.tRUC.TabIndex = 3
        '
        'tID
        '
        Me.tID.Enabled = False
        Me.tID.Location = New System.Drawing.Point(136, 41)
        Me.tID.Name = "tID"
        Me.tID.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tID.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tID.Properties.Appearance.Options.UseBackColor = True
        Me.tID.Properties.Appearance.Options.UseFont = True
        Me.tID.Properties.ReadOnly = True
        Me.tID.Size = New System.Drawing.Size(137, 22)
        Me.tID.TabIndex = 1
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(476, 119)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(49, 16)
        Me.LabelControl8.TabIndex = 16
        Me.LabelControl8.Text = "Celular :"
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(476, 94)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(59, 16)
        Me.LabelControl7.TabIndex = 14
        Me.LabelControl7.Text = "Telefono :"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(476, 69)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(61, 16)
        Me.LabelControl6.TabIndex = 12
        Me.LabelControl6.Text = "Dirección :"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(477, 44)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(48, 16)
        Me.LabelControl5.TabIndex = 10
        Me.LabelControl5.Text = "Correo :"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(12, 119)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(98, 16)
        Me.LabelControl4.TabIndex = 6
        Me.LabelControl4.Text = "Gerente General:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(11, 94)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(82, 16)
        Me.LabelControl3.TabIndex = 4
        Me.LabelControl3.Text = "Razon Social :"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(12, 69)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(87, 16)
        Me.LabelControl2.TabIndex = 2
        Me.LabelControl2.Text = "Cédula o RUC :"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(11, 44)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(21, 16)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "ID :"
        '
        'xfClientesCentinela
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
        Me.Name = "xfClientesCentinela"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Catálogo de Clientes de Renta de Equipos"
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gcDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcBotones.ResumeLayout(False)
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        Me.gcControles.PerformLayout()
        CType(Me.tCelular.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tTelefono.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tDireccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCorreo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tGerenteGeneral.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tRazonSocial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tRUC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tID.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcDatos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDatos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcBotones As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCrear As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents tCelular As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tTelefono As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tDireccion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tCorreo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tGerenteGeneral As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tRazonSocial As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tRUC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tID As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
End Class
