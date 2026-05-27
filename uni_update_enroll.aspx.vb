Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.Data.DataSet
Imports System.Security.Policy

Public Class uni_update_enroll
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objadd As New Registration
    Dim retVal As Long
    Dim retdiff As Integer
    Dim ds As New DataSet
    Dim ds2 As New DataSet
    Dim ds3 As New DataSet
    Dim Msg As String
    Dim remdoc, reyrno As String
    Dim SqlStr As String
    Dim studentid As String
    Dim flag As Int16 = 0
    Dim flag2 As Int16

    Dim loss As String = "N"
    Shared incy As Integer
    Shared inc1 As Integer
    Shared inc2 As Integer



    Dim rdr As SqlDataReader
    'Dim ds As New DataSet
    Dim da As New SqlDataAdapter
    '  Dim con As New SqlConnection("Server=10.159.65.21\SQL2009R2;uid=sa;password=sa123;database=CMScholarship;pooling=true;language=british english")
    Dim message As String
    Dim sb As New System.Text.StringBuilder()
    'Dim flag As Int16 = 0
    Dim ds1 As New DataSet



    'Dim objdl As New Registration_DB
    Dim strid As String
    'Dim message As String
    Dim objent As New Registration
    'Dim retVal As Long
    'Dim Msg As String
    'Dim flag As Int16 = 0

    Dim officeid As Integer







    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        'If Session("name") = Nothing Or Session("name") = "" Then
        '    Response.Redirect("Frm_Admin.aspx")
        'End If
        'If Session("OfficeID") = Nothing Or Session("OfficeID") = "" Then
        '    Response.Redirect("Frm_Admin.aspx")
        'End If
        'Session("UserName") = "Ashish"
        'Session("Designation") = "OSD"
        'Session("DesignationID") = 1873
        'Session("OfficeID") = 69560
        'Session("DesignationID") = 1873
        'If Session("DesignationID") <> 1873 Then
        '    Response.Redirect("Frm_Admin.aspx")

        'End If

        'Session("StudentId") = "1H114B700051"
        'Session("name") = "PANDEY ANKIT SOMENDRAKUMAR"
        'bind_year(DDLYear)
        'officeid = 69560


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


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            bind_commi(DropDownList1)
            university()
            officeid = Convert.ToInt64(Session("OfficeID"))


            ds2 = objdl.Get_UniCode_by_SSOId(officeid)

            If ds2.Tables(0).Rows.Count > 0 Then

                officeid = Convert.ToInt32(ds2.Tables(0).Rows(0)("University_Code"))
                Session("UniID") = officeid
                ddl_uni.SelectedValue = Session("UniID")
                all_Programe(ddl_uni.SelectedValue)
                'institute()
                bind2()

            Else

                Msg = "Please contact MYSY Cordinator to map your university"
                objdl.VBShowMess(Msg)


            End If

        Else
            

        End If
        
    End Sub

    Public Sub bind_commi(ByVal ddl As DropDownList)


        Dim sqlstr As String
        sqlstr = "A_get_commi_for activescheme"
        objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)


        'officeid = 69560



        'ddl.Enabled = False


        'cid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))


    End Sub
    Public Sub stu_bind()
        Dim unicode As Integer
        Dim progcode As Integer
        Dim instcode As Integer
        Dim coursecode As Integer



        Dim dss As DataSet
        unicode = Convert.ToInt32(ddl_uni.SelectedValue)
        progcode = Convert.ToInt32(ddl_programe.SelectedValue)
        instcode = Convert.ToInt32(ddl_institute.SelectedValue)
        coursecode = Convert.ToInt32(ddl_course.SelectedValue)

        dss = objdl.Bind_student_select_for_enroll(unicode, progcode, instcode, coursecode)
        DDLstu.Items.Clear()
        If dss.Tables(0).Rows.Count > 0 Then
            DDLstu.DataSource = dss
            DDLstu.DataTextField = "Student"
            DDLstu.DataValueField = "StudentId"
            DDLstu.DataBind()
        End If



    End Sub



    'Public Sub stu_bind()
    '    Dim coursecode As Integer
    '    Dim instcode As Integer
    '    Dim dss As DataSet

    '    If ddl_course.SelectedItem.Text = "--All Branch--" Then


    '        If ddl_institute.SelectedItem.Text <> "--Select Institute--" Then
    '            'yrno = Convert.ToInt32(DDLYear.SelectedValue)
    '            instcode = Convert.ToInt32(ddl_institute.SelectedValue)
    '            dss = objdl.Bind_DDLstu_institute_fresh(instcode)
    '            DDLstu.Items.Clear()
    '            If dss.Tables(0).Rows.Count > 0 Then
    '                DDLstu.DataSource = dss
    '                DDLstu.DataTextField = "Student"
    '                DDLstu.DataValueField = "StudentId"
    '                DDLstu.DataBind()
    '            End If
    '        Else
    '            DDLstu.Items.Clear()
    '        End If


    '    Else
    '        If ddl_institute.SelectedItem.Text <> "--Select Institute--" Then
    '            coursecode = Convert.ToInt32(ddl_course.SelectedValue)
    '            instcode = Convert.ToInt32(ddl_institute.SelectedValue)
    '            dss = objdl.Bind_DDLstu_institute_course_fresh(instcode, coursecode)
    '            DDLstu.Items.Clear()
    '            If dss.Tables(0).Rows.Count > 0 Then
    '                DDLstu.DataSource = dss
    '                DDLstu.DataTextField = "Student"
    '                DDLstu.DataValueField = "StudentId"
    '                DDLstu.DataBind()
    '            End If
    '        Else
    '            DDLstu.Items.Clear()
    '        End If


    '    End If



    '    DDLstu.Items.Insert(0, New ListItem("--Select Student--", "-1"))



    'End Sub

    'Public Sub university()
    '    SqlStr = "Y_Bind_university_sp"
    '    objdl.DDLFill(SqlStr, "University_Name", "University_Code", ddl_uni)

    '    If ddl_uni.Items.Count > 1 Then
    '        ddl_uni.Items.Insert(ddl_uni.Items.Count, New ListItem("Other", "0"))
    '    Else
    '        ddl_uni.Items.Insert(1, New ListItem("Other", "0"))
    '    End If

    '    DDLstu.Items.Clear()
    '    DDLstu.Items.Insert(0, New ListItem("--Select Student--", "-1"))
    '    ddl_institute.Items.Insert(0, New ListItem("--Select Institute--", "-1"))
    '    'DDLUni.Items.Insert(0, New ListItem("--Select University--", "-1"))
    '    'DDLUni.Items.Insert(DDLUni.Items.Count, New ListItem("Other", "0"))

    'End Sub

    'Public Sub institute()
    '    Dim yrno As Integer
    '    Dim unicode As Integer
    '    Dim dss As DataSet
    '    If ddl_uni.SelectedItem.Text <> "--Select University--" Then
    '        unicode = Convert.ToInt32(ddl_uni.SelectedValue)
    '        ddl_institute.Items.Clear()
    '        dss = objdl.Bind_DDLstu_institute_by_uni(unicode)
    '        ddl_institute.DataSource = dss
    '        ddl_institute.DataTextField = "Instute_Name"
    '        ddl_institute.DataValueField = "Institute_Code"
    '        ddl_institute.DataBind()


    '    Else

    '        ddl_institute.Items.Clear()

    '    End If
    '    ddl_institute.Items.Insert(0, New ListItem("--Select Institute--", "-1"))


    'End Sub


    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click







        objadd.StudentId = Session("StudentId")

        If txt_enroll.Text = "" Then
            Msg = "Please enter Enrollment number.."
            objdl.VBShowMess(Msg)
            txt_enroll.Focus()
        Else
            objadd.Enroll_no = txt_enroll.Text
        End If




        retVal = objdl.update_fresh_uni(objadd)
        If retVal <> 0 Then
            Msg = "Your Admission application has  been successfully Saved."
            objdl.VBShowMess(Msg)
            bind()
            ' Response.Redirect("Frm_home_renew.aspx")
            'fetch_admissiondata(Session("StudentId"))
            DDLstu.Focus()

            'Response.Redirect("uni_update_enroll.aspx")

        Else
            Msg = "Your Admission application is not Saved please try again."
            objdl.VBShowMess(Msg)
        End If




    End Sub



    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("Frm_Admin.aspx")
    End Sub

    Protected Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click

        Dim str As String

        If (DropDownList1.SelectedValue = -1) Then
            Msg = "Please select Department.."
            objdl.VBShowMess(Msg)
            Exit Sub
        End If

        If DDLstu.Items.Count > 0 Then
            If DDLstu.SelectedItem.Text <> "--Select Student--" Then
                bind()

            Else
                Msg = "Please select student.."
                objdl.VBShowMess(Msg)
            End If




        Else

            Msg = "Please select student.."
            objdl.VBShowMess(Msg)

        End If



    End Sub


    Public Sub bind()

        Dim ds4 As DataSet

        divStudentDetails.Visible = True
        div1.Visible = True
        Session("StudentId") = DDLstu.SelectedValue
        Session("flag") = 0

        'bind_yr(ddl_ren_yr, Session("StudentId"))
        fetch_renewdata(Session("StudentId"))

        strid = Session("StudentId")









    End Sub
    Public Sub bind2()
        RV_Enrollment.ShowParameterPrompts = False
        RV_Enrollment.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        RV_Enrollment.SizeToReportContent = True
        RV_Enrollment.ShowRefreshButton = True
        RV_Enrollment.ShowToolBar = True
        RV_Enrollment.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record As DataSet

        Dim sqlparam(2) As SqlParameter


        sqlparam(0) = New SqlParameter("@UniCode", Session("UniID"))
        sqlparam(1) = New SqlParameter("@InstCode", -1)
        sqlparam(2) = New SqlParameter("@CourseID", -1)

        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "UniWise_Enrollment_Summary", sqlparam)


        RV_Enrollment.LocalReport.ReportPath = ".\Rpt_UniWise_Enrollment_Summary.rdlc"

        Dim reportDSDetail As ReportDataSource
        reportDSDetail = New ReportDataSource("DS_Enroll", ds_record.Tables(0))


        RV_Enrollment.LocalReport.DataSources.Clear()
        RV_Enrollment.LocalReport.DataSources.Add(reportDSDetail)



        RV_Enrollment.LocalReport.Refresh()



    End Sub


    Public Sub fetch_renewdata(ByVal stid As String)
        Try

            ' retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

            'retdiff = Convert.ToInt32(ds.Tables(0).Rows(0).Item(0).ToString())
            'retdiff = Convert.ToInt32(retdiff)
            ' If retdiff <> 0 Then
            ds = objdl.Bind_Stu_renew_info(Session("StudentId"))
            If ds.Tables(0).Rows.Count > 0 Then
                lbl_name.Text = ds.Tables(0).Rows(0)("Student").ToString()
                lbl_hscyr.Text = ds.Tables(0).Rows(0)("Gender").ToString()

                If ds.Tables(0).Rows(0)("University_Code") <> 0 Then
                    lbl_uni.Text = ds.Tables(0).Rows(0)("University_Name")
                Else
                    lbl_uni.Text = ds.Tables(0).Rows(0)("Oth_University")

                End If

                If ds.Tables(0).Rows(0)("Programe_Code") <> 0 Then
                    lbl_programe.Text = ds.Tables(0).Rows(0)("Programe_Name")
                Else
                    lbl_programe.Text = ds.Tables(0).Rows(0)("Oth_Programe")

                End If

                If ds.Tables(0).Rows(0)("Institute_Code") <> 0 Then
                    lbl_inst.Text = ds.Tables(0).Rows(0)("Instute_Name")
                Else
                    lbl_inst.Text = ds.Tables(0).Rows(0)("Oth_Institute")

                End If

                If ds.Tables(0).Rows(0)("Course_Code") <> 0 Then
                    lbl_course.Text = ds.Tables(0).Rows(0)("Course_Name")
                Else
                    lbl_course.Text = ds.Tables(0).Rows(0)("Oth_Course")

                End If

                If ds.Tables(0).Rows(0)("Type_Instute").ToString() = "G" Then
                    lbl_Type_inst.Text = "Goverment"
                ElseIf ds.Tables(0).Rows(0)("Type_Instute").ToString() = "A" Then
                    lbl_Type_inst.Text = "Grant-in-Aid"
                Else
                    lbl_Type_inst.Text = "Self Financed"
                End If

                Dim amount As String
                amount = ds.Tables(0).Rows(0)("Yr_Tot_Fees").ToString()
                lbl_pre_fees.Text = amount

                Dim schoamo As String
                schoamo = ds.Tables(0).Rows(0)("Eligible_amt_scholarship").ToString()
                '   lbl_pre_eli_amt.Text = schoamo

                'Dim bankinfo As String
                'bankinfo = ds.Tables(0).Rows(0)("BANK_NM").ToString() + " " + ds.Tables(0).Rows(0)("ADDRESS").ToString() + " " + ds.Tables(0).Rows(0)("DISTRICT_NM").ToString() + " " + ds.Tables(0).Rows(0)("CITY_NM").ToString() + " " + ds.Tables(0).Rows(0)("STATE_NM").ToString() + " " + ds.Tables(0).Rows(0)("STATE_NM").ToString()
                ''   lbl_bank_info.Text = bankinfo

                Dim bankifsc As String
                bankifsc = ds.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()
                ' lbl_bnk_ifsc.Text = bankifsc

                Dim bankac As String
                bankac = ds.Tables(0).Rows(0)("Bank_AC").ToString()
                '  lbl_bnk_act.Text = bankac







                Dim aadh As String
                aadh = ds.Tables(0).Rows(0)("aadhar_no").ToString()
                ' txt_aadhar.Text = aadh

                Dim rati As String
                rati = ds.Tables(0).Rows(0)("ration_card_no").ToString()
                ' txt_ration.Text = rati

                Dim enrnum As String
                enrnum = ds.Tables(0).Rows(0)("Enroll_no").ToString()
                lbl_en_no.Text = enrnum
                'lbl_talukaa.Text = ds.Tables(0).Rows(0)("Taluka").ToString()
                'lbl_dist.Text = ds.Tables(0).Rows(0)("District_name").ToString()



                'lbl_pincode.Text = ds.Tables(0).Rows(0)("Inst_Pincode").ToString()


                '=======================if any last renew data inserted=================


            End If
            'End If







        Catch ex As Exception
        End Try
    End Sub









    Public Sub bind_board(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Bind_Board_sp"
        objdl.DDLFill(sqlstr, "Name", "id", ddl)

    End Sub
    Public Sub bind_year(ByVal ddl As DropDownList)
        Dim sqlstr As String
        sqlstr = "Y_Get_Controlyear"
        objdl.GetYear(sqlstr, "year1", "id", ddl)
        ddl.SelectedValue = Year(Now())
    End Sub



    'Protected Sub DDLYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLYear.SelectedIndexChanged


    'End Sub

    Protected Sub DDLInstitute_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_institute.SelectedIndexChanged

        '  bind_Course(ddl_programe.SelectedValue)
        stu_bind()
    End Sub

    Protected Sub DDLUni_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_uni.SelectedIndexChanged

        all_Programe(ddl_uni.SelectedValue)

    End Sub



    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles btn_save.Click

    End Sub



    Public Sub all_Programe(ByVal ddlD As Int16)

        SqlStr = "A_Bind_all_Programe_sp"
        objdl.DDLFillPALL(SqlStr, "Programe_Name", "Programe_Code", ddl_programe, ddlD)
        ddl_programe.Items.Insert(0, New ListItem("--Select Programme--", "-1"))
        ddl_programe.Items.Insert(ddl_programe.Items.Count, New ListItem("Other", "0"))
        ddl_programe.SelectedValue = -1
    End Sub


    Public Sub Programe(ByVal ddlD As Int16, ByVal sdt As Integer)

        SqlStr = "A_Bind_Programe_sp"
        objdl.DDLFillP(SqlStr, "Programe_Name", "Programe_Code", ddl_programe, ddlD, sdt)
        ddl_programe.Items.Insert(0, New ListItem("--Select Programme--", "-1"))
        ddl_programe.Items.Insert(ddl_programe.Items.Count, New ListItem("Other", "0"))
        ddl_programe.SelectedValue = -1
    End Sub
    Public Sub Istitute(ByVal ddlD As Int16, ByVal ddlUni As Int16)

        SqlStr = "A_Bind_Instiute_sp"
        objdl.DDLFillI(SqlStr, "Instute_Name", "Institute_Code", ddl_institute, ddlD, ddlUni)
        ddl_institute.Items.Insert(0, New ListItem("--Select Institute--", "-1"))
        If ddl_institute.Items.Count > 1 Then
            ddl_institute.Items.Insert(ddl_institute.Items.Count, New ListItem("Other", "0"))
        Else
            ddl_institute.Items.Insert(1, New ListItem("Other", "0"))
        End If

        ddl_institute.SelectedValue = -1

    End Sub
    Protected Sub ddl_programe_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_programe.SelectedIndexChanged
        Istitute(ddl_programe.SelectedValue, ddl_uni.SelectedValue)
        bind_Course(ddl_programe.SelectedValue, DropDownList1.SelectedValue)
        DDLstu.Items.Clear()
    End Sub
    Public Sub institute()
        SqlStr = "V_bind_instute"
        objdl.DDLFill(SqlStr, "Instute_Name", "Institute_Code", ddl_institute)
        ddl_institute.Items.Insert(0, New ListItem("--Select Institute--", "-1"))
        ddl_institute.Items.Insert(ddl_institute.Items.Count, New ListItem("Other", "0"))

    End Sub
    Public Sub bind_Course(ByVal ddl As Int16, ByVal ddlctdt As String)
        SqlStr = "A_Bind_Course_sp"
        objdl.DDLFillCourse(SqlStr, "Course_Name", "CourseID", ddl_course, ddl, ddlctdt)

        ddl_course.Items.Insert(0, New ListItem("Other", "0"))
        ddl_course.Items.Insert(0, New ListItem("--All Branch--", -1))
        'Txt_oth_course.Visible = False
        'Txt_oth_course.Text = ""
    End Sub
    Public Sub university()
        SqlStr = "Y_Bind_university_sp"
        objdl.DDLFill(SqlStr, "University_Name", "University_Code", ddl_uni)
        ddl_uni.Items.Insert(0, New ListItem("--Select University--", "-1"))
        ddl_uni.Items.Insert(ddl_uni.Items.Count, New ListItem("Other", "0"))

    End Sub

    Protected Sub ddl_course_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_course.SelectedIndexChanged
        stu_bind()
    End Sub

    Protected Sub DDLstu_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLstu.SelectedIndexChanged
        divStudentDetails.Visible = False
    End Sub
End Class