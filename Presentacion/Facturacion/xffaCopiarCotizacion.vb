Imports DevExpress.XtraBars.Docking2010
Imports Negocio

Public Class xffaCopiarCotizacion
    Dim objnFG As New nFuncionesGenerales
    Dim objnfc As New nCotizacion

    Dim Fi As String
    Dim Ff As String

    Private Sub xffaAprobarCotizacion_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        ModuloAccesado = 6
    End Sub

    Private Sub SbSalir_Click(ByVal sender As Object, ByVal e As EventArgs)
        Close()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim IdCN As String

            Select Case tag
                Case "Copiar"
                    Dim ds As New DataSet

                    If teNuevaCotizacion.EditValue <> "" Or teNuevaCotizacion.EditValue <> vbNullString Then
                        MsgBox("No se puede copiar la cotización si ya se realizó una copia en esta misma pantalla", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                        If MesCerrado(Year(deFN.EditValue), Month(deFN.EditValue)) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If deFN.EditValue < deFC.EditValue Then
                        MsgBox("No puede copiar esta cotización porque la fecha indicada de la nueva cotización es menor a la fecha original", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    objnfc.spfaCopiarCotizacion(IdEmpresa, teIdC.EditValue, teNuevaCotizacion.EditValue, Format(deFN.EditValue, "yyyy/MM/dd"), Usuario, teDescripcion.EditValue)

                    MsgBox("Operación Realizada con éxito", vbOKOnly, "Advertencia")
                    Close()
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class