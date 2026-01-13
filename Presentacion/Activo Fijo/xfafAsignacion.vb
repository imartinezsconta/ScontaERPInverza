Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Entidades
Imports Negocio

Public Class xfafAsignacion
    Dim objnFG As New nFuncionesGenerales
    Dim objnAS As New nafAsignacion
    Dim _IdAsignacion As Integer = 0
    Dim ColumnaModificad As String = ""
    Dim Cerrando As Boolean = False

#Region "Metodos"
    Private Sub CargarListado()
        Dim ds As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        gcRegistros.DataSource = Nothing
        gvRegistros.Columns.Clear()
        gvDetalle.Columns.Clear()

        ds = objnFG.Consultas(String.Format("SELECT A.[id_empresa]
                                                   ,A.[IdAsignacion]
                                                   ,A.[IdEmpleado]
	                                               ,C.[No Cedula]
	                                               ,C.[Nombre Completo]
                                                   ,A.[Fecha]
                                                   ,A.[Descripcion]
                                                   ,A.[Tipo Asignacion]
                                                   ,A.Asignado
                                            FROM [dbo].[afAsignacion] A 
                                            INNER JOIN dbo.dhColaborador C ON   
                                                A.IdEmpleado = C.IdEmpleado AND 
                                                A.id_empresa = C.id_Empresa
                                            WHERE A.id_empresa = {0} AND A.[Fecha] >= '{1}' AND A.[Fecha] <= '{2}'", IdEmpresa, Fi, Ff), "afAsignacion")
        If ds.Tables("afAsignacion").Rows.Count > 0 Then
            objnFG.ConsultaEspecial(ds, String.Format("Select   Q3.id_empresa,
                                                                Q3.IdAsignacion,
                                                                Q3.Etiqueta,
                                                                Q3.Estado,
                                                                Q3.[Fecha Inicio Asignacion],
                                                                Q3.[Fecha Fin Asignacion],
                                                                Q3.uc,
                                                                Q3.um,
                                                                Q3.fc,
                                                                Q3.fm
                                                       From afAsignacionDetalle As Q3
                                                       INNER JOIN afAsignacion As Q4 ON
                                                            Q3.id_empresa = Q4.id_empresa AND
                                                            Q3.IdAsignacion = Q4.IdAsignacion
                                                       Where Q3.id_empresa = {0}  AND Q3.Etiqueta NOT IN 
                                                        (
                                                            SELECT  Q2.Etiqueta
                                                            FROM afTraslado As Q1
                                                            INNER JOIN afTrasladoDetalle As Q2 ON
                                                                Q1.id_empresa = Q2.id_empresa AND
                                                                Q1.IdTraslado = Q2.IdTraslado
                                                            WHERE Q1.id_empresa = Q3.id_empresa AND
                                                            Q2.Etiqueta = Q3.Etiqueta AND
                                                            Q1.IdEmpleado <> Q4.IdEmpleado
                                                        )", IdEmpresa), "DetalleAsig")
            ds.Relations.Add("Maestro-Detalle", ds.Tables("afAsignacion").Columns("IdAsignacion"), ds.Tables("DetalleAsig").Columns("IdAsignacion"), False)
            gcRegistros.DataSource = ds.Tables("afAsignacion")
            gvRegistros.OptionsView.ColumnAutoWidth = False
            gvDetalle.OptionsView.ColumnAutoWidth = False
            gvRegistros.BestFitColumns()
            gvDetalle.BestFitColumns()
            gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
        End If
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
                                            Where C.id_empresa = {0} And C.[Estado Empleado] In (1,2,3);", IdEmpresa), "Colaboradores")
        gluevColaborador.Columns.Clear()
        glueColaborador.Properties.DataSource = ds.Tables(0)
        glueColaborador.Properties.ValueMember = "IdEmpleado"
        glueColaborador.Properties.DisplayMember = "Nombre Completo"
        gluevColaborador.OptionsView.ColumnAutoWidth = False
        gluevColaborador.BestFitColumns()
        glueColaborador.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarDetalle(ByVal IdAsignacion As Integer)
        Dim ds As New DataSet

        'Carga el combo de clasificaciones
        ds = objnFG.Consultas(String.Format("SELECT 
	                                             --AD.id_empresa
	                                            --,AD.IdLoteActivo
	                                            --,AD.IdLoteDetalle
                                                AD.Etiqueta
                                                ,AD.Descripcion As [Nombre Activo]
	                                            ,C.Clasificacion
	                                            ,C.Descripcion
	                                            ,AD.Marca
	                                            ,AD.Modelo
	                                            ,AD.Serie
                                            FROM afActivosFijosDetalle AD 
                                            INNER JOIN afClasificacion C ON 
                                                AD.Clasificacion = C.Clasificacion AND 
                                                AD.id_empresa = C.id_empresa
                                            Where AD.id_empresa = {0} AND AD.Etiqueta NOT IN
                                            (SELECT Etiqueta FROM afAsignacionDetalle Where id_empresa = AD.id_empresa
                                             AND IdAsignacion <> {1}) AND AD.Disponible > 0
                                            Order By C.Descripcion", IdEmpresa,
                                                                     _IdAsignacion), "ActivoFijoDetalle")
        riglueActivoFijo.View.Columns.Clear()
        riglueActivoFijo.DataSource = ds.Tables(0)
        riglueActivoFijo.ValueMember = "Etiqueta"
        riglueActivoFijo.DisplayMember = "Nombre Activo"
        riglueActivoFijo.View.OptionsView.ColumnAutoWidth = False
        rigluevActivoFijo.BestFitColumns()
        riglueActivoFijo.BestFitMode = BestFitMode.BestFitResizePopup

        'Carga detalle del activo
        ds = objnFG.Consultas(String.Format("SELECT    [id_empresa]
                                                      ,[IdAsignacion]
                                                      ,[Etiqueta]
                                                      ,[Estado]
                                                      ,[Fecha Inicio Asignacion]
                                                      ,[Fecha Fin Asignacion]
                                            FROM [dbo].[afAsignacionDetalle]
                                            Where id_empresa = {0} And IdAsignacion = {1}", IdEmpresa, IdAsignacion), "afDetalleAsignacion")
        gvDetalleAsignacion.Columns.Clear()
        gcDetalleAsignacion.DataSource = ds.Tables(0)
        gvDetalleAsignacion.Columns("id_empresa").Visible = False
        gvDetalleAsignacion.Columns("IdAsignacion").Visible = False
        gvDetalleAsignacion.Columns("Etiqueta").Width = 280
        gvDetalleAsignacion.Columns("Etiqueta").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        gvDetalleAsignacion.Columns("Etiqueta").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDetalleAsignacion.Columns("Etiqueta").ColumnEdit = riglueActivoFijo

        gvDetalleAsignacion.Columns("Estado").Width = 180
        gvDetalleAsignacion.Columns("Estado").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        gvDetalleAsignacion.Columns("Estado").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        gvDetalleAsignacion.Columns("Estado").AppearanceCell.BackColor = Color.LightGray
        gvDetalleAsignacion.Columns("Estado").OptionsColumn.AllowEdit = False
        gvDetalleAsignacion.Columns("Estado").ColumnEdit = ricbEstado

        gvDetalleAsignacion.Columns("Fecha Inicio Asignacion").Width = 200
        gvDetalleAsignacion.Columns("Fecha Inicio Asignacion").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDetalleAsignacion.Columns("Fecha Inicio Asignacion").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDetalleAsignacion.Columns("Fecha Fin Asignacion").Width = 200
        gvDetalleAsignacion.Columns("Fecha Fin Asignacion").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDetalleAsignacion.Columns("Fecha Fin Asignacion").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near

        gvDetalleAsignacion.OptionsView.ColumnAutoWidth = False

    End Sub

    Private Sub HabilitarFormulario(ByVal Estado As Boolean)
        xtcPestañas.TabPages.Item(0).PageEnabled = Not Estado
        xtcPestañas.TabPages.Item(1).PageEnabled = Estado
    End Sub

    Private Sub Limpiar()
        txtIdAsignacion.EditValue = 0
        glueColaborador.EditValue = String.Empty
        glueColaborador.Text = String.Empty
        cbTipoAsignacion.EditValue = String.Empty
        cbTipoAsignacion.Text = String.Empty
        deFecha.EditValue = Now() 'Format(Now, "yyyy/MM/dd")
        txtDescripcion.EditValue = String.Empty
        txtDescripcion.Text = String.Empty
        gvDetalleAsignacion.Columns.Clear()
        gcDetalleAsignacion.DataSource = Nothing
    End Sub

    Private Sub Guardado()
        Dim objeAsignacion As New eafAsignacion
        Dim objeDetalleAsignacion As New eafAsignacionDetalle
        Dim _fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        Dim _fechaIA As String
        Dim _fechaFA As String

        If String.IsNullOrEmpty(gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Inicio Asignacion").ToString()) Then
            _fechaIA = String.Empty
        Else
            _fechaIA = String.Format("{0}/{1}/{2}", Format(Year(gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Inicio Asignacion")), "0000"),
                                     Format(Month(gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Inicio Asignacion")), "00"),
                                     Format(Microsoft.VisualBasic.Day(gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Inicio Asignacion")), "00"))
        End If

        If String.IsNullOrEmpty(gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Fin Asignacion").ToString) Then
            _fechaFA = String.Empty
        Else
            _fechaFA = String.Format("{0}/{1}/{2}", Format(Year(gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Fin Asignacion")), "0000"),
                                     Format(Month(gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Fin Asignacion")), "00"),
                                     Format(Microsoft.VisualBasic.Day(gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Fin Asignacion")), "00"))
        End If

        'Cabecera
        objeAsignacion.IdEmpresa = IdEmpresa
        objeAsignacion.IdAsignacion = txtIdAsignacion.EditValue
        objeAsignacion.Descripcion = txtDescripcion.EditValue
        objeAsignacion.IdEmpleado = glueColaborador.EditValue
        objeAsignacion.TipoAsignacion = cbTipoAsignacion.EditValue
        objeAsignacion.Fecha = _fecha
        objeAsignacion.uc = Usuario


        'Detalle
        objeDetalleAsignacion.IdEmpresa = IdEmpresa
        objeDetalleAsignacion.IdAsignacion = txtIdAsignacion.EditValue
        objeDetalleAsignacion.Etiqueta = gvDetalleAsignacion.GetFocusedRowCellValue("Etiqueta")
        objeDetalleAsignacion.Estado = gvDetalleAsignacion.GetFocusedRowCellValue("Estado")
        objeDetalleAsignacion.FechaInicioAsignacion = _fechaIA 'IIf(String.IsNullOrEmpty(gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Inicio Asignacion").ToString()), String.Empty, gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Inicio Asignacion"))
        objeDetalleAsignacion.FechaFinAsignacion = _fechaFA 'IIf(String.IsNullOrEmpty(gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Fin Asignacion").ToString), String.Empty, gvDetalleAsignacion.GetFocusedRowCellValue("Fecha Fin Asignacion"))

        objnAS.spafAsignacion(objeAsignacion, objeDetalleAsignacion)
        _IdAsignacion = objeAsignacion.IdAsignacion
        txtIdAsignacion.EditValue = _IdAsignacion
        MessageBox.Show("Registro guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

#End Region

#Region "Acciones"
    Private Sub xfafAsignacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            With Me.glueColaborador.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
            HabilitarFormulario(False)
            CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
            CargarListado()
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
                    _IdAsignacion = 0
                    CargarComboBoxes()
                    CargarDetalle(_IdAsignacion)
                    HabilitarFormulario(True)
                    txtIdAsignacion.EditValue = 0
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
                    Dim Informe As New xrTarjetaResponsabilidad

                    Informe.xrRazonSocial.Text = RazonSocial
                    Informe.lblFecha.Text = String.Concat("AL ", String.Format(gvRegistros.GetFocusedRowCellValue("Fecha"), "dd/MM/yyyy"))
                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.DataSource = Nothing

                    Informe.DataSource = objnFG.Consultas((String.Format("Select
                                                                                    CONCAT(C.IdEmpleado, ' ', C.[Nombre Completo]) Colaborador,
                                                                                    A.IdAsignacion,
                                                                                    AF.id_empresa, 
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
                                                                                    D.Nombre Ubicacion
                                                                            FROM dbo.dhColaborador C  
                                                                            INNER JOIN dbo.afAsignacion A ON 
                                                                                A.IdEmpleado = C.IdEmpleado AND 
                                                                                A.id_empresa = C.id_empresa
                                                                            INNER JOIN dbo.afAsignacionDetalle AD ON 
                                                                                A.IdAsignacion = AD.IdAsignacion AND 
                                                                                A.id_empresa = AD.id_empresa 
                                                                            INNER JOIN dbo.fActivosFijos({0}) AF ON
                                                                                AD.Etiqueta = AF.Etiqueta 
                                                                            INNER JOIN dbo.dhDepartamentos D ON 
                                                                                C.IdDepartamento = D.IdDepartamento AND 
                                                                                C.id_empresa = D.id_empresa
                                                                            WHERE C.id_empresa = {0} AND C.IdEmpleado = {1} AND AD.Etiqueta NOT IN 
                                                                            (
                                                                                SELECT  Q2.Etiqueta
                                                                                FROM afTraslado As Q1
                                                                                INNER JOIN afTrasladoDetalle As Q2 ON
                                                                                    Q1.id_empresa = Q2.id_empresa AND
                                                                                    Q1.IdTraslado = Q2.IdTraslado
                                                                                WHERE Q1.id_empresa = AD.id_empresa AND
                                                                                Q2.Etiqueta = AD.Etiqueta AND
                                                                                Q1.IdEmpleado <> C.IdEmpleado
                                                                            )", IdEmpresa,
                                                                                                                                  gvRegistros.GetFocusedRowCellValue("IdEmpleado"))), "TarjetaResp")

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
                        objnFG.EjecutarComando(String.Format("UPDATE afAsignacion
                                                              SET
                                                                    Asignado = 0
                                                              WHERE id_empresa = {0} AND IdAsignacion = {1}", IdEmpresa,
                                                                                                              gvRegistros.GetFocusedRowCellValue("IdAsignacion")))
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
                    If gvDetalleAsignacion.GetFocusedRowCellValue("Etiqueta") Is Nothing Then
                        Exit Sub
                    End If
                    Guardado()
                    If MsgBox("¿Esta seguro de Finalizar la Asignación?, recuerde que luego solo con permisos de Administrador podrá realizar cambios", vbYesNo, "Elija la opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("UPDATE afAsignacion
                                                              SET
                                                                    Asignado = 1
                                                              WHERE id_empresa = {0} AND IdAsignacion = {1}", IdEmpresa, txtIdAsignacion.EditValue))
                    End If
                    'CargarDetalle(_IdAsignacion)
                    xtcPestañas.SelectedTabPageIndex = 0
                    HabilitarFormulario(False)
                    Limpiar()
                    Cerrando = True
                    CargarListado()
                Case "Borrar"
                    If MessageBox.Show("¿Está seguro que desea Eliminar este detalle?", "Información", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = vbYes Then
                        objnFG.EjecutarComando(String.Format("  DECLARE @Error NVARCHAR(4000)

                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    DELETE FROM afAsignacionDetalle
                                                                    WHERE id_empresa = {0} And
                                                                    IdAsignacion = {1} And
                                                                    Etiqueta = '{2}';
                                                
                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = ERROR_MESSAGE()
                                                                    RAISERROR(@Error,16,1)
                                                                    ROLLBACK TRAN
                                                                END CATCH
                                                            ", IdEmpresa,
                                                               _IdAsignacion,
                                                               gvDetalleAsignacion.GetFocusedRowCellValue("Etiqueta")))
                        CargarDetalle(_IdAsignacion)
                    End If
                Case "Cancelar"
                    'Limpiar formulario y regresar
                    'Volvemos a la pestaña consulta

                    ds = objnFG.Consultas(String.Format("   Select Coalesce(Count(Etiqueta),0) From 
                                                            afAsignacionDetalle Where id_empresa = {0} And 
                                                            IdAsignacion = {1};", IdEmpresa, _IdAsignacion), "VD")
                    If ds.Tables(0).Rows(0).Item(0) = 0 Then
                        MessageBox.Show("Esta transacción no tiene ningún detalle, por lo tanto será eliminada", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        objnFG.EjecutarComando(String.Format("  DECLARE @Error NVARCHAR(4000)

                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    DELETE FROM afAsignacion
                                                                    WHERE id_empresa = {0} And
                                                                    IdAsignacion = {1};
                                                
                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = ERROR_MESSAGE()
                                                                    RAISERROR(@Error,16,1)
                                                                    ROLLBACK TRAN
                                                                END CATCH
                                                            ", IdEmpresa,
                                                               _IdAsignacion))
                    End If
                    xtcPestañas.SelectedTabPageIndex = 0
                    HabilitarFormulario(False)
                    Limpiar()
                    Cerrando = True
                    CargarListado()
            End Select
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    'Grid detalle
    Private Sub gvDetalleAsignacion_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleAsignacion.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        'Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Etiqueta"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Estado"), "ASIGNADO")
    End Sub

    Private Sub gvDetalleAsignacion_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleAsignacion.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    'Se Graba registro en bd
    Private Sub gvDetalleAsignacion_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleAsignacion.RowUpdated
        Try
            Guardado()
            CargarDetalle(_IdAsignacion)
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    'Grid de listado
    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Try
            If gvRegistros.GetFocusedRowCellValue("Asignado") Then
                MsgBox("No se puede modificar este registro porque ya ha sido Finalizado, por favor verifique o contacte al administrador si necesita habilitarlo", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            _IdAsignacion = gvRegistros.GetFocusedRowCellValue("IdAsignacion")
            CargarComboBoxes()
            CargarDetalle(_IdAsignacion)
            HabilitarFormulario(True)
            xtcPestañas.SelectedTabPageIndex = 1
            txtIdAsignacion.Text = _IdAsignacion
            glueColaborador.EditValue = gvRegistros.GetFocusedRowCellValue("IdEmpleado")
            deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
            txtDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
            cbTipoAsignacion.EditValue = gvRegistros.GetFocusedRowCellValue("Tipo Asignacion")
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleAsignacion_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleAsignacion.CellValueChanged
        If e.Column.FieldName.ToString = "Estado" Then
            ColumnaModificad = "Estado"
        ElseIf e.Column.FieldName.ToString = "Etiqueta" Then
            ColumnaModificad = "Etiqueta"
        End If
    End Sub

    Private Sub gvDetalleAsignacion_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleAsignacion.ValidateRow
        Dim Vista As GridView = CType(sender, GridView)
        Dim cEstado As GridColumn = Vista.Columns("Estado")
        Dim cEtiqueta As GridColumn = Vista.Columns("Etiqueta")

        Dim vEstado As String = CType(Vista.GetRowCellValue(e.RowHandle, cEstado), String)
        Dim vEtiqueta As String = CType(Vista.GetRowCellValue(e.RowHandle, cEtiqueta), String)

        If Vista.GetRowCellValue(e.RowHandle, cEstado) = "" Or IsDBNull(Vista.GetRowCellValue(e.RowHandle, cEstado)) Then
            e.Valid = False
            Vista.SetColumnError(cEstado, "El campo Estado no puede ser un valor vacío, por favor verificar")
        ElseIf Vista.GetRowCellValue(e.RowHandle, cEtiqueta) = "" Or IsDBNull(Vista.GetRowCellValue(e.RowHandle, cEtiqueta)) Then
            e.Valid = False
            Vista.SetColumnError(cEtiqueta, "El Campo Etiqueta no puede ser un valor vacío, por favor seleccione un código para continuar")
        End If
    End Sub

#End Region

End Class