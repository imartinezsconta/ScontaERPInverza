Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports Entidades
Imports Negocio
Imports System.IO
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors

Public Class xfafClasificacionAF
    Dim objnFG As New nFuncionesGenerales
    Dim objeCF As New eafClasificacion
    Dim objnCF As New nafClasificacion
    Dim Busqueda As String
    Dim Guardado As Boolean = False

#Region "Metodos"
    Private Sub Limpiar()
        txtClasificiacion.Text = String.Empty
        glueClasificacionPadre.EditValue = "-1"
        'glueClasificacionPadre.EditValue = String.Empty
        txtDescripcion.Text = String.Empty
        txtVidaUtil.Text = String.Empty
        teAbreviacion.EditValue = String.Empty
        chkTransaccional.Checked = False
        glueCCActivo.EditValue = String.Empty
        glueCCActivo.EditValue = String.Empty
        glueCCDepAcum.EditValue = String.Empty
        glueCCDepAcum.EditValue = String.Empty
        glueCCGastosDep.EditValue = String.Empty
        glueCCGastosDep.EditValue = String.Empty
        glueCCGananciaVenta.EditValue = String.Empty
        glueCCGananciaVenta.EditValue = String.Empty
        glueCCPerdidaVenta.EditValue = String.Empty
        glueCCPerdidaVenta.EditValue = String.Empty
        glueCCCaja.EditValue = String.Empty
        glueCCCaja.EditValue = String.Empty
        glueCCRevaluacion.EditValue = String.Empty
        glueCCGastosDonacion.EditValue = String.Empty
        glueCCPerdidaDaño.EditValue = String.Empty
    End Sub

    Private Function CargarCatalogo() As DataSet
        Dim ds As New DataSet
        objnFG.ConsultaEspecial(ds, (String.Format("Select * from afClasificacion Where id_empresa = {0} order by Clasificacion", IdEmpresa)), "afClasificacion")
        Return ds
    End Function

    Private Sub CargarClasificacionesPadres()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select  Clasificacion
                                                    ,ClasificacionPadre
                                                    ,Nivel
                                                    ,Descripcion
                                                    ,Abreviacion
                                                    ,VidaUtil
                                                    ,Transaccional
                                                    ,Activa
                                                    ,CCActivo
                                                    ,CCDepAcum
                                                    ,CCGastosDep
                                                    ,CCGananciaVenta
                                                    ,CCPerdidaVenta
                                                    ,CCCaja
                                                    ,CCRevaluacion
                                                    ,CCGastosDonacion
                                                    ,CCPerdidaDaño
                                            from afClasificacion 
                                            Where id_empresa = {0} Order By Clasificacion", IdEmpresa), "afClasificacion")
        If (ds.Tables(0).Rows.Count > 0) Then
            glueClasificacionPadre.Properties.View.OptionsView.ColumnAutoWidth = False
            glueClasificacionPadre.Properties.View.Columns.Clear()
            glueClasificacionPadre.Properties.DataSource = ds.Tables(0)
            glueClasificacionPadre.Properties.ValueMember = "Clasificacion"
            glueClasificacionPadre.Properties.DisplayMember = "Descripcion"
            glueClasificacionPadre.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevClasificacion.BestFitColumns()
            glueClasificacionPadre.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        End If

        ds = objnFG.Consultas(String.Format("Select  Clasificacion
                                                    ,ClasificacionPadre
                                                    ,Nivel
                                                    ,Descripcion
                                                    ,Abreviacion
                                                    ,VidaUtil
                                                    ,Transaccional
                                                    ,Activa
                                                    ,CCActivo
                                                    ,CCDepAcum
                                                    ,CCGastosDep
                                                    ,CCGananciaVenta
                                                    ,CCPerdidaVenta
                                                    ,CCCaja
                                                    ,CCRevaluacion
                                                    ,CCGastosDonacion
                                                    ,CCPerdidaDaño
                                            from afClasificacion 
                                            Where id_empresa = {0} Order By Clasificacion", IdEmpresa), "afClasificacion")
        If (ds.Tables(0).Rows.Count > 0) Then
            gvRegistros.Columns.Clear()
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.BestFitColumns()
        End If

        ds = objnFG.Consultas(String.Format("Select Cuenta,
                                                    CuentaPadre,
                                                    Nivel,
                                                    Descripcion,
                                                    Naturaleza,
                                                    Transaccional,
                                                    Activa,
                                                    Dolarizada,
                                                    BG,
                                                    ER,
                                                    IdTipoCuenta,
                                                    TipoConversion,
                                                    Regulada
                                            From cCatalogoContable 
                                            Where id_empresa = {0} Order By Cuenta", IdEmpresa), "cCatalogoContable")
        If (ds.Tables(0).Rows.Count > 0) Then
            'Cuenta Contable Activo
            glueCCActivo.Properties.View.Columns.Clear()
            glueCCActivo.Properties.DataSource = ds.Tables(0)
            glueCCActivo.Properties.ValueMember = "Cuenta"
            glueCCActivo.Properties.DisplayMember = "Descripcion"
            glueCCActivo.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCCActivo.BestFitColumns()
            glueCCActivo.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            'Cuenta Contable Depreciación Acumulada
            glueCCDepAcum.Properties.View.Columns.Clear()
            glueCCDepAcum.Properties.DataSource = ds.Tables(0)
            glueCCDepAcum.Properties.ValueMember = "Cuenta"
            glueCCDepAcum.Properties.DisplayMember = "Descripcion"
            glueCCDepAcum.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCCDepAcum.BestFitColumns()
            glueCCDepAcum.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            'Cuenta Contable Gastos por Depreciación
            glueCCGastosDep.Properties.View.Columns.Clear()
            glueCCGastosDep.Properties.DataSource = ds.Tables(0)
            glueCCGastosDep.Properties.ValueMember = "Cuenta"
            glueCCGastosDep.Properties.DisplayMember = "Descripcion"
            glueCCGastosDep.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCCGastosDep.BestFitColumns()
            glueCCGastosDep.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            'Cuenta Contable de Ganancia por Venta
            glueCCGananciaVenta.Properties.View.Columns.Clear()
            glueCCGananciaVenta.Properties.DataSource = ds.Tables(0)
            glueCCGananciaVenta.Properties.ValueMember = "Cuenta"
            glueCCGananciaVenta.Properties.DisplayMember = "Descripcion"
            glueCCGananciaVenta.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCCGananciaVenta.BestFitColumns()
            glueCCGananciaVenta.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            'Cuenta Contable por Pérdida en Venta
            glueCCPerdidaVenta.Properties.View.Columns.Clear()
            glueCCPerdidaVenta.Properties.DataSource = ds.Tables(0)
            glueCCPerdidaVenta.Properties.ValueMember = "Cuenta"
            glueCCPerdidaVenta.Properties.DisplayMember = "Descripcion"
            glueCCPerdidaVenta.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCCPerdidaVenta.BestFitColumns()
            glueCCPerdidaVenta.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            'Cuenta Contable Caja
            glueCCCaja.Properties.View.Columns.Clear()
            glueCCCaja.Properties.DataSource = ds.Tables(0)
            glueCCCaja.Properties.ValueMember = "Cuenta"
            glueCCCaja.Properties.DisplayMember = "Descripcion"
            glueCCCaja.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCCCaja.BestFitColumns()
            glueCCCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            'Cuenta Contable por Revaluación
            glueCCRevaluacion.Properties.View.Columns.Clear()
            glueCCRevaluacion.Properties.DataSource = ds.Tables(0)
            glueCCRevaluacion.Properties.ValueMember = "Cuenta"
            glueCCRevaluacion.Properties.DisplayMember = "Descripcion"
            glueCCRevaluacion.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCCRevaluacion.BestFitColumns()
            glueCCRevaluacion.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            'Cuenta Contable de Gastos por Donación
            glueCCGastosDonacion.Properties.View.Columns.Clear()
            glueCCGastosDonacion.Properties.DataSource = ds.Tables(0)
            glueCCGastosDonacion.Properties.ValueMember = "Cuenta"
            glueCCGastosDonacion.Properties.DisplayMember = "Descripcion"
            glueCCGastosDonacion.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCCGastosDonacion.BestFitColumns()
            glueCCGastosDonacion.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            'Cuenta Contable de Gastos por Daño
            glueCCPerdidaDaño.Properties.View.Columns.Clear()
            glueCCPerdidaDaño.Properties.DataSource = ds.Tables(0)
            glueCCPerdidaDaño.Properties.ValueMember = "Cuenta"
            glueCCPerdidaDaño.Properties.DisplayMember = "Descripcion"
            glueCCPerdidaDaño.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCCPerdidaDaño.BestFitColumns()
            glueCCPerdidaDaño.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        End If
    End Sub

    Private Sub cargardatos()
        Dim ds As New DataSet
        ds = CargarCatalogo()

        If (ds.Tables(0).Rows.Count > 0) Then
            TreeList1.DataSource = ds
        End If
        TreeList1.CollapseAll()
        TreeList1.FocusedNode = Nothing
        CargarClasificacionesPadres()
    End Sub

    'Valida si la clasificacion ya tiene hijos para evitar se seleccion transaccional
    Private Sub TieneHijos(ByVal Clasificacion As String)
        Dim ds As New DataSet
        objnFG.ConsultaEspecial(ds, (String.Format("SELECT * from dbo.afClasificacion WHERE id_empresa = {0} AND ClasificacionPadre = '{1}'", IdEmpresa, Clasificacion)), "afClasificacion")
        If (ds.Tables(0).Rows.Count > 0) Then
            MessageBox.Show("La clasificación no puede ser transaccional porque posee hijos.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
    End Sub

    'Valida si esta asignado a un activo
    Private Function VerificaEliminarClasificacion(ByVal Clasificacion As String) As Integer
        Dim ds As New DataSet
        Dim resultado As Integer = 0
        objnFG.ConsultaEspecial(ds, (String.Format("SELECT * from dbo.afClasificacion WHERE id_empresa= {0} AND ClasificacionPadre='{1}'", IdEmpresa, Clasificacion)), "afClasificacion")
        If (ds.Tables(0).Rows.Count > 0) Then
            resultado = 1
        End If
        ds = New DataSet
        objnFG.ConsultaEspecial(ds, (String.Format("SELECT * from dbo.afActivosFijosDetalle WHERE id_empresa= {0} AND Clasificacion='{1}'", IdEmpresa, Clasificacion)), "afClasificacion")
        If (ds.Tables(0).Rows.Count > 0) Then
            resultado = 2
        End If
        Return resultado
    End Function

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcDetalles.Enabled = Not Opc

        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Not Opc
        wuiBotones.Buttons(3).Properties.Enabled = Not Opc
        wuiBotones.Buttons(4).Properties.Enabled = Not Opc
        wuiBotones.Buttons(5).Properties.Enabled = Opc
        wuiBotones.Buttons(6).Properties.Enabled = Opc

        TreeList1.Enabled = Opc
    End Sub

    'Habilitamos los campos de cuentas si la clasificacion es transaccional
    'Sino es transaccional se deshabilita
    Private Sub HabilitarParametrosCuentas(ByVal Parametro As Boolean)
        txtVidaUtil.Enabled = Parametro
        glueCCActivo.Enabled = Parametro
        glueCCDepAcum.Enabled = Parametro
        glueCCGastosDep.Enabled = Parametro
        glueCCGananciaVenta.Enabled = Parametro
        glueCCPerdidaVenta.Enabled = Parametro
        glueCCCaja.Enabled = Parametro
        glueCCRevaluacion.Enabled = Parametro
        glueCCGastosDonacion.Enabled = Parametro
        glueCCPerdidaDaño.Enabled = Parametro
    End Sub

    Private Function Validar() As Boolean
        Dim ds As New DataSet

        Validar = True
        If txtDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("La Descripción de la clasifición de activo fijo es requerida, por favor, ingrese un valor adecuado", vbOKOnly, "Advertencia")
            txtDescripcion.Select()
        ElseIf teAbreviacion.EditValue = vbNullString Then
            Validar = False
            MsgBox("La Abreviación no puede ser un campo vacío, por favor ingrese como máximo 5 dígitos", vbOKOnly, "Advertencia")
            teAbreviacion.Select()
        End If
    End Function

    'Construimos el objeto a guardar
    Private Sub CargarObjeto()
        objeCF.IdEmpresa = IdEmpresa
        objeCF.Clasificacion = txtClasificiacion.Text
        objeCF.ClasificacionPadre = IIf(String.IsNullOrEmpty(glueClasificacionPadre.EditValue), String.Empty, glueClasificacionPadre.EditValue.ToString)
        objeCF.Nivel = 0
        objeCF.Descripcion = txtDescripcion.Text
        objeCF.Abrevicacion = teAbreviacion.EditValue
        objeCF.VidaUtil = txtVidaUtil.Text
        objeCF.Transaccional = chkTransaccional.Checked
        objeCF.Activa = True
        objeCF.CCRevaluacion = IIf(glueCCRevaluacion.EditValue = "-1", "", glueCCRevaluacion.EditValue) 'IIf(String.IsNullOrEmpty(glueCCRevaluacion.EditValue.ToString), String.Empty, glueCCRevaluacion.EditValue.ToString)
        objeCF.CCActivo = IIf(glueCCActivo.EditValue Is Nothing, "", glueCCActivo.EditValue) 'IIf(String.IsNullOrEmpty(glueCCActivo.EditValue), String.Empty, glueCCActivo.EditValue.ToString)
        objeCF.CCDepAcum = IIf(glueCCDepAcum.EditValue Is Nothing, "", glueCCDepAcum.EditValue) 'IIf(String.IsNullOrEmpty(glueCCDepAcum.EditValue), String.Empty, glueCCDepAcum.EditValue.ToString)
        objeCF.CCGastosDep = IIf(glueCCGastosDep.EditValue Is Nothing, "", glueCCGastosDep.EditValue) 'IIf(String.IsNullOrEmpty(glueCCGastosDep.EditValue), String.Empty, glueCCGastosDep.EditValue.ToString)
        objeCF.CCGananciaVenta = IIf(glueCCGananciaVenta.EditValue Is Nothing, "", glueCCGananciaVenta.EditValue) 'IIf(String.IsNullOrEmpty(glueCCGananciaVenta.EditValue), String.Empty, glueCCGananciaVenta.EditValue.ToString)
        objeCF.CCPerdidaVenta = IIf(glueCCPerdidaVenta.EditValue Is Nothing, "", glueCCPerdidaVenta.EditValue) 'IIf(String.IsNullOrEmpty(glueCCPerdidaVenta.EditValue), String.Empty, glueCCPerdidaVenta.EditValue.ToString)
        objeCF.CCCaja = IIf(glueCCCaja.EditValue Is Nothing, "", glueCCCaja.EditValue) 'IIf(String.IsNullOrEmpty(glueCCCaja.EditValue), String.Empty, glueCCCaja.EditValue.ToString)
        objeCF.CCGastosDonacion = IIf(glueCCGastosDonacion.EditValue Is Nothing, "", glueCCGastosDonacion.EditValue) 'IIf(String.IsNullOrEmpty(glueCCGastosDonacion.EditValue), String.Empty, glueCCGastosDonacion.EditValue.ToString)
        objeCF.CCPerdidaDaño = IIf(glueCCPerdidaDaño.EditValue Is Nothing, "", glueCCPerdidaDaño.EditValue) 'IIf(String.IsNullOrEmpty(glueCCGastosDonacion.EditValue), String.Empty, glueCCGastosDonacion.EditValue.ToString)
        objeCF.Uc = Usuario
        objeCF.Um = Usuario
    End Sub

#End Region

#Region "Acciones"
    Private Sub xfafClasificacionAF_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            With Me.glueCCActivo.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCCaja.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCDepAcum.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCGananciaVenta.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCGastosDep.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCGastosDonacion.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCPerdidaDaño.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCPerdidaVenta.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCRevaluacion.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueClasificacionPadre.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            cargardatos()
            Habilitar(True)
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Crear"
                    Dim node As DevExpress.XtraTreeList.Nodes.TreeListNode

                    node = TreeList1.FocusedNode
                    Try
                        If node Is Nothing Then
                            Limpiar()
                            Habilitar(False)
                            HabilitarParametrosCuentas(True)
                            txtClasificiacion.Text = ""
                            glueClasificacionPadre.EditValue = ""
                            txtDescripcion.Text = ""
                            teAbreviacion.EditValue = ""
                            txtDescripcion.Select()
                            txtClasificiacion.Enabled = True
                            glueClasificacionPadre.Enabled = True
                            chkTransaccional.Checked = True
                            chkTransaccional.Enabled = True
                            txtVidaUtil.EditValue = 1
                        Else
                            If node.GetValue(colTransaccional) = True Then
                                MsgBox("No se puede crear otro subnivel de clasificación.")
                            Else
                                Limpiar()
                                Habilitar(False)
                                HabilitarParametrosCuentas(True)
                                txtClasificiacion.Text = ""
                                glueClasificacionPadre.EditValue = node.GetValue(Clasificacion)
                                txtDescripcion.Text = ""
                                teAbreviacion.EditValue = ""
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Crear N1"
                    Try
                        Limpiar()
                        Habilitar(False)
                        HabilitarParametrosCuentas(True)
                        txtClasificiacion.Enabled = False
                        txtClasificiacion.Text = String.Empty
                        glueClasificacionPadre.EditValue = String.Empty
                        glueClasificacionPadre.Enabled = False
                        chkTransaccional.Checked = False
                        chkTransaccional.Enabled = True
                        txtVidaUtil.EditValue = 1
                        txtDescripcion.Select()
                        teAbreviacion.EditValue = ""
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Guardar"
                    If Validar() Then
                        Try
                            CargarObjeto()
                            objnCF.spafClasificacion(objeCF)
                            Guardado = True
                            MsgBox("Operación realizada con éxito.", vbOKOnly, "Felicidades")
                            Busqueda = objeCF.Clasificacion.ToString
                            cargardatos()
                            Limpiar()
                            Habilitar(True)
                            TreeList1.ExpandAll()
                            TreeList1.FocusedNode = TreeList1.FindNodeByFieldValue("Cuenta", Busqueda.ToString)
                            Guardado = False
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If
                Case "Cancelar"
                    Guardado = True
                    Limpiar()
                    Habilitar(True)
                    Guardado = False
                Case "Eliminar"
                    Dim Resultado As Integer
                    Resultado = VerificaEliminarClasificacion(txtClasificiacion.Text)

                    If (Resultado = 0) Then
                        objnFG.EjecutarComando(String.Format("  BEGIN TRAN
                                                                BEGIN TRY      
	                                                                DELETE
	                                                                FROM dbo.afClasificacion
	                                                                WHERE id_empresa = {0} AND Clasificacion = '{1}'
	                                                                COMMIT TRAN		
                                                                END TRY	
                                                                BEGIN CATCH	
	                                                                RAISERROR('Error al intentar eliminar el registro.', 16, 1)	
	                                                                ROLLBACK TRAN
                                                                END CATCH", IdEmpresa, txtClasificiacion.Text))
                        MessageBox.Show("Registro eliminado con éxito.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        cargardatos()
                        Limpiar()
                        Habilitar(True)
                    End If
                    If (Resultado = 1) Then
                        MessageBox.Show("La clasificación no puede ser eliminada porque posee hijo(s).", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                    If (Resultado = 2) Then
                        MessageBox.Show("La clasificación no puede ser eliminada porque ya esta asociada a un activo.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
                    'Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrafClasificacion

                    Informe.xrRazonSocial.Text = RazonSocial
                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.DataSource = Nothing

                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT
                                                                                 Clasificacion
                                                                                ,Descripcion
                                                                                ,Abreviacion
                                                                                ,Transaccional
                                                                                ,VidaUtil
                                                                                ,CCActivo
                                                                                ,CCDepAcum
                                                                                ,CCGastosDep
                                                                                ,CCGananciaVenta
                                                                                ,CCPerdidaVenta
                                                                                ,CCCaja
                                                                                ,CCRevaluacion
                                                                                ,CCGastosDonacion
                                                                                ,CCPerdidaDaño
                                                                       FROM dbo.afClasificacion
                                                                       WHERE id_empresa = {0}",
                                                                       IdEmpresa), "afClasificacion")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                        Dim ms As New MemoryStream(Img)
                        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                        Informe.xrpbLogo.Image = Image.FromStream(ms)
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        'Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MessageBox.Show("No hay datos que imprimir.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub chkTransaccional_CheckedChanged(sender As Object, e As EventArgs)
        Try
            If (Guardado = False) Then
                'Validamos si tiene hijos
                TieneHijos(txtClasificiacion.Text)
                'Segun el estado del campo transaccional, habilitamos o deshabilitamos los campos cuenta
                HabilitarParametrosCuentas(Me.chkTransaccional.Checked)
            End If
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gluevCCActivo_RowClick(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs)
        If (gluevCCActivo.GetFocusedRowCellValue("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
    End Sub

    Private Sub gluevCCDepAcum_RowClick(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs)
        If (gluevCCDepAcum.GetFocusedRowCellValue("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
    End Sub

    Private Sub gluevCCGastosDep_RowClick(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs)
        If (gluevCCGastosDep.GetFocusedRowCellValue("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
    End Sub

    Private Sub gluevCCGananciaVenta_RowClick(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs)
        If (gluevCCGananciaVenta.GetFocusedRowCellValue("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
    End Sub

    Private Sub gluevCCPerdidaVenta_RowClick(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs)
        If (gluevCCPerdidaVenta.GetFocusedRowCellValue("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
    End Sub

    Private Sub gluevCCCaja_RowClick(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs)
        If (gluevCCCaja.GetFocusedRowCellValue("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
    End Sub

    Private Sub gluevCCRevaluacion_RowClick(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs)
        If (gluevCCRevaluacion.GetFocusedRowCellValue("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
    End Sub

    Private Sub gluevCCGastosDonacion_RowClick(sender As Object, e As RowClickEventArgs)
        If (gluevCCGastosDonacion.GetFocusedRowCellValue("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
    End Sub

    Private Sub gluevCCPerdidaDaño_RowClick(sender As Object, e As RowClickEventArgs)
        If (gluevCCPerdidaDaño.GetFocusedRowCellValue("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
    End Sub

    Private Sub SplitterControl1_SplitterMoved(sender As Object, e As SplitterEventArgs)

    End Sub

    Private Sub TreeList1_DoubleClick_1(sender As Object, e As EventArgs) Handles TreeList1.DoubleClick
        Try
            Limpiar()
            Habilitar(False)

            Dim ds As New DataSet
            Dim dt As New DataSet

            Dim node As DevExpress.XtraTreeList.Nodes.TreeListNode

            node = sender.focusednode

            ds = objnFG.Consultas(String.Format("Select Coalesce(Count(*),0)
                                                 From afActivosFijosDetalle
                                                 Where id_empresa = {0} And
                                                 Clasificacion Like '{1}%';", IdEmpresa,
                                                                          node.GetValue(Clasificacion)), "VC")

            dt = objnFG.Consultas(String.Format("   SELECT	COALESCE(COUNT(*),0)
                                                    FROM afClasificacion AS ac
                                                    WHERE ac.id_empresa = {0} AND 
                                                    ac.Clasificacion LIKE '{1}%'", IdEmpresa,
                                                                                   node.GetValue(Clasificacion)), "VHC")

            txtClasificiacion.Text = node.GetValue(Clasificacion)
            glueClasificacionPadre.EditValue = node.GetValue(ClasificacionPadre)
            txtDescripcion.Text = node.GetValue(Descripcion)
            teAbreviacion.EditValue = node.GetValue(Abreviacion)
            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                MsgBox("No se puede habilitar el campo Vida Útil, porque ya existen Activos asociados a esta Clasificación", vbOKOnly, "Advertencia")
                txtVidaUtil.Enabled = False
            Else
                If dt.Tables(0).Rows(0).Item(0) > 1 Then
                    MsgBox("No se puede habilitar el campo Vida Útil, porque esta Clasificación ya tiene hijos", vbOKOnly, "Advertencia")
                    txtVidaUtil.Enabled = False
                Else
                    txtVidaUtil.Enabled = True
                End If
            End If
            txtVidaUtil.Text = node.GetValue(VidaUtil)
            chkTransaccional.Checked = node.GetValue(colTransaccional)
            glueCCRevaluacion.EditValue = IIf(IsDBNull(node.GetValue(CCRevaluacion)), "-1", node.GetValue(CCRevaluacion))
            glueCCActivo.EditValue = IIf(IsDBNull(node.GetValue(CCActivo)), "-1", node.GetValue(CCActivo))
            glueCCDepAcum.EditValue = IIf(IsDBNull(node.GetValue(CCDepAcum)), "-1", node.GetValue(CCDepAcum))
            glueCCGastosDep.EditValue = IIf(IsDBNull(node.GetValue(CCGastosDep)), "-1", node.GetValue(CCGastosDep))
            glueCCGananciaVenta.EditValue = IIf(IsDBNull(node.GetValue(CCGananciaVenta)), "-1", node.GetValue(CCGananciaVenta))
            glueCCPerdidaVenta.EditValue = IIf(IsDBNull(node.GetValue(CCPerdidaVenta)), "-1", node.GetValue(CCPerdidaVenta))
            glueCCCaja.EditValue = IIf(IsDBNull(node.GetValue(CCCaja)), "-1", node.GetValue(CCCaja))
            glueCCGastosDonacion.EditValue = IIf(IsDBNull(node.GetValue(CCGastosDonacion)), "-1", node.GetValue(CCGastosDonacion))
            glueCCPerdidaDaño.EditValue = IIf(IsDBNull(node.GetValue(CCPerdidaDaño)), "-1", node.GetValue(CCPerdidaDaño))
            txtDescripcion.Focus()
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCCActivo_CloseUp(sender As Object, e As CloseUpEventArgs) Handles glueCCActivo.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.AcceptValue = False
        Else
            e.AcceptValue = True
        End If
    End Sub

    Private Sub glueCCCaja_CloseUp(sender As Object, e As CloseUpEventArgs) Handles glueCCCaja.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.AcceptValue = False
        Else
            e.AcceptValue = True
        End If
    End Sub

    Private Sub glueCCDepAcum_CloseUp(sender As Object, e As CloseUpEventArgs) Handles glueCCDepAcum.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.AcceptValue = False
        Else
            e.AcceptValue = True
        End If
    End Sub

    Private Sub glueCCGananciaVenta_CloseUp(sender As Object, e As CloseUpEventArgs) Handles glueCCGananciaVenta.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.AcceptValue = False
        Else
            e.AcceptValue = True
        End If
    End Sub

    Private Sub glueCCGastosDep_CloseUp(sender As Object, e As CloseUpEventArgs) Handles glueCCGastosDep.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.AcceptValue = False
        Else
            e.AcceptValue = True
        End If
    End Sub

    Private Sub glueCCGastosDonacion_CloseUp(sender As Object, e As CloseUpEventArgs) Handles glueCCGastosDonacion.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.AcceptValue = False
        Else
            e.AcceptValue = True
        End If
    End Sub

    Private Sub glueCCPerdidaDaño_CloseUp(sender As Object, e As CloseUpEventArgs) Handles glueCCPerdidaDaño.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.AcceptValue = False
        Else
            e.AcceptValue = True
        End If
    End Sub

    Private Sub glueCCPerdidaVenta_CloseUp(sender As Object, e As CloseUpEventArgs) Handles glueCCPerdidaVenta.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.AcceptValue = False
        Else
            e.AcceptValue = True
        End If
    End Sub

    Private Sub glueCCRevaluacion_CloseUp(sender As Object, e As CloseUpEventArgs) Handles glueCCRevaluacion.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            e.AcceptValue = False
        Else
            e.AcceptValue = True
        End If
    End Sub
#End Region

End Class
