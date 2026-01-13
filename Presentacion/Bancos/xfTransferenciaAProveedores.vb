Imports DevExpress
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors

Public Class xfTransferenciaAProveedores
    Public Transaccion As Boolean
    Dim objnFG As New nFuncionesGenerales
    Dim objeD As New eDocumentos
    Dim objeDD As New eDocumentosD
    Dim objnD As New nDocumentosBancos
    Dim Crear As Boolean = False

    Dim ColumnaModificad As String = String.Empty

    Dim nIdBanco As Integer
    Dim nIdCuenta As Integer
    Dim sNoCuenta As String
    Dim sBanco As String


    Private Sub CargarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbImprimir.Enabled = Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim Fi As String
        Dim dsm As New DataSet
        Dim Ff As String

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Set DateFormat DMY;
                                                        Select  Q1.IdBanco,
                                                                Q1.Contabilizado,
                                                                Q1.AsientoContable,
                                                                Q1.IdCuenta,
                                                                Q1.IdDocumento,
                                                                Q1.NoCuenta,
                                                                Q2.[Nombre de Cuenta],
                                                                Q1.Fecha,
                                                                Q1.IdTipoDocumento,
                                                                Q1.Banco,
                                                                Q1.NoDocumento,
                                                                Q1.IdFactura,
                                                                Q1.Beneficiario,
                                                                Q1.Concepto,
                                                                Q1.Moneda,
                                                                Q1.MontoC$,
                                                                Q1.MontoU$,
                                                                Q1.TC,
                                                                Q1.Conciliado,
                                                                Q1.FechaConciliacion,
                                                                Q1.Anulado,
                                                                Q1.FechaAnulacion
                                                        From bcDocumentos As Q1 
                                                        Inner Join bcBancosDetalles As Q2 On Q1.id_empresa = Q2.id_empresa And
                                                            Q1.IdBanco = Q2.IdBanco And Q1.IdCuenta = Q2.IdCuenta And Q1.NoCuenta = Q2.NoCuenta
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And 
                                                        Q1.id_empresa = {2} And Q1.IdTipoDocumento = 9 And Q1.Transaccion = 0 Order By Q1.Fecha", Fi, Ff, IdEmpresa), "Transacciones")
            If dsm.Tables("Transacciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  IdBanco,
                                                                    IdCuenta,
                                                                    IdDocumento,
                                                                    Linea,
                                                                    CuentaContable,
                                                                    NombreCuenta,
                                                                    Documento,
                                                                    DebeC$,
                                                                    DebeU$,
                                                                    HaberC$,
                                                                    HaberU$
                                                            From bcDocumentosDetalle 
                                                            Where id_empresa = {0}", IdEmpresa), "TransaccionesDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Transacciones").Columns("IdDocumento"), dsm.Tables("TransaccionesDetalle").Columns("IdDocumento"), False)
                gcRegistros.DataSource = dsm.Tables("Transacciones")
                gvRegistros.Columns("MontoC$").ColumnEdit = ritteMontoC
                gvRegistros.Columns("MontoU$").ColumnEdit = ritteMontoD
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfTransferenciaAProveedores_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
        CargarAuxiliares()

        With Me.glueCuentasBancos.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueTM.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueProveedor.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.riglueCC
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Cuenta,
                                                        Descripcion,
                                                        Transaccional 
                                                From cCatalogoContable 
                                                Where id_empresa = {0} 
                                                Order By Cuenta", IdEmpresa), "CatalogoContable")
            riglueCC.View.Columns.Clear()
            riglueCC.DataSource = ds.Tables(0)
            riglueCC.ValueMember = "Cuenta"
            riglueCC.DisplayMember = "Descripcion"
            riglueCC.View.OptionsView.ColumnAutoWidth = False
            riglueCC.View.BestFitColumns()
            riglueCC.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.IdBanco,
                                                        Q2.[Nombre Banco],
                                                        Q1.IdCuenta,
                                                        Q1.NoCuenta,
                                                        Q1.[Nombre de Cuenta],
                                                        Q1.CuentaContable,
                                                        Q3.Descripcion,
                                                        Q1.ME 
                                                From bcBancosDetalles As Q1 
                                                Inner Join bcBancos As Q2 ON 
                                                    Q1.id_empresa = Q2.id_empresa
                                                    And Q1.IdBanco = Q2.IdBanco 
                                                Inner Join cCatalogoContable As Q3 On 
                                                    Q1.CuentaContable = Q3.Cuenta And 
                                                    Q3.id_empresa = {0}
                                                Where Q1.Activa = 1 And 
                                                Q1.id_empresa = {0}", IdEmpresa), "CuentasBancos")
            gluevCuentasBancos.Columns.Clear()
            glueCuentasBancos.Properties.DataSource = ds.Tables(0)
            glueCuentasBancos.Properties.ValueMember = "NoCuenta"
            glueCuentasBancos.Properties.DisplayMember = "Nombre de Cuenta"
            gluevCuentasBancos.OptionsView.ColumnAutoWidth = False
            gluevCuentasBancos.BestFitColumns()
            glueCuentasBancos.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdTipoDocumento,
                                                        Descripcion,
                                                        Activo,
                                                        Ingreso 
                                                From bcTipoDocumento 
                                                Where id_empresa = {0} And  
                                                IdTipoDocumento = 9 And Ingreso = 0", IdEmpresa), "TipoDocumentos")
            gluevTM.Columns.Clear()
            glueTM.Properties.DataSource = ds.Tables(0)
            glueTM.Properties.ValueMember = "IdTipoDocumento"
            glueTM.Properties.DisplayMember = "Descripcion"
            gluevTM.OptionsView.ColumnAutoWidth = False
            gluevTM.BestFitColumns()
            glueTM.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q3.TipoProveedor, 
                                                        Q3.IdProveedor, 
                                                        Q1.RUC, 
                                                        Q1.[Razon Social], 
                                                        Q1.[Gran Contribuyente],
                                                        Q1.Contacto As [Cheque a Nombre de], 
                                                        Q4.[Cuenta Contable] As [Cuenta Pasivo],
                                                        Q2.Descripcion As [Nombre Cuenta] 
                                                From ciProveedoresClasificacion As Q3 
                                                Inner Join ciProveedores As Q1 On 
                                                    Q3.id_empresa = Q1.id_empresa And 
                                                    Q3.IdProveedor = Q1.IdProveedor
                                                Inner Join ciTipoProveedor AS Q4 On 
                                                    Q3.id_empresa = Q4.id_empresa And 
                                                    Q3.IdTipoProveedor = Q4.IdTipoProveedor 
                                                Inner Join cCatalogoContable As Q2 On 
                                                    Q4.id_empresa = Q2.id_empresa And 
                                                    Q4.[Cuenta Contable] = Q2.Cuenta
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Proveedores")
            gluevProveedor.Columns.Clear()
            glueProveedor.Properties.DataSource = ds.Tables(0)
            glueProveedor.Properties.ValueMember = "TipProveedor"
            glueProveedor.Properties.DisplayMember = "Razon Social"
            gluevProveedor.OptionsView.ColumnAutoWidth = False
            gluevProveedor.BestFitColumns()
            glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Try
            Habilitar(False)
            Limpiar()
            CargarAuxiliares()
            xtcPestañas.SelectedTabPageIndex = 1
            deFecha.EditValue = Now
            deFecha.Focus()
            tEmpresa.Text = IdEmpresa
            teRazonSocial.Text = RazonSocial
            tID.Text = ""
            Crear = True
            CargarDetalle(tID.Text)
            deFecha.Enabled = True
            ceME.Checked = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            glueCuentasBancos.EditValue = "-1"
            deFecha.EditValue = Now
            glueTM.EditValue = -1
            tNoDocumento.Text = String.Empty
            glueProveedor.EditValue = -1
            tDescripcion.Text = String.Empty
            tTC.Text = "0.00"
            tMC.Text = "0.00"
            tMontoD.Text = "0.00"

            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            glueCuentasBancos.EditValue = -1
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal Documento As String)
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("Select Linea,CuentaContable,NombreCuenta,Documento,DebeC$,HaberC$,DebeU$,HaberU$ " &
                                            "From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{1}' ", IdEmpresa, Documento), "DocumentosDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("CuentaContable").ColumnEdit = riglueCC

            ritDebeC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritDebeC.Mask.EditMask = "n2"
            ritDebeU.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritDebeU.Mask.EditMask = "n2"
            ritHaberC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritHaberC.Mask.EditMask = "n2"
            ritHaberU.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritHaberU.Mask.EditMask = "n2"

            gvDetalleEntrada.Columns("DebeC$").ColumnEdit = ritDebeC
            gvDetalleEntrada.Columns("DebeU$").ColumnEdit = ritDebeU
            gvDetalleEntrada.Columns("HaberC$").ColumnEdit = ritHaberC
            gvDetalleEntrada.Columns("HaberU$").ColumnEdit = ritHaberU

            gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
            gvDetalleEntrada.BestFitColumns()

            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("DebeC$").Summary.Add(Data.SummaryItemType.Sum, "DebeC$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("HaberC$").Summary.Add(Data.SummaryItemType.Sum, "HaberC$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("DebeU$").Summary.Add(Data.SummaryItemType.Sum, "DebeU$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("HaberU$").Summary.Add(Data.SummaryItemType.Sum, "HaberU$", "{0:n2}")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbFinalizar_Click(sender As Object, e As EventArgs) Handles sbFinalizar.Click
        Dim ds As New DataSet
        If tID.Text <> vbNullString Then
            ds = objnFG.Consultas(String.Format("Select Case When Sum(DebeC$) Is Null Then 0 Else Sum(DebeC$) End, " &
                                                "Case When Sum(HaberC$) Is Null Then 0 Else Sum(HaberC$) End From bcDocumentosDetalle " &
                                                "Where IdDocumento = '{0}' And id_empresa = {1}", tID.Text, IdEmpresa), "SumaDetalle")
            If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                If MsgBox("El Documento esta cuadrado, a continuación se va a contabilizar, ¿Esta seguro que desea continuar?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
                    objnFG.EjecutarComando(String.Format("Execute spbcContabilizarCK {0},'{1}','{2}','{3}','{4}'", IdEmpresa, tID.EditValue, Fecha, tDescripcion.Text, Usuario))
                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                    Habilitar(True)
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 0
                    CargarAP()
                    ActualizarAP()

                End If
            Else
                MsgBox("No se puede guardar la Transacción porque el detalle esta descuadrado. Por favor verificar.", MsgBoxStyle.Critical, "Mensaje")
                Exit Sub
            End If
        End If
    End Sub

    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        If e.Column.FieldName.ToString = "CuentaContable" Then
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select Descripcion From cCatalogoContable Where Cuenta = '{0}' And id_empresa = {1}", gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable"), IdEmpresa), "Consulta")
            gvDetalleEntrada.SetFocusedRowCellValue("NombreCuenta", ds.Tables(0).Rows(0).Item(0))
        End If

        If e.Column.FieldName.ToString = "DebeC$" Then
            ColumnaModificad = "DebeC$"
        End If
        If e.Column.FieldName.ToString = "HaberC$" Then
            ColumnaModificad = "HaberC$"
        End If
        If e.Column.FieldName.ToString = "DebeU$" Then
            ColumnaModificad = "DebeU$"
        End If
        If e.Column.FieldName.ToString = "HaberU$" Then
            ColumnaModificad = "HaberU$"
        End If
    End Sub

    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Documento"), "Transf Proveedor: " & tID.EditValue)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
        deFecha.Enabled = False
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            If gvDetalleEntrada.GetFocusedRowCellValue("Linea") <> 1 Then
                Try
                    If Validar() Then
                        objeD.IdEmpresa = IdEmpresa
                        objeD.IdBanco = nIdBanco
                        objeD.IdCuenta = nIdCuenta
                        objeD.NoCuenta = sNoCuenta
                        objeD.IdDocumento = IIf(tID.Text = vbNullString, "", tID.Text)
                        objeD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                        objeD.IdTipoMovimiento = glueTM.EditValue
                        objeD.Banco = sBanco
                        objeD.NoDocumento = tNoDocumento.Text
                        objeD.IdFactura = 0
                        objeD.Transaccion = False
                        objeD.Beneficiario = glueProveedor.GetSelectedDataRow("Beneficiario")
                        objeD.IdProveedor = glueProveedor.EditValue
                        objeD.Concepto = tDescripcion.Text
                        objeD.MontoC = Val(tMC.Text)
                        objeD.MontoU = Val(tMontoD.Text)
                        objeD.TC = Val(tTC.Text)
                        objeD.MontoLetras = ""
                        objeD.Contabilizado = 0
                        objeD.AsientoContable = ""
                        objeD.Conciliado = False
                        objeD.FechaConciliacion = ""
                        objeD.Anulado = False
                        objeD.Comentario = ""
                        objeD.Uc = Usuario
                        objeD.Um = Usuario

                        objeDD.Linea = gvDetalleEntrada.GetFocusedRowCellValue("Linea")
                        objeDD.Documento = gvDetalleEntrada.GetFocusedRowCellValue("Documento")
                        objeDD.CuentaC = gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable")
                        objeDD.NombreCuenta = gvDetalleEntrada.GetFocusedRowCellValue("NombreCuenta")

                        If gvDetalleEntrada.GetFocusedRowCellValue("Linea") > 0 Then
                            Select Case ColumnaModificad
                                Case "DebeC$"
                                    objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")
                                    objeDD.HaberC = 0
                                    objeDD.DebeU = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")) / Val(tTC.EditValue)
                                    objeDD.HaberU = 0
                                Case "HaberC$"
                                    objeDD.DebeC = 0
                                    objeDD.HaberC = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$"))
                                    objeDD.DebeU = 0
                                    objeDD.HaberU = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")) / Val(tTC.EditValue)
                                Case "DebeU$"
                                    objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeU$") * Val(tTC.EditValue)
                                    objeDD.HaberC = 0
                                    objeDD.DebeU = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$"))
                                    objeDD.HaberU = 0
                                Case "HaberU$"
                                    objeDD.DebeC = 0
                                    objeDD.HaberC = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")) * Val(tTC.EditValue)
                                    objeDD.DebeU = 0
                                    objeDD.HaberU = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$"))
                                Case Else
                                    objeDD.DebeC = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$"))
                                    objeDD.HaberC = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$"))
                                    objeDD.DebeU = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$"))
                                    objeDD.HaberU = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$"))
                            End Select
                        Else
                            objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")
                            objeDD.HaberC = gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")
                            objeDD.DebeU = gvDetalleEntrada.GetFocusedRowCellValue("DebeU$")
                            objeDD.HaberU = gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")
                        End If

                        'objeDD.Linea = gvDetalleEntrada.GetFocusedRowCellValue("Linea")
                        'objeDD.CuentaC = gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable")
                        'objeDD.NombreCuenta = gvDetalleEntrada.GetFocusedRowCellValue("NombreCuenta")
                        'objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")
                        'objeDD.DebeU = gvDetalleEntrada.GetFocusedRowCellValue("DebeU$")
                        'objeDD.HaberC = gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")
                        'objeDD.HaberU = gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")
                        'objeDD.Documento = gvDetalleEntrada.GetFocusedRowCellValue("Documento")

                        objeDD.Um = Usuario
                        objeD.Moneda = IIf(ceME.Checked = False, "Cordobas", "Dolares")
                        objnD.acDocumentos(objeD, objeDD)
                        tID.Text = objeD.IdDocumento
                        'objnFG.EjecutarComando(String.Format("Execute spCuadrarDetalleAsiento {0},'{1}',{2},{3}", IdEmpresa, tID.Text, 0, 3))
                        CargarDetalle(tID.Text)
                        CargarAuxiliares()
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                    CargarDetalle(tID.Text)
                End Try
            Else
                MsgBox("No se puede modificar el registro de la Cuenta de Banco")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Exit Sub
        End Try
    End Sub

    Private Function ComprobanteCuadrado(ByRef Mensaje As String) As Boolean
        Dim ds As New DataSet
        If tID.Text <> vbNullString Then
            ds = objnFG.Consultas(String.Format("Select Case When Sum(DebeC$) Is Null Then 0 Else Sum(DebeC$) End, Case When Sum(HaberC$) Is Null Then 0 Else Sum(HaberC$) End From bcDocumentosDetalle Where IdDocumento = '{0}' And id_empresa = {1}", tID.Text, IdEmpresa), "SumaDetalle")
            If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                Mensaje = String.Format("La codificación contable esta cuadrada, con un valor en el debe de: {0} y un valor en el haber de: {1}", ds.Tables(0).Rows(0).Item(0), ds.Tables(0).Rows(0).Item(1))
                Return True
            Else
                Mensaje = String.Format("La codificación contable esta descuadrada, con un valor en el debe de: {0} y un valor en el haber de: {1}, y una diferencia de: {2}", ds.Tables(0).Rows(0).Item(0), ds.Tables(0).Rows(0).Item(1), ds.Tables(0).Rows(0).Item(0) - ds.Tables(0).Rows(0).Item(1))
                Return False
            End If
        End If
    End Function

    Private Function EsTransaccional(Cuenta As String) As Boolean
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("Select Transaccional From cCatalogoContable Where Cuenta = '{0}' and id_empresa = {1}", Cuenta, IdEmpresa), "CT")
            EsTransaccional = ds.Tables(0).Rows(0).Item(0)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub gvDetalleEntrada_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleEntrada.ValidateRow
        Dim Vista As GridView = CType(sender, GridView)
        Dim cDebeC As GridColumn = Vista.Columns("DebeC$")
        Dim cHaberC As GridColumn = Vista.Columns("HaberC$")
        Dim cDebeU As GridColumn = Vista.Columns("DebeU$")
        Dim cHaberU As GridColumn = Vista.Columns("HaberU$")
        Dim cCuenta As GridColumn = Vista.Columns("CuentaContable")
        Dim Documento As GridColumn = Vista.Columns("Documento")
        Dim cLinea As GridColumn = Vista.Columns("Linea")

        Dim vDebeC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDebeC), Double)
        Dim vHaberC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cHaberC), Double)
        Dim vDebeU As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDebeU), Double)
        Dim vHaberU As Double = CType(Vista.GetRowCellValue(e.RowHandle, cHaberU), Double)

        Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.Text))

        If Tasa = 0 Then
            e.Valid = False
            Exit Sub
        End If

        If Vista.GetRowCellValue(e.RowHandle, cLinea) = 0 Then
            Select Case ColumnaModificad
                Case "DebeC$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")) / Val(tTC.EditValue)), 2))
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
                Case "HaberC$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")) / Val(tTC.EditValue)), 2))
                Case "DebeU$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$")) * Val(tTC.EditValue)), 2))
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
                Case "HaberU$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")) * Val(tTC.EditValue)), 2))
            End Select
        End If

        If Val(Vista.GetRowCellValue(e.RowHandle, cDebeC)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cDebeU)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cHaberC)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cHaberU)) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cDebeC, "El valor debe de ser mayor que cero en al menos el Debe o el Haber, no pueden ser ambos 0")
        ElseIf IsDBNull(Vista.GetRowCellValue(e.RowHandle, cCuenta)) Then
            e.Valid = False
            Vista.SetColumnError(cCuenta, "Debe seleccionar una cuenta contable transaccional")
        ElseIf EsTransaccional(Vista.GetRowCellValue(e.RowHandle, cCuenta)) = False Then
            e.Valid = False
            Vista.SetColumnError(cCuenta, "La Cuenta contable debe ser Transaccional para poder formar parte de este asiento")
        ElseIf (Vista.GetRowCellValue(e.RowHandle, Documento) = vbNullString) Then
            e.Valid = False
            Vista.SetColumnError(Documento, "El Nombre de Documento no  puede ser vacio")
        End If
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        Try
            If glueCuentasBancos.EditValue.ToString = "-1" Then
                MsgBox("Debe seleccionar la Cuenta de Banco para poder continuar", vbRetry, "Advertencia")
                Validar = False
                glueCuentasBancos.Focus()
            ElseIf tDescripcion.Text = "" Or tDescripcion.Text = vbNullString Then
                MsgBox("El Concepto del ingreso no debe ser vacío, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tDescripcion.Focus()
            ElseIf Val(tTC.Text) <= 0 Then
                MsgBox("Debe registrar el tipo de cambio para la fecha utilizada", vbRetry, "Advertencia")
                Validar = False
                tTC.Focus()
            ElseIf Val(tMC.Text) <= 0 And Val(tMontoD.Text) <= 0 Then
                MsgBox("El valor del monto en Córdobas y su equivalente en dólares debe ser mayor que 0, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tMC.Focus()
            ElseIf tNoDocumento.EditValue = "" Or tNoDocumento.EditValue = vbNullString Then
                MsgBox("Debe de Ingresar el # de Referencia de esta Transacción para Continuar", vbOKOnly, "Advertencia")
                Validar = False
                tNoDocumento.Focus()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If gvRegistros.GetFocusedRowCellValue("Anulado") = True Or gvRegistros.GetFocusedRowCellValue("Contabilizado") = True Or
            gvRegistros.GetFocusedRowCellValue("Conciliado") = True Then
            MsgBox("Este documento no puede ser modificado porque puede estar Contabilizado, Conciliado o Anulado", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        deFecha.Focus()
        Crear = False
        tEmpresa.Text = IdEmpresa
        teRazonSocial.Text = RazonSocial
        tID.Text = gvRegistros.GetFocusedRowCellValue("IdDocumento")
        glueCuentasBancos.EditValue = gvRegistros.GetFocusedRowCellValue("NoCuenta")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        glueTM.EditValue = gvRegistros.GetFocusedRowCellValue("IdTipoDocumento")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
        tTC.Text = gvRegistros.GetFocusedRowCellValue("TC")
        ceME.Checked = IIf(gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas", False, True)
        If ceME.Checked Then
            tMontoD.Enabled = False
            tMC.Enabled = False
        Else
            tMontoD.Enabled = False
            tMC.Enabled = False
        End If
        tMC.Text = gvRegistros.GetFocusedRowCellValue("Numero Referencia")
        tMC.Text = gvRegistros.GetFocusedRowCellValue("MontoC$")
        tMontoD.Text = gvRegistros.GetFocusedRowCellValue("MontoU$")
        tNoDocumento.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")
        CargarDetalle(tID.Text)
    End Sub

    Private Sub sbEliminarDAC_Click(sender As Object, e As EventArgs) Handles sbEliminarDAC.Click
        If gvDetalleEntrada.GetFocusedRowCellValue("Contabilizado") = False Or gvDetalleEntrada.GetFocusedRowCellValue("Anulado") = False _
            Or gvDetalleEntrada.GetFocusedRowCellValue("Conciliado") = False Then
            Try
                If MsgBox("¿Esta seguro que desea eliminar este detalle?", vbYesNo, "Por favor elija una opción") = vbYes Then
                    objnFG.EjecutarComando(String.Format("Delete From bcDocumentosDetalle Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2} And " &
                                                         "IdDocumento = '{3}' And Linea = {4}", IdEmpresa, glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                                                                glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                                                                tID.Text,
                                                                                                gvDetalleEntrada.GetFocusedRowCellValue("Linea")))
                    CargarDetalle(tID.Text)
                Else
                    Exit Sub
                End If
            Catch ex As Exception
                acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            End Try
        Else
            acMensajes.Show(Me, "Nuevo Mensaje", "No es posible eliminar este detalle pues el Documento ya fue Contabilizado, Anulado o Conciliado")
        End If
    End Sub

    Private Sub glueProveedor_Enter(sender As Object, e As EventArgs) Handles glueTM.Enter
        CargarAuxiliares()
    End Sub

    'Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
    '    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
    '    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
    '    Dim Informe As New xrEntradas() With {.DataSource = Nothing}

    '    If gvRegistros.GetFocusedRowCellValue("IdEntrada") = Nothing Then
    '        Informe.DataSource = objnEnt.ImprimirEntradas("")
    '    Else
    '        Informe.DataSource = objnEnt.ImprimirEntradas(gvRegistros.GetFocusedRowCellValue("IdEntrada"))
    '    End If

    '    If Informe.RowCount > 0 Then
    '        Dim Reporte As New xfReportes
    '        Informe.Margins = Margenes
    '        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
    '        Informe.CreateDocument()
    '        Reporte.WindowState = FormWindowState.Maximized
    '        DialogodeEspera.Close()
    '        Reporte.ShowDialog()
    '    Else
    '        DialogodeEspera.Close()
    '        acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
    '    End If
    'End Sub

    Private Sub sbTipoMov_Click(sender As Object, e As EventArgs) Handles sbTipoMov.Click
        CargarAuxiliares()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub sbCuentasBancos_Click(sender As Object, e As EventArgs) Handles sbCuentasBancos.Click
        CargarAuxiliares()
    End Sub

    Private Sub deFechaFactura_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
    End Sub

    Private Sub ceME_CheckedChanged(sender As Object, e As EventArgs) Handles ceME.CheckedChanged
        'If ceME.Checked Then
        '    tMC.Enabled = False
        '    tMontoD.Enabled = True
        'Else
        '    tMC.Enabled = True
        '    tMontoD.Enabled = False
        'End If
    End Sub

    Private Sub tTC_EditValueChanged(sender As Object, e As EventArgs) Handles tTC.EditValueChanged
        'tTC.EditValue = BuscarTC()
    End Sub

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
        If IsDBNull(ds.Tables(0).Rows.Count) Then
            Return 0
        ElseIf ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Sub sbAplicar_Click(sender As Object, e As EventArgs) Handles sbAplicar.Click
        If tTC.EditValue = 0 Then
            acMensajes.Show(Me, "Nuevo Mensaje", "Cargar Tasa de Cambio para este mes")
        Else
            Try
                If Validar() = True Then
                    objeD.IdEmpresa = IdEmpresa
                    objeD.IdDocumento = IIf(tID.Text = vbNullString, "", tID.Text)
                    objeD.IdBanco = glueCuentasBancos.GetSelectedDataRow("IdBanco")
                    objeD.IdCuenta = glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                    objeD.NoCuenta = glueCuentasBancos.GetSelectedDataRow("NoCuenta")
                    objeD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                    objeD.IdTipoMovimiento = glueTM.EditValue
                    objeD.Banco = glueCuentasBancos.GetSelectedDataRow("Nombre Banco")
                    objeD.NoDocumento = tNoDocumento.Text
                    objeD.IdFactura = 0
                    objeD.Transaccion = False
                    objeD.Beneficiario = glueProveedor.GetSelectedDataRow("Beneficiario")
                    objeD.IdProveedor = glueProveedor.EditValue
                    objeD.Concepto = tDescripcion.Text
                    objeD.MontoC = Val(tMC.EditValue)
                    objeD.MontoU = Val(tMontoD.EditValue)
                    objeD.TC = Val(tTC.EditValue)
                    objeD.MontoLetras = ""
                    objeD.Contabilizado = False
                    objeD.AsientoContable = ""
                    objeD.Conciliado = False
                    objeD.FechaConciliacion = ""
                    objeD.Anulado = False
                    objeD.Comentario = ""
                    objeD.Uc = Usuario
                    objeD.Um = Usuario

                    objeDD.Linea = 0
                    objeDD.CuentaC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
                    objeDD.NombreCuenta = glueCuentasBancos.GetSelectedDataRow("Descripcion")
                    objeDD.DebeC = 0
                    objeDD.DebeU = 0
                    objeDD.HaberC = Val(tMC.EditValue)
                    objeDD.HaberU = Val(tMontoD.EditValue)
                    objeDD.Documento = tID.Text
                    objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")

                    objnD.acDocumentos(objeD, objeDD)
                    tID.Text = objeD.IdDocumento
                    CargarDetalle(tID.Text)
                    CargarAuxiliares()
                    gcDetalle.Enabled = True
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
                CargarDetalle(tID.Text)
            End Try
        End If
    End Sub

    Private Sub sbRegresar_Click(sender As Object, e As EventArgs) Handles sbRegresar.Click
        Dim Msj As String = vbNullString
        If ComprobanteCuadrado(Msj) Then
            MsgBox(Msj, MsgBoxStyle.OkOnly, "Notificación")
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            CargarAP()
            ActualizarAP()
        Else
            If MsgBox(Msj & "¿Desea finalizar la transacción en otro momento?", vbYesNo, "Advertencia") = vbYes Then
                Habilitar(True)
                Limpiar()
                xtcPestañas.SelectedTabPageIndex = 0
                CargarAP()
                ActualizarAP()
            End If
        End If
    End Sub

    Private Sub tMC_EditValueChanged(sender As Object, e As EventArgs) Handles tMC.EditValueChanged
        If ceME.Checked = False Then
            tMontoD.Text = Val(tMC.EditValue) / Val(tTC.EditValue)
        End If
    End Sub

    Private Sub tMontoD_EditValueChanged(sender As Object, e As EventArgs) Handles tMontoD.EditValueChanged
        If ceME.Checked = True Then
            tMC.Text = Val(tMontoD.EditValue) * Val(tTC.EditValue)
        End If
    End Sub

    Private Sub glueCuentasBancos_EditValueChanged(sender As Object, e As EventArgs) Handles glueCuentasBancos.EditValueChanged
        Try
            If glueCuentasBancos.EditValue <> "-1" Then
                nIdBanco = glueCuentasBancos.GetSelectedDataRow("IdBanco")
                nIdCuenta = glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                sNoCuenta = glueCuentasBancos.GetSelectedDataRow("NoCuenta")
                sBanco = glueCuentasBancos.GetSelectedDataRow("Nombre Banco")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbBorrar_Click(sender As Object, e As EventArgs) Handles sbBorrar.Click
        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If gvRegistros.GetFocusedRowCellValue("Contabilizado") Or gvRegistros.GetFocusedRowCellValue("Anulado") Then
            MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
            Exit Sub
        Else
            If MsgBox("¿Esta seguro que desea Borrar el Documento?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                objnFG.EjecutarComando(String.Format("Delete From bcDocumentosDetalle Where id_empresa = {0} And IdBanco = {1} And " &
                                                 "IdCuenta = {2} And IdDocumento = '{3}'; " &
                                                 "Delete From bcDocumentos Where id_empresa = {0} And IdBanco = {1} And " &
                                                 "IdCuenta = {2} And IdDocumento = '{3}'; " &
                                                 "Delete From faComprasPagos Where id_empresa = {0} And IdDocumentoBanco = '{3}';", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                                gvRegistros.GetFocusedRowCellValue("IdCuenta"), gvRegistros.GetFocusedRowCellValue("IdDocumento")))
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                ActualizarAP()
            Else
                Exit Sub
            End If
        End If
    End Sub

    Private Sub sbProveedor_Click(sender As Object, e As EventArgs) Handles sbProveedor.Click
        CargarAuxiliares()
    End Sub

    Private Sub sbCargarFacturas_Click(sender As Object, e As EventArgs) Handles sbCargarFacturas.Click
        Dim SelCuenta As New xfSelectBancoComprasTransf
        Dim ds As New DataSet

        SelCuenta.ShowDialog(Me)
        tID.Text = TransfProveedoresCompra
        glueProveedor.EditValue = IdProveedor
        glueCuentasBancos.EditValue = CuentaB

        ds = objnFG.Consultas(String.Format("Select Fecha,MontoC$,MontoU$ From bcDocumentos Where id_empresa = {0} And IdDocumento = '{1}'", IdEmpresa, tID.EditValue), "TransfProveedores")
        If ds.Tables(0).Rows.Count > 0 Then
            deFecha.EditValue = String.Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd")
            tMontoD.EditValue = ds.Tables(0).Rows(0).Item(2)
            tMC.EditValue = ds.Tables(0).Rows(0).Item(1)
        Else
            MsgBox("No hay valores registrados para este Documento, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        deFecha.Properties.ReadOnly = True
        sbEliminarDAC.Enabled = True
        sbImprimir.Enabled = True
        SelCuenta.Dispose()
        tDescripcion.Text = FacturasPagadasProveedores
        glueTM.EditValue = 9
        glueTM.Enabled = False
        CargarDetalle(tID.EditValue)
    End Sub

    Private Sub glueCuentasBancos_Popup(sender As Object, e As EventArgs) Handles glueCuentasBancos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProveedor_Popup(sender As Object, e As EventArgs) Handles glueProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTM_Popup(sender As Object, e As EventArgs) Handles glueTM.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCC_Popup(sender As Object, e As EventArgs) Handles riglueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class