
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Imports System.Data
Imports System.Net.NetworkInformation
Imports System.Web.Configuration
Imports System.Web.UI
Imports System.Configuration
Imports Microsoft.Reporting.WebForms
Imports System.Reflection
Imports System.IO

Public Class Frm_Doc_Verification_Ren_pen
    Inherits System.Web.UI.Page

    Dim retdiff, aadh As Integer
    Dim objdl As New Registration_DB
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message, tcase As String
    Dim da As New SqlDataAdapter
    Dim objent As New Registration
    'Dim irtn As Integer
    Dim irtn As Long
    Private verify As AadharVerifySJED
    Dim ds, ds1, ds3, ds2, ds5, ds4, dss As New DataSet
    Dim stid As String
    Dim renid As Integer
    Dim yeardata, ssoadd As String
    Dim strupr As Integer
    Dim lock, mstr As String
    Dim cms_sec As New CMS_Security
    Dim IPAddress As String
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
    Private Sub Frm_Doc_Verification_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserID") = 119101
        'Session("UserName") = "Aashish"
        'Session("Designation") = "Aashish"
        'Session("DesignationID") = 1582
        'Session("Schyr") = 2017
        '**************************************code for disavle menu**********************************
        ' Session("UserName") = "Aashish"
        'Session("UserID") = 20
        'Session("Designation") = "Senior Technical Director"
        'If Session("Designation") = "Senior Technical Director" Then
        '    ' Dim mnu As Menu = TryCast(Me.Master.FindControl("NavigationMenu"), Menu)
        '    '    mnu.Items(2).ChildItems(0).Enabled = False
        '    '**************or ***************

        '    ' TryCast(Me.Master.FindControl("NavigationMenu"), Menu).Items.RemoveAt(2)
        '    For Each item__1 As MenuItem In TryCast(Me.Master.FindControl("NavigationMenu"), Menu).Items
        '        If item__1.Text.Contains("Action") Then
        '            Dim str As String = item__1.ChildItems(1).Text
        '            item__1.ChildItems.RemoveAt(1)

        '        End If
        '    Next
        'End If

        Try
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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Session("retdiff") Is Nothing Then
            Else
                retdiff = Convert.ToInt32(Session("retdiff"))
            End If

            IPAddress = Request.UserHostAddress.ToString()
            If Not IsPostBack Then
                bind_board(ddl_board)
                bind_year(ddl_yr)
                rbl_stream.SelectedValue = 1
                rbl_std.SelectedValue = "H"
                ddl_yr.SelectedValue = Year(Now())

                divDocVerification.Visible = False
                divStudentDetails.Visible = False

                ' divstudentrendetail.Visible = False
                ' divAadhdata.Visible = False

                div_btn.Visible = False
                pnl_barcode.Visible = True

                strupr = Convert.ToInt32(Session("DesignationID"))

            End If

            'If stu_hdn.Value Is Nothing Then
            'Else
            '    If stu_hdn.Value <> Session("strid") Then
            '        message = "Please login again"
            '        objdl.VBShowMess(message)
            '        Response.Redirect("Frm_Doc_Verification_Ren_pen.aspx")
            '    End If
            'End If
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
            sqlstr = "Y_Get_N_ControlyearN"
            objdl.GetYear(sqlstr, "year1", "id", ddl)
            ' ddl.SelectedValue = Year(Now())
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
        Try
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
                retdiff = Convert.ToInt32(objdl.get_renew_year_diff(strid))
                retdiff = Convert.ToInt32(ddl_ren.SelectedValue)

                Session("retdiff") = retdiff
                bind()

                getstudata(strid)
            Else
                '---Added 18/Jun/2014  - Standard added---'

                '---Added 18/Jun/2014  - Standard added---'



                If txt_stid.Text = "" Then
                    message = "Kindly use the barcode reader device to get Student details"
                    objdl.VBShowMess(message)
                    Exit Sub
                Else


                    strid = txt_stid.Text
                    Session("strid") = strid
                    'strid = UCase(strid)
                    'Dim s As String = strid
                    'Dim words As String() = s.Split(New Char() {"H"c})
                    'If words(0).Length > 1 Then
                    '    strid = strid.Substring(1)
                    'End If
                    retdiff = Convert.ToInt32(objdl.get_renew_year_diff(strid))
                    retdiff = Convert.ToInt32(ddl_ren.SelectedValue)
                    Session("retdiff") = retdiff
                    bind()
                    getstudata(strid)

                End If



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


    Public Sub getstudata(ByVal stid As String)
        Try
            Session("StudentId") = stid
            '   retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
            'If rbl_app.SelectedValue = "1" Then

            '    If ddl_ren.SelectedValue <> "0" Then
            '        retdiff = Convert.ToInt32(ddl_ren.SelectedValue)
            '    Else
            '        objdl.VBShowMess("Please select student Renewal Number")
            '        ddl_ren.Focus()
            '        Exit Sub
            '    End If
            'Else

            '    retdiff = 0
            'End If

            '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$


            'If CaptchaControl1.IsValid Then
            ' lblInvalidMsg.Visible = False
            ' txtUNAME1.Value = objdl.StudentId(ddl_board.SelectedValue, rbl_std1.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)

            ds2 = objdl.checkschlogin(stid, "renewal")
            'If ds2.Tables(0).Rows(0)("stat") = "N" Then

            '    'ScriptManager.RegisterStartupScript(TryCast(sender, Control), Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not allowed to login for this year's scholarship.');window.location='frm_stu_notice.aspx';", True)
            '    Session.Clear()
            '    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType(), "SystemMessage", GetAlertMessage("You are not allowed to login for this year's scholarship."), True)
            '    Exit Sub

            'End If




            'Session("Std") = rbl_std1.SelectedValue
            ds = objdl.Verify_password(stid)
            If ds.Tables(0).Rows.Count > 0 Then
                ds = objdl.check_stu_stat(Session("StudentId"), Session("retdiff"), 1)

                If ds.Tables(0).Rows.Count = 0 Then
                    objdl.VBShowMess("You have not registered. Please do the registration")
                    dv_studata.Visible = False
                    Exit Sub
                    'Response.Redirect("Frm_home.aspx")

                End If

                If ds.Tables(0).Rows(0)("AppLocked").ToString() <> "Y" Then
                    objdl.VBShowMess("You have not registered. Please do the registration")
                    ' Response.Redirect("Frm_home.aspx")
                    dv_studata.Visible = False
                    Exit Sub
                    'objdl.VBShowMess("You have not registered. Please do the registration")
                    'Response.Redirect("Frm_home_renew.aspx")

                End If
                dv_studata.Visible = True


                lbl_apptype.Text = Session("retdiff").ToString + "-Renewal"
                Session("Apptype") = "renewal"
                If ds.Tables(0).Rows(0)("renewal_yr_no").ToString() = "" Then
                    objdl.VBShowMess("You have not registered. Please do the registration")
                    dv_studata.Visible = False
                    Exit Sub
                End If


                lbl_schyear.Text = ds.Tables(0).Rows(0)("renewal_yr_no").ToString()




                'bind_yr(ddl_ren_yr, Session("StudentId"))



                lbl_stuname.Text = ds.Tables(0).Rows(0)("student").ToString()
                lbl_hscseat.Text = ds.Tables(0).Rows(0)("HSCSeatNo").ToString()

                lbl_dep.Text = ds.Tables(0).Rows(0)("CT_Name").ToString()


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
                    lbl_Tsahay.Text = ds.Tables(0).Rows(0)("tution_fee_sahay").ToString()
                    lbl_Bsahay.Text = ds.Tables(0).Rows(0)("book_sahay").ToString()
                    lbl_Hsahay.Text = ds.Tables(0).Rows(0)("hostel_sahay").ToString()
                    TFS.Visible = True
                    BFS.Visible = True
                    HFS.Visible = True
                Else
                    lbl_Tsahay.Text = "--"
                    lbl_Bsahay.Text = "--"
                    lbl_Hsahay.Text = "--"
                    TFS.Visible = False
                    BFS.Visible = False
                    HFS.Visible = False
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

                    If ds.Tables(0).Rows(0)("PendocVerfyLockedst").ToString = "Y" Then
                        '  LinkButton1.Visible = False
                        lbl_pen_reg.Text = "Under Scrunity"
                        rw_remarks.Visible = False
                    Else

                        '   LinkButton1.Visible = True
                        rw_remarks.Visible = True
                    End If

                    rw_pen_reg.Visible = True
                    rw_remarks.Visible = True
                    rw_pd.Visible = True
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




                'Session("StudentId") = stid
                'Session("std") = rbl_std1.SelectedValue
                'Session("seatNo") = ds.Tables(0).Rows(0)("seatNo").ToString()
                'Session("name") = ds.Tables(0).Rows(0)("NameOfCandidate").ToString()
                'Session("LastLogin") = ds.Tables(0).Rows(0)("Last_LoginDt").ToString()
                'Session("Martyr") = ds.Tables(0).Rows(0)("Martyr_tag").ToString()
                'Session("ph") = ds.Tables(0).Rows(0)("ph").ToString()
                'Session("MobNo") = ds.Tables(0).Rows(0)("MobNo").ToString
                'Session("Cast") = ds.Tables(0).Rows(0)("cast_Sc_St").ToString
                'Session("lock") = ds.Tables(0).Rows(0)("AppLocked").ToString
                'Session("adm_year") = ds.Tables(0).Rows(0)("adm_year").ToString
                'ClearInputs(Page.Controls)

                '================================================= Aashish 12/08/2015 ==================================================
                'If rbl_app_type.SelectedValue = 1 Then


                '    Session("Apptype") = "fresh"
                '    Response.Redirect("Frm_home.aspx")
                '    objdl.VBShowMess("you are successfully login...")

                'Else


                '    Session("Apptype") = "renewal"
                '    Response.Redirect("Frm_home_renew.aspx")
                '    objdl.VBShowMess("you are successfully login...")


                'End If

                '================================================= Aashish ==================================================
                Panel_keybord.Enabled = False
            Else
                objdl.VBShowMess("You have not registered. Plz do the registration")
            End If

            'Else
            '    lblInvalidMsg.Visible = True
            'End If
















            '$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$$



            'divStudentDetails.Visible = False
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



            Dim ds, ds0 As New DataSet
            Dim ds3 As New DataSet
            Dim ds4, ds5 As New DataSet
            '-------To check Whether StudentID exists in Student Registeration Table or Not----'
            Session("StudentId") = Session("strid")
            strid = Session("strid")
            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
            retdiff = Convert.ToInt32(ddl_ren.SelectedValue)
            Session("retdiff") = retdiff
            'ds3 = objdl.Check_StuID(strid)
            strupr = Convert.ToInt32(Session("DesignationID"))

            'If strupr = 2058 Or strupr = 1582 Then

            'Else

            '    ds0 = objdl.Check_schyear(Session("strid"), "R", retdiff)
            '    If ds0.Tables(0).Rows(0)("valid").ToString = "N" Then
            '        objdl.VBShowMess("Last date of submission of document for year " + ds.Tables(0).Rows(0)("syear").ToString + " is over.")
            '        Exit Sub
            '    End If
            'End If


            ds5 = objdl.Bind_Stu_renew_info(strid)
            ds4 = objdl.Check_StuID_ren(strid, retdiff)


            If ds4.Tables(2).Rows.Count > 0 Then
                mstr = "This student is blocked due to this reason: " + ds4.Tables(2).Rows(0)("Block_reason").ToString

                objdl.VBShowMess(mstr)
                Exit Sub


            End If
            'If ds3.Tables(0).Rows(0)("StudentId") > 0 Then

            If ds4.Tables(0).Rows.Count > 0 Then
                Pnl_login.Visible = False
                Session("strid") = strid
                ds = objdl.Doc_Verification_ren_pen(strid, retdiff)


                GVDocument.DataSource = ds
                GVDocument.DataBind()


                divDocVerification.Visible = True


                If ds5.Tables(0).Rows(0)("University_Code") <> 0 Then
                    lbl_uni.Text = ds5.Tables(0).Rows(0)("University_Name")
                Else
                    lbl_uni.Text = ds5.Tables(0).Rows(0)("Oth_University")

                End If

                Dim enrnum As String
                enrnum = ds5.Tables(0).Rows(0)("Enroll_no").ToString()
                lbl_en_no.Text = enrnum

                If ds5.Tables(0).Rows(0)("Programe_Code") <> 0 Then
                    lbl_programe.Text = ds5.Tables(0).Rows(0)("Programe_Name")
                Else
                    lbl_programe.Text = ds5.Tables(0).Rows(0)("Oth_Programe")

                End If

                If ds5.Tables(0).Rows(0)("Institute_Code") <> 0 Then
                    lbl_inst.Text = ds5.Tables(0).Rows(0)("Instute_Name")
                Else
                    lbl_inst.Text = ds5.Tables(0).Rows(0)("Oth_Institute")

                End If

                If ds5.Tables(0).Rows(0)("Course_Code") <> 0 Then
                    lbl_course.Text = ds5.Tables(0).Rows(0)("Course_Name")
                Else
                    lbl_course.Text = ds5.Tables(0).Rows(0)("Oth_Course")

                End If




                lbl_print.Text = ds5.Tables(0).Rows(0)("print_id").ToString
                lbl_name.Text = ds5.Tables(0).Rows(0)("Student").ToString
                ' txt_aadhname.Text = ds5.Tables(0).Rows(0)("Student").ToString
                lbl_cat.Text = ds5.Tables(0).Rows(0)("Category").ToString
                ' lbl_maryr.Text = ds5.Tables(0).Rows(0)("Marty_ph").ToString
                lbl_gen.Text = ds5.Tables(0).Rows(0)("Gender").ToString
                'lbl_gender.Text = ds5.Tables(0).Rows(0)("Gender").ToString
                ' lbl_ph.Text = ds5.Tables(0).Rows(0)("PH").ToString
                Dim Custom As String
                Custom = ds5.Tables(0).Rows(0)("DOB").ToString
                lbl_dob.Text = DateTime.Parse(Custom).ToString("dd/MM/yyyy")

                'lbl_sch_loc.Text = ds5.Tables(0).Rows(0)("school_taluka").ToString
                lbl_per.Text = ds5.Tables(0).Rows(0)("Percentage").ToString
                lbl_pertile.Text = ds5.Tables(0).Rows(0)("Percentile").ToString
                lbl_ifsc.Text = ds4.Tables(0).Rows(0)("BANK_IFSC_CD").ToString
                ' lbl_Aadh.Text = ds5.Tables(0).Rows(0)("aadhar_no").ToString
                '   lbl_inst.Text = ds5.Tables(0).Rows(0)("Instute_Name").ToString
                ' lbl_course.Text = ds5.Tables(0).Rows(0)("Course_Name").ToString
                lbl_tution.Text = ds5.Tables(0).Rows(0)("Yr_Tot_Fees").ToString
                Session("MobileNo") = ds5.Tables(0).Rows(0)("MobileNo").ToString
                lbl_bank.Text = ds4.Tables(0).Rows(0)("bankname").ToString
                lbl_brnch.Text = ds4.Tables(0).Rows(0)("Branch_name").ToString
                lbl_acno.Text = ds4.Tables(0).Rows(0)("Bank_AC").ToString
                lbl_yrly_tution.Text = ds5.Tables(0).Rows(0)("Yr_Tut_Fees").ToString

                ' lbl_ren_yr.Text = ds4.Tables(0).Rows(0)("renewal_yr_no").ToString
                '  lbl_ren_per.Text = ds4.Tables(0).Rows(0)("percentage").ToString
                ' lbl_ren_tut_fee.Text = ds4.Tables(0).Rows(0)("Yr_Tut_Fees").ToString
                '  lbl_ren_oth_fee.Text = ds4.Tables(0).Rows(0)("Yr_Oth_Fees").ToString
                ' lbl_ren_tot_fee.Text = ds4.Tables(0).Rows(0)("Yr_Tot_Fees").ToString
                ' lbl_ren_print.Text = ds4.Tables(0).Rows(0)("Print_ID").ToString
                If ds5.Tables(0).Rows(0)("AadhVerfyName").ToString = "" Then

                Else

                    ' txt_aadhname.Text = ds5.Tables(0).Rows(0)("AadhVerfyName").ToString

                End If
                ' txt_Aadhnum.Text = ds5.Tables(0).Rows(0)("aadhar_no").ToString

                'txtStuID.Enabled = False
                'txtStunm.Enabled = False
                'txtStuDOB.Enabled = False
                'txtGender.Enabled = False
                'txtCategory.Enabled = False
                'txtStuCCity.Enabled = False
                'txtHSCPassYr.Enabled = False

                divStudentDetails.Visible = True
                divStudentDetails.Disabled = True
                ' divstudentrendetail.Visible = True
                ' divstudentrendetail.Disabled = True
                ' divAadhdata.Visible = True
                ' divAadhdata.Disabled = True
                div_btn.Visible = True

                'lblSaveMsg.Visible = False
                'btnSaveStatus.Visible = True

                'If ds3.Tables(1).Rows(0)("Tribal_area").ToString = "Y" Then
                '    lbl_tribal.Visible = True
                'Else
                '    lbl_tribal.Visible = False

                'End If
                '-----------Added 12 -Jun-2014  - by Abhishek---------------------------'
                If ds4.Tables(0).Rows(0)("PendocVerfyLocked").Equals("Y") Then
                    objdl.VBShowMess("Physical Document Verification for this StudentID has been completed")
                    divDocVerification.Disabled = True
                    divStudentDetails.Disabled = True
                    '   divstudentrendetail.Disabled = True
                    '  divAadhdata.Disabled = True
                    btnLock.Enabled = False
                    ' btnSaveStatus.Enabled = False
                    btn_cancel.Enabled = True
                    ' lbl_status.Text = "Done"
                    ' lbn_Aadhar.Enabled = True
                Else
                    objdl.VBShowMess("Physical Document Verification is pending for this StudentID.")
                    divDocVerification.Disabled = False
                    ' divAadhdata.Disabled = False


                    '--1may2017--
                    'btnLock.Enabled = True
                    'btnSaveStatus.Enabled = True
                    '--1may2017--
                    If ds5.Tables(0).Rows(0)("AadhVerfyLock").Equals("Y") Then
                        '  lbl_status.Text = "Done"
                        '  lbn_Aadhar.Enabled = False
                        Session("AadhVerfyLock") = "Y"
                    Else
                        ' lbl_status.Text = "Pending"
                        ' lbn_Aadhar.Enabled = True
                        Session("AadhVerfyLock") = "N"
                    End If

                    '--- Added - 15/JAN/2015------'
                    'objdl.VBShowMess("Last Date for Online Verification is Over.....")
                    'divDocVerification.Disabled = False
                    'btnLock.Enabled = False
                    'btnSaveStatus.Enabled = False
                    'btnLock.ForeColor = Drawing.Color.Red
                    'btnSaveStatus.ForeColor = Drawing.Color.Red

                    '--- Added - 15/JAN/2015------'



                End If
                '-----------Added 12 -Jun-2014 by Abhishek---------------------------'

            Else
                objdl.VBShowMess("Enter Correct Details or Student has not Locked Application.")
                divDocVerification.Visible = False
                div_btn.Visible = False
                txt_seatno.Focus()
                txt_seatno.Text = ""


                Exit Sub

            End If


            '------------------------------------------------------------------------------------------------'
            Session("seatno") = txt_seatno.Text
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

    'Protected Sub OnRowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVDocument.RowDataBound
    '    If (e.Row.RowType = DataControlRowType.DataRow) Then

    '        'Find the DropDownList in the Row
    '        Dim ddlStatus As DropDownList = CType(e.Row.FindControl("ddlStatus"), DropDownList)

    '        ddlStatus.Items.Clear()

    '        ' ddlStatus.Items.Insert(0, New ListItem("---Select---", "S"))
    '        ddlStatus.Items.Insert(0, New ListItem("Verification Success", "V"))
    '        ddlStatus.Items.Insert(1, New ListItem("Verification Failed", "F"))
    '        ddlStatus.Items.Insert(2, New ListItem("Verification Pending", "P"))

    '        Dim status As String = CType(e.Row.FindControl("lblstatus"), Label).Text

    '        ddlStatus.SelectedValue = status

    '        '-------Added 13/Jun/2014 ---------'


    '        ' Dim ddl As DropDownList = DirectCast(sender, DropDownList)


    '        If ddlStatus.SelectedValue = "F" Then

    '            ddlStatus.ForeColor = System.Drawing.Color.Red
    '        End If
    '        If ddlStatus.SelectedValue = "P" Then

    '            ddlStatus.ForeColor = System.Drawing.Color.Blue
    '        End If
    '        If ddlStatus.SelectedValue = "V" Then

    '            ddlStatus.ForeColor = System.Drawing.Color.Green
    '        End If
    '    End If
    'End Sub

    'Protected Sub btnSaveStatus_Click(sender As Object, e As EventArgs) Handles btnSaveStatus.Click
    '    'If Session("AadhVerfyLock") <> "Y" Then

    '    '    objdl.VBShowMess("Please verify Aadhaar Status.You cannot lock application with Pending/Failed Aadhaar verification.")
    '    '    lbn_Aadhar.Focus()
    '    '    Exit Sub

    '    'End If
    '    'If txt_Aadhnum.Text.Length < 12 Then

    '    '    objdl.VBShowMess("Please enter proper 12 digit Aadhaar Card Number")
    '    '    txt_Aadhnum.Focus()

    '    '    Exit Sub
    '    'End If
    '    'If txt_Aadhnum.Text.StartsWith("0") Or txt_Aadhnum.Text.StartsWith("1") Then

    '    '    objdl.VBShowMess("Please enter valid Aadhaar Number.")
    '    '    txt_Aadhnum.Focus()

    '    '    Exit Sub
    '    'End If
    '    save()

    '    'message = "Physical Verification Details for this seatno. has been saved"
    '    'sb.Append("<script type = 'text/javascript'>")
    '    ''sb.Append("window.onload=function(){")
    '    'sb.Append("alert('")
    '    'sb.Append(message)
    '    'sb.Append("')")
    '    'sb.Append("</script>")
    '    'ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())


    '    objdl.VBShowMess("Datail Saved.")
    '    txt_seatno.Focus()
    '    bind()

    'End Sub
    Public Sub save()



        Try


            Dim NoOfRows As Integer = GVDocument.Rows.Count
            If NoOfRows = 0 Then
                Exit Sub
            End If

            For i = 0 To NoOfRows - 1
                'Dim did As String = CType(GVDocument.Row(i).FindControl("Doc_Id"), Text).Text
                Dim Did As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Value.ToString
                'Dim status As String = CType(GVDocument.Rows(i).FindControl("lblstatus"), Label).Text
                'Dim ddl As DropDownList = CType(GVDocument.Rows(i).FindControl("ddlStatus"), DropDownList)
                Dim txt_rem As TextBox = CType(GVDocument.Rows(i).FindControl("txt_remarks"), TextBox)
                'Dim status As String = ddl.SelectedValue
                'objdl.Update_DocStatus(strid, Did, status)
                objdl.Update_DocStatus_ren(Session("strid"), retdiff, Did, "V", Session("UserName"), "Pending" + txt_rem.Text)
            Next

            txt_seatno.Focus()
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
    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As String = CType(sender, LinkButton).CommandArgument
        Dim stid As String = Session("strid")


        Session("downloadfrom") = "Renewal"
        Dim downloader As New ViewScanDocumnet()
        downloader.DownloadDocument(HttpContext.Current, stid, id, Session("retdiff"))

    End Sub
    'Public Sub download(id1 As String)
    '    Try
    '        Dim id As String = id1
    '        Dim stid As String
    '        Dim f_name As String
    '        Dim contentType As String
    '        stid = Session("strid")
    '        Dim file As DataTable = objdl.Download_Doc_ren(stid, id, retdiff)

    '        If (file.Rows.Count > 0) Then

    '            Dim row As DataRow = file.Rows(0)


    '            'If (id = "PP" Or id = "SS") Then
    '            '    f_name = "File_" + id + ".jpeg"
    '            '    contentType = ".jpeg"
    '            'Else

    '            '    f_name = "File_" + id + ".pdf"
    '            '    contentType = ".pdf"
    '            'End If

    '            f_name = "File_" + id + file.Rows(0)("doc_ext").ToString()
    '            contentType = "." + file.Rows(0)("doc_ext").ToString()
    '            If IsDBNull(row("Document_data")) Then
    '                objdl.VBShowMess("File is not Uploaded Correctly")
    '                Exit Sub
    '            End If
    '            Dim data As [Byte]() = DirectCast(row("Document_data"), [Byte]())
    '            Session("Doc_Ext") = file.Rows(0)("doc_ext").ToString()
    '            Session("Doc") = data
    '            Session("img_enc") = data
    '            Dim queryString As String = "ViewDocument.aspx"
    '            Dim newWin As String = "var windowName = 'userConsole'; var popUp = window.open('ViewDocument.aspx', windowName, 'width=1000, height=700, left=24, top=24, scrollbars, resizable');if (popUp == null || typeof (popUp) == 'undefined') {alert('Please disable your pop-up blocker and click the Open link again.');}else {popUp.focus();}"

    '            Dim bol As Boolean

    '            Page.ClientScript.RegisterStartupScript(Me.GetType(), "alertscript", newWin, True)

    '            ' Send the file to the browser

    '            'Response.AddHeader("Content-type", contentType)
    '            ''to download file
    '            'Response.AddHeader("Content-Disposition", "attachment; filename=" & f_name)
    '            ''to download file
    '            '' Response.AppendHeader("Content-Disposition", "inline; filename=" & f_name)

    '            'Response.BinaryWrite(data)
    '            'Response.Flush()
    '            'Response.[End]()
    '        Else
    '            objdl.VBShowMess("Student has not Uploaded this Document")

    '        End If

    '    Catch ext As System.Threading.ThreadAbortException
    '    Catch ex As Exception
    '        Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
    '        Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
    '        ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
    '        Dim UserID = Session("strid")
    '        Dim PageName = Path.GetFileName(Request.Path)
    '        Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
    '        Dim Msg1 = _errMsg
    '        Dim EntryByIP_Address = Request.UserHostAddress
    '        Dim EntryByMAC_Address = getMacAddress()
    '        objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
    '        Session("Generr") = _errMsg
    '        Response.Redirect("./GenericErrorsPage.aspx")

    '    Finally
    '        'Dim conn As New SqlConnection
    '        'If Content.State = ConnectionState.Open Then
    '        '    conn.Close()
    '        'End If
    '        'GC.Collect()
    '    End Try
    'End Sub

    Protected Sub btnLock_Click(sender As Object, e As EventArgs) Handles btnLock.Click
        Try
            'If Session("AadhVerfyLock") <> "Y" Then

            '    objdl.VBShowMess("Please verify Aadhaar Status.You cannot lock application with Pending/Failed Aadhaar verification.")
            '    lbn_Aadhar.Focus()
            '    Exit Sub

            'End If




            'If txt_Aadhnum.Text.Length < 12 Then

            '    objdl.VBShowMess("Please enter proper 12 digit Aadhaar Card Number")
            '    txt_Aadhnum.Focus()

            '    Exit Sub
            'End If
            'If txt_Aadhnum.Text.StartsWith("0") Or txt_Aadhnum.Text.StartsWith("1") Then

            '    objdl.VBShowMess("Please enter valid Aadhaar Number.")
            '    txt_Aadhnum.Focus()

            '    Exit Sub
            'End If

            'For Each row As GridViewRow In GVDocument.Rows
            '    Dim ddl As DropDownList = TryCast(row.Cells(2).Controls(0).FindControl("ddlStatus"), DropDownList)
            '    Dim value As String = ddl.SelectedItem.Text
            '    If value = "Verification Pending" Then
            '        objdl.VBShowMess("Verification is still pending, You cannot lock application with Pending document.")
            '        Exit Sub
            '    ElseIf value = "Verification Failed" Then
            '        objdl.VBShowMess("Verification is still pending, You cannot lock application with failed document.")
            '        Exit Sub
            '    Else


            '    End If
            'Next


            Dim NoOfRows As Integer = GVDocument.Rows.Count
            If NoOfRows = 0 Then
                objdl.VBShowMess("Please upload Pending documents...")
                Exit Sub
            End If

            For i = 0 To NoOfRows - 1
                'Dim did As String = CType(GVDocument.Row(i).FindControl("Doc_Id"), Text).Text
                Dim Did As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Value.ToString
                'Dim status As String = CType(GVDocument.Rows(i).FindControl("lblstatus"), Label).Text
                'Dim ddl As DropDownList = CType(GVDocument.Rows(i).FindControl("ddlStatus"), DropDownList)
                'Dim txt_rem As TextBox = CType(GVDocument.Rows(i).FindControl("txt_remarks"), TextBox)
                'Dim status As String = ddl.SelectedValue
                'objdl.Update_DocStatus(strid, Did, status)
                objdl.Update_DocStatus_ren_pen(Session("strid"), retdiff, Did, "V", Session("UserName"), "Pending")
            Next

            txt_seatno.Focus()
            irtn = objdl.Lock_Application_ren_pen(Session("strid"), (Session("UserID")), retdiff, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            If irtn > 0 Then
                'message = "Physical Verification Details has been locked..."
                'sb.Append("<script type = 'text/javascript'>")

                'sb.Append("alert('")
                'sb.Append(message)
                'sb.Append("')")
                'sb.Append("</script>")
                'ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())
                '----------------------------------------------------------------------------
                'divDocVerification.Visible = False
                'divStudentDetails.Visible = False
                'div_btn.Visible = False
                objdl.VBShowMess("Physical Verification Details has been locked...")
                ' btnSaveStatus.Enabled = False
                'btnLock.Enabled = False

                Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                Dim msgString As New StringBuilder
                msgString.Append("Your MYSY Application is submitted successfully. You can check your application status by login into https://mysy.guj.nic.in/Frm_open_stat.aspx")
                cms_sec.sendersms_id(Session("MobileNo"), msgString.ToString(), "1407160767070233465", IPAddress, path)





                txt_seatno.Focus()
            Else
                objdl.VBShowMess("Error is occuring so not locked!!")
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
    Protected Sub ddlStatus_SelectedIndexChanged(sender As Object, e As EventArgs)


        Dim ddl As DropDownList = DirectCast(sender, DropDownList)


        If ddl.SelectedValue = "F" Then

            ddl.ForeColor = System.Drawing.Color.Red
        End If
        If ddl.SelectedValue = "P" Then

            ddl.ForeColor = System.Drawing.Color.Blue
        End If
        If ddl.SelectedValue = "V" Then

            ddl.ForeColor = System.Drawing.Color.Green
        End If
    End Sub

    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        If rbl_hrd.SelectedValue = 1 Then
            Panel_keybord.Visible = True
            pnl_barcode.Visible = False
            txt_seatno.Focus()
        Else
            Panel_keybord.Visible = False
            pnl_barcode.Visible = True
            txt_stid.Focus()
        End If
    End Sub

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        'Pnl_login.Visible = True
        'txt_seatno.Text = ""
        'txt_stid.Text = ""
        'txt_stid.Focus()
        'divStudentDetails.Visible = False
        'divDocVerification.Visible = False
        'divstudentrendetail.Visible = False
        'divAadhdata.Visible = False
        'div_btn.Visible = False
        'lbl_status.Text = "Pending"
        'lbl_status.ForeColor = Drawing.Color.Black

        Response.Redirect("Frm_Doc_Verification_Ren_pen.aspx")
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


    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
        If rbl_std.SelectedValue = "S" Then
            td_s1.Visible = False
            td_s2.Visible = False

            '===================04 oct 2015===================
            '   rbl_stream.SelectedValue = 2
            Dim item As New ListItem("(ssc)", 0)
            Me.rbl_stream.Items.Add(item)
            rbl_stream.SelectedValue = 0
            bind_board(ddl_board)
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
            '=================== diploma  15-3-2016 ===========================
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
    End Sub


    'Protected Sub lnk_btn_Click(sender As Object, e As EventArgs) Handles lnk_btn.Click
    '    txt_Aadhnum.Enabled = True
    '    txt_Aadhnum.Focus()

    'End Sub

    'Private Sub txt_Aadhnum_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_Aadhnum.Leave
    '    txt_Aadhnum.Enabled = False
    'End Sub


    'Protected Sub txt_Aadhnum_TextChanged(sender As Object, e As EventArgs) Handles txt_Aadhnum.TextChanged
    '    txt_Aadhnum.Enabled = False
    'End Sub

    ''Protected Sub btn_edit_Click(sender As Object, e As EventArgs) Handles btn_edit.Click

    ''    txt_Aadhnum.Enabled = True
    ''    txt_Aadhnum.Focus()

    ''End Sub


    'Protected Sub lbn_Aadhar_Click(sender As Object, e As EventArgs) Handles lbn_Aadhar.Click
    '    Dim aadhvery As String
    '    Try
    '        If txt_aadhname.Text = "" Then
    '            objdl.VBShowMess("Please enter Name as Aadhaar.")
    '            txt_aadhname.Focus()
    '            Exit Sub
    '        End If
    '        verify = New AadharVerifySJED
    '        lbl_status.Text = verify.verifyAadhar(txt_Aadhnum.Text.Trim, txt_aadhname.Text, lbl_gender.Text.ToString.Substring(0, 1).ToUpper)
    '        aadhvery = lbl_status.Text
    '        If lbl_status.Text = "y" Then
    '            lbl_status.Text = "Yes, Aadhaar Data is correct"
    '            lbl_status.ForeColor = Drawing.Color.Green
    '            aadhvery = "Y"
    '            Session("AadhVerfyLock") = "Y"
    '        ElseIf lbl_status.Text = "100" Then
    '            lbl_status.Text = "No, Aadhaar Data is incorrect"
    '            lbl_status.ForeColor = Drawing.Color.Red
    '            Session("AadhVerfyLock") = "N"
    '            Exit Sub
    '        ElseIf lbl_status.Text = "998" Then
    '            lbl_status.Text = "Invalid Aadhaar Number"
    '            lbl_status.ForeColor = Drawing.Color.Red
    '            Session("AadhVerfyLock") = "N"
    '            Exit Sub
    '        Else
    '            ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Aadhaar Service Not Available Due TO Code:" + lbl_status.Text + " Please Contact to Administrator Departmennt.')</script>")
    '            Exit Sub
    '        End If

    '        objent.StudentId = Session("strid")
    '        tcase = (StrConv(txt_aadhname.Text, VbStrConv.ProperCase))
    '        objent.Student = tcase
    '        objent.aadhar_no = txt_Aadhnum.Text
    '        objent.AadhVerfyLock = aadhvery
    '        objdl.insert_Aadh_name(objent, aadhvery)

    '    Catch ex As Exception
    '        ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Aadhaar Service Not Available')</script>")


    '    End Try


    'End Sub

    'Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
    '    Session("strid") = Session("strid")
    '    Session("appln") = "Renewal"
    '    Response.Redirect("~/frm_stu_docs.aspx")

    'End Sub

    'Protected Sub btn_prnt_Click(sender As Object, e As EventArgs) Handles btn_prnt.Click
    '    stid = Session("StudentId")
    '    ds4 = objdl.Loadyr(Session("StudentId"), "A_Get_Rmain_Yr")

    '    yeardata = "for " + ds4.Tables(0).Rows(0)("byear").ToString() + " (Year-" + ds4.Tables(0).Rows(0)("ID").ToString() + ")"


    '    'Try
    '    retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

    '    ' Session("StudentId1") = retdiff.ToString() + Session("StudentId").ToString()


    '    ReportViewer1.ShowParameterPrompts = False
    '    ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
    '    ReportViewer1.SizeToReportContent = True
    '    ReportViewer1.ShowRefreshButton = True
    '    ReportViewer1.ShowToolBar = True
    '    ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local

    '    Dim obj As New DBmanager
    '    ' Dim ds As New DataSet
    '    Dim sqlparam As SqlParameter
    '    Dim sqlparam1(1) As SqlParameter
    '    Dim sso_uname As String
    '    Dim sso_oname As String


    '    dss = objdl.get_ssodata_for_print_ren(stid, retdiff)




    '    sso_oname = dss.Tables(0).Rows(0)("Office_Name").ToString()
    '    sso_uname = dss.Tables(0).Rows(0)("Full_name").ToString()




    '    sqlparam = New SqlParameter("@StudentId", Session("StudentId"))
    '    sqlparam1(0) = New SqlParameter("@StudentId", Session("StudentId"))
    '    sqlparam1(1) = New SqlParameter("@renewalid", retdiff)
    '    ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A_ren", sqlparam)
    '    ds3 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Get_Rmain_Yr", sqlparam)
    '    '  ds5 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_Education_Select", sqlparam)
    '    ' ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_SP_ren_RPT_Enclosures", sqlparam1)
    '    ds2 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_yeardata_Select", sqlparam1)
    '    'ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "SP_RPT_Enclosures", sqlparam)
    '    If ds2.Tables(0).Rows.Count > 0 Then
    '        Lock = ds2.Tables(0).Rows(0)("DocVerfyLocked").ToString()
    '        If lock = "Y" Then
    '            Dim _Massembly As Assembly
    '            _Massembly = Assembly.GetExecutingAssembly()
    '            Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_Application_Receipt_renew.rdlc"))
    '            ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
    '            Dim objreportdata As New ReportDataSource("DS_ApplReceipt", ds.Tables(0))
    '            '    Dim objreportdata1 As New ReportDataSource("DS_Enclosures", ds1.Tables(0))
    '            Dim objreportdata2 As New ReportDataSource("DS_PrintRenewReport", ds2.Tables(0))
    '            Dim objreportdata3 As New ReportDataSource("ds_year", ds3.Tables(0))
    '            ' Dim objreportdata4 As New ReportDataSource("DS_fresh_select", ds5.Tables(0))
    '            ReportViewer1.LocalReport.DataSources.Add(objreportdata)
    '            ' ReportViewer1.LocalReport.DataSources.Add(objreportdata1)
    '            ReportViewer1.LocalReport.DataSources.Add(objreportdata2)
    '            ' ReportViewer1.LocalReport.DataSources.Add(objreportdata3)
    '            '  ReportViewer1.LocalReport.DataSources.Add(objreportdata4)
    '            Dim reportparametre As New ReportParameter("ReportParameter1", yeardata)
    '            ReportViewer1.LocalReport.SetParameters(reportparametre)
    '            Dim reportparametre2 As New ReportParameter("ReportParameter2", sso_oname)
    '            ReportViewer1.LocalReport.SetParameters(reportparametre2)
    '            Dim reportparametre3 As New ReportParameter("ReportParameter3", sso_uname)
    '            ReportViewer1.LocalReport.SetParameters(reportparametre3)
    '            Dim _Sassembly1 As Assembly
    '            _Sassembly1 = Assembly.GetExecutingAssembly()
    '            Dim subReport1 As New StreamReader(_Sassembly1.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
    '            ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport1)
    '            AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
    '            Session("AttachmentDS") = "SP_Barcode"

    '            '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'

    '            Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
    '            Dim streamids As String() = Nothing
    '            Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
    '            Dim format As String = "PDF"

    '            deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
    '            Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
    '            Response.Clear()

    '            If format = "PDF" Then
    '                Response.ContentType = "application/pdf"
    '                Response.AddHeader("Content-disposition", "filename=Report1.pdf")
    '                'ElseIf format = "Excel" Then
    '                '    Response.ContentType = "application/excel"
    '                '    Response.AddHeader("Content-disposition", "filename=Report.xls")
    '            End If

    '            Response.OutputStream.Write(bytes, 0, bytes.Length)
    '            Response.OutputStream.Flush()
    '            Response.OutputStream.Close()
    '            Response.Flush()
    '            Response.Close()

    '            ReportViewer1.LocalReport.Refresh()
    '            ' Catch ex As Exception
    '            ' Throw ex

    '            '  Finally
    '            'con.Close()

    '            ' End Try
    '        Else
    '            objdl.VBShowMess("Verification is not locked!!")
    '        End If


    '    End If
    '    'Below one line code is working'
    '    'ReportViewer1.LocalReport.ReportPath = "Rpt_PrintForm.rdlc"

    '    'Dim reportDSDetail As ReportDataSource
    '    'reportDSDetail = New ReportDataSource("DS_PrintReport", ds.Tables(0))
    '    '' ReportViewer1.LocalReport.SetParameters(RptParameters(0))

    '    'ReportViewer1.LocalReport.DataSources.Clear()
    '    'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)

    '    '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'

    'End Sub


    'Public Function GPBarcodeSubReportData(ByVal Barcode As String) As DataSet
    '    Dim dsBarcode = New DataSet
    '    dsBarcode.Tables.Add("Barcode")
    '    dsBarcode.Tables("Barcode").Columns.Add("Barcode", GetType(Byte()))
    '    dsBarcode.Tables("Barcode").Columns.Add("ApplicationNo", System.Type.GetType("System.String"))
    '    Dim drEntryPage As DataRow
    '    drEntryPage = dsBarcode.Tables("Barcode").NewRow()
    '    Dim temp As String

    '    temp = Barcode

    '    Dim sImage As System.Drawing.Image

    '    sImage = Zen.Barcode.BarcodeDrawFactory.Code128WithChecksum.Draw(temp, 30)
    '    Dim ms = New System.IO.MemoryStream()
    '    sImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
    '    drEntryPage("Barcode") = ms.ToArray()
    '    drEntryPage("ApplicationNo") = "Student ID : " & temp
    '    dsBarcode.Tables("Barcode").Rows.Add(drEntryPage)
    '    Return dsBarcode
    'End Function

    'Public Sub SubreportProcessingEventHandlerAttachment(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
    '    e.DataSources.Add(New ReportDataSource("BarcodeSelect", GPBarcodeSubReportData(Session("StudentId")).Tables("Barcode")))
    'End Sub





End Class