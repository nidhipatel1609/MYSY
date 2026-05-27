Imports System.Net.NetworkInformation
Imports System.IO

Public Class Frm_Renewal_Scan_document_oth
    Inherits System.Web.UI.Page
    Dim scan_mark As Byte()
    Dim flag As Int16 = 1
    Dim retval As Integer
    Dim extensionsave As String = ""
    Dim objdl As New Registration_DB
    Dim objupds As New UploadDocumentDB
    Dim ds, ds2, ds4 As New DataSet
    Dim objupdl As New UploadDocument
    Dim commandtext As String
    Dim v, strupr, strid As String
    Dim Msg, message As String
    Dim lock As String
    Dim retdiff As Integer
    Dim coun, apptype As Integer
    Dim cms_sec As New CMS_Security
    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserName") = "Aashish"
        'Session("UserID") = 120842
        'Session("Designation") = "Senior Technical Director"
        'Session("Designation") = "Help desk"
        'Session("DesignationID") = 1532
        'Session("StudentId") = "1H116B443887"

        If Session("strid") = Nothing Or Session("strid") = "" Then
            Response.Redirect("frm_stu_notice.aspx")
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
        Try

            Dim dsdocstoretype As DataSet
            dsdocstoretype = objdl.select_Mastercontrol_tbl()
            If dsdocstoretype.Tables(0).Rows.Count > 0 Then
                Session("storetype") = dsdocstoretype.Tables(0).Rows(0)("Doc_store_type").ToString()
            End If
            retdiff = Convert.ToInt32(Session("retdiff"))
            If Not IsPostBack Then
                '  bind_board(ddl_board)
                ' bind_year(ddl_yr)
                ' rbl_stream.SelectedValue = 1
                ' rbl_std.SelectedValue = "H"
                ' ddl_yr.SelectedValue = Year(Now())
                'retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
                'Session("retdiff") = retdiff

                '   pnl_barcode.Visible = True
                pnl_oth.Enabled = True

                strupr = Convert.ToInt32(Session("DesignationID"))
                GrdUpdl.DataSource = bindgrid()
                GrdUpdl.DataBind()
                biddoc_ddl_oth()
                Session("bypass_status") = "N"
                ds4 = objdl.Check_StuID_ren(Session("StudentId"), retdiff)
                If ds4.Tables(4).Rows(0)("bypass_status").Equals("Y") Then
                    tr.Visible = True
                    Session("bypass_status") = "Y"
                End If
                If ds4.Tables(0).Rows(0)("PendocVerfyLocked").Equals("Y") Then

                    DisableInputs(Page.Controls)
                    objdl.VBShowMess("Physical Document Verification for this StudentID has been completed")
                    pnl_oth.Enabled = False
                    ddl_Doc0.Items.Clear()
                    btn_updl_2.Visible = False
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


    'Public Sub DisableInputs(controls As ControlCollection, enable As Boolean)
    '    For Each c As Control In controls
    '        c.Enabled = enable
    '        DisableInputs(c.Controls, enable)
    '    Next
    'End Sub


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

            ElseIf TypeOf ctrl Is Panel Then
                DirectCast(ctrl, Panel).Enabled = False

            ElseIf TypeOf ctrl Is FileUpload Then
                DirectCast(ctrl, FileUpload).Enabled = False
            ElseIf TypeOf ctrl Is GridView Then

                DirectCast(ctrl, GridView).Enabled = False
            End If


            '  DisableInputs(ctrl.Controls)
            'btn_next.Enabled = True
            'btn_back.Enabled = True
        Next
    End Sub

    'Private Sub DisableControls(ByVal con As Control)
    '    For Each c As Control In con.Controls
    '        DisableControls(c)
    '    Next

    '    con.  = False
    'End Sub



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

    'Protected Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
    '    '  apptype = 1
    '    pnl_oth.Visible = True
    '    'If rbl_hrd.SelectedValue = 1 Then

    '    '    If txt_seatno.Text = "" Then
    '    '        message = "Enter the SeatNo First"
    '    '        objdl.VBShowMess(message)
    '    '        txt_seatno.Focus()
    '    '        Exit Sub
    '    '    End If
    '    ' strid = objdl.StudentId(ddl_board.SelectedValue, rbl_std.SelectedValue, rbl_stream.SelectedValue, ddl_yr.SelectedItem.Text, txt_seatno.Text)
    '    Session("strid") = strid
    '    retdiff = Convert.ToInt32(objdl.get_renew_year_diff(strid))
    '    Session("retdiff") = retdiff
    '    Session("StudentId") = strid


    '    retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
    '    ds = objdl.check_stu_stat(Session("StudentId"), retdiff, apptype)

    '    If ds.Tables(0).Rows.Count = 0 Then
    '        'objdl.VBShowMess("You have not registered. Please do the registration")

    '        'Response.Redirect("Frm_home.aspx")
    '        '    If Session("Master") = "Site" Then
    '        '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home.aspx';", True)
    '        '    Else
    '        '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home_renew.aspx';", True)
    '        '    End If


    '        'End If

    '        'If ds.Tables(0).Rows(0)("AppLocked").ToString() <> "Y" Then
    '        '    '  objdl.VBShowMess("You have not registered. Please do the registration")
    '        '    '  Response.Redirect("Frm_home.aspx")
    '        '    If Session("Master") = "Site" Then
    '        '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home.aspx';", True)
    '        '    Else
    '        '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home_renew.aspx';", True)
    '        '    End If
    '        'objdl.VBShowMess("You have not registered. Please do the registration")
    '        'Response.Redirect("Frm_home_renew.aspx")

    '        ' End If


    '        'If apptype = 0 Then
    '        '    lbl_apptype.Text = "Fresh"
    '        '    Session("Apptype") = "fresh"
    '        '    lbl_schyear.Text = ds.Tables(0).Rows(0)("sch_year").ToString()
    '        'Else
    '        '    lbl_apptype.Text = retdiff.ToString + "-Renewal"
    '        '    Session("Apptype") = "renewal"
    '        '    If ds.Tables(0).Rows(0)("renewal_yr_no").ToString() = "" Then
    '        '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home_renew.aspx';", True)
    '        '        'dv_studata.Visible = False
    '        '        Exit Sub
    '        '    End If


    '        '    lbl_schyear.Text = ds.Tables(0).Rows(0)("renewal_yr_no").ToString()
    '        'End If



    '        'bind_yr(ddl_ren_yr, Session("StudentId"))



    '        'lbl_stuname.Text = ds.Tables(0).Rows(0)("student").ToString()
    '        'lbl_hscseat.Text = ds.Tables(0).Rows(0)("HSCSeatNo").ToString()

    '        'lbl_dep.Text = ds.Tables(0).Rows(0)("CT_Name").ToString()



    '        'If ds.Tables(0).Rows(0)("phase_name").ToString() = "" Then
    '        '    lbl_phase.Text = "--"
    '        'Else
    '        '    lbl_phase.Text = ds.Tables(0).Rows(0)("phase_name").ToString()
    '        'End If





    '        If ds.Tables(0).Rows(0)("AppLocked").ToString() = "Y" Then
    '            ' lbl_locked.Text = "Done"
    '            ' lbl_locked.ForeColor = Drawing.Color.Green
    '        Else
    '            ' lbl_locked.Text = "Pending"
    '            ' lbl_locked.ForeColor = Drawing.Color.Red
    '        End If




    '        If ds.Tables(0).Rows(0)("DocVerfyLocked").ToString() = "Y" Then
    '            ' lbl_dockverlocked.Text = "Done"
    '            '  lbl_dockverlocked.ForeColor = Drawing.Color.Green
    '            ' lbl_help.Text = ds.Tables(0).Rows(0)("Office_Name").ToString()
    '            'lbl_co.Text = ds.Tables(0).Rows(0)("Full_name").ToString()
    '            ' ' lbl_mobile.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString()
    '        Else
    '            '  lbl_dockverlocked.Text = "Pending"
    '            ' lbl_dockverlocked.ForeColor = Drawing.Color.Red
    '            'lbl_help.Text = "--"
    '            ' lbl_co.Text = "--"
    '            ' lbl_mobile.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString()
    '        End If


    '        'If ds.Tables(0).Rows(0)("reconcile_flag").ToString() = "Y" Then
    '        '    lbl_kcg_rec.Text = "Done"
    '        '    lbl_kcg_rec.ForeColor = Drawing.Color.Green
    '        'Else
    '        '    lbl_kcg_rec.Text = "Pending"
    '        '    lbl_kcg_rec.ForeColor = Drawing.Color.Red
    '        'End If


    '        'If ds.Tables(0).Rows(0)("appstatus").ToString() = "A" And ds.Tables(0).Rows(0)("kcg_status").ToString() = "Y" Then
    '        '    lbl_pen_reg.Text = "Done"
    '        '    lbl_pen_reg.ForeColor = Drawing.Color.Green

    '        'ElseIf ds.Tables(0).Rows(0)("appstatus").ToString() = "P" Then
    '        '    'lbl_pen_reg.Text = "Pending"
    '        '    'lbl_pen_reg.ForeColor = Drawing.Color.Red
    '        '    'ds2 = objdl.get_pen_reason(1, ds.Tables(0).Rows(0)("penreason"))
    '        '    'lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
    '        '    If ds.Tables(0).Rows(0)("remarks").ToString() = "" Then
    '        '        '  lbl_remarks.Text = "--"
    '        '    Else
    '        '        ' lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
    '        '    End If

    '        '    ' rw_pen_reg.Visible = True
    '        '    ' rw_remarks.Visible = True
    '        'ElseIf ds.Tables(0).Rows(0)("appstatus").ToString() = "R" Then
    '        '    ' lbl_pen_reg.Text = "Rejected"
    '        '    ' lbl_pen_reg.ForeColor = Drawing.Color.Red
    '        '    ds2 = objdl.get_pen_reason(2, ds.Tables(0).Rows(0)("penreason"))
    '        '    ' lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
    '        '    If ds.Tables(0).Rows(0)("remarks").ToString() = "" Then
    '        '        lbl_remarks.Text = "--"
    '        '    Else
    '        '        lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
    '        '    End If
    '        '    rw_pen_reg.Visible = True
    '        '    rw_remarks.Visible = True
    '        'Else
    '        '    lbl_pen_reg.Text = "--"
    '        '    lbl_pen_reg.ForeColor = Drawing.Color.Red
    '        '    'ds2 = objdl.get_pen_reason(1, ds.Tables(0).Rows(0)("penreason"))
    '        '    'lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
    '        '    'lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
    '        '    'rw_pen_reg.Visible = True
    '        '    'rw_remarks.Visible = True
    '        'End If

    '        'If ds.Tables(0).Rows(0)("Bank_list_dt").ToString() = "" Then
    '        '    lbl_sahay_disburshed.Text = "Pending"
    '        '    lbl_sahay_disburshed.ForeColor = Drawing.Color.Red
    '        'Else
    '        '    lbl_sahay_disburshed.Text = "Done"
    '        '    lbl_sahay_disburshed.ForeColor = Drawing.Color.Green
    '        'End If



    '        GrdUpdl.DataSource = bindgrid()
    '        GrdUpdl.DataBind()
    '        biddoc_ddl_oth()

    '    Else
    '        '---Added 18/Jun/2014  - Standard added---'

    '        '---Added 18/Jun/2014  - Standard added---'



    '        'If txt_stid.Text = "" Then
    '        '    message = "Kindly use the barcode reader device to get Student details"
    '        '    objdl.VBShowMess(message)
    '        '    Exit Sub
    '        'Else


    '        '  strid = txt_stid.Text
    '        Session("strid") = strid
    '        'strid = UCase(strid)
    '        'Dim s As String = strid
    '        'Dim words As String() = s.Split(New Char() {"H"c})
    '        'If words(0).Length > 1 Then
    '        '    strid = strid.Substring(1)
    '        'End If
    '        retdiff = Convert.ToInt32(objdl.get_renew_year_diff(strid))
    '        Session("retdiff") = retdiff
    '        Session("StudentId") = strid

    '        retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
    '        ' ds = objdl.check_stu_stat(Session("StudentId"), retdiff, apptype)

    '        ' If ds.Tables(0).Rows.Count = 0 Then
    '        'objdl.VBShowMess("You have not registered. Please do the registration")

    '        'Response.Redirect("Frm_home.aspx")
    '        '    If Session("Master") = "Site" Then
    '        '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home.aspx';", True)
    '        '    Else
    '        '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home_renew.aspx';", True)
    '        '    End If


    '        'End If

    '        If ds.Tables(0).Rows(0)("AppLocked").ToString() <> "Y" Then
    '            '  objdl.VBShowMess("You have not registered. Please do the registration")
    '            '  Response.Redirect("Frm_home.aspx")

    '            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='frm_stu_notice.aspx';", True)

    '        End If
    '        'objdl.VBShowMess("You have not registered. Please do the registration")
    '        'Response.Redirect("Frm_home_renew.aspx")




    '        'If apptype = 0 Then
    '        '    lbl_apptype.Text = "Fresh"
    '        '    Session("Apptype") = "fresh"
    '        '    lbl_schyear.Text = ds.Tables(0).Rows(0)("sch_year").ToString()
    '        'Else
    '        '    lbl_apptype.Text = retdiff.ToString + "-Renewal"
    '        '    Session("Apptype") = "renewal"
    '        '    If ds.Tables(0).Rows(0)("renewal_yr_no").ToString() = "" Then
    '        '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You have not registered. Please do the registration');window.location='Frm_home_renew.aspx';", True)
    '        '        'dv_studata.Visible = False
    '        '        Exit Sub
    '        '    End If


    '        '    lbl_schyear.Text = ds.Tables(0).Rows(0)("renewal_yr_no").ToString()
    '        'End If



    '        'bind_yr(ddl_ren_yr, Session("StudentId"))



    '        'lbl_stuname.Text = ds.Tables(0).Rows(0)("student").ToString()
    '        '     lbl_hscseat.Text = ds.Tables(0).Rows(0)("HSCSeatNo").ToString()

    '        '  lbl_dep.Text = ds.Tables(0).Rows(0)("CT_Name").ToString()



    '        '  If ds.Tables(0).Rows(0)("phase_name").ToString() = "" Then
    '        'lbl_phase.Text = "--"
    '        ' Else
    '        'lbl_phase.Text = ds.Tables(0).Rows(0)("phase_name").ToString()
    '        ' End If





    '        'If ds.Tables(0).Rows(0)("AppLocked").ToString() = "Y" Then
    '        'lbl_locked.Text = "Done"
    '        ' lbl_locked.ForeColor = Drawing.Color.Green
    '        ' Else
    '        ' lbl_locked.Text = "Pending"
    '        ' lbl_locked.ForeColor = Drawing.Color.Red
    '        ' End If




    '        '   If ds.Tables(0).Rows(0)("DocVerfyLocked").ToString() = "Y" Then
    '        'lbl_dockverlocked.Text = "Done"
    '        '  lbl_dockverlocked.ForeColor = Drawing.Color.Green
    '        ' lbl_help.Text = ds.Tables(0).Rows(0)("Office_Name").ToString()
    '        ' lbl_co.Text = ds.Tables(0).Rows(0)("Full_name").ToString()
    '        ' lbl_mobile.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString()
    '        '  Else
    '        '  lbl_dockverlocked.Text = "Pending"
    '        '  lbl_dockverlocked.ForeColor = Drawing.Color.Red
    '        ' lbl_help.Text = "--"
    '        ' lbl_co.Text = "--"
    '        ' lbl_mobile.Text = ds.Tables(0).Rows(0)("Mobile_no").ToString()
    '        'End If


    '        'If ds.Tables(0).Rows(0)("reconcile_flag").ToString() = "Y" Then
    '        '    lbl_kcg_rec.Text = "Done"
    '        '    lbl_kcg_rec.ForeColor = Drawing.Color.Green
    '        'Else
    '        '    lbl_kcg_rec.Text = "Pending"
    '        '    lbl_kcg_rec.ForeColor = Drawing.Color.Red
    '        'End If


    '        'If ds.Tables(0).Rows(0)("appstatus").ToString() = "A" And ds.Tables(0).Rows(0)("kcg_status").ToString() = "Y" Then
    '        'lbl_pen_reg.Text = "Done"
    '        '  lbl_pen_reg.ForeColor = Drawing.Color.Green

    '        '   ElseIf ds.Tables(0).Rows(0)("appstatus").ToString() = "P" Then
    '        '  lbl_pen_reg.Text = "Pending"
    '        '  lbl_pen_reg.ForeColor = Drawing.Color.Red
    '        ' ds2 = objdl.get_pen_reason(1, ds.Tables(0).Rows(0)("penreason"))
    '        '  lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
    '        ' If ds.Tables(0).Rows(0)("remarks").ToString() = "" Then
    '        'lbl_remarks.Text = "--"
    '        ' Else
    '        'lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
    '        ' End If

    '        '    rw_pen_reg.Visible = True
    '        '  rw_remarks.Visible = True
    '        ''   ElseIf ds.Tables(0).Rows(0)("appstatus").ToString() = "R" Then
    '        '  lbl_pen_reg.Text = "Rejected"
    '        '  lbl_pen_reg.ForeColor = Drawing.Color.Red
    '        '  ds2 = objdl.get_pen_reason(2, ds.Tables(0).Rows(0)("penreason"))
    '        'lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
    '        '  If ds.Tables(0).Rows(0)("remarks").ToString() = "" Then
    '        'lbl_remarks.Text = "--"
    '        ' Else
    '        ' lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
    '        'End If
    '        'rw_pen_reg.Visible = True
    '        '    rw_remarks.Visible = True
    '        '   Else
    '        '   lbl_pen_reg.Text = "--"
    '        '  lbl_pen_reg.ForeColor = Drawing.Color.Red
    '        'ds2 = objdl.get_pen_reason(1, ds.Tables(0).Rows(0)("penreason"))
    '        'lbl_reas.Text = ds2.Tables(0).Rows(0)("Reason").ToString()
    '        'lbl_remarks.Text = ds.Tables(0).Rows(0)("remarks").ToString()
    '        'rw_pen_reg.Visible = True
    '        'rw_remarks.Visible = True
    '        'End If

    '        'If ds.Tables(0).Rows(0)("Bank_list_dt").ToString() = "" Then
    '        '    lbl_sahay_disburshed.Text = "Pending"
    '        '    lbl_sahay_disburshed.ForeColor = Drawing.Color.Red
    '        'Else
    '        '    lbl_sahay_disburshed.Text = "Done"
    '        '    lbl_sahay_disburshed.ForeColor = Drawing.Color.Green
    '        'End If

    '        GrdUpdl.DataSource = bindgrid()
    '        GrdUpdl.DataBind()
    '        biddoc_ddl_oth()
    '    End If







    'End Sub

    'Public Sub biddoc_ddl()
    '    Dim commandtext As String = "A_select_Req_Doc_Ren"
    '    ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), retdiff)
    '    If ds.Tables(0).Rows.Count > 0 Then
    '        commandtext = "A_Bind_Req_Doc_Ren"
    '        Dim ds_doc As New DataSet
    '        ds_doc = objupds.Bind_ddldoc_lock_Ren(ds.Tables(0).Rows(0)("Remain_Document").ToString, commandtext, Session("StudentId"), retdiff)
    '        ddl_Doc.DataSource = ds_doc.Tables(1)
    '        ddl_Doc.DataTextField = "Doc_Name"
    '        ddl_Doc.DataValueField = "Doc_Id"
    '        ddl_Doc.DataBind()
    '        ddl_Doc.Items.Insert(0, New ListItem("--Select--", "0"))
    '    Else
    '        Msg = "First Fill The Renewal Form Before Uploading Document"
    '        objdl.VBShowMess(Msg)
    '        Session("Msg") = Msg
    '        Response.Redirect("frm_stu_Renewal.aspx")

    '        'Page.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('First Fill The Application Form Before Uploading Document')</script>")
    '    End If


    'End Sub

    Public Sub biddoc_ddl_oth()
        Try
            Dim commandtext As String = "A_select_Req_Doc_Ren"
            ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), Session("retdiff"))
            If ds.Tables(0).Rows.Count > 0 Then
                commandtext = "A_Bind_Req_Doc_Ren"
                Dim ds_doc As New DataSet
                ds_doc = objupds.Bind_ddldoc_lock_Ren(ds.Tables(1).Rows(0)("Req_Document").ToString, commandtext, Session("StudentId"), Session("retdiff"))
                ddl_Doc0.DataSource = ds_doc.Tables(0)
                ddl_Doc0.DataTextField = "Doc_Name"
                ddl_Doc0.DataValueField = "Doc_Id"
                ddl_Doc0.DataBind()
                ddl_Doc0.Items.Insert(0, New ListItem("--Select--", "0"))
                ddl_Doc0.Items.Insert(ddl_Doc0.Items.Count, New ListItem("Other", "OT"))

                '---=========================================================
                'ddl_Doc0.Items.Insert(0, New ListItem("--Select--", "0"))
                'ddl_Doc0.Items.Insert(ddl_Doc0.Items.Count, New ListItem("Other", "OT"))
                'ddl_Doc0.Items.Insert(ddl_Doc0.Items.Count, New ListItem("Income Tax Return Form for F.Y. respective to renewal year", "IA"))
            Else
                'Msg = "First Fill The Renewal Form Before Uploading Document"
                'objdl.VBShowMess(Msg)
                'Session("Msg") = Msg
                'Response.Redirect("frm_stu_Renewal.aspx")
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Your application is not verified.');window.location='Frm_Renewal_Scan_document_oth.aspx';", True)
                'Page.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('First Fill The Application Form Before Uploading Document')</script>")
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


    Public Function READ_File(ByVal control As FileUpload) As Byte()

        Try
            If control.HasFile Then
                Dim FILE_EXT As String
                Dim pathstring As String = control.FileName
                'Dim extension As String = "PDF,JPEG,JPG,JPE,BMP"
                Dim extension As String = "JPEG,JPG,PDF"
                Dim MimeType As String = control.PostedFile.ContentType.ToLower()
                FILE_EXT = System.IO.Path.GetExtension(control.FileName)
                FILE_EXT = FILE_EXT.ToLower
                extensionsave = System.IO.Path.GetExtension(control.FileName)
                If pathstring.Length > 0 Then
                    ' Dim DocSize As Integer = 1 '1024 KB'1048576(1024*1024)

                    'If ((control.PostedFile.ContentLength) / 1024) > 3000 Then  ' 1048576

                    '    Msg = "You Document size should not exceed more than 3MB, Please try with resized document."
                    '    objdl.VBShowMess(Msg)
                    '    'ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
                    '    flag = 0
                    '    Return Nothing
                    '    'ElseIf ddl_Doc.SelectedValue = "PP" Or ddl_Doc.SelectedValue = "SS" Then
                    '    '    If (control.PostedFile.ContentLength) > (1024 * 15) Then

                    '    '        Dim Msg As String = "You Document size should not exceed more than 15kB, Please try with resized document."
                    '    '        objdl.VBShowMess(Msg)
                    '    '        flag = 0
                    '    '        Return Nothing
                    '    '    End If

                    'End If

                    If Not (MimeType = "image/jpg" Or MimeType = "image/jpeg" Or MimeType = "application/pdf") Then
                        Msg = "Only jpg/jpeg/pdf Files can be Uploaded for this document."
                        objdl.VBShowMess(Msg)
                        flag = 0
                        Return Nothing
                    End If
                    If (MimeType = "image/jpg" Or MimeType = "image/jpeg") Then
                        If ((control.PostedFile.ContentLength) / 1024) > 512 Then  ' 1048576
                            Msg = "Your JPEG/JPG Document size should not exceed more than 500KB, Please try with resized document."
                            objdl.VBShowMess(Msg)
                            'ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
                            flag = 0
                            Return Nothing

                        End If
                    End If
                    If (MimeType = "application/pdf") Then
                        If ((control.PostedFile.ContentLength) / 1024) > 1000 Then  ' 1048576
                            Msg = "Your PDF Document size should not exceed more than 1MB, Please try with resized document."
                            objdl.VBShowMess(Msg)
                            'ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
                            flag = 0
                            Return Nothing
                        End If
                    End If

                    '--------------------------------------------------------------mimetype checking ------------------------------------------
                    'Dim imageBytes(control.PostedFile.InputStream.Length) As Byte
                    'control.PostedFile.InputStream.Read(imageBytes, 0, imageBytes.Length)

                    'Dim obj As New MimeTypeCheckClass
                    'Dim MIMEType_Actual As String
                    'MIMEType_Actual = obj.GetMimeType(imageBytes).Split("/")(1).ToLower()
                    'Select Case MIMEType_Actual
                    '    Case "jpg", "jpeg", "jpe"
                    '    Case Else
                    '        ' Page.ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('InValid File.')</script>")
                    '        Msg = "Only jpg/jpeg Files can be Uploaded."
                    '        objdl.VBShowMess(Msg)
                    '        flag = 0
                    '        Return Nothing
                    '        Exit Function

                    'End Select
                    '--------------------------------------------------------------mimetype checking ------------------------------------------


                    Dim index As Integer = pathstring.LastIndexOf(".")
                    Dim length As Integer = pathstring.Length - index - 1
                    Dim fileformat As String = pathstring.Substring(index + 1, length)
                    If Not extension.Contains(fileformat.ToUpper) Then
                        Msg = "Only jpeg/jpg or pdf Files can be Uploaded."
                        objdl.VBShowMess(Msg)
                        'ClientScript.RegisterStartupScript(Me.GetType(), "FormatMsg", "<script>alert('Only pdf,jpeg,jpg Files can be Uploaded.');</script>")
                        flag = 0
                        Return Nothing
                    End If
                    If (FILE_EXT = ".jpeg" Or FILE_EXT = ".jpg") Then
                        Try
                            If Not control.PostedFile Is Nothing Then
                                If (control.PostedFile.ContentLength > 0) Then
                                    Dim objHttpPostedFile As HttpPostedFile = control.PostedFile
                                    Dim intcontentlength As Integer = objHttpPostedFile.ContentLength
                                    Dim bytImage(intcontentlength) As Byte
                                    objHttpPostedFile.InputStream.Read(bytImage, 0, intcontentlength)

                                    Return bytImage

                                Else
                                    flag = 0
                                    Return Nothing


                                End If
                            Else
                                flag = 0
                                Return Nothing

                            End If
                        Catch ex As Exception
                            Msg = ex.Message.ToString()
                            objdl.VBShowMess(Msg)
                            'ClientScript.RegisterStartupScript(Me.GetType(), "Message", String.Format("<script>alert('{0}')</script>", ex.Message.ToString()))
                            flag = 0
                            Return Nothing

                        End Try
                    ElseIf (FILE_EXT = ".pdf") Then
                        Try
                            If Not control.PostedFile Is Nothing Then
                                If (control.PostedFile.ContentLength > 0) Then
                                    Dim objHttpPostedFile As HttpPostedFile = control.PostedFile
                                    Dim intcontentlength As Integer = objHttpPostedFile.ContentLength
                                    Dim bytImage(intcontentlength) As Byte
                                    objHttpPostedFile.InputStream.Read(bytImage, 0, intcontentlength)

                                    Return bytImage

                                Else
                                    flag = 0
                                    Return Nothing


                                End If
                            Else
                                flag = 0
                                Return Nothing

                            End If
                        Catch ex As Exception
                            Msg = ex.Message.ToString()
                            objdl.VBShowMess(Msg)
                            'ClientScript.RegisterStartupScript(Me.GetType(), "Message", String.Format("<script>alert('{0}')</script>", ex.Message.ToString()))
                            flag = 0
                            Return Nothing

                        End Try
                    Else
                        Msg = "Only jpg/jpeg files allowed!."
                        objdl.VBShowMess(Msg)
                        flag = 0
                        Return Nothing

                    End If
                    'Msg = "Only  jpg files allowed!."
                    'objdl.VBShowMess(Msg)
                    'flag = 0
                    'Return Nothing

                    'End If
                    'Else
                    flag = 0
                    Return Nothing

                End If
            Else
                Msg = "you have not specified a file."
                objdl.VBShowMess(Msg)
                ClientScript.RegisterStartupScript(Me.GetType(), "Message", "<script>alert('you have not specified a file.')</script>")
                flag = 0
                Return Nothing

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

    End Function
    'Public Function READ_File_pdf(ByVal control As FileUpload) As Byte()

    '    Try
    '        If control.HasFile Then
    '            Dim FILE_EXT As String
    '            Dim pathstring As String = control.FileName
    '            Dim extension As String = "PDF,JPEG,JPG,JPE,BMP"
    '            Dim MimeType As String = control.PostedFile.ContentType.ToLower()
    '            FILE_EXT = System.IO.Path.GetExtension(control.FileName)

    '            If pathstring.Length > 0 Then
    '                ' Dim DocSize As Integer = 1 '1024 KB'1048576(1024*1024)

    '                If ((control.PostedFile.ContentLength) / 1024) > 512 Then  ' 1048576

    '                    Msg = "You Document size should not exceed more than 500KB, Please try with resized document."
    '                    objdl.VBShowMess(Msg)
    '                    'ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
    '                    flag = 0
    '                    Return Nothing
    '                    'ElseIf ddl_Doc.SelectedValue = "PP" Or ddl_Doc.SelectedValue = "SS" Then
    '                    '    If (control.PostedFile.ContentLength) > (1024 * 15) Then

    '                    '        Dim Msg As String = "You Document size should not exceed more than 15kB, Please try with resized document."
    '                    '        objdl.VBShowMess(Msg)
    '                    '        flag = 0
    '                    '        Return Nothing
    '                    '    End If

    '                End If

    '                If Not (MimeType = "application/pdf") Then
    '                    Msg = "Only pdf Files can be Uploaded."
    '                    objdl.VBShowMess(Msg)
    '                    flag = 0
    '                    Return Nothing
    '                End If
    '                Dim index As Integer = pathstring.LastIndexOf(".")
    '                Dim length As Integer = pathstring.Length - index - 1
    '                Dim fileformat As String = pathstring.Substring(index + 1, length)
    '                If Not extension.Contains(fileformat.ToUpper) Then
    '                    Msg = "Only pdf Files can be Uploaded."
    '                    objdl.VBShowMess(Msg)
    '                    'ClientScript.RegisterStartupScript(Me.GetType(), "FormatMsg", "<script>alert('Only pdf,jpeg,jpg Files can be Uploaded.');</script>")
    '                    flag = 0
    '                    Return Nothing
    '                End If
    '                If (FILE_EXT = ".pdf") Then
    '                    Try
    '                        If Not control.PostedFile Is Nothing Then
    '                            If (control.PostedFile.ContentLength > 0) Then
    '                                Dim objHttpPostedFile As HttpPostedFile = control.PostedFile
    '                                Dim intcontentlength As Integer = objHttpPostedFile.ContentLength
    '                                Dim bytImage(intcontentlength) As Byte
    '                                objHttpPostedFile.InputStream.Read(bytImage, 0, intcontentlength)

    '                                Return bytImage

    '                            Else
    '                                flag = 0
    '                                Return Nothing


    '                            End If
    '                        Else
    '                            flag = 0
    '                            Return Nothing

    '                        End If
    '                    Catch ex As Exception
    '                        Msg = ex.Message.ToString()
    '                        objdl.VBShowMess(Msg)
    '                        'ClientScript.RegisterStartupScript(Me.GetType(), "Message", String.Format("<script>alert('{0}')</script>", ex.Message.ToString()))
    '                        flag = 0
    '                        Return Nothing

    '                    End Try
    '                Else
    '                    Msg = "Only  pdf files allowed!."
    '                    objdl.VBShowMess(Msg)
    '                    flag = 0
    '                    Return Nothing

    '                End If
    '            Else
    '                flag = 0
    '                Return Nothing

    '            End If
    '        Else
    '            Msg = "you have not specified a file."
    '            objdl.VBShowMess(Msg)
    '            ClientScript.RegisterStartupScript(Me.GetType(), "Message", "<script>alert('you have not specified a file.')</script>")
    '            flag = 0
    '            Return Nothing

    '        End If

    '    Catch ex As Exception
    '        Msg = "Cannot read from file."
    '        objdl.VBShowMess(Msg)
    '        'ClientScript.RegisterStartupScript(Me.GetType(), "Message", "<script>alert('Cannot read from file.')</script>")
    '        flag = 0
    '        Return Nothing

    '    End Try

    'End Function

    'Protected Sub btn_updl_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btn_updl.Click
    '    Dim isPageRefresh As Boolean = False
    '    If Session("CheckRefresh") Is Nothing Or Session("CheckRefresh") Is Nothing Then
    '        isPageRefresh = True
    '    ElseIf Session("CheckRefresh").ToString() <> Session("CheckRefresh").ToString() Then
    '        isPageRefresh = True
    '    End If
    '    If isPageRefresh = False Then
    '        Dim iRetVal As Long
    '        Dim remaindoc As String = ""

    '        commandtext = "A_Select_Scan_Document_Ren"
    '        ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), retdiff)
    '        If ds.Tables(0).Rows.Count > 0 Then


    '        Else

    '        End If
    '        'objupdl.studentid = Session("StudentId")
    '        'objupdl.renewalid = retdiff
    '        ' retval = objupds.Insert_Document_Ren(objupdl)


    '        'If (ddl_Doc.SelectedValue = "PP" Or ddl_Doc.SelectedValue = "SS") Then
    '        '    scan_mark = Nothing
    '        '    scan_mark = READ_File_pdf(FileUpload1)


    '        'Else
    '        scan_mark = Nothing
    '        scan_mark = READ_File(FileUpload1)
    '        'End If
    '        objupdl.renewalid = retdiff
    '        objupdl.studentid = Session("StudentId")

    '        'If ddl_Doc.SelectedValue <> "0" Then
    '        '    objupdl.Doc_id = ddl_Doc.SelectedValue
    '        'Else
    '        '    objdl.VBShowMess("Please select Document from list")

    '        'End If



    '        objupdl.Documentdata = scan_mark
    '        objupdl.Certi_No = txt_certiNo.Text
    '        objupdl.doc_ext = extensionsave
    '        iRetVal = objupds.update_DOcument_Ren(objupdl)
    '        If iRetVal = 1 Then
    '            ddl_Doc.Items.RemoveAt(ddl_Doc.SelectedIndex)
    '            ddl_Doc.ClearSelection()
    '            ddl_Doc.SelectedValue = 0
    '            lbl_no.Visible = False
    '            txt_certiNo.Visible = False


    '        End If

    '        remaindoc = ""

    '        For i As Integer = 1 To ddl_Doc.Items.Count - 1

    '            If remaindoc = "" Then
    '                remaindoc = ddl_Doc.Items(i).Value
    '            Else
    '                remaindoc += "," + ddl_Doc.Items(i).Value
    '            End If
    '        Next

    '        iRetVal = objupds.update_remaindoc_ren(Session("StudentId"), remaindoc, retdiff)

    '        bindgrid()
    '        GrdUpdl.DataSource = ds.Tables(0)
    '        GrdUpdl.DataBind()
    '        ddl_Doc.SelectedValue = 0

    '        'This is not page refresh
    '        isPageRefresh = True
    '    End If



    'End Sub



    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As String = CType(sender, LinkButton).CommandArgument



        download(id)
    End Sub
    Public Sub download(id1 As String)
        Try
            Dim id As String = id1
            Dim f_name As String
            Dim contentType As String
            Dim stid As String
            stid = Session("StudentId")
            Dim file As DataTable = GetAFile_Dnld_stock(stid, id)
            Dim row As DataRow = file.Rows(0)
            If (id = "PP" Or id = "SS") Then
                f_name = "File_" + id + ".jpg"
                contentType = ".jpg"
            Else

                f_name = "File_" + id + ".Pdf"
                contentType = ".pdf"
            End If
            f_name = "File_" + id + file.Rows(0)("doc_ext").ToString()
            Dim data As [Byte]() = DirectCast(row("Document_data"), [Byte]())
            Session("Doc_Ext") = file.Rows(0)("doc_ext").ToString()
            Session("Doc") = data
            Session("img_enc") = data
            Dim queryString As String = "ViewDocument.aspx"
            Dim newWin As String = "var windowName = 'userConsole'; var popUp = window.open('ViewDocument.aspx', windowName, 'width=1000, height=700, left=24, top=24, scrollbars, resizable');if (popUp == null || typeof (popUp) == 'undefined') {alert('Please disable your pop-up blocker and click the Open link again.');}else {popUp.focus();}"

            Dim bol As Boolean

            Page.ClientScript.RegisterStartupScript(Me.GetType(), "alertscript", newWin, True)
            'Response.AddHeader("Content-type", contentType)
            ''to download file
            'Response.AddHeader("Content-Disposition", "attachment; filename=" & f_name)
            ''to download file
            ''Response.AppendHeader("Content-Disposition", "inline; filename=" & f_name)

            'Response.BinaryWrite(data)
            'Response.Flush()
            'Response.[End]()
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
    Public Shadows Function GetAFile_Dnld_stock(stid As String, Doc_Id As String) As DataTable
        Try
            Dim file As New DataTable()
            file = objupds.Download_Doc_ren(stid, Doc_Id, retdiff)
            Return file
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

    Public Function bindgrid()
        Try
            commandtext = "A_Bind_Doc_Grid_Ren_pen"
            ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), retdiff)
            Return ds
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

    Protected Sub GrdUpdl_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GrdUpdl.RowDeleting
        Try
            Dim row As GridViewRow = DirectCast(GrdUpdl.Rows(e.RowIndex), GridViewRow)
            Dim docid1 As Label = DirectCast(row.FindControl("lbldocid"), Label)
            Dim docid As String = docid1.Text
            Dim stdid As String = GrdUpdl.DataKeys(GrdUpdl.Rows(e.RowIndex).RowIndex).Value.ToString
            objupds.deletedocren(stdid, docid, retdiff, 0, "", 0, 0)
            GrdUpdl.DataSource = bindgrid()
            GrdUpdl.DataBind()
            ' biddoc_ddl()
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

    'Protected Sub ddl_Doc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_Doc.SelectedIndexChanged
    '    v = ddl_Doc.SelectedValue
    '    If ddl_Doc.SelectedValue = "CC" Or ddl_Doc.SelectedValue = "IC" Then
    '        lbl_no.Visible = True
    '        txt_certiNo.Visible = True
    '    Else
    '        lbl_no.Visible = False
    '        txt_certiNo.Visible = False
    '    End If
    'End Sub

    'Protected Sub btn_updl_PreRender(sender As Object, e As EventArgs) Handles btn_updl.PreRender
    '    Session("CheckRefresh") = Session("CheckRefresh")
    'End Sub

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






    'Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
    '    Response.Redirect("frm_stu_Renewal.aspx")
    'End Sub

    'Protected Sub btn_next_Click(sender As Object, e As EventArgs) Handles btn_next.Click
    '    Response.Redirect("Frm_Lock_application_ren.aspx")
    'End Sub

    Protected Sub btn_updl_2_Click(sender As Object, e As EventArgs) Handles btn_updl_2.Click
        Try
            'Dim isPageRefresh As Boolean = False
            'If Session("CheckRefresh") Is Nothing Or Session("CheckRefresh") Is Nothing Then
            '    isPageRefresh = True
            'ElseIf Session("CheckRefresh").ToString() <> Session("CheckRefresh").ToString() Then
            '    isPageRefresh = True
            'End If
            'If isPageRefresh = False Then

            '    Dim remaindoc As String = ""

            If ddl_Doc0.SelectedValue = "0" Then
                objdl.VBShowMess("Please select Pending Document")
                ddl_Doc0.Focus()
                Exit Sub
            End If



            'commandtext = "A_Select_Scan_Document_Ren"
            'ds = objupds.SelectReq_Doc_Ren(commandtext, Session("StudentId"), retdiff)
            '    If ds.Tables(0).Rows.Count > 0 Then


            '    Else
            '        objupdl.studentid = Session("StudentId")
            '        retval = objupds.Insert_Document(objupdl)

            'End If
            'If (ddl_Doc.SelectedValue = "PP" Or ddl_Doc.SelectedValue = "SS") Then
            '    scan_mark = Nothing
            '    scan_mark = READ_File(FileUpload1)
            'Else





            Dim iRetVal As Long
            Dim ds2 As DataSet
            scan_mark = Nothing
            scan_mark = READ_File(FileUpload2)
            'End If

            If flag = 0 Then
                '  objdl.VBShowMess("Only jpg/jpeg Files can be Uploaded.")
                Exit Sub
            Else


            End If
            objupdl.studentid = Session("StudentId")
            objupdl.renewalid = retdiff

            'If ddl_Doc.Items.Count > 1 Then
            '    objdl.VBShowMess("You can only upload other documents only after uploading all mendetory documents(above)")
            '    ddl_Doc.Focus()
            '    Exit Sub
            'End If



            ds2 = objdl.getothpendocsren(Session("StudentId"), retdiff, ddl_Doc0.SelectedItem.ToString)
            If ds2.Tables(1).Rows(0)("co").ToString < 8 Then
            Else
                objdl.VBShowMess("You can only upload 8 Pending documents")
                Exit Sub
            End If


            objupdl.Doc_id = ds2.Tables(0).Rows(0)("id").ToString

            objupdl.Documentdata = scan_mark
            objupdl.studentid = Session("StudentId")
            objupdl.Certi_No = ds2.Tables(2).Rows(0)("acc").ToString() + " Pending " + ddl_Doc0.SelectedItem.ToString()
            objupdl.doc_ext = extensionsave


            If flag = 0 Then
                objdl.VBShowMess("Only jpg/jpeg Files can be Uploaded.")
            Else
                iRetVal = objupds.update_DOcument_Ren_ver(objupdl, "N/A")
                If iRetVal = 1 Then
                    'ddl_Doc.Items.RemoveAt(ddl_Doc.SelectedIndex)
                    'ddl_Doc.ClearSelection()
                    'ddl_Doc.SelectedValue = 0
                    'lbl_no.Visible = False
                    'txt_certiNo.Visible = False


                End If
            End If
            'For i As Integer = 1 To ddl_Doc.Items.Count - 1

            '    If remaindoc = "" Then
            '        remaindoc = ddl_Doc.Items(i).Value
            '    Else
            '        remaindoc += "," + ddl_Doc.Items(i).Value
            '    End If
            'Next

            'iRetVal = objupds.update_remaindoc(Session("StudentId"), remaindoc)

            bindgrid()
            GrdUpdl.DataSource = ds.Tables(0)
            GrdUpdl.DataBind()


            'This is not page refresh
            'isPageRefresh = True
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

    'Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
    '    If rbl_hrd.SelectedValue = 1 Then
    '        Panel_keybord.Visible = True
    '        pnl_barcode.Visible = False
    '        txt_seatno.Focus()
    '    Else
    '        Panel_keybord.Visible = False
    '        pnl_barcode.Visible = True
    '        txt_stid.Focus()
    '    End If
    'End Sub

    'Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
    '    If rbl_std.SelectedValue = "S" Then
    '        td_s1.Visible = False
    '        td_s2.Visible = False

    '        '===================04 oct 2015===================
    '        '   rbl_stream.SelectedValue = 2
    '        Dim item As New ListItem("(ssc)", 0)
    '        Me.rbl_stream.Items.Add(item)
    '        rbl_stream.SelectedValue = 0
    '        bind_board(ddl_board)
    '        Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
    '        rbl_stream.Items.Remove(item_to_remove2)

    '        '===================04 oct 2015===================
    '    ElseIf rbl_std.SelectedValue = "H" Then
    '        td_s1.Visible = True
    '        td_s2.Visible = True
    '        rbl_stream.SelectedValue = 1

    '        '===================04 oct 2015===================
    '        bind_board(ddl_board)


    '        Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
    '        rbl_stream.Items.Remove(item_to_remove)
    '        Dim item_to_remove2 As ListItem = rbl_stream.Items.FindByValue("3")
    '        rbl_stream.Items.Remove(item_to_remove2)

    '        '===================04 oct 2015===================
    '        '=================== diploma  15-3-2016 ===========================
    '    ElseIf rbl_std.SelectedValue = "D" Then

    '        td_s1.Visible = False
    '        td_s2.Visible = False

    '        ' rbl_stream.SelectedValue = 1
    '        Dim item As New ListItem("(DtoD)", 3)
    '        Me.rbl_stream.Items.Add(item)
    '        rbl_stream.SelectedValue = 3
    '        '===================04 oct 2015===================

    '        bind_dboard(ddl_board)

    '        Dim item_to_remove As ListItem = rbl_stream.Items.FindByValue("0")
    '        rbl_stream.Items.Remove(item_to_remove)
    '        '=================== diploma  15-3-2016 ===========================
    '    End If
    'End Sub

    'Protected Sub btnLock_Click(sender As Object, e As EventArgs) Handles btnLock.Click

    '    If Session("bypass_status") = "Y" Then


    '        Dim irtn As Integer
    '        Dim NoOfRows As Integer = GrdUpdl.Rows.Count
    '        If NoOfRows = 0 Then
    '            objdl.VBShowMess("Please upload Pending documents...")
    '            Exit Sub
    '        End If

    '        For i = 0 To NoOfRows - 1

    '            Dim Did As String = GrdUpdl.DataKeys(GrdUpdl.Rows(i).RowIndex).Value.ToString
    '            ' Dim Did As String = GrdUpdl.Rows(i).Cells(1).Text.ToString
    '            ' grv_data.Rows(0).Cells(4).Visible = False

    '            objdl.Update_DocStatus_ren_pen(Session("StudentId"), retdiff, Did, "V", "Auto Verified", "Auto Verified due to COVID19")
    '        Next

    '        'txt_seatno.Focus()
    '        irtn = objdl.Lock_Application_ren_pen(Session("StudentId"), -1, retdiff)
    '        If irtn > 0 Then

    '            objdl.VBShowMess("Physical Verification Details has been locked. You dont have to visit Help-Centre because of covid-19 situation.")

    '            Dim IPAddress As String
    '            Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
    '            IPAddress = Request.UserHostAddress.ToString()
    '            Dim msgString As New StringBuilder
    '            msgString.Append("Your MYSY Application is submitted successfully.You dont have to visit Help-Centre because of covid-19 situation. You can check your application status by login into https://mysy.guj.nic.in/Frm_open_stat.aspx")
    '            cms_sec.sendersms_id(Session("MobileNo"), msgString.ToString(), "1407160767004433523", IPAddress, path)


    '            pnl_oth.Enabled = False

    '            ' txt_seatno.Focus()
    '        Else
    '            objdl.VBShowMess("Please try again!!")
    '            pnl_oth.Enabled = True
    '        End If
    '    End If
    'End Sub


End Class