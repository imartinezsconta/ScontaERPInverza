Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xffaCatalogoSoporteClientes
    Dim objnFG As New nFuncionesGenerales
    Dim objnCSC As New nfaCatalogoSoporteClientes
    Dim objeCSC As New efaCatalogoSoporteClientes

    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select Q1.IdSoporteCliente, 
                                                    Q1.[Nombre Soporte], 
                                                    Q1.Activo,
                                                    Q1.uc,
                                                    Q1.fc,
                                                    Q1.um,
                                                    Q1.fm
                                            From faCatalogoSoporteClientes As Q1
                                            Where Q1.id_empresa = {0}", IdEmpresa), "TF")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.OptionsView.ColumnAutoWidth = False
            gvDatos.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tDescripcion.Text = String.Empty
        ceActivo.Checked = False
    End Sub

    Private Sub xffaTipoFactura_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeCSC.IdEmpresa = IdEmpresa
        objeCSC.IdSoporteCliente = IIf(tID.Text = String.Empty, 0, tID.Text)
        objeCSC.NombreSoporte = tDescripcion.Text
        objeCSC.Activo = ceActivo.Checked
        objeCSC.Uc = Usuario
        objeCSC.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El nombre del Tipo de Soporte no puede ser vacío", vbOKOnly, "Advertencia")
            tDescripcion.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdSoporteCliente")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Nombre Soporte")
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        tID.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    ceActivo.Select()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnCSC.spfaCatalogoSoporteClientes(objeCSC)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueArchivo_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
