Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports System.IO
Imports DevExpress.XtraEditors

Public Class xfConsultaDetallePagosMxCheques
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub CargarEncargado()

        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("SELECT      fe.IdEncargado,
                                                                                     fe.Encargado,
                                                                                     fe.Fecha_Inicio,
                                                                                     fe.FondoAsignado,
                                                                                     fe.CtaContableActivo,
                                                                                     cc.Descripcion AS  [Nombre Cuenta Activo],
                                                                                     fe.CtaContablePasivo,
                                                                                     cc2.Descripcion AS  [Nombre Cuenta Pasivo],
                                                                                     fe.CtaContableCxC,
                                                                                     cc2.Descripcion As  [Nombre Cuenta x Cobrar]
                                                                   FROM          faEncargado AS fe
                                                                   INNER JOIN cCatalogoContable AS cc 
                                                                                     ON   fe.id_empresa = cc.id_empresa 
                                                                                     AND fe.CtaContableActivo = cc.Cuenta
                                                                   INNER JOIN cCatalogoContable AS cc2 
                                                                                     ON   fe.id_empresa = cc2.id_empresa 
                                                                                     AND fe.CtaContablePasivo = cc2.Cuenta
                                                                   INNER JOIN cCatalogoContable AS cc3 
                                                                                     ON   fe.id_empresa = cc3.id_empresa 
                                                                                     AND fe.CtaContableCxC = cc3.Cuenta
                                                                   WHERE       fe.id_empresa = {0}", IdEmpresa), "Encargado")



        gluevEncargado.Columns.Clear()
        glueEncargado.Properties.DataSource = ds.Tables(0)
        glueEncargado.Properties.ValueMember = "IdEncargado"
        glueEncargado.Properties.DisplayMember = "Encargado"
        gluevEncargado.OptionsView.ColumnAutoWidth = False
        gluevEncargado.BestFitColumns()
        glueEncargado.Properties.BestFitMode = BestFitMode.BestFitResizePopup

    End Sub


    Private Sub ActualizarAP()
        Dim Fi As String
        Dim dsm As New DataSet
        Dim Ff As String

        'Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"),
        '                                                   Format(Month(deFi.EditValue), "00"),
        '                                                   Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        'Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"),
        '                                                   Format(Month(deFf.EditValue), "00"),
        '                                                   Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Fi = String.Format("{0}/{1}/{2}", Format(Month(deFi.EditValue), "00"),
                                                           Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"),
                                                           Format(Year(deFi.EditValue), "0000"))
        Ff = String.Format("{0}/{1}/{2}", Format(Month(deFi.EditValue), "00"),
                                                            Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"),
                                                           Format(Year(deFi.EditValue), "0000"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format(" SET          DateFormat MDY;
                                                                                SELECT     Q1.IdBanco,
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
                                                                                                Q1.Contabilizado,
                                                                                                Q1.AsientoContable,
                                                                                                Q1.Conciliado,
                                                                                                Q1.FechaConciliacion,
                                                                                                Q1.Anulado,
                                                                                                Q1.FechaAnulacion,
                                                                                                Q1.uc,
                                                                                                Q1.um,
                                                                                                Q1.fc,
                                                                                                Q1.fm
                                                                               FROM         bcDocumentos AS Q1 
                                                                               INNER JOIN bcBancosDetalles AS Q2 
                                                                                                 ON Q1.id_empresa = Q2.id_empresa 
                                                                                                 AND Q1.IdBanco = Q2.IdBanco 
                                                                                                 AND Q1.IdCuenta = Q2.IdCuenta 
                                                                                                 AND Q1.NoCuenta = Q2.NoCuenta
                                                                               WHERE       Q1.Fecha >= '{0}' 
                                                                                                 AND Q1.Fecha <= '{1}' 
                                                                                                 AND Q1.id_empresa = {2} 
                                                                                                 AND Q1.IdTipoDocumento = 16 
                                                                                                 AND Q1.Transaccion = 0                                                                                           
                                                                               ORDER BY   Q1.Fecha", Fi, Ff, IdEmpresa), "Transacciones")
            If dsm.Tables("Transacciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format(" SELECT
                                                                                                 IdBanco,
                                                                                                 IdCuenta,
                                                                                                 IdDocumento,
                                                                                                 Linea,
                                                                                                 CuentaContable,
                                                                                                 NombreCuenta,
                                                                                                 IdCentroCosto,
                                                                                                 Documento,
                                                                                                 RUC,
                                                                                                 [Razon Social],
                                                                                                 Encargado,           
                                                                                                 Factura,
                                                                                                 [Sub Total],
                                                                                                 [Fecha Emision],
                                                                                                 DebeC$,
                                                                                                 DebeU$,
                                                                                                 HaberC$,
                                                                                                 HaberU$
                                                                                   FROM      bcDocumentosDetalle 
                                                                                   WHERE    id_empresa = {0} ", IdEmpresa), "TransaccionesDetalle")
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

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub xfConsultaDetallePagosMxCheques_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        deFf.Text = Date.Now
        deFi.Text = Date.Now
        CargarEncargado()
        CargarAP()
        ActualizarAP()
        glueEncargado.Enabled = True

        With Me.glueEncargado.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs)
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub WindowsUIButtonPanel1_ButtonClick(sender As Object, e As ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Close()
                Case "Visualizar"
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                    ActualizarAP()
                    ModuloAccesado = 11
                Case "Borrar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Contabilizado") Or gvRegistros.GetFocusedRowCellValue("Anulado") Then
                        MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        If MsgBox("¿Esta seguro que desea Borrar el Documento?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                            objnFG.EjecutarComando(String.Format("DELETE FROM bcDocumentosDetalle 
                                                                            WHERE id_empresa = {0} /*AND IdBanco = {1} AND
                                                                                       IdCuenta = {2}*/ AND IdDocumento = '{3}';
                                                                            DELETE FROM bcDocumentos 
                                                                            WHERE id_empresa = {0} AND /*IdBanco = {1} AND
                                                                                       IdCuenta = {2} AND*/ IdDocumento = '{3}';
                                                                            DELETE FROM faComprasPagos 
                                                                            WHERE id_empresa = {0} 
                                                                                        AND IdDocumentoBanco = '{3}';",
                                                                                        IdEmpresa,
                                                                                        gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                                                                        gvRegistros.GetFocusedRowCellValue("IdCuenta"), gvRegistros.GetFocusedRowCellValue("IdDocumento")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            ActualizarAP()
                        Else
                            Exit Sub
                        End If
                    End If
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                    Dim Informe As New xrDetallePagosMultiplesxCheque() With {.DataSource = Nothing}
                    Dim Fi As String = String.Format("{2}/{1}/{0}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                    Dim Ff As String = String.Format("{2}/{1}/{0}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fImprimirDetallePagoMultiplesxCheque ({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, glueEncargado.Text), "DetalleCxP")

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", Format(deFi.EditValue, "dd/MM/yyyy"), Format(deFf.EditValue, "dd/MM/yyyy"))

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Informe.xrlEmpresa.Text = RazonSocial
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.ShowDialog()
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
            End Select

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub chkEncargado_CheckedChanged(sender As Object, e As EventArgs) Handles chkEncargado.CheckedChanged

        If chkEncargado.Checked = False Then
            glueEncargado.Enabled = False
            glueEncargado.EditValue = -1
        ElseIf chkEncargado.Checked = True Then
            glueEncargado.Enabled = True
        End If

    End Sub
End Class