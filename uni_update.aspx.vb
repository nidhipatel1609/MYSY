Imports System.Data.SqlClient
Imports System.Data.DataSet
Imports System.Security.Policy



Public Class uni_update
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objadd As New Renewal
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









    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        'If Session("name") = Nothing Or Session("name") = "" Then
        '    '  Response.Redirect("Frm_Stu_Login.aspx")
        'End If
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            'Session("StudentId") = "1H114B700051"
            'Session("name") = "PANDEY ANKIT SOMENDRAKUMAR"
            bind_year(DDLYear)
            university()
            institute()
            'Session("flag") = 0
            '' Added 03/MARCH/2015 and On 22/JUL/2015 - It hanged to True
            ''btn_save.Enabled = False
            ''btn_save.Enabled = True
            ' '' Added 03/MARCH/2015 and On 22/JUL/2015 - It hanged to True
            ''If ds.Tables.Count > 0 Then
            'retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
            ''bind_yr(ddl_ren_yr, Session("StudentId"))
            'fetch_renewdata(Session("StudentId"))
            'Check_renew_lock(Session("StudentId"), retdiff)
            ' setnodata(Page.Controls)
            'ds = objdl.Bind_Stu_register_Data(Session("StudentId"))
            'If ds.Tables(0).Rows.Count > 0 Then
            '    university()
            '    bind_district(ddl_dist)
            '    fetch_admissiondata(Session("StudentId"))
            '    check_Admission_loak(Session("StudentId"))
            'If btn_lock.Enabled = False Then
            '    btn_ApplPRINT.Enabled = True
            'Else
            '    btn_ApplPRINT.Enabled = False
            'End If

        Else
            'Msg = "First Fill The Application Form"
            'objdl.VBShowMess(Msg)
            ''Session("Msg") = Msg
            'Response.Redirect("frm_stu_Registration.aspx")



            '-----------------------------------------------------------------

        End If
        'End If

        'btn_ApplPRINT.Attributes.Add("onclick", "window.open('~/Reports/Frm_PrintForm.aspx?StudentId=' & '1114B703943');")






    End Sub

    Public Sub stu_bind()
        Dim yrno As Integer
        Dim instcode As Integer
        Dim dss As DataSet
        If DDLInstitute.SelectedItem.Text <> "--Select Institute--" Then
            yrno = Convert.ToInt32(DDLYear.SelectedValue)
            instcode = Convert.ToInt32(DDLInstitute.SelectedValue)

            DDLstu.Items.Clear()
            dss = objdl.Bind_DDLstu_institute(yrno, instcode)
            DDLstu.DataSource = dss
            DDLstu.DataTextField = "Student"
            DDLstu.DataValueField = "student_id"
            DDLstu.DataBind()


        Else
            DDLstu.Items.Clear()


        End If

        DDLstu.Items.Insert(0, New ListItem("--Select Student--", "-1"))



    End Sub

    Public Sub university()
        SqlStr = "Y_Bind_university_sp"
        objdl.DDLFill(SqlStr, "University_Name", "University_Code", DDLUni)

        If DDLUni.Items.Count > 1 Then
            DDLUni.Items.Insert(DDLUni.Items.Count, New ListItem("Other", "0"))
        Else
            DDLUni.Items.Insert(1, New ListItem("Other", "0"))
        End If

        DDLstu.Items.Clear()
        DDLstu.Items.Insert(0, New ListItem("--Select Student--", "-1"))
        DDLInstitute.Items.Insert(0, New ListItem("--Select Institute--", "-1"))
        'DDLUni.Items.Insert(0, New ListItem("--Select University--", "-1"))
        'DDLUni.Items.Insert(DDLUni.Items.Count, New ListItem("Other", "0"))

    End Sub

    Public Sub institute()
        Dim yrno As Integer
        Dim instcode As Integer
        Dim dss As DataSet
        If DDLUni.SelectedItem.Text <> "--Select University--" Then
            yrno = Convert.ToInt32(DDLUni.SelectedValue)
            DDLInstitute.Items.Clear()
            dss = objdl.Bind_DDLstu_institute_by_uni(yrno)
            DDLInstitute.DataSource = dss
            DDLInstitute.DataTextField = "Instute_Name"
            DDLInstitute.DataValueField = "Institute_Code"
            DDLInstitute.DataBind()


        Else

            DDLInstitute.Items.Clear()

        End If
        DDLInstitute.Items.Insert(0, New ListItem("--Select Institute--", "-1"))


    End Sub
    Public Sub fetch_renewdata(ByVal stid As String)
        Try

            retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))

            'retdiff = Convert.ToInt32(ds.Tables(0).Rows(0).Item(0).ToString())
            'retdiff = Convert.ToInt32(retdiff)
            If retdiff <> 0 Then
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
                    ds3 = objdl.Loadyr(stid, "A_Get_Rmain_Yr")
                    reyrno = ds3.Tables(0).Rows(0)("ID").ToString()
                    Session("reyrno") = reyrno

                    ds2 = objdl.Bind_Stu_renew_data_uni(stid, retdiff, reyrno)
                    'bind_yr(ddl_ren_yr, Session("StudentId"))



                    lbl_ren_yr.Text = ds3.Tables(0).Rows(0)("ID").ToString() + " (" + ds3.Tables(0).Rows(0)("byear").ToString() + ")"

                    incy = Convert.ToInt32(ds3.Tables(0).Rows(0)("yno"))
                    incy = incy
                    If incy = 1 Then
                        inc1 = 1
                        inc2 = 2

                    ElseIf incy = 2 Then
                        inc1 = 3
                        inc2 = 4
                    ElseIf incy = 3 Then
                        inc1 = 5
                        inc2 = 6
                    ElseIf incy = 4 Then
                        inc1 = 7
                        inc2 = 8
                    ElseIf incy = 5 Then
                        inc1 = 9
                        inc2 = 10

                    End If



                    If ds2.Tables(0).Rows.Count > 0 Then


                        'ddl_ren_yr.SelectedValue = ds2.Tables(0).Rows(0)("renewal_yr_no")
                        'txt_stu_last_marks.Text = ds2.Tables(0).Rows(0)("percentage")
                        Dim examsys As String
                        Dim ressys As String
                        Dim pers As Integer
                        Dim pers1 As Integer
                        Dim pers2 As Integer
                        Dim grdout As String


                        '  Session("remdoc") = ds2.Tables(0).Rows(0)("Remain_Document")
                        examsys = ds2.Tables(0).Rows(0)("UExam_system")
                        ressys = ds2.Tables(0).Rows(0)("UResult_system")
                        pers = ds2.Tables(0).Rows(0)("Upercentage")
                        grdout = ds2.Tables(0).Rows(0)("USpi_from")

                        If ressys = "Y" Then
                            rbl_sys.SelectedValue = "1"


                            If examsys = "M" Then
                                rbl_result.SelectedValue = "1"
                                'rbl_result.Enabled = False
                                ma_row.Visible = True
                                m1.Visible = True
                                m_1_1.Text = ds2.Tables(0).Rows(0)("Usem1_obtain")
                                m_1_2.Text = ds2.Tables(0).Rows(0)("Usem1_tot")
                                m_1_3.Text = persentage(Convert.ToInt32(ds2.Tables(0).Rows(0)("Usem1_obtain")), Convert.ToInt32(ds2.Tables(0).Rows(0)("sem1_tot")))
                                sem1.Text = "Year " + incy.ToString()

                                'm3.Visible = True
                                'm_3_1.Text = pers
                                'sem3.Text = "Average Marks"


                            Else

                                rbl_result.SelectedValue = "0"
                                'rbl_result.Enabled = False
                                gr_row.Visible = True
                                gr1.Visible = True
                                g_1.Text = ds2.Tables(0).Rows(0)("Usem1_grd")
                                g_1_1.Text = ds2.Tables(0).Rows(0)("Usem1_eq")
                                ddl_g_1.SelectedValue = ds2.Tables(0).Rows(0)("USpi_from")
                                sem1.Text = "Year " + incy.ToString()

                                'gr3.Visible = True
                                'g_3.Text = pers
                                'ddl_g_3.Text = Convert.ToInt32(grdout)
                                'sp3.Text = "Average SPI"
                            End If


                        Else
                            rbl_sys.SelectedValue = "0"

                            If examsys = "M" Then
                                rbl_result.SelectedValue = "1"
                                'rbl_result.Enabled = False
                                ma_row.Visible = True
                                m1.Visible = True
                                m_1_1.Text = ds2.Tables(0).Rows(0)("Usem1_obtain")
                                m_1_2.Text = ds2.Tables(0).Rows(0)("Usem1_tot")
                                m_1_3.Text = persentage(Convert.ToInt32(ds2.Tables(0).Rows(0)("Usem1_obtain")), Convert.ToInt32(ds2.Tables(0).Rows(0)("Usem1_tot")))
                                m2.Visible = True
                                m_2_1.Text = ds2.Tables(0).Rows(0)("Usem2_obtain")
                                m_2_2.Text = ds2.Tables(0).Rows(0)("Usem2_tot")
                                m_2_3.Text = persentage(Convert.ToInt32(ds2.Tables(0).Rows(0)("Usem2_obtain")), Convert.ToInt32(ds2.Tables(0).Rows(0)("Usem2_tot")))
                                'm3.Visible = True
                                'm_3_1.Text = pers
                                'sem3.Text = "Average Marks"
                                sem1.Text = "Semester " + inc1.ToString()
                                sem2.Text = "Semester " + inc2.ToString()

                            Else
                                rbl_result.SelectedValue = "0"
                                'rbl_result.Enabled = False
                                gr_row.Visible = True
                                gr1.Visible = True
                                g_1.Text = ds2.Tables(0).Rows(0)("Usem1_grd")
                                g_1_1.Text = ds2.Tables(0).Rows(0)("Usem1_eq")
                                ddl_g_1.Text = ds2.Tables(0).Rows(0)("USpi_from")
                                gr2.Visible = True
                                g_2.Text = ds2.Tables(0).Rows(0)("Usem2_grd")
                                g_2_1.Text = ds2.Tables(0).Rows(0)("Usem2_eq")
                                ddl_g_2.Text = ds2.Tables(0).Rows(0)("USpi_from")
                                'gr3.Visible = True
                                'g_3.Text = pers
                                'ddl_g_3.Text = Convert.ToInt32(grdout)
                                'sp3.Text = "Average SPI"
                                sem1.Text = "Semester " + inc1.ToString()
                                sem2.Text = "Semester " + inc2.ToString()


                            End If



                        End If

                        rdl_attendance.SelectedValue = ds2.Tables(0).Rows(0)("UAtten_above75")
                        rdl_discipline.SelectedValue = ds2.Tables(0).Rows(0)("UDesp_action")

                        If rdl_discipline.SelectedValue = "Y" Then

                            dis1.Visible = True
                            txt_desp_det.Text = ds2.Tables(0).Rows(0)("Udesp_detail")

                        Else

                            dis1.Visible = False

                        End If

                        txt_tut_fees.Text = ds2.Tables(0).Rows(0)("UYr_Tut_Fees")
                        txt_oth_fees.Text = ds2.Tables(0).Rows(0)("UYr_Oth_Fees")
                        txt_Tot_fees.Text = ds2.Tables(0).Rows(0)("UYr_Tot_Fees")

                        btn_save.Text = "Update"
                        flag = 1
                    Else
                        btn_save.Text = "Save"
                        flag = 0


                    End If

                End If
            End If







        Catch ex As Exception
        End Try
    End Sub
    

    Public Function persentage(ByVal mar1 As Integer, ByVal mar2 As Integer) As Integer
        Dim pers As Integer

        pers = (mar1 / mar2) * 100
        Return pers

    End Function
    Public Function average(ByVal mar1 As Integer, ByVal mar2 As Integer) As Integer
        Dim pers As Integer

        pers = (mar1 + mar2) / 2
        Return pers

    End Function







    Public Sub bind_yr(ByVal ddl As DropDownList, ByVal stu As String)
        SqlStr = "A_Get_Rmain_Yr"
        objdl.DDLFillyr(SqlStr, "byear", "ID", ddl, stu)
        'ddl.Items.Insert(0, New ListItem("--Select Year--", 0))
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
            End If

            DisableInputs(ctrl.Controls)
            btn_cancel.Enabled = True

        Next
    End Sub
    'Private Sub setnodata(ByVal ctrls As ControlCollection)
    '    For Each ctrl As Control In ctrls
    '        If TypeOf ctrl Is Label Then
    '            If DirectCast(ctrl, TextBox).Text = "" Then
    '                DirectCast(ctrl, TextBox).Text = "--No Data--"
    '            End If

    '        End If

    '        setnodata(ctrl.Controls)
    '    Next
    'End Sub


    Public Sub subvalidation()




        If rbl_sys.SelectedValue = "1" Then

            If rbl_result.SelectedValue = "1" Then
                If m_1_1.Text = "" Then
                    objdl.VBShowMess("Please Enter obtained marks.")
                    m_1_1.Focus()
                    flag = 1
                    Exit Sub
                End If
                If m_1_2.Text = "" Then
                    objdl.VBShowMess("Please Enter total marks.")
                    m_1_2.Focus()
                    flag = 1
                    Exit Sub
                End If
            Else

                If g_1.Text = "" Then
                    objdl.VBShowMess("Please Enter obtained grades.")
                    g_1.Focus()
                    flag = 1
                    Exit Sub
                End If

                If g_1_1.Text = "" Then
                    objdl.VBShowMess("Please Enter Equivalent percentage.")
                    g_1_1.Focus()
                    flag = 1
                    Exit Sub
                End If


            End If

        Else

            If rbl_result.SelectedValue = "1" Then

                If m_1_1.Text = "" Then
                    objdl.VBShowMess("Please Enter obtained marks.")
                    m_1_1.Focus()
                    flag = 1
                    Exit Sub
                End If
                If m_1_2.Text = "" Then
                    objdl.VBShowMess("Please Enter total marks.")
                    m_1_2.Focus()
                    flag = 1
                    Exit Sub
                End If
                If m_2_1.Text = "" Then
                    objdl.VBShowMess("Please Enter obtained marks.")
                    m_2_1.Focus()
                    flag = 1
                    Exit Sub
                End If
                If m_2_2.Text = "" Then
                    objdl.VBShowMess("Please Enter total marks.")
                    m_2_2.Focus()
                    flag = 1
                    Exit Sub
                End If





            Else

                If g_1.Text = "" Then
                    objdl.VBShowMess("Please Enter obtained grades.")
                    g_1.Focus()
                    flag = 1
                    Exit Sub
                End If
                If g_2.Text = "" Then
                    objdl.VBShowMess("Please Enter obtained grades.")
                    g_2.Focus()
                    flag = 1
                    Exit Sub
                End If
                If g_1_1.Text = "" Then
                    objdl.VBShowMess("Please Enter Equivalent percentage.")
                    g_1_1.Focus()
                    flag = 1
                    Exit Sub
                End If
                If g_2_1.Text = "" Then
                    objdl.VBShowMess("Please Enter Equivalent percentage.")
                    g_2_1.Focus()
                    flag = 1
                    Exit Sub
                End If


            End If





        End If
    End Sub

    Public Sub validation()

        If Session("flag") <> 0 Then
            subvalidation()
        End If

        'If txt_aadhar.Text <> "" Then
        '    If txt_aadhar.Text.Length <> 12 Then

        '        objdl.VBShowMess("Please enter proper 12 digit Aadhar Card Number.")
        '        txt_aadhar.Focus()
        '        flag = 1
        '        Exit Sub
        '    End If
        'End If







        'If txt_ration.Text.Length <> 15 Then

        '    objdl.VBShowMess("Please enter correct 15 digit Ration Card Number.")
        '    txt_ration.Focus()
        '    flag = 1
        '    Exit Sub
        'End If





        If rbl_sys.SelectedValue <> "1" And rbl_sys.SelectedValue <> "0" Then

            objdl.VBShowMess("Please select exam system type.")
            flag = 1
            Exit Sub
        End If

        If rbl_result.SelectedValue <> "1" And rbl_result.SelectedValue <> "0" Then

            objdl.VBShowMess("Please select result system type.")
            flag = 1
            Exit Sub
        End If



        If rdl_attendance.SelectedValue <> "Y" And rdl_attendance.SelectedValue <> "N" Then

            objdl.VBShowMess("Please answer attendance inquiry.")
            flag = 1
            Exit Sub
        End If

        If rdl_discipline.SelectedValue <> "Y" And rdl_discipline.SelectedValue <> "N" Then

            objdl.VBShowMess("Please answer discipline inquiry.")
            flag = 1
            Exit Sub
        End If

        If rdl_discipline.SelectedValue = "Y" Then

            If txt_desp_det.Text = "" Then
                objdl.VBShowMess("Please enter discipline details.")
                txt_desp_det.Focus()
                flag = 1
                Exit Sub
            End If

        End If


        If txt_tut_fees.Text = "" Or txt_tut_fees.Text = "0" Then
            objdl.VBShowMess("Please enter tution fees.")
            txt_tut_fees.Focus()
            flag = 1
            Exit Sub
        End If


        'If txt_oth_fees.Text = "" Or txt_oth_fees.Text = "0" Then
        '    objdl.VBShowMess("Please enter other fees.")
        '    txt_oth_fees.Focus()
        '    flag = 1
        '    Exit Sub
        'End If


        If txt_Tot_fees.Text = "" Or txt_Tot_fees.Text = "0" Then
            objdl.VBShowMess("Please enter fees data.")
            txt_Tot_fees.Focus()
            flag = 1
            Exit Sub
        End If







    End Sub





    Public Sub Check_renew_lock(ByVal stid As String, ByVal renid As Integer, ByVal reyrno As Integer)
        Try
            Dim lock As String
            Dim ds As New DataSet



            ds = objdl.select_renew_unilock(stid, retdiff, reyrno)
            lock = ""
            If ds.Tables(0).Rows.Count > 0 Then
                lock = ds.Tables(0).Rows(0)("Univerificationlock").ToString()
                If lock = "N" Then
                    lbl_lock_status.Text = "Your Application is in Edit Mode"
                    '  fetch_renewdata(stid)
                    img_unlock.Visible = True
                    ing_lock.Visible = False
                    btn_save.Visible = True
                    btn_save.Text = "Update"

                ElseIf lock = "Y" Then
                    lbl_lock_status.Text = "Your Application is Locked"
                    ' fetch_renewdata(stid)
                    ing_lock.Visible = True
                    img_unlock.Visible = False
                    btn_save.Visible = True
                    btn_save.Text = "Update"
                    DisableInputs(Page.Controls)
                    objdl.VBShowMess("Your Application is locked so you can not update your data.")
                    'btn_cancel.Enabled = True

                End If
            Else
                lbl_lock_status.Text = "Your Application is in Fresh Mode"
                img_unlock.Visible = True
            End If
        Catch ex As Exception
        End Try
    End Sub




    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click

        Dim Rec_doc As String = "FE,RE,SC"

        validation()
        If flag = 1 Then
            Exit Sub
        End If
        ds3 = objdl.Loadyr(Session("StudentId"), "A_Get_Rmain_Yr")
        retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
        objadd.renewal_id = retdiff
        objadd.StudentId = Session("StudentId")
        objadd.renewal_yr_no = ds3.Tables(0).Rows(0)("ID")
        'objadd.percentage = txt_stu_last_marks.Text
        objadd.UYr_Tut_Fees = txt_tut_fees.Text


        If Not (txt_oth_fees.Text = "") Then
            objadd.UYr_Oth_Fees = txt_oth_fees.Text
        Else
            objadd.UYr_Oth_Fees = 0
        End If



        objadd.UYr_Tot_Fees = txt_Tot_fees.Text

        Dim mp1 As Single = 0
        Dim mp2 As Single = 0
        Dim mp3 As Single = 0






        'If Not (txt_aadhar.Text = "") Then
        '    objadd.aadhar_no = txt_aadhar.Text
        '    Rec_doc = Rec_doc + ",AD"
        'Else
        '    objadd.aadhar_no = 0
        'End If


        'If Not (txt_ration.Text = "") Then
        '    objadd.ration_card_no = txt_ration.Text
        '    Rec_doc = Rec_doc + ",RC"
        'Else
        '    objadd.ration_card_no = 0
        'End If







        If rbl_sys.SelectedValue = "1" Then

            objadd.UResult_system = "Y"
            ' Rec_doc = Rec_doc + ",LM"
            If rbl_result.SelectedValue = "1" Then


                objadd.Usem1_obtain = Convert.ToSingle(m_1_1.Text)
                objadd.Usem1_total = Convert.ToSingle(m_1_2.Text)

                objadd.Upercentage = Convert.ToSingle(m_1_3.Text)
                objadd.UExam_system = "M"



            Else
                objadd.Usem1_gr = Convert.ToSingle(g_1.Text)
                objadd.Usem1_eq = Convert.ToSingle(g_1_1.Text)
                objadd.Upercentage = Convert.ToSingle(g_1_1.Text)
                objadd.UExam_system = "G"
                objadd.USpi_from = Convert.ToInt32(ddl_g_1.SelectedValue)

            End If



        Else

            objadd.UResult_system = "S"
            ' Rec_doc = Rec_doc + ",EM,OM"
            If rbl_result.SelectedValue = "1" Then

                mp1 = Convert.ToSingle(m_1_3.Text)
                mp2 = Convert.ToSingle(m_2_3.Text)

                objadd.Usem1_obtain = Convert.ToSingle(m_1_1.Text)
                objadd.Usem1_total = Convert.ToSingle(m_1_2.Text)
                objadd.Usem2_obtain = Convert.ToSingle(m_2_1.Text)
                objadd.Usem2_total = Convert.ToSingle(m_2_2.Text)



                mp3 = (mp1 + mp2) / 2
                objadd.Upercentage = mp3
                objadd.UExam_system = "M"


            Else
                mp1 = Convert.ToSingle(g_1_1.Text)
                mp2 = Convert.ToSingle(g_2_1.Text)

                objadd.Usem1_gr = Convert.ToSingle(g_1.Text)
                objadd.Usem2_gr = Convert.ToSingle(g_2.Text)
                objadd.Usem1_eq = Convert.ToSingle(g_1_1.Text)
                objadd.Usem2_eq = Convert.ToSingle(g_2_1.Text)

                mp3 = (mp1 + mp2) / 2
                objadd.Upercentage = mp3
                objadd.UExam_system = "G"
                objadd.USpi_from = Convert.ToInt32(ddl_g_1.SelectedValue)

            End If


        End If


        objadd.UAtten_above75 = rdl_attendance.SelectedValue
        objadd.UDesp_action = rdl_discipline.SelectedValue

        If rdl_discipline.SelectedValue = "Y" Then

            objadd.Udesciplne_detail = txt_desp_det.Text


        Else
            objadd.Udesciplne_detail = ""


        End If


        'If Session("remdoc") = Nothing Then
        'objadd.Req_Document = Rec_doc
        'objadd.Remain_Document = Rec_doc
        'Else
        'objadd.Req_Document = Session("remdoc")
        'objadd.Remain_Document = Session("remdoc")
        'End If




        'objadd.aadhar_no = txt_aadhar.Text
        'objadd.ration_card_no = txt_ration.Text

        If btn_save.Text = "Save" Then
            retVal = objdl.update_renew_uni(objadd)
            If retVal <> 0 Then
                Msg = "Your Admission application has  been successfully registered."
                objdl.VBShowMess(Msg)
                ' Response.Redirect("Frm_home_renew.aspx")
                'fetch_admissiondata(Session("StudentId"))
                btn_save.Text = "Update"
                'Response.Redirect("Frm_home.aspx")

            Else
                Msg = "Your Admission application is not registered please try again."
                objdl.VBShowMess(Msg)
            End If

        Else
            retVal = objdl.update_renew_uni(objadd)

            If retVal <> 0 Then
                Msg = "Your Admission application has been successfully Updated.."
                objdl.VBShowMess(Msg)
                'Response.Redirect("Frm_home_renew.aspx")
                'fetch_admissiondata(Session("StudentId"))
            Else
                Msg = "Your Admission application is not registered please try again."
                objdl.VBShowMess(Msg)
            End If

        End If


    End Sub

    Protected Sub rbl_result_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_result.SelectedIndexChanged


        'm3.Visible = False
        'gr3.Visible = False
        If rbl_sys.SelectedValue = "1" Or rbl_sys.SelectedValue = "0" Then
            Session("flag") = 1
        End If

        If rbl_sys.SelectedValue = "1" Or rbl_sys.SelectedValue = "0" Then


            If rbl_result.SelectedValue = "1" Then
                ma_row.Visible = True
                gr_row.Visible = False

                If rbl_sys.SelectedValue = "1" Then
                    m1.Visible = True
                    m2.Visible = False
                    sem1.Text = "Year " + incy.ToString()

                    m_1_1.Text = ""
                    m_1_2.Text = ""
                    m_1_3.Text = ""


                Else
                    m1.Visible = True
                    m2.Visible = True
                    m_1_1.Text = ""
                    m_1_2.Text = ""
                    m_1_3.Text = ""
                    m_2_1.Text = ""
                    m_2_2.Text = ""
                    m_2_3.Text = ""
                    sem1.Text = "Semester " + inc1.ToString()
                    sem2.Text = "Semester " + inc2.ToString()
                End If

            Else
                ma_row.Visible = False
                gr_row.Visible = True


                If rbl_sys.SelectedValue = "1" Then
                    gr1.Visible = True
                    gr2.Visible = False
                    sp1.Text = "Year " + incy.ToString()
                    g_1.Text = ""
                    ddl_g_1.SelectedValue = "5"
                    g_1_1.Text = ""


                Else
                    gr1.Visible = True
                    gr2.Visible = True
                    sp1.Text = "Semester " + inc1.ToString()
                    sp2.Text = "Semester " + inc2.ToString()
                    g_1.Text = ""
                    ddl_g_1.SelectedValue = "5"
                    g_2.Text = ""
                    ddl_g_2.SelectedValue = "5"
                    g_1_1.Text = ""
                    g_2_1.Text = ""

                End If



            End If
        End If
    End Sub

    Protected Sub rbl_sys_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_sys.SelectedIndexChanged


        If rbl_result.SelectedValue = "1" Or rbl_result.SelectedValue = "0" Then
            Session("flag") = 1
        End If



        If rbl_result.SelectedValue = "1" Or rbl_result.SelectedValue = "0" Then



            If rbl_sys.SelectedValue = "1" Then
                If rbl_result.SelectedValue = "1" Then
                    ma_row.Visible = True
                    gr_row.Visible = False
                    m1.Visible = True
                    m2.Visible = False
                    ' m3.Visible = True
                    sem1.Text = "Year " + incy.ToString()

                    m_1_1.Text = ""
                    m_1_2.Text = ""
                    m_1_3.Text = ""

                Else
                    ma_row.Visible = False
                    gr_row.Visible = True
                    gr1.Visible = True
                    gr2.Visible = False
                    ' gr3.Visible = True
                    g_1.Text = ""
                    g_1_1.Text = ""
                    ddl_g_1.SelectedValue = "5"

                    sp1.Text = "Year " + incy.ToString()

                End If

            Else
                If rbl_result.SelectedValue = "1" Then
                    ma_row.Visible = True
                    gr_row.Visible = False
                    m1.Visible = True
                    m2.Visible = True
                    ' m3.Visible = True
                    m_1_1.Text = ""
                    m_1_2.Text = ""
                    m_1_3.Text = ""
                    m_2_1.Text = ""
                    m_2_2.Text = ""
                    m_2_3.Text = ""

                    sem1.Text = "Semester " + inc1.ToString()
                    sem2.Text = "Semester " + inc2.ToString()
                Else
                    ma_row.Visible = False
                    gr_row.Visible = True
                    gr1.Visible = True
                    gr2.Visible = True
                    ' gr3.Visible = True
                    g_1.Text = ""
                    ddl_g_1.SelectedValue = "5"
                    g_2.Text = ""
                    ddl_g_2.SelectedValue = "5"
                    g_1_1.Text = ""
                    g_2_1.Text = ""

                    sp1.Text = "Semester " + inc1.ToString()
                    sp2.Text = "Semester " + inc2.ToString()

                End If
            End If
        End If
    End Sub



    Protected Sub m_1_2_TextChanged(sender As Object, e As EventArgs) Handles m_1_2.TextChanged
        Dim m11 As Integer
        Dim m12 As Integer
        Dim m13 As Single

        If m_1_1.Text <> "" Then
            m11 = Convert.ToInt32(m_1_1.Text)
        Else
            m11 = 0
        End If
        If m_1_2.Text <> "" Then
            m12 = Convert.ToInt32(m_1_2.Text)
        Else
            m12 = 0
        End If


        If m12 <> 0 And m11 <= m12 Then

            m13 = (m11 / m12) * 100
            m_1_3.Text = m13.ToString()

            If rbl_sys.SelectedValue = "1" Then
                'm_3_1.Text = m13.ToString()
                'sem3.Text = "Average marks"

            End If


        Else
            m_1_3.Text = ""
            Msg = "Total can not be lesser than obtained marks"
            objdl.VBShowMess(Msg)
            m_1_2.Text = ""
            m_1_2.Focus()


        End If





    End Sub

    Protected Sub m_1_1_TextChanged(sender As Object, e As EventArgs) Handles m_1_1.TextChanged

        Dim m11 As Integer
        Dim m12 As Integer
        Dim m13 As Single

        If m_1_1.Text <> "" Then
            m11 = Convert.ToInt32(m_1_1.Text)
        Else
            m11 = 0
        End If
        If m_1_2.Text <> "" Then
            m12 = Convert.ToInt32(m_1_2.Text)
        Else
            m12 = 0
        End If

        If m_1_2.Text <> "" Then


            If m12 <> 0 And m11 <= m12 Then

                m13 = (m11 / m12) * 100
                m_1_3.Text = m13.ToString()

            Else

                m_1_3.Text = ""

                Msg = "Obtained marks can not be lesser than Total"
                objdl.VBShowMess(Msg)
            End If

        End If
        'm_1_2.Focus()
        SetFocus(m_1_2)


    End Sub

    Protected Sub m_2_1_TextChanged(sender As Object, e As EventArgs) Handles m_2_1.TextChanged

        Dim m21 As Integer
        Dim m22 As Integer
        Dim m23 As Single

        If m_2_1.Text <> "" Then
            m21 = Convert.ToInt32(m_2_1.Text)
        Else
            m21 = 0
        End If
        If m_2_2.Text <> "" Then
            m22 = Convert.ToInt32(m_2_2.Text)
        Else
            m22 = 0
        End If

        If m_2_2.Text <> "" Then


            If m22 <> 0 And m21 <= m22 Then

                m23 = (m21 / m22) * 100
                m_2_3.Text = m23.ToString()

            Else
                m_2_3.Text = ""
                Msg = "Obtained marks can not be lesser than Total"
                objdl.VBShowMess(Msg)
            End If
        End If
        m_2_2.Focus()
    End Sub

    Protected Sub m_2_2_TextChanged(sender As Object, e As EventArgs) Handles m_2_2.TextChanged
        Dim m21 As Integer
        Dim m22 As Integer
        Dim m23 As Single
        Dim m13 As Single
        Dim tot As Single

        If m_2_1.Text <> "" Then
            m21 = Convert.ToInt32(m_2_1.Text)
        Else
            m21 = 0
        End If
        If m_2_2.Text <> "" Then
            m22 = Convert.ToInt32(m_2_2.Text)
        Else
            m22 = 0
        End If


        If m22 <> 0 And m21 <= m22 Then

            m23 = (m21 / m22) * 100
            m_2_3.Text = m23.ToString()


            If m_1_3.Text <> "" Then
                m13 = m_1_3.Text
                tot = (m23 + m13) / 2
                'm_3_1.Text = tot
                'sem3.Text = "Average marks"


            End If



        Else
            m_2_3.Text = ""
            Msg = "Total can not be lesser than obtained marks"
            objdl.VBShowMess(Msg)
            m_2_2.Text = ""
            m_2_2.Focus()

        End If


    End Sub
















    Protected Sub ddl_g_1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_g_1.SelectedIndexChanged
        If rbl_sys.SelectedValue = "0" Then
            If ddl_g_1.SelectedValue = 5 Then
                ddl_g_2.SelectedValue = 5


            Else
                ddl_g_2.SelectedValue = 10


            End If

        End If


    End Sub

    Protected Sub ddl_g_2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_g_2.SelectedIndexChanged

        If rbl_sys.SelectedValue = "0" Then
            If ddl_g_2.SelectedValue = 5 Then
                ddl_g_1.SelectedValue = 5


            Else
                ddl_g_1.SelectedValue = 10


            End If
        End If




    End Sub

    Protected Sub rdl_discipline_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdl_discipline.SelectedIndexChanged
        If rdl_discipline.SelectedValue = "Y" Then
            dis1.Visible = True
            txt_desp_det.Text = ""
        Else
            dis1.Visible = False





        End If



    End Sub

    Protected Sub rdl_attendance_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Protected Sub g_1_TextChanged(sender As Object, e As EventArgs) Handles g_1.TextChanged

        Dim txtnum As Single = g_1.Text
        Dim ddlnum As Single = ddl_g_1.SelectedValue
        If ddlnum < txtnum Then
            Msg = "Obtained grades cannot be higher than total grades"
            objdl.VBShowMess(Msg)
            g_1.Text = ""
            g_1.Focus()
        End If




    End Sub

    Protected Sub g_2_TextChanged(sender As Object, e As EventArgs) Handles g_2.TextChanged

        Dim txtnum As Single = g_2.Text
        Dim ddlnum As Single = ddl_g_2.SelectedValue
        If ddlnum < txtnum Then
            Msg = "Obtained grades cannot be higher than total grades"
            objdl.VBShowMess(Msg)
            g_2.Text = ""
            g_2.Focus()
        End If


    End Sub

    Protected Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        Response.Redirect("Frm_home_renew.aspx")
    End Sub

    Protected Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click

        If DDLInstitute.SelectedItem.Text = "--Select Institute--" Or DDLstu.SelectedItem.Text = "--Select Student--" Then

            Msg = "Please select student.."
            objdl.VBShowMess(Msg)

        Else


            bind()
        End If



    End Sub


    Public Sub bind()

        Dim ds4 As DataSet

        divStudentDetails.Visible = True
        div1.Visible = True
        Session("StudentId") = DDLstu.SelectedValue
        Session("flag") = 0
        ' Added 03/MARCH/2015 and On 22/JUL/2015 - It hanged to True
        'btn_save.Enabled = False
        'btn_save.Enabled = True
        '' Added 03/MARCH/2015 and On 22/JUL/2015 - It hanged to True
        'If ds.Tables.Count > 0 Then
        retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
        Session("retdiff") = retdiff
        'bind_yr(ddl_ren_yr, Session("StudentId"))
        fetch_renewdata(Session("StudentId"))
        Check_renew_lock(Session("StudentId"), retdiff, Session("reyrno"))
        strid = Session("StudentId")

        ds4 = objdl.Check_StuID_ren(strid, retdiff)
        'If ds3.Tables(0).Rows(0)("StudentId") > 0 Then

        'If ds4.Tables(0).Rows.Count > 0 Then
        ' Pnl_login.Visible = False

        ds = objdl.Doc_Verification_ren(strid, retdiff)
        GVDocument.DataSource = ds
        GVDocument.DataBind()
        'End If

        'Dim ds As New DataSet
        'ds = objdl.Fetch_data(strid)
        'If ds.Tables(1).Rows.Count > 0 Then
        '    If ds.Tables(1).Rows(0)("DocVerfyLocked").ToString = "Y" Then


        '        If ds.Tables(0).Rows.Count > 0 Then
        '            divStudentDetails.Visible = True
        '            div1.Visible = True
        '            lbl_name.Text = ds.Tables(0).Rows(0)("Student").ToString
        '            lbl_cat.Text = ds.Tables(0).Rows(0)("cast_Sc_St").ToString
        '            lbl_maryr.Text = ds.Tables(0).Rows(0)("Martyr_tag").ToString
        '            lbl_gen.Text = ds.Tables(0).Rows(0)("Gender").ToString

        '            lbl_ph.Text = ds.Tables(0).Rows(0)("PH").ToString
        '            lbl_lr_tal.Text = ds.Tables(0).Rows(0)("Tribal_area").ToString
        '            lbl_col_dis.Text = ds.Tables(0).Rows(0)("District_name").ToString
        '            lbl_col_tal.Text = ds.Tables(0).Rows(0)("Taluka_name").ToString

        '            lbl_col_name.Text = ds.Tables(0).Rows(0)("Institute_name").ToString
        '            lbl_col_type.Text = ds.Tables(0).Rows(0)("Type_of_Institute").ToString
        '            lbl_Annual_Incm.Text = ds.Tables(0).Rows(0)("Total_Income").ToString
        '            lbl_tution_fees.Text = ds.Tables(0).Rows(0)("Yr_Tut_Fees").ToString
        '            lbl_Scholarship_apply.Text = ds.Tables(0).Rows(0)("Oth_Schp").ToString
        '            txt_enrol_No.Text = ds.Tables(0).Rows(0)("Enroll_no").ToString
        '            txt_eli_amt.Text = ds.Tables(0).Rows(0)("Eligible_amt_scholarship").ToString
        '            txt_fin_fee.Text = ds.Tables(0).Rows(0)("Final_tuition_fee").ToString

        '            If ds.Tables(0).Rows(0)("Tuition_fee_wiever").ToString <> "" Then
        '                rbl_tut_wier.SelectedValue = ds.Tables(0).Rows(0)("Tuition_fee_wiever").ToString
        '            End If
        '            If ds.Tables(0).Rows(0)("Other_Scholarship").ToString <> "" Then
        '                rbl_scho.SelectedValue = ds.Tables(0).Rows(0)("Other_Scholarship").ToString
        '            End If

        '            If rbl_scho.SelectedValue = "Y" Then
        '                lbl_remark.Visible = True
        '                txt_remark.Visible = True
        '                txt_remark.Text = ds.Tables(0).Rows(0)("Details_remarks").ToString
        '            Else
        '                lbl_remark.Visible = False
        '                txt_remark.Visible = False
        '                txt_remark.Text = ""
        '            End If
        '        Else
        '            objdl.VBShowMess("No Record Found")
        '            txt_seatno.Text = ""
        '            txt_stid.Text = ""
        '            divStudentDetails.Visible = False
        '            div1.Visible = False
        '            Exit Sub
        '        End If
        '    Else
        '        objdl.VBShowMess("Document is not Verified!!")
        '        txt_seatno.Text = ""
        '        txt_stid.Text = ""
        '        divStudentDetails.Visible = False
        '        div1.Visible = False
        '        Exit Sub
        '    End If
        'Else
        '    objdl.VBShowMess("No Record Found")
        '    txt_seatno.Text = ""
        '    txt_stid.Text = ""
        '    divStudentDetails.Visible = False
        '    div1.Visible = False
        '    Exit Sub
        'End If
    End Sub



    '  Protected Sub rbl_hrd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_hrd.SelectedIndexChanged
    ' divStudentDetails.Visible = False
    '  div1.Visible = False
    ' txt_seatno.Text = ""
    ' txt_stid.Text = ""

    ' If rbl_hrd.SelectedValue = 1 Then
    'Panel_keybord.Visible = True
    ' pnl_barcode.Visible = False
    '  txt_seatno.Focus()

    '   Else
    '    Panel_keybord.Visible = False
    '    pnl_barcode.Visible = True
    '    txt_stid.Focus()
    '  End If
    ' End Sub
    Protected Sub DownloadFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim id As String = CType(sender, LinkButton).CommandArgument
        'Dim str As String = "Installation_Note"
        download(id)

    End Sub
    Public Sub download(id1 As String)
        Dim id As String = id1
        Dim stid As String
        Dim f_name As String
        Dim contentType As String
        stid = Session("StudentId")
        retdiff = Session("retdiff")
        Dim file As DataTable = objdl.Download_Doc_ren(stid, id, retdiff)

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

            ' Send the file to the browser

            Response.AddHeader("Content-type", contentType)
            Response.AddHeader("Content-Disposition", "attachment;filename=" & f_name)
            Response.BinaryWrite(data)
            Response.Flush()
            Response.[End]()
        Else
            objdl.VBShowMess("Student has not Uploaded this Document")

        End If


    End Sub

    Protected Sub OnRowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVDocument.RowDataBound
        If (e.Row.RowType = DataControlRowType.DataRow) Then

            'Find the DropDownList in the Row
            '  Dim ddlStatus As DropDownList = CType(e.Row.FindControl("ddlStatus"), DropDownList)

            'ddlStatus.Items.Clear()

            '' ddlStatus.Items.Insert(0, New ListItem("---Select---", "S"))
            'ddlStatus.Items.Insert(0, New ListItem("Verification Success", "V"))
            'ddlStatus.Items.Insert(1, New ListItem("Verification Failed", "F"))
            'ddlStatus.Items.Insert(2, New ListItem("Verification Pending", "P"))

            ' Dim status As String = CType(e.Row.FindControl("lblstatus"), Label).Text

            'ddlStatus.SelectedValue = status

            '-------Added 13/Jun/2014 ---------'


            ' Dim ddl As DropDownList = DirectCast(sender, DropDownList)


            'If ddlStatus.SelectedValue = "F" Then

            '    ddlStatus.ForeColor = System.Drawing.Color.Red
            'End If
            'If ddlStatus.SelectedValue = "P" Then

            '    ddlStatus.ForeColor = System.Drawing.Color.Blue
            'End If
            'If ddlStatus.SelectedValue = "V" Then

            '    ddlStatus.ForeColor = System.Drawing.Color.Green
            'End If
        End If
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

    Protected Sub txt_tut_fees_TextChanged(sender As Object, e As EventArgs) Handles txt_tut_fees.TextChanged
        Dim m21 As Integer
        Dim m22 As Integer
        Dim m23 As Single

        If txt_tut_fees.Text <> "" Then
            m21 = Convert.ToInt32(txt_tut_fees.Text)
        Else
            m21 = 0
        End If
        If txt_oth_fees.Text <> "" Then
            m22 = Convert.ToInt32(txt_oth_fees.Text)
        Else
            m22 = 0
        End If

        m23 = m21 + m22
        txt_Tot_fees.Text = m23

        txt_oth_fees.Focus()
    End Sub

    Protected Sub txt_oth_fees_TextChanged(sender As Object, e As EventArgs) Handles txt_oth_fees.TextChanged

        Dim m21 As Integer
        Dim m22 As Integer
        Dim m23 As Single

        If txt_tut_fees.Text <> "" Then
            m21 = Convert.ToInt32(txt_tut_fees.Text)
        Else
            m21 = 0
        End If
        If txt_oth_fees.Text <> "" Then
            m22 = Convert.ToInt32(txt_oth_fees.Text)
        Else
            m22 = 0
        End If

        m23 = m21 + m22
        txt_Tot_fees.Text = m23

        'txt_oth_fees.Focus()
    End Sub

    Protected Sub DDLYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLYear.SelectedIndexChanged


    End Sub

    Protected Sub DDLInstitute_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLInstitute.SelectedIndexChanged
        stu_bind()
    End Sub

    Protected Sub DDLUni_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLUni.SelectedIndexChanged
        institute()
    End Sub

    Protected Sub btnLock_Click(sender As Object, e As EventArgs) Handles btnLock.Click

        validation()
        If flag = 1 Then
            Exit Sub
        End If
        ds3 = objdl.Loadyr(Session("StudentId"), "A_Get_Rmain_Yr")
        retdiff = Convert.ToInt32(objdl.get_renew_year_diff(Session("StudentId")))
        objadd.renewal_id = retdiff
        objadd.StudentId = Session("StudentId")
        objadd.renewal_yr_no = ds3.Tables(0).Rows(0)("ID")
        objdl.update_renew_unilock(objadd)
        objdl.VBShowMess("Details has been locked...")
        btn_save.Enabled = False
        btnLock.Enabled = False


    End Sub
End Class