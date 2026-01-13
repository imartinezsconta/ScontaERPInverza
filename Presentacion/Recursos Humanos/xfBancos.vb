Imports System.Windows.Forms
Imports DevExpress
Imports DevExpress.XtraBars.Controls
Imports DevExpress.XtraBars
Imports System.Data.SqlClient
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraReports
Imports DevExpress.Utils
Imports System.Reflection
Imports System.IO
Imports System.ComponentModel
Imports Entidades
Imports Negocio

Public Class xfBancos
    Dim objNegBancos As New N_Bancos
    Dim objNegFG As New N_FuncionesGenerales
    Dim objEntBancos As New E_Banco

    Private Sub sbSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.ListarDatos("spvBanco", IdEmpresa)
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("IdBanco").Width = 60
        gvDatos.Columns.Item("Nombre Banco").Width = 300
        gvDatos.Columns.Item("Cuenta a Debitar").Width = 100
        gvDatos.Columns.Item("uc").Width = 60
        gvDatos.Columns.Item("um").Width = 60
        gvDatos.Columns.Item("fc").Width = 60
        gvDatos.Columns.Item("fm").Width = 60
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        sbCrear.Enabled = opc
        sbGuardar.Enabled = Not opc
        sbCancelar.Enabled = Not opc
        sbImprimir.Enabled = opc
        sbSalir.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdBanco.Text = String.Empty
        teNombre.Text = String.Empty
        teCtaDebitar.Text = String.Empty
    End Sub

    Private Sub ControlesObjeto()
        objEntBancos.IdBanco = IIf(Val(teIdBanco.Text) = 0, 0, Val(teIdBanco.Text))
        objEntBancos.NombreBanco = teNombre.Text
        objEntBancos.CuentaaDebitar = teCtaDebitar.Text
        objEntBancos.uc = "Isaac"
        objEntBancos.um = "Isaac"
    End Sub

    Private Sub xfBancos_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
        Limpiar()
    End Sub

    Private Sub sbCrear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        teNombre.Focus()
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teNombre.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teNombre.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbGuardar.Click
        If Validar() Then
            ControlesObjeto()
            objNegBancos.abBanco(objEntBancos)
            CargarDatos()
            Limpiar()
            Habilitar(True)
        End If
    End Sub
End Class