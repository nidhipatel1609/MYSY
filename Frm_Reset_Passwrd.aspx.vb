Imports System.Web.Security.FormsAuthentication
Public Class Frm_Reset_Passwrd


    Inherits System.Web.UI.Page
    Dim SqlStr As String
    Dim retVal As Int16
    Dim stid As String
    Dim objdl As New Registration_DB
    Dim objent As New Registration
    Dim cms_sec As New CMS_Security
    Dim obj As New CMSecutiry

    Dim Msg As String = ""

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then

            bind_board(ddl_board)
            bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            ddl_yr.SelectedValue = Year(Now())
        End If
    End Sub
    Public Sub bind_board(ByVal ddl As DropDownList)
        SqlStr = "Y_Bind_Board_sp"
        objdl.DDLFill(SqlStr, "Name", "id", ddl)

    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)
        SqlStr = "Y_Get_N_Controlyear"
        objdl.GetYear(SqlStr, "year1", "id", ddl)
        ddl.SelectedValue = Year(Now())
    End Sub

    Protected Sub btn_ResetPwd_Click(sender As Object, e As EventArgs) Handles btn_ResetPwd.Click
        stid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
        ViewState("stid") = stid
        Dim ds = objdl.Bind_Stu_register_Data(ViewState("stid"))
        If ds.Tables(0).Rows.Count > 0 Then
            lbl_name.Text = ds.Tables(0).Rows(0)("student").ToString()
            lbl_dob.Text = ds.Tables(0).Rows(0)("dob").ToString()
            pnl_confirm.Visible = True
        Else
            objdl.VBShowMess("Student is not found this " + txt_seatno.Text)
        End If
    End Sub

    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Dim sb As New System.Text.StringBuilder()
        sb.Append("popWin=alert('")
        sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
        sb.Append("');")
        Return sb.ToString()
    End Function

    Protected Sub btn_confirm_Click(sender As Object, e As EventArgs) Handles btn_confirm.Click

        ViewState("TestOTP") = cms_sec.GenerateOTP()
        Dim IPAddress As String = Request.UserHostAddress.ToString()
        Dim mob As Decimal = cms_sec.RetriveMobile(ViewState("stid"))
        retVal = objdl.setOTPGenerated(mob, ViewState("stid"), ViewState("TestOTP"), IPAddress)
        If retVal > 0 Then
            Dim pwd As String = HashPasswordForStoringInConfigFile(ViewState("TestOTP"), "sha1")

            obj.StudentId = ViewState("stid")
            obj.UserName = Session("UserName")
            obj.Designation = Session("Designation")
            obj.FullName = Session("FullName")
            obj.New_Pwd = pwd
            retVal = cms_sec.insert_Resetpwd(obj)
            If retVal > 0 Then
                Msg = "Your USER-ID and PASSWORD will be sent on your mobile; Once you receive, please login."
                ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(Msg), True)
                Dim msgString As New StringBuilder
                msgString.Append("On request, your password has been changed Sucessfully. Your user-id is " + Trim(txt_seatno.Text) + " and New Password is : " + ViewState("TestOTP") + ". " + vbCrLf + "Education Dept.")
                cms_sec.sendersms(mob, msgString.ToString())
            Else
                objdl.VBShowMess("Password is not Reset!!")
            End If
        Else
            objdl.VBShowMess("Plese try again!")
        End If

        


    End Sub

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        txt_seatno.Text = ""
        pnl_confirm.Visible = False
    End Sub
End Class