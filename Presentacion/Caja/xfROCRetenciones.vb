Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfROCRetenciones
    Dim objnFG As New nFuncionesGenerales
    Dim objnROCRet As New ncaROCRetenciones
    Dim objeROCRet As New ecaROCRetenciones


    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select * from caROCRetenciones " &
                                  "Where id_empresa = {0} And IdROC = {1} And ROC = '{2}'", IdEmpresa, Val(tID.EditValue), teROC.EditValue), "ROCRetenciones")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        Try
            gcControles.Enabled = Not Opc
            sbCrear.Enabled = Opc
            sbGuardar.Enabled = Not Opc
            sbSalir.Enabled = Opc
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            'tID.Text = String.Empty
            glueRet.EditValue = -1
            'teROC.Text = String.Empty
            teMontoRetencion.EditValue = "0.00"
            teReferencia.EditValue = String.Empty
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfROCRetenciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)
            teIdE.Text = IdEmpresa
            teRS.Text = RazonSocial
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarObjeto()
        Try
            objeROCRet.IdEmpresa = IdEmpresa
            objeROCRet.IdROC = IIf(tID.Text = String.Empty, 0, tID.Text)
            objeROCRet.ROC = teROC.EditValue
            objeROCRet.IdRetencion = glueRet.EditValue
            objeROCRet.Moneda = IIf(ceME.Checked, "USD$", "C$")
            objeROCRet.Referencia = teReferencia.EditValue
            If Not ceME.Checked Then
                objeROCRet.MontoC = Val(teMontoRetencion.EditValue)
                objeROCRet.MontoD = 0
            Else
                objeROCRet.MontoC = 0
                objeROCRet.MontoD = Val(teMontoRetencion.EditValue)
            End If
            objeROCRet.Uc = Usuario
            objeROCRet.Um = Usuario
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teROC.EditValue = vbNullString Then
            Validar = False
            MsgBox("Debe ingresar el Id del ROC", vbOKOnly, "Advertencia")
            teROC.Focus()
        ElseIf glueRet.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar la Retención asociada al ROC para continuar", vbOKOnly, "Advertencia")
            glueRet.Focus()
        ElseIf Val(teMontoRetencion.EditValue) <= 0 Then
            Validar = False
            MsgBox("El valor de la Retención no puede ser menor o igual a 0, por favor, verifique", vbOKOnly, "Advertencia")
            teMontoRetencion.Focus()
        ElseIf teReferencia.EditValue = String.Empty Or teReferencia.EditValue = "" Then
            Validar = False
            MsgBox("El Documento de Referencia de la Retención no puede ser vacío, por favor verifique y digite el valor correcto para continuar")
            teReferencia.Focus()
        End If
    End Function

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Try
            Limpiar()
            Habilitar(False)
            ceME.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        Try
            If Validar() Then
                CargarObjeto()
                objnROCRet.spcaROCRetenciones(objeROCRet)
                CargarDatos()
                CargarAuxiliares()
                Limpiar()
                Habilitar(True)
                sbCrear.Focus()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Try
            Limpiar()
            Habilitar(False)
            tID.Text = gvDatos.GetFocusedRowCellValue("IdROC")
            teROC.Text = gvDatos.GetFocusedRowCellValue("ROC")
            ceME.Checked = IIf(gvDatos.GetFocusedRowCellValue("Moneda") = "C$", False, True)
            glueRet.EditValue = gvDatos.GetFocusedRowCellValue("IdRetencion")
            teReferencia.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Referencia")), "", gvDatos.GetFocusedRowCellValue("Referencia"))
            If gvDatos.GetFocusedRowCellValue("Moneda") = "USD$" Then
                teMontoRetencion.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Monto USD$")), 0, gvDatos.GetFocusedRowCellValue("Monto USD$"))
            Else
                teMontoRetencion.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Monto C$")), 0, gvDatos.GetFocusedRowCellValue("Monto C$"))
            End If
            ceME.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select IdRetencion,
                                                        CodigoDGI,
                                                        Descripcion,
                                                        Porcentaje,
                                                        [Monto Minimo] 
                                                From faRetenciones 
                                                Where id_empresa = {0} And 
                                                Efectuadas = 1;", IdEmpresa), "Ret")
            gluevRet.Columns.Clear()
            gluevRet.OptionsView.ColumnAutoWidth = False
            glueRet.Properties.DataSource = ds.Tables(0)
            glueRet.Properties.ValueMember = "IdRetencion"
            glueRet.Properties.DisplayMember = "Descripcion"
            gluevRet.OptionsView.ColumnAutoWidth = False
            gluevRet.BestFitColumns()
            glueRet.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbProveedor_Click(sender As Object, e As EventArgs) Handles sbProveedor.Click
        Try
            CargarAuxiliares()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCancelar_Click_1(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Try
            Limpiar()
            Habilitar(True)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueRet_Popup(sender As Object, e As EventArgs) Handles glueRet.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class