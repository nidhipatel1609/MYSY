Public Class Frm_Sms_send
    Inherits System.Web.UI.Page
    Dim cms_sec As New CMS_Security
    Dim objdl As New Registration_DB
    Dim SqlStr, SqlStr1 As String
    Dim id_no As Integer = 0
    Dim ds, ds1 As New DataSet


    Private Sub Frm_Sms_send_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        'Session("UserName") = "Ashish"
        'Session("DesignationID") = 2061
        'Session("Designation") = "OS"
        'Session("OfficeID") = 21441
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
            'ElseIf Session("Designation") <> "Help Desk Controller" Then
            '    Response.Redirect("Frm_Admin.aspx")
        End If

    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
    Protected Sub btn_send_Click(sender As Object, e As EventArgs) Handles btn_send.Click
        If txt_mob.Text = "" Then
            objdl.VBShowMess("Plz Enter mobile No.")
            Exit Sub
        End If
        If txt_Msg.Text = "" Then
            objdl.VBShowMess("Plz Enter Text Message You Want to Send.")
            Exit Sub
        End If
        Dim mstr, send_str As String
        mstr = txt_mob.Text
        Dim cut_str As String = 990 '22
        For i = 1 To mstr.Length
            send_str = Left(mstr, IIf(Len(mstr) < cut_str, Len(mstr), cut_str))
            mstr = Replace(mstr, send_str, "")
            send_str = IIf(Len(send_str) < cut_str, send_str, Left(send_str, cut_str - 1))
            cms_sec.sendersms(send_str, txt_Msg.Text)
            If mstr.Length = 0 Then
                Exit For
            End If
        Next i

    End Sub

    Protected Sub rbl_sms_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_sms.SelectedIndexChanged
        txt_mob.Text = ""
        txt_Msg.Text = ""
        If rbl_sms.SelectedValue = "M" Then
            action.Visible = True
            bind_action(ddl_action)
            txt_mob.TextMode = TextBoxMode.MultiLine
            txt_mob.Enabled = False
        Else
            action.Visible = False
            ddl_action.ClearSelection()
            txt_mob.TextMode = TextBoxMode.SingleLine
            txt_mob.Enabled = True
        End If
    End Sub

    Protected Sub ddl_action_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_action.SelectedIndexChanged
        txt_mob.Text = ""
        txt_Msg.Text = ""
        id_no = ddl_action.SelectedValue.ToString()
        ds = objdl.Fetch_SMS_Query(id_no)

        
        If ds.Tables(0).Rows.Count > 0 Then
            txt_Msg.Text = ds.Tables(0).Rows(0)("Text_sms").ToString

            '--- Added - 16/OCT/2015  - MYSY Daily Status ----'
            'If id_no = 3 Then
            SqlStr = ds.Tables(0).Rows(0)("Sql_query").ToString
            SqlStr1 = ds.Tables(0).Rows(0)("Text_sms").ToString

            ds = objdl.Send_query(SqlStr)
            '  ds1 = objdl.Send_query1(SqlStr1)

            If ds.Tables(0).Rows.Count > 0 Then
                txt_mob.Text = ds.Tables(0).Rows(0)("Mobileno").ToString

            End If

            txt_Msg.Text = SqlStr1


            '--- Added - 16/OCT/2015  - MYSY Daily Status ----'




            'End If

            '---------------------------------------
            '16/OCT/2015 - 1.12 pm
            'SqlStr = ds.Tables(0).Rows(0)("Sql_query").ToString
            'ds = objdl.Send_query(SqlStr)


            '-----------------------------------------


            'ds1 = objdl.Fetch_mobile()
            'SqlStr = ds1.Tables(0).Rows(0)("Text_sms").ToString



            'If ds1.Tables(0).Rows.Count > 0 Then
            '    txt_Msg.Text = ds1.Tables(0).Rows(0)("Text_sms").ToString
            'End If

        End If


    End Sub
    Public Sub bind_action(ByVal ddl As DropDownList)

        SqlStr = "Y_Bind_Action_sp"
        objdl.DDLFill(SqlStr, "Menu_text", "id", ddl)
        ddl.Items.Insert(0, New ListItem("--Select Action--", 0))
    End Sub

End Class