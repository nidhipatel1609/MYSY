Imports Microsoft.Reporting.WebForms
Imports Microsoft.Reporting.WebForms.DrillthroughEventArgs
Imports System.Data.SqlClient
Imports System.Data.DataSet
Imports System.Security.Policy

Imports System.IO

Public Class uni_gv_update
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
        'Session("Designation") = "OSD"
        'If Session("Designation") <> "OSD" Then
        '    Response.Redirect("Frm_Admin.aspx")
        'End If






    End Sub

  




    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            'Session("StudentId") = "1H114B700051"
            'Session("name") = "PANDEY ANKIT SOMENDRAKUMAR"
            '  bind_year(DDLYear)
            ' university()
            officeid = Convert.ToInt64(Session("OfficeID"))
            ' officeid = 69560
            DDLstu.Items.Insert(0, New ListItem("--Select Student--", "-1"))
            ds2 = objdl.Get_UniCode_by_SSOId(officeid)

            If ds2.Tables(0).Rows.Count > 0 Then

                officeid = Convert.ToInt32(ds2.Tables(0).Rows(0)("University_Code"))
                Session("UniID") = officeid
                ' ddl_uni.SelectedValue = Session("UniID")
                ' all_Programe(ddl_uni.SelectedValue)
                'institute()
                bind2()

            Else

                Msg = "Please contact MYSY Cordinator to map your university"
                objdl.VBShowMess(Msg)


            End If

        Else
            Dim str As String = Request.QueryString("un")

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


        Dim NoOfRows As Integer = GrdUpdl.Rows.Count
        For i = 0 To NoOfRows - 1
            'Dim did As String = CType(GVDocument.Row(i).FindControl("Doc_Id"), Text).Text
            Dim Did As String = GrdUpdl.DataKeys(GrdUpdl.Rows(i).RowIndex).Value.ToString
            'Dim status As String = CType(GVDocument.Rows(i).FindControl("lblstatus"), Label).Text
            Dim ddl As Label = CType(GrdUpdl.Rows(i).FindControl("lblsrno"), Label)
            Dim txt_rem As TextBox = CType(GrdUpdl.Rows(i).FindControl("txt_enroll"), TextBox)
            Dim ID As String = ddl.Text
            'objdl.Update_DocStatus(strid, Did, status)
            'objdl.Update_DocStatus(ViewState("strid"), Did, status, Session("UserName"), txt_rem.Text)
            objadd.StudentId = ID
            objadd.Enroll_no = txt_enroll.Text
            objdl.update_fresh_uni(objadd)
        Next

        ' txt_seatno.Focus()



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
            ' Response.Redirect("Frm_home_renew.aspx")
            'fetch_admissiondata(Session("StudentId"))

            Response.Redirect("uni_update_enroll.aspx")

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

        Dim sqlparam(3) As SqlParameter


        sqlparam(0) = New SqlParameter("@UniCode", Session("UniID"))
        sqlparam(1) = New SqlParameter("@progcode", -1)
        sqlparam(2) = New SqlParameter("@InstCode", -1)
        sqlparam(3) = New SqlParameter("@CourseID", -1)

        ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_UniWise_pro_Enrollment_Summary", sqlparam)


        RV_Enrollment.LocalReport.ReportPath = ".\Rpt_Uniwise_Enrollment summery_test.rdlc"

        Dim Unco As Integer = Convert.ToInt32(Session("UniID"))

        'Dim uni As New ReportParameter("uni", Unco)
        'RV_Enrollment.LocalReport.SetParameters(uni)

        'Dim pro As New ReportParameter("pro", -1)
        'RV_Enrollment.LocalReport.SetParameters(pro)
        'Dim ins As New ReportParameter("ins", -1)
        'RV_Enrollment.LocalReport.SetParameters(ins)
        'Dim cou As New ReportParameter("cou", -1)
        'RV_Enrollment.LocalReport.SetParameters(cou)

        Dim reportDSDetail As ReportDataSource
        reportDSDetail = New ReportDataSource("DS_Enroll", ds_record.Tables(0))



    

        RV_Enrollment.LocalReport.DataSources.Clear()
        RV_Enrollment.LocalReport.DataSources.Add(reportDSDetail)
   

        RV_Enrollment.LocalReport.Refresh()



    End Sub


    Protected Sub RV_Enrollment_Drillthrough(sender As Object, e As Microsoft.Reporting.WebForms.DrillthroughEventArgs) Handles RV_Enrollment.Drillthrough
        Dim obj As DBmanager = New DBmanager
        Dim localReport As LocalReport
        localReport = DirectCast(e.Report, LocalReport)
        Dim objr As ReportParameterInfoCollection
        Dim ds As New DataSet()

        
        objr = localReport.GetParameters()
        Dim coursecode, instcode As Integer
        Dim ds2 As DataSet

        coursecode = Convert.ToInt32(objr.Item(3).Values(0).ToString())
        instcode = Convert.ToInt32(objr.Item(2).Values(0).ToString())
        ds2 = objdl.Bind_DDLstu_institute_course_fresh(instcode, coursecode)

        DDLstu.Items.Clear()
        If ds2.Tables(0).Rows.Count > 0 Then
            DDLstu.DataSource = ds2.Tables(0)
            DDLstu.DataTextField = "Student"
            DDLstu.DataValueField = "StudentId"
            DDLstu.DataBind()
        End If

        Label2.Text = ds2.Tables(0).Rows(0)("Student").ToString()
        TextBox1.Text = ds2.Tables(0).Rows(0)("Student").ToString()
        'Exit Sub




        Dim Sqlparam(3) As SqlParameter

        Sqlparam(0) = New SqlParameter("@UniCode", Session("UniID"))
        Sqlparam(1) = New SqlParameter("@progcode", -1)
        Sqlparam(2) = New SqlParameter("@InstCode", -1)
        Sqlparam(3) = New SqlParameter("@CourseID", -1)

        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_UniWise_pro_Enrollment_Summary", Sqlparam)
        Dim reportDSDetail As ReportDataSource
        reportDSDetail = New ReportDataSource("DS_Enroll", ds.Tables(0))
        localReport.DataSources.Add(reportDSDetail)


        'Else
        'objr = localReport.GetParameters()
        'Dim Sqlparam(1) As SqlParameter
        'Try

        '    Sqlparam(0) = New SqlParameter("@Title", objr.Item(0).Values(0).ToString())
        '    Sqlparam(1) = New SqlParameter("@group ", objr.Item(1).Values(0).ToString())
        '    ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Total_GroupWise_count_sub", Sqlparam)
        '    reportDSDetail = New ReportDataSource("DataSet1", ds.Tables(0))
        '    localReport.DataSources.Add(reportDSDetail)
        'Catch ex As Exception
        '    objdl.VBShowMess("NullReferenceException: " & ex.Message)

        'End Try









        '' Pnl_data.Visible = True


        'End If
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

                Dim bankinfo As String
                bankinfo = ds.Tables(0).Rows(0)("BANK_NM").ToString() + " " + ds.Tables(0).Rows(0)("ADDRESS").ToString() + " " + ds.Tables(0).Rows(0)("DISTRICT_NM").ToString() + " " + ds.Tables(0).Rows(0)("CITY_NM").ToString() + " " + ds.Tables(0).Rows(0)("STATE_NM").ToString() + " " + ds.Tables(0).Rows(0)("STATE_NM").ToString()
                '   lbl_bank_info.Text = bankinfo

                Dim bankifsc As String
                bankifsc = ds.Tables(0).Rows(0)("BANK_IFSC_CD").ToString()
                ' lbl_bnk_ifsc.Text = bankifsc

                Dim bankac As String
                bankac = ds.Tables(0).Rows(0)("Bank_AC").ToString()
                '
                Dim aadh As String
                aadh = ds.Tables(0).Rows(0)("aadhar_no").ToString()
                ' txt_aadhar.Text = aadh

                Dim rati As String
                rati = ds.Tables(0).Rows(0)("ration_card_no").ToString()
                ' txt_ration.Text = rati

                Dim enrnum As String
                enrnum = ds.Tables(0).Rows(0)("Enroll_no").ToString()
                lbl_en_no.Text = enrnum
         


            End If
         

        Catch ex As Exception
        End Try
    End Sub




End Class