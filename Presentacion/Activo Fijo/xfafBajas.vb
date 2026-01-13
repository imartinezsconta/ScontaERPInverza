Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfafBajas
    Dim objnFG As New nFuncionesGenerales
    Dim objnAFBajas As New nafBajas

#Region "Metodos"
    Private Sub CargarListado()
        Dim ds As New DataSet

        gcDatos.DataSource = Nothing
        gvDatos.Columns.Clear()

        ds = objnFG.Consultas(String.Format("SELECT 
	                                               B.[id_empresa]
                                                  ,B.Contabilizada
                                                  ,B.IdAsientoContable
                                                  ,B.[Etiqueta]
                                                  ,F.Descripcion As [Nombre Activo]
                                                  ,B.[IdEmpleado]
	                                              ,D.[No Cedula]
	                                              ,D.[Nombre Completo]
                                                  ,B.[Tipo Baja]
                                                  ,B.[Descripcion]
                                                  ,B.[Fecha]
                                                  ,B.[IdEmpleadoAprueba]
                                                  ,C.[No Cedula]
                                                  ,C.[Nombre Completo] As [Nombre Colaborador Autoriza]
                                                  ,B.[Valor Baja]
                                                  ,B.[Otras CC por Cobrar]
                                                  ,E.Descripcion As [Nombre Cuenta]
                                              FROM [dbo].[afBajas] B 
                                              INNER JOIN afActivosFijosDetalle F ON
                                                    F.id_empresa = B.id_empresa AND
                                                    F.Etiqueta = B.Etiqueta
                                              INNER JOIN dbo.dhColaborador C ON 
                                                    B.IdEmpleadoAprueba = C.IdEmpleado AND 
                                                    B.id_empresa = C.id_empresa
                                              LEFT OUTER JOIN dbo.dhColaborador D ON 
                                                    B.IdEmpleado = D.IdEmpleado AND 
                                                    B.id_empresa = D.id_empresa
                                              LEFT OUTER JOIN cCatalogoContable As E ON
                                                    B.id_empresa = E.id_empresa AND
                                                    B.[Otras CC por Cobrar] = E.Cuenta
                                              WHERE B.id_empresa = {0}", IdEmpresa), "afBajas")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub CargarComboBoxes()
        Dim ds As New DataSet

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
                                            Where AD.id_empresa = {0} AND AD.Estado = 1 AND
                                            AD.Disponible > 0
                                            Order By C.Descripcion", IdEmpresa), "ActivoFijoDetalle")
        gluevActivoFijo.Columns.Clear()
        glueActivoFijo.Properties.DataSource = ds.Tables(0)
        glueActivoFijo.Properties.ValueMember = "Etiqueta"
        glueActivoFijo.Properties.DisplayMember = "Descripcion"
        gluevActivoFijo.OptionsView.ColumnAutoWidth = False
        gluevActivoFijo.BestFitColumns()
        glueActivoFijo.Properties.BestFitMode = BestFitMode.BestFitResizePopup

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
                                            Where C.id_empresa = {0} And C.[Estado Empleado] IN (1,2,3);", IdEmpresa), "Colaboradores")
        gluevColaborador.Columns.Clear()
        glueColaborador.Properties.DataSource = ds.Tables(0)
        glueColaborador.Properties.ValueMember = "IdEmpleado"
        glueColaborador.Properties.DisplayMember = "Nombre Completo"
        gluevColaborador.OptionsView.ColumnAutoWidth = False
        gluevColaborador.BestFitColumns()
        glueColaborador.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        gluevEmpleadoAprueba.Columns.Clear()
        glueEmpleadoAprueba.Properties.DataSource = ds.Tables(0)
        glueEmpleadoAprueba.Properties.ValueMember = "IdEmpleado"
        glueEmpleadoAprueba.Properties.DisplayMember = "Nombre Completo"
        gluevEmpleadoAprueba.OptionsView.ColumnAutoWidth = False
        gluevEmpleadoAprueba.BestFitColumns()
        glueEmpleadoAprueba.Properties.BestFitMode = BestFitMode.BestFitResizePopup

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
            'Cuenta Contable
            glueCC.Properties.View.Columns.Clear()
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "Cuenta"
            glueCC.Properties.DisplayMember = "Descripcion"
            glueCC.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        End If

    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
        wuiBotones.Buttons(6).Properties.Enabled = opc
        wuiBotones.Buttons(7).Properties.Enabled = opc
        wuiBotones.Buttons(8).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        glueActivoFijo.EditValue = String.Empty
        glueActivoFijo.Text = String.Empty
        glueColaborador.EditValue = -1
        glueColaborador.Text = "-1"
        glueEmpleadoAprueba.EditValue = -1
        glueEmpleadoAprueba.Text = "-1"
        deFecha.EditValue = Format(Now, "yyyy/MM/dd")
        cbTipoBaja.EditValue = String.Empty
        cbTipoBaja.Text = String.Empty
        txtDescripcion.EditValue = String.Empty
        txtDescripcion.Text = String.Empty
        txtValorBaja.EditValue = 0
        glueCC.EditValue = "-1"
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If (glueActivoFijo.Text = String.Empty) Then
            Validar = False
            MessageBox.Show("Debe seleccionar un activo.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            glueActivoFijo.Select()
        End If
        If (cbTipoBaja.Text = String.Empty) Then
            Validar = False
            MessageBox.Show("Debe seleccionar un tipo de baja.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            cbTipoBaja.Select()
        End If
        If (deFecha.Text = String.Empty) Then
            Validar = False
            MessageBox.Show("Debe seleccionar una fecha.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            deFecha.Select()
        End If
        If (glueEmpleadoAprueba.Text = String.Empty) Then
            Validar = False
            MessageBox.Show("Debe seleccionar una un empleado que aprueba la baja.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            deFecha.Select()
        End If
        If glueCC.EditValue = "-1" And (cbTipoBaja.Text = "VENTA" Or cbTipoBaja.Text = "ROBO") Then
            Validar = False
            MessageBox.Show("Debe seleccionar una cuenta contable para continuar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            glueCC.Select()
        End If
    End Function

    Private Sub Guardado()
        Dim objeBajas As New eafBajas
        Dim ds As New DataSet
        Dim _fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        ds = objnFG.Consultas(String.Format("Select COALESCE([Valor Libros],0) From afActivosFijosDetalle Where id_empresa = {0} And Etiqueta = '{1}';", IdEmpresa, glueActivoFijo.EditValue), "VL")

        objeBajas.IdEmpresa = IdEmpresa
        objeBajas.Etiqueta = glueActivoFijo.EditValue
        objeBajas.IdEmpleado = IIf(Convert.ToInt32(glueColaborador.EditValue) = -1, 0, glueColaborador.EditValue)
        objeBajas.TipoBaja = cbTipoBaja.EditValue
        objeBajas.Fecha = _fecha
        objeBajas.ValorBaja = txtValorBaja.EditValue
        objeBajas.IdEmpleadoAprueba = glueEmpleadoAprueba.EditValue
        objeBajas.Descripcion = txtDescripcion.EditValue
        objeBajas.uc = Usuario
        objeBajas.OtrasCCxCobrar = IIf(glueCC.EditValue = "-1", "", glueCC.EditValue)
        objeBajas.ValorLibros = ds.Tables(0).Rows(0).Item(0)

        objnAFBajas.spafBajas(objeBajas)
        MessageBox.Show("Registro guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

#End Region

#Region "Acciones"

#End Region

    Private Sub xfafBajas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            With Me.glueCC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueColaborador.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueEmpleadoAprueba.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            Limpiar()
            CargarListado()
            CargarComboBoxes()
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
                    Limpiar()
                    Habilitar(False)
                Case "Guardar"
                    If Validar() Then
                        Guardado()
                        Limpiar()
                        CargarListado()
                        Habilitar(True)
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Adjuntar"
                    Dim instancia As New xfafBajasSoporte
                    instancia.tEmpresa.Text = IdEmpresa
                    instancia.teRazonSocial.Text = RazonSocial
                    instancia.txtActivo.Text = gvDatos.GetFocusedRowCellValue("Etiqueta") 'gvDatos.GetFocusedRowCellValue("IdLoteDetalle")
                    instancia.tIdSoporte.Text = ""
                    instancia.ShowDialog()
                    Limpiar()
                    CargarListado()
                    Habilitar(True)
                Case "Borrar"
                    'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
                    If PermisoAdministrador = False Then
                        MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvDatos.GetFocusedRowCellValue("Contabilizada") Then
                        MessageBox.Show("Este registro ya fue Contabilizado, por favor verifique", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                    If MessageBox.Show("¿Está seguro de Borrar esta Baja?", "Elija su opción", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                                                                Declare @Error          NVARCHAR(4000),
                                                                        @IdEmpleado     INT = {0}

                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    UPDATE afActivosFijosDetalle
		                                                            SET
		                                                                Estado = 1,
			                                                            Bajas = IIF('{3}' <> 'Venta',0,[Bajas]),
			                                                            Vendidos = IIF('{3}' = 'Venta',0,[Vendidos])
		                                                            WHERE id_empresa = {1} AND Etiqueta = '{2}';

                                                                    IF @IdEmpleado <> 0
                                                                    BEGIN
                                                                        Update aafd
			                                                            SET 
				                                                            aafd.Estado = 'Activo'
			                                                            FROM afAsignacionDetalle aafd
			                                                            INNER JOIN afAsignacion AS aa ON 
				                                                            aa.id_empresa = aafd.id_empresa AND 
				                                                            aa.IdAsignacion = aafd.IdAsignacion
			                                                            WHERE aafd.id_empresa = {1} AND aafd.Etiqueta = '{2}'
			                                                            AND aa.IdEmpleado = @IdEmpleado;
                                                                    END

                                                                    DELETE FROM afBajasSoportes WHERE id_empresa = {1} AND Etiqueta = '{2}';
                                                                    DELETE FROM afBajas WHERE id_empresa = {1} AND Etiqueta = '{2}';

                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = ERROR_MESSAGE()
                                                                    RAISERROR(@Error,16,1)
                                                                    ROLLBACK TRAN
                                                                END CATCH
                                                             ", gvDatos.GetFocusedRowCellValue("IdEmpleado"),
                                                                IdEmpresa,
                                                                gvDatos.GetFocusedRowCellValue("Etiqueta"),
                                                                gvDatos.GetFocusedRowCellValue("Tipo Baja")))
                    End If
                    Limpiar()
                    CargarListado()
                    CargarComboBoxes()
                    Habilitar(True)
                Case "Regresar"
                    Me.Close()
                Case "Actualizar"
                    Limpiar()
                    CargarListado()
                    CargarComboBoxes()
                    Habilitar(True)
                Case "Contabilizar"
                    'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
                    If PermisoAdministrador = False Then
                        MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvDatos.GetFocusedRowCellValue("Contabilizada") Then
                        MessageBox.Show("Este registro ya fue Contabilizado, por favor verifique", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                    If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha")), Month(gvDatos.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    objnFG.EjecutarComando(String.Format("
                                                            Execute spContabilizarBajaActivos
                                                                {0},
                                                                '{1}',
                                                                '{2}',
                                                                '{3}',
                                                                {4},
                                                                '{5}',
                                                                {6},
                                                                '',
                                                                '{7}';
                                                         ", IdEmpresa,
                                                            gvDatos.GetFocusedRowCellValue("Etiqueta"),
                                                            gvDatos.GetFocusedRowCellValue("Tipo Baja"),
                                                            gvDatos.GetFocusedRowCellValue("Descripcion"),
                                                            gvDatos.GetFocusedRowCellValue("IdEmpleado"),
                                                            Format(gvDatos.GetFocusedRowCellValue("Fecha"), "yyyy/MM/dd"),
                                                            gvDatos.GetFocusedRowCellValue("Valor Baja"),
                                                            Usuario))
                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                    Limpiar()
                    CargarListado()
                    CargarComboBoxes()
                    Habilitar(True)
                Case "Descontabilizar"
                    Try

                        Dim RegistrosSeleccionados As Integer() = gvDatos.GetSelectedRows
                        Dim i As Integer = 0

                        If RegistrosSeleccionados.Length > 0 Then
                            Dim FilaSeleccionada As DataRow
                            Dim IdAsiento As String = ""
                            For Each Fila As Integer In RegistrosSeleccionados
                                FilaSeleccionada = gvDatos.GetDataRow(Fila)

                                If MesCerrado(Year(FilaSeleccionada.Item("Fecha")), Month(FilaSeleccionada.Item("Fecha"))) Then
                                    MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                                    Exit Sub
                                End If

                                If FilaSeleccionada.Item("IdAsientoContable") <> vbNullString And FilaSeleccionada.Item("Contabilizada") = True Then
                                    objnFG.EjecutarComando(String.Format("Execute spDescontabilizarBajaActivos {0},'{1}','{2}','{3}'", IdEmpresa,
                                                                         FilaSeleccionada.Item("Etiqueta"), FilaSeleccionada.Item("IdAsientoContable").ToString, Usuario))
                                    i = i + 1
                                    IdAsiento = vbNullString
                                End If
                            Next
                            If i > 0 Then
                                MsgBox("Se descontabilizaron los registros Seleccionados", vbOKOnly, "Operación Realizada con Exito")
                            Else
                                MsgBox("No se descontabilizó ningún registro, por favor verifique que no estén contabilizados", vbOKOnly, "Advertencia")
                            End If

                            Limpiar()
                            CargarListado()
                            CargarComboBoxes()
                            Habilitar(True)
                        Else
                            MsgBox("No ha seleccionado ningún registro para Descontabilizar", MsgBoxStyle.OkOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cbTipoBaja_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbTipoBaja.SelectedIndexChanged
        If cbTipoBaja.Text = "Daño" Or cbTipoBaja.Text = "Donación" Or cbTipoBaja.Text = "Renovación" Then
            glueCC.EditValue = "-1"
            glueCC.Properties.ReadOnly = True
        Else
            glueCC.Properties.ReadOnly = False
        End If
    End Sub

    Private Sub glueCC_CloseUp(sender As Object, e As CloseUpEventArgs) Handles glueCC.CloseUp
        Try
            Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
            Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

            If glueCC.EditValue <> "-1" Then
                If (row.Item("Transaccional") = False) Then
                    MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    e.AcceptValue = False
                Else
                    e.AcceptValue = True
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

End Class