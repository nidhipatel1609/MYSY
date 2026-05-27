Imports System.Data.SqlClient
Imports System.Data.DataSet
Public Class Frm_Table_master
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds As New DataSet
    Dim obj As New table_master
    Dim Msg As String
    Dim retVal As Long

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        'Session("UserName") = "Aashish"
        'Session("UserID") = 20
        'Session("Designation") = "Senior Technical Director"

        'Session("Designation") = "Help desk"
        'Session("DesignationID") = 1582
        If IsPostBack = False Then
            bind()
        End If
    End Sub

    Protected Sub btn_search_Click(sender As Object, e As EventArgs) Handles btn_search.Click
        ds = objdl.Search_university(txt_code.Text)
        If ds.Tables(0).Rows.Count > 0 Then
            pnl_uni.Visible = True

            txt_uniname.Text = ds.Tables(0).Rows(0)("University_Name").ToString()

        Else
            'Msg = "This University Code is not found!!."
            'objdl.VBShowMess(Msg)
            ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>Confirm()('{0}');</script>", Msg))
            If hdn_txt.Value = "Yes" Then
                pnl_uni.Visible = True
                txt_uniname.Text = ""
            End If

        End If
        
    End Sub
    Public Sub bind()
        ds = objdl.Bind_University()
        grv_uni.DataSource = ds
        grv_uni.DataBind()
    End Sub

    Protected Sub grv_uni_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles grv_uni.PageIndexChanging
        grv_uni.PageIndex = e.NewPageIndex
        bind()
    End Sub

    Protected Sub grv_uni_RowDeleting(sender As Object, e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grv_uni.RowDeleting
        Dim unicode As Integer = Convert.ToInt32(grv_uni.DataKeys(e.RowIndex).Values("University_Code").ToString())

       
        retVal = objdl.Delete_University(unicode)
        If retVal >= 0 Then
            Msg = "Your University has been successfully Deleted."
            objdl.VBShowMess(Msg)
            bind()
        ElseIf retVal = -990 Then
            Msg = "First Delete this code from Programe Master table."
            objdl.VBShowMess(Msg)
        ElseIf retVal = -999 Then
            Msg = "First Delete this code from Institute Master table."
            objdl.VBShowMess(Msg)
        Else
            Msg = "Your University has NOT been successfully Deleted."
            objdl.VBShowMess(Msg)
        End If
    End Sub

    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        obj.University_Code = txt_code.Text
        obj.University_Name = txt_uniname.Text
        retVal = objdl.Update_University(obj)
        If retVal > 0 Then
            Msg = "Your University has been successfully inserted/Updated."
            objdl.VBShowMess(Msg)
            txt_code.Text = ""
            txt_uniname.Text = ""
            pnl_uni.Visible = False
            bind()
        Else
            Msg = "Your University has NOT been successfully inserted/Updated."
            objdl.VBShowMess(Msg)
        End If
    End Sub
End Class