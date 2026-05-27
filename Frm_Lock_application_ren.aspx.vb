Imports System.Data.SqlClient
Imports System.Data.DataSet
Imports System.Net.NetworkInformation
Imports System.IO
Public Class Frm_Lock_application_ren
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objupds As New UploadDocumentDB
    Dim retdiff As Integer
    Dim ds As New DataSet
    Dim ds1 As New DataSet
    Dim cmd1 As New SqlCommand
    Dim cmd2 As New SqlCommand
    'Dim con As New SqlConnection("Server=CHAVDA;uid=CMS;password=CMS;database=CMScholarship;pooling=true;language=british english")
    Dim message As String
    Dim sb As New System.Text.StringBuilder()
    Dim Msg As String
    Dim retval As Long
    Dim retval1, retVal2 As Long
    Dim cms_sec As New CMS_Security

    Private Sub Frm_Action_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If (Session("name") = Nothing Or Session("name") = "") And Session("applicationtype") = "Special" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If
        'If TryCast(Me.Master, renewalmaster).check_valid_id(Session("StudentId")) = "N" Then
        '    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session Expired.');window.location='~/frm_stu_notice.aspx';", True)

        'End If
    End Sub
    Private Function SurroundingSub(ByVal s As String) As String

        Dim searchString As String = "\Yuva\"
        Dim startIndex As Integer = s.IndexOf(searchString)
        'searchString = "</" & searchString.Substring(1)
        'Dim endIndex As Integer = s.IndexOf(searchString)
        startIndex = startIndex + 6
        Dim substring As String = s.Substring(startIndex, s.Length - startIndex)
        Return substring
    End Function

    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            '  objdl.VBShowMess("Once you submit your application, you will not be able make any changes or unlock your application. Are you sure you want to submit your application?")




            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
            If IsPostBack = False Then
                ViewState("checkstu") = Session("StudentId")
                '--- Added 11/JAN/2015 and On 22/JUL/2015 - make it true --'
                '--- Modified On 03/AUG/2015--'
                'btn_lock.Enabled = False
                '--- Modified On 03/AUG/2015--'
                'btn_lock.Enabled = True
                '--- Added 11/JAN/2015 and On 22/JUL/2015 - make it true --'
                ds = objdl.Bind_Stu_register_Data_ren(Session("StudentId"), retdiff)
                Check_renew_lock(Session("StudentId"), retdiff)
                If ds.Tables(0).Rows.Count > 0 Then
                    If Session("backlogentry") = "Yes" Then

                        retVal2 = objdl.backlogflag(Session("StudentId"), "R", retdiff)
                        'retVal2 = objdl.enterofflinescan(Session("StudentId"))
                        ' retVal3 = objdl.enterofflinedockverify(Session("StudentId"), Session("UserName"), Session("UserID"))




                    End If

                    bind()
                Else
                    'Msg = "First Fill The Renewal Form Before Uploading Document"
                    'objdl.VBShowMess(Msg)
                    'Session("Msg") = Msg
                    'Response.Redirect("frm_stu_ren.aspx")

                    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('First Fill The Renewal Form Before Uploading Document');window.location='frm_stu_ren.aspx';", True)

                End If
            End If

            If ViewState("checkstu") = Session("StudentId") Then

            Else
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
                Exit Sub
            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub
    Public Sub bind()
        Try
            Dim ds_edit As New DataSet
            ds_edit = objdl.Bind_Stu_register_Data_ren(Session("StudentId"), retdiff)
            If ds_edit.Tables(0).Rows.Count > 0 Then
                lbl_apl_frm.Text = "Completed"
                lbl_apl_frm.ForeColor = Drawing.Color.Blue
            Else
                lbl_apl_frm.Text = "Pending"
                lbl_apl_frm.ForeColor = Drawing.Color.Red
            End If
            'If ds_edit.Tables(0).Rows.Count > 0 Then


            'If ds_edit.Tables(1).Rows(0)("Duration_Course").ToString = "" And ds_edit.Tables(1).Rows(0)("Yr_Tut_Fees").ToString = "" Then
            '    lbl_adm_frm.Text = "Pending"
            '    lbl_adm_frm.ForeColor = Drawing.Color.Red
            'Else
            '    lbl_adm_frm.Text = "Done"
            '    lbl_adm_frm.ForeColor = Drawing.Color.Blue

            'End If
            'Else
            'lbl_adm_frm.Text = "Admission Remaining"
            'lbl_adm_frm.ForeColor = Drawing.Color.Red
            'End If
            Dim commandtext As String = "A_select_Req_Doc_Ren"
            Dim doc, sta As String
            ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), retdiff)
            If ds.Tables(1).Rows(0)("Req_Document").ToString = "" Then
                doc = ""
            Else
                doc = ds.Tables(1).Rows(0)("Req_Document").ToString
            End If
            If ds.Tables(1).Rows(0)("Remain_Document").ToString = "" Then
                sta = ""
            Else
                sta = ds.Tables(1).Rows(0)("Remain_Document").ToString
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You need to upload all your documents.');window.location='Frm_Renewal_Scan_document.aspx';", True)
            End If
            If ds.Tables(1).Rows.Count > 0 Then
                commandtext = "A_Bind_Req_Doc_lock_ren"
                Dim doc_ds As New DataSet
                doc_ds = objupds.Bind_ddldoc_lock_Ren(doc, commandtext, Session("StudentId"), retdiff)
                doc_ds.Tables(0).Merge(doc_ds.Tables(1))

                If doc_ds.Tables(0).Rows.Count > 0 Then
                    grv_data.DataSource = doc_ds
                    grv_data.DataBind()
                    If sta <> "" Then
                        lbl_scan_doc.Text = "Pending"
                        lbl_scan_doc.ForeColor = Drawing.Color.Red

                    ElseIf sta = "" Then
                        lbl_scan_doc.Text = "Completed"
                        lbl_scan_doc.ForeColor = Drawing.Color.Blue
                    End If
                    'Else
                    '    lbl_scan_doc.Text = "All Document Pending"
                    '    lbl_scan_doc.ForeColor = Drawing.Color.Red
                End If
            End If

            If lbl_apl_frm.Text = "Completed" And lbl_scan_doc.Text = "Completed" Then
                'And lbl_adm_frm.Text = "Done" Then
                'Commented on 11/JAN/2015'
                'btn_lock.Enabled = True
                lbl_sms.Visible = False
                ' check_Admission_loak(Session("StudentId"), retdiff)
            Else
                btn_lock.Enabled = False
                lbl_sms.Visible = True

            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub
    Public Sub Check_renew_lock(ByVal stid As String, ByVal renid As Integer)
        Try
            Dim lock As String
            Dim ds As New DataSet
            ds = objdl.Check_renew_lock(stid, renid)
            lock = ""
            If ds.Tables(0).Rows.Count > 0 Then
                lock = ds.Tables(0).Rows(0)("AppLocked").ToString()
                If lock = "N" Then
                    lbl_lock_status.Text = "Your Application is in Edit Mode"
                    ' fetch_renewdata(stid)
                    img_unlock.Visible = True
                    ing_lock.Visible = False
                    ' btn_save.Visible = True
                    ' btn_save.Text = "Update"

                ElseIf lock = "Y" Then
                    lbl_lock_status.Text = "Your Application is Locked"
                    ' fetch_renewdata(stid)
                    ing_lock.Visible = True
                    img_unlock.Visible = False
                    '  btn_save.Visible = True
                    '   btn_save.Text = "Update"
                    DisableInputs(Page.Controls)
                    objdl.VBShowMess("Your Application is locked so you can not update your data.")
                    'btn_cancel.Enabled = True

                End If
            Else
                lbl_lock_status.Text = "Your Application is in Fresh Mode"
                img_unlock.Visible = True
            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub
    Private Sub DisableInputs(ByVal ctrls As ControlCollection)
        For Each ctrl As Control In ctrls
            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Enabled = False
            ElseIf TypeOf ctrl Is DropDownList Then
                DirectCast(ctrl, DropDownList).Enabled = False

            ElseIf TypeOf ctrl Is RadioButtonList Then

                DirectCast(ctrl, RadioButtonList).Enabled = False
            ElseIf TypeOf ctrl Is Button Then

                DirectCast(ctrl, Button).Enabled = False
            ElseIf TypeOf ctrl Is LinkButton Then
                DirectCast(ctrl, LinkButton).Enabled = False
            ElseIf TypeOf ctrl Is GridView Then
                DirectCast(ctrl, GridView).Enabled = False
            End If


            DisableInputs(ctrl.Controls)
        Next
    End Sub

    Protected Sub btn_lock_Click(sender As Object, e As EventArgs) Handles btn_lock.Click
        Try


            ds = objdl.get_stu_commi_det(Session("StudentId"))

            If ds.Tables(0).Rows(0)("Active_schem_ren").ToString <> "Y" Then
                message = "Scheme is closed for this department"
                objdl.VBShowMess(message)
                Exit Sub
            End If

            'ds = objdl.get_stu_commi_det(Session("StudentId"))
            'If ds.Tables(0).Rows(0)("CT_DT").ToString <> "3" And ds.Tables(0).Rows(0)("CT_DT").ToString <> "1" And ds.Tables(0).Rows(0)("CT_DT").ToString <> "7" Then
            '    message = "At present only Higher Education(BA,BCom etc...) and Technical Education student can lock their application. For further information please check the advertisement"
            '    objdl.VBShowMess(message)
            '    Exit Sub
            'End If


            If hdn_txt.Value = "Yes" Then
                objdl.Update_Lock_ren(Session("StudentId"), retdiff)
                Dim dsPrintId As DataSet
                dsPrintId = objdl.Select_PrintID_Ren

                Session("id") = dsPrintId.Tables(0).Rows(0)("Print_ID")

                If dsPrintId.Tables(0).Rows.Count > 0 Then

                    'retval = objdl.Insert_PrintLog(Session("StudentId"))
                    retval1 = objdl.Update_PrintID_ren(Session("id"), Session("StudentId"), retdiff)

                    If dsPrintId.Tables(1).Rows(0)("byps_hc").ToString = "Y" Then
                        message = "Your Print-ID is " + CStr(Session("id")) + ".Your MYSY Application is locked and submitted successfully. You are not required to visit help-center for verification."
                    Else
                        message = "Your Print-ID is " + CStr(Session("id")) + ".Your MYSY Application is locked successfully, please submit the application at nearby helpcenter along with supporting documents for verification within 7 days."
                    End If


                    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(message), True)

                    Dim msgString As New StringBuilder
                    Dim IPAddress As String
                    Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                    IPAddress = Request.UserHostAddress.ToString()

                    'msgString.Append("Your Print-ID is " + CStr(Session("id")) + ".Your MYSY Application is locked successfully, please submit the application at nearby helpcenter along with supporting documents for verification within 7 days.")


                    If dsPrintId.Tables(1).Rows(0)("byps_hc").ToString = "Y" Then
                        msgString.Append("Your Print-ID is " + CStr(Session("id")) + ".Your MYSY Application is locked and submitted successfully. Students are not required to visit help-center for verification. You can check your application status by login into https://mysy.guj.nic.in/Frm_open_stat.aspx")
                        cms_sec.sendersms_id(Session("MobNo"), msgString.ToString(), "1407160767012810821", IPAddress, path)

                    Else
                        msgString.Append("Your Print-ID is " + CStr(Session("id")) + ".Your MYSY Application is locked successfully, please submit the application at nearby helpcenter along with supporting documents for verification within 7 days.")
                        cms_sec.sendersms_id(Session("MobNo"), msgString.ToString(), "1407160767062011899", IPAddress, path)
                    End If
                    '------Message-----'
                Else
                    message = "Record Not Found"
                    sb.Append("<script type = 'text/javascript'>")
                    'sb.Append("window.onload=function(){")
                    sb.Append("alert('")
                    sb.Append(message)
                    sb.Append("')")
                    sb.Append("</script>")
                    ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())
                End If

                'cmd1.ExecuteNonQuery()
                'cmd2.ExecuteNonQuery()

                '  con.Close()
                btn_lock.Enabled = False
                Session("lock") = "LOCK"
                Check_renew_lock(Session("StudentId"), retdiff)
            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub

    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Try
            Dim sb As New System.Text.StringBuilder()
            sb.Append("popWin=alert('")
            sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
            sb.Append("');")
            Return sb.ToString()
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Function
End Class