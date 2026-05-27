Imports System.Data.SqlClient
Imports System.Data.DataSet
Public Class Frm_Action

    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objupds As New UploadDocumentDB
    Dim ds As New DataSet
    Dim ds1 As New DataSet
    Dim cmd1 As New SqlCommand
    Dim cmd2 As New SqlCommand
    'Dim con As New SqlConnection("Server=CHAVDA;uid=CMS;password=CMS;database=CMScholarship;pooling=true;language=british english")
    Dim message As String
    Dim sb As New System.Text.StringBuilder()
    Dim Msg, backlog As String
    Dim retval As Long
    Dim retval1, retVal2, retVal3 As Long
    Dim cms_sec As New CMS_Security
    Dim Process As Int16 = 0

    Private Sub Frm_Action_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If Session("name") = Nothing Or Session("name") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
        End If

        'If TryCast(Me.Master, Site_new).check_valid_id(Session("StudentId")) = "N" Then
        '    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session Expired.');window.location='frm_stu_notice.aspx';", True)

        'End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            ViewState("checkstu") = Session("StudentId")
            check_process()
            If Process = 1 Then
                Exit Sub
            End If

            '--- Added 11/JAN/2015 and On 22/JUL/2015 - make it true --'
            '--- Modified On 03/AUG/2015--'
            ' btn_lock.Enabled = True
            '--- Modified On 03/AUG/2015--'
            'btn_lock.Enabled = True
            '--- Added 11/JAN/2015 and On 22/JUL/2015 - make it true --'
            ds = objdl.Bind_Stu_register_Data(Session("StudentId"))
            If ds.Tables(0).Rows.Count > 0 Then
                '-------------------------------------------backlog---------------------------------
                If Session("backlogentry") = "Yes" Then

                    retVal2 = objdl.backlogflag(Session("StudentId"), "F", 0)
                    'retVal2 = objdl.enterofflinescan(Session("StudentId"))
                    ' retVal3 = objdl.enterofflinedockverify(Session("StudentId"), Session("UserName"), Session("UserID"))




                End If

                '-------------------------------------------backlog---------------------------------



                bind()
            Else
                message = "First Fill The Application Form"
                objdl.VBShowMess(message)
                'Session("Msg") = Msg
                Response.Redirect("frm_stu_Registration.aspx")
            End If
        End If
        If ViewState("checkstu") = Session("StudentId") Then

        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
            Exit Sub
        End If

    End Sub

    Public Sub check_process()
        Dim ds1 As DataSet
        ds1 = objdl.student_progress(Session("StudentId"))
        If ds1.Tables(0).Rows.Count > 0 Then

            If ds1.Tables(0).Rows(0)("cand").ToString() = "Y" Then

            Else
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please fill Candidate information first.');window.location='frm_stu_Reg.aspx';", True)
                Process = 1
            End If
            If ds1.Tables(0).Rows(0)("adm").ToString() = "Y" Then

            Else
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please fill Admission information first.');window.location='Frm_Adm.aspx';", True)
                Process = 1
            End If
            If ds1.Tables(0).Rows(0)("doc").ToString() = "Y" Then

            Else
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please Scan Documents first.');window.location='Frm_Scan_document.aspx';", True)
                Process = 1
            End If
            'If ds1.Tables(0).Rows(0)("app").ToString() = "Y" Then

            'Else
            '    ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please Submit application first.');window.location='Frm_Lock_application.aspx';", True)

            'End If
        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Please fill group information first.');window.location='frm_stu_Reg.aspx';", True)
            Process = 1
        End If

    End Sub

    Public Sub bind()
        Dim ds_edit As New DataSet
        ds_edit = objdl.Student_Editdata(Session("StudentId"))
        If ds_edit.Tables(0).Rows.Count > 0 Then
            lbl_apl_frm.Text = "Completed"
            lbl_apl_frm.ForeColor = Drawing.Color.Blue
        Else
            lbl_apl_frm.Text = "Pending"
            lbl_apl_frm.ForeColor = Drawing.Color.Red
        End If
        'If ds_edit.Tables(0).Rows.Count > 0 Then


        If ds_edit.Tables(1).Rows(0)("Duration_Course").ToString = "" And ds_edit.Tables(1).Rows(0)("Yr_Tut_Fees").ToString = "" Then
            lbl_adm_frm.Text = "Pending"
            lbl_adm_frm.ForeColor = Drawing.Color.Red
        Else
            lbl_adm_frm.Text = "Completed"
            lbl_adm_frm.ForeColor = Drawing.Color.Blue

        End If
        'Else
        'lbl_adm_frm.Text = "Admission Remaining"
        'lbl_adm_frm.ForeColor = Drawing.Color.Red
        'End If
        Dim commandtext As String = "Y_select_Req_Doc"
        Dim doc, sta As String
        ds = objupds.SelectReq_Doc(commandtext, Session("StudentId"))
        If ds.Tables(1).Rows(0)("Req_Document").ToString = "" Then
            doc = ""
        Else
            doc = ds.Tables(1).Rows(0)("Req_Document").ToString
        End If
        If ds.Tables(1).Rows(0)("Remain_Document").ToString = "" Then
            sta = ""
        Else
            sta = ds.Tables(1).Rows(0)("Remain_Document").ToString

            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You need to upload all your documents.');window.location='Frm_Scan_document.aspx';", True)
        End If
        If ds.Tables(1).Rows.Count > 0 Then
            commandtext = "Y_Bind_Req_Doc_lock"
            Dim doc_ds As New DataSet
            doc_ds = objupds.Bind_ddldoc_lock(doc, commandtext, Session("StudentId"))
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

        If lbl_apl_frm.Text = "Completed" And lbl_scan_doc.Text = "Completed" And lbl_adm_frm.Text = "Completed" Then
            'Commented on 11/JAN/2015'
            'btn_lock.Enabled = True
            lbl_sms.Visible = False
            check_Admission_loak(Session("StudentId"))
        Else
            btn_lock.Enabled = False
            lbl_sms.Visible = True

        End If

    End Sub
    Public Sub check_Admission_loak(ByVal stid As String)
        Try
            Dim lock As String
            Dim ds As New DataSet
            ds = objdl.Check_admission_lock(stid)
            If ds.Tables(0).Rows.Count > 0 Then
                lock = ds.Tables(0).Rows(0)("Admission_lock").ToString()
                If lock = "N" Then
                    lbl_lock_status.Text = "your Application is Edit Mode"
                    ing_lock.Visible = False
                    img_unlock.Visible = True
                    'Commented on 11/JAN/2015'
                    ' btn_lock.Enabled = True

                ElseIf lock = "Y" Then
                    lbl_lock_status.Text = "your Application is Locked"
                    ing_lock.Visible = True
                    btn_lock.Enabled = False

                End If
            Else
                lbl_lock_status.Text = "your Application is Fresh Mode"
                img_unlock.Visible = True
            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub btn_lock_Click(sender As Object, e As EventArgs) Handles btn_lock.Click

        ds = objdl.get_stu_commi_det(Session("StudentId"))

        If ds.Tables(0).Rows(0)("Active_forscheme").ToString <> "Y" Then
            message = "Scheme is closed for this department"
            objdl.VBShowMess(message)
            Exit Sub
        End If
        '    '    message = "At present only Higher Education(BA,BCom etc...) And Technical Education student can lock their application. For further information please check the advertisement"
        '    '    objdl.VBShowMess(message)
        '    '    Exit Sub
        '    'End If




        If hdn_txt.Value = "Yes" Then
            objdl.Update_Lock(Session("StudentId"))
            Dim dsPrintId As DataSet
            dsPrintId = objdl.Select_PrintID

            Session("id") = dsPrintId.Tables(0).Rows(0)("Print_ID")

            If dsPrintId.Tables(0).Rows.Count > 0 Then


                'retval = objdl.Insert_PrintLog(Session("StudentId"))
                retval1 = objdl.Update_PrintID(Session("id"), Session("StudentId"))

                If dsPrintId.Tables(1).Rows(0)("byps_hc").ToString = "Y" Then
                    message = "Your Print-ID Is " + CStr(Session("id")) + ".Your MYSY Application Is locked And submitted successfully. You are Not required To visit help-center For verification."
                Else
                    message = "Your Print-ID Is " + CStr(Session("id")) + ".Your MYSY Application Is locked successfully, please submit the application at nearby helpcenter along With supporting documents For verification within 7 days."
                End If

                ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage(message), True)


                '------Message-----'
                Dim msgString As New StringBuilder

                Dim IPAddress As String
                Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                IPAddress = Request.UserHostAddress.ToString()


                If dsPrintId.Tables(1).Rows(0)("byps_hc").ToString = "Y" Then
                    msgString.Append("Your Print-ID Is " + CStr(Session("id")) + ".Your MYSY Application Is locked And submitted successfully. Students are Not required To visit help-center For verification. You can check your application status by login into https://mysy.guj.nic.in/Frm_open_stat.aspx")
                    cms_sec.sendersms_id(Session("MobNo"), msgString.ToString(), "1407160767012810821", IPAddress, path)

                Else
                    msgString.Append("Your Print-ID is " + CStr(Session("id")) + ".Your MYSY Application is locked successfully, please submit the application at nearby helpcenter along with supporting documents for verification within 7 days.")
                    cms_sec.sendersms_id(Session("MobNo"), msgString.ToString(), "1407160767062011899", IPAddress, path)

                End If


               

               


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