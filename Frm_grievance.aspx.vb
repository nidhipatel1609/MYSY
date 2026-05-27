Imports System.Data.SqlClient
Imports System.Data

Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO
Imports CMScholarship.SSO_WebService

Public Class Frm_grievance
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objent As New Registration
    Dim SqlStr As String
    Dim Msg As String = ""
    Dim retVal As Long
    Dim cms_sec As New CMS_Security
    Dim flag As Int16 = 1
    Dim stid As String
    Dim marty As String
    Dim tribal As String
    Dim ph As String
    Dim sc_st_cast, mstr As String
    Dim eligible, neet_eli As String
    Dim iretvalsms, adm_year As Integer
    Dim Percentile, Pr_Sci As Decimal
    Dim percentage As Decimal
    Dim gender, p As String
    Dim otp As String
    Dim cast As String
    Dim ds, ds2 As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        id_Q.InnerHtml = "tarantino"
        If Not IsPostBack Then
            Dim ds As New DataSet()
            ds = objdl.A_get_active_HC()
            ddl_helpcenter.DataSource = ds.Tables(0)
            ddl_helpcenter.DataTextField = "Full_name"
            ddl_helpcenter.DataValueField = "userid"
            ddl_helpcenter.DataBind()
            ddl_helpcenter.Items.Insert(0, New ListItem("--Select Help-Centre user--", 0))

        End If
       
     
       

    End Sub

    Protected Sub btn_reg_Click(sender As Object, e As EventArgs) Handles btn_reg.Click
        If Not Len(Trim(txt_mobl.Text)) = 10 Then
            objdl.VBShowMess("Please Enter Valid Mobile no of 10 digits")
            Exit Sub
        End If
        Dim ds As New DataSet()
        ds = objdl.A_get_rec_otp_for_mob(txt_mobl.Text)
        Session("txt_mobl") = txt_mobl.Text
        If ds.Tables(0).Rows(0)("otp").ToString().Trim = txt_verM.Text.Trim Then
            div_g.Visible = True
            tbl_reg.Visible = True
            tbl_reg2.Disabled = True
            lbl_mob.Text = Session("txt_mobl")
        Else
            Msg = "Your OTP does not match with inserted value.Please insert latest OTP."
            ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
            div_g.Visible = False
            tbl_reg.Visible = False
            tbl_reg2.Disabled = False
        End If

    End Sub

    Protected Sub btn_reg0_Click(sender As Object, e As EventArgs) Handles btn_reg0.Click
        If Len(Trim(ddl_helpcenter.SelectedValue)) = 0 Then
            objdl.VBShowMess("Please select Help-Center")
            Exit Sub
        End If

        retVal = objdl.set_greiv_feed(Session("txt_mobl"), txt_Seat.Text, txt_stuname.Text, txt_Gre.Text, ddl_helpcenter.SelectedValue)

        If retVal > 0 Then
            Msg = "Your grievance/suggestion/feedback has successfully registered"
            ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
        Else
            Msg = "There is some error, Please try again"
            ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
        End If
    End Sub

    Protected Sub btn_getotp_Click(sender As Object, e As EventArgs) Handles btn_getotp.Click
        Session("TestOTP") = cms_sec.GenerateOTP()
        Dim IPAddress As String = Request.UserHostAddress.ToString()
        retVal = objdl.setOTPGenerated_g(txt_mobl.Text, Session("StudentId"), Session("TestOTP"), IPAddress)

        If retVal > 0 Then
            If Session("TestOTP") Is Nothing Or Session("TestOTP") = "" Then
                Msg = "No OTP has been generated"
                objdl.VBShowMess(Msg)
                Exit Sub
            Else
                ' Dim IPAddress As String
                Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                IPAddress = Request.UserHostAddress.ToString()
                Msg = "You have Successfully registered.PASSWORD will be sent on your Mobile; Once you receive, please login."
                ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(Msg), True)
                Dim msgString As New StringBuilder
                msgString.Append("Your OTP is : " + Session("TestOTP") + ".Education Dept.")
                cms_sec.sendersms_id(txt_mobl.Text, msgString.ToString(), "1407161727688826716", IPAddress, path)

            End If

        Else
            Msg = "There is some error, Please try again"
            ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
        End If
    End Sub

    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Dim sb As New System.Text.StringBuilder()
        sb.Append("popWin=alert('")
        sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
        sb.Append("');")
        Return sb.ToString()
    End Function
End Class