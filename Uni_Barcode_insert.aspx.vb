Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing
Imports System.Net.NetworkInformation
Imports System.Web.UI.HtmlControls
Public Class Uni_Barcode_insert
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim dss, dsw, ds2, ds3, ds4, ds8 As DataSet
    Dim officeid, comm, comm2, rval As Integer
    Dim retdiff As Integer = 0
    Dim strid, message, SqlStr, tcase As String
    Dim IPAddress As String
    Dim msg As String
    Dim cms_sec As New CMS_Security
    Dim extensionsave As String = ""
    Dim flag As Int16 = 1
    Dim objupds As New UploadDocumentDB
    Dim objupdl As New UploadDocument
    Private verify As AadharVerifySJED


    Private Sub Uni_Barcode_insert_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017
        'Session("OfficeID") = 21441
        'Dim myds As DataSet = New DataSet()
        'Dim myTable As DataTable = New DataTable()
        'myTable.Columns.Add("RoleID")
        'Dim dr As DataRow = myTable.NewRow()
        'dr("RoleID") = 231
        'Dim dr1 As DataRow = myTable.NewRow()
        'dr1("RoleID") = 236
        'myTable.Rows.Add(dr)
        'myTable.Rows.Add(dr1)
        'myTable.Rows(0)("RoleID") = 231
        'myds.Tables.Add(myTable)
        'Session("desdetail2") = myds
        'Session("RoleID") = myds
        'Session("Rolestr") = "236,231"
        'Session("Designation") = "abc"
        'Session("UserName") = "abc"
        'Session("FullName") = "abc"
        'Session("Schyr") = 2018

        Try
            If Session("Rolestr") = Nothing Then
                Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
                Response.End()

            End If

            Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
            Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            Dim host As String = HttpContext.Current.Request.Url.Host
            ' path = path.Replace("", "")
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
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "").Replace("aspxvbline", "")
            Session("aspxvbline") = SurroundingSub(_errstck)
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


    Private Function SurroundingSub(ByVal s As String) As String

        Dim searchString As String = "\Yuva\"
        Dim startIndex As Integer = s.IndexOf(searchString)
        'searchString = "</" & searchString.Substring(1)
        'Dim endIndex As Integer = s.IndexOf(searchString)
        startIndex = startIndex + 6
        Dim substring As String = s.Substring(startIndex, s.Length - startIndex)
        Return substring
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If IsPostBack = False Then
            'bind()
            bind_board(ddl_board)
            bind_year(ddl_yr)
            rbl_stream.SelectedValue = 1
            rbl_std.SelectedValue = "H"
            ddl_yr.SelectedValue = Year(Now())
            pnl_barcode.Visible = True
            divinsert.Visible = False


            officeid = Convert.ToInt64(Session("OfficeID"))
            ' officeid = 69560


            ds2 = objdl.Get_commCode_by_SSOId(officeid)
            Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


        End If
        ' lbl_count.Text = "No. of Times Site Visited:. " & Application("logsitecounte").ToString()
        IPAddress = Request.UserHostAddress.ToString()
        '  ScriptManager.GetCurrent(Me).RegisterPostBackControl(FileUpload1)
        ' ScriptManager1.RegisterAsyncPostBackControl(FileUpload1)

    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click

        ' Session("strid") = Session("stu")
        If rbl_app.SelectedValue = "0" Then
            Session("appln") = "Fresh"
        Else
            Session("appln") = "Renewal"
        End If




        If Session("appln") = "Renewal" Then
            Session("apptype") = "Renewal"

            Dim studentId As String = Session("strid")
            Session("appln") = "Renewal"

            retdiff = Convert.ToInt32(Session("ren_year_id"))
            Dim js As String = "window.open('OpenDoc.aspx?stu=" & studentId & "&renid=" & retdiff & "', '_blank');"
            ClientScript.RegisterStartupScript(Me.GetType(), "openDocs", js, True)
        Else

            Session("apptype") = "fresh"
            Dim studentId As String = Session("stu")




            Dim js As String = "window.open('OpenDoc.aspx?stu=" & studentId & "', '_blank');"
            ClientScript.RegisterStartupScript(Me.GetType(), "openDocs", js, True)

        End If






    End Sub

    '=================== diploma  15-3-2016 ===========================
    Public Sub bind_dboard(ByVal ddl As DropDownList)


        Dim SqlStr As String
        SqlStr = "A_Bind_diploma_Board_sp"
        objdl.DDLFill(SqlStr, "Name", "id", ddl)

    End Sub
    '=================== diploma  15-3-2016 ===========================




    Public Sub bind_board(ByVal ddl As DropDownList)

        Dim sqlstr As String
        sqlstr = "Y_Bind_Board_sp"
        objdl.DDLFill(sqlstr, "Name", "id", ddl)

    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)

        Dim sqlstr As String
        sqlstr = "Y_Get_N_Controlyear"
        objdl.GetYear(sqlstr, "year1", "id", ddl)
        ddl.SelectedValue = Year(Now())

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
                    Session("strid") = strid
                    Session("stu") = strid
                    getstudata(strid)
                    ' bind2()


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
    'Public Sub bind()
    '    officeid = Convert.ToInt64(Session("OfficeID"))
    '    ' officeid = 69560

    '    ds2 = objdl.Get_commCode_by_SSOId(officeid)

    '    If ds2.Tables(0).Rows.Count > 0 Then

    '        officeid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
    '        dss = objdl.get_unidata(officeid, -1, -1, -1, -1)
    '        'lbl_uni.Text = dss.Tables(0).Rows(0)("University_Name").ToString()
    '        'lbl_pro.Text = dss.Tables(0).Rows(0)("Programe_Name").ToString()
    '        'lbl_ins.Text = dss.Tables(0).Rows(0)("Instute_Name").ToString()
    '        'lbl_cou.Text = dss.Tables(0).Rows(0)("Course_Name").ToString()

    '        'GVuni.DataSource = dss.Tables(0)
    '        'GVuni.DataBind()



    '    Else

    '        msg = "Please contact MYSY Cordinator to map your university"
    '        objdl.VBShowMess(msg)


    '    End If

    'End Sub
    Public Sub bind2()
        Try
            Dim ds As New DataSet
            Dim ds3, dsdet As New DataSet
            Dim role As Integer


            divinsert.Visible = True
            strid = (Session("stu"))

            officeid = Convert.ToInt64(Session("OfficeID"))
            ' officeid = 69560

            ds2 = objdl.Get_commCode_by_SSOId(officeid)
            role = 2
            Dim strupr As Integer = Convert.ToInt32(Session("DesignationID"))
            'Dim roleid As Integer
            'If strupr = 1271 Then
            '    If Session("RoleID") Is Nothing Then

            '    Else
            '        roleid = Convert.ToInt32(Session("RoleID"))
            '    End If
            '    If roleid = 189 Then ' diploma
            '        role = 0
            '    ElseIf roleid = 188 Then ' degree
            '        role = 1

            '    Else
            '        role = 2

            '    End If



            'End If



            If ds2.Tables(0).Rows.Count > 0 Then
                officeid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


                If Session("ren") = "Y" Then
                    'retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("strid")))
                    retdiff = ddl_ren.SelectedValue
                    Session("retdiff") = retdiff
                    ds4 = objdl.Get_student_by_comm(strid, officeid, 1, retdiff, role)
                    If ds4.Tables(0).Rows.Count = 0 Then
                        objdl.VBShowMess("This renewal student does not have data in your commissionerate.")
                        divinsert.Visible = False

                        Exit Sub

                    End If
                    ds3 = objdl.Check_StuID_ren(strid, retdiff)
                    ds = objdl.Doc_Verification_ren(strid, retdiff)
                    ds8 = objdl.select_pending_log(strid, retdiff)
                Else
                    ds4 = objdl.Get_student_by_comm(strid, officeid, 0, 0, role)
                    If ds4.Tables(0).Rows.Count = 0 Then
                        objdl.VBShowMess("This student does not have data in your commissionerate.")
                        divinsert.Visible = False

                        Exit Sub

                    End If
                    ds3 = objdl.Check_StuID(strid)
                    ds = objdl.Doc_Verification(strid)
                    ds8 = objdl.select_pending_log(strid, 0)

                End If








            End If

            '-------To check Whether StudentID exists in Student Registeration Table or Not----'

            'If ds3.Tables(0).Rows(0)("StudentId") > 0 Then

            If ds3.Tables(0).Rows.Count > 0 Then
                ' Pnl_login.Visible = False
                If ds3.Tables(0).Rows(0)("CT_DT").ToString = "2" And ds3.Tables(0).Rows(0)("CourseID").ToString = "1005" And ds3.Tables(0).Rows(0)("Gender").ToString.ToUpper = "FEMALE" Then
                    tr_kkn.Visible = True
                Else
                    tr_kkn.Visible = False

                End If

                Session("strid") = strid

                GVDocument.DataSource = ds.Tables(0)
                GVDocument.DataBind()
                btn_savestat.Visible = True
                lbl_review.Visible = True


                Dim str As String
                str = ""
                str = ds3.Tables(0).Rows(0)("review_docs").ToString
                Dim strarr As String()
                strarr = str.Split(",")
                Dim doc_str As String
                doc_str = ""

                For i = 0 To GVDocument.Rows.Count - 1 Step 1
                    For j = 0 To strarr.Length - 1 Step 1
                        If GVDocument.DataKeys(i).Value.ToString = strarr(j).ToString Then
                            Dim chb As HtmlInputCheckBox = CType(GVDocument.Rows(i).FindControl("chb"), HtmlInputCheckBox)
                            chb.Checked = True
                            'chb.SetAttribute("checked", "true")
                        End If
                    Next
                Next


                GVDocument1.DataSource = ds.Tables(1)
                GVDocument1.DataBind()
                dsdet = objdl.Check_StuID_details(strid)
                gv_det.DataSource = dsdet
                gv_det.DataBind()
                GVpending.DataSource = ds8
                GVpending.DataBind()


                '  divDocVerification.Visible = True
                lbl_delayed.Text = IIf(ds3.Tables(0).Rows(0)("Del_flag").ToString = "Y", "Delayed first link =Yes", "Delayed first link=No")
                lbl_print.Text = ds3.Tables(0).Rows(0)("print_id").ToString
                lbl_name.Text = ds3.Tables(0).Rows(0)("Student").ToString
                lbl_cat.Text = ds3.Tables(0).Rows(0)("Category").ToString
                lbl_add.Text = ds3.Tables(0).Rows(0)("CAdd1").ToString
                lbl_gen.Text = ds3.Tables(0).Rows(0)("Gender").ToString
                lbl_gender.Text = ds3.Tables(0).Rows(0)("Gender").ToString
                lbl_yfi.Text = ds3.Tables(0).Rows(0)("Total_Income").ToString
                lbl_dob.Text = ds3.Tables(0).Rows(0)("DOB").ToString

                lbl_mob.Text = ds3.Tables(0).Rows(0)("MobileNo").ToString
                lbl_per.Text = ds3.Tables(0).Rows(0)("Percentage").ToString
                lbl_pertile.Text = ds3.Tables(0).Rows(0)("Percentile").ToString

                lbl_inst.Text = ds3.Tables(0).Rows(0)("Institute").ToString
                lbl_course.Text = ds3.Tables(0).Rows(0)("Course").ToString
                lbl_tution.Text = ds3.Tables(0).Rows(0)("Yr_Tot_Fees").ToString

                'lbl_bank.Text = ds3.Tables(0).Rows(0)("BANK_NM").ToString
                lbl_acno.Text = ds3.Tables(0).Rows(0)("Bank_AC").ToString
                lbl_yrly_tution.Text = ds3.Tables(0).Rows(0)("Yr_Tut_Fees").ToString
                TextBox1.Text = ds3.Tables(0).Rows(0)("Yr_Tut_Fees").ToString
                lbl_bank_name.Text = ds3.Tables(0).Rows(0)("bankname").ToString
                lbl_email.Text = ds3.Tables(0).Rows(0)("EmailID").ToString
                lbl_ifsc.Text = ds3.Tables(0).Rows(0)("BANK_IFSC_CD").ToString
                lbl_HC_exec.Text = ds3.Tables(0).Rows(0)("Full_name").ToString
                lbl_HC_mob.Text = ds3.Tables(0).Rows(0)("Mobile_no").ToString
                lbl_hc_name.Text = ds3.Tables(0).Rows(0)("Office_Name").ToString
                lbl_aadhaa.Text = ds3.Tables(0).Rows(0)("aadhar_no").ToString
                lbl_Aadhnum.Text = ds3.Tables(0).Rows(0)("aadhar_no").ToString
                lbl_sch_yr.Text = ds3.Tables(0).Rows(0)("sch_year").ToString

                ' lbl_corona.Text = ds3.Tables(3).Rows(0)("corona_eli").ToString
                lbl_manquota.Text = ds3.Tables(0).Rows(0)("Admission_managmentquota").ToString


                'If (Session("appln") = "Fresh") Then
                '    Depremarks.Visible = False
                'Else

                '    Depremarks.Visible = True
                '    txt_deppreviousremarks.Text = ds3.Tables(0).Rows(0)("dep_remarks").ToString
                'End If

                If (ds3.Tables(5).Rows.Count > 0) Then

                    For i As Integer = 0 To ds3.Tables(5).Rows.Count - 1

                        Dim reneid As String
                        reneid = ds3.Tables(5).Rows(i)("renewal_id").ToString()
                        If (reneid = 0) Then
                            Depremarks.Visible = True
                            txt_deppreviousremarks.Text = ds3.Tables(5).Rows(i)("dep_remarks").ToString()
                            If (txt_deppreviousremarks.Text) = "" Then
                                Depremarks.Visible = False
                            End If
                        End If
                        If (reneid = 1) Then
                            Tr2.Visible = True
                            TextBox4.Text = ds3.Tables(5).Rows(i)("dep_remarks").ToString()
                            If (TextBox4.Text = "") Then
                                Tr2.Visible = False
                            End If
                        End If
                        If (reneid = 2) Then
                            Tr3.Visible = True
                            TextBox5.Text = ds3.Tables(5).Rows(i)("dep_remarks").ToString()
                            If (TextBox5.Text = "") Then
                                Tr3.Visible = False
                            End If
                        End If
                        If (reneid = 3) Then
                            Tr4.Visible = True
                            TextBox6.Text = ds3.Tables(5).Rows(i)("dep_remarks").ToString()
                            If (TextBox6.Text = "") Then
                                Tr4.Visible = False
                            End If
                        End If

                        If (reneid = 4) Then
                            Tr5.Visible = True
                            TextBox7.Text = ds3.Tables(5).Rows(i)("dep_remarks").ToString()
                            If (TextBox7.Text = "") Then
                                Tr5.Visible = False
                            End If

                        End If
                        If (reneid = 5) Then
                            Tr6.Visible = True
                            TextBox8.Text = ds3.Tables(5).Rows(i)("dep_remarks").ToString()
                            If (TextBox8.Text = "") Then
                                Tr6.Visible = False
                            End If
                        End If
                    Next






                    'Dim reneid1 As String
                    'reneid1 = ds3.Tables(4).Rows(1)("renewal_id").ToString()
                    'If (reneid0 = 0) Then
                    '    Depremarks.Visible = True
                    '    txt_deppreviousremarks.Text = ds3.Tables(4).Rows(0)("dep_remarks").ToString()
                    'End If

                End If

                If ds3.Tables(0).Rows(0)("AadhVerfyLock").ToString.ToUpper = "Y" Then



                    txt_aadhname.Text = ds3.Tables(0).Rows(0)("AadhVerfyName").ToString
                    lbl_status.Text = "Yes, Aadhaar Data is correct"
                    lbl_status.ForeColor = Drawing.Color.Green
                    Session("AadhVerfyLock") = "Y"
                    lbn_Aadhar.Visible = False
                Else

                    txt_aadhname.Text = ""
                    lbl_status.Text = "Pending"
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"
                    lbn_Aadhar.Visible = True


                End If
                If ds3.Tables(0).Rows(0)("Enroll_no").ToString.Equals("") Then
                    lbl_enroll.Text = "--No Data--"
                Else
                    lbl_enroll.Text = ds3.Tables(0).Rows(0)("Enroll_no").ToString
                End If
                If ds3.Tables(0).Rows(0)("TFW").ToString.Equals("Y") Then
                    lbl_tfw.Text = "Yes"
                    TextBox2.Text = "Yes"
                Else
                    lbl_tfw.Text = "No"
                    TextBox2.Text = "No"
                End If

                If ds3.Tables(0).Rows(0)("hostel_status").ToString.Equals("Y") Then
                    TextBox3.Text = "Yes"

                Else
                    TextBox3.Text = "No"
                End If


                If ds3.Tables(0).Rows(0)("NRI").ToString.Equals("Y") Then
                    lbl_nri.Text = "Yes"
                Else
                    lbl_nri.Text = "No"
                End If

                If ds3.Tables(0).Rows(0)("Other_Scholarship").ToString.Equals("Y") Then
                    lbl_other.Text = "Yes"
                Else
                    lbl_other.Text = "No"
                End If

                If ds3.Tables(0).Rows(0)("hostel_add").ToString.Equals("") Then
                    lbl_hostel_address.Text = "--No Data--"
                Else
                    lbl_hostel_address.Text = "Room No " + ds3.Tables(0).Rows(0)("hostel_room_no").ToString + " " + ds3.Tables(0).Rows(0)("hostel_add").ToString
                End If
                'txtStuID.Enabled = False
                'txtStunm.Enabled = False
                'txtStuDOB.Enabled = False
                'txtGender.Enabled = False
                'txtCategory.Enabled = False
                'txtStuCCity.Enabled = False
                'txtHSCPassYr.Enabled = False

                'divStudentDetails.Visible = True
                ' div_btn.Visible = True
                'divStudentDetails.Disabled = True

                'lblSaveMsg.Visible = False
                'btnSaveStatus.Visible = True

                'If ds3.Tables(1).Rows(0)("Tribal_area").ToString = "Y" Then
                '    lbl_tribal.Visible = True
                'Else
                '    lbl_tribal.Visible = False

                'End If
                '-----------Added 12 -Jun-2014  - by Abhishek---------------------------'
                If ds3.Tables(0).Rows(0)("hod_lock").ToString() = "Y" Then
                    '  objdl.VBShowMess("Physical Document Verification for this StudentID has been completed")
                    ' divDocVerification.Disabled = True
                    objdl.VBShowMess("Student Details has been locked cannot edit data...")
                    btn_lock.Enabled = False
                    btn_save.Enabled = False
                    txt_b_sahay.Enabled = False
                    txt_h_sahay.Enabled = False
                    txt_tf_sahay.Enabled = False

                    ddl_stat.Enabled = False
                    ddl_res.Enabled = False
                    txt_remarks.Enabled = False

                Else
                    ' objdl.VBShowMess("Physical Document Verification is pending for this StudentID.")
                    btn_lock.Enabled = True
                    btn_save.Enabled = True
                    'txt_b_sahay.Enabled = True
                    'txt_h_sahay.Enabled = True
                    'txt_tf_sahay.Enabled = True

                    ddl_stat.Enabled = True
                    ddl_res.Enabled = True
                    txt_remarks.Enabled = True


                End If
                '-----------Added 12 -Jun-2014 by Abhishek---------------------------'

            Else
                objdl.VBShowMess("Enter Correct Details or Student has not Locked Application.")
                ' divDocVerification.Visible = False
                ' div_btn.Visible = False
                ' txt_seatno.Focus()
                ' txt_seatno.Text = ""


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
        '------------------------------------------------------------------------------------------------'
        '  Session("seatno") = txt_seatno.Text
    End Sub


    Protected Sub GrdUpdl_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GVDocument1.RowDeleting
        Try
            Dim grb As Integer = GVDocument1.Rows.Count
            Dim row As GridViewRow = DirectCast(GVDocument1.Rows(e.RowIndex), GridViewRow)
            Dim docid1 As Label = DirectCast(row.FindControl("lbldocid"), Label)
            Dim docid As String = GVDocument1.DataKeys(GVDocument1.Rows(e.RowIndex).RowIndex).Value.ToString
            Dim stdid As String = Session("strid")
            retdiff = Session("retdiff")
            Dim ds As DataSet
            If rbl_app.SelectedValue = "1" Then
                objupds.deletedocren(stdid, docid, retdiff, Convert.ToInt32(Session("UserID").ToString), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                ds = objdl.Doc_Verification_ren(stdid, retdiff)
            Else
                objupds.deletedoc(stdid, docid, Convert.ToInt32(Session("UserID").ToString), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                ds = objdl.Doc_Verification(stdid)
            End If

            GVDocument.DataSource = ds.Tables(0)
            GVDocument.DataBind()

            GVDocument1.DataSource = ds.Tables(1)
            GVDocument1.DataBind()


            Dim gra As Integer = GVDocument1.Rows.Count
            If gra = grb Then
                msg = "Please unlock the documents to remove it"
                objdl.VBShowMess(msg)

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

    Public Sub save()
        Try
            Dim NoOfRows As Integer = GVDocument.Rows.Count
            For i = 0 To NoOfRows - 1
                'Dim did As String = CType(GVDocument.Row(i).FindControl("Doc_Id"), Text).Text
                Dim Did As String = GVDocument.DataKeys(GVDocument.Rows(i).RowIndex).Value.ToString
                'Dim status As String = CType(GVDocument.Rows(i).FindControl("lblstatus"), Label).Text
                Dim ddl As DropDownList = CType(GVDocument.Rows(i).FindControl("ddlStatus"), DropDownList)
                Dim txt_rem As TextBox = CType(GVDocument.Rows(i).FindControl("txt_remarks"), TextBox)
                Dim status As String = ddl.SelectedValue
                'objdl.Update_DocStatus(strid, Did, status)
                objdl.Update_DocStatus(Session("strid"), Did, status, Session("UserName"), txt_rem.Text)
            Next

            '  txt_seatno.Focus()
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


    'Protected Sub GVDocument_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles GVDocument.RowCommand
    '    If e.CommandName = "Download" Then
    '        Dim docId As String = e.CommandArgument.ToString()
    '        Dim id As String = docId
    '        Dim stid As String = Session("strid")


    '        If (rbl_app.SelectedValue = "0") Then
    '            Session("downloadfrom") = "fresh"
    '            Dim downloader As New ViewScanDocumnet()
    '            downloader.DownloadDocument(HttpContext.Current, stid, ID, "0")
    '        Else
    '            Session("downloadfrom") = "Renewal"
    '            Dim downloader As New ViewScanDocumnet()
    '            downloader.DownloadDocument(HttpContext.Current, stid, ID, ddl_ren.SelectedValue)
    '        End If
    '    End If


    'Dim id As String = CType(sender, LinkButton).CommandArgument
    'Dim stid As String = Session("strid")
    'Session("downloadfrom") = "fresh"
    'Dim downloader As New ViewScanDocumnet()
    'downloader.DownloadDocument(HttpContext.Current, stid, id, "0")

    'End Sub

    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)


        Dim id As String = CType(sender, LinkButton).CommandArgument
        Dim stid As String = Session("strid")


        If (rbl_app.SelectedValue = "0") Then
            Session("downloadfrom") = "fresh"
            Dim downloader As New ViewScanDocumnet()



            downloader.DownloadDocument(HttpContext.Current, stid, id, "0")
        Else
            Session("downloadfrom") = "Renewal"
            Dim downloader As New ViewScanDocumnet()
            downloader.DownloadDocument(HttpContext.Current, stid, id, ddl_ren.SelectedValue)
        End If



        'Dim id As String = CType(sender, LinkButton).CommandArgument
        'Dim str As String = "Installation_Note"
        'download(id)
    End Sub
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
                ' Dim queryString As String = "ViewDocument.aspx"

                System.Web.UI.ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "openModal", "window.open('ViewDocument.aspx' ,'_blank');", True)

                'Dim newWin As String = "var windowName = 'userConsole'; var popUp = window.open('ViewDocument.aspx', windowName, 'width=1000, height=700, left=24, top=24, scrollbars, resizable');if (popUp == null || typeof (popUp) == 'undefined') {alert('Please disable your pop-up blocker and click the Open link again.');}else {popUp.focus();}"

                'Dim bol As Boolean

                'Page.ClientScript.RegisterStartupScript(Me.GetType(), "alertscript", newWin, True)

                ' Send the file to the browser

                'Response.AddHeader("Content-type", contentType)

                ''to download file
                ''Response.AddHeader("Content-Disposition", "attachment; filename=" & f_name)
                ''to download file
                'Response.AppendHeader("Content-Disposition", "inline; filename=" & f_name)



                'Response.BinaryWrite(data)
                'Response.Flush()
                'Response.[End]()
            Else
                objdl.VBShowMess("Document not uploaded/supported.")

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





    'Public Sub select_student(ByVal sender As Object, ByVal e As EventArgs)

    '    Try
    '        Session("sender") = sender
    '        Session("e") = e

    '        Dim comid, uid, pid, iid, cid As Integer
    '        Dim arg As String()
    '        ReDim arg(4)
    '        arg = CType(sender, LinkButton).CommandArgument.ToString().Split(";")
    '        comid = Convert.ToInt32(arg(0))
    '        uid = Convert.ToInt32(arg(1))
    '        pid = Convert.ToInt32(arg(2))
    '        iid = Convert.ToInt32(arg(3))
    '        cid = Convert.ToInt32(arg(4))

    '        'Unidetails.Visible = False
    '        'divStudentDetails.Visible = True
    '        divinsert.Visible = False
    '        'GVstu.DataSource = objdl.selectstudent(comid, uid, pid, iid, cid)


    '        'GVstu.DataBind()

    '    Catch
    '        msg = "Please try again"
    '        objdl.VBShowMess(msg)
    '    End Try







    'End Sub
    Public Sub getstudata(ByVal stid As String)

        Try
            'stid = CType(sender, LinkButton).CommandArgument.ToString()
            'Unidetails.Visible = False
            'divStudentDetails.Visible = True
            Session("strid") = stid


            'divinsert.Visible = True


            If rbl_app.SelectedValue = "1" Then

                'retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("strid")))
                retdiff = ddl_ren.SelectedValue
                Session("retdiff") = retdiff
                dss = objdl.Student_Editdata_ren(stid, retdiff)

                Session("ren") = "Y"

                ds3 = objdl.Loadyrforren(stid, retdiff, "A_Get_Rmain_Yr_ren")
                lbl_ren_yr.Text = ddl_ren.SelectedItem.Text + " Renewal"
                lbl_ren_yr.Visible = True
            ElseIf rbl_app.SelectedValue = "0" Then
                Session("ren") = "N"
                dss = objdl.Student_Editdata(stid)
                lbl_ren_yr.Visible = False

            End If



            If dss.Tables(0).Rows.Count > 0 Then

                If dss.Tables(0).Rows(0)("DocVerfyLocked").ToString = "Y" Then
                    If dss.Tables(2).Rows(0)("cou").ToString = "0" Then
                        rw_1.Visible = True
                        rw_2.Visible = False
                    Else
                        rw_1.Visible = False
                        rw_2.Visible = True

                    End If

                    Session("stu") = dss.Tables(0).Rows(0)("StudentId")

                    lbl_seat.Text = dss.Tables(0).Rows(0)("HSCSeatNo")
                    lbl_stu.Text = dss.Tables(0).Rows(0)("Student")

                    txt_tf_sahay.Text = dss.Tables(0).Rows(0)("tution_fee_sahay").ToString()
                    txt_h_sahay.Text = dss.Tables(0).Rows(0)("hostel_sahay").ToString()
                    txt_b_sahay.Text = dss.Tables(0).Rows(0)("book_sahay").ToString()
                    txt_kkn.Text = dss.Tables(0).Rows(0)("kkn_sahay").ToString()
                    txt_comm_remark.Text = dss.Tables(0).Rows(0)("dep_remarks").ToString()

                    If dss.Tables(0).Rows(0)("next_eli").ToString() = "P" Then
                    Else
                        rbl_eli.SelectedValue = dss.Tables(0).Rows(0)("next_eli").ToString()
                    End If



                    ddl_stat.SelectedValue = dss.Tables(0).Rows(0)("appstatus").ToString()
                    If ddl_stat.SelectedValue = "R" Then
                        bind_rej(ddl_res)
                        ddl_res.SelectedValue = dss.Tables(0).Rows(0)("penreason").ToString()
                        txt_tf_sahay.Text = 0
                        txt_h_sahay.Text = 0
                        txt_b_sahay.Text = 0
                        txt_tf_sahay.Enabled = False
                        txt_h_sahay.Enabled = False
                        txt_b_sahay.Enabled = False

                    ElseIf ddl_stat.SelectedValue = "P" Then
                        bind_pen(ddl_res)
                        ddl_res.SelectedValue = dss.Tables(0).Rows(0)("penreason").ToString()
                        txt_tf_sahay.Text = 0
                        txt_h_sahay.Text = 0
                        txt_b_sahay.Text = 0
                        txt_tf_sahay.Enabled = False
                        txt_h_sahay.Enabled = False
                        txt_b_sahay.Enabled = False
                    Else

                    End If
                    txt_remarks.Text = dss.Tables(0).Rows(0)("remarks").ToString()
                    txt_comm_remark.Text = dss.Tables(0).Rows(0)("dep_remarks").ToString()

                    bind2()
                    Pnl_login.Enabled = False
                Else
                    divinsert.Visible = False
                    objdl.VBShowMess("Student has not verified (application is not locked at helpcenter).")
                End If

            Else
                divinsert.Visible = False
                objdl.VBShowMess("Please enter correct student data.")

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

        'divStudentDetails.Visible = False

    End Sub


    'Protected Sub GVuni_DataBound1(ByVal sender As Object, ByVal e As System.EventArgs) Handles GVuni.DataBound
    '    For rowIndex As Integer = GVuni.Rows.Count - 2 To 0 Step -1
    '        Dim gviewRow As GridViewRow = GVuni.Rows(rowIndex)
    '        Dim gviewPreviousRow As GridViewRow = GVuni.Rows(rowIndex + 1)
    '        For cellCount As Integer = 0 To gviewRow.Cells.Count - 6
    '            If gviewRow.Cells(cellCount).Text = gviewPreviousRow.Cells(cellCount).Text Then
    '                If gviewPreviousRow.Cells(cellCount).RowSpan < 2 Then
    '                    gviewRow.Cells(cellCount).RowSpan = 2
    '                Else
    '                    gviewRow.Cells(cellCount).RowSpan = gviewPreviousRow.Cells(cellCount).RowSpan + 1
    '                End If
    '                gviewPreviousRow.Cells(cellCount).Visible = False
    '            End If
    '        Next
    '    Next
    'End Sub






    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click

        Try








            Dim stu As String
            Dim sty, hs, bs As Integer
            stu = Session("stu")

            If Session("AadhVerfyLock") <> "Y" Then

                objdl.VBShowMess("Please verify Aadhaar Status.You cannot lock application with Pending/Failed Aadhaar verification.")
                lbn_Aadhar.Focus()
                Exit Sub

            End If

            If txt_tf_sahay.Text = "" Then
                objdl.VBShowMess("Please Enter Tution fees sahay.")
                txt_tf_sahay.Focus()
                Exit Sub
            End If
            If txt_kkn.Text = "" Then
                objdl.VBShowMess("Please Enter kanya kelavni nidhi sahay.")
                txt_kkn.Focus()
                Exit Sub
            End If
            If txt_h_sahay.Text = "" Then
                objdl.VBShowMess("Please Enter Hostel sahay.")
                txt_h_sahay.Focus()
                Exit Sub
            End If
            If txt_b_sahay.Text = "" Then
                objdl.VBShowMess("Please Enter Book sahay.")
                txt_b_sahay.Focus()
                Exit Sub
            End If
            If ddl_stat.SelectedValue = "0" Then
                objdl.VBShowMess("Please select status.")
                ddl_stat.Focus()
                Exit Sub
            End If
            If rbl_eli.SelectedIndex = -1 Then
                objdl.VBShowMess("Please select the option for next year eligiblity status for this student.")
                rbl_eli.Focus()
                Exit Sub
            End If


            If Session("cid") = 1 Then
                If (txt_tf_sahay.Text) > 50000 Then
                    objdl.VBShowMess("You cannot enter more than 50000 for this.")
                    txt_tf_sahay.Focus()
                    Exit Sub
                End If

                If (txt_h_sahay.Text) > 12000 Then
                    objdl.VBShowMess("You cannot enter more than 12000 for this.")
                    txt_h_sahay.Focus()
                    Exit Sub
                End If
            End If


            'If Session("cid") = 2 Then
            '    If (txt_tf_sahay.Text) > 200000 Then
            '        objdl.VBShowMess("You cannot enter more than 200000 for this.")
            '        txt_tf_sahay.Focus()
            '        Exit Sub
            '    End If

            '    If (txt_h_sahay.Text) > 12000 Then
            '        objdl.VBShowMess("You cannot enter more than 12000 for this.")
            '        txt_h_sahay.Focus()
            '        Exit Sub
            '    End If
            'End If


            If Session("cid") = 3 Then
                If (txt_tf_sahay.Text) > 10000 Then
                    objdl.VBShowMess("You cannot enter more than 10000 for this.")
                    txt_tf_sahay.Focus()
                    Exit Sub
                End If

                If (txt_h_sahay.Text) > 12000 Then
                    objdl.VBShowMess("You cannot enter more than 12000 for this.")
                    txt_h_sahay.Focus()
                    Exit Sub
                End If
            End If

            If Session("cid") = 4 Then
                If (txt_tf_sahay.Text) > 50000 Then
                    objdl.VBShowMess("You cannot enter more than 50000 for this.")
                    txt_tf_sahay.Focus()
                    Exit Sub
                End If

                If (txt_h_sahay.Text) > 12000 Then
                    objdl.VBShowMess("You cannot enter more than 12000 for this.")
                    txt_h_sahay.Focus()
                    Exit Sub
                End If
            End If

            If Session("cid") = 5 Then
                If (txt_tf_sahay.Text) > 50000 Then
                    objdl.VBShowMess("You cannot enter more than 50000 for this.")
                    txt_tf_sahay.Focus()
                    Exit Sub
                End If

                If (txt_h_sahay.Text) > 12000 Then
                    objdl.VBShowMess("You cannot enter more than 12000 for this.")
                    txt_h_sahay.Focus()
                    Exit Sub
                End If
            End If

            If Session("cid") = 6 Then
                If (txt_tf_sahay.Text) > 50000 Then
                    objdl.VBShowMess("You cannot enter more than 50000 for this.")
                    txt_tf_sahay.Focus()
                    Exit Sub
                End If

                If (txt_h_sahay.Text) > 12000 Then
                    objdl.VBShowMess("You cannot enter more than 12000 for this.")
                    txt_h_sahay.Focus()
                    Exit Sub
                End If

                If Session("cid") = 7 Then
                    If (txt_tf_sahay.Text) > 25000 Then
                        objdl.VBShowMess("You cannot enter more than 25000 for this.")
                        txt_tf_sahay.Focus()
                        Exit Sub
                    End If

                    If (txt_h_sahay.Text) > 12000 Then
                        objdl.VBShowMess("You cannot enter more than 12000 for this.")
                        txt_h_sahay.Focus()
                        Exit Sub
                    End If
                End If
            End If

            If Session("cid") = 8 Then
                If (txt_tf_sahay.Text) > 50000 Then
                    objdl.VBShowMess("You cannot enter more than 50000 for this.")
                    txt_tf_sahay.Focus()
                    Exit Sub
                End If

                If (txt_h_sahay.Text) > 12000 Then
                    objdl.VBShowMess("You cannot enter more than 12000 for this.")
                    txt_h_sahay.Focus()
                    Exit Sub
                End If
            End If


            'If rbl_exempt.SelectedIndex = -1 Then
            '    objdl.VBShowMess("Please select the option for exempted income.")
            '    rbl_exempt.Focus()
            '    Exit Sub
            'End If

            'If rbl_revised.SelectedIndex = -1 Then
            '    objdl.VBShowMess("Please select the option for revised ITR.")
            '    rbl_revised.Focus()
            '    Exit Sub
            'End If

            sty = Convert.ToInt32(txt_tf_sahay.Text)




            hs = Convert.ToInt32(txt_h_sahay.Text)
            bs = Convert.ToInt32(txt_b_sahay.Text)


            If ddl_stat.SelectedValue = "A" Then
                If Session("ren") = "Y" Then
                    ' retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("strid")))
                    retdiff = ddl_ren.SelectedValue
                    Session("retdiff") = retdiff
                    ' retdiff = Session("retdiff")

                    objdl.insert_sahay_data_ren(stu, retdiff, sty, hs, bs, ddl_stat.SelectedValue, 0, "", txt_kkn.Text, txt_comm_remark.Text, Session("UserID"), Session("FullName"), IPAddress, rbl_eli.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                Else
                    objdl.insert_sahay_data(stu, sty, hs, bs, ddl_stat.SelectedValue, 0, "", txt_kkn.Text, txt_comm_remark.Text, Session("UserID"), Session("FullName"), IPAddress, rbl_eli.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))

                End If
            Else
                If Session("ren") = "Y" Then
                    'retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("strid")))
                    retdiff = ddl_ren.SelectedValue
                    Session("retdiff") = retdiff
                    ' retdiff = Session("retdiff")

                    objdl.insert_sahay_data_ren(stu, retdiff, sty, hs, bs, ddl_stat.SelectedValue, ddl_res.SelectedValue, txt_remarks.Text, txt_kkn.Text, txt_comm_remark.Text, Session("UserID"), Session("FullName"), IPAddress, rbl_eli.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                Else
                    objdl.insert_sahay_data(stu, sty, hs, bs, ddl_stat.SelectedValue, ddl_res.SelectedValue, txt_remarks.Text, txt_kkn.Text, txt_comm_remark.Text, Session("UserID"), Session("FullName"), IPAddress, rbl_eli.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))

                End If


            End If

            '  Dim IPAddress As String
            Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            IPAddress = Request.UserHostAddress.ToString()

            If ddl_stat.SelectedValue = "A" Then
                Dim msgString As New StringBuilder
                msgString.Append("Your MYSY Application is approved by the department and sent to KCG for the payment. ")
                ' cms_sec.sendersms_id(lbl_mob.Text, msgString.ToString(), "1407160811961690298", IPAddress, path)
            ElseIf ddl_stat.SelectedValue = "P" Then

                Dim msgString As New StringBuilder
                msgString.Append("Your MYSY application is pending due to incomplete document. Please login into student status and upload required document within 7 days. Otherwise your application will get rejected automatically.")
                ' cms_sec.sendersms_id(lbl_mob.Text, msgString.ToString(), "1407160811979032867", IPAddress, path)

            ElseIf ddl_stat.SelectedValue = "R" Then

                Dim msgString As New StringBuilder
                msgString.Append("Your MYSY application is rejected. Please login into student status and check your rejection reason.")
                cms_sec.sendersms_id(lbl_mob.Text, msgString.ToString(), "1407160812032393897", IPAddress, path)

            End If

            ' ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Saved Successfully.');window.location='Uni_Barcode_insert.aspx';", True)
            'Unidetails.Visible = True
            'divStudentDetails.Visible = False
            'divinsert.Visible = False
            'divStudentDetails.Visible = True
            divinsert.Visible = False
            objdl.VBShowMess("Saved Successfully.")
            ' select_student(Session("sender"), Session("e"))
            getstudata(stu)
            'txt_tf_sahay.Text = ""
            'txt_h_sahay.Text = ""
            'txt_b_sahay.Text = ""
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
    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function
    Protected Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Response.Redirect("Uni_Barcode_insert.aspx")
        'divStudentDetails.Visible = True
        ' divinsert.Visible = False
        ' select_student(Session("sender"), Session("e"))


    End Sub

    'Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Response.Redirect("uni_hod_update.aspx")
    'End Sub


    Protected Sub btn_lock_Click(sender As Object, e As EventArgs) Handles btn_lock.Click
        'Dim irtn As Integer
        'strid = (Session("stu"))
        'dss = objdl.Student_Editdata(strid)
        'If dss.Tables(0).Rows(0)("tution_fee_sahay").ToString() = Nothing Or dss.Tables(0).Rows(0)("hostel_sahay").ToString() = Nothing Or dss.Tables(0).Rows(0)("book_sahay").ToString() = Nothing Then
        '    objdl.VBShowMess("Sahay data entry is remaining so cannot lock this student...")
        'Else

        '    If Session("ren") = "Y" Then
        '        ' retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("strid")))
        '        retdiff = ddl_ren.SelectedValue

        '        Session("retdiff") = retdiff

        '        irtn = objdl.set_hod_Lock_ren(Session("stu"), retdiff)
        '    Else
        '        irtn = objdl.set_hod_Lock(Session("stu"))

        '    End If


        'End If



        'If irtn > 0 Then

        '    objdl.VBShowMess("Student Details has been locked...")
        '    btn_lock.Enabled = False
        '    btn_save.Enabled = False
        '    txt_b_sahay.Enabled = False
        '    txt_h_sahay.Enabled = False
        '    txt_tf_sahay.Enabled = False

        'Else
        '    objdl.VBShowMess("Error is occuring so not locked!!")
        'End If

    End Sub

    Protected Sub rbl_std_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_std.SelectedIndexChanged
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
    End Sub

    Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
        If rbl_hrd.SelectedValue = 1 Then
            Panel_keybord.Visible = True
            pnl_barcode.Visible = False
            divinsert.Visible = False
            txt_seatno.Text = ""
            txt_seatno.Focus()
        Else
            Panel_keybord.Visible = False
            pnl_barcode.Visible = True
            divinsert.Visible = False
            txt_stid.Text = ""
            txt_stid.Focus()
        End If
    End Sub

    Protected Sub ddl_stat_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_stat.SelectedIndexChanged
        ddl_res.Items.Clear()
        If ddl_stat.SelectedValue = "R" Then
            txt_tf_sahay.Text = 0
            txt_h_sahay.Text = 0
            txt_b_sahay.Text = 0
            txt_tf_sahay.Enabled = False
            txt_h_sahay.Enabled = False
            txt_b_sahay.Enabled = False
            ' ddl_res.Items.Insert(0, New ListItem("Reject", 0))
            bind_rej(ddl_res)
        ElseIf ddl_stat.SelectedValue = "P" Then
            txt_tf_sahay.Text = 0
            txt_h_sahay.Text = 0
            txt_b_sahay.Text = 0
            txt_tf_sahay.Enabled = False
            txt_h_sahay.Enabled = False
            txt_b_sahay.Enabled = False
            bind_pen(ddl_res)
            objdl.VBShowMess("Please unlock pending documents so that student can upload proper documents.")
            'ddl_res.Items.Insert(0, New ListItem("Pending", 0))
        Else

            txt_tf_sahay.Enabled = True
            txt_h_sahay.Enabled = True
            txt_b_sahay.Enabled = True

        End If
    End Sub
    Public Sub bind_rej(ByVal ddl As DropDownList)
        Try
            If rbl_app.SelectedValue = 0 Then
                dsw = objdl.Bind_rej_result("0")
            Else
                dsw = objdl.Bind_rej_result("1")
            End If

            ddl.DataSource = dsw
            ddl.DataValueField = "Value"
            ddl.DataTextField = "Reason"
            ddl.DataBind()


            If rbl_app.SelectedValue = 0 Then
                ddl.SelectedValue = 10
            Else
                ddl.SelectedValue = 12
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
        'SqlStr = "A_Bind_rej_result_sp"
        'objdl.DDLFill(SqlStr, "Reason", "Value", ddl)

    End Sub
    Public Sub bind_pen(ByVal ddl As DropDownList)
        Try
            If rbl_app.SelectedValue = 0 Then
                dsw = objdl.Bind_pen_result("0")
            Else
                dsw = objdl.Bind_pen_result("1")
            End If

            ddl.DataSource = dsw
            ddl.DataValueField = "Value"
            ddl.DataTextField = "Reason"
            ddl.DataBind()

            If rbl_app.SelectedValue = 0 Then
                ddl.SelectedValue = 23
            Else
                ddl.SelectedValue = 24
            End If

            ' SqlStr = "A_Bind_pen_result_sp"
            ' objdl.DDLFill(SqlStr, "Reason", "Value", ddl)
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

    Protected Sub btn_prnt_Click(sender As Object, e As EventArgs) Handles btn_prnt.Click

        Session("StudentId") = Session("stu")
        If rbl_app.SelectedValue = "0" Then

            Response.Redirect("~/Frm_print.aspx")
        Else

            Response.Redirect("~/Frm_print_renew.aspx")
        End If



    End Sub

    Protected Sub rbl_app_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_app.SelectedIndexChanged
        If rbl_app.SelectedValue = 0 Then
            rw_ren.Visible = False
        Else
            rw_ren.Visible = True
        End If
    End Sub

    Protected Sub btn_un_pen_Click(sender As Object, e As EventArgs) Handles btn_un_pen.Click
        Try

            If rbl_app.SelectedValue = "0" Then

                rval = objdl.Student_unlock_pen(Session("strid"), Session("UserID"), Session("UserName"), "Pending document unlocked", Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                If rval > 0 Then
                    objdl.VBShowMess("Unlock Successfully..")
                Else
                    objdl.VBShowMess("Unlock Successfully..")
                End If
            Else

                rval = objdl.Student_unlock_ren_pen(Session("strid"), Session("UserID"), Session("UserName"), "Pending document unlocked", Session("retdiff"), Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
                If rval > 0 Then
                    objdl.VBShowMess("Unlock Successfully..")
                Else
                    objdl.VBShowMess("Unlock Successfully..")
                End If
            End If

            Dim ds As DataSet
            If Session("ren") = "Y" Then
                ds = objdl.Doc_Verification_ren(Session("strid"), Session("retdiff"))
            Else
                ds = objdl.Doc_Verification(Session("strid"))
            End If
            GVDocument1.DataSource = ds.Tables(1)
            GVDocument1.DataBind()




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

    Protected Sub ddl_ren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_ren.SelectedIndexChanged
        Session("ren_year_id") = ddl_ren.SelectedValue
    End Sub



    Protected Sub btn_lock0_Click(sender As Object, e As EventArgs) Handles btn_lock0.Click
        Try
            rval = objdl.save_dep_remarks(Session("strid"), Session("retdiff"), txt_comm_remark.Text)
            If rval > 0 Then
                objdl.VBShowMess("remark saved Successfully..")
            Else
                objdl.VBShowMess("please try again!!!..")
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

    Protected Sub btn_back0_Click(sender As Object, e As EventArgs) Handles btn_back0.Click
        Response.Redirect("Uni_Barcode_insert.aspx")
    End Sub

    Protected Sub btn_upl_Click(sender As Object, e As EventArgs) Handles btn_upl.Click
        Try
            Dim iRetVal As Long
            Dim remaindoc As String = ""
            Dim scan_mark As Byte()

            scan_mark = Nothing
            scan_mark = READ_File(FileUpload1)


            If flag = 0 Then
                '  objdl.VBShowMess("Only jpg/jpeg Files can be Uploaded.")
                Exit Sub
            Else


            End If


            objupdl.studentid = Session("stu")
            objupdl.Doc_id = "DU"
            objupdl.Documentdata = scan_mark
            'objupdl.studentid = Session("StudentId")
            objupdl.Certi_No = ""
            objupdl.doc_ext = extensionsave


            If flag = 0 Then
                objdl.VBShowMess("Only jpg/jpeg/pdf Files can be Uploaded.")
                Exit Sub
            Else
                If rbl_app.SelectedValue = "0" Then
                    iRetVal = objupds.update_DOcument(objupdl)

                Else
                    objupdl.renewalid = Session("retdiff")
                    iRetVal = objupds.update_DOcument_Ren(objupdl)
                End If


                If iRetVal = 1 Then
                    objdl.VBShowMess("document Uploaded.")
                    rw_1.Visible = False
                    rw_2.Visible = True
                Else
                    rw_1.Visible = True
                    rw_2.Visible = False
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
                    'If ddl_Doc.SelectedValue = "PP" Or ddl_Doc.SelectedValue = "SS" Then
                    '    If (control.PostedFile.ContentLength) > (1024 * 15) Then

                    '        Dim Msg As String = "You Document size should not exceed more than 15kB, Please try with resized document."
                    '        objdl.VBShowMess(Msg)
                    '        flag = 0
                    '        Return Nothing
                    '    End If
                    'End If




                    'If Not (MimeType = "image/jpeg" Or MimeType = "image/jpg" Or MimeType = "application/pdf") Then




                    'End If

                    If Not (MimeType = "image/jpg" Or MimeType = "image/jpeg" Or MimeType = "application/pdf") Then
                        msg = "Only jpg/jpeg/PDF Files can be Uploaded for this document."
                        objdl.VBShowMess(msg)
                        flag = 0
                        Return Nothing
                    End If

                    If ((control.PostedFile.ContentLength) / 1024) > 512 Then  ' 1048576

                        msg = "You Document size should not exceed more than 500KB, Please try with resized document."
                        objdl.VBShowMess(msg)
                        'ClientScript.RegisterStartupScript(Me.GetType, "Message", String.Format("<script>alert('{0}');</script>", Msg))
                        flag = 0
                        Return Nothing

                    End If




                    Dim index As Integer = pathstring.LastIndexOf(".")
                    Dim length As Integer = pathstring.Length - index - 1
                    Dim fileformat As String = pathstring.Substring(index + 1, length)
                    If Not extension.Contains(fileformat.ToUpper) Then
                        msg = "Only jpg can be Uploaded."
                        objdl.VBShowMess(msg)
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
                            msg = ex.Message.ToString()
                            objdl.VBShowMess(msg)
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
                            msg = ex.Message.ToString()
                            objdl.VBShowMess(msg)
                            'ClientScript.RegisterStartupScript(Me.GetType(), "Message", String.Format("<script>alert('{0}')</script>", ex.Message.ToString()))
                            flag = 0
                            Return Nothing

                        End Try

                    Else

                        msg = "Only pdf or jpg/jpeg files allowed!."
                        objdl.VBShowMess(msg)
                        flag = 0
                        Return Nothing

                    End If
                Else
                    flag = 0
                    Return Nothing

                End If
            Else
                msg = "you have not specified a file."
                objdl.VBShowMess(msg)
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

    Protected Sub rbl_eli_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_eli.SelectedIndexChanged

    End Sub

    Protected Sub lbn_down_Click(sender As Object, e As EventArgs) Handles lbn_down.Click
        download("DU")
    End Sub

    Protected Sub Upload_File(sender As Object, e As EventArgs) Handles btn_updl.Click



        mpeSchemePopup.Show()


    End Sub
    Protected Sub can_File(sender As Object, e As EventArgs) Handles btn_can.Click



        mpeSchemePopup.Hide()


    End Sub
    Protected Sub remove_btn(sender As Object, e As EventArgs) Handles lbn_rem.Click
        Try
            If rbl_app.SelectedValue = "0" Then

                objupds.deletedoc(Session("stu"), "DU", Convert.ToInt32(Session("UserID").ToString), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            Else
                objupds.deletedocren(Session("stu"), "DU", Session("retdiff"), Convert.ToInt32(Session("UserID").ToString), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            End If




            rw_1.Visible = True
            rw_2.Visible = False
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

    Dim ret_string As String
    Protected Sub lbn_Aadhar_Click(sender As Object, e As EventArgs) Handles lbn_Aadhar.Click
        Dim aadhvery As String

        Try
            If txt_aadhname.Text = "" Then
                objdl.VBShowMess("Please enter Name as Aadhaar.")
                txt_aadhname.Focus()
                Exit Sub
            End If

            verify = New AadharVerifySJED
            ret_string = verify.verifyAadhar(lbl_Aadhnum.Text.Trim, txt_aadhname.Text, lbl_gender.Text.ToString.Substring(0, 1).ToUpper)
            Dim myDelims As String() = New String() {"~!~"}
            Dim parts As String() = ret_string.Split(myDelims, StringSplitOptions.None)
            If parts(1).ToString.ToUpper = "Y" Then
                lbl_status.Text = "Yes, Aadhaar Data is correct"
                lbl_status.ForeColor = Drawing.Color.Green
                aadhvery = "Y"
                Session("AadhVerfyLock") = "Y"
            Else
                If parts(2).ToString = "100" Then
                    lbl_status.Text = "No, Aadhaar Data is incorrect"
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"

                ElseIf parts(2).ToString = "998" Then
                    lbl_status.Text = "Invalid Aadhaar Number"
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"

                Else
                    lbl_status.Text = "Please try again Aadhar error code:" + parts(2).ToString
                    lbl_status.ForeColor = Drawing.Color.Red
                    Session("AadhVerfyLock") = "N"

                End If
            End If
            Session("Part") = parts(2)

            tcase = (StrConv(txt_aadhname.Text, VbStrConv.ProperCase))


            Dim aadh As String = Convert.ToString(lbl_Aadhnum.Text)

            Dim conf As DataSet
            conf = objdl.insert_Aadh_name(Session("strid"), tcase, aadh, parts, Session("UserID"), Session("FullName"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))




            If conf.Tables(0).Rows(0)("confirm").ToString = "Y" Then

            Else
                lbl_status.Text = "Aadhaar number already exists for this year."
                lbl_status.ForeColor = Drawing.Color.Red
                Session("AadhVerfyLock") = "N"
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

    'Protected Sub btnSaveStatus_Click(sender As Object, e As EventArgs) Handles btnSaveStatus.Click
    '    Dim NoOfRows As Integer = gv_det.Rows.Count
    '    For i = 0 To NoOfRows - 1
    '        Dim studentid As String = gv_det.DataKeys(gv_det.Rows(i).RowIndex).Value.ToString
    '        Dim renid As String = gv_det.Rows(i).Cells(0).ToString
    '        Dim sch_year As String = gv_det.Rows(i).Cells(2).ToString
    '        Dim exempted As DropDownList = CType(gv_det.Rows(i).FindControl("ddlStatus"), DropDownList)
    '        Dim revised As DropDownList = CType(gv_det.Rows(i).FindControl("ddlStatus1"), DropDownList)
    '        If exempted.SelectedValue = "Y" Then
    '            objdl.exempt_revised_status(studentid, renid, "Exempted", Session("UserID"), sch_year, IPAddress)
    '        End If
    '        If revised.SelectedValue = "Y" Then
    '            objdl.exempt_revised_status(studentid, renid, "Revised", Session("UserID"), sch_year, IPAddress)

    '        End If

    '    Next
    'End Sub

    Protected Sub exemptedClick(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim btn As Button = CType(sender, Button)
            Dim gvr As GridViewRow = CType(btn.NamingContainer, GridViewRow)
            Dim i As Integer = gvr.RowIndex
            Dim retval As Integer = 0
            Dim studentid As String = gv_det.DataKeys(gv_det.Rows(i).RowIndex).Value.ToString
            Dim renid As String = gv_det.Rows(i).Cells(0).Text.ToString
            Dim sch_year As String = gv_det.Rows(i).Cells(2).Text.ToString
            Dim exempted As DropDownList = CType(gv_det.Rows(i).FindControl("ddlStatus"), DropDownList)


            retval = objdl.exempt_revised_status(studentid, renid, "Exempted", Session("UserID"), sch_year, IPAddress, exempted.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))

            If retval <> 0 Then
                msg = "updated"
                objdl.VBShowMess(msg)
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
    Protected Sub revisedClick(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim btn As Button = CType(sender, Button)
            Dim gvr As GridViewRow = CType(btn.NamingContainer, GridViewRow)
            Dim i As Integer = gvr.RowIndex

            Dim studentid As String = gv_det.DataKeys(gv_det.Rows(i).RowIndex).Value.ToString
            Dim renid As String = gv_det.Rows(i).Cells(0).Text.ToString
            Dim sch_year As String = gv_det.Rows(i).Cells(2).Text.ToString
            Dim revised As DropDownList = CType(gv_det.Rows(i).FindControl("ddlStatus1"), DropDownList)
            Dim retval As Integer = 0
            retval = objdl.exempt_revised_status(studentid, renid, "Revised", Session("UserID"), sch_year, IPAddress, revised.SelectedValue, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))


            If retval <> 0 Then
                msg = "updated"
                objdl.VBShowMess(msg)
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


    Protected Sub btn_savestat_Click(sender As Object, e As EventArgs) Handles btn_savestat.Click
        Try
            Dim doc_str As String
            doc_str = ""
            For i = 0 To GVDocument.Rows.Count - 1 Step 1

                Dim chb As HtmlInputCheckBox = CType(GVDocument.Rows(i).FindControl("chb"), HtmlInputCheckBox)


                '    Dim chb As CheckBox = CType(GVDocument.Rows(i).FindControl("chb"), CheckBox)
                If chb.Checked = True Then
                    If doc_str = "" Then
                        doc_str = GVDocument.DataKeys(i).Value.ToString
                    Else
                        doc_str = doc_str + "," + GVDocument.DataKeys(i).Value.ToString
                    End If

                End If

            Next
            Dim retval As Integer = 0
            If Session("ren") = "Y" Then
                ' retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("strid")))
                retdiff = ddl_ren.SelectedValue
                Session("retdiff") = retdiff
                ' retdiff = Session("retdiff")

                retval = objdl.insert_review(Session("stu"), retdiff, doc_str, Session("UserID"), Session("FullName"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            Else
                retval = objdl.insert_review(Session("stu"), 0, doc_str, Session("UserID"), Session("FullName"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))

            End If
            If retval <> 0 Then
                msg = "updated"
                objdl.VBShowMess(msg)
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

    Protected Sub rbl_stream_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_stream.SelectedIndexChanged

    End Sub

    Protected Sub ddl_yr_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_yr.SelectedIndexChanged

    End Sub
End Class