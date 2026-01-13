<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class xfChequeAnticipoProveedores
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xfChequeAnticipoProveedores))
        Me.tNumero = New DevExpress.XtraEditors.TextEdit()
        Me.tEnletras = New DevExpress.XtraEditors.TextEdit()
        Me.deFecha = New DevExpress.XtraEditors.DateEdit()
        Me.gcDescripcion = New DevExpress.XtraEditors.GroupControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.ceCajaChica = New DevExpress.XtraEditors.CheckEdit()
        Me.sbActualizarProveedores = New DevExpress.XtraEditors.SimpleButton()
        Me.lbltextocombos = New DevExpress.XtraEditors.LabelControl()
        Me.glueProveedor = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevProveedor = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl()
        Me.glueBanco = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevBanco = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.tMoneda = New DevExpress.XtraEditors.TextEdit()
        Me.tCuentaB = New DevExpress.XtraEditors.TextEdit()
        Me.tCuentaC = New DevExpress.XtraEditors.TextEdit()
        Me.glueEncargado = New DevExpress.XtraEditors.GridLookUpEdit()
        Me.gluevEncargado = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl17 = New DevExpress.XtraEditors.LabelControl()
        Me.deFechaEmision = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl16 = New DevExpress.XtraEditors.LabelControl()
        Me.teST = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl15 = New DevExpress.XtraEditors.LabelControl()
        Me.teNoFactura = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl()
        Me.teRazonSocial = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl()
        Me.teRUC = New DevExpress.XtraEditors.TextEdit()
        Me.gcEliminarDAC = New DevExpress.XtraEditors.GroupControl()
        Me.seCuentaDetalle = New DevExpress.XtraEditors.SpinEdit()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.sbEliminarDAC = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.meConcepto = New DevExpress.XtraEditors.MemoEdit()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.teTCP = New DevExpress.XtraEditors.TextEdit()
        Me.lbBanco = New DevExpress.XtraEditors.LabelControl()
        Me.teCiudadCheque = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.tid = New DevExpress.XtraEditors.TextEdit()
        Me.tBeneficiario = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.tCambio = New DevExpress.XtraEditors.TextEdit()
        Me.tNumeroC = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.lbmoneda = New DevExpress.XtraEditors.LabelControl()
        Me.gcControles = New DevExpress.XtraEditors.GroupControl()
        Me.sbGuardarTodo = New DevExpress.XtraEditors.SimpleButton()
        Me.sbGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCC = New DevExpress.XtraEditors.SimpleButton()
        Me.sbCambiarFecha = New DevExpress.XtraEditors.SimpleButton()
        Me.SbImprimir = New DevExpress.XtraEditors.SimpleButton()
        Me.sbNuevo = New DevExpress.XtraEditors.SimpleButton()
        Me.sbDetalle = New DevExpress.XtraEditors.SimpleButton()
        Me.sbSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.gcDetalle = New DevExpress.XtraEditors.GroupControl()
        Me.gcDetalleCheque = New DevExpress.XtraGrid.GridControl()
        Me.gvDetalleCheque = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riglueCuenta = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevCuenta = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riglueCuentaD = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevCuentaD = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.riglueCentroCosto = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevCentroCosto = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.acMensajes = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.riglueRetenciones = New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit()
        Me.rigluevRetenciones = New DevExpress.XtraGrid.Views.Grid.GridView()
        CType(Me.tNumero.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tEnletras.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcDescripcion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcDescripcion.SuspendLayout()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.ceCajaChica.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueProveedor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevProveedor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueBanco.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevBanco, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tMoneda.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tCuentaB.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tCuentaC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.glueEncargado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gluevEncargado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.deFechaEmision.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.deFechaEmision.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teST.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teNoFactura.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teRazonSocial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teRUC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcEliminarDAC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcEliminarDAC.SuspendLayout()
        CType(Me.seCuentaDetalle.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.meConcepto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.teTCP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teCiudadCheque.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tid.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tBeneficiario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tCambio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tNumeroC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcControles.SuspendLayout()
        CType(Me.gcDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcDetalle.SuspendLayout()
        CType(Me.gcDetalleCheque, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDetalleCheque, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueCuenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevCuenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueCuentaD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevCuentaD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueCentroCosto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevCentroCosto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.riglueRetenciones, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rigluevRetenciones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tNumero
        '
        Me.tNumero.EditValue = ""
        Me.tNumero.Location = New System.Drawing.Point(103, 108)
        Me.tNumero.Name = "tNumero"
        Me.tNumero.Properties.Appearance.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tNumero.Properties.Appearance.Options.UseFont = True
        Me.tNumero.Properties.Appearance.Options.UseTextOptions = True
        Me.tNumero.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tNumero.Properties.Mask.BeepOnError = True
        Me.tNumero.Properties.Mask.EditMask = "n"
        Me.tNumero.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.tNumero.Size = New System.Drawing.Size(128, 20)
        Me.tNumero.TabIndex = 13
        '
        'tEnletras
        '
        Me.tEnletras.EditValue = ""
        Me.tEnletras.Location = New System.Drawing.Point(113, 10)
        Me.tEnletras.Name = "tEnletras"
        Me.tEnletras.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tEnletras.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tEnletras.Properties.Appearance.Options.UseBackColor = True
        Me.tEnletras.Properties.Appearance.Options.UseFont = True
        Me.tEnletras.Properties.ReadOnly = True
        Me.tEnletras.Size = New System.Drawing.Size(614, 22)
        Me.tEnletras.TabIndex = 14
        '
        'deFecha
        '
        Me.deFecha.EditValue = Nothing
        Me.deFecha.Location = New System.Drawing.Point(358, 26)
        Me.deFecha.Name = "deFecha"
        Me.deFecha.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.deFecha.Properties.Appearance.Options.UseFont = True
        Me.deFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFecha.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFecha.Size = New System.Drawing.Size(97, 22)
        Me.deFecha.TabIndex = 3
        '
        'gcDescripcion
        '
        Me.gcDescripcion.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcDescripcion.AppearanceCaption.Options.UseFont = True
        Me.gcDescripcion.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.gcDescripcion.Controls.Add(Me.GroupControl1)
        Me.gcDescripcion.Controls.Add(Me.GroupControl3)
        Me.gcDescripcion.Controls.Add(Me.GroupControl2)
        Me.gcDescripcion.Controls.Add(Me.gcControles)
        Me.gcDescripcion.Dock = System.Windows.Forms.DockStyle.Top
        Me.gcDescripcion.Location = New System.Drawing.Point(0, 0)
        Me.gcDescripcion.Name = "gcDescripcion"
        Me.gcDescripcion.Size = New System.Drawing.Size(1162, 312)
        Me.gcDescripcion.TabIndex = 0
        Me.gcDescripcion.Text = "Descripcion del Cheque"
        '
        'GroupControl1
        '
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.GroupControl1.Controls.Add(Me.ceCajaChica)
        Me.GroupControl1.Controls.Add(Me.sbActualizarProveedores)
        Me.GroupControl1.Controls.Add(Me.lbltextocombos)
        Me.GroupControl1.Controls.Add(Me.glueProveedor)
        Me.GroupControl1.Controls.Add(Me.LabelControl10)
        Me.GroupControl1.Controls.Add(Me.glueBanco)
        Me.GroupControl1.Controls.Add(Me.tMoneda)
        Me.GroupControl1.Controls.Add(Me.tCuentaB)
        Me.GroupControl1.Controls.Add(Me.tCuentaC)
        Me.GroupControl1.Controls.Add(Me.glueEncargado)
        Me.GroupControl1.Location = New System.Drawing.Point(5, 5)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(464, 181)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Seleccionar Banco y Numero de cuenta"
        '
        'ceCajaChica
        '
        Me.ceCajaChica.Location = New System.Drawing.Point(148, 10)
        Me.ceCajaChica.Name = "ceCajaChica"
        Me.ceCajaChica.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.ceCajaChica.Properties.Appearance.Options.UseFont = True
        Me.ceCajaChica.Properties.Caption = "Vacío = Sin Caja Chica - Marcado = Con Caja Chica"
        Me.ceCajaChica.Size = New System.Drawing.Size(268, 19)
        Me.ceCajaChica.TabIndex = 79
        '
        'sbActualizarProveedores
        '
        Me.sbActualizarProveedores.ImageOptions.Image = CType(resources.GetObject("sbActualizarProveedores.ImageOptions.Image"), System.Drawing.Image)
        Me.sbActualizarProveedores.Location = New System.Drawing.Point(425, 151)
        Me.sbActualizarProveedores.Name = "sbActualizarProveedores"
        Me.sbActualizarProveedores.Size = New System.Drawing.Size(32, 23)
        Me.sbActualizarProveedores.TabIndex = 7
        '
        'lbltextocombos
        '
        Me.lbltextocombos.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lbltextocombos.Appearance.Options.UseFont = True
        Me.lbltextocombos.Location = New System.Drawing.Point(7, 136)
        Me.lbltextocombos.Name = "lbltextocombos"
        Me.lbltextocombos.Size = New System.Drawing.Size(141, 15)
        Me.lbltextocombos.TabIndex = 5
        Me.lbltextocombos.Text = "Seleccione el Proveedor:"
        '
        'glueProveedor
        '
        Me.glueProveedor.Location = New System.Drawing.Point(9, 152)
        Me.glueProveedor.Name = "glueProveedor"
        Me.glueProveedor.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.glueProveedor.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueProveedor.Properties.Appearance.Options.UseFont = True
        Me.glueProveedor.Properties.Appearance.Options.UseForeColor = True
        Me.glueProveedor.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueProveedor.Properties.PopupView = Me.gluevProveedor
        Me.glueProveedor.Size = New System.Drawing.Size(407, 22)
        Me.glueProveedor.TabIndex = 6
        '
        'gluevProveedor
        '
        Me.gluevProveedor.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevProveedor.Name = "gluevProveedor"
        Me.gluevProveedor.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevProveedor.OptionsView.ShowAutoFilterRow = True
        Me.gluevProveedor.OptionsView.ShowGroupPanel = False
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl10.Appearance.Options.UseFont = True
        Me.LabelControl10.Location = New System.Drawing.Point(5, 12)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(114, 15)
        Me.LabelControl10.TabIndex = 0
        Me.LabelControl10.Text = "Elija Banco y Cuenta"
        '
        'glueBanco
        '
        Me.glueBanco.Location = New System.Drawing.Point(7, 35)
        Me.glueBanco.Name = "glueBanco"
        Me.glueBanco.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.glueBanco.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueBanco.Properties.Appearance.Options.UseFont = True
        Me.glueBanco.Properties.Appearance.Options.UseForeColor = True
        Me.glueBanco.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueBanco.Properties.PopupView = Me.gluevBanco
        Me.glueBanco.Size = New System.Drawing.Size(409, 22)
        Me.glueBanco.TabIndex = 1
        '
        'gluevBanco
        '
        Me.gluevBanco.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevBanco.Name = "gluevBanco"
        Me.gluevBanco.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevBanco.OptionsView.ShowGroupPanel = False
        '
        'tMoneda
        '
        Me.tMoneda.Location = New System.Drawing.Point(7, 112)
        Me.tMoneda.Name = "tMoneda"
        Me.tMoneda.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tMoneda.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tMoneda.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tMoneda.Properties.Appearance.Options.UseBackColor = True
        Me.tMoneda.Properties.Appearance.Options.UseFont = True
        Me.tMoneda.Properties.Appearance.Options.UseForeColor = True
        Me.tMoneda.Properties.ReadOnly = True
        Me.tMoneda.Size = New System.Drawing.Size(409, 22)
        Me.tMoneda.TabIndex = 4
        '
        'tCuentaB
        '
        Me.tCuentaB.Location = New System.Drawing.Point(7, 60)
        Me.tCuentaB.Name = "tCuentaB"
        Me.tCuentaB.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCuentaB.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tCuentaB.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tCuentaB.Properties.Appearance.Options.UseBackColor = True
        Me.tCuentaB.Properties.Appearance.Options.UseFont = True
        Me.tCuentaB.Properties.Appearance.Options.UseForeColor = True
        Me.tCuentaB.Properties.ReadOnly = True
        Me.tCuentaB.Size = New System.Drawing.Size(409, 22)
        Me.tCuentaB.TabIndex = 2
        '
        'tCuentaC
        '
        Me.tCuentaC.Location = New System.Drawing.Point(7, 86)
        Me.tCuentaC.Name = "tCuentaC"
        Me.tCuentaC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCuentaC.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tCuentaC.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tCuentaC.Properties.Appearance.Options.UseBackColor = True
        Me.tCuentaC.Properties.Appearance.Options.UseFont = True
        Me.tCuentaC.Properties.Appearance.Options.UseForeColor = True
        Me.tCuentaC.Properties.ReadOnly = True
        Me.tCuentaC.Size = New System.Drawing.Size(409, 22)
        Me.tCuentaC.TabIndex = 3
        '
        'glueEncargado
        '
        Me.glueEncargado.Location = New System.Drawing.Point(9, 152)
        Me.glueEncargado.Name = "glueEncargado"
        Me.glueEncargado.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.glueEncargado.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.glueEncargado.Properties.Appearance.Options.UseFont = True
        Me.glueEncargado.Properties.Appearance.Options.UseForeColor = True
        Me.glueEncargado.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.glueEncargado.Properties.PopupView = Me.gluevEncargado
        Me.glueEncargado.Size = New System.Drawing.Size(407, 22)
        Me.glueEncargado.TabIndex = 9
        '
        'gluevEncargado
        '
        Me.gluevEncargado.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.gluevEncargado.Name = "gluevEncargado"
        Me.gluevEncargado.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.gluevEncargado.OptionsView.ShowAutoFilterRow = True
        Me.gluevEncargado.OptionsView.ShowGroupPanel = False
        '
        'GroupControl3
        '
        Me.GroupControl3.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupControl3.AppearanceCaption.Options.UseFont = True
        Me.GroupControl3.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.GroupControl3.Controls.Add(Me.LabelControl17)
        Me.GroupControl3.Controls.Add(Me.deFechaEmision)
        Me.GroupControl3.Controls.Add(Me.LabelControl16)
        Me.GroupControl3.Controls.Add(Me.teST)
        Me.GroupControl3.Controls.Add(Me.LabelControl15)
        Me.GroupControl3.Controls.Add(Me.teNoFactura)
        Me.GroupControl3.Controls.Add(Me.LabelControl14)
        Me.GroupControl3.Controls.Add(Me.teRazonSocial)
        Me.GroupControl3.Controls.Add(Me.LabelControl13)
        Me.GroupControl3.Controls.Add(Me.teRUC)
        Me.GroupControl3.Controls.Add(Me.gcEliminarDAC)
        Me.GroupControl3.Controls.Add(Me.tEnletras)
        Me.GroupControl3.Controls.Add(Me.LabelControl3)
        Me.GroupControl3.Controls.Add(Me.LabelControl7)
        Me.GroupControl3.Controls.Add(Me.meConcepto)
        Me.GroupControl3.Location = New System.Drawing.Point(5, 187)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(945, 118)
        Me.GroupControl3.TabIndex = 25
        '
        'LabelControl17
        '
        Me.LabelControl17.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl17.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl17.Appearance.Options.UseFont = True
        Me.LabelControl17.Appearance.Options.UseForeColor = True
        Me.LabelControl17.Location = New System.Drawing.Point(619, 74)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(85, 15)
        Me.LabelControl17.TabIndex = 45
        Me.LabelControl17.Text = "Fecha Emisión:"
        '
        'deFechaEmision
        '
        Me.deFechaEmision.EditValue = Nothing
        Me.deFechaEmision.Location = New System.Drawing.Point(619, 91)
        Me.deFechaEmision.Name = "deFechaEmision"
        Me.deFechaEmision.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.deFechaEmision.Properties.Appearance.Options.UseFont = True
        Me.deFechaEmision.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaEmision.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.deFechaEmision.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret
        Me.deFechaEmision.Size = New System.Drawing.Size(108, 22)
        Me.deFechaEmision.TabIndex = 44
        '
        'LabelControl16
        '
        Me.LabelControl16.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl16.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl16.Appearance.Options.UseFont = True
        Me.LabelControl16.Appearance.Options.UseForeColor = True
        Me.LabelControl16.Location = New System.Drawing.Point(497, 75)
        Me.LabelControl16.Name = "LabelControl16"
        Me.LabelControl16.Size = New System.Drawing.Size(74, 15)
        Me.LabelControl16.TabIndex = 43
        Me.LabelControl16.Text = "Sub Total C$:"
        '
        'teST
        '
        Me.teST.Location = New System.Drawing.Point(499, 91)
        Me.teST.Name = "teST"
        Me.teST.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teST.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.teST.Properties.Appearance.Options.UseBackColor = True
        Me.teST.Properties.Appearance.Options.UseFont = True
        Me.teST.Properties.Appearance.Options.UseTextOptions = True
        Me.teST.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.teST.Properties.DisplayFormat.FormatString = "n2"
        Me.teST.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.teST.Properties.Mask.EditMask = "n2"
        Me.teST.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.teST.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.teST.Size = New System.Drawing.Size(114, 22)
        Me.teST.TabIndex = 42
        '
        'LabelControl15
        '
        Me.LabelControl15.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl15.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl15.Appearance.Options.UseFont = True
        Me.LabelControl15.Appearance.Options.UseForeColor = True
        Me.LabelControl15.Location = New System.Drawing.Point(356, 74)
        Me.LabelControl15.Name = "LabelControl15"
        Me.LabelControl15.Size = New System.Drawing.Size(64, 15)
        Me.LabelControl15.TabIndex = 41
        Me.LabelControl15.Text = "No Factura:"
        '
        'teNoFactura
        '
        Me.teNoFactura.Location = New System.Drawing.Point(355, 91)
        Me.teNoFactura.Name = "teNoFactura"
        Me.teNoFactura.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teNoFactura.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.teNoFactura.Properties.Appearance.Options.UseBackColor = True
        Me.teNoFactura.Properties.Appearance.Options.UseFont = True
        Me.teNoFactura.Size = New System.Drawing.Size(139, 22)
        Me.teNoFactura.TabIndex = 40
        '
        'LabelControl14
        '
        Me.LabelControl14.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl14.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl14.Appearance.Options.UseFont = True
        Me.LabelControl14.Appearance.Options.UseForeColor = True
        Me.LabelControl14.Location = New System.Drawing.Point(167, 74)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(76, 15)
        Me.LabelControl14.TabIndex = 39
        Me.LabelControl14.Text = "Razón Social:"
        '
        'teRazonSocial
        '
        Me.teRazonSocial.Location = New System.Drawing.Point(167, 91)
        Me.teRazonSocial.Name = "teRazonSocial"
        Me.teRazonSocial.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teRazonSocial.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.teRazonSocial.Properties.Appearance.Options.UseBackColor = True
        Me.teRazonSocial.Properties.Appearance.Options.UseFont = True
        Me.teRazonSocial.Size = New System.Drawing.Size(184, 22)
        Me.teRazonSocial.TabIndex = 38
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl13.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Appearance.Options.UseForeColor = True
        Me.LabelControl13.Location = New System.Drawing.Point(14, 75)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(27, 15)
        Me.LabelControl13.TabIndex = 37
        Me.LabelControl13.Text = "RUC:"
        '
        'teRUC
        '
        Me.teRUC.Location = New System.Drawing.Point(12, 91)
        Me.teRUC.Name = "teRUC"
        Me.teRUC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teRUC.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.teRUC.Properties.Appearance.Options.UseBackColor = True
        Me.teRUC.Properties.Appearance.Options.UseFont = True
        Me.teRUC.Properties.Mask.EditMask = "([a-z|A-Z|0-9]){14}"
        Me.teRUC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.teRUC.Size = New System.Drawing.Size(149, 22)
        Me.teRUC.TabIndex = 36
        '
        'gcEliminarDAC
        '
        Me.gcEliminarDAC.AppearanceCaption.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.gcEliminarDAC.AppearanceCaption.Options.UseFont = True
        Me.gcEliminarDAC.Controls.Add(Me.seCuentaDetalle)
        Me.gcEliminarDAC.Controls.Add(Me.LabelControl4)
        Me.gcEliminarDAC.Controls.Add(Me.sbEliminarDAC)
        Me.gcEliminarDAC.Enabled = False
        Me.gcEliminarDAC.Location = New System.Drawing.Point(734, 16)
        Me.gcEliminarDAC.Name = "gcEliminarDAC"
        Me.gcEliminarDAC.Size = New System.Drawing.Size(198, 93)
        Me.gcEliminarDAC.TabIndex = 23
        Me.gcEliminarDAC.Text = "Borrar Detalle de Cheque"
        '
        'seCuentaDetalle
        '
        Me.seCuentaDetalle.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.seCuentaDetalle.Location = New System.Drawing.Point(99, 24)
        Me.seCuentaDetalle.Name = "seCuentaDetalle"
        Me.seCuentaDetalle.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.seCuentaDetalle.Properties.Appearance.Options.UseFont = True
        Me.seCuentaDetalle.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.seCuentaDetalle.Properties.MaxValue = New Decimal(New Integer() {2500, 0, 0, 0})
        Me.seCuentaDetalle.Size = New System.Drawing.Size(85, 22)
        Me.seCuentaDetalle.TabIndex = 1
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(8, 29)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(75, 15)
        Me.LabelControl4.TabIndex = 0
        Me.LabelControl4.Text = "Id del Detalle:"
        '
        'sbEliminarDAC
        '
        Me.sbEliminarDAC.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbEliminarDAC.Appearance.Options.UseFont = True
        'Me.sbEliminarDAC.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.clear_32x32
        Me.sbEliminarDAC.Location = New System.Drawing.Point(8, 50)
        Me.sbEliminarDAC.Name = "sbEliminarDAC"
        Me.sbEliminarDAC.Size = New System.Drawing.Size(176, 38)
        Me.sbEliminarDAC.TabIndex = 2
        Me.sbEliminarDAC.Text = "Cuenta de Detalle"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Appearance.Options.UseTextOptions = True
        Me.LabelControl3.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.LabelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LabelControl3.Location = New System.Drawing.Point(12, 13)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(70, 15)
        Me.LabelControl3.TabIndex = 13
        Me.LabelControl3.Text = "La Suma de:"
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Appearance.Options.UseForeColor = True
        Me.LabelControl7.Appearance.Options.UseTextOptions = True
        Me.LabelControl7.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.LabelControl7.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LabelControl7.Location = New System.Drawing.Point(12, 40)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(95, 15)
        Me.LabelControl7.TabIndex = 15
        Me.LabelControl7.Text = "En Concepto De :"
        '
        'meConcepto
        '
        Me.meConcepto.Location = New System.Drawing.Point(113, 35)
        Me.meConcepto.Name = "meConcepto"
        Me.meConcepto.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.meConcepto.Properties.Appearance.Options.UseFont = True
        Me.meConcepto.Size = New System.Drawing.Size(614, 34)
        Me.meConcepto.TabIndex = 16
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.GroupControl2.Controls.Add(Me.LabelControl11)
        Me.GroupControl2.Controls.Add(Me.teTCP)
        Me.GroupControl2.Controls.Add(Me.lbBanco)
        Me.GroupControl2.Controls.Add(Me.teCiudadCheque)
        Me.GroupControl2.Controls.Add(Me.LabelControl1)
        Me.GroupControl2.Controls.Add(Me.deFecha)
        Me.GroupControl2.Controls.Add(Me.tid)
        Me.GroupControl2.Controls.Add(Me.tBeneficiario)
        Me.GroupControl2.Controls.Add(Me.LabelControl8)
        Me.GroupControl2.Controls.Add(Me.LabelControl9)
        Me.GroupControl2.Controls.Add(Me.LabelControl2)
        Me.GroupControl2.Controls.Add(Me.tCambio)
        Me.GroupControl2.Controls.Add(Me.tNumeroC)
        Me.GroupControl2.Controls.Add(Me.LabelControl6)
        Me.GroupControl2.Controls.Add(Me.tNumero)
        Me.GroupControl2.Controls.Add(Me.lbmoneda)
        Me.GroupControl2.Location = New System.Drawing.Point(475, 5)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(475, 181)
        Me.GroupControl2.TabIndex = 2
        Me.GroupControl2.Text = "Seleccionar Banco y Numero de cuenta"
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl11.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Appearance.Options.UseForeColor = True
        Me.LabelControl11.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
        Me.LabelControl11.Location = New System.Drawing.Point(244, 86)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(73, 15)
        Me.LabelControl11.TabIndex = 10
        Me.LabelControl11.Text = "TC Paralelo:"
        '
        'teTCP
        '
        Me.teTCP.EditValue = ""
        Me.teTCP.Location = New System.Drawing.Point(331, 80)
        Me.teTCP.Name = "teTCP"
        Me.teTCP.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teTCP.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.teTCP.Properties.Appearance.Options.UseBackColor = True
        Me.teTCP.Properties.Appearance.Options.UseFont = True
        Me.teTCP.Size = New System.Drawing.Size(128, 22)
        Me.teTCP.TabIndex = 11
        '
        'lbBanco
        '
        Me.lbBanco.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lbBanco.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.lbBanco.Appearance.Options.UseFont = True
        Me.lbBanco.Appearance.Options.UseForeColor = True
        Me.lbBanco.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.lbBanco.Location = New System.Drawing.Point(6, 7)
        Me.lbBanco.Name = "lbBanco"
        Me.lbBanco.Size = New System.Drawing.Size(157, 15)
        Me.lbBanco.TabIndex = 0
        Me.lbBanco.Text = "Banco y Numero De Cuenta:"
        '
        'teCiudadCheque
        '
        Me.teCiudadCheque.EditValue = ""
        Me.teCiudadCheque.Location = New System.Drawing.Point(5, 26)
        Me.teCiudadCheque.Name = "teCiudadCheque"
        Me.teCiudadCheque.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.teCiudadCheque.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.teCiudadCheque.Properties.Appearance.Options.UseBackColor = True
        Me.teCiudadCheque.Properties.Appearance.Options.UseFont = True
        Me.teCiudadCheque.Size = New System.Drawing.Size(298, 22)
        Me.teCiudadCheque.TabIndex = 2
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(361, 3)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(82, 15)
        Me.LabelControl1.TabIndex = 1
        Me.LabelControl1.Text = "Lugar y Fecha:"
        '
        'tid
        '
        Me.tid.EditValue = ""
        Me.tid.Location = New System.Drawing.Point(103, 56)
        Me.tid.Name = "tid"
        Me.tid.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tid.Properties.Appearance.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tid.Properties.Appearance.Options.UseBackColor = True
        Me.tid.Properties.Appearance.Options.UseFont = True
        Me.tid.Properties.ReadOnly = True
        Me.tid.Size = New System.Drawing.Size(128, 20)
        Me.tid.TabIndex = 5
        '
        'tBeneficiario
        '
        Me.tBeneficiario.EditValue = ""
        Me.tBeneficiario.Location = New System.Drawing.Point(6, 155)
        Me.tBeneficiario.Name = "tBeneficiario"
        Me.tBeneficiario.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tBeneficiario.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tBeneficiario.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.tBeneficiario.Properties.Appearance.Options.UseBackColor = True
        Me.tBeneficiario.Properties.Appearance.Options.UseFont = True
        Me.tBeneficiario.Properties.Appearance.Options.UseForeColor = True
        Me.tBeneficiario.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tBeneficiario.Size = New System.Drawing.Size(456, 22)
        Me.tBeneficiario.TabIndex = 15
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Appearance.Options.UseForeColor = True
        Me.LabelControl8.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LabelControl8.Location = New System.Drawing.Point(5, 58)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(79, 14)
        Me.LabelControl8.TabIndex = 4
        Me.LabelControl8.Text = "Id Documento:"
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl9.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Appearance.Options.UseForeColor = True
        Me.LabelControl9.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
        Me.LabelControl9.Location = New System.Drawing.Point(244, 59)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(66, 15)
        Me.LabelControl9.TabIndex = 8
        Me.LabelControl9.Text = "TC Oficial:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
        Me.LabelControl2.Location = New System.Drawing.Point(6, 135)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(149, 15)
        Me.LabelControl2.TabIndex = 14
        Me.LabelControl2.Text = "Paguese a la orden de: "
        '
        'tCambio
        '
        Me.tCambio.EditValue = ""
        Me.tCambio.Location = New System.Drawing.Point(331, 56)
        Me.tCambio.Name = "tCambio"
        Me.tCambio.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tCambio.Properties.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.tCambio.Properties.Appearance.Options.UseBackColor = True
        Me.tCambio.Properties.Appearance.Options.UseFont = True
        Me.tCambio.Properties.ReadOnly = True
        Me.tCambio.Size = New System.Drawing.Size(128, 22)
        Me.tCambio.TabIndex = 9
        '
        'tNumeroC
        '
        Me.tNumeroC.EditValue = 0
        Me.tNumeroC.Location = New System.Drawing.Point(103, 82)
        Me.tNumeroC.Name = "tNumeroC"
        Me.tNumeroC.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.tNumeroC.Properties.Appearance.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tNumeroC.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.tNumeroC.Properties.Appearance.Options.UseBackColor = True
        Me.tNumeroC.Properties.Appearance.Options.UseFont = True
        Me.tNumeroC.Properties.Appearance.Options.UseForeColor = True
        Me.tNumeroC.Properties.Appearance.Options.UseTextOptions = True
        Me.tNumeroC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tNumeroC.Properties.Mask.EditMask = "\d+"
        Me.tNumeroC.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.tNumeroC.Properties.ReadOnly = True
        Me.tNumeroC.Size = New System.Drawing.Size(128, 20)
        Me.tNumeroC.TabIndex = 7
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
        Me.LabelControl6.Location = New System.Drawing.Point(5, 85)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(76, 14)
        Me.LabelControl6.TabIndex = 6
        Me.LabelControl6.Text = "Cheque No :"
        '
        'lbmoneda
        '
        Me.lbmoneda.Appearance.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbmoneda.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.lbmoneda.Appearance.Options.UseFont = True
        Me.lbmoneda.Appearance.Options.UseForeColor = True
        Me.lbmoneda.Appearance.Options.UseTextOptions = True
        Me.lbmoneda.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.lbmoneda.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.lbmoneda.Location = New System.Drawing.Point(6, 106)
        Me.lbmoneda.Name = "lbmoneda"
        Me.lbmoneda.Size = New System.Drawing.Size(10, 14)
        Me.lbmoneda.TabIndex = 12
        Me.lbmoneda.Text = "M"
        '
        'gcControles
        '
        Me.gcControles.AppearanceCaption.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcControles.AppearanceCaption.Options.UseFont = True
        Me.gcControles.Controls.Add(Me.sbGuardarTodo)
        Me.gcControles.Controls.Add(Me.sbGuardar)
        Me.gcControles.Controls.Add(Me.sbCC)
        Me.gcControles.Controls.Add(Me.sbCambiarFecha)
        Me.gcControles.Controls.Add(Me.SbImprimir)
        Me.gcControles.Controls.Add(Me.sbNuevo)
        Me.gcControles.Controls.Add(Me.sbDetalle)
        Me.gcControles.Controls.Add(Me.sbSalir)
        Me.gcControles.Dock = System.Windows.Forms.DockStyle.Right
        Me.gcControles.Location = New System.Drawing.Point(956, 0)
        Me.gcControles.Name = "gcControles"
        Me.gcControles.Size = New System.Drawing.Size(206, 312)
        Me.gcControles.TabIndex = 21
        Me.gcControles.Text = "Controles"
        '
        'sbGuardarTodo
        '
        Me.sbGuardarTodo.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbGuardarTodo.Appearance.Options.UseFont = True
        Me.sbGuardarTodo.Enabled = False
        Me.sbGuardarTodo.ImageOptions.Image = CType(resources.GetObject("sbGuardarTodo.ImageOptions.Image"), System.Drawing.Image)
        Me.sbGuardarTodo.Location = New System.Drawing.Point(25, 63)
        Me.sbGuardarTodo.Name = "sbGuardarTodo"
        Me.sbGuardarTodo.Size = New System.Drawing.Size(142, 30)
        Me.sbGuardarTodo.TabIndex = 21
        Me.sbGuardarTodo.Text = "Guardar"
        '
        'sbGuardar
        '
        Me.sbGuardar.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbGuardar.Appearance.Options.UseFont = True
        Me.sbGuardar.Enabled = False
        'Me.sbGuardar.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.exportmodeldifferences_32x321
        Me.sbGuardar.Location = New System.Drawing.Point(26, 98)
        Me.sbGuardar.Name = "sbGuardar"
        Me.sbGuardar.Size = New System.Drawing.Size(142, 30)
        Me.sbGuardar.TabIndex = 2
        Me.sbGuardar.Text = "Contabilizar"
        '
        'sbCC
        '
        Me.sbCC.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbCC.Appearance.Options.UseFont = True
        'Me.sbCC.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.botask_32x321
        Me.sbCC.Location = New System.Drawing.Point(26, 133)
        Me.sbCC.Name = "sbCC"
        Me.sbCC.Size = New System.Drawing.Size(142, 30)
        Me.sbCC.TabIndex = 3
        Me.sbCC.Text = "Catálogo C."
        '
        'sbCambiarFecha
        '
        Me.sbCambiarFecha.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbCambiarFecha.Appearance.Options.UseFont = True
        Me.sbCambiarFecha.Enabled = False
        'Me.sbCambiarFecha.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.longdate_32x32
        Me.sbCambiarFecha.Location = New System.Drawing.Point(26, 274)
        Me.sbCambiarFecha.Name = "sbCambiarFecha"
        Me.sbCambiarFecha.Size = New System.Drawing.Size(142, 30)
        Me.sbCambiarFecha.TabIndex = 20
        Me.sbCambiarFecha.Text = "Cambiar Fecha"
        '
        'SbImprimir
        '
        Me.SbImprimir.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.SbImprimir.Appearance.Options.UseFont = True
        Me.SbImprimir.Enabled = False
        'Me.SbImprimir.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.printviapdf_32x32
        Me.SbImprimir.Location = New System.Drawing.Point(26, 204)
        Me.SbImprimir.Name = "SbImprimir"
        Me.SbImprimir.Size = New System.Drawing.Size(142, 30)
        Me.SbImprimir.TabIndex = 5
        Me.SbImprimir.Text = "Imprimir Cheque"
        '
        'sbNuevo
        '
        Me.sbNuevo.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbNuevo.Appearance.Options.UseFont = True
        Me.sbNuevo.Enabled = False
        'Me.sbNuevo.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.addnewdatasource_32x321
        Me.sbNuevo.Location = New System.Drawing.Point(26, 239)
        Me.sbNuevo.Name = "sbNuevo"
        Me.sbNuevo.Size = New System.Drawing.Size(142, 30)
        Me.sbNuevo.TabIndex = 19
        Me.sbNuevo.Text = "Nuevo Cheque"
        '
        'sbDetalle
        '
        Me.sbDetalle.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbDetalle.Appearance.Options.UseFont = True
        'Me.sbDetalle.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.cards_32x32
        Me.sbDetalle.Location = New System.Drawing.Point(26, 168)
        Me.sbDetalle.Name = "sbDetalle"
        Me.sbDetalle.Size = New System.Drawing.Size(142, 30)
        Me.sbDetalle.TabIndex = 4
        Me.sbDetalle.Text = "Cargar Detalle"
        '
        'sbSalir
        '
        Me.sbSalir.Appearance.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.sbSalir.Appearance.Options.UseFont = True
        'Me.sbSalir.ImageOptions.Image = Global.SCONTA.My.Resources.Resources.home_32x32
        Me.sbSalir.Location = New System.Drawing.Point(25, 29)
        Me.sbSalir.Name = "sbSalir"
        Me.sbSalir.Size = New System.Drawing.Size(142, 30)
        Me.sbSalir.TabIndex = 0
        Me.sbSalir.Text = "Salir"
        '
        'gcDetalle
        '
        Me.gcDetalle.AppearanceCaption.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcDetalle.AppearanceCaption.Options.UseFont = True
        Me.gcDetalle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.gcDetalle.Controls.Add(Me.gcDetalleCheque)
        Me.gcDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDetalle.Location = New System.Drawing.Point(0, 312)
        Me.gcDetalle.Name = "gcDetalle"
        Me.gcDetalle.Size = New System.Drawing.Size(1162, 300)
        Me.gcDetalle.TabIndex = 1
        Me.gcDetalle.Text = "Detalle Contable"
        '
        'gcDetalleCheque
        '
        Me.gcDetalleCheque.Cursor = System.Windows.Forms.Cursors.Default
        Me.gcDetalleCheque.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcDetalleCheque.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.gcDetalleCheque.Location = New System.Drawing.Point(2, 22)
        Me.gcDetalleCheque.MainView = Me.gvDetalleCheque
        Me.gcDetalleCheque.Name = "gcDetalleCheque"
        Me.gcDetalleCheque.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.riglueCuenta, Me.riglueCuentaD, Me.riglueCentroCosto, Me.riglueRetenciones})
        Me.gcDetalleCheque.Size = New System.Drawing.Size(1158, 276)
        Me.gcDetalleCheque.TabIndex = 0
        Me.gcDetalleCheque.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDetalleCheque})
        '
        'gvDetalleCheque
        '
        Me.gvDetalleCheque.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvDetalleCheque.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvDetalleCheque.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvDetalleCheque.Appearance.Row.Options.UseFont = True
        Me.gvDetalleCheque.Appearance.SelectedRow.BackColor = System.Drawing.Color.Teal
        Me.gvDetalleCheque.Appearance.SelectedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvDetalleCheque.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvDetalleCheque.AppearancePrint.Row.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvDetalleCheque.AppearancePrint.Row.Options.UseFont = True
        Me.gvDetalleCheque.GridControl = Me.gcDetalleCheque
        Me.gvDetalleCheque.Name = "gvDetalleCheque"
        Me.gvDetalleCheque.NewItemRowText = "Haga Clic para Agregar un Registro"
        Me.gvDetalleCheque.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvDetalleCheque.OptionsNavigation.EnterMoveNextColumn = True
        Me.gvDetalleCheque.OptionsSelection.MultiSelect = True
        Me.gvDetalleCheque.OptionsView.ColumnAutoWidth = False
        Me.gvDetalleCheque.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top
        Me.gvDetalleCheque.OptionsView.ShowAutoFilterRow = True
        Me.gvDetalleCheque.OptionsView.ShowFooter = True
        Me.gvDetalleCheque.OptionsView.ShowGroupPanel = False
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
        'riglueCuentaD
        '
        Me.riglueCuentaD.AutoHeight = False
        Me.riglueCuentaD.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.riglueCuentaD.Name = "riglueCuentaD"
        Me.riglueCuentaD.PopupView = Me.rigluevCuentaD
        '
        'rigluevCuentaD
        '
        Me.rigluevCuentaD.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.rigluevCuentaD.Name = "rigluevCuentaD"
        Me.rigluevCuentaD.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.rigluevCuentaD.OptionsView.ShowAutoFilterRow = True
        Me.rigluevCuentaD.OptionsView.ShowGroupPanel = False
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
        'riglueRetenciones
        '
        Me.riglueRetenciones.AutoHeight = False
        Me.riglueRetenciones.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.riglueRetenciones.Name = "riglueRetenciones"
        Me.riglueRetenciones.PopupView = Me.rigluevRetenciones
        '
        'rigluevRetenciones
        '
        Me.rigluevRetenciones.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.rigluevRetenciones.Name = "rigluevRetenciones"
        Me.rigluevRetenciones.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.rigluevRetenciones.OptionsView.ShowGroupPanel = False
        '
        'xfChequeAnticipoProveedores
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1162, 612)
        Me.ControlBox = False
        Me.Controls.Add(Me.gcDetalle)
        Me.Controls.Add(Me.gcDescripcion)
        Me.Name = "xfChequeAnticipoProveedores"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Anticipo a Proveedores x Cheque"
        CType(Me.tNumero.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tEnletras.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcDescripcion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcDescripcion.ResumeLayout(False)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.ceCajaChica.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueProveedor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevProveedor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueBanco.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevBanco, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tMoneda.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCuentaB.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCuentaC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.glueEncargado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gluevEncargado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        CType(Me.deFechaEmision.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.deFechaEmision.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teST.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teNoFactura.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teRazonSocial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teRUC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcEliminarDAC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcEliminarDAC.ResumeLayout(False)
        Me.gcEliminarDAC.PerformLayout()
        CType(Me.seCuentaDetalle.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.meConcepto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.teTCP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teCiudadCheque.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tid.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tBeneficiario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tCambio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tNumeroC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcControles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcControles.ResumeLayout(False)
        CType(Me.gcDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcDetalle.ResumeLayout(False)
        CType(Me.gcDetalleCheque, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDetalleCheque, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueCuenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevCuenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueCuentaD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevCuentaD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueCentroCosto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevCentroCosto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.riglueRetenciones, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rigluevRetenciones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents tNumero As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tEnletras As DevExpress.XtraEditors.TextEdit
    Friend WithEvents deFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents gcDescripcion As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teCiudadCheque As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbmoneda As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tNumeroC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lbBanco As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gcDetalle As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcDetalleCheque As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetalleCheque As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents meConcepto As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tid As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents acMensajes As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents tCambio As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcControles As DevExpress.XtraEditors.GroupControl
    Friend WithEvents SbImprimir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbDetalle As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCC As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents tBeneficiario As DevExpress.XtraEditors.TextEdit
    Friend WithEvents gcEliminarDAC As DevExpress.XtraEditors.GroupControl
    Friend WithEvents seCuentaDetalle As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents sbEliminarDAC As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbNuevo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents sbCambiarFecha As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents lbltextocombos As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueProveedor As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevProveedor As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents glueBanco As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevBanco As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents tMoneda As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tCuentaB As DevExpress.XtraEditors.TextEdit
    Friend WithEvents tCuentaC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents sbGuardarTodo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teTCP As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl17 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents deFechaEmision As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl16 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teST As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl15 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teNoFactura As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teRazonSocial As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teRUC As DevExpress.XtraEditors.TextEdit
    Friend WithEvents riglueCuenta As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevCuenta As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents riglueCuentaD As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevCuentaD As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents sbActualizarProveedores As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents riglueCentroCosto As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevCentroCosto As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents glueEncargado As DevExpress.XtraEditors.GridLookUpEdit
    Friend WithEvents gluevEncargado As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ceCajaChica As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents riglueRetenciones As DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Friend WithEvents rigluevRetenciones As DevExpress.XtraGrid.Views.Grid.GridView
End Class
