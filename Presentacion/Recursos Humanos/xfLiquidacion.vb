Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Partial Public Class xfLiquidacion
    Dim objNegFG As New nFuncionesGenerales
    Dim objEntP As New E_ColaboradorLiquidacion
    Dim objNegP As New N_ColaboradorLiquidacion
    Dim detalle As New xfColaboradorLiquidacion
    Dim objNConta As New nAsientos
    Dim IdNominaEmpleadoSeleccionado As Integer
    Dim IdEmpleadoSeleccionado As Integer
    Dim Creacion As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub xfLiquidacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarFechas(2, deFi.EditValue, deFf.EditValue, False)
            objNegFG.EjecutarComando(String.Format("Update dhLiquidacion
                                                Set
                                                    Pagado = 0
                                                Where Pagado Is Null;"))
            CargarEmp()
            cargaRegistros()
            bloqueaCampos(True)

            With Me.glueColaborador.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.gluePlanilla.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarEmp()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select   Q1.IdEmpleado,
                                                        Q1.Nombres + ' ' + Q1.Apellidos As [Nombre Completo],
                                                        Q3.Descripcion As Cargo,
                                                        Q1.[Fecha Salida],
                                                        Q1.[Estado Empleado],
                                                        Q1.IdNomina
                                              From dhColaborador As Q1 
                                              Inner Join dhPuestos As Q3 On Q3.id_empresa = {0} And Q1.IdPuesto = Q3.IdPuesto 
                                              Where Q1.id_empresa = {0} And Q1.[Estado Empleado] in (4,5,6,7,8) And Not Exists 
                                                            (Select 1 From dhLiquidacion 
	                                                         Where IdEmpleado = Q1.IdEmpleado And id_empresa = Q1.id_empresa 
                                                             And [Fecha Ingreso] = Q1.[Fecha Ingreso])", IdEmpresa), "Empleados")
        Try
            If ds.Tables(0).Rows.Count > 0 Then
                gluevColaborador.Columns.Clear()
                gluevColaborador.BestFitColumns()
                glueColaborador.Properties.DataSource = ds.Tables(0)
                glueColaborador.Properties.ValueMember = "IdEmpleado"
                glueColaborador.Properties.DisplayMember = "Nombre Completo"
                gluevColaborador.BestFitColumns()
                glueColaborador.Properties.PopulateViewColumns()
                glueColaborador.Properties.View.Columns("IdEmpleado").Visible = True
                gluevColaborador.OptionsView.ColumnAutoWidth = False
                gluevColaborador.BestFitColumns()
                glueColaborador.Properties.BestFitMode = BestFitMode.BestFitResizePopup
            Else
                MsgBox("No hay registro de colaboradores que cargar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Error")
        End Try

    End Sub

    Private Sub CargarPlanillas()
        Dim ds As New DataSet

        If IsDBNull(deFechaSalida.EditValue) Or deFechaSalida.EditValue Is Nothing Then
            Exit Sub
        End If

        If glueColaborador.EditValue Is Nothing Then
            ds = objNegFG.Consultas(String.Format("
            Declare @Fecha Date = '{1}';
            select IdNomina,
	            IdPlanilla,
	            [Nombre Nomina],
                [Fecha Inicio],
                [Fecha Fin]
            from dhPlanillas 
            where id_empresa = {0} And 
            @Fecha Between [Fecha Inicio] And [Fecha Fin] And
            IdNomina = {2};", IdEmpresa,
                              Format(deFechaSalida.EditValue, "yyyy/MM/dd"),
                              gcvLiquidacion.GetFocusedRowCellValue("IdNomina")), "planillas")
        Else
            If glueColaborador.EditValue = -1 Then
                ds = objNegFG.Consultas(String.Format("
                    Declare @Fecha Date = '{1}';
                    select IdNomina,
                     IdPlanilla,
                     [Nombre Nomina],
                        [Fecha Inicio],
                        [Fecha Fin]
                    from dhPlanillas 
                    where id_empresa = {0} And 
                    @Fecha Between [Fecha Inicio] And [Fecha Fin] And
                    IdNomina = {2};", IdEmpresa,
                                    Format(deFechaSalida.EditValue, "yyyy/MM/dd"),
                                    gcvLiquidacion.GetFocusedRowCellValue("IdNomina")), "planillas")
            Else
                ds = objNegFG.Consultas(String.Format("
                    Declare @Fecha Date = '{1}';
                    select IdNomina,
                     IdPlanilla,
                     [Nombre Nomina],
                        [Fecha Inicio],
                        [Fecha Fin]
                    from dhPlanillas 
                    where id_empresa = {0} And 
                    @Fecha Between [Fecha Inicio] And [Fecha Fin] And
                    IdNomina = {2};", IdEmpresa,
                                    Format(deFechaSalida.EditValue, "yyyy/MM/dd"),
                                    glueColaborador.GetSelectedDataRow("IdNomina")), "planillas")
            End If
        End If

        Try
            If ds.Tables(0).Rows.Count > 0 Then
                gluevPlanilla.Columns.Clear()
                gluevPlanilla.BestFitColumns()
                gluePlanilla.Properties.DataSource = ds.Tables(0)
                gluePlanilla.Properties.ValueMember = "IdPlanilla"
                gluePlanilla.Properties.DisplayMember = "Nombre Nomina"
                gluevPlanilla.BestFitColumns()
                gluePlanilla.Properties.PopulateViewColumns()
                gluePlanilla.Properties.View.Columns("IdNomina").Visible = False
                gluePlanilla.Properties.View.Columns("IdPlanilla").Visible = True
                gluePlanilla.Properties.PopupFormSize = New Size(800, 200)
            Else
                MsgBox("No hay registro de planillas que cargar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Error")
        End Try
    End Sub

    Private Sub limpiar()
        objEntP.IdLiquidacion = 0
        glueColaborador.EditValue = -1
        gluePlanilla.EditValue = -1
        deFecha.EditValue = DBNull.Value
        deFechaSalida.EditValue = DBNull.Value
        meObservacion.EditValue = String.Empty
        Me.glueColaborador.Select()
        ceVacacionesManuales.Checked = False
        ceSI.Checked = False
        ValoresMR(ceSI.Checked)
        teVacaciones.EditValue = 0.00
        teOtraDeduccion.EditValue = 0.00
    End Sub

    Private Sub guardar()
        objEntP.IdEmpresa = IdEmpresa
        objEntP.IdColaborador = IIf(glueColaborador.Properties.ReadOnly = False, glueColaborador.EditValue, gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"))
        objEntP.IdPlanilla = gluePlanilla.GetSelectedDataRow("IdPlanilla")
        objEntP.IdNomina = gluePlanilla.GetSelectedDataRow("IdNomina")
        objEntP.Fecha = deFecha.EditValue
        objEntP.FechaSalida = deFechaSalida.EditValue
        objEntP.OtrasDeducciones = teOtraDeduccion.EditValue
        objEntP.Observaciones = If(meObservacion.EditValue = Nothing, "", meObservacion.EditValue)
        objEntP.DiasVacaciones = Val(teVacaciones.EditValue)
        objEntP.SinIndemnizacion = ceSI.Checked
        objEntP.VM = ceVacacionesManuales.Checked
        objEntP.MotivoRetiro = cbeMR.Text
        objEntP.Uc = Usuario
        objEntP.Um = Usuario
    End Sub

    Private Sub GuardarVista()
        objEntP.IdEmpresa = IdEmpresa
        objEntP.IdColaborador = gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado")
        objEntP.IdLiquidacion = gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion")
        objEntP.IdPlanilla = gcvLiquidacion.GetFocusedRowCellValue("IdPlanilla")
        objEntP.IdNomina = gcvLiquidacion.GetFocusedRowCellValue("IdNomina")
        objEntP.Fecha = gcvLiquidacion.GetFocusedRowCellValue("Fecha Ingreso")
        objEntP.FechaSalida = gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida")
        objEntP.OtrasDeducciones = Val(teOtraDeduccion.EditValue)
        objEntP.Observaciones = gcvLiquidacion.GetFocusedRowCellValue("Observaciones")
        objEntP.DiasVacaciones = Val(teVacaciones.EditValue)
        objEntP.SinIndemnizacion = ceSI.Checked
        objEntP.VM = ceVacacionesManuales.Checked
        objEntP.MotivoRetiro = cbeMR.Text
        objEntP.Uc = Usuario
        objEntP.Um = Usuario
    End Sub

    Private Sub bloqueaCampos(bloqueado As Boolean)
        glueColaborador.Properties.ReadOnly = bloqueado
        gluePlanilla.Properties.ReadOnly = bloqueado
        deFecha.Properties.ReadOnly = bloqueado
        deFechaSalida.Properties.ReadOnly = bloqueado
        teOtraDeduccion.Properties.ReadOnly = bloqueado
        meObservacion.Properties.ReadOnly = bloqueado
        ceVacacionesManuales.Properties.ReadOnly = bloqueado
        ceSI.Properties.ReadOnly = bloqueado
        teVacaciones.Properties.ReadOnly = bloqueado
        cbeMR.Properties.ReadOnly = bloqueado
    End Sub

    Private Sub cargarObjeto()
        objEntP.IdLiquidacion = gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion")
        objEntP.IdEmpresa = IdEmpresa
        'glueColaborador.EditValue = gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado")
        gluePlanilla.EditValue = gcvLiquidacion.GetFocusedRowCellValue("IdPlanilla")
        deFecha.EditValue = gcvLiquidacion.GetFocusedRowCellValue("Fecha Ingreso")
        deFechaSalida.EditValue = gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida")
        teOtraDeduccion.EditValue = gcvLiquidacion.GetFocusedRowCellValue("Otras Deducciones")
        meObservacion.EditValue = gcvLiquidacion.GetFocusedRowCellValue("Observaciones")
        teVacaciones.EditValue = gcvLiquidacion.GetFocusedRowCellValue("Cantidad Vacaciones")
        ceVacacionesManuales.Checked = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Vacaciones Manuales")), False, gcvLiquidacion.GetFocusedRowCellValue("Vacaciones Manuales"))
        ceSI.Checked = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Sin Indemnizacion")), False, gcvLiquidacion.GetFocusedRowCellValue("Sin Indemnizacion"))
        cbeMR.Text = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Motivo Retiro")), "", gcvLiquidacion.GetFocusedRowCellValue("Motivo Retiro"))

        detalle.teNombre.Text = gcvLiquidacion.GetFocusedRowCellValue("Nombre Completo")
        detalle.teCedula.Text = gcvLiquidacion.GetFocusedRowCellValue("No Cedual")
        detalle.teInss.Text = gcvLiquidacion.GetFocusedRowCellValue("No INSS")
        detalle.teCargo.Text = gcvLiquidacion.GetFocusedRowCellValue("Nombre Puesto")
        detalle.teSalario.Text = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Salario Mensual")), 0, gcvLiquidacion.GetFocusedRowCellValue("Salario Mensual"))
        detalle.teFechaIngreso.Text = gcvLiquidacion.GetFocusedRowCellValue("Fecha Ingreso")
        detalle.teFechaSalida.Text = gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida")
        detalle.teAnio.Text = gcvLiquidacion.GetFocusedRowCellValue("Años Laborados")
        detalle.teMes.Text = gcvLiquidacion.GetFocusedRowCellValue("Meses Laborados")
        detalle.teDia.Text = gcvLiquidacion.GetFocusedRowCellValue("Dias Laborados")

        detalle.teAniosIndemnizacion.Text = gcvLiquidacion.GetFocusedRowCellValue("Años Indemnizacion")
        detalle.teIndemnizacion.Text = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Indemnizacion")), 0.00, gcvLiquidacion.GetFocusedRowCellValue("Indemnizacion"))
        detalle.teCantidadVacaciones.Text = gcvLiquidacion.GetFocusedRowCellValue("Cantidad Vacaciones")
        detalle.teVacaciones.Text = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Vacaciones")), 0.00, gcvLiquidacion.GetFocusedRowCellValue("Vacaciones"))
        detalle.teDiaAguinaldo.Text = gcvLiquidacion.GetFocusedRowCellValue("Dias Aguinaldo")
        detalle.teValorAguinaldo.Text = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Valor Aguinaldo")), 0.00, gcvLiquidacion.GetFocusedRowCellValue("Valor Aguinaldo"))
        detalle.teTotalIngresos.Text = gcvLiquidacion.GetFocusedRowCellValue("Total Ingresos")
        detalle.teTotalDeducciones.Text = gcvLiquidacion.GetFocusedRowCellValue("Total Deducciones")
        detalle.teOtrasDeducciones.Text = gcvLiquidacion.GetFocusedRowCellValue("Otras Deducciones")
        detalle.teNetoPagar.Text = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Neto a Pagar")), 0.00, gcvLiquidacion.GetFocusedRowCellValue("Neto a Pagar"))
        detalle.meObservacion.Text = gcvLiquidacion.GetFocusedRowCellValue("Observaciones")

        detalle.Text = gcvLiquidacion.GetFocusedRowCellValue("Observaciones")
        detalle.ceSI.Checked = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Sin Indemnizacion")), False, gcvLiquidacion.GetFocusedRowCellValue("Sin Indemnizacion"))
        detalle.ceSI.Checked = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Vacaciones Manuales")), False, gcvLiquidacion.GetFocusedRowCellValue("Vacaciones Manuales"))
        detalle.teMR.EditValue = IIf(IsDBNull(gcvLiquidacion.GetFocusedRowCellValue("Motivo Retiro")), String.Empty, gcvLiquidacion.GetFocusedRowCellValue("Motivo Retiro"))

        detalle.cargaRegistros(objEntP.IdLiquidacion, IIf(glueColaborador.Properties.ReadOnly = False, glueColaborador.EditValue, gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado")))
        detalle.cargaRegistrosPrestamo(objEntP.IdLiquidacion, IIf(glueColaborador.Properties.ReadOnly = False, glueColaborador.EditValue, gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado")))
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If (glueColaborador.EditValue = Nothing Or glueColaborador.EditValue = -1) And glueColaborador.Properties.ReadOnly = False Then
            MsgBox("Debe seleccionar un colaborador", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueColaborador.Select()
        ElseIf gluePlanilla.EditValue = Nothing Or gluePlanilla.EditValue = -1 Then
            MsgBox("Debe seleccionar una planilla", vbOKOnly, "Advertencia")
            Validar = False
            Me.gluePlanilla.Select()
        ElseIf Me.deFecha.Text = vbNullString Then
            MsgBox("Debe agregar una fecha", vbOKOnly, "Advertencia")
            Validar = False
            Me.deFecha.Select()
        ElseIf Me.deFechaSalida.Text = vbNullString Then
            MsgBox("Debe agregar una fecha salida", vbOKOnly, "Advertencia")
            Validar = False
            Me.deFechaSalida.Select()
        ElseIf glueColaborador.Properties.ReadOnly = False Then
            If glueColaborador.GetSelectedDataRow("Fecha Salida") < gluePlanilla.GetSelectedDataRow("Fecha Inicio") Then
                MsgBox("La fecha de salida registrada en el catálogod de Colaboradores es menor que la fecha inicial de la planilla seleccionada, por favor verifique", vbOKOnly, "Advertencia")
                Validar = False
                gluePlanilla.Select()
            End If
        ElseIf cbeMR.Text = String.Empty Then
            MsgBox("Debe especificar el Motivo del Retiro", vbOKOnly, "Advertencia")
            Validar = False
            Me.cbeMR.Select()
        ElseIf (cbeMR.Text = "Cancelación de Contrato" Or cbeMR.Text = "Renuncia con Preaviso") And ceSI.Checked Then
            MsgBox("El Motivo del Retiro no concuerda con el cálculo de la Indemnización")
            Validar = False
            Me.ceSI.Select()
        ElseIf (cbeMR.Text = "Renuncia Inmediata" Or cbeMR.Text = "Abandono de Trabajo") And ceSI.Checked = False Then
            MsgBox("El Motivo del Retiro no concuerda con el cálculo de la Indemnización")
            Validar = False
            Me.ceSI.Select()
        End If
    End Function

    Private Sub cargaRegistros()
        Dim ds As New DataSet

        Try
            gcvLiquidacion.Columns.Clear()
            ds = objNegFG.Consultas(String.Format("
                SET DATEFORMAT DMY;
                Update dhLiquidacion
                Set
                    Contabilizado = 0
                Where id_empresa = {0} And Contabilizado Is Null;

                Select IdLiquidacion,
	                IdEmpleado,
	                IdNomina,
	                IdPlanilla,
	                [Nombre Completo],
	                [No Cedual],
	                [No INSS],
	                [Salario Mensual],
                    [Salario Promedio],
                    [Salario Maximo],
	                [Nombre Puesto],
	                [Fecha Ingreso],
	                [Fecha Salida],
	                [Años Laborados],
	                [Meses Laborados],
	                [Dias Laborados],
	                [Años Indemnizacion],
	                Indemnizacion,
	                [Cantidad Vacaciones],
	                Vacaciones,
	                [Dias Aguinaldo],
	                [Valor Aguinaldo],
	                [Total Ingresos],
	                [Total Deducciones],
	                [Otras Deducciones],
	                [Neto a Pagar],
	                Observaciones,
	                Aplicado,
	                Pagado,
	                [Documento Pago],
	                [Fecha Pago],
                    [Contabilizado],
                    [IdAsientoContable],
                    [Sin Indemnizacion],
                    [Vacaciones Manuales],
                    [Motivo Retiro],
                    uc,
                    um,
                    fc,
                    fm
	            From [dbo].[dhLiquidacion]
                Where id_empresa =  {0} And [Fecha Salida] Between '{1}' And '{2}';",
                IdEmpresa,
                Format(deFi.EditValue, "yyyy/MM/dd"),
                Format(deFf.EditValue, "yyyy/MM/dd")), "liquidacion")
            If ds.Tables(0).Rows.Count > 0 Then
                gcLiquidacion.DataSource = ds.Tables(0)
                gcvLiquidacion.OptionsView.ColumnAutoWidth = False
                gcvLiquidacion.BestFitColumns()
                gcvLiquidacion.OptionsBehavior.Editable = False

                gcvLiquidacion.Columns("IdNomina").Visible = True
                gcvLiquidacion.Columns("IdPlanilla").Visible = True
                gcvLiquidacion.Columns("IdEmpleado").Visible = True
                gcvLiquidacion.Columns("IdLiquidacion").Visible = True
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcvLiquidacion_DoubleClick(sender As Object, e As EventArgs) Handles gcvLiquidacion.DoubleClick
        'cargarObjeto()
        'bloqueaCampos(False)
        'glueColaborador.Properties.ReadOnly = True
        'detalle.ShowDialog()
    End Sub

    Private Sub gcvLiquidacion_Click(sender As Object, e As EventArgs) Handles gcvLiquidacion.Click
        'cargarObjeto()
        'bloqueaCampos(False)
        'glueColaborador.Properties.ReadOnly = True
    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As ButtonEventArgs) Handles wuibPanelButton.ButtonClick
        Dim btn As WindowsUIButton = TryCast(e.Button, WindowsUIButton)
        Dim ds As New DataSet

        If btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("crear") Then
            If PermisoAdministrador = False Then
                MsgBox("No tiene permisos para crear una liquidación", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            limpiar()
            bloqueaCampos(False)
            glueColaborador.Select()
            teVacaciones.EditValue = 0.00
            Creacion = True
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("calcular") Then
            If Validar() Then
                guardar()
                Try
                    If Val(teVacaciones.EditValue) > 0 Then
                        objEntP.DiasVacaciones = Val(teVacaciones.EditValue)
                    End If
                    objNegP.abColaboradorLiquidacion(objEntP)
                    MsgBox(String.Format("Operación Realizada con Exito!"), MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
                    limpiar()
                    cargaRegistros()
                    bloqueaCampos(True)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Recalcular") Then
            If gcvLiquidacion.GetFocusedRowCellValue("Aplicado") Then
                MsgBox("La Liquidación no se puede Recalcular porque esta Aplicada y Enllavada", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If Validar() Then
                guardar()
                Try
                    GuardarVista()
                    objNegP.abColaboradorLiquidacion(objEntP)
                    MsgBox(String.Format("Operación Realizada con Exito!"), MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
                    limpiar()
                    cargaRegistros()
                    bloqueaCampos(True)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("imprimir") Then
            imprimir()
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Aplicar Liquidacion") Then
            If MsgBox("¿Esta seguro(a) de Aplicar y enllavar esta Liquidación?", vbYesNo, "Elija su opción") = vbYes Then
                objNegFG.EjecutarComando(String.Format("Update dhLiquidacion
                                                        Set
                                                            Aplicado = 1
                                                        Where id_empresa = {0} And 
                                                        IdEmpleado = {1} And 
                                                        IdLiquidacion = {2} And
                                                        IdPlanilla = {3};", IdEmpresa,
                                                                            gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"),
                                                                            gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion"),
                                                                            gcvLiquidacion.GetFocusedRowCellValue("IdPlanilla")))
                MsgBox(String.Format("Operación Realizada con Exito!"), MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
                limpiar()
                cargaRegistros()
                bloqueaCampos(True)
            End If
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Desaplicar Liquidación") Then
            If gcvLiquidacion.GetFocusedRowCellValue("Pagado") Then
                MsgBox("La Liquidación no puede ser desaplicada porque ya se encuentra pagada, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If MsgBox("¿Esta seguro(a) de Desaplicar y desenllavar esta Liquidación?", vbYesNo, "Elija su opción") = vbYes Then
                    objNegFG.EjecutarComando(String.Format("Update dhLiquidacion
                                                            Set
                                                                Aplicado = 0
                                                            Where id_empresa = {0} And 
                                                            IdEmpleado = {1} And 
                                                            IdLiquidacion = {2} And
                                                            IdPlanilla = {3};", IdEmpresa,
                                                                                    gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"),
                                                                                    gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion"),
                                                                                    gcvLiquidacion.GetFocusedRowCellValue("IdPlanilla")))
                    MsgBox(String.Format("Operación Realizada con Exito!"), MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
                    limpiar()
                    cargaRegistros()
                    bloqueaCampos(True)
                End If
            End If
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Limpiar") Then
            Try
                If gcvLiquidacion.GetFocusedRowCellValue("Aplicado") Then
                    MsgBox("No se puede borrar esta liquidación porque esta enllavada o aplicada, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                ElseIf gcvLiquidacion.GetFocusedRowCellValue("Pagado") Then
                    MsgBox("No se puede borrar esta liquidación porque esta enllavada o aplicada, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                ElseIf gcvLiquidacion.GetFocusedRowCellValue("Contabilizado") Then
                    MsgBox("No se puede borrar esta liquidación porque esta contabilizada, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
                If MsgBox("¿Esta seguro que desea eliminar esta liquidación?", vbYesNo, "Elija su opción") = vbYes Then
                    objNegFG.EjecutarComando(String.Format("
                            DECLARE @Error NVARCHAR(4000)
                                                            
                            BEGIN TRAN
                            BEGIN TRY
                                UPDATE dcpp
                                SET
	                                dcpp.[Monto Pagado] = dcpp.[Monto Pagado] - (
		                                SELECT	dlpp.[Monto Pagado]
		                                FROM dhLiquidacionPrestamoPagos AS dlpp
		                                WHERE dlpp.id_empresa = dcpp.id_empresa AND 
		                                dlpp.IdPrestamo = dcpp.IdPrestamo AND 
		                                dlpp.IdCuota = dcpp.Id	
	                                ),
                                    dcpp.um = '{3}',
                                    dcpp.fm = GETDATE()
                                FROM dhColaboradorPrestamoPagos AS dcpp
                                WHERE dcpp.id_empresa = {0} AND dcpp.IdPrestamo IN (
	                                SELECT dlpp.IdPrestamo
	                                FROM dhLiquidacionPrestamoPagos AS dlpp
	                                WHERE dlpp.id_empresa = dcpp.id_empresa AND 
	                                dlpp.IdPrestamo = dcpp.IdPrestamo AND
                                    dlpp.IdLiquidacion = {2}
                                );

                                UPDATE dcp
                                SET
                                    dcp.Pagado = 0,
                                    dcp.um = '{3}',
                                    dcp.fm = GETDATE()
                                FROM dhColaboradorPrestamo AS dcp
                                WHERE id_empresa = {0} AND IdPrestamo IN (
	                                SELECT	dlp.IdPrestamo
	                                FROM dhLiquidacionPrestamo AS dlp
	                                WHERE dlp.id_empresa = dcp.id_empresa AND 
	                                dlp.IdLiquidacion = {2} AND 
	                                dlp.IdPrestamo = dcp.IdPrestamo 	
                                ); 
                                
                                DELETE FROM dhColaboradorAñoFiscal WHERE id_empresa = {0} AND IdEmpleado = {1} AND IdLiquidacion = {2};
                                DELETE FROM dhColaboradorPeriodoFiscal WHERE id_empresa = {0} AND IdEmpleado = {1} AND IdLiquidacion = {2};
                                DELETE FROM dhLiquidacionPrestamoPagos WHERE id_empresa = {0} AND IdEmpleado = {1} AND IdLiquidacion = {2};
			                    DELETE FROM dhLiquidacionPrestamo WHERE id_empresa = {0} AND IdEmpleado = {1} AND IdLiquidacion = {2};
			                    DELETE FROM dhLiquidacionDeducciones WHERE id_empresa = {0} AND IdEmpleado = {1} AND IdLiquidacion = {2};
			                    DELETE FROM dhLiquidacionIngresos WHERE id_empresa = {0} AND IdEmpleado = {1} AND IdLiquidacion = {2};
			                    DELETE FROM dhLiquidacion WHERE id_empresa = {0} AND IdEmpleado = {1} AND IdLiquidacion = {2};
                                COMMIT TRAN
	                        END TRY
	                        BEGIN CATCH
		                        SET @Error = ERROR_MESSAGE()
		                        RAISERROR(@Error,16,1)
		                        ROLLBACK TRAN
	                        END CATCH;",
                            IdEmpresa,
                            gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"),
                            gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion"),
                            Usuario))
                End If
                cargaRegistros()
                limpiar()
                bloqueaCampos(True)
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Pagar") Then
            If MesCerrado(Year(gcvLiquidacion.GetFocusedRowCellValue("Fecha")), Month(gcvLiquidacion.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("No se puede pagar esta Liquidación porque el mes contable esta cerrado, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gcvLiquidacion.GetFocusedRowCellValue("Pagado") Then
                MsgBox("La Liquidación no puede ser desaplicada porque ya se encuentra pagada, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If MsgBox("¿Esta seguro(a) que desea Pagar la Liquidación?", vbYesNo, "Elija su opción") = vbYes Then
                    Dim fPagoLiquidacion As New xfSelectBancoPagoLiquidacion

                    fPagoLiquidacion.teIdLiquidacion.EditValue = gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion")
                    fPagoLiquidacion.teIdEmpleado.EditValue = gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado")
                    fPagoLiquidacion.tBeneficiario.EditValue = gcvLiquidacion.GetFocusedRowCellValue("Nombre Completo")
                    fPagoLiquidacion.deFecha.EditValue = gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida")
                    fPagoLiquidacion.ShowDialog()

                    limpiar()
                    cargaRegistros()
                    bloqueaCampos(True)
                End If
            End If
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Desaplicar Pago") Then
            Dim dsm As New DataSet

            Try
                If MesCerrado(Year(gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida")), Month(gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida"))) Then
                    MsgBox("No se puede eliminar el pago esta Liquidación porque el mes contable esta cerrado, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                End If

                If gcvLiquidacion.GetFocusedRowCellValue("Pagada") = False Then
                    If gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion") <> 0 And gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado") <> 0 Then
                        Try
                            Dim fEliminarPago As New xfEliminarPagoLiquidacion

                            fEliminarPago.IdLiquidacion = gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion")
                            fEliminarPago.IdEmpleado = gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado")
                            fEliminarPago.Show()

                            limpiar()
                            cargaRegistros()
                            bloqueaCampos(True)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                            gcvLiquidacion.MoveLast()
                        End Try
                    End If
                Else
                    MsgBox("No se puede revertir la Liquidación, verifique el Id de Liquidación o de Empleado, por favor verifique", vbInformation + vbOKOnly, "Advertencia")
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Contabilizar") Then
            Try
                Dim IdAsiento As String = String.Empty

                If MesCerrado(Year(gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida")), Month(gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida"))) Then
                    MsgBox("No se puede contabilizar esta Planilla porque el mes contable esta cerrado, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
                If gcvLiquidacion.GetFocusedRowCellValue("Contabilizado") Then
                    MsgBox("La Liquidación ya ha sido contabilizada, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
                If gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion") <> 0 And gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado") <> 0 Then
                    objNConta.spContabilizarLiquidacion(IdEmpresa,
                                                     gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion"),
                                                     gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"),
                                                     IdAsiento,
                                                     Usuario)
                    MsgBox("Operación Realizada con éxito, el Asiento Contables es: " & IdAsiento, vbOKOnly, "Felicidades")

                    limpiar()
                    cargaRegistros()
                    bloqueaCampos(True)
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Descontabilizar") Then
            Try
                If MesCerrado(Year(gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida")), Month(gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida"))) Then
                    MsgBox("No se puede descontabilizar esta Liquidación porque el mes contable esta cerrado, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
                If gcvLiquidacion.GetFocusedRowCellValue("Contabilizado") = False Then
                    MsgBox("La planilla no ha sido contabilizada, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
                If gcvLiquidacion.GetFocusedRowCellValue("Contabilizado") Then
                    If gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion") <> 0 And gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado") <> 0 Then
                        objNegFG.EjecutarComando(String.Format("DECLARE @Error NVARCHAR(4000)
                                                                    
                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    DELETE FROM cAsientoSoportes WHERE id_empresa = {0} And IdAsiento = '{3}';
                                                                    DELETE FROM cAsientoDetalle WHERE id_empresa = {0} And IdAsiento = '{3}';
                                                                    DELETE FROM cAsientoMaestro WHERE id_empresa = {0} And IdAsiento = '{3}';

                                                                    UPDATE dhLiquidacion
                                                                    SET
                                                                        Contabilizado = 0,
                                                                        IdAsientoContable = ''
                                                                    WHERE id_empresa = {0} AND
                                                                    IdLiquidacion = {1} AND
                                                                    IdEmpleado = {2}

                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = ERROR_MESSAGE()
		                                                            RAISERROR(@Error,16,1)
		                                                            ROLLBACK TRAN
                                                                END CATCH", IdEmpresa,
                                                                           gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion"),
                                                                           gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"),
                                                                           gcvLiquidacion.GetFocusedRowCellValue("IdAsientoContable")))
                        MsgBox("Operación Realizada con éxito", vbOKOnly, "Felicidades")

                        limpiar()
                        cargaRegistros()
                        bloqueaCampos(True)
                    End If

                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("refrescar") Then
            limpiar()
            CargarEmp()
            cargaRegistros()
            bloqueaCampos(True)
        End If
    End Sub

    Private Sub imprimir()
        Dim dl As New DataSet

        If objEntP.IdLiquidacion = 0 Or objEntP.IdLiquidacion = Nothing Then
            MsgBox("Debe cargar un registro", vbOKOnly, "Advertencia")
            Return
        End If

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim InformeM1 As New xrLiquidacion
        Dim InformeDeduccion As New xrLiquidaDedu
        Dim InformeIngresos As New xrLiquidaIngre
        Dim InformeIngresosNG As New xrLiquidaIngre
        Dim InformePrestamo As New xrLiquidaPres
        Dim ds As New DataSet

        dl = objNegFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
            InformeM1.xrpbLogo.Image = Nothing
        Else
            Dim Img() As Byte = Nothing
            Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
            Try
                Dim ms As New MemoryStream(Img)
                InformeM1.xrpbLogo.Sizing = PictureSizeMode.Stretch
                InformeM1.xrpbLogo.Image = Image.FromStream(ms)
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If

        ds = objNegFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            InformeM1.DataSource = Nothing
            InformeDeduccion.DataSource = Nothing
            InformePrestamo.DataSource = Nothing

            InformeIngresos.DataSource = objNegFG.Consultas(String.Format("
                    select  *
                    from dhLiquidacionIngresos ld
                    inner join dhIngresos d 
	                    on d.IdIngreso = ld.IdIngreso and d.id_empresa = ld.id_empresa
                    where IdEmpleado = {1} and ld.id_empresa = {0} and IdLiquidacion = {2}
                    and d.[Sujeto INSS] = 1 And ld.Total > 0", IdEmpresa,
                    gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"),
                    gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion")), "ingresos")

            InformeIngresosNG.DataSource = objNegFG.Consultas(String.Format("
                    select  *
                    from dhLiquidacionIngresos ld
                    inner join dhIngresos d 
	                    on d.IdIngreso = ld.IdIngreso and d.id_empresa = ld.id_empresa
                    where IdEmpleado = {1} and ld.id_empresa = {0} and IdLiquidacion = {2}
                    and d.[Sujeto INSS] = 0 And ld.Total > 0", IdEmpresa,
                    gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"),
                    gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion")), "ingresos")

            InformeDeduccion.DataSource = objNegFG.Consultas(String.Format("
                    select  *
                    from dhLiquidacionDeducciones ld
                    inner join dhDeducciones d 
	                    on d.IdDeduccion = ld.IdDeduccion and d.id_empresa = {0}
                    where IdEmpleado = {1} and ld.id_empresa = {0} and IdLiquidacion = {2}
                    and ld.Total > 0 and ld.IdDeduccion Not In (2,4)", IdEmpresa,
                    gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"),
                    gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion")), "deduccion")

            InformePrestamo.DataSource = objNegFG.Consultas(String.Format("
                        SELECT
						T.id_empresa,
						T.IdPrestamo,
						T.Clasificacion,
						T.[Monto Prestamo],
						SUM(T.[Total Cancelado]) AS [Total Cancelado] 
					FROM 
					(
						Select  ld.id_empresa,ld.IdLiquidacion,ld.IdPrestamo,ld.[Monto Prestamo],
								(
									Select Coalesce(Sum([Monto Pagado]),0) 
									From dhColaboradorPrestamoPagos As Q1 
									Where Q1.id_empresa = ld.id_empresa And 
									Q1.IdPrestamo = ld.IdPrestamo And
									Q1.IdEmpleado = ld.IdEmpleado And 
									Q1.Id = ldp.IdCuota
								) As [Total Cancelado],
								(
									Select Descripcion 
									From dhTiposPrestamo As dtp
									Where dtp.id_empresa = ld.id_empresa And
									dtp.IdTipoPrestamo In (
										Select  dcp.IdTipoPrestamo
										From dhColaboradorPrestamo As dcp
										Where dcp.id_empresa = ld.id_empresa And 
										dcp.IdPrestamo = ld.IdPrestamo
									)
								) As Clasificacion
						From dhLiquidacionPrestamo As ld
						Inner Join dhLiquidacionPrestamoPagos As ldp On
							ldp.id_empresa = ld.id_empresa And
							ldp.IdEmpleado = ld.IdEmpleado And 
							ldp.IdPrestamo = ld.IdPrestamo
						Inner Join dhDeducciones d On 
							d.IdDeduccion = ld.IdDeduccion And 
							d.id_empresa = ld.id_empresa
						Where ld.IdEmpleado = {1} And ld.id_empresa = {0} 
						And ld.IdLiquidacion = {2}
					) AS T
					GROUP BY T.id_empresa,T.IdPrestamo,T.IdLiquidacion,T.Clasificacion,T.[Monto Prestamo]
                        /*Select  *,
                            (
                                Select Coalesce(Sum([Monto Pagado]),0) 
                                From dhColaboradorPrestamoPagos As Q1 
                                Where Q1.id_empresa = ld.id_empresa And 
                                Q1.IdPrestamo = ld.IdPrestamo And
                                Q1.IdEmpleado = ld.IdEmpleado And 
                                Q1.IdCuota = ldp.Id
                            ) As [Total Cancelado],
                            (
                                Select Descripcion 
                                From dhTipoPrestamo As dtp
                                dtp.id_empresa = ld.id_empresa And
                                dtp.IdTipoPrestamo In (
                                    Select  dcp.IdTipoPrestamo
                                    From dhColaboradorPrestamo As dcp
                                    Where dcp.id_empresa = ld.id_empresa And 
                                    dcp.IdPrestamo = ld.IdPrestamo
                                )
                            ) As Clasificacion
                    From dhLiquidacionPrestamo As ld
                    Inner Join dhLiquidacionPrestamoPagos As ldp
                        ldp.id_empresa = ld.id_emnpresa And
                        ldp.IdEmpleado = ld.IdEmpleado And 
                        ldp.IdPrestamo = ld.IdPrestamo
                    Inner Join dhDeducciones d On 
                        d.IdDeduccion = ld.IdDeduccion And 
                        d.id_empresa = ld.id_empresa
                    Where IdEmpleado = {1} And ld.id_empresa = {0} 
                    And IdLiquidacion = {2}*/", IdEmpresa,
                    gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"),
                    gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion")), "prestamo")

            InformeM1.DataSource = objNegFG.EjecutarSP(String.Format("exec [dbo].[spImprimeLiquidacion] {0},{1},{2},'{3}'", gcvLiquidacion.GetFocusedRowCellValue("IdLiquidacion"),
                    IdEmpresa,
                    gcvLiquidacion.GetFocusedRowCellValue("IdEmpleado"),
                    Format(gcvLiquidacion.GetFocusedRowCellValue("Fecha Salida"), "dd/MM/yyyy")))

            InformeM1.SubIngresosG.ReportSource = InformeIngresos
            InformeM1.SubIngresosNG.ReportSource = InformeIngresosNG
            'InformeM1.SubIngresos.ReportSource = InformeIngresos
            InformeM1.subDeducciones.ReportSource = InformeDeduccion
            InformeM1.subPrestamos.ReportSource = InformePrestamo

            If InformeM1.RowCount > 0 Then
                Dim Reporte As New xfReportes
                InformeM1.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = InformeM1.PrintingSystem
                If ceSI.Checked And cbeMR.Text = "Renuncia Inmediata" Then
                    InformeM1.xrtcIndemnizacion.Text = "Indemnización (No se calcula por ser Renuncia Inmediata)" ', "Indemnización")
                ElseIf ceSI.Checked And cbeMR.Text = "Abandono de Trabajo" Then
                    InformeM1.xrtcIndemnizacion.Text = "Indemnización (No se calcula por ser Abandono de Trabajo)" ', "Indemnización")
                Else
                    InformeM1.xrtcIndemnizacion.Text = "Indemnización"
                End If

                InformeM1.xlPeriodoBC.Text = RazonSocial
                InformeM1.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que mostrar, por favor verifique", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub glueColaborador_Popup(sender As Object, e As EventArgs) Handles glueColaborador.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub gluePlanilla_Popup(sender As Object, e As EventArgs) Handles gluePlanilla.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub ceVacacionesManuales_CheckedChanged(sender As Object, e As EventArgs) Handles ceVacacionesManuales.CheckedChanged
        If ceVacacionesManuales.Checked Then
            teVacaciones.Enabled = True
        Else
            teVacaciones.Enabled = False
        End If
    End Sub

    Private Sub ceSI_EditValueChanged(sender As Object, e As EventArgs) Handles ceSI.EditValueChanged
        ValoresMR(ceSI.Checked)
    End Sub

    Private Sub ValoresMR(opc As Boolean)
        If opc Then
            cbeMR.Properties.Items.Clear()
            cbeMR.Properties.Items.Add("Renuncia Inmediata")
            cbeMR.Properties.Items.Add("Abandono de Trabajo")
        Else
            cbeMR.Properties.Items.Clear()
            cbeMR.Properties.Items.Add("Cancelación de Contrato")
            cbeMR.Properties.Items.Add("Renuncia con Preaviso")
            cbeMR.Properties.Items.Add("Finalización de Contrato por Tiempo Determinado")
        End If
    End Sub

    Private Sub deFechaSalida_EditValueChanged_1(sender As Object, e As EventArgs) Handles deFechaSalida.EditValueChanged
        CargarPlanillas()
    End Sub

    Private Sub gcLiquidacion_Click(sender As Object, e As EventArgs) Handles gcLiquidacion.Click
        cargarObjeto()
        bloqueaCampos(False)
        glueColaborador.Properties.ReadOnly = True
    End Sub

    Private Sub glueColaborador_EditValueChanged(sender As Object, e As EventArgs) Handles glueColaborador.EditValueChanged

    End Sub

    Private Sub gcLiquidacion_DoubleClick(sender As Object, e As EventArgs) Handles gcLiquidacion.DoubleClick
        cargarObjeto()
        bloqueaCampos(False)
        glueColaborador.Properties.ReadOnly = True
        detalle.ShowDialog()
    End Sub
End Class
