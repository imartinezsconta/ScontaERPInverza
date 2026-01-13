Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Columns

Public Class xfOT
    Dim objnFG As New nFuncionesGenerales
    Dim objeHT As New eHojadeTrabajo
    Dim objeHTIR As New eHojadeTrabajoIR
    Dim objeHTMO As New eHojadeTrabajoMO
    Dim objnHT As New nHojadeTrabajo
    Dim Crear As Boolean = False

    Dim riglueEquipos As New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Dim riglueEmpleados As New DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit
    Dim ritCantidad As New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Dim ritCosto As New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Dim ritCostoMO As New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Dim ritHoras As New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit

    Private Sub CargarAP()
        deFI.EditValue = String.Format("01/{0}/{1}", Microsoft.VisualBasic.Mid(My.Settings.FechaInicial, 4, 2), Microsoft.VisualBasic.Right(My.Settings.FechaInicial, 4))
        deFF.EditValue = String.Format("{0}/{1}/{2}", Microsoft.VisualBasic.Left(My.Settings.FechaFinal, 2), Microsoft.VisualBasic.Mid(My.Settings.FechaFinal, 4, 2), Microsoft.VisualBasic.Right(My.Settings.FechaFinal, 4))
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalleIR.Enabled = Not Opc
        gcDetalleMO.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbImprimir.Enabled = Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalleIR.Columns.Clear()
            gvDetalleMO.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdHojaTrabajo,Q1.Id,Q1.Fecha,Q1.Diagnostico,Q1.[Elaborada Por],Q1.Aprobada,Q1.[Aprobada Por],Q1.[Fecha Aprobacion],Q1.Cerrada,Q1.[Fecha Cierre],Q1.Anulada,Q1.Referencia,Q1.Uc,Q1.Um,Q1.Fc,Q1.Fm 
                                                        From ciHojadeTrabajo As Q1 
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' and id_empresa = {2}", Fi, Ff, IdEmpresa), "Hoja de Trabajo")
            If dsm.Tables("Hoja de Trabajo").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdHojaTrabajo,Q1.Linea,Q1.Id,Q2.Descripcion,Q1.[Cantidad Solicitada],Q1.[Cantidad Aprobada],Q1.Cerrada,Q1.Anulada 
                                              From ciHojadeTrabajoIR As Q1 
                                              Inner Join ciCatalogoEP As Q2 on Q1.Id = Q2.IdEquipoProducto and Q1.id_empresa = Q2.id_empresa
                                              where Q1.id_empresa = {0}", IdEmpresa), "HTIR")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Hoja de Trabajo").Columns("IdHojaTrabajo"), dsm.Tables("HTIR").Columns("IdHojaTrabajo"), False)
                objnFG.ConsultaEspecial(dsm, String.Format("Select IdHojaTrabajo,Linea,[Mano de Obra],Externa,IdEmpleado,[Nombre Completo],[Salario x Hora],Horas,Costo,Observaciones,[Proveedor MO],Cerrada,Anulada 
                                                            From ciHojadeTrabajoMO where id_empresa = {0}", IdEmpresa), "HTMO")
                dsm.Relations.Add("Maestro-DetalleMO", dsm.Tables("Hoja de Trabajo").Columns("IdHojaTrabajo"), dsm.Tables("HTMO").Columns("IdHojaTrabajo"), False)
                gcRegistros.DataSource = dsm.Tables("Hoja de Trabajo")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalleIR.OptionsView.ColumnAutoWidth = False
                gvDetalleMO.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalleIR.BestFitColumns()
                gvDetalleMO.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = XtraGrid.Views.Grid.DetailExpandButtonMode.CheckAllDetails
                My.Settings.FechaInicial = deFI.EditValue
                My.Settings.FechaFinal = deFF.EditValue
                My.Settings.Save()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub xfOT_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        deFF.EditValue = Now
        CargarAP()
        ActualizarAP()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Q1.IdEquipoProducto,Q1.IdEPPadre,Q1.Descripcion,Q1.Imagen,
                                                    (Select Case When SUM(Existencias) Is Null Then 0 Else SUM(Existencias) End From ciEquiposProductosxBodega 
                                                        Where Id = Q1.IdEquipoProducto and id_empresa = {0}) As Existencias 
                                               From ciCatalogoEP As Q1 Where Q1.Activa = 1 and Q1.transaccional = 1 and id_empresa = {0}", IdEmpresa), "Equipos")
        riglueEquipos.View.Columns.Clear()
        riglueEquipos.View.OptionsView.ColumnAutoWidth = False
        riglueEquipos.DataSource = ds.Tables(0)
        riglueEquipos.ValueMember = "IdEquipoProducto"
        riglueEquipos.DisplayMember = "Descripcion"
        riglueEquipos.PopupFormSize = New Size(400, 200)
        riglueEquipos.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select Codigo,Equipo,Marca,Modelo,Serie,Placa 
                                             From ciEquipos where id_empresa = {0}", IdEmpresa), "Equipos")
        gluevEquipo.Columns.Clear()
        gluevEquipo.OptionsView.ColumnAutoWidth = False
        glueEquipo.Properties.DataSource = ds.Tables(0)
        glueEquipo.Properties.ValueMember = "Codigo"
        glueEquipo.Properties.DisplayMember = "Equipo"
        glueEquipo.Properties.PopupFormSize = New Size(400, 200)
        glueEquipo.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select IdEmpleado,[Nombre Completo],[No Cedula] From [dhColaborador] 
                               Where [Estado Empleado] = 1 And IdDepartamento = 3 and id_empresa = {0}", IdEmpresa), "Empleados")
        riglueEmpleados.View.Columns.Clear()
        riglueEmpleados.View.OptionsView.ColumnAutoWidth = False
        riglueEmpleados.DataSource = ds.Tables(0)
        riglueEmpleados.ValueMember = "IdEmpleado"
        riglueEmpleados.DisplayMember = "Nombre Completo"
        riglueEmpleados.PopupFormSize = New Size(400, 200)
        riglueEmpleados.BestFitMode = BestFitMode.BestFitResizePopup

    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            deFecha.EditValue = Now
            tDiagnostico.Text = String.Empty
            tElaborada.Text = String.Empty
            tReferencia.Text = String.Empty
            glueEquipo.EditValue = -1
            gvDetalleIR.Columns.Clear()
            gvDetalleMO.Columns.Clear()
            gcDetalleMO.DataSource = Nothing
            gcDetalleIR.DataSource = Nothing
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        deFecha.Focus()
        tID.Text = "Esperando..."
        CargarDetalle(tID.Text)
        Crear = True
        deFecha.Enabled = True
    End Sub

    Private Sub CargarDetalle(ByVal IdHT As String)
        Dim dsIR As New DataSet
        Dim dsMO As New DataSet

        dsIR = objnFG.Consultas(String.Format("Select Linea,Id,[Cantidad Solicitada],Cerrada,Anulada 
                                               From ciHojadeTrabajoIR 
                                               Where IdHojaTrabajo = '{0}' and id_empresa = {1}", IdHT, IdEmpresa), "HTIR")
        gvDetalleIR.Columns.Clear()
        gcDetalleIR.DataSource = dsIR.Tables(0)
        gvDetalleIR.Columns("Linea").OptionsColumn.AllowEdit = False
        gvDetalleIR.Columns("Id").ColumnEdit = riglueEquipos
        gvDetalleIR.Columns("Cantidad Solicitada").Width = 130
        'gvDetalleIR.Columns("Costo").Width = 130
        'gvDetalleIR.Columns("Total Solicitado").Width = 200
        'gvDetalleIR.Columns("Total Solicitado").OptionsColumn.AllowEdit = False
        gvDetalleIR.Columns("Cerrada").Width = 100
        gvDetalleIR.Columns("Cerrada").OptionsColumn.AllowEdit = False
        gvDetalleIR.Columns("Anulada").Width = 100
        gvDetalleIR.Columns("Anulada").OptionsColumn.AllowEdit = False

        ritCantidad.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        ritCantidad.Mask.EditMask = "n2"
        ritCosto.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        ritCosto.Mask.EditMask = "n2"
        gvDetalleIR.Columns("Cantidad Solicitada").ColumnEdit = ritCantidad
        'gvDetalleIR.Columns("Costo").ColumnEdit = ritCosto

        gvDetalleIR.GroupSummary.Add()
        gvDetalleIR.Columns.Item("Cantidad Solicitada").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Cantidad Solicitada", "Total: {0:n2}")
        'gvDetalleIR.Columns.Item("Costo").Summary.Add(DevExpress.Data.SummaryItemType.Average, "Costo", "Promedio: {0:n2}")
        'gvDetalleIR.Columns.Item("Total Solicitado").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Solicitado", "Total: {0:n2}")

        gvDetalleIR.OptionsView.ColumnAutoWidth = False

        ritHoras.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        ritHoras.Mask.EditMask = "n2"
        ritHoras.Mask.UseMaskAsDisplayFormat = True

        dsMO = objnFG.Consultas(String.Format("Select Linea,[Mano de Obra],Externa,IdEmpleado,[Nombre Completo],[Salario x Hora],Horas,Costo,Observaciones,[Proveedor MO],Cerrada,Anulada 
                                               From ciHojadeTrabajoMO 
                                               Where IdHojaTrabajo = '{0}' and id_empresa = {1}", IdHT, IdEmpresa), "HTMO")
        gvDetalleMO.Columns.Clear()
        gcDetalleMO.DataSource = dsMO.Tables(0)
        gvDetalleMO.Columns("Linea").OptionsColumn.AllowEdit = False
        gvDetalleMO.Columns("Mano de Obra").Width = 300
        gvDetalleMO.Columns("Costo").Width = 130
        gvDetalleMO.Columns("Observaciones").Width = 400
        gvDetalleMO.Columns("Externa").Width = 100
        gvDetalleMO.Columns("IdEmpleado").ColumnEdit = riglueEmpleados
        gvDetalleMO.Columns("Nombre Completo").OptionsColumn.AllowEdit = False
        gvDetalleMO.Columns("Nombre Completo").Width = 300
        gvDetalleMO.Columns("Salario x Hora").Width = 130
        gvDetalleMO.Columns("Horas").Width = 130
        gvDetalleMO.Columns("Horas").ColumnEdit = ritHoras
        gvDetalleMO.Columns("Proveedor MO").Width = 250
        gvDetalleMO.Columns("Proveedor MO").OptionsColumn.AllowEdit = True
        gvDetalleMO.Columns("Cerrada").Width = 100
        gvDetalleMO.Columns("Cerrada").OptionsColumn.AllowEdit = False
        gvDetalleMO.Columns("Anulada").Width = 100
        gvDetalleMO.Columns("Anulada").OptionsColumn.AllowEdit = False

        ritCostoMO.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        ritCostoMO.Mask.EditMask = "n2"
        ritCostoMO.Mask.UseMaskAsDisplayFormat = True
        gvDetalleMO.Columns("Costo").ColumnEdit = ritCostoMO

        gvDetalleMO.GroupSummary.Add()
        gvDetalleMO.Columns.Item("Costo").Summary.Add(DevExpress.Data.SummaryItemType.Average, "Costo", "Promedio: {0:n2}")

        gvDetalleMO.OptionsView.ColumnAutoWidth = False
    End Sub

    Private Sub sbFinalizar_Click(sender As Object, e As EventArgs) Handles sbFinalizar.Click
        Habilitar(True)
        Limpiar()
        xtcPestañas.SelectedTabPageIndex = 0
        CargarAP()
        ActualizarAP()
        Crear = False
    End Sub

    Private Sub gvDetalleMO_InitNewRow(sender As Object, e As XtraGrid.Views.Grid.InitNewRowEventArgs)
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Mano de Obra"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Externa"), True)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Costo"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Observaciones"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Proveedor MO"), "")
    End Sub

    Private Sub gvDetalleIR_InitNewRow(sender As Object, e As XtraGrid.Views.Grid.InitNewRowEventArgs) Handles gvDetalleIR.InitNewRow
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Id"), "")
        'Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Costo"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cantidad Solicitada"), 0)
        'Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Total Solicitado"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cerrada"), False)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Anulada"), False)
    End Sub

    Private Sub gvDetalleIR_InvalidRowException(sender As Object, e As XtraGrid.Views.Base.InvalidRowExceptionEventArgs) Handles gvDetalleIR.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleMO_CellValueChanged(sender As Object, e As XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvDetalleMO.CellValueChanged
        Dim ds As New DataSet
        If e.Column.FieldName.ToString = "Externa" Then
            If gvDetalleMO.GetFocusedRowCellValue("Externa") = False Then
                gvDetalleMO.Columns("IdEmpleado").OptionsColumn.AllowEdit = True
                gvDetalleMO.Columns("Nombre Completo").OptionsColumn.AllowEdit = True
                gvDetalleMO.Columns("Salario x Hora").OptionsColumn.AllowEdit = True
                gvDetalleMO.Columns("Horas").OptionsColumn.AllowEdit = True
                gvDetalleMO.Columns("Costo").OptionsColumn.AllowEdit = True
                gvDetalleMO.Columns("Proveedor MO").OptionsColumn.AllowEdit = False
                gvDetalleMO.SetFocusedRowCellValue("Proveedor MO", "")
                gvDetalleMO.SetFocusedRowCellValue("Salario x Hora", 0)
                gvDetalleMO.SetFocusedRowCellValue("Horas", 0)
            Else
                gvDetalleMO.Columns("IdEmpleado").OptionsColumn.AllowEdit = False
                gvDetalleMO.Columns("Nombre Completo").OptionsColumn.AllowEdit = False
                gvDetalleMO.Columns("Salario x Hora").OptionsColumn.AllowEdit = False
                gvDetalleMO.Columns("Horas").OptionsColumn.AllowEdit = False
                gvDetalleMO.Columns("Proveedor MO").OptionsColumn.AllowEdit = True
                gvDetalleMO.SetFocusedRowCellValue("Proveedor MO", "")
                gvDetalleMO.SetFocusedRowCellValue("IdEmpleado", "")
                gvDetalleMO.SetFocusedRowCellValue("Nombre Completo", "")
                gvDetalleMO.SetFocusedRowCellValue("Salario x Hora", 0)
                gvDetalleMO.SetFocusedRowCellValue("Horas", 0)
            End If
        ElseIf e.Column.FieldName.ToString = "IdEmpleado" And Not IsDBNull(gvDetalleMO.GetFocusedRowCellValue("IdEmpleado")) Then
            If gvDetalleMO.GetFocusedRowCellValue("IdEmpleado") <> vbNullString Then
                ds = objnFG.Consultas(String.Format("Select [Salario Mensual],[Nombre Completo] 
                                                     From [dhColaborador] 
                                                     Where IdEmpleado = '{0}' and id_empresa = {1}",
                                                     gvDetalleMO.GetFocusedRowCellValue("IdEmpleado"),
                                                     IdEmpresa), "ConsultaEmp")
                gvDetalleMO.SetFocusedRowCellValue("Nombre Completo", ds.Tables(0).Rows(0).Item(1))
                gvDetalleMO.SetFocusedRowCellValue("Salario x Hora", ds.Tables(0).Rows(0).Item(0) / 30 / 8)
            End If
        ElseIf e.Column.FieldName.ToString = "Horas" Then
            gvDetalleMO.SetFocusedRowCellValue("Costo", gvDetalleMO.GetFocusedRowCellValue("Salario x Hora") * gvDetalleMO.GetFocusedRowCellValue("Horas"))
        End If
    End Sub

    Private Sub gvDetalleMO_InvalidRowException(sender As Object, e As XtraGrid.Views.Base.InvalidRowExceptionEventArgs) Handles gvDetalleMO.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tElaborada.Text = vbNullString Then
            Me.acMensajes.Show(Me, "Nuevo Mensaje", "Se debe ingresar el nombre de la persona quien elabora la orden de trabajo")
            Validar = False
            Me.tElaborada.Focus()
        ElseIf glueEquipo.EditValue = vbNullString Then
            Me.acMensajes.Show(Me, "Nuevo Mensaje", "Debe seleccionar el equipo al cual se le sometera la orden de trabajo")
            Validar = False
            Me.glueEquipo.Focus()
        ElseIf tDiagnostico.Text = vbNullString Then
            Me.acMensajes.Show(Me, "Nuevo Mensaje", "Debe especificar el diagnóstico al equipo para soportar la elaboración de la orden de trabajo")
            Validar = False
            Me.glueEquipo.Focus()
        End If
    End Function

    Private Sub gvDetalleIR_RowUpdated(sender As Object, e As XtraGrid.Views.Base.RowObjectEventArgs) Handles gvDetalleIR.RowUpdated
        Try
            If Validar() Then
                objeHT.IdEmpresa = IdEmpresa
                objeHT.IdHojaTrabajo = IIf(tID.Text = vbNullString, "", tID.Text)
                objeHT.Id = glueEquipo.EditValue  'gluevEquipo.GetFocusedRowCellValue("IdEquipoTrabajo")
                objeHT.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeHT.Diagnostico = tDiagnostico.Text
                objeHT.ElaboradaPor = tElaborada.Text
                objeHT.Referencia = IIf(tReferencia.Text = vbNullString, "", tReferencia.Text)
                objeHT.Aprobada = False
                objeHT.AprobadaPor = vbNullString
                objeHT.Cerrada = False
                objeHT.Anulada = False
                objeHT.Uc = Usuario
                objeHT.Um = Usuario

                objeHTIR.IdEmpresa = IdEmpresa
                objeHTIR.Linea = 0
                objeHTIR.Id = gvDetalleIR.GetFocusedRowCellValue("Id")
                objeHTIR.CantidadSolicitada = gvDetalleIR.GetFocusedRowCellValue("Cantidad Solicitada")
                objeHTIR.Costo = 0 'gvDetalleIR.GetFocusedRowCellValue("Costo")
                objeHTIR.CantidadAprobada = 0
                objeHTIR.Cerrada = False
                objeHTIR.Anulada = False

                objnHT.acHojadeTrabajoIR(objeHT, objeHTIR)
                tID.Text = objeHT.IdHojaTrabajo
                CargarDetalle(tID.Text)
                CargarAuxiliares()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            CargarDetalle(tID.Text)
        End Try
    End Sub

    Private Sub gvDetalleIR_ValidateRow(sender As Object, e As XtraGrid.Views.Base.ValidateRowEventArgs) Handles gvDetalleIR.ValidateRow
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
        Dim cCantidad As GridColumn = Vista.Columns("Cantidad Solicitada")
        'Dim cCosto As GridColumn = Vista.Columns("Costo")

        Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)
        'Dim vCosto As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCosto), Double)

        'Dim vDebeC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDebeC), Double)
        'Dim vHaberC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cHaberC), Double)
        'Dim vDebeU As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDebeU), Double)
        'Dim vHaberU As Double = CType(Vista.GetRowCellValue(e.RowHandle, cHaberU), Double)

        'Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.Text))

        If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor que cero, por favor verifique")
            'ElseIf IsDBNull(Vista.GetRowCellValue(e.RowHandle, cCosto)) Or Val(Vista.GetRowCellValue(e.RowHandle, cCosto)) = 0 Then
            'e.Valid = False
            'Vista.SetColumnError(cCosto, "Debe de registrar un costo mayor que cero para poder continuar, por favor verifique")
        End If
    End Sub

    Private Sub gvDetalleMO_RowUpdated(sender As Object, e As XtraGrid.Views.Base.RowObjectEventArgs) Handles gvDetalleMO.RowUpdated
        Try
            If Validar() Then
                objeHT.IdHojaTrabajo = IIf(tID.Text = vbNullString, "", tID.Text)
                objeHT.Id = glueEquipo.EditValue  'gluevEquipo.GetFocusedRowCellValue("IdEquipoTrabajo")
                objeHT.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeHT.Diagnostico = tDiagnostico.Text
                objeHT.ElaboradaPor = tElaborada.Text
                objeHT.Referencia = IIf(tReferencia.Text = vbNullString, "", tReferencia.Text)
                objeHT.Aprobada = False
                objeHT.AprobadaPor = vbNullString
                objeHT.Cerrada = False
                objeHT.Anulada = False
                objeHT.Uc = Usuario
                objeHT.Um = Usuario

                objeHTMO.Linea = IIf(IsDBNull(gvDetalleMO.GetFocusedRowCellValue("Linea")), 0, gvDetalleMO.GetFocusedRowCellValue("Linea"))
                objeHTMO.ManodeObra = gvDetalleMO.GetFocusedRowCellValue("Mano de Obra")
                objeHTMO.Costo = gvDetalleMO.GetFocusedRowCellValue("Costo")
                objeHTMO.Observaciones = gvDetalleMO.GetFocusedRowCellValue("Observaciones")
                objeHTMO.ProveedorMO = gvDetalleMO.GetFocusedRowCellValue("Proveedor MO")
                objeHTMO.Externa = IIf(IsDBNull(gvDetalleMO.GetFocusedRowCellValue("Externa")), False, gvDetalleMO.GetFocusedRowCellValue("Externa"))
                'If gvDetalleMO.GetFocusedRowCellValue("Externa") = False Then
                If objeHTMO.Externa = False Then
                    objeHTMO.IdEmpleado = gvDetalleMO.GetFocusedRowCellValue("IdEmpleado")
                    objeHTMO.NombreCompleto = gvDetalleMO.GetFocusedRowCellValue("Nombre Completo")
                    objeHTMO.SalarioxHoras = gvDetalleMO.GetFocusedRowCellValue("Salario x Hora")
                    objeHTMO.Horas = gvDetalleMO.GetFocusedRowCellValue("Horas")
                Else
                    objeHTMO.IdEmpleado = "" 'gvDetalleMO.GetFocusedRowCellValue("IdEmpleado")
                    objeHTMO.NombreCompleto = "" 'gvDetalleMO.GetFocusedRowCellValue("Nombre Completo")
                    objeHTMO.SalarioxHoras = 0 'gvDetalleMO.GetFocusedRowCellValue("Salario x Hora")
                    objeHTMO.Horas = 0 'gvDetalleMO.GetFocusedRowCellValue("Horas")
                End If
                objeHTMO.Cerrada = False
                objeHTMO.Anulada = False

                objnHT.acHojadeTrabajoMO(objeHT, objeHTMO)
                tID.Text = objeHT.IdHojaTrabajo
                CargarDetalle(tID.Text)
                CargarAuxiliares()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            CargarDetalle(tID.Text)
        End Try
    End Sub

    Private Sub gvDetalleMO_ValidateRow(sender As Object, e As XtraGrid.Views.Base.ValidateRowEventArgs) Handles gvDetalleMO.ValidateRow
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
        'Dim cCantidad As GridColumn = Vista.Columns("Cantidad Solicitada")
        Dim cCosto As GridColumn = Vista.Columns("Costo")
        Dim cMO As GridColumn = Vista.Columns("Mano de Obra")
        'Dim cProveedorMO As GridColumn = Vista.Columns("Proveedor MO")

        'Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)
        'Dim vCosto As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCosto), Double)

        'If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) = 0 Then
        'e.Valid = False
        'Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor que cero, por favor verifique")
        'Else
        If IsDBNull(Vista.GetRowCellValue(e.RowHandle, cCosto)) Or Val(Vista.GetRowCellValue(e.RowHandle, cCosto)) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cCosto, "Debe de registrar un costo mayor que cero para poder continuar, por favor verifique")
        ElseIf Vista.GetRowCellValue(e.RowHandle, cMO) = vbNullString Or IsDBNull(Vista.GetRowCellValue(e.RowHandle, cMO)) Then
            e.Valid = False
            Vista.SetColumnError(cMO, "Debe especificar la Mano de Obra que se aplicará")
            'ElseIf (Vista.GetRowCellValue(e.RowHandle, cProveedorMO) = vbNullString Or IsDBNull(Vista.GetRowCellValue(e.RowHandle, cProveedorMO))) and Vista.GetRowCellValue(e.RowHandle, Then
            '    e.Valid = False
            '    Vista.SetColumnError(cProveedorMO, "Debe especificar el proveedor de la mano de obra")
        End If
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("Anulada") = True Or gvRegistros.GetFocusedRowCellValue("Cerrada") = True Then
            acMensajes.Show(Me, "Nuevo Mensaje", "Esta Orden de Trabajo no puede ser modificado porque puede estar Cerrada o Anulada")
            Exit Sub
        End If
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        deFecha.Focus()
        tID.Text = gvRegistros.GetFocusedRowCellValue("IdHojaTrabajo")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        tElaborada.Text = gvRegistros.GetFocusedRowCellValue("Elaborada Por")
        tDiagnostico.Text = gvRegistros.GetFocusedRowCellValue("Diagnostico")
        glueEquipo.EditValue = gvRegistros.GetFocusedRowCellValue("Id")
        tReferencia.Text = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Referencia")), "", gvRegistros.GetFocusedRowCellValue("Referencia"))
        deFecha.Enabled = False
        CargarDetalle(tID.Text)
    End Sub

    Private Sub sbEliminarDAC_Click(sender As Object, e As EventArgs) Handles sbEliminarDAC.Click
        If rgDetalles.SelectedIndex = 0 Then
            If gvDetalleIR.GetFocusedRowCellValue("Cerrada") = False Then
                Try
                    If MsgBox("¿Esta seguro que desea eliminar el detalle de Insumos o Repuestos?", vbYesNo, "Confirmación") = vbYes Then
                        objnFG.EjecutarComando(String.Format("Delete From ciHojadeTrabajoIR Where IdHojaTrabajo = '{0}' And Linea = '{1}' And Cerrada = 0 and id_empresa = {2}", tID.Text, gvDetalleIR.GetFocusedRowCellValue("Linea"), IdEmpresa))
                        CargarDetalle(tID.Text)
                    End If
                Catch ex As Exception
                    acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
                End Try
            Else
                acMensajes.Show(Me, "Nuevo Mensaje", "No es posible eliminar este detalle pues ya la Orden de Trabajo ha sido Cerrada")
            End If
        Else
            If gvDetalleMO.GetFocusedRowCellValue("Cerrada") = False Then
                Try
                    If MsgBox("¿Esta seguro que desea eliminar el detalle de Mano de Obra aplicado a la Orden de Trabajo?", vbYesNo, "Confirmación") = vbYes Then
                        objnFG.EjecutarComando(String.Format("Delete From ciHojadeTrabajoMO Where IdHojaTrabajo = '{0}' And Linea = '{1}' And Cerrada = 0 and id_empresa = {2}", tID.Text, gvDetalleMO.GetFocusedRowCellValue("Linea"), IdEmpresa))
                        CargarDetalle(tID.Text)
                    End If
                Catch ex As Exception
                    acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
                End Try
            Else
                acMensajes.Show(Me, "Nuevo Mensaje", "No es posible eliminar este detalle pues ya la Orden de Trabajo ha sido Cerrada")
            End If
        End If
    End Sub
End Class