Imports DevExpress.XtraGrid.Views.Grid
Imports Entidades
Imports Negocio

Public Class xfAnularChequexFecha
    Dim objnFG As New nFuncionesGenerales
    Dim objeACM As New e_cAsientoMaestro
    Dim objnAC As New nAsientos
    Dim objeDocumentos As New eDocumentos
    Dim objeDocumentosD As New eDocumentosD
    Dim ObjnDocumentos As New nDocumentosBancos

    Private Sub CargarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim Fi As String
        Dim dsm As New DataSet
        Dim Ff As String

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            deFA.EditValue = deFF.EditValue
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("
                Set DateFormat DMY;
                Select  Q1.IdBanco,
                        Q1.Contabilizado,
                        Q1.AsientoContable,
                        Q1.IdDocumento,
                        Q1.IdCuenta,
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
                        Q1.uc,
                        Q1.um,
                        Q1.fc,
                        Q1.fm
                From bcDocumentos As Q1
                Inner Join bcTipoDocumento As Q3 On
                    Q3.id_empresa = Q1.id_empresa And
                    Q3.IdTipoDocumento = Q1.IdTipoDocumento
                Inner Join bcBancosDetalles As Q2 On 
                    Q1.id_empresa = Q2.id_empresa And
                    Q1.IdBanco = Q2.IdBanco And 
                    Q1.IdCuenta = Q2.IdCuenta And 
                    Q1.NoCuenta = Q2.NoCuenta
                Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And 
                Q1.id_empresa = {2} And Transaccion = 0 And 
                /*Q1.IdTipoDocumento IN (1,7,8,11,13)*/
                Q3.Cheque = 1 And Q1.Anulado = 0 And
                Q1.Conciliado = 0
                Order By Q1.Fecha", Fi, Ff, IdEmpresa), "Transacciones")
            If dsm.Tables("Transacciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  IdBanco,
                                                                    IdCuenta,
                                                                    IdDocumento,
                                                                    Linea,
                                                                    CuentaContable,
                                                                    NombreCuenta,
                                                                    Documento,
                                                                    DebeC$,
                                                                    HaberC$,
                                                                    DebeU$,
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

    Private Sub xfAnularChequexFecha_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub sbActualizar_Click(sender As Object, e As EventArgs) Handles sbActualizar.Click
        ActualizarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        Try
            If MesCerrado(Year(deFA.EditValue), Month(deFA.EditValue)) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If deFA.EditValue < gvRegistros.GetFocusedRowCellValue("Fecha") Then
                    MsgBox("La Fecha del Documento es mayor que la Fecha de Anulación y eso no es posible, por favor cambie la fecha", vbOKOnly, "Advertencia")
                    deFA.Focus()
                    Exit Sub
                ElseIf Val(tTC.EditValue) <= 0 Then
                    MsgBox("El Tipo de Cambio no puede ser menor o igual a cero, por favor indique una Fecha en la que pueda registrarse para continuar", vbOKOnly, "Advertencia")
                    deFA.Focus()
                    Exit Sub
                End If
                If MsgBox("¿Esta seguro que desea Anular el Documento con esta Fecha: " & deFA.EditValue.ToString, vbYesNo, "Por favor elija su Respuesta") = vbYes Then
                    Dim dsA As New DataSet
                    objnFG.ConsultaEspecial(dsA, String.Format("Select  id_empresa,
                                                                        IdAsiento,
                                                                        Fecha,
                                                                        Descripcion,
                                                                        TipoAsiento,
                                                                        TipoDocumento,
                                                                        TasaCambio,
                                                                        Revertido,
                                                                        AsientoReversion
                                                               From cAsientoMaestro 
                                                               where IdAsiento ='{0}' And 
                                                               id_empresa = {1};",
                                                               gvRegistros.GetFocusedRowCellValue("AsientoContable"), IdEmpresa), "Asiento")

                    objeACM.IdEmpresa = IdEmpresa
                    objeACM.IdAsiento = ""
                    objeACM.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFA.EditValue), "0000"), Format(Month(deFA.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFA.EditValue), "00"))
                    If gvRegistros.GetFocusedRowCellValue("AsientoContable") = String.Empty Or gvRegistros.GetFocusedRowCellValue("AsientoContable") = "" Then
                        objeACM.Descripcion = String.Format("Reversión Automática por Anulación de cheque, cheque No. '{0}', este documento no fue contabilizado. ",
                                                        gvRegistros.GetFocusedRowCellValue("NoDocumento"))
                        objeACM.TipoAsiento = 0
                        objeACM.TipoDocumento = 0
                        objeACM.TasaCambio = gvRegistros.GetFocusedRowCellValue("TC")
                        objeACM.Revertido = True
                        objeACM.AsientoReversion = ""
                    Else
                        objeACM.Descripcion = String.Format("Reversión Automática por Anulación de cheque, del Asiento No. '{0}' y del cheque No. '{1}' ",
                        gvRegistros.GetFocusedRowCellValue("AsientoContable"), gvRegistros.GetFocusedRowCellValue("NoDocumento"))
                        objeACM.TipoAsiento = dsA.Tables(0).Rows(0).Item("TipoAsiento")
                        objeACM.TipoDocumento = dsA.Tables(0).Rows(0).Item("TipoDocumento")
                        objeACM.TasaCambio = dsA.Tables(0).Rows(0).Item("TasaCambio")
                        objeACM.Revertido = True
                        objeACM.AsientoReversion = gvRegistros.GetFocusedRowCellValue("AsientoContable")
                    End If
                    objeACM.Uc = Usuario
                    objeACM.Um = Usuario
                    objnAC.spAnularCheques(objeACM, gvRegistros.GetFocusedRowCellValue("IdDocumento"), Val(tTC.EditValue))
                    MsgBox("Operación Realizada con Exito, El Asiento de Reversión es: " & objeACM.IdAsiento, vbOKOnly, "Felicidades")
                    CargarAP()
                    ActualizarAP()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub deFA_EditValueChanged(sender As Object, e As EventArgs) Handles deFA.EditValueChanged
        tTC.EditValue = BuscarTC()
    End Sub

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFA.EditValue = IIf(deFA.EditValue = Nothing, Now, deFA.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFA.EditValue), "0000"), Format(Month(deFA.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFA.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
End Class