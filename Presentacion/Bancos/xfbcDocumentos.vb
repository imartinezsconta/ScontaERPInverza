Imports System.IO
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports System.Drawing.Printing
Imports DevExpress.XtraPrinting.Drawing

Partial Public Class xfbcDocumentos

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
            objnFG.ConsultaEspecial(dsm, String.Format("Select  IdDocumento,
                                                                Contabilizado,
                                                                AsientoContable,
                                                                Fecha,
                                                                NoCuenta,
                                                                NoDocumento,
                                                                Beneficiario,
                                                                Concepto,
                                                                MontoC$,
                                                                MontoU$,
                                                                MontoLetras, 
                                                                TC AS TipodeCambio,
                                                                Conciliado,
                                                                FechaConciliacion,
                                                                Transaccion As Ingresos,
                                                                Anulado,
                                                                Moneda, 
                                                                IdTipoDocumento,
                                                                Banco,
                                                                IdBanco,
                                                                IdCuenta,
                                                                uc as UsuarioCreador,
                                                                um as UsuarioModificador, 
                                                                fc as FechaCreacion,
                                                                fm as FechaModificacion 
                                                        From bcDocumentos
                                                        Where Fecha >= '{0}' And Fecha <= '{1}' And id_empresa = {2}", Fi, Ff, IdEmpresa), "Maestro")
            If dsm.Tables("Maestro").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, (String.Format("Select IdDocumento,
                                                                    CuentaContable,
                                                                    NombreCuenta,
                                                                    Coalesce(IdCentroCosto,0) As IdCentroCosto,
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
                gvRegistros.Columns("Concepto").Width = 600
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As DevExpress.XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 3
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                Case "Borrar"
                    Try
                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If gvRegistros.GetFocusedRowCellValue("Conciliado") Then
                            MsgBox("No se puede Borrar el registro porque esta conciliado, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If gvRegistros.GetFocusedRowCellValue("Contabilizado") Or gvRegistros.GetFocusedRowCellValue("Anulado") Then
                            MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            If gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") <> 1 And gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") <> 7 And gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") <> 8 Then
                                MsgBox("El Tipo de Documento no corresponde a un Cheque, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                            If MsgBox("¿Esta seguro que desea Borrar el Documento?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                                objnFG.EjecutarComando(String.Format("  Delete From bcDocumentosDetalle Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2} And IdDocumento = '{3}';
                                                        Delete From bcDocumentos Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2} And IdDocumento = '{3}';
                                                        Delete From faComprasPagos Where id_empresa = {0} And IdDocumentoBanco = '{3}';",
                                                                     IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                                                    gvRegistros.GetFocusedRowCellValue("IdCuenta"),
                                                                    gvRegistros.GetFocusedRowCellValue("IdDocumento")))
                                MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                                ActualizarAP()
                            Else
                                Exit Sub
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Try
                        ds = objnFG.Consultas(String.Format("Select Q1.IdArchivo 
                                                            From bcCheques As Q1
                                                            Where Q1.id_empresa = {0} And Q1.IdBanco = {1} And
                                                            Q1.IdCuenta = {2} And Q1.NoCuenta = '{3}'",
                                                    IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                                    gvRegistros.GetFocusedRowCellValue("IdCuenta"),
                                                    gvRegistros.GetFocusedRowCellValue("NoCuenta")), "Plantilla")
                        Dim dl As New DataSet
                        Dim Informe As New xrPlantillaCheque
                        Dim InformeDos As New xrPlantillaChequeDos
                        Dim InformePlantilla As New xrCheque

                        Dim InformeV As New PlantillaFacturaVoucher

                        dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                        Dim fCF As New xfConfiguraCheques

                        Dim Margenes As New Margins(0, 0, 0, 0)

                        If ds.Tables(0).Rows.Count > 0 Then
                            Informe = fCF.ConfigurarCheque(Informe, IdEmpresa, ds.Tables(0).Rows(0).Item(0), gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                                 gvRegistros.GetFocusedRowCellValue("IdCuenta"),
                                                 gvRegistros.GetFocusedRowCellValue("NoCuenta"))
                            InformeDos = fCF.ConfigurarCheque(InformeDos, IdEmpresa, ds.Tables(0).Rows(0).Item(0), gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                                 gvRegistros.GetFocusedRowCellValue("IdCuenta"),
                                                 gvRegistros.GetFocusedRowCellValue("NoCuenta"))

                            Informe.DataSource = Nothing
                            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirCheque({0},'2021/01/01','2021/01/31','{1}')",
                                                                        IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Cheque")
                            InformeDos.DataSource = Nothing
                            InformeDos.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirCheque({0},'2021/01/01','2021/01/31','{1}')",
                                                                        IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Cheque")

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
                            InformeDos.xpLogo.Image = Nothing

                            'If gvRegistros.GetFocusedRowCellValue("Anulado") = True Then
                            '    Informe.XrPictureBox1.Visible = True
                            '    InformeDos.XrPictureBox1.Visible = True
                            'Else
                            '    Informe.XrPictureBox1.Visible = False
                            '    InformeDos.XrPictureBox1.Visible = False
                            'End If

                            If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                                Informe.lblMonto.TextFormatString = "{0:###,###,###,##0.00}"
                                Informe.lblDebe.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblHaber.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblTotalDebe.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblTotalHaber.TextFormatString = "{0:C$###,###,###,##0.00}"

                                InformeDos.lblMonto.TextFormatString = "{0:###,###,###,##0.00}"
                                InformeDos.lblDebe.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeDos.lblHaber.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeDos.lblTotalDebe.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeDos.lblTotalHaber.TextFormatString = "{0:C$###,###,###,##0.00}"
                            Else
                                Informe.lblMonto.TextFormatString = "{0:###,###,###,##0.00}"
                                Informe.lblDebe.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblHaber.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblTotalDebe.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblTotalHaber.TextFormatString = "{0:U$###,###,###,##0.00}"

                                InformeDos.lblMonto.TextFormatString = "{0:###,###,###,##0.00}"
                                InformeDos.lblDebe.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeDos.lblHaber.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeDos.lblTotalDebe.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeDos.lblTotalHaber.TextFormatString = "{0:U$###,###,###,##0.00}"
                            End If

                            If Informe.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Reporte.PrintControl1.PrintingSystem = InformePlantilla.PrintingSystem 'Informe.PrintingSystem
                                Informe.Margins = Margenes
                                InformeDos.Margins = Margenes
                                InformePlantilla.xrSRPlantillaUno.ReportSource = Informe
                                InformePlantilla.xrSRPlantillaDos.ReportSource = InformeDos
                                InformePlantilla.Margins = Margenes
                                InformePlantilla.CreateDocument()
                                If gvRegistros.GetFocusedRowCellValue("Anulado") Then
                                    For i = 0 To InformePlantilla.Pages.Count - 1
                                        InformePlantilla.Pages(i).AssignWatermark(CrearMarcadeAgua(InformePlantilla, "DOCUMENTO ANULADO"))
                                    Next i
                                End If
                                'Informe.Margins = Margenes
                                'Informe.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                Reporte.ShowDialog()
                            Else
                                MsgBox("No hay Plantilla para Imprimir Cheques, por favor verifique", vbOKOnly, "Información")
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Reactivar"
                    If PermisoAdministrador = False Then
                        MsgBox("Usted no tiene permisos para Reactivar este documento, por favor contacte al usuario que si lo tiene para que le apoye", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If gvRegistros.GetFocusedRowCellValue("Anulado") = True Then
                        If gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") = 1 Or
                            gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") = 7 Or
                            gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") = 8 Then
                            If MsgBox("¿Esta Seguro de Reactivar este Documento?", vbYesNo, "Por favor elija la Acción") = vbYes Then
                                objnBancos.spReactivarChequeAnulado(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdDocumento"))
                                ActualizarAP()
                            End If
                        Else
                            MsgBox("Los Documentos que se pueden Reactivar únicamente corresponden a Cheques")
                            Exit Sub
                        End If
                    Else
                        MsgBox("No se puede Reactivar un Cheque que no esta Anulado")
                        Exit Sub
                    End If
                Case "Descontabilizar"
                    Try
                        If PermisoAdministrador = False Then
                            MsgBox("Usted no tiene permisos para Descontabilizar este documento, por favor contacte al usuario que si lo tiene para que le apoye", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows
                        If RegistrosSeleccionados.Length > 0 Then
                            Dim FilaSeleccionada As DataRow
                            Dim IdAsiento As String = ""
                            For Each Fila As Integer In RegistrosSeleccionados
                                FilaSeleccionada = gvRegistros.GetDataRow(Fila)
                                If FilaSeleccionada.Item("Anulado") Then
                                    MsgBox("No se puede descontabilizar un cheque Anulado, por favor verifique", vbOKOnly, "Advertencia")
                                    Exit Sub
                                End If
                                If MesCerrado(Year(FilaSeleccionada.Item("Fecha")), Month(FilaSeleccionada.Item("Fecha"))) Then
                                    MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                                    Exit Sub
                                End If
                                If FilaSeleccionada.Item("Conciliado") Then
                                    MsgBox("No se puede descontabilizar un cheque Conciliado, por favor verifique", vbOKOnly, "Advertencia")
                                    Exit Sub
                                End If

                                If FilaSeleccionada.Item("AsientoContable") <> vbNullString And FilaSeleccionada.Item("Contabilizado") = True Then
                                    objnFG.EjecutarComando(String.Format("Execute spBorrarAsiento {0},'{1}'", IdEmpresa,
                                                                         FilaSeleccionada.Item("AsientoContable")))
                                    IdAsiento = vbNullString
                                End If
                            Next
                            ActualizarAP()
                        Else
                            MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Contabilizar"
                    Try
                        Dim dt As New DataSet

                        If PermisoAdministrador = False Then
                            MsgBox("Usted no tiene permisos para Contabilizar este documento, por favor contacte al usuario que si lo tiene para que le apoye", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If gvRegistros.GetFocusedRowCellValue("Contabilizado") Then
                            MsgBox("No se puede Contabilizar el Cheque porque se encuentra Contabilizado, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows

                        Dim FilaSeleccionada As DataRow
                        Dim IdAsiento As String = ""
                        For Each Fila As Integer In RegistrosSeleccionados
                            FilaSeleccionada = gvRegistros.GetDataRow(Fila)
                            objnFG.EjecutarComando(String.Format("  
                                DECLARE @IdAsiento VARCHAR(50)
                                EXECUTE spbcContabilizarCK {0},'{1}','{2}','{3}','{4}';",
                                IdEmpresa,
                                FilaSeleccionada.Item("IdDocumento"),
                                FilaSeleccionada.Item("Fecha"),
                                FilaSeleccionada.Item("Concepto"),
                                Usuario))
                            IdAsiento = vbNullString
                        Next
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                        ActualizarAP()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfbcDocumentos_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub gvRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gvRegistros.DoubleClick
        Try
            Dim formulario As New xfCheques
            'Dim formChequeProv As New xfChequeProveedoresComprasMultiple 'xfChequeProveedoresCompras
            Dim formAntiCheque As New xfChequeAnticipoProveedores
            Dim formChequeProvMultiples As New xfChequeProveedoresComprasMultiple

            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If gvRegistros.GetFocusedRowCellValue("Conciliado") = True Then
                MsgBox("La Transacción se encuentra conciliada, debe modificar dicha conciliación para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If gvRegistros.GetFocusedRowCellValue("Contabilizado") = True Then
                MsgBox("Este Documento no puede modificarse por que ya fue Contabilizado", vbOKOnly, "Advertencia")
            ElseIf gvRegistros.GetFocusedRowCellValue("Anulado") = True Then
                MsgBox("Este Documento no puede modificarse por que ya fue Anulado", vbOKOnly, "Advertencia")
            ElseIf gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") = 1 Then
                ModCheque = True
                Dim ds As New DataSet

                'Banco = gvRegistros.GetFocusedRowCellValue("Banco")
                objnFG.ConsultaEspecial(ds, String.Format("Select IdCuenta, ME, [Nombre de Cuenta], NoCuenta, CuentaContable From bcBancosDetalles " &
                                                          "Where [NoCuenta] = '{0}' And id_empresa = {1}", gvRegistros.GetFocusedRowCellValue("NoCuenta"), IdEmpresa), "Consulta")
                IDBanco = gvRegistros.GetFocusedRowCellValue("IdBanco")
                CuentaC = IDBanco 'ds.Tables(0).Rows(0).Item(0).ToString
                CuentaB = gvRegistros.GetFocusedRowCellValue("NoCuenta") 'ds.Tables(0).Rows(0).Item("NoCuenta").ToString
                NombreCuenta = ds.Tables(0).Rows(0).Item("CuentaContable")
                xfCheques.tEnletras.Text = gvRegistros.GetFocusedRowCellValue("MontoLetras")
                formulario.tid.Text = gvRegistros.GetFocusedRowCellValue("IdDocumento")
                formulario.tNumeroC.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")
                formulario.tBeneficiario.Text = gvRegistros.GetFocusedRowCellValue("Beneficiario")
                formulario.deFecha.Properties.ReadOnly = False
                formulario.deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                formulario.meConcepto.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
                If ds.Tables(0).Rows(0).Item("ME") = True Then
                    Moneda = "DOLARES"
                    formulario.lbmoneda.Text = "U$"
                    formulario.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoU$")
                Else
                    Moneda = "CORDOBAS"
                    formulario.lbmoneda.Text = "C$"
                    formulario.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoC$")
                End If

                formulario.sbGuardar.Enabled = True
                formulario.sbGuardarTodo.Enabled = True
                formulario.deFecha.Enabled = False

                ds = objnFG.Consultas(String.Format("Select Linea From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{1}'",
                                                    IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdDocumento")), "DetalleCheque")
                If ds.Tables(0).Rows.Count > 0 Then
                    formulario.sbDetalle.Enabled = False
                Else
                    formulario.sbDetalle.Enabled = True
                End If

                formulario.ShowDialog()
            ElseIf gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") = 7 Then
                Dim ds As New DataSet
                Dim dp As New DataSet

                dp = objnFG.Consultas(String.Format("Select IdProveedor From bcDocumentos Where id_empresa = {0} And IdDocumento = '{1}'", IdEmpresa,
                                                    gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Proveedor")

                objnFG.ConsultaEspecial(ds, String.Format("Select   Q1.IdCuenta, 
                                                                Q1.ME, 
                                                                Q1.[Nombre de Cuenta], 
                                                                Q1.NoCuenta, 
                                                                Q1.CuentaContable, 
                                                                Q2.[Nombre Banco] 
                                                       From bcBancosDetalles As Q1
                                                       Inner Join bcBancos As Q2 On Q1.id_empresa = Q2.id_empresa And Q2.IdBanco = Q1.IdBanco
                                                       Where Q1.[NoCuenta] = '{0}' And Q1.id_empresa = {1}", gvRegistros.GetFocusedRowCellValue("NoCuenta"), IdEmpresa), "Consulta")
                IDBanco = gvRegistros.GetFocusedRowCellValue("IdBanco")
                Banco = ds.Tables(0).Rows(0).Item("Nombre Banco")
                IdCuenta = gvRegistros.GetFocusedRowCellValue("IdCuenta")
                CuentaC = ds.Tables(0).Rows(0).Item(0).ToString
                CuentaB = ds.Tables(0).Rows(0).Item("NoCuenta").ToString
                NombreCuenta = ds.Tables(0).Rows(0).Item("CuentaContable")
                IdProveedor = dp.Tables(0).Rows(0).Item(0)

                formChequeProvMultiples.teCiudadCheque.EditValue = My.Settings.CiudadCheque
                formChequeProvMultiples.tipoDoc = "Edicion"
                formChequeProvMultiples.tEnletras.Text = gvRegistros.GetFocusedRowCellValue("MontoLetras")
                formChequeProvMultiples.tid.Text = gvRegistros.GetFocusedRowCellValue("IdDocumento")
                formChequeProvMultiples.tNumeroC.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")
                formChequeProvMultiples.tBeneficiario.Text = gvRegistros.GetFocusedRowCellValue("Beneficiario")
                formChequeProvMultiples.deFecha.Properties.ReadOnly = True
                formChequeProvMultiples.deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                formChequeProvMultiples.meConcepto.Text = gvRegistros.GetFocusedRowCellValue("Concepto")

                If ds.Tables(0).Rows(0).Item("ME") = True Then
                    Moneda = "DOLARES"
                    formChequeProvMultiples.lbMoneda.Text = "U$"
                    formChequeProvMultiples.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoU$")
                Else
                    Moneda = "CORDOBAS"
                    formChequeProvMultiples.lbMoneda.Text = "C$"
                    formChequeProvMultiples.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoC$")
                End If

                'formChequeProvMultiples.sbGuardar.Enabled = True
                'formChequeProvMultiples.sbCancelar.Enabled = True
                'formChequeProvMultiples.deFecha.Enabled = False
                'formChequeProvMultiples.SbImprimir.Enabled = True
                formChequeProvMultiples.CargarDetalle(gvRegistros.GetFocusedRowCellValue("IdDocumento"))

                formChequeProvMultiples.ShowDialog()
            ElseIf gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") = 8 Then
                Dim ds As New DataSet
                Dim dp As New DataSet

                dp = objnFG.Consultas(String.Format("Select IdProveedor From bcDocumentos Where id_empresa = {0} And IdDocumento = '{1}'", IdEmpresa,
                                                    gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Proveedor")

                Banco = gvRegistros.GetFocusedRowCellValue("Banco")
                objnFG.ConsultaEspecial(ds, String.Format("Select IdCuenta, ME, [Nombre de Cuenta], NoCuenta, CuentaContable From bcBancosDetalles " &
                                                          "Where NoCuenta = '{0}' And id_empresa = {1}", gvRegistros.GetFocusedRowCellValue("NoCuenta"), IdEmpresa), "Consulta")
                IDBanco = gvRegistros.GetFocusedRowCellValue("IdBanco")
                CuentaC = ds.Tables(0).Rows(0).Item(0).ToString
                CuentaB = ds.Tables(0).Rows(0).Item("NoCuenta").ToString
                NombreCuenta = ds.Tables(0).Rows(0).Item("CuentaContable")

                formAntiCheque.CargarAuxiliares()
                formAntiCheque.teCiudadCheque.EditValue = My.Settings.CiudadCheque
                formAntiCheque.tipoDoc = "Edicion"
                formAntiCheque.tEnletras.Text = gvRegistros.GetFocusedRowCellValue("MontoLetras")
                formAntiCheque.tid.Text = gvRegistros.GetFocusedRowCellValue("IdDocumento")
                formAntiCheque.tNumeroC.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")
                formAntiCheque.tBeneficiario.Text = gvRegistros.GetFocusedRowCellValue("Beneficiario")
                formAntiCheque.deFecha.Properties.ReadOnly = True
                formAntiCheque.deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                formAntiCheque.meConcepto.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
                formAntiCheque.glueBanco.EditValue = NombreCuenta
                formAntiCheque.glueProveedor.EditValue = dp.Tables(0).Rows(0).Item(0)

                If ds.Tables(0).Rows(0).Item("ME") = True Then
                    Moneda = "DOLARES"
                    formAntiCheque.lbmoneda.Text = "U$"
                    formAntiCheque.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoU$")
                Else
                    Moneda = "CORDOBAS"
                    formAntiCheque.lbmoneda.Text = "C$"
                    formAntiCheque.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoC$")
                End If

                formAntiCheque.sbGuardar.Enabled = True
                formAntiCheque.deFecha.Enabled = False
                formAntiCheque.SbImprimir.Enabled = True
                formAntiCheque.CargarDetalle(gvRegistros.GetFocusedRowCellValue("IdDocumento"))

                formAntiCheque.ShowDialog()
            Else
                MsgBox("El Tipo de Documento que se puede editar es el Cheque, los demás tipos tienen su propia pantalla", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            CargarAP()
            ActualizarAP()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfbcDocumentos_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        CargarAP()
        ActualizarAP()
    End Sub
End Class
