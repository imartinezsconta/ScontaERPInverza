Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Public Class xfCambiarProductoPoliza
    Dim objnFG As New nFuncionesGenerales
    Public Producto As String
    Public NombreProducto As String
    Public IdProveedor As Integer
    Public Proveedor As String
    Public Poliza As String
    Public Linea As Integer

    Private Sub CargarCatalogo()
        Dim ds As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            ds = objnFG.Consultas(String.Format("Select     cce.IdEquipoProducto,
                                                            cce.[Codigo Alterno],
                                                            cce.Descripcion,
                                                            cce.[Unidad Medida],
                                                            cce.[Precio Venta],
                                                            cce.[Precio Dolarizado]
                                                FROM ciCatalogoEP AS cce
                                                WHERE cce.id_empresa = {0} AND
                                                /*cce.IdEquipoProducto <> '{1}' AND*/
                                                cce.Transaccional = 1 AND 
                                                cce.Servicio = 0 AND 
                                                cce.Combo = 0 AND 
                                                cce.[Combo Dinamico] = 0 AND 
                                                cce.Activa = 1 AND
                                                cce.IdEquipoProducto NOT IN (
                                                    Select cmlp.IdProducto
                                                    From ciMLiquidacionPoliza As cmlp
                                                    Where cmlp.id_empresa = {0} AND
                                                    cmlp.NumeroPoliza = '{2}'
                                                );", IdEmpresa,
                                                     Producto,
                                                     Poliza), "Catalogo")
            If ds.Tables(0).Rows.Count > 0 Then
                gcRegistros.DataSource = ds.Tables(0)
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
            Else
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Producto = String.Empty
        Proveedor = String.Empty
        Poliza = String.Empty
        Linea = 0
        IdProveedor = 0
        NombreProducto = String.Empty
    End Sub

    Private Sub xfCambiarProductoPoliza_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        ModuloAccesado = 1
        'Limpiar()
        teNP.EditValue = Poliza
        teLinea.EditValue = Linea
        teProveedor.EditValue = String.Format("{0} - {1}", IdProveedor, Proveedor)
        teProducto.EditValue = Producto
        teNombreProducto.EditValue = NombreProducto
        CargarCatalogo()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
        Select Case tag
            Case "Guardar"
                Dim ds As New DataSet

                Try
                    If gvRegistros.GetFocusedRowCellValue("IdEquipoProducto") = vbNullString Or gvRegistros.GetFocusedRowCellValue("IdEquipoProducto") = "" Then
                        MsgBox("Debe seleccionar el Producto por el cual se va a sustituir el producto original para continuar, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        objnFG.EjecutarComando(String.Format("
                        Update ciMLiquidacionPoliza
                        Set
                            IdProducto = '{1}'
                        Where id_empresa = {0} And
                        IdDMPoliza = {2} And
                        NumeroPoliza = '{3}' And
                        IdProducto = '{4}' And
                        IdProveedor = {5};", IdEmpresa,
                            gvRegistros.GetFocusedRowCellValue("IdEquipoProducto"),
                            Linea,
                            Poliza,
                            Producto,
                            IdProveedor))
                        MsgBox("Operación Realizada con Exito, ahora regresará a la pantalla anterior", vbOKOnly, "Felicidades")
                        Limpiar()
                        Close()
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            Case "Regresar"
                Limpiar()
                Close()
        End Select
    End Sub
End Class