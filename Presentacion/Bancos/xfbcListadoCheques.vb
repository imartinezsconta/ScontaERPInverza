Imports System.IO
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls

Partial Public Class xfbcListadoCheques

    Dim objnFG As New nFuncionesGenerales
    Dim objnBancos As New nDocumentosBancos
    Dim Fi As String
    Dim Ff As String

    Private Sub CargarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Try
            Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdDocumento,
                                                                Q1.Contabilizado,
                                                                Q1.AsientoContable,
                                                                Q1.IdBanco,
                                                                Q1.IdCuenta,
                                                                Q1.Banco,
                                                                Q1.NoCuenta,
                                                                Q1.NoDocumento,
                                                                Q1.IdTipoDocumento,
                                                                Q1.Beneficiario,
                                                                Q1.Fecha,
                                                                Q1.Concepto,
                                                                Case When Q1.Moneda = 'Cordobas'
                                                                    Then IIF(Q1.Anulado = 1,0,Q1.MontoC$)
                                                                    Else 0
                                                                End As MontoC$,
                                                                Case When Q1.Moneda = 'Cordobas'
                                                                    Then 0
                                                                    Else IIF(Q1.Anulado = 1,0,Q1.MontoU$)
                                                                End As MontoU$,
                                                                IIF(Q1.Anulado = 1,IIF(Q1.Moneda = 'Cordobas','***** 0 Córdobas con 0/100 *****','***** 0 Dólares con 0/100 *****'),Q1.MontoLetras) As MontoLetras, 
                                                                Q1.TC as TipodeCambio,
                                                                Q1.Conciliado,
                                                                Q1.FechaConciliacion,
                                                                Q1.Transaccion As Ingresos,
                                                                Q1.Anulado,
                                                                Q1.Moneda, 
                                                                Q1.uc as UsuarioCreador,
                                                                Q1.um as UsuarioModificador, 
                                                                Q1.fc as FechaCreacion,
                                                                Q1.fm as FechaModificacion 
                                                        From bcDocumentos As Q1
                                                        Inner Join bcTipoDocumento As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdTipoDocumento = Q2.IdTipoDocumento
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2}
                                                        And Q2.Ingreso = 0 And Q1.IdTipoDocumento IN (1,7,8,11,13) Order By Q1.NoDocumento; ", Fi, Ff, IdEmpresa), "Maestro")
            If dsm.Tables("Maestro").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, (String.Format("Select IdDocumento,
                                                                    CuentaContable,
                                                                    NombreCuenta,
                                                                    DebeC$,
                                                                    HaberC$,
                                                                    DebeU$,
                                                                    HaberU$,
                                                                    Um as UsuarioModificador, 
                                                                    fm as FechaModificacion
                                                             From bcDocumentosDetalle 
                                                            Where id_empresa = {0}", IdEmpresa)), "Detalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Maestro").Columns("IdDocumento"), dsm.Tables("Detalle").Columns("IdDocumento"), False)
                gcRegistros.DataSource = dsm.Tables("Maestro")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("MontoC$").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "MontoC$", "Total: {0:n4}")
                gvRegistros.Columns.Item("MontoU$").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "MontoU$", "Total: {0:n4}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 3
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Try
                        Dim dl As New DataSet
                        Dim Informe As New xrbcListadoCheques

                        dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                        'ds = objnFG.Consultas(String.Format("Select  Q1.IdDocumento,
                        '                                        Q1.IdBanco,
                        '                                        Q1.IdCuenta,
                        '                                        Q1.Banco,
                        '                                        Q1.NoCuenta,
                        '                                        Q1.NoDocumento,
                        '                                        Q1.IdTipoDocumento,
                        '                                        Q1.Beneficiario,
                        '                                        Q1.Fecha,
                        '                                        Q1.Concepto,
                        '                                        Case When Q1.Moneda = 'Cordobas'
                        '                                            Then Q1.MontoC$
                        '                                            Else 0
                        '                                        End As MontoC$,
                        '                                        Case When Q1.Moneda = 'Cordobas'
                        '                                            Then 0
                        '                                            Else Q1.MontoU$
                        '                                        End As MontoU$,
                        '                                        Q1.MontoLetras, 
                        '                                        Q1.TC as TipodeCambio,
                        '                                        Q1.Contabilizado,
                        '                                        Q1.AsientoContable,
                        '                                        Q1.Conciliado,
                        '                                        Q1.FechaConciliacion,
                        '                                        Q1.Transaccion As Ingresos,
                        '                                        Q1.Anulado,
                        '                                        Q1.Moneda, 
                        '                                        Q1.uc as UsuarioCreador,
                        '                                        Q1.um as UsuarioModificador, 
                        '                                        Q1.fc as FechaCreacion,
                        '                                        Q1.fm as FechaModificacion 
                        '                                From bcDocumentos As Q1
                        '                                Inner Join bcTipoDocumento As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdTipoDocumento = Q2.IdTipoDocumento
                        '                                Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2}
                        '                                And Q2.Ingreso = 0 And Q1.IdTipoDocumento IN (1,7,8,11,13) Order By Q1.Fecha; ", Fi, Ff, IdEmpresa), "Maestro")
                        'If ds.Tables(0).Rows.Count > 0 Then

                        Informe.DataSource = Nothing
                        Informe.DataSource = gvRegistros.DataSource

                        If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                            Informe.xpLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                Informe.xpLogo.Sizing = PictureSizeMode.Stretch
                                Informe.xpLogo.Image = Image.FromStream(ms)
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        If Informe.RowCount > 0 Then
                            Dim Reporte As New xfReportes

                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            'Informe.Margins = Margenes
                            Informe.FilterString = gvRegistros.ActiveFilterString
                            'MsgBox(gvRegistros.SortInfo)
                            Informe.xlRS.Text = RazonSocial
                            Informe.xlPeriodo.Text = String.Format("Período del: " & Fi.ToString & " Al: " & Ff.ToString)
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            Reporte.ShowDialog()
                        Else
                            MsgBox("No hay Datos para Imprimir, por favor verifique", vbOKOnly, "Información")
                        End If
                        'End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfbcListadoCheques_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        ActualizarAP()
    End Sub

    Private Function LlenarDatos() As DataSet
        Dim ds As New DataSet
        objnFG.ConsultaEspecial(ds, String.Format("Select   Q1.IdDocumento,
                                                            Q1.Contabilizado,
                                                            Q1.AsientoContable,
                                                            Q1.IdBanco,
                                                            Q1.IdCuenta,
                                                            Q1.Banco,
                                                            Q1.NoCuenta,
                                                            Q1.NoDocumento,
                                                            Q1.IdTipoDocumento,
                                                            Q1.Beneficiario,
                                                            Q1.Fecha,
                                                            Q1.Concepto,
                                                            Case When Q1.Moneda = 'Cordobas'
                                                                Then IIF(Q1.Anulado = 1,0,Q1.MontoC$)
                                                                Else 0
                                                            End As MontoC$,
                                                            Case When Q1.Moneda = 'Cordobas'
                                                                Then 0
                                                                Else IIF(Q1.Anulado = 1,0,Q1.MontoU$)
                                                            End As MontoU$,
                                                            IIF(Q1.Anulado = 1,IIF(Q1.Moneda = 'Cordobas','***** 0 Córdobas con 0/100 *****','***** 0 Dólares con 0/100 *****'),Q1.MontoLetras) As MontoLetras, 
                                                            Q1.TC as TipodeCambio,
                                                            Q1.Conciliado,
                                                            Q1.FechaConciliacion,
                                                            Q1.Transaccion As Ingresos,
                                                            Q1.Anulado,
                                                            Q1.Moneda, 
                                                            Q1.uc as UsuarioCreador,
                                                            Q1.um as UsuarioModificador, 
                                                            Q1.fc as FechaCreacion,
                                                            Q1.fm as FechaModificacion 
                                                    From bcDocumentos As Q1
                                                    Inner Join bcTipoDocumento As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdTipoDocumento = Q2.IdTipoDocumento
                                                    Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2}
                                                    And Q2.Ingreso = 0 And Q1.IdTipoDocumento IN (1000)", Fi, Ff, IdEmpresa), "Maestro")
        Dim rowHandle As Integer
        Dim gridRow As DataRow
        For i As Integer = 0 To gvRegistros.RowCount - 1
            rowHandle = gvRegistros.GetVisibleRowHandle(i)
            If (Not gvRegistros.IsGroupRow(rowHandle)) Then
                gridRow = gvRegistros.GetDataRow(rowHandle)
                ds.Tables(0).Rows.Add(gridRow.ItemArray)
            End If
        Next i
        Return ds
    End Function
End Class
