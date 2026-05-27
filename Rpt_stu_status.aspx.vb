Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient

Imports System.Drawing

Imports System.Net.NetworkInformation
Imports System.IO

Public Class Rpt_stu_status
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds4 As DataSet
    Dim officeid, comm, comm2 As Integer
    Dim retdiff As Integer = 0
    Dim strid, message, SqlStr As String
    Dim ds As New DataSet

    Dim objent As New Registration
    Dim coun As Integer
    Dim msg As String
    Dim irtn As Long
    Private Sub Rpt_stu_status(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 1271
        'Session("Designation") = "OS"
        'Session("OfficeID") = 21441
        'Session("UserName") = "rutul.mehta"
        'Session("RoleID") = 188
        'Session("Schyr") = 2015


        If Session("Rolestr") = Nothing Then
            Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
            Response.End()

        End If
        Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
        Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
        Dim host As String = HttpContext.Current.Request.Url.Host
        '  path = path.Replace("", "")
        Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))
        If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
        Else
            Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            Response.End()

        End If
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            Response.End()

        End If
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
        'Try
        If IsPostBack = False Then
            'bind()
            bind_board(ddl_board)
            bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            rbl_std.SelectedValue = "H"
            ddl_yr.SelectedValue = Year(Now())
            pnl_barcode.Visible = True



            officeid = Convert.ToInt64(Session("OfficeID"))
            ' officeid = 69560


            'ds2 = objdl.Get_commCode_by_SSOId(officeid)
            'Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


        End If
        ' lbl_count.Text = "No. of Times Site Visited:. " & Application("logsitecounte").ToString()
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Sub

    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)
        Try
            Dim SqlStr As String
            SqlStr = "A_Bind_diploma_Board_sp"
            objdl.DDLFill(SqlStr, "Name", "id", ddl)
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
    '=================== diploma  15-3-2016 ===========================




    Public Sub bind_board(ByVal ddl As DropDownList)
        Try
            Dim sqlstr As String
            sqlstr = "Y_Bind_Board_sp"
            objdl.DDLFill(sqlstr, "Name", "id", ddl)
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
    Public Sub bind_year(ByVal ddl As DropDownList)
        Try
            Dim sqlstr As String
            sqlstr = "Y_Get_N_Controlyear"
            objdl.GetYear(sqlstr, "year1", "id", ddl)
            ddl.SelectedValue = Year(Now())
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

    Protected Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        'Try
        If rbl_hrd.SelectedValue = 1 Then

            If txt_seatno.Text = "" Then
                message = "Enter the SeatNo First"
                objdl.VBShowMess(message)
                txt_seatno.Focus()
                Exit Sub
            End If



            Dim dsstuid As DataSet
            dsstuid = objdl.getstuid(ddl_board.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)

            If dsstuid.Tables(0).Rows.Count <> 0 Then
                strid = dsstuid.Tables(0).Rows(0)("StudentId").ToString
            Else
                objdl.VBShowMess("No Such Record Found... Please Check Student Details")
                Exit Sub
            End If

            'strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
            Session("strid") = strid
            Session("stu") = strid
            getstudata(strid)
            'bind2()

        Else
            '---Added 18/Jun/2014  - Standard added---'

            '---Added 18/Jun/2014  - Standard added---'



            If txt_stid.Text = "" Then
                message = "Kindly use the barcode reader device to get Student details"
                objdl.VBShowMess(message)
                Exit Sub
            Else
                strid = txt_stid.Text
                Session("stu") = strid
                getstudata(strid)
                ' bind2()


            End If



        End If

        ' ddl_res.Items.Clear()
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try

    End Sub









    Public Sub getstudata(ByVal stid As String)
        'Try
        Dim ds As DataSet
        Dim retdiff As Integer = 0
        Session("StudentId") = stid
        Session("strid") = stid

        '  retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

        If rbl_app.SelectedValue = "1" Then

            If ddl_ren.SelectedValue <> "0" Then
                retdiff = Convert.ToInt32(ddl_ren.SelectedValue)
            Else
                objdl.VBShowMess("Please select student Renewal Number")
                ddl_ren.Focus()
                Exit Sub
            End If
            Session("retdiff") = retdiff
            ds = objdl.Doc_Verification_ren(Session("StudentId"), retdiff)
        Else
            ds = objdl.Doc_Verification(Session("StudentId"))
            retdiff = 0
        End If


        GVDocument.DataSource = ds.Tables(0)
        GVDocument.DataBind()




        ds = objdl.check_stu_stat(Session("StudentId"), retdiff, rbl_app.SelectedValue)

        If ds.Tables(0).Rows.Count = 0 Then
            objdl.VBShowMess("You have not registered. Please do the registration")
            dv_studata.Visible = False
            divDocVerification.Visible = False
            Exit Sub
            'Response.Redirect("Frm_home.aspx")

        End If

        If ds.Tables(0).Rows(0)("AppLocked").ToString() <> "Y" Then
            objdl.VBShowMess("You have not registered. Please do the registration")
            ' Response.Redirect("Frm_home.aspx")
            dv_studata.Visible = False
            divDocVerification.Visible = False
            Exit Sub
            'objdl.VBShowMess("You have not registered. Please do the registration")
            'Response.Redirect("Frm_home_renew.aspx")

        End If
        dv_studata.Visible = True
        divDocVerification.Visible = True
        If rbl_app.SelectedValue = 0 Then
            lbl_apptype.Text = "Fresh"
            Session("Apptype") = "fresh"
            lbl_schyear.Text = ds.Tables(0).Rows(0)("sch_year").ToString()
        Else
            lbl_apptype.Text = retdiff.ToString + "-Renewal"
            Session("Apptype") = "renewal"
            If ds.Tables(0).Rows(0)("renewal_yr_no").ToString() = "" Then
                objdl.VBShowMess("You have not registered. Please do the registration")
                dv_studata.Visible = False
                divDocVerification.Visible = False
                Exit Sub
            End If


            lbl_schyear.Text = ds.Tables(0).Rows(0)("renewal_yr_no").ToString()
        End If



        'bind_yr(ddl_ren_yr, Session("StudentId"))



        lbl_stuname.Text = ds.Tables(0).Rows(0)("student").ToString()
        lbl_hscseat.Text = ds.Tables(0).Rows(0)("HSCSeatNo").ToString()

        lbl_applockdate.Text = ds.Tables(0).Rows(0)("Applockdate").ToString()

        lbl_docdate.Text = ds.Tables(0).Rows(0)("Doc_Lock_date").ToString()

        lbl_pendoscs.Text = ds.Tables(0).Rows(0)("PenDoc_Lock_date").ToString()

        lbl_commidate.Text = ds.Tables(0).Rows(0)("hod_lock_date").ToString()


        lbl_amountsanction.Text = ds.Tables(0).Rows(0)("scrutiny_date").ToString()

        lbl_sendphasedt.Text = ds.Tables(0).Rows(0)("sent_to_kcg_dt").ToString()
        lbl_sentobank.Text = ds.Tables(0).Rows(0)("sent_to_bank_dt").ToString()
        lbl_dep.Text = ds.Tables(0).Rows(0)("CT_Name").ToString()


        'If Not IsDBNull(ds.Tables(0).Rows(0)("ration_card_no")) Then
        '    lbl_rationcardnum.Text = ds.Tables(0).Rows(0)("ration_card_no").ToString()
        'End If

        'If Not IsDBNull(ds.Tables(0).Rows(0)("ration_memberID")) Then
        '    lbl_rationmemberid.Text = ds.Tables(0).Rows(0)("ration_memberID").ToString()
        'End If


        If ds.Tables(0).Rows(0)("kcg_status").ToString() = "Y" And ds.Tables(0).Rows(0)("appstatus").ToString() = "A" Then
            lbl_phase.Text = ds.Tables(0).Rows(0)("phase_name").ToString()
        Else

            lbl_phase.Text = "--"
        End If





        If ds.Tables(0).Rows(0)("AppLocked").ToString() = "Y" Then
            lbl_locked.Text = "Completed"
            lbl_locked.ForeColor = Drawing.Color.Green
        Else
            lbl_locked.Text = "Pending"
            lbl_locked.ForeColor = Drawing.Color.Red
        End If




        If ds.Tables(0).Rows(0)("DocVerfyLocked").ToString() = "Y" Then
            lbl_dockverlocked.Text = "Completed"
            lbl_dockverlocked.ForeColor = Drawing.Color.Green
            lbl_help.Text = ds.Tables(0).Rows(0)("Office_Name").ToString()
            lbl_co.Text = ds.Tables(0).Rows(0)("Full_name").ToString()
            ' lbl_mobile.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString()

        Else
            lbl_dockverlocked.Text = "Pending"
            lbl_dockverlocked.ForeColor = Drawing.Color.Red
            lbl_help.Text = "--"
            lbl_co.Text = "--"
            ' lbl_mobile.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString()

        End If


        'If ds.Tables(0).Rows(0)("reconcile_flag").ToString() = "Y" Then
        '    lbl_kcg_rec.Text = "Done"
        '    lbl_kcg_rec.ForeColor = Drawing.Color.Green
        'Else
        '    lbl_kcg_rec.Text = "Pending"
        '    lbl_kcg_rec.ForeColor = Drawing.Color.Red
        'End If


        If ds.Tables(0).Rows(0)("appstatus").ToString() = "A" And ds.Tables(0).Rows(0)("kcg_status").ToString() = "Y" Then
            lbl_pen_reg.Text = "Completed"
            lbl_pen_reg.ForeColor = Drawing.Color.Green
            lbl_Tsahay.Text = ds.Tables(0).Rows(0)("tution_fee_sahay1").ToString()
            lbl_Bsahay.Text = ds.Tables(0).Rows(0)("book_Sahay1").ToString()
            lbl_Hsahay.Text = ds.Tables(0).Rows(0)("hostel_sahay1").ToString()

            lbl_totsahay.Text = ds.Tables(0).Rows(0)("tot_sahay").ToString()

            lbl_additionpay.Text = ds.Tables(0).Rows(0)("Additional_Tution_payment").ToString()
            lbl_additionalbookshay.Text = ds.Tables(0).Rows(0)("Additional_book_payment").ToString()
            lbl_additionalhostelsahay.Text = ds.Tables(0).Rows(0)("Addtional_hostel_payment").ToString()

            TFS.Visible = True
            BFS.Visible = True
            HFS.Visible = True
            Totshaya.Visible = True
            tution_Additional.Visible = True
            Tr1.Visible = True
            Tr2.Visible = True
            Tr3.Visible = True


            If (lbl_additionpay.Text = "0") Then
                tution_Additional.Visible = False

            Else
                tution_Additional.Visible = True
            End If


            If (lbl_additionalbookshay.Text = "0") Then
                Tr2.Visible = False
            Else
                Tr2.Visible = True
            End If

            If (lbl_additionalhostelsahay.Text = "0") Then

                Tr3.Visible = False
            Else
                Tr3.Visible = True
            End If
        Else
            lbl_Tsahay.Text = "--"
            lbl_Bsahay.Text = "--"
            lbl_Hsahay.Text = "--"
            TFS.Visible = False
            BFS.Visible = False
            HFS.Visible = False
            Totshaya.Visible = False
            tution_Additional.Visible = False
            Tr1.Visible = False
            Tr2.Visible = False
            Tr3.Visible = False
        End If
        If ds.Tables(0).Rows(0)("appstatus").ToString() = "A" And (ds.Tables(0).Rows(0)("kcg_status").ToString() <> "Y") Then
            lbl_pen_reg.Text = "Approved and file under process"
            lbl_pen_reg.ForeColor = Drawing.Color.Green

        End If
        If ds.Tables(0).Rows(0)("appstatus").ToString() = "P" Then
            lbl_pen_reg.Text = "Pending"
            lbl_pen_reg.ForeColor = Drawing.Color.Red
            ds2 = objdl.get_pen_reason(1, ds.Tables(0).Rows(0)("penreason"))
            lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
            If ds.Tables(0).Rows(0)("remarks").ToString() = "" Then
                lbl_remarks.Text = "--"
            Else
                lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
            End If



            If ds.Tables(0).Rows(0)("PendocVerfyLockedst").ToString() = "Y" Then
                LinkButton1.Visible = False
                rw_remarks.Visible = False

                lbl_pen_reg.Text = "Under Scrunity"
            Else

                LinkButton1.Visible = True
                rw_remarks.Visible = True

            End If


            rw_pen_reg.Visible = True
            rw_remarks.Visible = True
            Tr1.Visible = True
        End If
        If ds.Tables(0).Rows(0)("appstatus").ToString() = "R" Then
            lbl_pen_reg.Text = "Rejected"
            lbl_pen_reg.ForeColor = Drawing.Color.Red
            ds2 = objdl.get_pen_reason(2, ds.Tables(0).Rows(0)("penreason"))
            lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
            If ds.Tables(0).Rows(0)("remarks").ToString() = "" Then
                lbl_remarks.Text = "--"
            Else
                lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
            End If
            rw_pen_reg.Visible = True
            rw_remarks.Visible = True
            Tr1.Visible = True
        End If
        If ds.Tables(0).Rows(0)("DocVerfyLocked").ToString() = "Y" And ds.Tables(0).Rows(0)("appstatus").ToString() = "0" Then
            lbl_pen_reg.Text = "Under scrutiny"
            lbl_pen_reg.ForeColor = Drawing.Color.Red
            'ds2 = objdl.get_pen_reason(1, ds.Tables(0).Rows(0)("penreason"))
            'lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
            'lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
            'rw_pen_reg.Visible = True
            'rw_remarks.Visible = True
        End If




        If ds.Tables(0).Rows(0)("Bank_list_dt").ToString() = "" Then
            lbl_sahay_disburshed.Text = "Pending"
            lbl_sahay_disburshed.ForeColor = Drawing.Color.Red
        Else
            lbl_sahay_disburshed.Text = "Completed"
            lbl_sahay_disburshed.ForeColor = Drawing.Color.Green
        End If

        lbl_pdus.Text = ds.Tables(0).Rows(0)("pendstatus").ToString()
        If ds.Tables(0).Rows(0)("pendstatus").ToString() = "Not required" Or ds.Tables(0).Rows(0)("pendstatus").ToString() = "Uploaded and Verified" Then
            lbl_pdus.ForeColor = Drawing.Color.Green
            rw_suchna.Visible = False
        ElseIf ds.Tables(0).Rows(0)("pendstatus").ToString() = "Uploaded and Verified but not accepted" Then
            lbl_pdus.Text = ds.Tables(0).Rows(0)("pendstatus").ToString() + ".Unlocked on date:" + ds.Tables(0).Rows(0)("udate").ToString()
            rw_suchna.Visible = True
            lbl_pdus.ForeColor = Drawing.Color.Red
        Else
            rw_suchna.Visible = False
            lbl_pdus.ForeColor = Drawing.Color.Red
        End If



        Pnl_login.Enabled = False
        'divStudentDetails.Visible = False
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        'Dim conn As New SqlConnection
        'If Content.State = ConnectionState.Open Then
        '    conn.Close()
        'End If
        'GC.Collect()
        'End Try
    End Sub

    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)
        Try
            ' Step 1: Get values
            Dim id As String = CType(sender, LinkButton).CommandArgument
            Dim stid As String = Session("strid")

            ' Step 2: Trace values
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Trace1", "alert('DownloadFile clicked');", True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Trace2", "alert('stid: " & stid & "');", True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Trace3", "alert('id: " & id & "');", True)

            If (rbl_app.SelectedValue = "0") Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Trace4", "alert('Application Type: Fresh');", True)

                Session("downloadfrom") = "fresh"

                ' Step 3: Open new tab and trace
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "OpenDoc", "window.open('ViewFile.aspx?doc=1', '_blank');", True)

                ' Step 4: Download document
                Dim downloader As New ViewScanDocumnet()
                downloader.DownloadDocument(HttpContext.Current, stid, id, "0")
            Else
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Trace5", "alert('Application Type: Renewal');", True)

                Session("downloadfrom") = "Renewal"
                Dim renid As String = ddl_ren.SelectedValue
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Trace6", "alert('Renewal ID: " & renid & "');", True)

                Dim downloader As New ViewScanDocumnet()
                downloader.DownloadDocument(HttpContext.Current, stid, id, renid)
            End If
        Catch ex As Exception
            ' Step 5: Catch and show error
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", "alert('Error in DownloadFile: " & ex.Message.Replace("'", "\'") & "');", True)
        End Try
    End Sub

    'Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)


    '    Try
    '        ' Get Doc_Id from CommandArgument of clicked LinkButton
    '        Dim id As String = CType(sender, LinkButton).CommandArgument

    '        ' Get StudentId from session
    '        Dim stid As String = Session("strid")

    '        ' Safety check
    '        If String.IsNullOrEmpty(stid) OrElse String.IsNullOrEmpty(id) Then
    '            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Student ID or Document ID is missing.');", True)
    '            Exit Sub
    '        End If

    '        ' Determine whether Fresh or Renewal


    '        If rbl_app.SelectedValue = "0" Then
    '            Session("downloadfrom") = "Fresh"
    '            Dim downloader As New ViewScanDocumnet()
    '            downloader.DownloadDocument(HttpContext.Current, stid, id, "0")
    '        Else
    '            Session("downloadfrom") = "Renewal"

    '            If ddl_ren.SelectedIndex = -1 Then
    '                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please select a renewal year.');", True)
    '                Exit Sub
    '            End If
    '            Dim downloader As New ViewScanDocumnet()
    '            downloader.DownloadDocument(HttpContext.Current, stid, id, ddl_ren.SelectedValue)
    '        End If

    '    Catch ex As Exception
    '        ' Handle and show error
    '        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Error while downloading: " & ex.Message.Replace("'", "") & "');", True)
    '    End Try



    'End Sub
    Public Sub download(id1 As String)
        Try
            Dim id As String = id1
            Dim stid As String
            Dim f_name As String
            Dim contentType As String
            stid = Session("strid")
            Dim file As DataTable

            If rbl_app.SelectedValue = 0 Then
                file = objdl.Download_Doc(stid, id)
            Else
                file = objdl.Download_Doc_ren(stid, id, Session("retdiff"))

            End If


            If (file.Rows.Count > 0) Then

                Dim row As DataRow = file.Rows(0)


                'If (id = "PP" Or id = "SS") Then
                '    f_name = "File_" + id + ".jpeg"
                '    contentType = ".jpeg"
                'Else

                '    f_name = "File_" + id + ".pdf"
                '    contentType = ".pdf"
                'End If
                f_name = "File_" + id + file.Rows(0)("doc_ext").ToString()
                contentType = "." + file.Rows(0)("doc_ext").ToString()
                If IsDBNull(row("Document_data")) Then
                    objdl.VBShowMess("File is not Uploaded Correctly")
                    Exit Sub
                End If
                Dim data As [Byte]() = DirectCast(row("Document_data"), [Byte]())
                Session("Doc_Ext") = file.Rows(0)("doc_ext").ToString()
                Session("Doc") = data
                Session("img_enc") = data
                Dim queryString As String = "ViewDocument.aspx"
                Dim newWin As String = "var windowName = 'userConsole'; var popUp = window.open('ViewDocument.aspx', windowName, 'width=1000, height=700, left=24, top=24, scrollbars, resizable');if (popUp == null || typeof (popUp) == 'undefined') {alert('Please disable your pop-up blocker and click the Open link again.');}else {popUp.focus();}"

                Dim bol As Boolean

                Page.ClientScript.RegisterStartupScript(Me.GetType(), "alertscript", newWin, True)

                ' Send the file to the browser

                'Response.AddHeader("Content-type", contentType)
                ''to download file
                'Response.AddHeader("Content-Disposition", "attachment; filename=" & f_name)
                ''to download file
                '' Response.AppendHeader("Content-Disposition", "inline; filename=" & f_name)

                'Response.BinaryWrite(data)
                'Response.Flush()
                'Response.[End]()
            Else
                objdl.VBShowMess("Student has not Uploaded this Document")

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



    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        Try
            If rbl_std.SelectedValue = "S" Then
                td_s1.Visible = False
                td_s2.Visible = False
                bind_board(ddl_board)
                '===================04 oct 2015===================
                '   rbl_stream.SelectedValue = 2
                Dim item As New ListItem("(ssc)", 0)
                Me.rbl_stream.Items.Add(item)
                rbl_stream.SelectedValue = 0
                Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
                rbl_stream.Items.Remove(item_to_remove2)
                '===================04 oct 2015===================
            ElseIf rbl_std.SelectedValue = "H" Then
                td_s1.Visible = True
                td_s2.Visible = True
                rbl_stream.SelectedValue = 1

                '===================04 oct 2015===================

                bind_board(ddl_board)

                Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
                rbl_stream.Items.Remove(item_to_remove)
                Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
                rbl_stream.Items.Remove(item_to_remove2)
                '===================04 oct 2015===================

            ElseIf rbl_std.SelectedValue = "D" Then

                td_s1.Visible = False
                td_s2.Visible = False

                ' rbl_stream.SelectedValue = 1
                Dim item As New ListItem("(DtoD)", 3)
                Me.rbl_stream.Items.Add(item)
                rbl_stream.SelectedValue = 3
                '===================04 oct 2015===================

                bind_dboard(ddl_board)

                Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
                rbl_stream.Items.Remove(item_to_remove)
                '=================== diploma  15-3-2016 ===========================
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

    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        If rbl_hrd.SelectedValue = 1 Then
            Panel_keybord.Visible = True
            pnl_barcode.Visible = False

            txt_seatno.Text = ""
            txt_seatno.Focus()
        Else
            Panel_keybord.Visible = False
            pnl_barcode.Visible = True

            txt_stid.Text = ""
            txt_stid.Focus()
        End If
    End Sub

    'Public Sub bind_rej(ByVal ddl As DropDownList)
    '    If rbl_app.SelectedValue = 0 Then
    '        dsw = objdl.Bind_rej_result("0")
    '    Else
    '        dsw = objdl.Bind_rej_result("1")
    '    End If

    '    ddl.DataSource = dsw
    '    ddl.DataValueField = "Value"
    '    ddl.DataTextField = "Reason"
    '    ddl.DataBind()
    '    'SqlStr = "A_Bind_rej_result_sp"
    '    'objdl.DDLFill(SqlStr, "Reason", "Value", ddl)

    'End Sub
    'Public Sub bind_pen(ByVal ddl As DropDownList)
    '    If rbl_app.SelectedValue = 0 Then
    '        dsw = objdl.Bind_pen_result("0")
    '    Else
    '        dsw = objdl.Bind_pen_result("1")
    '    End If

    '    ddl.DataSource = dsw
    '    ddl.DataValueField = "Value"
    '    ddl.DataTextField = "Reason"
    '    ddl.DataBind()
    '    ' SqlStr = "A_Bind_pen_result_sp"
    '    ' objdl.DDLFill(SqlStr, "Reason", "Value", ddl)

    'End Sub

    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Response.Redirect("Rpt_stu_status.aspx")
    End Sub

    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged
        dv_studata.Visible = False
        divDocVerification.Visible = False
        If rbl_app.SelectedValue = 0 Then
            rw_ren.Visible = False
        Else
            rw_ren.Visible = True
        End If
    End Sub


    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click


        If rbl_app.SelectedValue = "0" Then
            Session("appln") = "Fresh"
        Else
            Session("appln") = "Renewal"
        End If




        If Session("appln") = "Renewal" Then
            Session("apptype") = "Renewal"

            Dim studentId As String = Session("stu")
            Session("appln") = "Renewal"

            retdiff = Convert.ToInt32(Session("ren_year_id"))
            Dim js As String = "window.open('OpenDoc.aspx?stu=" & studentId & "&renid=" & retdiff & "', '_blank');"
        Else

            Session("apptype") = "fresh"
            Dim studentId As String = Session("stu")




            Dim js As String = "window.open('OpenDoc.aspx?stu=" & studentId & "', '_blank');"
            ClientScript.RegisterStartupScript(Me.GetType(), "openDocs", js, True)

        End If




        'Try
        '    Session("strid") = Session("stu")
        '    If rbl_app.SelectedValue = "0" Then
        '        Session("appln") = "Fresh"
        '    Else
        '        Session("appln") = "Renewal"
        '    End If

        '    ' Response.Redirect("~/frm_stu_docs.aspx")
        '    '  Response.Write("<script>window.open ('frm_stu_docs.aspx','_blank');</script>")
        '    Dim dsd As DataSet
        '    If Session("appln") = "Renewal" Then
        '        retdiff = Convert.ToInt32(Session("ren_year_id"))
        '        dsd = objdl.getdocsren(Session("strid"), retdiff)
        '    Else

        '        dsd = objdl.getdocs(Session("strid"))
        '    End If
        '    Session("docds") = dsd

        '    'Response.Redirect("~/frm_stu_docs.aspx")
        '    Response.Write("<script>window.open ('frm_stu_docs_new.aspx','_blank');</script>")
        '    'Response.Write("<script>")
        '    'Response.Write("window.open('rm_stu_docs_new.aspx','_blank')")
        '    'Response.Write("</script>")
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("strid")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Sub


    Protected Sub ddl_ren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ren.SelectedIndexChanged
        Session("ren_year_id") = ddl_ren.SelectedValue
        Session("rensta") = 1
    End Sub

    Protected Sub btn_prnt_Click(sender As Object, e As EventArgs) Handles btn_prnt.Click
        Session("StudentId") = Session("stu")
        If rbl_app.SelectedValue = "0" Then

            Response.Redirect("~/Frm_print.aspx")
        Else

            Response.Redirect("~/Frm_print_renew.aspx")
        End If

    End Sub


    Protected Sub pend_button_Click(sender As Object, e As EventArgs) Handles pend_button.Click

        irtn = objdl.Update_stu_bank_pending(Session("StudentId"), ddl_ren.SelectedValue, Session("UserID"), Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
        If irtn <> 0 Then


            objdl.VBShowMess("Bank Data Pending Sucessfully.")
        End If
    End Sub

    Protected Sub ddl_yr_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_yr.SelectedIndexChanged

    End Sub

    Protected Sub rbl_stream_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_stream.SelectedIndexChanged

    End Sub

    Protected Sub ddl_board_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_board.SelectedIndexChanged

    End Sub
End Class