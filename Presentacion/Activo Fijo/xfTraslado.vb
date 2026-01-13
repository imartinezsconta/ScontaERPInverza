Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports Negocio
Imports Entidades
Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors

Public Class xfTraslado
    Dim objnFG As New nFuncionesGenerales
    Dim objnTD As New nafTraslado
    Dim _IdTraslado As Integer = 0

#Region "Metodos"
    Private Sub CargarListado()
        Dim ds As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        gcRegistros.DataSource = Nothing
        gvRegistros.Columns.Clear()
        gvDetalle.Columns.Clear()

        ds = objnFG.Consultas(String.Format("SELECT T.[id_empresa]
                                                   ,T.[IdTraslado]
                                                   ,T.[IdEmpleado]
	                                               ,C.[No Cedula]
	                                               ,C.[Nombre Completo]
                                                   ,T.[Fecha]
                                                   ,T.[Descripcion]
                                                   ,T.[Tipo Asignacion]
                                                   ,T.Aplicado
                                            FROM [dbo].[afTraslado] T 
                                            INNER JOIN dbo.dhColaborador C ON   
                                                T.IdEmpleado = C.IdEmpleado AND 
                                                T.id_empresa = C.id_Empresa
                                            WHERE T.id_empresa = {0} AND T.[Fecha] >= '{1}' 
                                            AND T.[Fecha] <= '{2}'", IdEmpresa, Fi, Ff), "afTraslado")
        If ds.Tables("afTraslado").Rows.Count > 0 Then
            objnFG.ConsultaEspecial(ds, String.Format("Select   Q1.id_empresa,
                                                                Q1.IdTraslado,
                                                                Q1.Etiqueta,
                                                                Q1.IdEmpleadoOrigen,
                                                                Q2.[Nombre Completo],
                                                                Q1.Estado,
                                                                Q1.Observacion,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                      From afTrasladoDetalle Q1
                                                      Inner Join dhColaborador Q2 ON
                                                            Q1.id_empresa = Q2.id_empresa AND
                                                            Q1.IdEmpleadoOrigen = Q2.IdEmpleado
                                                      Where Q1.id_empresa = {0}", IdEmpresa), "afDTraslado")
            ds.Relations.Add("Maestro-Detalle", ds.Tables("afTraslado").Columns("IdTraslado"), ds.Tables("afDTraslado").Columns("IdTraslado"), False)
            gcRegistros.DataSource = ds.Tables("afTraslado")
            gvRegistros.OptionsView.ColumnAutoWidth = False
            gvDetalle.OptionsView.ColumnAutoWidth = False
            gvRegistros.Columns("No Cedula").Width = 150
            gvRegistros.Columns("Nombre Completo").Width = 300
            gvRegistros.Columns("Fecha").Width = 150
            gvRegistros.Columns("Descripcion").Width = 500
            gvRegistros.Columns("Tipo Asignacion").Width = 150
            gvRegistros.BestFitColumns()
            gvDetalle.BestFitColumns()
            gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
        End If
    End Sub

    Private Sub CargaListadoActivos()
        Dim ds As New DataSet

        gcOrigen.DataSource = Nothing
        gvOrigen.Columns.Clear()

        ds = objnFG.Consultas(String.Format("SELECT 
                                                    AFD.IdLoteDetalle
                                                   ,AFD.Descripcion Nombre
                                                   ,AFD.Etiqueta
                                                   ,AD.Estado
                                                   ,'' Observacion
                                            FROM [dbo].[afAsignacion] A 
                                            INNER JOIN dbo.afAsignacionDetalle AD ON 
                                                A.IdAsignacion = AD.IdAsignacion AND 
                                                A.id_empresa = AD.id_empresa 
                                            INNER JOIN dbo.dhColaborador C ON 
                                                A.IdEmpleado = C.IdEmpleado AND 
                                                A.id_empresa = C.id_Empresa
                                            INNER JOIN dbo.afActivosFijosDetalle AFD ON 
                                                AD.Etiqueta = AFD.Etiqueta AND 
                                                AD.id_empresa = AFD.id_empresa
                                            WHERE A.id_empresa = {0} AND C.[IdEmpleado] = {1} AND AFD.Estado = 1 
                                            AND (AD.Estado != 'Baja' AND AD.Estado != 'Reasignado')
                                            UNION ALL
                                            SELECT 
                                                    AFD.IdLoteDetalle
                                                    ,AFD.Descripcion Nombre
                                                    ,AFD.Etiqueta
                                                    ,TD.Estado
                                                    ,TD.Observacion
                                            FROM [dbo].[afTraslado] T 
                                            INNER JOIN dbo.afTrasladoDetalle TD ON 
                                                T.IdTraslado = TD.IdTraslado AND 
                                                T.id_empresa = TD.id_empresa
                                            INNER JOIN dbo.dhColaborador C ON 
                                                T.IdEmpleado = C.IdEmpleado AND 
                                                T.id_empresa = C.id_Empresa
                                            INNER JOIN dbo.afActivosFijosDetalle AFD ON 
                                                TD.Etiqueta = AFD.Etiqueta AND 
                                                TD.id_empresa = AFD.id_empresa
                                            WHERE T.id_empresa = {0} AND C.[IdEmpleado] = {1} AND AFD.Estado = 1",
                                            IdEmpresa,
                                            glueColaboradorOrigen.EditValue), "AsignacionesTraslados")
        gvOrigen.Columns.Clear()
        gcOrigen.DataSource = ds.Tables(0)
        gvOrigen.OptionsView.ColumnAutoWidth = False
        gvOrigen.Columns("Nombre").Width = 500
        gvOrigen.Columns("Nombre").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvOrigen.Columns("Nombre").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvOrigen.Columns("Nombre").OptionsColumn.AllowEdit = False
        gvOrigen.Columns("Nombre").OptionsColumn.AllowFocus = False
        gvOrigen.Columns("Nombre").AppearanceCell.BackColor = Color.LightGray
        gvOrigen.Columns("Etiqueta").Width = 200
        gvOrigen.Columns("Etiqueta").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvOrigen.Columns("Etiqueta").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvOrigen.Columns("Etiqueta").OptionsColumn.AllowEdit = False
        gvOrigen.Columns("Etiqueta").OptionsColumn.AllowFocus = False
        gvOrigen.Columns("Etiqueta").AppearanceCell.BackColor = Color.LightGray
        gvOrigen.Columns("Estado").Width = 100
        gvOrigen.Columns("Estado").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvOrigen.Columns("Estado").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvOrigen.Columns("Estado").OptionsColumn.AllowEdit = False
        gvOrigen.Columns("Estado").OptionsColumn.AllowFocus = False
        gvOrigen.Columns("Estado").AppearanceCell.BackColor = Color.LightGray
        gvOrigen.Columns("Observacion").Width = 400
        gvOrigen.Columns("Observacion").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvOrigen.Columns("Observacion").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near


    End Sub

    Private Sub CargarComboBoxes()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("SELECT
                                                     C.[IdEmpleado]
	                                                ,C.[No Cedula]
                                                    ,C.[Nombre Completo]
		                                            ,C.IdDepartamento
		                                            ,D.Nombre Departamento
                                            FROM [dbo].[dhColaborador] C 
                                            INNER JOIN dhDepartamentos D ON 
                                                C.IdDepartamento = D.IdDepartamento AND 
                                                C.id_empresa = D.id_empresa
                                            Where C.id_empresa = {0} AND
                                            C.[Estado Empleado] IN (1,2,3);", IdEmpresa), "Colaboradores")
        gluevColaborador.Columns.Clear()
        glueColaborador.Properties.DataSource = ds.Tables(0)
        glueColaborador.Properties.ValueMember = "IdEmpleado"
        glueColaborador.Properties.DisplayMember = "Nombre Completo"
        gluevColaborador.OptionsView.ColumnAutoWidth = False
        gluevColaborador.BestFitColumns()
        glueColaborador.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        gluevColaboradorOrigen.Columns.Clear()
        glueColaboradorOrigen.Properties.DataSource = ds.Tables(0)
        glueColaboradorOrigen.Properties.ValueMember = "IdEmpleado"
        glueColaboradorOrigen.Properties.DisplayMember = "Nombre Completo"
        gluevColaboradorOrigen.OptionsView.ColumnAutoWidth = False
        gluevColaboradorOrigen.BestFitColumns()
        glueColaboradorOrigen.Properties.BestFitMode = BestFitMode.BestFitResizePopup

    End Sub

    Private Sub CargarDetalle(ByVal IdTraslado As Integer)
        Dim ds As New DataSet

        'Carga detalle del activo
        ds = objnFG.Consultas(String.Format("SELECT AFD.Etiqueta
												   ,TD.IdEmpleadoOrigen
                                                   ,AFD.Descripcion Nombre
                                                   ,TD.Estado
                                                   ,TD.Observacion
                                            FROM [dbo].[afTraslado] T 
                                            INNER JOIN dbo.dhColaborador C ON 
                                                T.IdEmpleado = C.IdEmpleado AND 
                                                T.id_empresa = C.id_Empresa
                                            INNER JOIN dbo.afTrasladoDetalle TD ON 
                                                T.IdTraslado = TD.IdTraslado AND 
                                                T.id_empresa = TD.id_empresa 
                                            INNER JOIN dbo.afActivosFijosDetalle AFD ON 
                                                TD.Etiqueta = AFD.Etiqueta AND 
                                                TD.id_empresa = AFD.id_empresa
                                            WHERE T.id_empresa = {0} And T.IdTraslado = {1}", IdEmpresa,
                                                                                              IdTraslado), "afDetalleTraslado")
        gvDestino.Columns.Clear()
        gcDestino.DataSource = ds.Tables(0)
        gvDestino.OptionsView.ColumnAutoWidth = False
        gvDestino.Columns("IdEmpleadoOrigen").Visible = False
        gvDestino.Columns("Nombre").Width = 500
        gvDestino.Columns("Nombre").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDestino.Columns("Nombre").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDestino.Columns("Nombre").OptionsColumn.AllowEdit = False
        gvDestino.Columns("Nombre").OptionsColumn.AllowFocus = False
        gvDestino.Columns("Nombre").AppearanceCell.BackColor = Color.LightGray
        gvDestino.Columns("Etiqueta").Width = 200
        gvDestino.Columns("Etiqueta").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDestino.Columns("Etiqueta").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDestino.Columns("Etiqueta").OptionsColumn.AllowEdit = False
        gvDestino.Columns("Etiqueta").OptionsColumn.AllowFocus = False
        gvDestino.Columns("Etiqueta").AppearanceCell.BackColor = Color.LightGray
        gvDestino.Columns("Estado").Width = 100
        gvDestino.Columns("Estado").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDestino.Columns("Estado").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDestino.Columns("Estado").OptionsColumn.AllowEdit = False
        gvDestino.Columns("Estado").OptionsColumn.AllowFocus = False
        gvDestino.Columns("Estado").AppearanceCell.BackColor = Color.LightGray
        gvDestino.Columns("Observacion").Width = 400
        gvDestino.Columns("Observacion").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDestino.Columns("Observacion").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDestino.Columns("Observacion").OptionsColumn.AllowEdit = False
        gvDestino.Columns("Observacion").OptionsColumn.AllowFocus = False
        gvDestino.Columns("Observacion").AppearanceCell.BackColor = Color.LightGray

    End Sub

    Private Sub HabilitarFormulario(ByVal Estado As Boolean)
        xtcPestañas.TabPages.Item(0).PageEnabled = Not Estado
        xtcPestañas.TabPages.Item(1).PageEnabled = Estado
    End Sub

    Private Sub Limpiar()
        txtIdTraslado.EditValue = 0
        glueColaborador.EditValue = String.Empty
        glueColaborador.Text = String.Empty
        glueColaboradorOrigen.EditValue = String.Empty
        glueColaboradorOrigen.Text = String.Empty
        cbTipoAsignacion.EditValue = String.Empty
        cbTipoAsignacion.Text = String.Empty
        deFecha.EditValue = Format(Now, "yyyy/MM/dd")
        txtDescripcion.EditValue = String.Empty
        txtDescripcion.Text = String.Empty
        gvOrigen.Columns.Clear()
        gcOrigen.DataSource = Nothing
        gvDestino.Columns.Clear()
        gcDestino.DataSource = Nothing
    End Sub

    Private Sub Guardado()
        Dim objeTraslado As New eTrasladoAF
        Dim objeDetalleTraslado As New eTrasladoDetalleAF
        Dim _fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        'Cabecera
        objeTraslado.IdEmpresa = IdEmpresa
        objeTraslado.IdTraslado = txtIdTraslado.EditValue
        objeTraslado.Descripcion = txtDescripcion.EditValue
        objeTraslado.IdEmpleado = glueColaborador.EditValue
        objeTraslado.TipoAsignacion = cbTipoAsignacion.EditValue
        objeTraslado.Fecha = _fecha
        objeTraslado.uc = Usuario

        'Detalle
        objeDetalleTraslado.IdEmpresa = IdEmpresa
        objeDetalleTraslado.IdTraslado = txtIdTraslado.EditValue
        objeDetalleTraslado.Etiqueta = gvOrigen.GetFocusedRowCellValue("Etiqueta")
        objeDetalleTraslado.IdEmpleadoOrigen = glueColaboradorOrigen.EditValue
        objeDetalleTraslado.Estado = gvOrigen.GetFocusedRowCellValue("Estado")
        objeDetalleTraslado.Observacion = gvOrigen.GetFocusedRowCellValue("Observacion")

        objnTD.spafTraslado(objeTraslado, objeDetalleTraslado)
        _IdTraslado = objeTraslado.IdTraslado
        txtIdTraslado.EditValue = _IdTraslado

        'Actualizar estado de detalle de asignacion
        objnFG.EjecutarComando(String.Format("UPDATE dbo.afAsignacionDetalle
                                              SET 
                                                    Estado = 'REASIGNADO'
                                              WHERE id_empresa = {0} AND Etiqueta = '{1}'", IdEmpresa,
                                                                                            objeDetalleTraslado.Etiqueta))

        MessageBox.Show("Registro guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        CargarDetalle(_IdTraslado)
    End Sub

    Private Sub Aplicar()
        Dim objeTAF As New eTrasladoAF
        Dim _fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        'Cabecera
        objeTAF.IdEmpresa = IdEmpresa
        objeTAF.IdTraslado = txtIdTraslado.EditValue
        objeTAF.IdEmpleado = glueColaborador.EditValue
        objeTAF.TipoAsignacion = cbTipoAsignacion.EditValue
        objeTAF.Fecha = _fecha
        objeTAF.Descripcion = txtDescripcion.EditValue
        objeTAF.Aplicado = True

        objeTAF.uc = Usuario
        objnFG.EjecutarComando(String.Format("UPDATE dbo.afTraslado
                                              SET 
                                                   [IdEmpleado] = {2}
                                                  ,[Tipo Asignacion] = '{3}'
                                                  ,[Fecha] = '{4}'
                                                  ,[Descripcion] = '{5}'
                                                  ,[Aplicado] = {6}
                                                  ,[uc] = '{7}'
                                              WHERE id_empresa = {0} AND IdTraslado = {1}", IdEmpresa,
                                                                                            objeTAF.IdTraslado,
                                                                                            objeTAF.IdEmpleado,
                                                                                            objeTAF.TipoAsignacion,
                                                                                            objeTAF.Fecha,
                                                                                            objeTAF.Descripcion,
                                                                                            IIf(objeTAF.Aplicado, 1, 0),
                                                                                            objeTAF.uc))

        MessageBox.Show("Registro guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Quitar()

        objnFG.EjecutarComando(String.Format("DELETE
                                              FROM dbo.afTrasladoDetalle
                                              WHERE id_empresa = {0} AND Etiqueta = '{1}'", IdEmpresa,
                                                                                            gvDestino.GetFocusedRowCellValue("Etiqueta")))

        'Actualizar estado de detalle de asignacion
        objnFG.EjecutarComando(String.Format("UPDATE dbo.afAsignacionDetalle
                                              SET 
                                                    Estado = 'ASIGNADO'
                                              WHERE id_empresa = {0} AND Etiqueta = '{1}'", IdEmpresa,
                                                                                            gvDestino.GetFocusedRowCellValue("Etiqueta")))

        glueColaboradorOrigen.EditValue = gvDestino.GetFocusedRowCellValue("IdEmpleadoOrigen")
        CargarDetalle(_IdTraslado)

        MessageBox.Show("Registro guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

#End Region

#Region "Acciones"
    Private Sub xfTraslado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            With Me.glueColaborador.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueColaboradorOrigen.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            ModuloAccesado = 4
            CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
            CargarListado()
            HabilitarFormulario(False)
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
                Case "Actualizar"
                    CargarListado()
                Case "Crear"
                    'Cambiamos a la pestaña datos

                    xtcPestañas.SelectedTabPageIndex = 1
                    Limpiar()
                    _IdTraslado = 0
                    CargarComboBoxes()
                    'CargarDetalle(_IdAsignacion)
                    HabilitarFormulario(True)
                    txtIdTraslado.EditValue = 0
                Case "Eliminar"

                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
                    Dim Informe As New xrTarjetaResponsabilidad

                    Informe.xrRazonSocial.Text = RazonSocial
                    Informe.lblFecha.Text = String.Concat("AL ", String.Format(gvRegistros.GetFocusedRowCellValue("Fecha"), "dd/MM/yyyy"))
                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.DataSource = Nothing

                    Informe.DataSource = objnFG.Consultas((String.Format("
                                            Select
                                                    AF.id_empresa, 
                                                    AF.IdLoteActivo, 
                                                    AF.Descripcion, 
                                                    AF.[Fecha Compra], 
                                                    AF.[No Factura], 
                                                    AF.[No Cheque],
                                                    AF.[Fecha Ingreso], 
                                                    AF.IdProveedor, 
                                                    AF.[Razon Social], 
                                                    AF.Moneda, 
                                                    AF.[Tasa Cambio], 
                                                    AF.CSubTotal,
                                                    AF.CIVA, 
                                                    AF.CTotal, 
                                                    AF.DSubTotal, 
                                                    AF.DIVA, 
                                                    AF.DTotal, 
                                                    AF.Clasificacion, 
                                                    AF.CDescripcion, 
                                                    --AF.IdLoteDetalle, 
                                                    AF.[Nombre Activo], 
                                                    AF.Estado, 
                                                    AF.Etiqueta, 
                                                    AF.[Vida Util], 
                                                    AF.Cantidad, 
                                                    AF.Bajas, 
                                                    AF.Vendidos, 
                                                    AF.Disponible,
                                                    AF.[Sub Total], 
                                                    AF.IVA, 
                                                    AF.[Valor Compra], 
                                                    AF.[Sub Total USD$], 
                                                    AF.[IVA USD$], 
                                                    AF.[Valor Compra USD$], 
                                                    AF.[Valor Revaluacion],
                                                    AF.[Valor Residual], 
                                                    AF.[Depreciacion Anual], 
                                                    AF.[Depreciacion Mensual], 
                                                    AF.[Depreciacion Acumulada], 
                                                    AF.[Valor Libros], 
                                                    AF.[No VIN],
                                                    AF.[No Motor], 
                                                    AF.Chasis, 
                                                    AF.Placa, 
                                                    AF.Modelo, 
                                                    AF.Marca, 
                                                    AF.Serie, 
                                                    AF.ValorVenta, 
                                                    AF.ValorBaja, 
                                                    D.Nombre Ubicacion, 
                                                    CONCAT(C.IdEmpleado, ' ', C.[Nombre Completo]) Colaborador
                                            FROM dbo.fActivosFijos({0}) AF 
                                            INNER JOIN dbo.afTrasladoDetalle TD ON 
                                                AF.Etiqueta = TD.Etiqueta AND 
                                                AF.id_empresa = TD.id_empresa 
                                            INNER JOIN dbo.afTraslado T ON 
                                                T.IdTraslado = TD.IdTraslado AND 
                                                T.id_empresa = TD.id_empresa
                                            INNER JOIN dbo.dhColaborador C ON 
                                                T.IdEmpleado = C.IdEmpleado AND 
                                                T.id_empresa = C.id_empresa 
                                            INNER JOIN dbo.dhDepartamentos D ON 
                                                C.IdDepartamento = D.IdDepartamento AND 
                                                C.id_empresa = D.id_empresa
                                            Where T.IdTraslado = {1}", IdEmpresa,
                                                                       gvRegistros.GetFocusedRowCellValue("IdTraslado"))), "TrasladosActivosFijos")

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
                    Me.Close()
                Case "Desaplicar"
                    'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
                    If PermisoAdministrador = False Then
                        MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If MsgBox("¿Esta seguro de habilitar la Asignación?", vbYesNo, "Elija la Opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("UPDATE afTraslado
                                                              SET
                                                                    Aplicado = 0
                                                              WHERE id_empresa = {0} AND IdTraslado = {1}", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdTraslado")))
                        CargarListado()
                    Else
                        Exit Sub
                    End If
            End Select
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Aplicar e Imprimir"
                    If gvOrigen.GetFocusedRowCellValue("Etiqueta") <> Nothing Then
                        Guardado()
                    End If

                    If MsgBox("¿Esta seguro de Finalizar el Traslado?, recuerde que luego solo con permisos de Administrador podrá realizar cambios", vbYesNo, "Elija la opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("UPDATE afTraslado
                                                              SET
                                                                    Aplicado = 1
                                                              WHERE id_empresa = {0} AND IdTraslado = {1}", IdEmpresa, txtIdTraslado.EditValue))
                    End If

                    xtcPestañas.SelectedTabPageIndex = 0
                    HabilitarFormulario(False)
                    Limpiar()
                    CargarListado()
                    'Aplicar()
                    'CargarListado()
                Case "Actualizar"
                    CargarComboBoxes()
                    CargarListado()
                Case "Borrar"
                    If MessageBox.Show("¿Está seguro que desea Eliminar este detalle?", "Información", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = vbYes Then
                        objnFG.EjecutarComando(String.Format("  DECLARE @Error NVARCHAR(4000)

                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    DELETE FROM afTrasladoDetalle
                                                                    WHERE id_empresa = {0} And
                                                                    IdTraslado = {1} And
                                                                    Etiqueta = '{2}';

                                                                    UPDATE afad
                                                                    SET
                                                                        afad.Estado = 'ASIGNADO'
                                                                    FROM afAsignacionDetalle afad
                                                                    WHERE afad.id_empresa = {0} AND
                                                                    afad.Etiqueta = '{2}' AND afad.IdAsignacion IN 
                                                                    (
                                                                        SELECT  IdAsignacion
                                                                        FROM afAsignacion
                                                                        WHERE id_empresa = {0} AND
                                                                        IdEmpleado = {3}
                                                                    )
                                                                                                                   
                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = ERROR_MESSAGE()
                                                                    RAISERROR(@Error,16,1)
                                                                    ROLLBACK TRAN
                                                                END CATCH
                                                            ", IdEmpresa,
                                                               _IdTraslado,
                                                               gvDestino.GetFocusedRowCellValue("Etiqueta"),
                                                               gvDestino.GetFocusedRowCellValue("IdEmpleadoOrigen")))
                        CargarDetalle(_IdTraslado)
                        CargarListado()
                    End If
                Case "Cancelar"
                    'Limpiar formulario y regresar
                    'Volvemos a la pestaña consulta
                    ds = objnFG.Consultas(String.Format("   Select Coalesce(Count(Etiqueta),0) From 
                                                            afTrasladoDetalle Where id_empresa = {0} And 
                                                            IdTraslado = {1};", IdEmpresa, _IdTraslado), "VD")
                    If ds.Tables(0).Rows(0).Item(0) = 0 Then
                        MessageBox.Show("Esta transacción no tiene ningún detalle, por lo tanto será eliminada", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        objnFG.EjecutarComando(String.Format("  DECLARE @Error NVARCHAR(4000)

                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    DELETE FROM afTraslado
                                                                    WHERE id_empresa = {0} And
                                                                    IdTraslado = {1};
                                                
                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = ERROR_MESSAGE()
                                                                    RAISERROR(@Error,16,1)
                                                                    ROLLBACK TRAN
                                                                END CATCH
                                                            ", IdEmpresa,
                                                               _IdTraslado))
                    End If
                    HabilitarFormulario(False)
                    xtcPestañas.SelectedTabPageIndex = 0
                    Limpiar()
                    CargarListado()
            End Select
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueColaboradorOrigen_EditValueChanged(sender As Object, e As EventArgs) Handles glueColaboradorOrigen.EditValueChanged
        Try
            If (Not String.IsNullOrEmpty(glueColaboradorOrigen.EditValue)) Then
                CargaListadoActivos()
            End If

        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        Try
            If (glueColaborador.EditValue < 0) Then
                MessageBox.Show("Debe elegir un colaborador de destino.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            If (String.IsNullOrEmpty(cbTipoAsignacion.EditValue)) Then
                MessageBox.Show("Debe elegir un tipo de asignación.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            If (glueColaboradorOrigen.EditValue > 0) Then
                Guardado()
            End If

        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnQuitar_Click(sender As Object, e As EventArgs) Handles btnQuitar.Click
        Try
            If (gvDestino.GetFocusedRowCellValue("IdLoteDetalle") <= 0) Then
                MessageBox.Show("Debe seleccionar un activo a quitarse.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            Quitar()
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    'Grid de listado
    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Try
            If gvRegistros.GetFocusedRowCellValue("Aplicado") Then
                MsgBox("No se puede modificar este registro porque ya ha sido Finalizado, por favor verifique o contacte al administrador si necesita habilitarlo", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            _IdTraslado = gvRegistros.GetFocusedRowCellValue("IdTraslado")
            CargarComboBoxes()
            CargarDetalle(_IdTraslado)
            HabilitarFormulario(True)
            xtcPestañas.SelectedTabPageIndex = 1
            txtIdTraslado.Text = _IdTraslado
            glueColaborador.EditValue = gvRegistros.GetFocusedRowCellValue("IdEmpleado")
            deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
            txtDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
            cbTipoAsignacion.EditValue = gvRegistros.GetFocusedRowCellValue("Tipo Asignacion")
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region

End Class