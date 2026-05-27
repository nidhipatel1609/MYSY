Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Web
Imports System.Web.Mvc

Public Class Registration_DB
    Inherits System.Web.UI.Page
    Dim Sql As String
    Dim DB As New DBManager
    Dim iRetVal As Long
    Dim RetDS As New DataSet
    Dim retadp As New SqlDataAdapter
    Dim str As String
    Dim Rettbl As DataTable
    Public Function insert_Registration(ByVal c As Registration, ByVal op As String) As Integer
        'Dim para(49) As SqlParameter

        Dim para(61) As SqlParameter '----Added 20/JUL/2015----'
        If op = "I" Then
            Sql = "Y_Student_RegistrationInsert_new"
        Else
            Sql = "Y_Student_RegistrationUpdate_new"
        End If




        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@HSCBoardId", c.HSCBoardId)
        para(2) = New SqlParameter("@HSCStreamId", c.HSCStreamId)

        'para(3) = New SqlParameter("@HSCYear", c.HSCYear)
        para(3) = New SqlParameter("@HSCSeatNo", c.HSCSeatNo)
        '  para(5) = New SqlParameter("@HSCMonth", c.HSCMonth)
        para(4) = New SqlParameter("@Gujcet_JEE", c.Gujcet_JEE)
        para(5) = New SqlParameter("@Student", c.Student)
        para(6) = New SqlParameter("@DOB", c.DOB)
        para(7) = New SqlParameter("@Gender", c.Gender)
        para(8) = New SqlParameter("@Category", c.Category)

        para(9) = New SqlParameter("@MobileNo", c.MobileNo)
        para(10) = New SqlParameter("@STDCode", c.STDCode)
        para(11) = New SqlParameter("@PhoneNo", c.PhoneNo)
        para(12) = New SqlParameter("@EmailID", c.EmailID)
        para(13) = New SqlParameter("@CAdd1", c.CAdd1)
        para(14) = New SqlParameter("@CCity", c.CCity)
        para(15) = New SqlParameter("@CDistID", c.CDistID)
        para(16) = New SqlParameter("@CTalukaID", c.CTalukaID)
        para(17) = New SqlParameter("@CPinCode", c.CPinCode)

        para(18) = New SqlParameter("@Father", c.Father)
        para(19) = New SqlParameter("@LossAs", c.LossAs)
        para(20) = New SqlParameter("@Martyr_PH", c.Martyr_PH)
        para(21) = New SqlParameter("@ServiceIn", c.ServiceIn)
        para(22) = New SqlParameter("@ISCitizen", c.ISCitizen)
        para(23) = New SqlParameter("@NameOfMother", c.NameOfMother)
        para(24) = New SqlParameter("@Total_Income", c.Total_Income)


        '  para(27) = New SqlParameter("@SDistID", c.SDistID)
        ' para(28) = New SqlParameter("@STalukaID", c.STalukaID)
        ' para(29) = New SqlParameter("@SVIllage", c.SVIllage)
        ' para(30) = New SqlParameter("@School_Name", c.School_Name)
        '  para(31) = New SqlParameter("@School_Address", c.school_address)
        ' para(32) = New SqlParameter("@School_LL_PhoneNo", c.School_LL_PhoneNo)
        '  para(33) = New SqlParameter("@Percentage", c.Percentage)
        '  para(34) = New SqlParameter("@Percentile", c.Percentile)

        para(25) = New SqlParameter("@Father_ServiceIn", c.Father_ServiceIn)
        para(26) = New SqlParameter("@Req_Doc", c.Req_Doc)
        para(27) = New SqlParameter("@Remain_Doc", c.RemainDoc)
        para(28) = New SqlParameter("@Father_Income", c.Father_Income)
        para(29) = New SqlParameter("@Mother_Income", c.Mother_Income)
        para(30) = New SqlParameter("@Other_Income", c.Other_Income)
        para(31) = New SqlParameter("@Bank_ID", DBNull.Value)
        para(32) = New SqlParameter("@Bank_AC", c.Bank_AC)
        'para(43) = New SqlParameter("@School_dist", c.School_dist)
        'para(44) = New SqlParameter("@School_taluka", c.School_taluka)

        para(33) = New SqlParameter("@std", c.std)
        para(34) = New SqlParameter("@PH", c.PH)
        para(35) = New SqlParameter("@Disability", c.Disability)
        para(36) = New SqlParameter("@Percentage_disability", c.Percentage_disability)
        para(37) = New SqlParameter("@bpl", c.bpl)
        para(38) = New SqlParameter("@bpl_cardNo", c.bpl_cardNo)
        para(39) = New SqlParameter("@Groups", c.Groups)

        '--- Added - 20/JUL/2015 ---'
        para(40) = New SqlParameter("@aadhar", c.aadhar_no)
        para(41) = New SqlParameter("@ration", c.ration_card_no)
        para(42) = New SqlParameter("@bplscore", c.bpl_score)
        para(43) = New SqlParameter("@EWardno", c.EWardno)
        '--- Added - 20/JUL/2015 ---'
        '-----ADDED - 05/Oct/2015--------'
        para(44) = New SqlParameter("@PAN_Mother", c.PAN_Mother)
        para(45) = New SqlParameter("@PAN_Father", c.PAN_Father)
        '-----ADDED - 05/Oct/2015--------'

        '-----ADDED - 29/Dec/2015--------'
        para(46) = New SqlParameter("@Pr_Sci", c.Pr_Sci)
        '-----ADDED - 29/Dec/2015--------'

        '-----ADDED - 11/Apr/2016--------'
        '   para(57) = New SqlParameter("@Diploma_type", c.Diploma_type)
        '-----ADDED - 11/Apr/2016--------'

        '-----ADDED - 01/Aug/2016--------'
        para(47) = New SqlParameter("@sch_year", c.sch_year)
        '-----ADDED - 01/Aug/2016--------'

        para(48) = New SqlParameter("@aadh_father", DBNull.Value)
        para(49) = New SqlParameter("@aadh_mother", DBNull.Value)
        para(50) = New SqlParameter("@reg_req", c.reg_req)
        para(51) = New SqlParameter("@comp_req", c.comp_req)

        para(52) = New SqlParameter("@Bank_name", c.Bank_name)
        para(53) = New SqlParameter("@Branch_name", c.Branch_name)
        para(54) = New SqlParameter("@Bank_ifsc_code", c.Bank_ifsc_code)
        para(55) = New SqlParameter("@Bank_district", c.Bank_district)
        para(56) = New SqlParameter("@STATE_CD", c.STATE_CD)
        para(57) = New SqlParameter("@Father_proffession_othr", c.Father_proffession_othr)
        para(58) = New SqlParameter("@Mother_proffession_othr", c.Mother_proffession_othr)
        para(59) = New SqlParameter("@itr_flag", "N")
        para(60) = New SqlParameter("@mob_Father", c.Father_mob)
        para(61) = New SqlParameter("@rationmemberid", c.ration_memberid)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function insert_Registration_delayed(ByVal c As Registration, ByVal op As String) As Integer
        'Dim para(49) As SqlParameter

        Dim para(60) As SqlParameter '----Added 20/JUL/2015----'
        If op = "I" Then
            Sql = "Y_Student_RegistrationInsert_new_delayed"
        Else
            Sql = "Y_Student_RegistrationUpdate_new_delayed"
        End If




        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@HSCBoardId", c.HSCBoardId)
        para(2) = New SqlParameter("@HSCStreamId", c.HSCStreamId)

        'para(3) = New SqlParameter("@HSCYear", c.HSCYear)
        para(3) = New SqlParameter("@HSCSeatNo", c.HSCSeatNo)
        '  para(5) = New SqlParameter("@HSCMonth", c.HSCMonth)
        para(4) = New SqlParameter("@Gujcet_JEE", c.Gujcet_JEE)
        para(5) = New SqlParameter("@Student", c.Student)
        para(6) = New SqlParameter("@DOB", c.DOB)
        para(7) = New SqlParameter("@Gender", c.Gender)
        para(8) = New SqlParameter("@Category", c.Category)

        para(9) = New SqlParameter("@MobileNo", c.MobileNo)
        para(10) = New SqlParameter("@STDCode", c.STDCode)
        para(11) = New SqlParameter("@PhoneNo", c.PhoneNo)
        para(12) = New SqlParameter("@EmailID", c.EmailID)
        para(13) = New SqlParameter("@CAdd1", c.CAdd1)
        para(14) = New SqlParameter("@CCity", c.CCity)
        para(15) = New SqlParameter("@CDistID", c.CDistID)
        para(16) = New SqlParameter("@CTalukaID", c.CTalukaID)
        para(17) = New SqlParameter("@CPinCode", c.CPinCode)

        para(18) = New SqlParameter("@Father", c.Father)
        para(19) = New SqlParameter("@LossAs", c.LossAs)
        para(20) = New SqlParameter("@Martyr_PH", c.Martyr_PH)
        para(21) = New SqlParameter("@ServiceIn", c.ServiceIn)
        para(22) = New SqlParameter("@ISCitizen", c.ISCitizen)
        para(23) = New SqlParameter("@NameOfMother", c.NameOfMother)
        para(24) = New SqlParameter("@Total_Income", c.Total_Income)


        '  para(27) = New SqlParameter("@SDistID", c.SDistID)
        ' para(28) = New SqlParameter("@STalukaID", c.STalukaID)
        ' para(29) = New SqlParameter("@SVIllage", c.SVIllage)
        ' para(30) = New SqlParameter("@School_Name", c.School_Name)
        '  para(31) = New SqlParameter("@School_Address", c.school_address)
        ' para(32) = New SqlParameter("@School_LL_PhoneNo", c.School_LL_PhoneNo)
        '  para(33) = New SqlParameter("@Percentage", c.Percentage)
        '  para(34) = New SqlParameter("@Percentile", c.Percentile)

        para(25) = New SqlParameter("@Father_ServiceIn", c.Father_ServiceIn)
        para(26) = New SqlParameter("@Req_Doc", c.Req_Doc)
        para(27) = New SqlParameter("@Remain_Doc", c.RemainDoc)
        para(28) = New SqlParameter("@Father_Income", c.Father_Income)
        para(29) = New SqlParameter("@Mother_Income", c.Mother_Income)
        para(30) = New SqlParameter("@Other_Income", c.Other_Income)
        para(31) = New SqlParameter("@Bank_ID", DBNull.Value)
        para(32) = New SqlParameter("@Bank_AC", c.Bank_AC)
        'para(43) = New SqlParameter("@School_dist", c.School_dist)
        'para(44) = New SqlParameter("@School_taluka", c.School_taluka)

        para(33) = New SqlParameter("@std", c.std)
        para(34) = New SqlParameter("@PH", c.PH)
        para(35) = New SqlParameter("@Disability", c.Disability)
        para(36) = New SqlParameter("@Percentage_disability", c.Percentage_disability)
        para(37) = New SqlParameter("@bpl", c.bpl)
        para(38) = New SqlParameter("@bpl_cardNo", c.bpl_cardNo)
        para(39) = New SqlParameter("@Groups", c.Groups)

        '--- Added - 20/JUL/2015 ---'
        para(40) = New SqlParameter("@aadhar", c.aadhar_no)
        para(41) = New SqlParameter("@ration", c.ration_card_no)
        para(42) = New SqlParameter("@bplscore", c.bpl_score)
        para(43) = New SqlParameter("@EWardno", c.EWardno)
        '--- Added - 20/JUL/2015 ---'
        '-----ADDED - 05/Oct/2015--------'
        para(44) = New SqlParameter("@PAN_Mother", c.PAN_Mother)
        para(45) = New SqlParameter("@PAN_Father", c.PAN_Father)
        '-----ADDED - 05/Oct/2015--------'

        '-----ADDED - 29/Dec/2015--------'
        para(46) = New SqlParameter("@Pr_Sci", c.Pr_Sci)
        '-----ADDED - 29/Dec/2015--------'

        '-----ADDED - 11/Apr/2016--------'
        '   para(57) = New SqlParameter("@Diploma_type", c.Diploma_type)
        '-----ADDED - 11/Apr/2016--------'

        '-----ADDED - 01/Aug/2016--------'
        para(47) = New SqlParameter("@sch_year", c.sch_year)
        '-----ADDED - 01/Aug/2016--------'

        para(48) = New SqlParameter("@aadh_father", DBNull.Value)
        para(49) = New SqlParameter("@aadh_mother", DBNull.Value)
        para(50) = New SqlParameter("@reg_req", c.reg_req)
        para(51) = New SqlParameter("@comp_req", c.comp_req)

        para(52) = New SqlParameter("@Bank_name", c.Bank_name)
        para(53) = New SqlParameter("@Branch_name", c.Branch_name)
        para(54) = New SqlParameter("@Bank_ifsc_code", c.Bank_ifsc_code)
        para(55) = New SqlParameter("@Bank_district", c.Bank_district)
        para(56) = New SqlParameter("@STATE_CD", c.STATE_CD)
        para(57) = New SqlParameter("@Father_proffession_othr", c.Father_proffession_othr)
        para(58) = New SqlParameter("@Mother_proffession_othr", c.Mother_proffession_othr)
        para(59) = New SqlParameter("@mob_Father", c.Father_mob)

        para(60) = New SqlParameter("@rationmemberid", c.ration_memberid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function Select_PrintID() As DataSet
        Sql = "Y_App_MaxPrintID"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function
    '===================================================== Aashish 17/08/2015===================================
    Public Function Select_PrintID_Ren() As DataSet
        Sql = "A_App_MaxPrintID_Ren"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function




    '============================================================================================================

    Public Function student_progress(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_select_progress"
        para(0) = New SqlParameter("@StudentId", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)



        Return RetDS

    End Function

    Public Function insert_studentdata(ByVal c As studata, ByVal userid As Integer, ByVal sch_year As Integer) As Integer
        'Dim para(49) As SqlParameter

        Dim para(17) As SqlParameter '----Added 20/JUL/2015----'

        Sql = "A_Studentdata_Insert"
        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@seatNo", c.seatNo)
        para(2) = New SqlParameter("@NameOfCandidate", c.NameOfCandidate)
        para(3) = New SqlParameter("@Gender", c.Gender)
        para(4) = New SqlParameter("@DateOfBirth", c.DateOfBirth)
        If c.MobileNo Is Nothing Then
            para(5) = New SqlParameter("@MobileNo", DBNull.Value)
        Else
            para(5) = New SqlParameter("@MobileNo", c.MobileNo)
        End If
        'para(5) = New SqlParameter("@MobileNo", c.MobileNo)

        If c.EmailID Is Nothing Then
            para(6) = New SqlParameter("@EmailID", DBNull.Value)
        Else
            para(6) = New SqlParameter("@EmailID", c.EmailID)
        End If

        ' para(6) = New SqlParameter("@EmailID", c.EmailID)

        If c.Category Is Nothing Then
            para(7) = New SqlParameter("@Category", DBNull.Value)
        Else
            para(7) = New SqlParameter("@Category", c.Category)
        End If

        ' para(7) = New SqlParameter("@Category", c.Category)

        If c.CAdd1 Is Nothing Then
            para(8) = New SqlParameter("@CAdd1", DBNull.Value)
        Else
            para(8) = New SqlParameter("@CAdd1", c.CAdd1)
        End If
        '   para(8) = New SqlParameter("@CAdd1", c.CAdd1)
        para(9) = New SqlParameter("@Percentage", c.Percentage)
        para(10) = New SqlParameter("@Percentile", c.Percentile)

        'para(11) = New SqlParameter("@Tot_Marks", c.Tot_Marks)
        'para(12) = New SqlParameter("@Obtain_Marks", c.Obtain_Marks)
        'para(13) = New SqlParameter("@SDistID", c.SDistID)
        'para(14) = New SqlParameter("@STalukaID", c.STalukaID)
        'para(15) = New SqlParameter("@School_Name", c.School_Name)
        'para(16) = New SqlParameter("@School_address", c.School_address)
        para(11) = New SqlParameter("@Stream", c.Stream)
        para(12) = New SqlParameter("@passing_year", c.passing_year)
        para(13) = New SqlParameter("@Board", c.Board)

        para(14) = New SqlParameter("@Eligible", c.Eligible)
        para(15) = New SqlParameter("@Std", c.Std)
        para(16) = New SqlParameter("@userid", userid)
        para(17) = New SqlParameter("@sch_year", sch_year)
        'para(22) = New SqlParameter("@School_Dist", c.School_Dist)
        'para(23) = New SqlParameter("@School_Taluka", c.School_Taluka)
        'para(24) = New SqlParameter("@SDistIDO", c.SDistIDO)
        'para(25) = New SqlParameter("@STalukaIDO", c.STalukaIDO)
        'para(26) = New SqlParameter("@Pr_Sci", c.Pr_Sci)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function


    Public Function A_set_active_HC(ByVal c As DataTable) As Integer
        Dim para(0) As SqlParameter
        Sql = "A_set_active_HC"
        para(0) = New SqlParameter("@HCD", c)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)

        Return iRetVal
    End Function
    Public Function A_get_active_HC() As DataSet
        Sql = "A_get_active_HC"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function

    Public Function A_get_rec_otp_for_mob(ByVal c As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_rec_otp_for_mob"
        para(0) = New SqlParameter("@Mobil", c)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function update_studentdata(ByVal c As studata) As Integer
        'Dim para(49) As SqlParameter

        Dim para(15) As SqlParameter '----Added 20/JUL/2015----'

        Sql = "A_Studentdata_update"
        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@seatNo", c.seatNo)
        para(2) = New SqlParameter("@NameOfCandidate", c.NameOfCandidate)
        para(3) = New SqlParameter("@Gender", c.Gender)
        para(4) = New SqlParameter("@DateOfBirth", c.DateOfBirth)
        para(5) = New SqlParameter("@MobileNo", c.MobileNo)
        para(6) = New SqlParameter("@EmailID", c.EmailID)
        para(7) = New SqlParameter("@Category", c.Category)
        para(8) = New SqlParameter("@CAdd1", c.CAdd1)
        para(9) = New SqlParameter("@Percentage", c.Percentage)
        para(10) = New SqlParameter("@Percentile", c.Percentile)

        'para(11) = New SqlParameter("@Tot_Marks", c.Tot_Marks)
        'para(12) = New SqlParameter("@Obtain_Marks", c.Obtain_Marks)
        'para(13) = New SqlParameter("@SDistID", c.SDistID)
        'para(14) = New SqlParameter("@STalukaID", c.STalukaID)
        'para(15) = New SqlParameter("@School_Name", c.School_Name)
        'para(16) = New SqlParameter("@School_address", c.School_address)
        para(11) = New SqlParameter("@Stream", c.Stream)
        para(12) = New SqlParameter("@passing_year", c.passing_year)
        para(13) = New SqlParameter("@Board", c.Board)

        para(14) = New SqlParameter("@Eligible", c.Eligible)
        para(15) = New SqlParameter("@Std", c.Std)

        'If c.School_Dist Is Nothing Then
        '    para(16) = New SqlParameter("@Pr_Sci", c.Pr_Sci)
        'Else
        '    para(16) = New SqlParameter("@Pr_Sci", c.Pr_Sci)

        'End If


        'If c.School_Taluka Is Nothing Then
        '    para(23) = New SqlParameter("@School_Taluka", DBNull.Value)
        'Else
        '    para(23) = New SqlParameter("@School_Taluka", c.School_Taluka)

        'End If


        'para(24) = New SqlParameter("@SDistIDO", c.SDistIDO)
        'para(25) = New SqlParameter("@STalukaIDO", c.STalukaIDO)
        'para(26) = New SqlParameter("@Pr_Sci", c.Pr_Sci)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function update_aadhar(ByVal studentid As String, ByVal aadhar As String) As Integer
        Dim para(1) As SqlParameter
        Sql = "A_update_aadhar"
        para(0) = New SqlParameter("@StudentId", studentid)
        para(1) = New SqlParameter("@aadhar", aadhar)



        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function





    'Public Function insert_BankInfo(ByVal c As Registration) As Integer
    '    Dim para(29) As SqlParameter
    '    Sql = "Y_Bank_infoInsert"
    '    para(0) = New SqlParameter("@StudentId", c.StudentId)
    '    para(1) = New SqlParameter("@SSCBoardId", c.SSCBoardId)
    '    para(2) = New SqlParameter("@SSC_School_Name", c.SSC_School_Name)
    '    para(3) = New SqlParameter("@SSCYear", c.SSCYear)
    '    para(4) = New SqlParameter("@SSC_Percentage", c.SSC_Percentage)
    '    para(5) = New SqlParameter("@Gaurdian_name", c.Gaurdian_name)
    '    para(6) = New SqlParameter("@Relation_applicnt", c.Relation_applicnt)
    '    para(7) = New SqlParameter("@Occupation", c.Occupation)
    '    para(8) = New SqlParameter("@Curnt_Address", c.Curnt_Address)
    '    para(9) = New SqlParameter("@Permnt_Address", c.Permnt_Address)
    '    para(10) = New SqlParameter("@House", c.House)
    '    para(11) = New SqlParameter("@Lengh_stay", c.Lengh_stay)
    '    para(12) = New SqlParameter("@Nature_Assest", c.Nature_Assest)
    '    para(13) = New SqlParameter("@Branch_code", c.Branch_code)
    '    para(14) = New SqlParameter("@Uni_name", c.Uni_name)
    '    para(15) = New SqlParameter("@Alloted_institute", c.Alloted_institute)
    '    para(16) = New SqlParameter("@Add_institute", c.Add_institute)
    '    para(17) = New SqlParameter("@Course_Name", c.Course_Name)
    '    para(18) = New SqlParameter("@Course_duration", c.Course_duration)
    '    para(19) = New SqlParameter("@Tution_fee", c.Tution_fee)
    '    para(20) = New SqlParameter("@Other_fee", c.Other_fee)
    '    para(21) = New SqlParameter("@DistID", c.DistID)
    '    para(22) = New SqlParameter("@Sercive", c.Sercive)
    '    para(23) = New SqlParameter("@Yr_Tution_fee", c.Yr_Tution_fee)
    '    para(24) = New SqlParameter("@Yr_Other_fee", c.Yr_Other_fee)
    '    para(25) = New SqlParameter("@Margin_mony", c.Margin_mony)
    '    para(26) = New SqlParameter("@KYC_proof", c.KYC_proof)
    '    para(27) = New SqlParameter("@KYC_no", c.KYC_no)
    '    para(28) = New SqlParameter("@KYC_proof_other", c.KYC_proof_other)
    '    para(29) = New SqlParameter("@loan", c.loan)









    '    iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


    '    Return iRetVal
    'End Function
    'Public Function Update_BankInfo(ByVal c As Registration) As Integer
    '    Dim para(29) As SqlParameter
    '    Sql = "Y_Bank_infoUpdate"
    '    para(0) = New SqlParameter("@StudentId", c.StudentId)
    '    para(1) = New SqlParameter("@SSCBoardId", c.SSCBoardId)
    '    para(2) = New SqlParameter("@SSC_School_Name", c.SSC_School_Name)
    '    para(3) = New SqlParameter("@SSCYear", c.SSCYear)
    '    para(4) = New SqlParameter("@SSC_Percentage", c.SSC_Percentage)
    '    para(5) = New SqlParameter("@Gaurdian_name", c.Gaurdian_name)
    '    para(6) = New SqlParameter("@Relation_applicnt", c.Relation_applicnt)
    '    para(7) = New SqlParameter("@Occupation", c.Occupation)
    '    para(8) = New SqlParameter("@Curnt_Address", c.Curnt_Address)
    '    para(9) = New SqlParameter("@Permnt_Address", c.Permnt_Address)
    '    para(10) = New SqlParameter("@House", c.House)
    '    para(11) = New SqlParameter("@Lengh_stay", c.Lengh_stay)
    '    para(12) = New SqlParameter("@Nature_Assest", c.Nature_Assest)
    '    para(13) = New SqlParameter("@Branch_code", c.Branch_code)
    '    para(14) = New SqlParameter("@Uni_name", c.Uni_name)
    '    para(15) = New SqlParameter("@Alloted_institute", c.Alloted_institute)
    '    para(16) = New SqlParameter("@Add_institute", c.Add_institute)
    '    para(17) = New SqlParameter("@Course_Name", c.Course_Name)
    '    para(18) = New SqlParameter("@Course_duration", c.Course_duration)
    '    para(19) = New SqlParameter("@Tution_fee", c.Tution_fee)
    '    para(20) = New SqlParameter("@Other_fee", c.Other_fee)
    '    para(21) = New SqlParameter("@DistID", c.DistID)
    '    para(22) = New SqlParameter("@Sercive", c.Sercive)
    '    para(23) = New SqlParameter("@Yr_Tution_fee", c.Yr_Tution_fee)
    '    para(24) = New SqlParameter("@Yr_Other_fee", c.Yr_Other_fee)
    '    para(25) = New SqlParameter("@Margin_mony", c.Margin_mony)
    '    para(26) = New SqlParameter("@KYC_proof", c.KYC_proof)
    '    para(27) = New SqlParameter("@KYC_no", c.KYC_no)
    '    para(28) = New SqlParameter("@KYC_proof_other", c.KYC_proof_other)
    '    para(29) = New SqlParameter("@loan", c.loan)






    '    iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


    '    Return iRetVal
    'End Function
    Public Function getdocs(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_stu_docs"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function get_adm_year(ByVal year As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_adm_year"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@year", year)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function getdocsren(ByVal stid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_get_stu_docs_ren"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function getothdocs(ByVal stid As String, ByVal docname As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_get_stu_oth_docs"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@docname", docname)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function checkemail(ByVal email As String, ByVal aadh As String, ByVal StudentId As String) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_get_stu_email_stat"                 '"GET_Student_RegistrationData_A"

        para(0) = New SqlParameter("@email", email)
        para(1) = New SqlParameter("@aadhaar", aadh)
        para(2) = New SqlParameter("@StudentId", StudentId)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function getothdocsren(ByVal stid As String, ByVal renid As Integer, ByVal docname As String) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_get_stu_oth_docs_ren"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renid", renid)
        para(2) = New SqlParameter("@docname", docname)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function getothpendocsren(ByVal stid As String, ByVal renid As Integer, ByVal docname As String) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_get_stu_oth_pen_docs_ren"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renid", renid)
        para(2) = New SqlParameter("@docname", docname)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function getothpendocspen(ByVal stid As String, ByVal docname As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_get_stu_oth_pen_docs"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)

        para(1) = New SqlParameter("@docname", docname)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function insert_BankInfo(ByVal c As Registration) As Integer
        Dim para(18) As SqlParameter
        Sql = "Y_Bank_infoInsert"
        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@SSCBoardId", c.SSCBoardId)
        para(2) = New SqlParameter("@SSC_School_Name", c.SSC_School_Name)
        para(3) = New SqlParameter("@SSCYear", c.SSCYear)
        para(4) = New SqlParameter("@SSC_Percentage", c.SSC_Percentage)
        para(5) = New SqlParameter("@Gaurdian_name", c.Gaurdian_name)
        para(6) = New SqlParameter("@Relation_applicnt", c.Relation_applicnt)
        para(7) = New SqlParameter("@Occupation", c.Occupation)
        para(8) = New SqlParameter("@Curnt_Address", c.Curnt_Address)
        para(9) = New SqlParameter("@Permnt_Address", c.Permnt_Address)
        para(10) = New SqlParameter("@House", c.House)
        para(11) = New SqlParameter("@Lengh_stay", c.Lengh_stay)
        para(12) = New SqlParameter("@Nature_Assest", c.Nature_Assest)
        para(13) = New SqlParameter("@Branch_code", c.Branch_code)
        'para(14) = New SqlParameter("@Uni_name", c.Uni_name)
        'para(15) = New SqlParameter("@Alloted_institute", c.Alloted_institute)
        'para(16) = New SqlParameter("@Add_institute", c.Add_institute)
        'para(17) = New SqlParameter("@Course_Name", c.Course_Name)
        'para(18) = New SqlParameter("@Course_duration", c.Course_duration)
        'para(19) = New SqlParameter("@Tution_fee", c.Tution_fee)
        'para(20) = New SqlParameter("@Other_fee", c.Other_fee)
        para(14) = New SqlParameter("@DistID", c.DistID)
        para(15) = New SqlParameter("@Sercive", c.Sercive)
        'para(23) = New SqlParameter("@Yr_Tution_fee", c.Yr_Tution_fee)
        'para(24) = New SqlParameter("@Yr_Other_fee", c.Yr_Other_fee)
        'para(25) = New SqlParameter("@Margin_mony", c.Margin_mony)
        para(16) = New SqlParameter("@KYC_proof", c.KYC_proof)
        para(17) = New SqlParameter("@KYC_no", c.KYC_no)
        para(18) = New SqlParameter("@KYC_proof_other", c.KYC_proof_other)
        'para(29) = New SqlParameter("@loan", c.loan)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Update_BankInfo(ByVal c As Registration) As Integer
        Dim para(18) As SqlParameter
        Sql = "Y_Bank_infoUpdate"
        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@SSCBoardId", c.SSCBoardId)
        para(2) = New SqlParameter("@SSC_School_Name", c.SSC_School_Name)
        para(3) = New SqlParameter("@SSCYear", c.SSCYear)
        para(4) = New SqlParameter("@SSC_Percentage", c.SSC_Percentage)
        para(5) = New SqlParameter("@Gaurdian_name", c.Gaurdian_name)
        para(6) = New SqlParameter("@Relation_applicnt", c.Relation_applicnt)
        para(7) = New SqlParameter("@Occupation", c.Occupation)
        para(8) = New SqlParameter("@Curnt_Address", c.Curnt_Address)
        para(9) = New SqlParameter("@Permnt_Address", c.Permnt_Address)
        para(10) = New SqlParameter("@House", c.House)
        para(11) = New SqlParameter("@Lengh_stay", c.Lengh_stay)
        para(12) = New SqlParameter("@Nature_Assest", c.Nature_Assest)
        para(13) = New SqlParameter("@Branch_code", c.Branch_code)
        'para(14) = New SqlParameter("@Uni_name", c.Uni_name)
        'para(15) = New SqlParameter("@Alloted_institute", c.Alloted_institute)
        'para(16) = New SqlParameter("@Add_institute", c.Add_institute)
        'para(17) = New SqlParameter("@Course_Name", c.Course_Name)
        'para(18) = New SqlParameter("@Course_duration", c.Course_duration)
        'para(19) = New SqlParameter("@Tution_fee", c.Tution_fee)
        'para(20) = New SqlParameter("@Other_fee", c.Other_fee)
        para(14) = New SqlParameter("@DistID", c.DistID)
        para(15) = New SqlParameter("@Sercive", c.Sercive)
        'para(23) = New SqlParameter("@Yr_Tution_fee", c.Yr_Tution_fee)
        'para(24) = New SqlParameter("@Yr_Other_fee", c.Yr_Other_fee)
        'para(25) = New SqlParameter("@Margin_mony", c.Margin_mony)
        para(16) = New SqlParameter("@KYC_proof", c.KYC_proof)
        para(17) = New SqlParameter("@KYC_no", c.KYC_no)
        para(18) = New SqlParameter("@KYC_proof_other", c.KYC_proof_other)
        'para(29) = New SqlParameter("@loan", c.loan)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Update_Registration(ByVal c As Registration) As Integer
        'Dim para(49) As SqlParameter

        '----2 Fields added - i.e. - aadhar_no and ration_card_no

        Dim para(47) As SqlParameter
        Sql = "Y_Student_RegistrationUpdate_new"
        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@HSCBoardId", c.HSCBoardId)
        para(2) = New SqlParameter("@HSCStreamId", c.HSCStreamId)

        'para(3) = New SqlParameter("@HSCYear", c.HSCYear)
        para(3) = New SqlParameter("@HSCSeatNo", c.HSCSeatNo)
        '  para(5) = New SqlParameter("@HSCMonth", c.HSCMonth)
        para(4) = New SqlParameter("@Gujcet_JEE", c.Gujcet_JEE)
        para(5) = New SqlParameter("@Student", c.Student)
        para(6) = New SqlParameter("@DOB", c.DOB)
        para(7) = New SqlParameter("@Gender", c.Gender)
        para(8) = New SqlParameter("@Category", c.Category)

        para(9) = New SqlParameter("@MobileNo", c.MobileNo)
        para(10) = New SqlParameter("@STDCode", c.STDCode)
        para(11) = New SqlParameter("@PhoneNo", c.PhoneNo)
        para(12) = New SqlParameter("@EmailID", c.EmailID)
        para(13) = New SqlParameter("@CAdd1", c.CAdd1)
        para(14) = New SqlParameter("@CCity", c.CCity)
        para(15) = New SqlParameter("@CDistID", c.CDistID)
        para(16) = New SqlParameter("@CTalukaID", c.CTalukaID)
        para(17) = New SqlParameter("@CPinCode", c.CPinCode)

        para(18) = New SqlParameter("@Father", c.Father)
        para(19) = New SqlParameter("@LossAs", c.LossAs)
        para(20) = New SqlParameter("@Martyr_PH", c.Martyr_PH)
        para(21) = New SqlParameter("@ServiceIn", c.ServiceIn)
        para(22) = New SqlParameter("@ISCitizen", c.ISCitizen)
        para(23) = New SqlParameter("@NameOfMother", c.NameOfMother)
        para(24) = New SqlParameter("@Total_Income", c.Total_Income)


        '  para(27) = New SqlParameter("@SDistID", c.SDistID)
        ' para(28) = New SqlParameter("@STalukaID", c.STalukaID)
        ' para(29) = New SqlParameter("@SVIllage", c.SVIllage)
        ' para(30) = New SqlParameter("@School_Name", c.School_Name)
        '  para(31) = New SqlParameter("@School_Address", c.school_address)
        ' para(32) = New SqlParameter("@School_LL_PhoneNo", c.School_LL_PhoneNo)
        '  para(33) = New SqlParameter("@Percentage", c.Percentage)
        '  para(34) = New SqlParameter("@Percentile", c.Percentile)

        para(25) = New SqlParameter("@Father_ServiceIn", c.Father_ServiceIn)
        para(26) = New SqlParameter("@Req_Doc", c.Req_Doc)
        para(27) = New SqlParameter("@Remain_Doc", c.RemainDoc)
        para(28) = New SqlParameter("@Father_Income", c.Father_Income)
        para(29) = New SqlParameter("@Mother_Income", c.Mother_Income)
        para(30) = New SqlParameter("@Other_Income", c.Other_Income)
        para(31) = New SqlParameter("@Bank_ID", c.Bank_ID)
        para(32) = New SqlParameter("@Bank_AC", c.Bank_AC)
        'para(43) = New SqlParameter("@School_dist", c.School_dist)
        'para(44) = New SqlParameter("@School_taluka", c.School_taluka)

        para(33) = New SqlParameter("@std", c.std)
        para(34) = New SqlParameter("@PH", c.PH)
        para(35) = New SqlParameter("@Disability", c.Disability)
        para(36) = New SqlParameter("@Percentage_disability", c.Percentage_disability)
        para(37) = New SqlParameter("@bpl", c.bpl)
        para(38) = New SqlParameter("@bpl_cardNo", c.bpl_cardNo)
        para(39) = New SqlParameter("@Groups", c.Groups)

        '--- Added - 20/JUL/2015 ---'
        para(40) = New SqlParameter("@aadhar", c.aadhar_no)
        para(41) = New SqlParameter("@ration", c.ration_card_no)
        para(42) = New SqlParameter("@bplscore", c.bpl_score)
        para(43) = New SqlParameter("@EWardno", c.EWardno)
        '--- Added - 20/JUL/2015 ---'
        '-----ADDED - 05/Oct/2015--------'
        para(44) = New SqlParameter("@PAN_Mother", c.PAN_Mother)
        para(45) = New SqlParameter("@PAN_Father", c.PAN_Father)
        '-----ADDED - 05/Oct/2015--------'

        '-----ADDED - 29/Dec/2015--------'
        para(46) = New SqlParameter("@Pr_Sci", c.Pr_Sci)
        '-----ADDED - 29/Dec/2015--------'

        '-----ADDED - 11/Apr/2016--------'
        '   para(57) = New SqlParameter("@Diploma_type", c.Diploma_type)
        '-----ADDED - 11/Apr/2016--------'

        '-----ADDED - 01/Aug/2016--------'
        para(47) = New SqlParameter("@sch_year", c.sch_year)
        '-----ADDED - 01/Aug/2016--------'

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)

        Return iRetVal
    End Function
    Public Function bnk_Verification_status(ByVal studentid As String, ByVal varify As String) As Integer
        Dim para(1) As SqlParameter
        Sql = "Y_Bank_Verification_Status_sp"
        para(0) = New SqlParameter("@StudentId", studentid)
        para(1) = New SqlParameter("@varify", varify)



        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function set_greiv_feed(ByVal Mobile As String, ByVal Seatno As String, ByVal stuname As String, ByVal feedback As String, ByVal userid As Integer) As Integer
        ' Try
        Dim param(4) As SqlParameter
        Sql = "A_set_greiv_feed"

        param(0) = New SqlParameter("@Mobile", Mobile)
        param(1) = New SqlParameter("@Seatno", Seatno)
        param(2) = New SqlParameter("@stuname", stuname)
        param(3) = New SqlParameter("@feedback", feedback)
        param(4) = New SqlParameter("@userid", userid)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function setOTPGenerated_g(ByVal Mobile As Decimal, ByVal studentid As String, ByVal OTP As String, ByVal IPAddress As String) As Integer
        ' Try
        Dim param(3) As SqlParameter
        Sql = "Y_OTPlogInsert_g"

        param(0) = New SqlParameter("@Mobile", Mobile)
        param(1) = New SqlParameter("@StudentId", studentid)
        param(2) = New SqlParameter("@OTP", OTP)
        param(3) = New SqlParameter("@Ipadd", IPAddress)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function



    Public Function setOTPGenerated(ByVal Mobile As Decimal, ByVal studentid As String, ByVal OTP As String, ByVal IPAddress As String) As Integer
        ' Try
        Dim param(3) As SqlParameter
        Sql = "Y_OTPlogInsert"

        param(0) = New SqlParameter("@Mobile", Mobile)
        param(1) = New SqlParameter("@StudentId", studentid)
        param(2) = New SqlParameter("@OTP", OTP)
        param(3) = New SqlParameter("@Ipadd", IPAddress)
        'param(4) = New SqlParameter("@department", department)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function
    Public Function insert_login(ByVal studentid As String, ByVal password As String, ByVal MobNo As String, ByVal marty As String, ByVal ph As String, ByVal cast As String, ByVal tribal As String, ByVal adm_year As Integer) As Integer
        ' Try
        Dim param(7) As SqlParameter
        Sql = "Y_StudentLogin_Insert"

        param(0) = New SqlParameter("@StudentId", studentid)
        param(1) = New SqlParameter("@password", password)
        param(2) = New SqlParameter("@MobNo", MobNo)
        param(3) = New SqlParameter("@Marty", marty)
        param(4) = New SqlParameter("@tribal", tribal)
        param(5) = New SqlParameter("@cast_Sc_St", cast)
        param(6) = New SqlParameter("@ph", ph)
        param(7) = New SqlParameter("@adm_year", adm_year)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function update_Aadhaar_bypass(ByVal studentid As String, ByVal userid As Integer, ByVal ip As String, ByVal remarks As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(6) As SqlParameter
        Sql = "A_update_Aadhaar_bypass"

        param(0) = New SqlParameter("@StudentId", studentid)
        param(1) = New SqlParameter("@userid", userid)
        param(2) = New SqlParameter("@IPAddress", ip)
        param(3) = New SqlParameter("@process", "Y")
        param(4) = New SqlParameter("@remarks", remarks)
        param(5) = New SqlParameter("@SSOdesID", SSOdesID)
        param(6) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function




    Public Function update_change_year(ByVal studentid As String, ByVal oldsch_yr As Integer, ByVal sch_yr As Integer, ByVal userid As Integer, ByVal ip As String, ByVal mp As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As DataSet
        ' Try
        Dim param(7) As SqlParameter
        Sql = "A_update_change_year"

        param(0) = New SqlParameter("@StudentId", studentid)
        param(1) = New SqlParameter("@oldsch_yr", oldsch_yr)
        param(2) = New SqlParameter("@sch_yr", sch_yr)
        param(3) = New SqlParameter("@userid", userid)
        param(4) = New SqlParameter("@IPAddress", ip)
        param(5) = New SqlParameter("@process", mp)
        param(6) = New SqlParameter("@SSOdesID", SSOdesID)
        param(7) = New SqlParameter("@SSOofficeID", SSOofficeID)
        'iRetVal = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, param)
        'Return iRetVal


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, param)
        Return RetDS

    End Function

    Public Function insert_login_delayed(ByVal studentid As String, ByVal password As String, ByVal MobNo As String, ByVal marty As String, ByVal ph As String, ByVal cast As String, ByVal tribal As String, ByVal adm_year As Integer) As Integer
        ' Try
        Dim param(7) As SqlParameter
        Sql = "A_StudentLogin_Insert_delayed"

        param(0) = New SqlParameter("@StudentId", studentid)
        param(1) = New SqlParameter("@password", password)
        param(2) = New SqlParameter("@MobNo", MobNo)
        param(3) = New SqlParameter("@Marty", marty)
        param(4) = New SqlParameter("@tribal", tribal)
        param(5) = New SqlParameter("@cast_Sc_St", cast)
        param(6) = New SqlParameter("@ph", ph)
        param(7) = New SqlParameter("@adm_year", adm_year)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function update_phase_detail(ByVal pname As Integer, ByVal ctdt As Integer, ByVal tbl As DataTable, ByVal aid As Integer, ByVal appyr As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer, ByVal SSOID As Integer) As Integer
        ' Try
        Dim param(7) As SqlParameter
        Sql = "A_update_student_phase_detail"

        param(0) = New SqlParameter("@pname", pname)
        param(1) = New SqlParameter("@ct_dt", ctdt)
        param(2) = New SqlParameter("@stulockdetail", tbl)
        param(3) = New SqlParameter("@appid", aid)
        param(4) = New SqlParameter("@appyr", appyr)
        param(5) = New SqlParameter("@SSOdesID", SSOdesID)
        param(6) = New SqlParameter("@SSOofficeID", SSOofficeID)
        param(7) = New SqlParameter("@SSOID", SSOID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function update_stu_bill_detail(ByVal billno As String, ByVal billid As Integer, ByVal ctdt As Integer, ByVal tbl As DataTable, ByVal aid As Integer, ByVal appyr As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer, ByVal SSOuserID As Integer, ByVal ren_id As Integer) As Integer
        ' Try
        Dim param(9) As SqlParameter
        Sql = "A_update_student_bill_detail"

        param(0) = New SqlParameter("@billno", billno)
        param(1) = New SqlParameter("@billid", billid)
        param(2) = New SqlParameter("@ct_dt", ctdt)
        param(3) = New SqlParameter("@stulockdetail", tbl)
        param(4) = New SqlParameter("@appid", aid)
        param(5) = New SqlParameter("@appyr", appyr)
        param(6) = New SqlParameter("@SSOdesID", SSOdesID)
        param(7) = New SqlParameter("@SSOofficeID", SSOofficeID)
        param(8) = New SqlParameter("@SSOuserID", SSOuserID)
        param(9) = New SqlParameter("@ren_id", ren_id)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function





    Public Function insert_student_benificaryveri_tbl(ByVal tbl As DataTable) As Integer
        ' Try
        Dim param(0) As SqlParameter
        Sql = "A_insert_student_benificaryveri_tbl"


        param(0) = New SqlParameter("@stulockdetail", tbl)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function



    Public Function create_batch(ByVal tbl As DataTable, ByVal phase_id As Integer, ByVal totalstu As Integer, ByVal GeneartebySSOdesiiD As Integer, ByVal GeneratebySSOofficeid As Integer, ByVal GeneratedbySSouserid As Integer, ByVal ct_dt As Integer, ByVal renwid As Integer) As Integer
        ' Try
        Dim param(7) As SqlParameter
        Sql = "PFMS_Create_batch"


        param(0) = New SqlParameter("@stulockdetail", tbl)
        param(1) = New SqlParameter("@phase_id", phase_id)
        param(2) = New SqlParameter("@totalstu", totalstu)
        param(3) = New SqlParameter("@GeneartebySSOdesiiD", GeneartebySSOdesiiD)

        param(4) = New SqlParameter("@GeneratebySSOofficeid", GeneratebySSOofficeid)
        param(5) = New SqlParameter("@GeneratedbySSouserid", GeneratedbySSouserid)
        param(6) = New SqlParameter("@ct_dt", ct_dt)
        param(7) = New SqlParameter("@renwid", renwid)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function PFMS_Create_Bill(ByVal tbl As DataTable, ByVal phase_id As Integer, ByVal totalstu As Integer, ByVal GeneartebySSOdesiiD As Integer, ByVal GeneratebySSOofficeid As Integer, ByVal GeneratedbySSouserid As Integer, ByVal ct_dt As Integer, ByVal totalamount As Integer, ByVal renwid As Integer, ByVal paymentmode As String) As Integer
        ' Try
        Dim param(9) As SqlParameter
        Sql = "PFMS_Create_Bill"


        param(0) = New SqlParameter("@stulockdetail", tbl)
        param(1) = New SqlParameter("@phase_id", phase_id)
        param(2) = New SqlParameter("@totalstu", totalstu)
        param(3) = New SqlParameter("@GeneartebySSOdesiiD", GeneartebySSOdesiiD)

        param(4) = New SqlParameter("@GeneratebySSOofficeid", GeneratebySSOofficeid)
        param(5) = New SqlParameter("@GeneratedbySSouserid", GeneratedbySSouserid)
        param(6) = New SqlParameter("@ct_dt", ct_dt)
        param(7) = New SqlParameter("@totalamount", totalamount)
        param(8) = New SqlParameter("@renwid", renwid)
        param(9) = New SqlParameter("@paymentmode", paymentmode)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function insert_phase_detail(ByVal pname As String, ByVal ctdt As Integer, ByVal aid As Integer, ByVal appyr As Integer, ByVal renid As Integer) As Integer
        ' Try
        Dim param(4) As SqlParameter
        Sql = "A_insert_phase_detail"
        param(0) = New SqlParameter("@pname", pname)
        param(1) = New SqlParameter("@ct_dt", ctdt)
        param(2) = New SqlParameter("@appid", aid)
        param(3) = New SqlParameter("@appyr", appyr)
        param(4) = New SqlParameter("@renid", renid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function insert_bill_detail(ByVal billno As String, ByVal ctdt As Integer, ByVal aid As Integer, ByVal appyr As Integer, ByVal renid As Integer, ByVal ssouserid As String, ByVal ssodesid As String, ByVal ssoofficeid As String) As Integer
        ' Try
        Dim param(7) As SqlParameter
        Sql = "A_insert_bill_detail"
        param(0) = New SqlParameter("@billno", billno)
        param(1) = New SqlParameter("@ct_dt", ctdt)
        param(2) = New SqlParameter("@appid", aid)
        param(3) = New SqlParameter("@appyr", appyr)
        param(4) = New SqlParameter("@renid", renid)

        param(5) = New SqlParameter("@ssouserid", ssouserid)
        param(6) = New SqlParameter("@ssodesid", ssodesid)
        param(7) = New SqlParameter("@ssoofficeid", ssoofficeid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function remove_phase_detail(ByVal pname As Integer, ByVal ctdt As Integer, ByVal aid As Integer, ByVal appyr As Integer) As Integer
        ' Try
        Dim param(3) As SqlParameter
        Sql = "A_remove_phase_detail"
        param(0) = New SqlParameter("@pid", pname)
        param(1) = New SqlParameter("@ct_dt", ctdt)
        param(2) = New SqlParameter("@appid", aid)
        param(3) = New SqlParameter("@appyr", appyr)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function unlock_phase(ByVal tbl As DataTable, ByVal aid As Integer, ByVal userid As Int64, ByVal fullname As String, ByVal IPAddress As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(6) As SqlParameter
        Sql = "A_unlock phase_by_kcg"

        'param(0) = New SqlParameter("@pname", pname)
        'param(1) = New SqlParameter("@ct_dt", ctdt)
        param(0) = New SqlParameter("@stulockdetail", tbl)
        param(1) = New SqlParameter("@appid", aid)
        param(2) = New SqlParameter("@userid", userid)
        param(3) = New SqlParameter("@FullName", fullname)
        param(4) = New SqlParameter("@IPAddress", IPAddress)
        param(5) = New SqlParameter("@SSOdesID", SSOdesID)
        param(6) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function send_to_kcg(ByVal tbl As DataTable, ByVal aid As Integer, ByVal SSOUserID As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(4) As SqlParameter
        Sql = "A_send_student_to_kcg"

        'param(0) = New SqlParameter("@pname", pname)
        'param(1) = New SqlParameter("@ct_dt", ctdt)
        param(0) = New SqlParameter("@stulockdetail", tbl)
        param(1) = New SqlParameter("@appid", aid)
        param(2) = New SqlParameter("@SSOUserID", SSOUserID)
        param(3) = New SqlParameter("@SSOdesID", SSOdesID)
        param(4) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function
    Public Function send_to_bank(ByVal tbl As DataTable, ByVal aid As Integer) As Integer
        ' Try
        Dim param(1) As SqlParameter
        Sql = "A_send_student_to_bank"

        'param(0) = New SqlParameter("@pname", pname)
        'param(1) = New SqlParameter("@ct_dt", ctdt)
        param(0) = New SqlParameter("@stulockdetail", tbl)
        param(1) = New SqlParameter("@appid", aid)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function remove_phase_detail(ByVal pname As Integer, ByVal tbl As DataTable, ByVal aid As Integer, ByVal appyr As Integer) As Integer
        ' Try
        Dim param(3) As SqlParameter
        Sql = "A_remove_student_phase_detail"

        param(0) = New SqlParameter("@pname", pname)
        'param(1) = New SqlParameter("@ct_dt", ctdt)
        param(1) = New SqlParameter("@stulockdetail", tbl)
        param(2) = New SqlParameter("@appid", aid)
        param(3) = New SqlParameter("@appyr", appyr)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function



    Public Function remove_bill_detail(ByVal billno As String, ByVal billid As Integer, ByVal tbl As DataTable, ByVal aid As Integer, ByVal appyr As Integer, ByVal renid As Integer) As Integer
        ' Try
        Dim param(5) As SqlParameter
        Sql = "A_remove_student_bill_detail"

        param(0) = New SqlParameter("@billno", billno)
        param(1) = New SqlParameter("@billid", billid)
        param(2) = New SqlParameter("@stulockdetail", tbl)
        param(3) = New SqlParameter("@appid", aid)
        param(4) = New SqlParameter("@appyr", appyr)
        param(5) = New SqlParameter("@renid", renid)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function update_tran_detail(ByVal tbl As DataTable, ByVal aid As Integer) As Integer
        ' Try
        Dim param(1) As SqlParameter
        Sql = "A_update_student_tran_detail"

        param(0) = New SqlParameter("@trandetail", tbl)
        param(1) = New SqlParameter("@appid", aid)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function
    Public Function update_excel_detail(ByVal tbl As DataTable) As Integer
        ' Try
        Dim param(0) As SqlParameter
        Sql = "A_update_excel_sahay_detail"

        param(0) = New SqlParameter("@exceldetail", tbl)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function
    Public Function update_excel_tran_detail(ByVal tbl As DataTable) As Integer
        ' Try
        Dim param(0) As SqlParameter
        Sql = "A_update_excel_tran_detail"

        param(0) = New SqlParameter("@exceldetail", tbl)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function
    Public Function update_excel_tran_detail_ren(ByVal tbl As DataTable) As Integer
        ' Try
        Dim param(0) As SqlParameter
        Sql = "A_update_excel_tran_detail_ren"

        param(0) = New SqlParameter("@exceldetail", tbl)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function update_enroll_excel_detail(ByVal tbl As DataTable) As Integer
        ' Try
        Dim param(0) As SqlParameter
        Sql = "A_update_excel_enroll_detail"

        param(0) = New SqlParameter("@exceldetail", tbl)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function get_excel_data(ByVal dt As DataTable) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_excel_stu_lock_detail"
        para(0) = New SqlParameter("@stulockdetail", dt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function get_excel_tran_data(ByVal dt As DataTable) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_excel_stu_tran_detail"
        para(0) = New SqlParameter("@stulockdetail", dt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function get_excel_tran_data_ren(ByVal dt As DataTable) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_excel_stu_tran_detail_ren"
        para(0) = New SqlParameter("@stulockdetail", dt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function get_excel_uni_data(ByVal dt As DataTable) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_excel_uni_lock_detail"
        para(0) = New SqlParameter("@stulockdetail", dt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function backlogflag(ByVal studentid As String, ByVal Apptype As String, ByVal renid As Integer) As Integer
        ' Try
        Dim param(2) As SqlParameter
        Sql = "A_update_backlogflag"
        param(0) = New SqlParameter("@StudentId", studentid)
        param(1) = New SqlParameter("@Apptype", Apptype)
        param(2) = New SqlParameter("@renid", renid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function enterofflinescan(ByVal studentid As String) As Integer
        ' Try
        Dim param(0) As SqlParameter
        Sql = "A_insert_offlinescandata"
        param(0) = New SqlParameter("@StudentId", studentid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function enterofflinedockverify(ByVal studentid As String, ByVal username As String, ByVal userid As Integer) As Integer
        ' Try
        Dim param(2) As SqlParameter
        Sql = "A_insert_offlinedocverdata"
        param(0) = New SqlParameter("@StudentId", studentid)
        param(1) = New SqlParameter("@username", username)
        param(2) = New SqlParameter("@userid", userid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function get_data_phase_commi(ByVal commid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_Get_phasedata_by_commi"
        para(0) = New SqlParameter("@comm", commid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function





    Public Function DDLFill(ByVal DATAStr As String, ByVal DDLText As String, ByVal DDLCode As String, ByVal DDLcomp As DropDownList) As Boolean

        DDLcomp.Items.Clear()
        DDLcomp.DataSource = LoadAll(DATAStr)
        DDLcomp.DataTextField = DDLText
        DDLcomp.DataValueField = DDLCode
        DDLcomp.DataBind()

        Return True
    End Function


    Public Function DDLFill1(ByVal DATAStr As String, ByVal DDLText As String, ByVal DDLCode As String, ByVal DDLcomp As DropDownList) As Boolean

        DDLcomp.Items.Clear()
        DDLcomp.DataSource = LoadAll(DATAStr)
        DDLcomp.DataTextField = DDLText
        DDLcomp.DataValueField = DDLCode
        DDLcomp.DataBind()

        Return True
    End Function

    Public Function DDLFillT(ByVal DATAStr As String, ByVal DDLText As String, ByVal DDLCode As String, ByVal DDLcomp As DropDownList, ByVal dcode As Int16) As Boolean

        DDLcomp.ClearSelection()
        DDLcomp.Items.Clear()
        DDLcomp.DataSource = LoadAllT(dcode, DATAStr)
        DDLcomp.DataTextField = DDLText
        DDLcomp.DataValueField = DDLCode
        DDLcomp.DataBind()

        Return True
    End Function
    Public Function DDLFillCourse(ByVal DATAStr As String, ByVal DDLText As String, ByVal DDLCode As String, ByVal DDLcomp As DropDownList, ByVal dcode As Int16, ByVal ctdt As Int16) As Boolean

        DDLcomp.ClearSelection()
        DDLcomp.Items.Clear()
        DDLcomp.DataSource = LoadAllCourse(dcode, ctdt, DATAStr)
        DDLcomp.DataTextField = DDLText
        DDLcomp.DataValueField = DDLCode
        DDLcomp.DataBind()

        Return True
    End Function

    '====================================================== Aashish 12/08/2015=======================================================

    Public Function DDLFillyr(ByVal DATAStr As String, ByVal DDLText As String, ByVal DDLCode As String, ByVal DDLcomp As DropDownList, ByVal stuid As String) As Boolean

        DDLcomp.ClearSelection()
        DDLcomp.Items.Clear()
        DDLcomp.DataSource = Loadyr(stuid, DATAStr)
        DDLcomp.DataTextField = DDLText
        DDLcomp.DataValueField = DDLCode
        DDLcomp.DataBind()

        Return True
    End Function



    '====================================================== Aashish 12/08/2015=======================================================

    Public Function block_student(ByVal stuid As String, ByVal det As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_Block_stu_insert"
        para(0) = New SqlParameter("@studentid", stuid)
        para(1) = New SqlParameter("@detail", det)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function









    Public Function BindGrid(ByVal DATAStr As String, ByVal grd As GridView, ByVal dcode As Int16, ByVal Branchid As Int16) As Boolean


        grd.DataSource = LoadGrid(DATAStr, dcode, Branchid)
        grd.DataBind()

        Return True
    End Function



    Public Sub VBShowMessredirect(ByVal SupMess As String, ByVal repage As String)
        Dim page As System.Web.UI.Page
        page = HttpContext.Current.CurrentHandler
        'If page Is Not System.DBNull Then
        Dim DispMess As String
        DispMess = SupMess.Replace("'", "\'")
        'ScriptManager.RegisterStartupScript(page, page.GetType(), "err_msg", "alert( '" + DispMess + "' );", True)
        ' page.ClientScript.RegisterClientScriptBlock(page.GetType(), page.ClientID + "_JS_Error", "<script language=""javascript"">alert('" + DispMess + "');window.location='" + repage + "';</script>")
        'ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", "<script type = 'text/javascript'> window.onload=function(){alert('" + DispMess + "')};</script>")
        'ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Studentdata saved successfully.');window.location='Frm_Studata_insert.aspx';", True)
        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('" + DispMess + "');window.location='" + repage + "';", True)
    End Sub

    Public Sub VBShowMess(ByVal SupMess As String)
        Dim page As System.Web.UI.Page
        page = HttpContext.Current.CurrentHandler
        'If page Is Not System.DBNull Then
        Dim DispMess As String
        DispMess = SupMess.Replace("'", "\'")
        ScriptManager.RegisterStartupScript(page, page.GetType(), "err_msg", "alert( '" + DispMess + "' );", True)
        'page.ClientScript.RegisterClientScriptBlock(page.GetType(), page.ClientID + "_JS_Error", "<script language=""javascript"">alert('" + DispMess + "');</script>")
        'ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", "<script type = 'text/javascript'> window.onload=function(){alert('" + DispMess + "')};</script>")


    End Sub


    Public Function LoadAll(ByVal DATAStr As String) As DataSet
        Sql = DATAStr
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function
    Public Function GetMonth() As DataSet
        Sql = "Y_Bind_Month_sp"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function
    Public Function StudentId(ByVal board As String, ByVal std As String, ByVal stream As String, ByVal yr As String, ByVal seatno As String) As String
        str = Trim(Trim(board) + Trim(std) + Trim(stream) + Right(Trim(yr), 2) + Trim(seatno))
        Return str
    End Function

    Public Function getstuid(ByVal board As String, ByVal stream As String, ByVal yr As String, ByVal seatno As String) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_get_stuid"
        para(0) = New SqlParameter("@board", board)
        'para(1) = New SqlParameter("@std", std)
        para(1) = New SqlParameter("@stream", stream)

        para(2) = New SqlParameter("@yr", yr)
        para(3) = New SqlParameter("@seatno", seatno)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    'Public Function select_StudentId(ByVal board As String, ByVal std As String, ByVal stream As String, ByVal yr As String, ByVal seatno As String) As String


    '    Dim para(1) As SqlParameter
    '    Sql = "Y_Bind_check_registertime_Sp"
    '    para(0) = New SqlParameter("@board", Trim(board))
    '    para(1) = New SqlParameter("@std", mob)
    '    para(1) = New SqlParameter("@mob", mob)

    '    para(1) = New SqlParameter("@mob", mob)
    '    para(1) = New SqlParameter("@mob", mob)
    '    RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
    '    Return RetDS
    '    str = Trim(Trim(board) + Trim(std) + Trim(stream) + Right(Trim(yr), 2) + Trim(seatno))
    '    Return str
    'End Function
    Public Function logindata(ByVal stid As String, ByVal mob As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "Y_Bind_check_registertime_Sp"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@mob", mob)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function logindatadel(ByVal stid As String, ByVal mob As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "Y_Bind_check_registertime_Sp_del"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@mob", mob)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function checkschlogin(ByVal stid As String, ByVal app As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_check_logintime_schyear"

        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@app", app)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function checkschlogindelayed(ByVal stid As String, ByVal app As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_check_logintime_schyear_delayed"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@app", app)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function checkschloginren(ByVal stid As String, ByVal app As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_check_logintime_schyear_renewal"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@app", app)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function checkschlogin2016(ByVal stid As String, ByVal app As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_check_logintime_schyear_2016"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@app", app)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function bindgrid_Google_map(ByVal name As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_google_map"
        para(0) = New SqlParameter("@name1", name)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function student_data(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Bind_Studentdata_Sp"
        para(0) = New SqlParameter("@stid", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function find_lon_lat(ByVal id As Int16) As DataTable
        Dim para(0) As SqlParameter
        Sql = "Y_find_LAt_lon"
        para(0) = New SqlParameter("@id", id)

        Rettbl = DB.ExecuteDataTable(CommandType.StoredProcedure, Sql, para)
        Return Rettbl
    End Function
    Public Function Bind_pen_result(ByVal appid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_Bind_pen_result_sp"
        para(0) = New SqlParameter("@appid", appid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function Bind_rej_result(ByVal appid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_Bind_rej_result_sp"
        para(0) = New SqlParameter("@appid", appid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function Student_Editdata(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Bind_Student_Editdata_Sp"
        para(0) = New SqlParameter("@stid", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function Student_rendata(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_ren_eligiblity"
        para(0) = New SqlParameter("@StudentId", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function



    Public Function Student_Editdata_ren(ByVal stid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_Bind_Student_Editdata_Sp_ren"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@renid", renid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function select_sahay_for_additional_payment(ByVal studentid As String, ByVal apptye As Integer, ByVal schyear As Integer, ByVal renid As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "select_sahay_for_additional_payment"
        para(0) = New SqlParameter("@studentid", studentid)
        para(1) = New SqlParameter("@apptye", apptye)

        para(2) = New SqlParameter("@schyear", schyear)
        para(3) = New SqlParameter("@renid", renid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function



    Public Function Update_sahay_for_additional_payment(ByVal studentid As String, ByVal apptye As Integer, ByVal schyear As Integer, ByVal renid As Integer, ByVal addtional_payment As Integer, ByVal ssodesiid As String, ByVal ssoofiiceid As String,
                                                 ByVal ssouserid As String, ByVal Additional_payment_remarks As String, ByVal Additional_MKKN_payment As Integer, ByVal Addtional_hostel_payment As Integer, ByVal Additional_book_payment As Integer) As DataSet
        Dim para(11) As SqlParameter
        Sql = "Update_sahay_for_additional_payment"





        para(0) = New SqlParameter("@studentid", studentid)
        para(1) = New SqlParameter("@apptye", apptye)

        para(2) = New SqlParameter("@schyear", schyear)
        para(3) = New SqlParameter("@renid", renid)

  

            para(4) = New SqlParameter("@addtional_payment", addtional_payment)

        para(5) = New SqlParameter("@ssodesiid", ssodesiid)
        para(6) = New SqlParameter("@ssoofiiceid", ssoofiiceid)
        para(7) = New SqlParameter("@ssouserid", ssouserid)

    
            para(8) = New SqlParameter("@Additional_payment_remarks", Additional_payment_remarks)



    
            para(9) = New SqlParameter("@Additional_MKKN_payment", Additional_MKKN_payment)
     
            para(10) = New SqlParameter("@Addtional_hostel_payment", Addtional_hostel_payment)

        para(11) = New SqlParameter("@Additional_book_payment", Additional_book_payment)
      

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function Student_Editdata_ren_for_commi(ByVal stid As String, ByVal Sch_year As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_Bind_Student_Editdata_Sp_ren_for_commi"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@Sch_year", Sch_year)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function Studentkcg_Editdata(ByVal stid As String, ByVal at As Integer, ByVal renid As Integer) As DataSet

        Dim para(2) As SqlParameter
        Sql = "A_get_kcgstu_by_stuid"
        para(0) = New SqlParameter("@studentid", stid)
        para(1) = New SqlParameter("@apptype", at)
        para(2) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function Student_studentdata(ByVal stid As String) As DataSet

        Dim para(0) As SqlParameter
        Sql = "A_get_perc_by_stuid"
        para(0) = New SqlParameter("@studentid", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function



    Public Function Check_application_lock(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_check_Application_lock"
        para(0) = New SqlParameter("@stid", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function Check_Bank_Data(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Bank_infoSelect"
        para(0) = New SqlParameter("@StudentId", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    '==================================================Aashish 11/08/2015===============================================
    Dim retdate As String


    'Public Function Bind_UniWise_Enrollment_Summary(ByVal uid As String) As DataSet
    '    Dim para(2) As SqlParameter
    '    Sql = "UniWise_Enrollment_Summary"
    '    para(0) = New SqlParameter("@UniCode", uid)
    '    RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
    '    Return RetDS

    'End Function


    Public Function Send_query1(ByVal qry As String) As DataSet

        'Sql = "Get_Mobile"
        Sql = qry
        RetDS = DB.ExecuteDataSet(CommandType.Text, Sql)
        Return RetDS

    End Function








    Public Function get_student_by_ssouser_for_bank(ByVal cid As Int32, ByVal pid As Int32, ByVal aid As Int32) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_get_student_for_bank"
        'para(0) = New SqlParameter("@sdate", sdate)
        'para(1) = New SqlParameter("@edate", edate)
        para(0) = New SqlParameter("@cid", cid)
        para(1) = New SqlParameter("@pid", pid)
        para(2) = New SqlParameter("@appid", aid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function get_student_by_ssouser(ByVal Uid As Int32, ByVal cid As Int32, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_get_student_by_ssouser"
        para(0) = New SqlParameter("@User_id", Uid)
        para(1) = New SqlParameter("@commid", cid)
        'para(2) = New SqlParameter("@seatno", sno)
        para(2) = New SqlParameter("@SSOdesID", SSOdesID)
        para(3) = New SqlParameter("@SSOofficeID", SSOofficeID)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function get_student_by_ssouser_ren(ByVal Uid As Int32, ByVal cid As Int32, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_get_student_by_ssouser_ren"
        para(0) = New SqlParameter("@User_id", Uid)
        para(1) = New SqlParameter("@commid", cid)
        'para(2) = New SqlParameter("@seatno", sno)
        para(2) = New SqlParameter("@SSOdesID", SSOdesID)
        para(3) = New SqlParameter("@SSOofficeID", SSOofficeID)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function get_student_for_phase(ByVal cid As Int32, ByVal aid As Int32, ByVal appyr As Integer, ByVal renid As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_get_stud_for_phase"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@appid", aid)
        para(2) = New SqlParameter("@appyr", appyr)
        para(3) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function get_student_for_bill(ByVal cid As Int32, ByVal aid As Int32, ByVal appyr As Integer, ByVal renid As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_get_stud_for_bill"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@appid", aid)
        para(2) = New SqlParameter("@appyr", appyr)
        para(3) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function get_bill_details(ByVal cid As Int32, ByVal aid As Int32, ByVal appyr As Integer, ByVal renid As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_get_bill_details"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@appid", aid)
        para(2) = New SqlParameter("@appyr", appyr)
        para(3) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function get_Docnumber() As DataSet

        Sql = "GetFileDocNumberPayment"
        'para(0) = New SqlParameter("@User_id", Uid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function


    Public Function get_Docnumberbenificary() As DataSet

        Sql = "GetFileDocNumber"
        'para(0) = New SqlParameter("@User_id", Uid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function


    Public Function PFMS_GetPaymentData(ByVal BillNumber As Integer, ByVal total_records As Integer, ByVal total_sum As Decimal, ByVal Doc As Integer, ByVal Bill_description As String) As DataSet
        Dim para(4) As SqlParameter
        Sql = "PFMS_GetPaymentData"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@BillNumber", BillNumber)
        para(1) = New SqlParameter("@total_records", total_records)
        para(2) = New SqlParameter("@total_sum", total_sum)
        para(3) = New SqlParameter("@Doc", Doc)
        para(4) = New SqlParameter("@Bill_description", Bill_description)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function XML_Download_DIG_Payment_Upload_PAKY(ByVal billno As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "XML_Download_DIG_Payment_Upload_PAKY"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@BillNumber", billno)


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function Download_payment_xml(ByVal bill_id As Int32, ByVal XmlFileName As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "PFMS_Download_payment_xml"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@bill_id", bill_id)
        para(1) = New SqlParameter("@XmlFileName", XmlFileName)


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function





    Public Function PFMS_PYMT_Check_BillXmlData(ByVal MsgId As String, ByVal NbOfTxs As String, ByVal CtrlSum As String, ByVal SchmeCd As String, ByVal UserId As String, ByVal EntryBYODID As String, ByVal IPAddress As String, ByVal MACAddress As String, ByVal EntryBYDesigID As String, ByVal UDT_BankAccountDetails As DataTable) As DataSet
        Dim para(9) As SqlParameter
        Sql = "PFMS_PYMT_Check_BillXmlData"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@MsgId", MsgId)
        para(1) = New SqlParameter("@NbOfTxs", NbOfTxs)
        para(2) = New SqlParameter("@CtrlSum", CtrlSum)
        para(3) = New SqlParameter("@SchmeCd", SchmeCd)

        para(4) = New SqlParameter("@UserId", UserId)
        para(5) = New SqlParameter("@EntryBYODID", EntryBYODID)
        para(6) = New SqlParameter("@IPAddress", IPAddress)
        para(7) = New SqlParameter("@MACAddress", MACAddress)
        para(8) = New SqlParameter("@EntryBYDesigID", EntryBYDesigID)
        para(9) = New SqlParameter("@UDT_BankAccountDetails", UDT_BankAccountDetails)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function Download_Benificiary_xml(ByVal batch_id As Int32, ByVal XmlFileName As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "PFMS_Download_benificary_xml"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@batch_id", batch_id)
        para(1) = New SqlParameter("@XmlFileName", XmlFileName)


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function PFMS_Chechk_Batch_XML_generatedOrnot(ByVal batch_id As Int32) As DataSet
        Dim para(0) As SqlParameter
        Sql = "PFMS_Chechk_Batch_XML_generatedOrnot"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@batch_id", batch_id)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function




    Public Function PFMS_Chechk_Bill_XML_generatedOrnot(ByVal bill_id As Int32) As DataSet
        Dim para(0) As SqlParameter
        Sql = "PFMS_Chechk_Bill_XML_generatedOrnot"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@bill_id", bill_id)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function Generate_payment_xml(ByVal doc As Int32, ByVal billno As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "eupi_GetPaymentData"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@Doc", doc)
        para(1) = New SqlParameter("@BillNumber", billno)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function





    Public Function Generate_Benificiary_Registration_xml(ByVal doc As String, ByVal batch_id As Int32) As DataSet
        Dim para(1) As SqlParameter
        Sql = "PFMS_eupi_GetAccVerData"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@Doc", doc)
        para(1) = New SqlParameter("@batch_id", batch_id)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function




    Public Function PFMS_UpdateAccountVerificationReqXmlUploadStatus(ByVal XmlFileName As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "PFMS_UpdateAccountVerificationReqXmlUploadStatus"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@XmlFileName", XmlFileName)


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function XML_Download_DIG_Payment_SFTPFileUpload_PAKY(ByVal BillNumber As String, ByVal Xml As String, ByVal filename As String) As DataSet
        Dim para(2) As SqlParameter
        Sql = "XML_Download_DIG_Payment_SFTPFileUpload_PAKY"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@BillNumber", BillNumber)
        para(1) = New SqlParameter("@xml", Xml)
        para(2) = New SqlParameter("@filename", filename)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function




    Public Function get_student_for_Bankverification(ByVal cid As Int32, ByVal aid As Int32, ByVal appyr As Integer, ByVal renid As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_send_datafor_bankverification"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@appid", aid)
        para(2) = New SqlParameter("@appyr", appyr)
        para(3) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function PFMS_Select_batch() As DataSet

        Sql = "PFMS_Select_batch"
        'para(0) = New SqlParameter("@User_id", Uid)
      


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function


    Public Function PFMS_Batch_histrory(ByVal ct_dt As Int32, ByVal Phase_id As Int32, ByVal renid As Integer) As DataSet
        Dim para(2) As SqlParameter
        Sql = "PFMS_Batch_histrory"
        para(0) = New SqlParameter("@ct_dt", ct_dt)
        para(1) = New SqlParameter("@Phase_id", Phase_id)
        para(2) = New SqlParameter("@renid", renid)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function PFMS_Batch_createddata(ByVal batch_id As Int32, ByVal Phase_id As Int32, ByVal status As String) As DataSet
        Dim para(2) As SqlParameter
        Sql = "PFMS_Batch_createddata"
        para(0) = New SqlParameter("@batch_id", batch_id)
        para(1) = New SqlParameter("@phaseid", Phase_id)
        para(2) = New SqlParameter("@status", status)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function PFMS_STudentwise_batchdata(ByVal StudentId As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "PFMS_STudentwise_batchdata"
        para(0) = New SqlParameter("@studentid", StudentId)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function PFMS_STudentwise_Billdata(ByVal StudentId As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "PFMS_STudentwise_Billdata"
        para(0) = New SqlParameter("@studentid", StudentId)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function




    Public Function PFMS_Select_Bill() As DataSet

        Sql = "PFMS_Select_Bill"
        'para(0) = New SqlParameter("@User_id", Uid)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function



    Public Function PFMS_Bill_histrory(ByVal ct_dt As Int32, ByVal Phase_id As Int32) As DataSet
        Dim para(1) As SqlParameter
        Sql = "PFMS_Bill_histrory"
        para(0) = New SqlParameter("@ct_dt", ct_dt)
        para(1) = New SqlParameter("@Phase_id", Phase_id)

        'para(0) = New SqlParameter("@User_id", Uid)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function PFMS_Select_Totalbillwise_benificary(ByVal bill_id As Int32, ByVal Phase_id As Int32, ByVal status As String) As DataSet
        Dim para(2) As SqlParameter
        Sql = "PFMS_Select_Totalbillwise_benificary"
        para(0) = New SqlParameter("@bill_id", bill_id)
        para(1) = New SqlParameter("@Phase_id", Phase_id)
        para(2) = New SqlParameter("@status", status)

        'para(0) = New SqlParameter("@User_id", Uid)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function PFMS_payment_Reqlxml_detail(ByVal ct_dt As Int32, ByVal Phase_id As Int32) As DataSet
        Dim para(1) As SqlParameter
        Sql = "PFMS_payment_Reqlxml_detail"
        para(0) = New SqlParameter("@ct_dt", ct_dt)
        para(1) = New SqlParameter("@Phase_id", Phase_id)



        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function PFMS_select_data_for_Bill_creation(ByVal cid As Int32, ByVal phaseid As Int32) As DataSet
        Dim para(1) As SqlParameter
        Sql = "PFMS_select_data_for_Bill_creation"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@phaseid", phaseid)


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function get_student_for_Batchcreation(ByVal cid As Int32, ByVal phaseid As Int32) As DataSet
        Dim para(1) As SqlParameter
        Sql = "PFMS_select_data_for_batchcreation"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@phaseid", phaseid)


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function




    Public Function PFMS_Phasewise_Allstudents(ByVal cid As Int32, ByVal phaseid As Int32, ByVal SearchTerm As String) As DataSet
        Dim para(2) As SqlParameter
        Sql = "PFMS_Phasewise_Allstudents"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@phaseid", phaseid)
        para(2) = New SqlParameter("@SearchTerm", SearchTerm)


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function PFMS_select_Batchwisedata(ByVal cid As Int32, ByVal phaseid As Int32, ByVal batchid As Int32) As DataSet
        Dim para(2) As SqlParameter
        Sql = "PFMS_select_Batchwisedata"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@phaseid", phaseid)
        para(2) = New SqlParameter("@batch_id", batchid)


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function






    Public Function get_student_from_phase(ByVal cid As Int32, ByVal aid As Int32, ByVal appyr As Integer, ByVal renid As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_get_stud_from_phase"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@pid", cid)
        para(1) = New SqlParameter("@appid", aid)
        para(2) = New SqlParameter("@appyr", appyr)
        para(3) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function get_student_from_bill(ByVal billid As Int32, ByVal billno As Integer, ByVal aid As Int32, ByVal appyr As Integer, ByVal renid As Integer) As DataSet
        Dim para(4) As SqlParameter
        Sql = "A_get_stud_from_bill"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@billid", billid)
        para(1) = New SqlParameter("@billno", billno)
        para(2) = New SqlParameter("@appid", aid)
        para(3) = New SqlParameter("@appyr", appyr)
        para(4) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function




    Public Function get_bill_detail(ByVal billid As Int32, ByVal billno As Integer, ByVal aid As Int32, ByVal appyr As Integer, ByVal renid As Integer) As DataSet
        Dim para(4) As SqlParameter
        Sql = "A_get_stud_from_bill"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@billid", billid)
        para(1) = New SqlParameter("@billno", billno)
        para(2) = New SqlParameter("@appid", aid)
        para(3) = New SqlParameter("@appyr", appyr)
        para(4) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function






    Public Function get_sent_phase_for_commi(ByVal cid As Int32, ByVal aid As Int32, ByVal appyr As Integer) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_get_sent_phase_for_commi"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@appid", aid)
        para(2) = New SqlParameter("@appyr", appyr)
        'para(2) = New SqlParameter("@seatno", sno)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function get_sent_phase_for_kcg(ByVal cid As Int32, ByVal aid As Int32, ByVal appyr As Integer) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_get_sent_phase_for_kcg"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@appid", aid)
        para(2) = New SqlParameter("@appyr", appyr)
        'para(2) = New SqlParameter("@seatno", sno)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function get_sent_phase_to_bank(ByVal cid As Int32, ByVal aid As Int32) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_get_sent_phase_to_bank"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@appid", aid)
        'para(2) = New SqlParameter("@seatno", sno)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function get_phase_to_unlock(ByVal cid As Int32, ByVal aid As Int32, ByVal appyr As Integer, ByVal renid As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_get_phase_to_unlock"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@appid", aid)
        para(2) = New SqlParameter("@appyr", appyr)
        para(3) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function get_phase_for_commi(ByVal cid As Int32, ByVal aid As Int32, ByVal appyr As Integer, ByVal renid As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_get_phase_for_commi"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@appid", aid)
        para(2) = New SqlParameter("@appyr", appyr)
        para(3) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function select_phaseby_ctdt(ByVal ctdt As Int32) As DataSet
        Dim para(0) As SqlParameter
        Sql = "select_phaseby_ctdt"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@ctdt", ctdt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function get_phase_for_kcg(ByVal cid As Int32, ByVal aid As Int32, ByVal appyr As Integer) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_get_phase_for_kcg"
        'para(0) = New SqlParameter("@User_id", Uid)
        para(0) = New SqlParameter("@commid", cid)
        para(1) = New SqlParameter("@appid", aid)
        para(2) = New SqlParameter("@appyr", appyr)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function rpt_get_student_by_ssouser(ByVal Uid As Int32, ByVal cid As Int32, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_Rpt_get_student_by_ssouser"
        para(0) = New SqlParameter("@User_id", Uid)
        para(1) = New SqlParameter("@commid", cid)
        para(2) = New SqlParameter("@SSOdesID", SSOdesID)
        para(3) = New SqlParameter("@SSOofficeID", SSOofficeID)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function rpt_get_student_by_ssouser_ren(ByVal Uid As Int32, ByVal cid As Int32, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_Rpt_get_student_by_ssouser_ren"
        para(0) = New SqlParameter("@User_id", Uid)
        para(1) = New SqlParameter("@commid", cid)
        para(2) = New SqlParameter("@SSOdesID", SSOdesID)
        para(3) = New SqlParameter("@SSOofficeID", SSOofficeID)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function rpt_rec_dtw_date_kcg(ByVal sd As DateTime, ByVal ed As DateTime, ByVal at As Integer) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_kcg_rec_btw_dt"
        para(0) = New SqlParameter("@sdt", sd)
        para(1) = New SqlParameter("@edt", ed)
        para(2) = New SqlParameter("@apltype", at)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function





    Public Function get_help_center_user(ByVal officeid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_help_center_user"
        para(0) = New SqlParameter("@office_id", officeid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function get_renew_year_diff(ByVal stid As String) As String
        Dim para(0) As SqlParameter
        Sql = "A_Get_renew_year_diff"
        para(0) = New SqlParameter("@StudentId", stid)

        retdate = DB.ExecuteStringwithreturn(CommandType.StoredProcedure, Sql, para)
        Return retdate

    End Function

    Public Function get_renew_year_diff_for_commi(ByVal stid As String, ByVal renyear As String) As String
        Dim para(1) As SqlParameter
        Sql = "A_Get_renew_year_diff_for_commi"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renyear", renyear)
        retdate = DB.ExecuteStringwithreturn(CommandType.StoredProcedure, Sql, para)
        Return retdate

    End Function


    Public Function Bind_Stu_renew_info(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "RPT_PrintApplForm_A"
        para(0) = New SqlParameter("@StudentId", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function Bind_Stu_renew_info_ren(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "RPT_PrintApplForm_A"
        para(0) = New SqlParameter("@StudentId", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    'Public Function Bind_Stu_renew_info_ren_new(ByVal stid As String) As DataSet
    '    Dim para(0) As SqlParameter
    '    Sql = "A_get_renewal_with_fresh"
    '    para(0) = New SqlParameter("@StudentId", stid)
    '    RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
    '    Return RetDS

    'End Function



    Public Function Bind_GVstu_institute_course_fresh(ByVal unicode As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_university_institutewise_course_Student_Select_fresh_lock"
        para(0) = New SqlParameter("@unicode", unicode)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function Get_UniCode_by_SSOId(ByVal ssoid As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_Get_UniCode_by_SSOId"
        para(0) = New SqlParameter("@ssoid", ssoid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function Get_commCode_by_SSOId(ByVal ssoid As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_Get_commcode_by_SSOId"
        para(0) = New SqlParameter("@ssoid", ssoid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function Bulk_pending(ByVal tbl As String, ByVal remarks As String, ByVal appyr As Integer, ByVal apptype As Integer, ByVal renid As Integer, ByVal ssoofficeid As String, ByVal ssoodesiid As String, ByVal ssouserid As String) As Integer
        ' Try
        Dim param(7) As SqlParameter
        Sql = "Bulk_pending"


        param(0) = New SqlParameter("@stulockdetail", tbl)
        param(1) = New SqlParameter("@remarks", remarks)
        param(2) = New SqlParameter("@appyr", appyr)
        param(3) = New SqlParameter("@apptype", apptype)
        param(4) = New SqlParameter("@renid", renid)
        param(5) = New SqlParameter("@ssoofficeid", ssoofficeid)
        param(6) = New SqlParameter("@ssoodesiid", ssoodesiid)
        param(7) = New SqlParameter("@ssouserid", ssouserid)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function
    Public Function Select_bulk_pending(ByVal ct_dt As Integer, ByVal renid As Integer, ByVal appyear As Integer, ByVal aaptype As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "Select_bulk_pending"
        para(0) = New SqlParameter("@ct_dt", ct_dt)
        para(1) = New SqlParameter("@renid", renid)
        para(2) = New SqlParameter("@appyear", appyear)
        para(3) = New SqlParameter("@aaptype", aaptype)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function A_gettestmdata_sso(ByVal officeid As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_gettestmdata_sso"
        para(0) = New SqlParameter("@officeid", officeid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function Get_student_by_comm(ByVal stid As String, ByVal CT_DT As Integer, ByVal apptype As Integer, ByVal renid As Integer, ByVal roleid As Integer) As DataSet
        Dim para(4) As SqlParameter
        Sql = "A_GET_commwise_student"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@CT_DT", CT_DT)
        para(2) = New SqlParameter("@Apptype", apptype)
        para(3) = New SqlParameter("@renid", renid)
        para(4) = New SqlParameter("@role", roleid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function A_studata_for_verification_distribution(ByVal Institute_Code As Integer, ByVal sch_year As Integer, ByVal app_type As String, ByVal search As String, ByVal ctdt As String) As DataSet
        Dim para(4) As SqlParameter
        Sql = "A_studata_for_verification_distribution"
        para(0) = New SqlParameter("@Institute_Code", Institute_Code)
        para(1) = New SqlParameter("@sch_year", sch_year)
        para(2) = New SqlParameter("@app_type", app_type)
        para(3) = New SqlParameter("@search", search)
        para(4) = New SqlParameter("@ctdt", ctdt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function A_studata_for_verification_distribution_assignall(ByVal Institute_Code As Integer, ByVal sch_year As Integer, ByVal Assign_to_ssodesiid As String, ByVal app_type As String, ByVal search As String, ByVal ctdt As String) As DataSet
        Dim para(5) As SqlParameter
        Sql = "A_studata_for_verification_distribution_assignall"
        para(0) = New SqlParameter("@Institute_Code", Institute_Code)
        para(1) = New SqlParameter("@sch_year", sch_year)
        para(2) = New SqlParameter("@Assign_to_ssodesiid", Assign_to_ssodesiid)
        para(3) = New SqlParameter("@app_type", app_type)
        para(4) = New SqlParameter("@search", search)
        para(5) = New SqlParameter("@ctdt", ctdt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function A_studata_for_verification_distribution_actiontaken(ByVal Institute_Code As Integer, ByVal sch_year As Integer, ByVal Assign_to_ssodesiid As String, ByVal app_type As String, ByVal search As String, ByVal ctdt As String) As DataSet
        Dim para(5) As SqlParameter
        Sql = "A_studata_for_verification_distribution_actiontaken"
        para(0) = New SqlParameter("@Institute_Code", Institute_Code)
        para(1) = New SqlParameter("@sch_year", sch_year)
        para(2) = New SqlParameter("@Assign_to_ssodesiid", Assign_to_ssodesiid)
        para(3) = New SqlParameter("@app_type", app_type)
        para(4) = New SqlParameter("@search", search)
        para(5) = New SqlParameter("@ctdt", ctdt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function A_studata_for_verification_distribution_assignpending(ByVal Institute_Code As Integer, ByVal sch_year As Integer, ByVal Assign_to_ssodesiid As String, ByVal app_type As String, ByVal search As String, ByVal ctdt As String) As DataSet
        Dim para(5) As SqlParameter
        Sql = "A_studata_for_verification_distribution_assignpending"
        para(0) = New SqlParameter("@Institute_Code", Institute_Code)
        para(1) = New SqlParameter("@sch_year", sch_year)
        para(2) = New SqlParameter("@Assign_to_ssodesiid", Assign_to_ssodesiid)
        para(3) = New SqlParameter("@app_type", app_type)
        para(4) = New SqlParameter("@search", search)
        para(5) = New SqlParameter("@ctdt", ctdt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function



    Public Function A_Update_studata_distribution(ByVal sch_year As Integer, ByVal StudentId As String, ByVal Allocate_to_ssoofficeid As String, ByVal Allocate_to_ssodesiid As String, ByVal Allocate_to_ssouserid As String,
                                                ByVal Allocate_by_ssoofficeid As String, ByVal Allocate_by_ssodesiid As String, ByVal Allocate_by_ssouserid As String, ByVal app_tye As String) As DataSet

        Dim para(8) As SqlParameter
        Sql = "A_Update_studata_distribution"
        para(0) = New SqlParameter("@sch_year", sch_year)
        para(1) = New SqlParameter("@StudentId", StudentId)
        para(2) = New SqlParameter("@Allocate_to_ssoofficeid", Allocate_to_ssoofficeid)

        para(3) = New SqlParameter("@Allocate_to_ssodesiid", Allocate_to_ssodesiid)
        para(4) = New SqlParameter("@Allocate_to_ssouserid", Allocate_to_ssouserid)


        para(5) = New SqlParameter("@Allocate_by_ssoofficeid", Allocate_by_ssoofficeid)

        para(6) = New SqlParameter("@Allocate_by_ssodesiid", Allocate_by_ssodesiid)
        para(7) = New SqlParameter("@Allocate_by_ssouserid", Allocate_by_ssouserid)
        para(8) = New SqlParameter("@app_tye", app_tye)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function




    Public Function A_Update_studata_deallocation(ByVal sch_year As Integer, ByVal StudentId As String, ByVal Allocate_by_ssoofficeid As String, ByVal Allocate_by_ssodesiid As String, ByVal Allocate_by_ssouserid As String, ByVal app_tye As String) As DataSet

        Dim para(5) As SqlParameter
        Sql = "A_Update_studata_deallocation"
        para(0) = New SqlParameter("@sch_year", sch_year)
        para(1) = New SqlParameter("@StudentId", StudentId)
        para(2) = New SqlParameter("@Allocate_by_ssoofficeid", Allocate_by_ssoofficeid)

        para(3) = New SqlParameter("@Allocate_by_ssodesiid", Allocate_by_ssodesiid)
        para(4) = New SqlParameter("@Allocate_by_ssouserid", Allocate_by_ssouserid)
        para(5) = New SqlParameter("@app_tye", app_tye)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function




    Public Function Bind_DDLstu_institute_course_fresh(ByVal instcode As Integer, ByVal coursecode As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_university_institutewise_course_Student_Select_fresh"
        para(0) = New SqlParameter("@instcode", instcode)
        para(1) = New SqlParameter("@coursecode", coursecode)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function Bind_student_select_for_enroll(ByVal unicode As Integer, ByVal progcode As Integer, ByVal instcode As Integer, ByVal coursecode As Integer) As DataSet
        Dim para(3) As SqlParameter
        Sql = "A_student_select_for_enroll"
        para(0) = New SqlParameter("@unicode", unicode)
        para(1) = New SqlParameter("@progcode", progcode)
        para(2) = New SqlParameter("@instcode", instcode)
        para(3) = New SqlParameter("@coursecode", coursecode)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function




    Public Function Bind_DDLstu_institute_fresh(ByVal instcode As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_university_institutewise_Student_Select_fresh"
        para(0) = New SqlParameter("@instcode", instcode)
        'para(1) = New SqlParameter("@yrno", renyrno)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function Bind_DDLstu_institute(ByVal renyrno As Integer, ByVal instcode As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_university_institutewise_Student_Select"
        para(0) = New SqlParameter("@instcode", instcode)
        para(1) = New SqlParameter("@yrno", renyrno)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function Bind_DDLstu_institute_by_uni(ByVal ucode As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_Bind_Instiute_by_uni_sp"
        para(0) = New SqlParameter("@University_Code", ucode)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function








    Public Function Bind_Stu_renew_data_uni(ByVal stid As String, ByVal renid As Integer, ByVal renyrno As Integer) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_Student_Renewal_yeardata_Select_uni"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renewalid", renid)
        para(2) = New SqlParameter("@renewal_yr_no", renyrno)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function Bind_Stu_renew_data(ByVal stid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_Student_Renewal_yeardata_Select"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renewalid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function




    Public Function Check_renew_lock(ByVal stid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_check_renew_Admission_lock"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function Bind_Stu_register_Data_ren(ByVal stid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_Student_Renewal_yeardata_Select"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renewalid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function




    Public Function get_stu_status(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_Verify_Student_Sp"
        para(0) = New SqlParameter("@stuid", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function







    '==================================================Aashish 11/08/2015===============================================


    Public Function Bind_Stu_register_Data(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Student_RegistrationSelect"
        para(0) = New SqlParameter("@StudentId", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function check_registed(ByVal stuid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Bind_Registration_Sp"
        para(0) = New SqlParameter("@stuid", stuid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    '============================================= Aashish 17/08/2015 ==================================

    Public Function Verify_password_ren(ByVal stuid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_Student_Renewal_yeardata_Select"
        para(0) = New SqlParameter("@StudentId", stuid)
        para(1) = New SqlParameter("@renewalid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function Verify_password_del(ByVal stuid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_Student_Renewal_delayed_data_select"
        para(0) = New SqlParameter("@StudentId", stuid)
        para(1) = New SqlParameter("@renewalid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function Verify_password_ren_update_login(ByVal stuid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_Verify_passwrd_Sp_ren"
        para(0) = New SqlParameter("@stuid", stuid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    '======================================================================================================


    Public Function check_logintime(ByVal stuid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "check_logintime"
        para(0) = New SqlParameter("@stuid", stuid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function Verify_password(ByVal stuid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Verify_passwrd_Sp"
        para(0) = New SqlParameter("@stuid", stuid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function



    Public Function select_Mastercontrol_tbl() As DataSet

        Sql = "select_Mastercontrol_tbl"

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function

    'Public Function GetDistrict() As DataSet
    '    Sql = "Bind_district_sp_Y"
    '    RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
    '    Return RetDS
    'End Function
    Public Function GetYear(ByVal DATAStr As String, ByVal DDLText As String, ByVal DDLCode As String, ByVal DDLcomp As DropDownList) As Boolean
        DDLcomp.Items.Clear()
        DDLcomp.DataSource = LoadAll(DATAStr)
        DDLcomp.DataTextField = DDLText
        DDLcomp.DataValueField = DDLCode
        DDLcomp.DataBind()
        Return True
    End Function
    Public Function Getpost() As DataSet
        Sql = "Y_Bind_FatherPost_sp"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function

    Public Function LoadAllT(ByVal Dcode As Integer, ByVal DATAStr As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = DATAStr
        para(0) = New SqlParameter("@DCode", Dcode)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function LoadAllCourse(ByVal program_code As Integer, ByVal ctdt As Integer, ByVal DATAStr As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = DATAStr
        para(0) = New SqlParameter("@program_code", program_code)
        para(1) = New SqlParameter("@ctdt", ctdt)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    '================================= Aashish 12/08/2015====================================================

    Public Function Loadyr(ByVal stuid As String, ByVal DATAStr As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = DATAStr
        para(0) = New SqlParameter("@StudentId", stuid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function Loadyrrenstats(ByVal stuid As String, ByVal ren_id As Integer, ByVal DATAStr As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = DATAStr
        para(0) = New SqlParameter("@StudentId", stuid)
        para(1) = New SqlParameter("@ren_id", ren_id)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function Loadyrforyr(ByVal stuid As String, ByVal schyr As Integer, ByVal DATAStr As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = DATAStr
        para(0) = New SqlParameter("@StudentId", stuid)
        para(1) = New SqlParameter("@Schyr", schyr)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function Loadyrforren(ByVal stuid As String, ByVal renid As Integer, ByVal DATAStr As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = DATAStr
        para(0) = New SqlParameter("@StudentId", stuid)
        para(1) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    '================================= Aashish 12/08/2015====================================================

    Public Function Loadactivity() As DataSet

        Sql = "A_Get_activity_list"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function



    Public Function LoadGrid(ByVal DATAStr As String, ByVal Dcode As Integer, ByVal branchid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = DATAStr
        para(0) = New SqlParameter("@DistID", Dcode)
        para(1) = New SqlParameter("@Branch_code", branchid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function GetVillage(ByVal Tcode As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Bind_Village_sp"
        para(0) = New SqlParameter("@tCode", Tcode)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function New_district(ByVal dcode As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Find_new_district"
        para(0) = New SqlParameter("@dCode", dcode)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function New_Taluka(ByVal tcode As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Find_new_Taluka"
        para(0) = New SqlParameter("@tCode", tcode)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function RetrivePassword(ByVal usernm As String) As String


        Dim para(0) As SqlParameter
        Sql = "GPCB_pwd"
        para(0) = New SqlParameter("@U_Name", usernm)
        str = DB.ExecuteString(CommandType.StoredProcedure, Sql, para)
        Return str





    End Function


    Public Function inserthassalt(ByVal usernm As String, ByVal EncStr As String) As String


        Dim para(1) As SqlParameter
        Sql = "inserthassalt"
        para(0) = New SqlParameter("@U_Name", usernm)
        para(1) = New SqlParameter("@EncStr", EncStr)
        str = DB.ExecuteString(CommandType.StoredProcedure, Sql, para)
        Return str





    End Function

    Public Function Retrivesalt(ByVal usernm As String) As String


        Dim para(0) As SqlParameter
        Sql = "select_salt"
        para(0) = New SqlParameter("@U_Name", usernm)
        str = DB.ExecuteString(CommandType.StoredProcedure, Sql, para)
        Return str





    End Function

    Public Function RetrivePassword_admin(ByVal usernm As String) As String


        Dim para(0) As SqlParameter
        Sql = "GPCB_pwd_admin"
        para(0) = New SqlParameter("@U_Name", usernm)
        str = DB.ExecuteString(CommandType.StoredProcedure, Sql, para)
        Return str





    End Function




    Public Function insert_Aadh_name(ByVal StudentId As String, ByVal Studentname As String, ByVal aadhar_no As String, ByVal parts As String(), ByVal ssoid As Integer, ByVal FullName As String, ByVal IPAddress As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As DataSet

        Dim para(11) As SqlParameter
        Sql = "A_Insert_Aadhname_ren"
        para(0) = New SqlParameter("@stid", StudentId)
        para(1) = New SqlParameter("@Aadhname", Studentname)
        para(2) = New SqlParameter("@Aadhnum", aadhar_no)
        para(3) = New SqlParameter("@SubAUAtransId", parts(0))
        para(4) = New SqlParameter("@Ret_status", parts(1))
        para(5) = New SqlParameter("@ResponseCode", parts(2))
        para(6) = New SqlParameter("@ResponseTs", parts(3))

        para(7) = New SqlParameter("@SSOUserID", ssoid)
        para(8) = New SqlParameter("@FullName", FullName)
        para(9) = New SqlParameter("@IPAddress", IPAddress)
        para(10) = New SqlParameter("@SSOdesID", SSOdesID)
        para(11) = New SqlParameter("@SSOofficeID", SSOofficeID)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function




    '===================================== Aashish 20/08/2015=============================

    Public Function Update_DocStatus_ren_pen(ByVal stid As String, ByVal renid As Integer, ByVal DId As String, ByVal DocStatus As Char, ByVal UserName As String, ByVal remarks As String) As DataSet
        Dim para(5) As SqlParameter
        Sql = "A_Insert_DocVerification_Status_ren_pen"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@renid", renid)
        para(2) = New SqlParameter("@Doc_Id", DId)
        para(3) = New SqlParameter("@Doc_Status", DocStatus)
        para(4) = New SqlParameter("@UserName", UserName)
        para(5) = New SqlParameter("@Remarks", remarks)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function Update_DocStatus_ren(ByVal stid As String, ByVal renid As Integer, ByVal DId As String, ByVal DocStatus As Char, ByVal UserName As String, ByVal remarks As String) As DataSet
        Dim para(5) As SqlParameter
        Sql = "A_Insert_DocVerification_Status_ren"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@renid", renid)
        para(2) = New SqlParameter("@Doc_Id", DId)
        para(3) = New SqlParameter("@Doc_Status", DocStatus)
        para(4) = New SqlParameter("@UserName", UserName)
        para(5) = New SqlParameter("@Remarks", remarks)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function Doc_Verification_ren(ByVal stid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_Verify_Doc_Select_ren"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function Doc_Verification_ren_pen(ByVal stid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_Verify_Doc_Select_ren_pen"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function Download_Doc_ren(ByVal stid As String, ByVal DId As String, ByVal renid As Integer) As DataTable
        Dim para(2) As SqlParameter
        Sql = "A_Download_Document_ren2"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@Doc_Id", DId)
        para(2) = New SqlParameter("@renId", renid)
        Rettbl = DB.ExecuteDataTable(CommandType.StoredProcedure, Sql, para)
        Return Rettbl
    End Function
    Public Function Lock_Application_ren(ByVal stid As String, ByVal userid As Int64, ByVal renid As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Long
        Dim para(4) As SqlParameter
        Sql = "A_Lock_Application_A"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@lock_by", userid)
        para(2) = New SqlParameter("@renid", renid)
        para(3) = New SqlParameter("@SSOdesID", SSOdesID)
        para(4) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function

    Public Function Lock_Application_ren_pen(ByVal stid As String, ByVal userid As Int64, ByVal renid As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Long
        Dim para(4) As SqlParameter
        Sql = "A_Lock_Application_A_ren_pen"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@lock_by", userid)
        para(2) = New SqlParameter("@renid", renid)
        para(3) = New SqlParameter("@SSOdesID", SSOdesID)
        para(4) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function
    '===================================== Aashish 20/08/2015=============================
    '=====================================28/10/2015=====================================
    Public Function get_unidata(ByVal comid As Object, ByVal uid As Integer, ByVal pid As Integer, ByVal iid As Integer, ByVal cid As Integer, ByVal sch_year As Integer, ByVal ct_dt As Integer, ByVal sso_userid As String) As DataSet
        Dim para(7) As SqlParameter
        Sql = "A_UniWise_sahay_Summary"
        para(0) = New SqlParameter("@comm", comid)
        para(1) = New SqlParameter("@UniCode", uid)
        para(2) = New SqlParameter("@progcode", pid)
        para(3) = New SqlParameter("@InstCode", iid)
        para(4) = New SqlParameter("@CourseID", cid)
        para(5) = New SqlParameter("@sch_year", sch_year)
        para(6) = New SqlParameter("@ct_dt", ct_dt)
        para(7) = New SqlParameter("@sso_userid", sso_userid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function get_stu_for_bulk(ByVal comid As Object, ByVal uid As String, ByVal pid As String) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_student_bulk_sahay"
        para(0) = New SqlParameter("@comm", comid)
        para(1) = New SqlParameter("@instype", uid)
        para(2) = New SqlParameter("@hosttype", pid)


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function get_stu_commi_det(ByVal sid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_check_student_commi"
        para(0) = New SqlParameter("@StudentId", sid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function get_stu_for_bulk_rpt(ByVal comid As Object, ByVal uid As String, ByVal pid As String) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_student_bulk_sahay_rpt"
        para(0) = New SqlParameter("@comm", comid)
        para(1) = New SqlParameter("@instype", uid)
        para(2) = New SqlParameter("@hosttype", pid)


        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function get_unidata_ren(ByVal comid As Object, ByVal uid As Integer, ByVal pid As Integer, ByVal iid As Integer, ByVal cid As Integer, ByVal sch_year As Integer, ByVal ct_dt As Integer, ByVal sso_userid As String) As DataSet
        Dim para(7) As SqlParameter
        Sql = "A_UniWise_sahay_Summary_ren"
        para(0) = New SqlParameter("@comm", comid)
        para(1) = New SqlParameter("@UniCode", uid)
        para(2) = New SqlParameter("@progcode", pid)
        para(3) = New SqlParameter("@InstCode", iid)
        para(4) = New SqlParameter("@CourseID", cid)
        para(5) = New SqlParameter("@sch_year", sch_year)
        para(6) = New SqlParameter("@ct_dt", ct_dt)
        para(7) = New SqlParameter("@sso_userid", sso_userid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function A_get_course_bycommi(ByVal ctdt As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_course_bycommi"
        para(0) = New SqlParameter("@CT_DT", ctdt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function A_get_commi(ByVal ctdt As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_commi"
        para(0) = New SqlParameter("@CT_DT", ctdt)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function selectstudent(ByVal comid As Object, ByVal uid As Object, ByVal pid As Object, ByVal iid As Object, ByVal cid As Object, ByVal sch_year As Integer, ByVal sso_userid As String, ByVal appstatus As String) As DataSet
        Dim para(7) As SqlParameter
        Sql = "A_UniWise_pro_student_select"
        para(0) = New SqlParameter("@comm", comid)
        para(1) = New SqlParameter("@UniCode", uid)
        para(2) = New SqlParameter("@progcode", pid)
        para(3) = New SqlParameter("@InstCode", iid)
        para(4) = New SqlParameter("@CourseID", cid)
        para(5) = New SqlParameter("@sch_year", sch_year)
        para(6) = New SqlParameter("@sso_userid", sso_userid)
        para(7) = New SqlParameter("@appstatus", appstatus)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function selectstudent_ren(ByVal comid As Object, ByVal uid As Object, ByVal pid As Object, ByVal iid As Object, ByVal cid As Object, ByVal sch_year As Integer, ByVal renid As Integer, ByVal sso_userid As String, ByVal appstatus As String) As DataSet
        Dim para(8) As SqlParameter
        Sql = "A_UniWise_pro_student_select_ren"
        para(0) = New SqlParameter("@comm", comid)
        para(1) = New SqlParameter("@UniCode", uid)
        para(2) = New SqlParameter("@progcode", pid)
        para(3) = New SqlParameter("@InstCode", iid)
        para(4) = New SqlParameter("@CourseID", cid)
        para(5) = New SqlParameter("@sch_year", sch_year)
        para(6) = New SqlParameter("@renewal_id", renid)
        para(7) = New SqlParameter("@sso_userid", sso_userid)
        para(8) = New SqlParameter("@appstatus", appstatus)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function set_hod_Lock(ByVal stid As String) As Long
        Dim para(0) As SqlParameter
        Sql = "A_SET_HODLocK"
        para(0) = New SqlParameter("@stid", stid)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function

    Public Function set_hod_Lock_ren(ByVal stid As String, ByVal renid As Integer) As Long
        Dim para(1) As SqlParameter
        Sql = "A_SET_HODLocK_ren"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@renid", renid)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function



    Public Function bypass_astivity(ByVal activity_id As String, ByVal activity_name As String, ByVal bypass_status As String, ByVal bypassed_by_ssoid As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Long
        Dim para(5) As SqlParameter
        Sql = "A_bypass_activity"
        para(0) = New SqlParameter("@activity_id", activity_id)
        para(1) = New SqlParameter("@activity_name", activity_name)
        para(2) = New SqlParameter("@bypass_status", bypass_status)
        para(3) = New SqlParameter("@bypassed_by_ssoid", bypassed_by_ssoid)
        para(4) = New SqlParameter("@SSOdesID", SSOdesID)
        para(5) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function


    '================================================================================
    Public Function set_rec_status(ByVal dt As DataTable) As Long
        Dim para(0) As SqlParameter
        Sql = "A_update_rec_flag"
        para(0) = New SqlParameter("@Stutbl", dt)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function
    Public Function set_rec_status_ren(ByVal dt As DataTable) As Long
        Dim para(0) As SqlParameter
        Sql = "A_update_rec_flag_ren"
        para(0) = New SqlParameter("@Stutbl", dt)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function


    'Public Function set_rec_status(ByVal stid As String) As Long
    '    Dim para(0) As SqlParameter
    '    Sql = "A_update_rec_flag"
    '    para(0) = New SqlParameter("@StudentId", stid)


    '    iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
    '    Return iRetVal
    'End Function

    Public Function change_rec_status(ByVal stid As String, ByVal at As Integer, ByVal renid As Integer) As Long
        Dim para(2) As SqlParameter
        Sql = "A_update_rec_flag_change"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@apptype", at)
        para(2) = New SqlParameter("@renid", renid)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function





    Public Function get_institute_fees(ByVal instid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_institute_fees"
        para(0) = New SqlParameter("@Institute_Code", instid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function exempt_revised_status(ByVal stid As String, ByVal renid As Integer, ByVal exempted As String, ByVal UserID As Integer, ByVal sch_year As Integer, ByVal ipadd As String, ByVal rctag As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Long
        Dim para(8) As SqlParameter
        Sql = "Insert_exempted_status_Status"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@renid", renid)
        para(2) = New SqlParameter("@exempted_revised", exempted)
        para(3) = New SqlParameter("@UserID", UserID)
        para(4) = New SqlParameter("@sch_year", sch_year)
        para(5) = New SqlParameter("@ipadd", ipadd)
        para(6) = New SqlParameter("@rctag", rctag)
        para(7) = New SqlParameter("@SSOdesID", SSOdesID)
        para(8) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function




    Public Function Update_DocStatus(ByVal stid As String, ByVal DId As String, ByVal DocStatus As Char, ByVal UserName As String, ByVal remarks As String) As DataSet
        Dim para(4) As SqlParameter
        Sql = "Insert_DocVerification_Status"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@Doc_Id", DId)
        para(2) = New SqlParameter("@Doc_Status", DocStatus)
        para(3) = New SqlParameter("@UserName", UserName)
        para(4) = New SqlParameter("@Remarks", remarks)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function Update_DocStatus_pen(ByVal stid As String, ByVal DId As String, ByVal DocStatus As Char, ByVal UserName As String, ByVal remarks As String) As DataSet
        Dim para(4) As SqlParameter
        Sql = "Insert_DocVerification_Status_pen"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@Doc_Id", DId)
        para(2) = New SqlParameter("@Doc_Status", DocStatus)
        para(3) = New SqlParameter("@UserName", UserName)
        para(4) = New SqlParameter("@Remarks", remarks)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function






    Public Function Update_DocStatus_pen_bank(ByVal stid As String, ByVal DId As String, ByVal DocStatus As Char, ByVal UserName As String, ByVal remarks As String, ByVal renid As Integer, ByVal apptype As Integer) As DataSet
        Dim para(6) As SqlParameter
        Sql = "Insert_DocVerification_Status_pen_Bank"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@Doc_Id", DId)
        para(2) = New SqlParameter("@Doc_Status", DocStatus)
        para(3) = New SqlParameter("@UserName", UserName)
        para(4) = New SqlParameter("@Remarks", remarks)
        para(5) = New SqlParameter("@renid", renid)
        para(6) = New SqlParameter("@apptype", apptype)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function Download_Doc(ByVal stid As String, ByVal DId As String) As DataTable
        Dim para(1) As SqlParameter
        Sql = "Download_Document"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@Doc_Id", DId)
        Rettbl = DB.ExecuteDataTable(CommandType.StoredProcedure, Sql, para)
        Return Rettbl
    End Function
    Public Function Lock_Application(ByVal stid As String, ByVal userid As Int64, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Long
        Dim para(3) As SqlParameter
        Sql = "Lock_Application_A"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@lock_by", userid)
        para(2) = New SqlParameter("@SSOdesID", SSOdesID)
        para(3) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function
    Public Function Lock_Application_pen(ByVal stid As String, ByVal userid As Int64, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Long
        Dim para(3) As SqlParameter
        Sql = "A_Lock_Application_A_pen"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@lock_by", userid)
        para(2) = New SqlParameter("@SSOdesID", SSOdesID)
        para(3) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function
    Public Function Doc_Verification(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Verify_Doc_Select"
        para(0) = New SqlParameter("@stid", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function Doc_Verification_pen(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_Verify_Doc_Select_pen"
        para(0) = New SqlParameter("@StudentId", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function A_Verify_BAnkDoc_Select_pen(ByVal stid As String, ByVal renid As Integer, ByVal apptype As Integer) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_Verify_BAnkDoc_Select_pen"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renid", renid)
        para(2) = New SqlParameter("@apptye", apptype)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function GET_Student_RegistrationData(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function RetriveCompDoc() As String
        Sql = "CompulsoryDoc"
        str = DB.ExecuteString(CommandType.StoredProcedure, Sql)
        Return str
    End Function

    '=============================================================== Aashish 20/08/2015=================

    Public Function Check_StuID_ren(ByVal stid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_GET_RegistrationData_docvarfy_ren"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renewalid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function Check_StuID_ren_for_commi(ByVal stid As String, ByVal schyr As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_GET_RegistrationData_docvarfy_ren_for_commi"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@schyear", schyr)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function Check_StuID_details(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_stu_all_det"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function Check_dockverify_lock(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Select_DocVerfy_Lock"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function check_stu_status_for_bank(ByVal stid As String, ByVal retdiff As Integer, ByVal apptype As Integer) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_check_stu_bank_stat"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@retdiff", retdiff)
        para(2) = New SqlParameter("@apptype", apptype)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    '=============================================================== Aashish 20/08/2015=================


    Public Function check_stu_stat(ByVal stid As String, ByVal retdiff As Integer, ByVal apptype As Integer) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_check_stu_stat"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@retdiff", retdiff)
        para(2) = New SqlParameter("@apptype", apptype)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function get_all_data(ByVal stid As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_get_all_data"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@SSOdesID", SSOdesID)
        para(2) = New SqlParameter("@SSOofficeID", SSOofficeID)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function






    Public Function Check_student_data(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_check_studentdata"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function Check_schyear(ByVal stid As String, ByVal app As String, ByVal renid As String) As DataSet
        Dim para(2) As SqlParameter
        Sql = "A_GET_schyear_info"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@apptype", app)
        para(2) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function get_pen_reason(ByVal pen_rej As Integer, ByVal resid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_get_pen_rej_reason"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@pen_rej", pen_rej)
        para(1) = New SqlParameter("@resid", resid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function fnINSERT_CodeErrorMsg(ByVal UserID As String, ByVal PageName As String, ByVal MethodName As String, ByVal Msg As String, ByVal EntryByIP_Address As String, ByVal EntryByMAC_Address As String, ByVal Msgtrace As String) As DataSet

        Dim para(6) As SqlParameter
        Sql = "INSERT_CodeErrorLog"

        para(0) = New SqlParameter("@UserID", UserID)
        para(1) = New SqlParameter("@Page_Name", PageName)
        para(2) = New SqlParameter("@Method_Name", MethodName)
        para(3) = New SqlParameter("@Log_Msg", Msg)
        para(4) = New SqlParameter("@Log_Msgtrace", Msgtrace)
        para(5) = New SqlParameter("@EntryByIPAddress", EntryByIP_Address)
        para(6) = New SqlParameter("@EntryByMACAddress", EntryByMAC_Address)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    '--- Added By Abhishek : Date: 13/May/2014 This decides whether StuID exists in Student Registeration Table or not---'
    Public Function Check_StuID(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_GET_RegistrationData_docvarfy"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function Find_update_date(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Fetch_Birthdate_Studentdata"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function Find_update_Gender(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Fetch_Gender_Studentdata"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function CheckInteger(ByVal toText As String) As Boolean
        Dim i As Integer
        i = 0

        If (Integer.TryParse(toText, i)) = False Then
            Return False
            'HttpContext.Current.Response.Redirect("~/SecHome.aspx?SEle=5&ActiveTabIndex=2")
        Else
            Return True
        End If
    End Function

    Public Function ChangePassword(ByVal stid As String, ByVal NewPassword As String, ByVal IPAddress As String) As Integer
        Dim para(2) As SqlParameter
        Sql = "Update_Password"
        para(0) = New SqlParameter("@studentid", stid)
        para(1) = New SqlParameter("@NewPwd", NewPassword)
        para(2) = New SqlParameter("@Ipadd", IPAddress)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function
    Public Function GET_State() As DataSet
        Sql = "Y_Bind_BankState"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function
    Public Function get_District(ByVal statecd As Int16) As DataSet
        Sql = "Y_Bind_BankDistrictAll"
        Dim para(0) As SqlParameter
        para(0) = New SqlParameter("@State_CD", statecd)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function get_Bank() As DataSet
        Sql = "Y_Bind_BankAll"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function

    '=============================================================== Aashish 09/03/2015=================
    Public Function get_Bank_ifsc(ByVal Dist As Integer, ByVal Bank As String, ByVal Branch As Integer) As DataSet
        Sql = "A_Bind_BranchAll_for_ifsc"
        Dim para(2) As SqlParameter
        para(0) = New SqlParameter("@Bank_CD", Bank)
        para(1) = New SqlParameter("@District_CD", Dist)
        para(2) = New SqlParameter("@Branch_CD", Branch)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    '=============================================================== Aashish 09/03/2015=================
    Public Function get_Bank_by_ifsc(ByVal Bank As String) As DataSet
        Sql = "A_get_bank_by_ifsc"
        Dim para(0) As SqlParameter
        para(0) = New SqlParameter("@BANK_IFSC_CD", Bank)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function Get_Branch(ByVal Dist As Int16, ByVal Bank As String) As DataSet
        Sql = "Y_Bind_BranchAll"
        Dim para(1) As SqlParameter
        para(0) = New SqlParameter("@Bank_CD", Bank)
        para(1) = New SqlParameter("@District_CD", Dist)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    ' Developed by Vastal
    Public Function DDLFillPALL(ByVal DATAStr As String, ByVal DDLText As String, ByVal DDLCode As String, ByVal DDLcomp As DropDownList, ByVal unicode As Int16) As Boolean

        DDLcomp.Items.Clear()
        DDLcomp.DataSource = LoadAllPALL(unicode, DATAStr)
        DDLcomp.DataTextField = DDLText
        DDLcomp.DataValueField = DDLCode
        DDLcomp.DataBind()

        Return True
    End Function





    Public Function DDLFillP(ByVal DATAStr As String, ByVal DDLText As String, ByVal DDLCode As String, ByVal DDLcomp As DropDownList, ByVal unicode As Int16, ByVal std As Integer) As Boolean
        Dim ds As DataSet
        DDLcomp.Items.Clear()
        ds = LoadAllP(unicode, DATAStr, std)
        DDLcomp.DataSource = ds
        DDLcomp.DataTextField = DDLText
        DDLcomp.DataValueField = DDLCode
        DDLcomp.DataBind()

        Return True
    End Function
    Public Function LoadAllP(ByVal unicode As Integer, ByVal DATAStr As String, ByVal std As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = DATAStr
        para(0) = New SqlParameter("@university_code", unicode)
        para(1) = New SqlParameter("@std", std)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function get_book_sahay(ByVal unicode As Integer, ByVal procode As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_get_prog_book_sahay"
        para(0) = New SqlParameter("@University_Code", unicode)
        para(1) = New SqlParameter("@Programe_Code", procode)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function



    Public Function LoadAllPALL(ByVal unicode As Integer, ByVal DATAStr As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = DATAStr
        para(0) = New SqlParameter("@university_code", unicode)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function






    Public Function DDLFillI(ByVal DATAStr As String, ByVal DDLText As String, ByVal DDLCode As String, ByVal DDLcomp As DropDownList, ByVal procode As Int16, ByVal unicode As Int16) As Boolean

        DDLcomp.Items.Clear()
        DDLcomp.DataSource = LoadAllI(procode, unicode, DATAStr)
        DDLcomp.DataTextField = DDLText
        DDLcomp.DataValueField = DDLCode
        DDLcomp.DataBind()

        Return True
    End Function
    Public Function LoadAllI(ByVal procode As Integer, ByVal unicode As Integer, ByVal DATAStr As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = DATAStr
        para(0) = New SqlParameter("@programe_code", procode)
        para(1) = New SqlParameter("@University_Code", unicode)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function insert_Admission(ByVal c As Admission) As Integer
        Dim para(22) As SqlParameter
        Sql = "V_insert_admission"
        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@University_Code", c.University_name)
        para(2) = New SqlParameter("@Oth_University", c.Oth_university)
        para(3) = New SqlParameter("@Programe_Code", c.programe_name)
        para(4) = New SqlParameter("@Oth_Programe", c.Oth_Programe)
        para(5) = New SqlParameter("@Institute_Code", c.Institute_Name)
        para(6) = New SqlParameter("@Oth_Institute", c.Oth_Institute)
        para(7) = New SqlParameter("@Type_Instute", c.Institute_type)
        para(8) = New SqlParameter("@Instute_Add", c.Instute_Add)
        para(9) = New SqlParameter("@Inst_State", c.State)
        para(10) = New SqlParameter("@Inst_District", c.District)
        para(11) = New SqlParameter("@Inst_Taluka", c.Taluka)
        para(12) = New SqlParameter("@Inst_Pincode", c.Pincode)
        para(13) = New SqlParameter("@Course_Code", c.Name_of_course)
        para(14) = New SqlParameter("@Oth_Course", c.Oth_Course)
        para(15) = New SqlParameter("@Duration_Course", c.Duration_Course)
        para(16) = New SqlParameter("@Yr_Tut_Fees", c.Yr_tut_fees)
        para(17) = New SqlParameter("@Yr_Oth_Fees", c.Other_fees)
        para(18) = New SqlParameter("@Yr_Tot_Fees", c.Tot_Fees)
        para(19) = New SqlParameter("@admission_lock", "N")
        para(20) = New SqlParameter("@oth_state", c.oth_state)
        para(21) = New SqlParameter("@oth_district", c.oth_district)
        para(22) = New SqlParameter("@oth_taluka", c.oth_taluka)




        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function admission_data(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "V_bind_Admission_sp"
        para(0) = New SqlParameter("@stid", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function select_pending_log(ByVal stid As String, ByVal rnid As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_select_pending_log"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renewal_id", rnid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function insert_bank(ByVal c As bank) As Integer
        Dim para(10) As SqlParameter
        Sql = "A_insert_Bank"
        para(0) = New SqlParameter("@BANK_CD", c.BANK_CD)
        para(1) = New SqlParameter("@BANK_IFSC_CD", c.BANK_IFSC_CD)
        para(2) = New SqlParameter("@MICR_CD", c.MICR_CD)
        para(3) = New SqlParameter("@BANK_NM", c.BANK_NM)
        para(4) = New SqlParameter("@ADDRESS", c.ADDRESS)
        para(5) = New SqlParameter("@CONTACT", c.CONTACT)
        para(6) = New SqlParameter("@CITY_NM", c.CITY_NM)
        para(7) = New SqlParameter("@DISTRICT_NM", c.DISTRICT_NM)
        para(8) = New SqlParameter("@STATE_NM", c.STATE_NM)
        para(9) = New SqlParameter("@DISTRICT_CD", c.DISTRICT_CD)
        para(10) = New SqlParameter("@STATE_CD", c.STATE_CD)





        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function


    '=================================================== Aashish 12/08/2015===================================
    Public Function select_renew_unilock(ByVal stid As String, ByVal retid As String, ByVal yrno As String) As DataSet
        Dim yrnoin As Integer
        yrnoin = Convert.ToInt32(yrno)


        Dim para(2) As SqlParameter
        Sql = "A_Select_renewal_unilock_status"
        para(0) = New SqlParameter("@renewal_id", retid)
        para(1) = New SqlParameter("@StudentId", stid)
        para(2) = New SqlParameter("@renewal_yr_no", yrnoin)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function update_renew_unilock(ByVal c As Renewal) As Integer
        Dim para(2) As SqlParameter
        Sql = "A_update_renewal_unilock_status"
        para(0) = New SqlParameter("@renewal_id", c.renewal_id)
        para(1) = New SqlParameter("@StudentId", c.StudentId)
        para(2) = New SqlParameter("@renewal_yr_no", c.renewal_yr_no)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function update_fresh_uni_lock(ByVal unicode As Integer, ByVal tbl As DataTable) As Integer
        Dim para(1) As SqlParameter
        Sql = "A_update_fresh_uni_lock"

        para(0) = New SqlParameter("@unicode", unicode)
        para(1) = New SqlParameter("@stulockdetail", tbl)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function


    Public Function update_zero_sahay_lock(ByVal tbl As DataTable) As Integer
        Dim para(0) As SqlParameter
        Sql = "A_update_zero_sahay_lock"
        para(0) = New SqlParameter("@stulockdetail", tbl)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function



    Public Function update_fresh_uni(ByVal c As Registration) As Integer
        Dim para(1) As SqlParameter
        Sql = "A_update_fresh_uni"

        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@Enroll_no", c.Enroll_no)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function


    Public Function update_renew_uni(ByVal c As Renewal) As Integer
        Dim para(20) As SqlParameter
        Sql = "A_update_renewal_uni"
        para(0) = New SqlParameter("@renewal_id", c.renewal_id)
        para(1) = New SqlParameter("@StudentId", c.StudentId)
        para(2) = New SqlParameter("@renewal_yr_no", c.renewal_yr_no)
        para(3) = New SqlParameter("@percentage", c.Upercentage)
        para(4) = New SqlParameter("@Yr_Tut_Fees", c.UYr_Tut_Fees)
        para(5) = New SqlParameter("@Yr_Oth_Fees", c.UYr_Oth_Fees)
        para(6) = New SqlParameter("@Yr_Tot_Fees", c.UYr_Tot_Fees)
        para(7) = New SqlParameter("@Exam_system", c.UExam_system)
        para(8) = New SqlParameter("@Result_system", c.UResult_system)
        para(9) = New SqlParameter("@Spi_from", c.USpi_from)
        para(10) = New SqlParameter("@Atten_above75", c.UAtten_above75)
        para(11) = New SqlParameter("@Desp_action", c.UDesp_action)
        para(12) = New SqlParameter("@desp_detail", c.Udesciplne_detail)
        para(13) = New SqlParameter("@sem1_obtain", c.Usem1_obtain)
        para(14) = New SqlParameter("@sem1_tot", c.Usem1_total)
        para(15) = New SqlParameter("@sem2_obtain", c.Usem2_obtain)
        para(16) = New SqlParameter("@sem2_tot", c.Usem2_total)
        para(17) = New SqlParameter("@sem1_grd", c.Usem1_gr)
        para(18) = New SqlParameter("@sem2_grd", c.Usem2_gr)
        para(19) = New SqlParameter("@sem1_eq", c.Usem1_eq)
        para(20) = New SqlParameter("@sem2_eq", c.Usem2_eq)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function insert_renew(ByVal c As Renewal) As Integer
        Dim para(36) As SqlParameter
        Sql = "A_insert_renewal"
        para(0) = New SqlParameter("@renewal_id", c.renewal_id)
        para(1) = New SqlParameter("@StudentId", c.StudentId)
        para(2) = New SqlParameter("@renewal_yr_no", c.renewal_yr_no)
        para(3) = New SqlParameter("@percentage", c.percentage)
        para(4) = New SqlParameter("@Yr_Tut_Fees", c.Yr_Tut_Fees)
        para(5) = New SqlParameter("@Yr_Oth_Fees", c.Yr_Oth_Fees)
        para(6) = New SqlParameter("@Yr_Tot_Fees", c.Yr_Tot_Fees)
        para(7) = New SqlParameter("@Req_Document", c.Req_Document)
        para(8) = New SqlParameter("@Remain_Document", c.Remain_Document)
        para(9) = New SqlParameter("@Exam_system", c.Exam_system)
        para(10) = New SqlParameter("@Result_system", c.Result_system)
        para(11) = New SqlParameter("@Spi_from", c.Spi_from)
        para(12) = New SqlParameter("@Atten_above75", c.Atten_above75)
        para(13) = New SqlParameter("@Desp_action", c.Desp_action)
        para(14) = New SqlParameter("@aadhar_no", c.aadhar_no)
        para(15) = New SqlParameter("@ration_card_no", c.ration_card_no)
        para(16) = New SqlParameter("@desp_detail", c.desciplne_detail)
        para(17) = New SqlParameter("@sem1_obtain", c.sem1_obtain)
        para(18) = New SqlParameter("@sem1_tot", c.sem1_total)
        para(19) = New SqlParameter("@sem2_obtain", c.sem2_obtain)
        para(20) = New SqlParameter("@sem2_tot", c.sem2_total)
        para(21) = New SqlParameter("@sem1_grd", c.sem1_gr)
        para(22) = New SqlParameter("@sem2_grd", c.sem2_gr)
        para(23) = New SqlParameter("@sem1_eq", c.sem1_eq)
        para(24) = New SqlParameter("@sem2_eq", c.sem2_eq)
        para(25) = New SqlParameter("@Bank_ID", c.Bank_ID)
        para(26) = New SqlParameter("@Bank_AC", c.Bank_AC)
        para(27) = New SqlParameter("@Bank_state", c.Bank_state)
        para(28) = New SqlParameter("@Enroll_no", c.Enroll_no)

        para(29) = New SqlParameter("@hostel_status", c.hostel_status)
        para(30) = New SqlParameter("@hostel_type", c.hostel_type)
        para(31) = New SqlParameter("@hostel_room_no", c.hostel_room_no)
        para(32) = New SqlParameter("@hostel_block_no", c.hostel_block_no)
        para(33) = New SqlParameter("@hostel_add", c.hostel_add)
        para(34) = New SqlParameter("@hdistrict", c.hdistrict)
        para(35) = New SqlParameter("@htaluka", c.htaluka)
        para(36) = New SqlParameter("@hvillage", c.hvillage)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function insert_renew_new(ByVal c As Renewal, ByVal op As String) As Integer
        Dim para(55) As SqlParameter


        Sql = "A_insert_renewal_new"

        para(0) = New SqlParameter("@renewal_id", c.renewal_id)
        para(1) = New SqlParameter("@StudentId", c.StudentId)
        para(2) = New SqlParameter("@renewal_yr_no", c.renewal_yr_no)
        para(3) = New SqlParameter("@percentage", c.percentage)
        para(4) = New SqlParameter("@Yr_Tut_Fees", c.Yr_Tut_Fees)
        para(5) = New SqlParameter("@Yr_Oth_Fees", c.Yr_Oth_Fees)
        para(6) = New SqlParameter("@Yr_Tot_Fees", c.Yr_Tot_Fees)
        para(7) = New SqlParameter("@Req_Document", c.Req_Document)
        para(8) = New SqlParameter("@Remain_Document", c.Remain_Document)
        para(9) = New SqlParameter("@Exam_system", c.Exam_system)
        para(10) = New SqlParameter("@Result_system", c.Result_system)
        para(11) = New SqlParameter("@Spi_from", c.Spi_from)
        para(12) = New SqlParameter("@Atten_above75", c.Atten_above75)
        para(13) = New SqlParameter("@Desp_action", c.Desp_action)
        para(14) = New SqlParameter("@aadhar_no", DBNull.Value)
        para(15) = New SqlParameter("@ration_card_no", c.ration_card_no)
        para(16) = New SqlParameter("@desp_detail", c.desciplne_detail)
        para(17) = New SqlParameter("@sem1_obtain", c.sem1_obtain)
        para(18) = New SqlParameter("@sem1_tot", c.sem1_total)
        para(19) = New SqlParameter("@sem2_obtain", c.sem2_obtain)
        para(20) = New SqlParameter("@sem2_tot", c.sem2_total)
        para(21) = New SqlParameter("@sem1_grd", c.sem1_gr)
        para(22) = New SqlParameter("@sem2_grd", c.sem2_gr)
        para(23) = New SqlParameter("@sem1_eq", c.sem1_eq)
        para(24) = New SqlParameter("@sem2_eq", c.sem2_eq)
        para(25) = New SqlParameter("@Bank_ID", DBNull.Value)
        para(26) = New SqlParameter("@Bank_AC", c.Bank_AC)
        para(27) = New SqlParameter("@Bank_state", c.Bank_state)
        para(28) = New SqlParameter("@Enroll_no", c.Enroll_no)

        para(29) = New SqlParameter("@hostel_status", c.hostel_status)
        para(30) = New SqlParameter("@hostel_type", c.hostel_type)
        para(31) = New SqlParameter("@hostel_room_no", c.hostel_room_no)
        para(32) = New SqlParameter("@hostel_block_no", c.hostel_block_no)
        para(33) = New SqlParameter("@hostel_add", c.hostel_add)
        para(34) = New SqlParameter("@hdistrict", c.hdistrict)
        para(35) = New SqlParameter("@htaluka", c.htaluka)
        para(36) = New SqlParameter("@hvillage", c.hvillage)

        para(37) = New SqlParameter("@op", op)
        para(38) = New SqlParameter("@aadh_father", DBNull.Value)
        para(39) = New SqlParameter("@aadh_mother", DBNull.Value)


        para(40) = New SqlParameter("@Bank_name", c.Bank_name)
        para(41) = New SqlParameter("@Branch_name", c.Branch_name)
        para(42) = New SqlParameter("@Bank_ifsc_code", c.Bank_ifsc_code)
        para(43) = New SqlParameter("@Bank_district", c.Bank_district)
        para(44) = New SqlParameter("@Father_Income", c.Father_Income)
        para(45) = New SqlParameter("@Mother_Income", c.Mother_Income)
        para(46) = New SqlParameter("@Other_Income", c.Other_Income)
        para(47) = New SqlParameter("@Total_Income", c.Total_Income)

        para(48) = New SqlParameter("@PAN_Mother", c.PAN_Mother)
        para(49) = New SqlParameter("@PAN_Father", c.PAN_Father)
        para(50) = New SqlParameter("@STATE_CD", c.STATE_CD)
        para(51) = New SqlParameter("@Father_proffession_othr", c.Father_proffession_othr)
        para(52) = New SqlParameter("@Mother_proffession_othr", c.Mother_proffession_othr)
        para(53) = New SqlParameter("@itr_flag", DBNull.Value)

        para(54) = New SqlParameter("@marksheet", c.resultmarksheet)
        para(55) = New SqlParameter("@rationmemberid", c.ration_memberid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function insert_renew_new_delayed(ByVal c As Renewal, ByVal op As String) As Integer
        Dim para(53) As SqlParameter


        Sql = "A_insert_renewal_new_delayed"

        para(0) = New SqlParameter("@renewal_id", c.renewal_id)
        para(1) = New SqlParameter("@StudentId", c.StudentId)
        para(2) = New SqlParameter("@renewal_yr_no", c.renewal_yr_no)
        para(3) = New SqlParameter("@percentage", c.percentage)
        para(4) = New SqlParameter("@Yr_Tut_Fees", c.Yr_Tut_Fees)
        para(5) = New SqlParameter("@Yr_Oth_Fees", c.Yr_Oth_Fees)
        para(6) = New SqlParameter("@Yr_Tot_Fees", c.Yr_Tot_Fees)
        para(7) = New SqlParameter("@Req_Document", c.Req_Document)
        para(8) = New SqlParameter("@Remain_Document", c.Remain_Document)
        para(9) = New SqlParameter("@Exam_system", c.Exam_system)
        para(10) = New SqlParameter("@Result_system", c.Result_system)
        para(11) = New SqlParameter("@Spi_from", c.Spi_from)
        para(12) = New SqlParameter("@Atten_above75", c.Atten_above75)
        para(13) = New SqlParameter("@Desp_action", c.Desp_action)
        para(14) = New SqlParameter("@aadhar_no", c.aadhar_no)
        para(15) = New SqlParameter("@ration_card_no", c.ration_card_no)
        para(16) = New SqlParameter("@desp_detail", c.desciplne_detail)
        para(17) = New SqlParameter("@sem1_obtain", c.sem1_obtain)
        para(18) = New SqlParameter("@sem1_tot", c.sem1_total)
        para(19) = New SqlParameter("@sem2_obtain", c.sem2_obtain)
        para(20) = New SqlParameter("@sem2_tot", c.sem2_total)
        para(21) = New SqlParameter("@sem1_grd", c.sem1_gr)
        para(22) = New SqlParameter("@sem2_grd", c.sem2_gr)
        para(23) = New SqlParameter("@sem1_eq", c.sem1_eq)
        para(24) = New SqlParameter("@sem2_eq", c.sem2_eq)
        para(25) = New SqlParameter("@Bank_ID", DBNull.Value)
        para(26) = New SqlParameter("@Bank_AC", c.Bank_AC)
        para(27) = New SqlParameter("@Bank_state", c.Bank_state)
        para(28) = New SqlParameter("@Enroll_no", c.Enroll_no)

        para(29) = New SqlParameter("@hostel_status", c.hostel_status)
        para(30) = New SqlParameter("@hostel_type", c.hostel_type)
        para(31) = New SqlParameter("@hostel_room_no", c.hostel_room_no)
        para(32) = New SqlParameter("@hostel_block_no", c.hostel_block_no)
        para(33) = New SqlParameter("@hostel_add", c.hostel_add)
        para(34) = New SqlParameter("@hdistrict", c.hdistrict)
        para(35) = New SqlParameter("@htaluka", c.htaluka)
        para(36) = New SqlParameter("@hvillage", c.hvillage)

        para(37) = New SqlParameter("@op", op)
        para(38) = New SqlParameter("@aadh_father", DBNull.Value)
        para(39) = New SqlParameter("@aadh_mother", DBNull.Value)


        para(40) = New SqlParameter("@Bank_name", c.Bank_name)
        para(41) = New SqlParameter("@Branch_name", c.Branch_name)
        para(42) = New SqlParameter("@Bank_ifsc_code", c.Bank_ifsc_code)
        para(43) = New SqlParameter("@Bank_district", c.Bank_district)
        para(44) = New SqlParameter("@Father_Income", c.Father_Income)
        para(45) = New SqlParameter("@Mother_Income", c.Mother_Income)
        para(46) = New SqlParameter("@Other_Income", c.Other_Income)
        para(47) = New SqlParameter("@Total_Income", c.Total_Income)

        para(48) = New SqlParameter("@PAN_Mother", c.PAN_Mother)
        para(49) = New SqlParameter("@PAN_Father", c.PAN_Father)
        para(50) = New SqlParameter("@STATE_CD", c.STATE_CD)
        para(51) = New SqlParameter("@Father_proffession_othr", c.Father_proffession_othr)
        para(52) = New SqlParameter("@Mother_proffession_othr", c.Mother_proffession_othr)
        para(53) = New SqlParameter("@itr_flag", DBNull.Value)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function


    Public Function update_renew(ByVal c As Renewal) As Integer
        Dim para(36) As SqlParameter
        Sql = "A_update_renewal"
        para(0) = New SqlParameter("@renewal_id", c.renewal_id)
        para(1) = New SqlParameter("@StudentId", c.StudentId)
        para(2) = New SqlParameter("@renewal_yr_no", c.renewal_yr_no)
        para(3) = New SqlParameter("@percentage", c.percentage)
        para(4) = New SqlParameter("@Yr_Tut_Fees", c.Yr_Tut_Fees)
        para(5) = New SqlParameter("@Yr_Oth_Fees", c.Yr_Oth_Fees)
        para(6) = New SqlParameter("@Yr_Tot_Fees", c.Yr_Tot_Fees)
        para(7) = New SqlParameter("@Req_Document", c.Req_Document)
        para(8) = New SqlParameter("@Remain_Document", c.Remain_Document)
        para(9) = New SqlParameter("@Exam_system", c.Exam_system)
        para(10) = New SqlParameter("@Result_system", c.Result_system)
        para(11) = New SqlParameter("@Spi_from", c.Spi_from)
        para(12) = New SqlParameter("@Atten_above75", c.Atten_above75)
        para(13) = New SqlParameter("@Desp_action", c.Desp_action)
        para(14) = New SqlParameter("@aadhar_no", c.aadhar_no)
        para(15) = New SqlParameter("@ration_card_no", c.ration_card_no)
        para(16) = New SqlParameter("@desp_detail", c.desciplne_detail)
        para(17) = New SqlParameter("@sem1_obtain", c.sem1_obtain)
        para(18) = New SqlParameter("@sem1_tot", c.sem1_total)
        para(19) = New SqlParameter("@sem2_obtain", c.sem2_obtain)
        para(20) = New SqlParameter("@sem2_tot", c.sem2_total)
        para(21) = New SqlParameter("@sem1_grd", c.sem1_gr)
        para(22) = New SqlParameter("@sem2_grd", c.sem2_gr)
        para(23) = New SqlParameter("@sem1_eq", c.sem1_eq)
        para(24) = New SqlParameter("@sem2_eq", c.sem2_eq)
        para(25) = New SqlParameter("@Bank_ID", c.Bank_ID)
        para(26) = New SqlParameter("@Bank_AC", c.Bank_AC)
        para(27) = New SqlParameter("@Bank_state", c.Bank_state)
        para(28) = New SqlParameter("@Enroll_no", c.Enroll_no)

        para(29) = New SqlParameter("@hostel_status", c.hostel_status)
        para(30) = New SqlParameter("@hostel_type", c.hostel_type)
        para(31) = New SqlParameter("@hostel_room_no", c.hostel_room_no)
        para(32) = New SqlParameter("@hostel_block_no", c.hostel_block_no)
        para(33) = New SqlParameter("@hostel_add", c.hostel_add)
        para(34) = New SqlParameter("@hdistrict", c.hdistrict)
        para(35) = New SqlParameter("@htaluka", c.htaluka)
        para(36) = New SqlParameter("@hvillage", c.hvillage)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function Update_Lock_ren(ByVal stdid As String, ByVal renid As Integer)
        Sql = "A_update_renlock"
        Dim para(1) As SqlParameter
        para(0) = New SqlParameter("@studentid", stdid)
        para(1) = New SqlParameter("@renid", renid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
    End Function
    Public Function Update_Lock_del(ByVal stdid As String, ByVal renid As Integer)
        Sql = "A_update_lock_delayed"
        Dim para(1) As SqlParameter
        para(0) = New SqlParameter("@studentid", stdid)
        para(1) = New SqlParameter("@renid", renid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
    End Function



    '==================================== Aashish 12/08/10======================================
















    Public Function Update_Admission(ByVal c As Admission) As Integer
        Dim para(49) As SqlParameter
        Sql = "Y_update_admission_new"
        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@University_Code", c.University_name)
        para(2) = New SqlParameter("@Oth_University", c.Oth_university)
        para(3) = New SqlParameter("@Programe_Code", c.programe_name)
        para(4) = New SqlParameter("@Oth_Programe", c.Oth_Programe)
        para(5) = New SqlParameter("@Institute_Code", c.Institute_Name)
        para(6) = New SqlParameter("@Oth_Institute", c.Oth_Institute)
        para(7) = New SqlParameter("@Type_Instute", c.Institute_type)
        para(8) = New SqlParameter("@Instute_Add", c.Instute_Add)
        para(9) = New SqlParameter("@Inst_State", c.State)
        para(10) = New SqlParameter("@Inst_District", c.District)
        para(11) = New SqlParameter("@Inst_Taluka", c.Taluka)

        para(12) = New SqlParameter("@Inst_Pincode", c.Pincode)
        para(13) = New SqlParameter("@Course_Code", c.Name_of_course)
        para(14) = New SqlParameter("@Oth_Course", c.Oth_Course)
        para(15) = New SqlParameter("@Duration_Course", c.Duration_Course)
        para(16) = New SqlParameter("@Yr_Tut_Fees", c.Yr_tut_fees)
        para(17) = New SqlParameter("@Yr_Oth_Fees", c.Other_fees)
        para(18) = New SqlParameter("@Yr_Tot_Fees", c.Tot_Fees)
        para(19) = New SqlParameter("@oth_state", c.oth_state)
        para(20) = New SqlParameter("@oth_district", c.oth_district)
        para(21) = New SqlParameter("@oth_taluka", c.oth_taluka)

        '================= 05 OCT 2015========================

        para(22) = New SqlParameter("@NRI", c.NRI)
        para(23) = New SqlParameter("@TFW", c.TFW)

        '================= 05 OCT 2015========================
        '================= 06 OCT 2015========================
        para(24) = New SqlParameter("@hostel_status", c.hostel_status)
        para(25) = New SqlParameter("@hostel_type", c.hostel_type)
        para(26) = New SqlParameter("@hostel_room_no", c.hostel_room_no)
        para(27) = New SqlParameter("@hostel_block_no", c.hostel_block_no)
        para(28) = New SqlParameter("@hostel_add", c.hostel_add)
        para(29) = New SqlParameter("@hdistrict", c.hdistrict)
        para(30) = New SqlParameter("@htaluka", c.htaluka)
        para(31) = New SqlParameter("@hvillage", c.hvillage)
        para(32) = New SqlParameter("@Other_Scholarship", c.Other_Scholarship)
        para(33) = New SqlParameter("@Details_remarks", c.Details_remarks)
        '================= 06 OCT 2015========================
        '================= 07 OCT 2015========================
        para(34) = New SqlParameter("@Req_Document", c.Req_Document)
        para(35) = New SqlParameter("@Remain_Document", c.Remain_Document)


        para(36) = New SqlParameter("@HSCYear", c.HSCYear)
        para(37) = New SqlParameter("@HSCMonth", c.HSCMonth)
        para(38) = New SqlParameter("@SDistID", c.SDistID)
        para(39) = New SqlParameter("@STalukaID", c.STalukaID)
        para(40) = New SqlParameter("@SVIllage", c.SVIllage)
        para(41) = New SqlParameter("@School_Name", c.School_Name)
        para(42) = New SqlParameter("@School_Address", c.school_address)
        para(43) = New SqlParameter("@School_LL_PhoneNo", c.School_LL_PhoneNo)
        para(44) = New SqlParameter("@Percentage", c.Percentage)
        para(45) = New SqlParameter("@Percentile", c.Percentile)
        para(46) = New SqlParameter("@Diploma_type", c.Diploma_type)
        para(47) = New SqlParameter("@adm_req", c.adm_req)



        If c.resultmarksheet Is Nothing Then

            para(48) = New SqlParameter("@resultmarksheet", DBNull.Value)
        Else
            para(48) = New SqlParameter("@resultmarksheet", c.resultmarksheet)
        End If

        para(49) = New SqlParameter("@Admission_managmentquota", c.Admission_managmentquota)


        '================= 07 OCT 2015========================

        'para(22) = New SqlParameter("@total_amount", c.total_amount)
        'para(23) = New SqlParameter("@Name_Guarantor", c.Name_Guarantor)
        'para(24) = New SqlParameter("@Address", c.Address)
        'para(25) = New SqlParameter("@city", c.city)
        'para(26) = New SqlParameter("@pincode", c.Pincode)
        'para(27) = New SqlParameter("@state_name", c.state_name)
        'para(28) = New SqlParameter("@Nature_Security", c.Nature_Security)
        'para(29) = New SqlParameter("@Location", c.Location)
        'para(30) = New SqlParameter("@Present_value", c.Present_value)
        'para(31) = New SqlParameter("@original_value", c.original_value)





        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function Update_Lock(ByVal stdid As String)
        Sql = "V_update_lock"
        Dim para(0) As SqlParameter
        para(0) = New SqlParameter("@studentid", stdid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
    End Function


    Public Function Check_admission_lock(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_check_Admission_lock"
        para(0) = New SqlParameter("@stid", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function GetBankById(ByVal bankid As Integer) As DataSet
        Dim para(0) As SqlParameter
        Sql = "GetBankById"
        para(0) = New SqlParameter("@bankid", bankid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function LockBankInfo(ByVal stid As String) As String
        Dim para(0) As SqlParameter
        Sql = "Lock_BankInfo_A"
        para(0) = New SqlParameter("@studentid", stid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function

    Public Function ChckBankInfo_Lock(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "BankLock_Check_A"
        para(0) = New SqlParameter("@studentid", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function


    Public Function ADD_SSOUserOffice(ByVal UserID As Long, ByVal FullName As String, ByVal UserName As String, _
                                  ByVal OfficeID As Long, ByVal Office_Eng As String, ByVal DesignationID As Integer, ByVal usr_mob_no As String, _
                                  ByVal Designation As String, ByVal OfficeDefinitionID As Integer, ByVal OfficeDefinition As String, _
                                  ByVal IPAddress As String) As Long
        Dim para(11) As SqlParameter
        Dim Sql As String = "SSO_UserLog"
        Try

            para(0) = New SqlParameter("@UserID", UserID)
            para(1) = New SqlParameter("@FullName", FullName)
            para(2) = New SqlParameter("@UserName", UserName)
            para(3) = New SqlParameter("@OfficeID", OfficeID)
            para(4) = New SqlParameter("@Office_Eng", Office_Eng)
            para(5) = New SqlParameter("@DesignationID", DesignationID)
            para(6) = New SqlParameter("@usr_mob_no", usr_mob_no)
            para(7) = New SqlParameter("@Designation", Designation)
            para(8) = New SqlParameter("@OfficeDefinitionID", OfficeDefinitionID)
            para(9) = New SqlParameter("@OfficeDefinition", OfficeDefinition)
            para(10) = New SqlParameter("@IPAddress", IPAddress)
            para(11) = New SqlParameter("@ReturnValue", SqlDbType.BigInt)
            para(11).Direction = ParameterDirection.Output

            DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)

        Catch Ex As Exception
            Throw Ex
        End Try
        Return para(11).Value
    End Function

    Public Function Bind_University() As DataSet
        Sql = "Y_Bind_university_sp"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function

    Public Function Bind_unimax() As DataSet
        Sql = "A_get_uni_max"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function


    Public Function Bind_progmax() As DataSet
        Sql = "A_get_pro_max"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function

    Public Function Bind_instgmax() As DataSet
        Sql = "A_get_inst_max"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function

    Public Function Bind_coursemax() As DataSet
        Sql = "A_get_course_max"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function


    Public Function Bind_mprogall() As DataSet
        Sql = "A_bind_MProgall_sp"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function



    Public Function Bind_prog(ByVal uni_code As Integer) As DataSet
        Dim para(0) As SqlParameter
        para(0) = New SqlParameter("@University_Code", uni_code)
        Sql = "A_Bind_Programe_sp"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function



    Public Function get_role_access(ByVal url As String, ByVal Rolestr As String) As DataSet




        Dim para(1) As SqlParameter
        para(0) = New SqlParameter("@url", url)
        para(1) = New SqlParameter("@Rolestr", Rolestr)
        Sql = "A_get_role_access"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function


    Public Function getStudentDocs(ByVal studentId As String) As DataSet




        Dim para(0) As SqlParameter
        para(0) = New SqlParameter("@studentId", studentId)

        Sql = "getStudentDocs"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function

    Public Function getStudentDocsRen(ByVal studentId As String, ByVal renid As Integer) As DataSet




        Dim para(1) As SqlParameter
        para(0) = New SqlParameter("@studentId", studentId)
        para(1) = New SqlParameter("@renid", renid)
        Sql = "getStudentDocsRen"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function




    Public Function Bind_course(ByVal prog As Integer, ByVal comm As Integer) As DataSet
        Dim para(1) As SqlParameter
        para(0) = New SqlParameter("@program_code", prog)
        para(1) = New SqlParameter("@CT_DT", comm)
        Sql = "A_Bind_Course_by_prog_commi"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function




    Public Function select_scheme_onoff(ByVal sch_year As Integer) As DataSet
        Dim para(0) As SqlParameter
        para(0) = New SqlParameter("@sch_year", sch_year)
        'para(1) = New SqlParameter("@CT_DT", comm)
        Sql = "select_scheme_onoff"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function



    Public Function Search_university(ByVal uni_code As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Search_university_sp"
        para(0) = New SqlParameter("@University_Code", uni_code)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function Update_University(ByVal c As table_master) As Integer
        Dim para(1) As SqlParameter
        Sql = "Y_Update_university_sp"
        para(0) = New SqlParameter("@University_Code", c.University_Code)
        para(1) = New SqlParameter("@University_Name", c.University_Name)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function Delete_University(ByVal University_Code As Int16) As Integer
        Dim para(0) As SqlParameter
        Sql = "Y_Muniversity_Delete"
        para(0) = New SqlParameter("@University_Code", University_Code)
        iRetVal = DB.ExecuteString(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function Forgotdata(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Bind_check_Forgot_time_Sp"
        para(0) = New SqlParameter("@stid", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function Fetch_mobile(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Fetch_MobileNo_Sp"
        para(0) = New SqlParameter("@stid", stid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function Passwrd_reset(ByVal studentid As String, ByVal password As String, ByVal MobNo As String) As Integer
        ' Try
        Dim param(2) As SqlParameter
        Sql = "Y_PassWrd_Reset"

        param(0) = New SqlParameter("@StudentId", studentid)
        param(1) = New SqlParameter("@password", password)
        param(2) = New SqlParameter("@MobNo", MobNo)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function
    Public Function Insert_PrintLog(ByVal stid As String) As Integer
        Dim para(0) As SqlParameter
        Sql = "Insert_PrintLog_Record_A"
        para(0) = New SqlParameter("@stid", stid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function
    '=============================================== Aashish 17/08/2015===============================================

    Public Function Update_PrintID_ren(ByVal prntid As Integer, ByVal stid As String, ByVal renid As Integer) As Integer
        Dim para(2) As SqlParameter
        Sql = "A_Ren_Update_PrintID_A"
        para(0) = New SqlParameter("@prntid", prntid)
        para(1) = New SqlParameter("@stid", stid)
        para(2) = New SqlParameter("@renid", renid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function


    Public Function insert_scheme_onoff(ByVal Sch_year As Integer, ByVal activity_id As String, ByVal Start_date As String, ByVal End_date As String, ByVal active As String, ByVal ssoid_officeid As String, ByVal ssouserid As String, ByVal ssodesiid As String, ByVal Ct_dt As String, ByVal IPAddress As String) As Integer
        Dim para(9) As SqlParameter
        Sql = "insert_scheme_onoff"
        para(0) = New SqlParameter("@Sch_year", Sch_year)
        para(1) = New SqlParameter("@activity_id", activity_id)
        para(2) = New SqlParameter("@Start_date", Start_date)
        para(3) = New SqlParameter("@End_date", End_date)

        para(4) = New SqlParameter("@active", active)
        para(5) = New SqlParameter("@ssoid_officeid", ssoid_officeid)
        para(6) = New SqlParameter("@ssouserid", ssouserid)
        para(7) = New SqlParameter("@ssodesiid", ssodesiid)
        para(8) = New SqlParameter("@Ct_dt", Ct_dt)
        para(9) = New SqlParameter("@IPAddress", IPAddress)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function




    Public Function insert_review(ByVal studentid As String, ByVal renid As String, ByVal review As String, ByVal sso As Integer, ByVal fn As String, ByVal ip As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(7) As SqlParameter
        Sql = "A_update_review_docs"

        param(0) = New SqlParameter("@StudentId", studentid)
        param(1) = New SqlParameter("@renewal_id", renid)
        param(2) = New SqlParameter("@review_docs", review)
        param(3) = New SqlParameter("@SSOUserID", sso)
        param(4) = New SqlParameter("@FullName", fn)
        param(5) = New SqlParameter("@IPAddress", ip)
        param(6) = New SqlParameter("@SSOdesID", SSOdesID)
        param(7) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function insert_sahay_data_ren(ByVal studentid As String, ByVal renid As String, ByVal tfs As Integer, ByVal hs As Integer, ByVal bs As Integer, ByVal a As String, ByVal b As Integer, ByVal c As String, ByVal kkn As Integer, ByVal ds As String, ByVal sso As Integer, ByVal fn As String, ByVal ip As String, ByVal next_eli As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(15) As SqlParameter
        Sql = "A_update_sahay_ren"

        param(0) = New SqlParameter("@StudentId", studentid)
        param(1) = New SqlParameter("@renewal_id", renid)
        param(2) = New SqlParameter("@tution_fee_sahay", tfs)
        param(3) = New SqlParameter("@hostel_sahay", hs)
        param(4) = New SqlParameter("@book_sahay", bs)
        param(5) = New SqlParameter("@appstatus", a)
        param(6) = New SqlParameter("@res", b)
        param(7) = New SqlParameter("@remarks", c)
        param(8) = New SqlParameter("@kkn_sahay", kkn)
        param(9) = New SqlParameter("@dep_remarks", ds)

        param(10) = New SqlParameter("@SSOUserID", sso)
        param(11) = New SqlParameter("@FullName", fn)
        param(12) = New SqlParameter("@IPAddress", ip)
        param(13) = New SqlParameter("@next_eli", next_eli)
        param(14) = New SqlParameter("@SSOdesID", SSOdesID)
        param(15) = New SqlParameter("@SSOofficeID", SSOofficeID)
        'param(14) = New SqlParameter("@exempt", exempt)
        'param(15) = New SqlParameter("@revised", revised)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function insert_sahay_data(ByVal studentid As String, ByVal tfs As Integer, ByVal hs As Integer, ByVal bs As Integer, ByVal a As String, ByVal b As Integer, ByVal c As String, ByVal kkn As Integer, ByVal ds As String, ByVal sso As Integer, ByVal fn As String, ByVal ip As String, ByVal next_eli As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(14) As SqlParameter
        Sql = "A_update_sahay"

        param(0) = New SqlParameter("@StudentId", studentid)
        param(1) = New SqlParameter("@tution_fee_sahay", tfs)
        param(2) = New SqlParameter("@hostel_sahay", hs)
        param(3) = New SqlParameter("@book_sahay", bs)
        param(4) = New SqlParameter("@appstatus", a)
        param(5) = New SqlParameter("@res", b)
        param(6) = New SqlParameter("@remarks", c)
        param(7) = New SqlParameter("@kkn_sahay", kkn)
        param(8) = New SqlParameter("@dep_remarks", ds)


        param(9) = New SqlParameter("@SSOUserID", sso)
        param(10) = New SqlParameter("@FullName", fn)
        param(11) = New SqlParameter("@IPAddress", ip)
        param(12) = New SqlParameter("@next_eli", next_eli)

        param(13) = New SqlParameter("@SSOdesID", SSOdesID)
        param(14) = New SqlParameter("@SSOofficeID", SSOofficeID)

        'param(13) = New SqlParameter("@exempt", exempt)
        'param(14) = New SqlParameter("@revised", revised)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function insert_uni(ByVal uc As Integer, ByVal tfs As String, ByVal uid As Integer, ByVal ip As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(5) As SqlParameter
        Sql = "A_insert_university_sp"

        param(0) = New SqlParameter("@University_Code", uc)
        param(1) = New SqlParameter("@University_Name", tfs)
        param(2) = New SqlParameter("@SSO_UserID", uid)
        param(3) = New SqlParameter("@IPAddress", ip)
        param(4) = New SqlParameter("@SSOdesID", SSOdesID)
        param(5) = New SqlParameter("@SSOofficeID", SSOofficeID)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function insert_prog(ByVal uc As Integer, ByVal pc As Integer, ByVal pn As String, ByVal std As Integer, ByVal uid As Integer, ByVal ip As String) As Integer
        ' Try
        Dim param(5) As SqlParameter
        Sql = "A_insert_prog_sp"

        param(0) = New SqlParameter("@University_Code", uc)
        param(1) = New SqlParameter("@Programe_Code", pc)
        param(2) = New SqlParameter("@Programe_Name", pn)
        param(3) = New SqlParameter("@EduStd", std)
        param(4) = New SqlParameter("@SSO_UserID", uid)
        param(5) = New SqlParameter("@IPAddress", ip)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function insert_inst(ByVal uc As Integer, ByVal pc As Integer, ByVal ic As Integer, ByVal inn As String, ByVal af As Integer?, ByVal uid As Integer, ByVal ip As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(8) As SqlParameter
        Sql = "A_insert_inst_sp"

        param(0) = New SqlParameter("@University_Code", uc)
        param(1) = New SqlParameter("@Programe_Code", pc)
        param(2) = New SqlParameter("@Institute_Code", ic)
        param(3) = New SqlParameter("@Instute_Name", inn)
        If af Is Nothing Then
            param(4) = New SqlParameter("@Annual_Fees", DBNull.Value)
        Else
            param(4) = New SqlParameter("@Annual_Fees", af)
        End If

        param(5) = New SqlParameter("@SSO_UserID", uid)
        param(6) = New SqlParameter("@IPAddress", ip)
        param(7) = New SqlParameter("@SSOdesID", SSOdesID)
        param(8) = New SqlParameter("@SSOofficeID", SSOofficeID)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function insert_course(ByVal cd As Integer, ByVal ci As Integer, ByVal cn As String, ByVal pc As Integer, ByVal uid As Integer, ByVal ip As String, ByVal duration As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(8) As SqlParameter
        Sql = "A_insert_course_sp"

        param(0) = New SqlParameter("@CT_DT", cd)
        param(1) = New SqlParameter("@CourseID", ci)
        param(2) = New SqlParameter("@Course_Name", cn)
        param(3) = New SqlParameter("@Programe_Code", pc)

        param(4) = New SqlParameter("@SSO_UserID", uid)
        param(5) = New SqlParameter("@IPAddress", ip)
        param(6) = New SqlParameter("@duration", duration)

        param(7) = New SqlParameter("@SSOdesID", SSOdesID)
        param(8) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function update_course(ByVal cd As Integer, ByVal ci As Integer, ByVal cn As String, ByVal pc As Integer, ByVal uid As Integer, ByVal ip As String, ByVal duration As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(8) As SqlParameter
        Sql = "A_update_course_sp"

        param(0) = New SqlParameter("@CT_DT", cd)
        param(1) = New SqlParameter("@CourseID", ci)
        param(2) = New SqlParameter("@Course_Name", cn)
        param(3) = New SqlParameter("@Programe_Code", pc)
        param(4) = New SqlParameter("@SSO_UserID", uid)
        param(5) = New SqlParameter("@IPAddress", ip)
        param(6) = New SqlParameter("@duration", duration)
        param(7) = New SqlParameter("@SSOdesID", SSOdesID)
        param(8) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function update_inst(ByVal uc As Integer, ByVal pc As Integer, ByVal ic As Integer, ByVal inn As String, ByVal af As Integer?, ByVal uid As Integer, ByVal ip As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(8) As SqlParameter
        Sql = "A_update_inst_sp"

        param(0) = New SqlParameter("@University_Code", uc)
        param(1) = New SqlParameter("@Programe_Code", pc)
        param(2) = New SqlParameter("@Institute_Code", ic)
        param(3) = New SqlParameter("@Instute_Name", inn)
        If af Is Nothing Then
            param(4) = New SqlParameter("@Annual_Fees", DBNull.Value)
        Else
            param(4) = New SqlParameter("@Annual_Fees", af)
        End If
        param(5) = New SqlParameter("@SSO_UserID", uid)
        param(6) = New SqlParameter("@IPAddress", ip)

        param(7) = New SqlParameter("@SSOdesID", SSOdesID)
        param(8) = New SqlParameter("@SSOofficeID", SSOofficeID)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function update_prog(ByVal uc As Integer, ByVal pc As Integer, ByVal pn As String, ByVal std As Integer, ByVal uid As Integer, ByVal ip As String) As Integer
        ' Try
        Dim param(5) As SqlParameter
        Sql = "A_update_prog_sp"

        param(0) = New SqlParameter("@University_Code", uc)
        param(1) = New SqlParameter("@Programe_Code", pc)
        param(2) = New SqlParameter("@Programe_Name", pn)
        param(3) = New SqlParameter("@EduStd", std)
        param(4) = New SqlParameter("@SSO_UserID", uid)
        param(5) = New SqlParameter("@IPAddress", ip)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function update_uni(ByVal uc As Integer, ByVal tfs As String, ByVal uid As Integer, ByVal ip As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(5) As SqlParameter
        Sql = "A_update_university_sp"


        param(0) = New SqlParameter("@University_Code", uc)
        param(1) = New SqlParameter("@University_Name", tfs)

        param(2) = New SqlParameter("@SSO_UserID", uid)
        param(3) = New SqlParameter("@IPAddress", ip)
        param(4) = New SqlParameter("@SSOdesID", SSOdesID)
        param(5) = New SqlParameter("@SSOofficeID", SSOofficeID)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function




    Public Function update_progall(ByVal pc As Integer, ByVal pn As String, ByVal uid As Integer, ByVal ip As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(5) As SqlParameter
        Sql = "A_update_MProgall_sp"


        param(0) = New SqlParameter("@Programe_Code", pc)
        param(1) = New SqlParameter("@Programe_Name", pn)
        'param(2) = New SqlParameter("@SSO_OfficeId", hs)
        param(2) = New SqlParameter("@SSO_UserID", uid)
        param(3) = New SqlParameter("@IPAddress", ip)
        param(4) = New SqlParameter("@SSOdesID", SSOdesID)
        param(5) = New SqlParameter("@SSOofficeID", SSOofficeID)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function

    Public Function insert_progall(ByVal pc As Integer, ByVal pn As String, ByVal uid As Integer, ByVal ip As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        ' Try
        Dim param(5) As SqlParameter
        Sql = "A_insert_MProgall_sp"


        param(0) = New SqlParameter("@Programe_Code", pc)
        param(1) = New SqlParameter("@Programe_Name", pn)
        'param(2) = New SqlParameter("@SSO_OfficeId", hs)
        param(2) = New SqlParameter("@SSO_UserID", uid)
        param(3) = New SqlParameter("@IPAddress", ip)

        param(4) = New SqlParameter("@SSOdesID", SSOdesID)
        param(5) = New SqlParameter("@SSOofficeID", SSOofficeID)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    Public Function delete_uni(ByVal uc As Integer) As Integer
        ' Try
        Dim param(0) As SqlParameter
        Sql = "A_delete_university_sp"
        param(0) = New SqlParameter("@University_Code", uc)
        'param(1) = New SqlParameter("@University_Name", tfs)
        'param(2) = New SqlParameter("@SSO_OfficeId", hs)



        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, param)
        Return iRetVal

    End Function


    '======================================================================================================================










    Public Function Update_PrintID(ByVal prntid As Integer, ByVal stid As String) As Integer
        Dim para(1) As SqlParameter
        Sql = "Update_PrintID_A"
        para(0) = New SqlParameter("@prntid", prntid)
        para(1) = New SqlParameter("@stid", stid)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function

    Public Function Update_Date_studentData(ByVal stid As String, ByVal dt As String, ByVal userid As Int64) As Integer
        Dim para(2) As SqlParameter
        Sql = "Y_Update_Birthdate_Studentdata"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@dob", dt)
        para(2) = New SqlParameter("@userid", userid)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function Update_Gender_studentData(ByVal stid As String, ByVal gender As String, ByVal userid As Int64) As Integer
        Dim para(2) As SqlParameter
        Sql = "Y_Update_Gender_Studentdata"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@gender", gender)
        para(2) = New SqlParameter("@userid", userid)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    '=============================================== Aashish 09/09/2015========================================================
    Public Function Student_unlock_ren(ByVal stid As String, ByVal userid As Int64, ByVal username As String, ByVal Remark As String, ByVal retdiff As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(6) As SqlParameter
        Sql = "A_Student_unlock_ren"
        para(0) = New SqlParameter("@studentid", stid)
        para(1) = New SqlParameter("@sso_user_id", userid)
        para(2) = New SqlParameter("@sso_user", username)
        para(3) = New SqlParameter("@remarks", Remark)
        para(4) = New SqlParameter("@renewal_id", retdiff)
        para(5) = New SqlParameter("@SSOdesID", SSOdesID)
        para(6) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function Student_unlock_del(ByVal stid As String, ByVal userid As Int64, ByVal username As String, ByVal Remark As String, ByVal retdiff As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(6) As SqlParameter
        Sql = "A_Student_unlock_del"
        para(0) = New SqlParameter("@studentid", stid)
        para(1) = New SqlParameter("@sso_user_id", userid)
        para(2) = New SqlParameter("@sso_user", username)
        para(3) = New SqlParameter("@remarks", Remark)
        para(4) = New SqlParameter("@renewal_id", retdiff)
        para(5) = New SqlParameter("@SSOdesID", SSOdesID)
        para(6) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Student_unlock_ren_pen(ByVal stid As String, ByVal userid As Int64, ByVal username As String, ByVal Remark As String, ByVal retdiff As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(6) As SqlParameter
        Sql = "A_Student_unlock_ren_pen"
        para(0) = New SqlParameter("@studentid", stid)
        para(1) = New SqlParameter("@sso_user_id", userid)
        para(2) = New SqlParameter("@sso_user", username)
        para(3) = New SqlParameter("@remarks", Remark)
        para(4) = New SqlParameter("@renewal_id", retdiff)
        para(5) = New SqlParameter("@SSOdesID", SSOdesID)
        para(6) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function


    Public Function save_dep_remarks(ByVal stid As String, ByVal retdiff As Integer, ByVal ds As String) As Integer
        Dim para(2) As SqlParameter
        Sql = "A_save_dep_remarks"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renid", retdiff)
        para(2) = New SqlParameter("@dep_remarks", ds)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function



    '=============================================== 

    Public Function Student_unlock(ByVal stid As String, ByVal userid As Int64, ByVal username As String, ByVal Remark As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(5) As SqlParameter
        Sql = "Y_Student_unlock"
        para(0) = New SqlParameter("@studentid", stid)
        para(1) = New SqlParameter("@sso_user_id", userid)
        para(2) = New SqlParameter("@sso_user", username)
        para(3) = New SqlParameter("@remarks", Remark)
        para(4) = New SqlParameter("@SSOdesID", SSOdesID)
        para(5) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Student_unlock_pen(ByVal stid As String, ByVal userid As Int64, ByVal username As String, ByVal Remark As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(5) As SqlParameter
        Sql = "A_Student_unlock_pen"
        para(0) = New SqlParameter("@studentid", stid)
        para(1) = New SqlParameter("@sso_user_id", userid)
        para(2) = New SqlParameter("@sso_user", username)
        para(3) = New SqlParameter("@remarks", Remark)
        para(4) = New SqlParameter("@SSOdesID", SSOdesID)
        para(5) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Send_query(ByVal qry As String) As DataSet

        Sql = qry
        RetDS = DB.ExecuteDataSet(CommandType.Text, Sql)
        Return RetDS

    End Function

    Public Function Fetch_SMS_Query(ByVal id As Int16) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Menu_sms"
        para(0) = New SqlParameter("@id", id)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function Update_Modify_data(ByVal stid As String, ByVal field_detail As String, ByVal old_value As String, ByVal new_value As String, ByVal userid As Int64, ByVal fullname As String, ByVal code As Int16, ByVal IPAddress As String, ByVal sch_year As Int64, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(10) As SqlParameter
        Sql = "Y_Modify_Log"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@Field_Details", field_detail)
        para(2) = New SqlParameter("@Old_value", old_value)
        para(3) = New SqlParameter("@new_value", new_value)
        para(4) = New SqlParameter("@userid", userid)
        para(5) = New SqlParameter("@FullName", fullname)
        para(6) = New SqlParameter("@code", code)
        para(7) = New SqlParameter("@IPAddress", IPAddress)
        para(8) = New SqlParameter("@sch_year", sch_year)
        para(9) = New SqlParameter("@SSOdesID", SSOdesID)
        para(10) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Update_Modify_bank_data(ByVal stid As String, ByVal renewal_id As Integer, ByVal Bank_AC As String, ByVal Bank_name As String, ByVal Branch_name As String, ByVal Bank_ifsc_code As String, ByVal Bank_district As String, ByVal STATE_CD As Int64, ByVal IPAddress As String, ByVal fullname As String, ByVal SSOUserID As Int64, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(12) As SqlParameter
        Sql = "A_Modify_bank_Log"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renewal_id", renewal_id)
        para(2) = New SqlParameter("@Bank_AC", Bank_AC)
        para(3) = New SqlParameter("@Bank_name", Bank_name)
        para(4) = New SqlParameter("@Branch_name", Branch_name)
        para(5) = New SqlParameter("@Bank_ifsc_code", Bank_ifsc_code)
        para(6) = New SqlParameter("@Bank_district", Bank_district)
        para(7) = New SqlParameter("@STATE_CD", STATE_CD)
        para(8) = New SqlParameter("@IPAddress", IPAddress)
        para(9) = New SqlParameter("@FullName", fullname)
        para(10) = New SqlParameter("@SSOUserID", SSOUserID)
        para(11) = New SqlParameter("@SSOdesID", SSOdesID)
        para(12) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Update_bankpending_flag(ByVal stid As String, ByVal renewal_id As Integer, ByVal apptype As Integer) As Integer
        Dim para(2) As SqlParameter
        Sql = "Update_bankpending_flag"
        para(0) = New SqlParameter("@stid", stid)
        para(1) = New SqlParameter("@renid", renewal_id)
        para(2) = New SqlParameter("@apptype", apptype)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function











    Public Function Update_stu_bank_pending(ByVal stid As String, ByVal renewal_id As Integer, ByVal SSOUserID As Int64, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(4) As SqlParameter
        Sql = "Update_stu_bank_pending"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renewal_id", renewal_id)

        para(2) = New SqlParameter("@SSOUserID", SSOUserID)
        para(3) = New SqlParameter("@SSOdesID", SSOdesID)
        para(4) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Update_Modify_fee_data(ByVal stid As String, ByVal renewal_id As Integer, ByVal Yr_Tut_Fees As Integer, ByVal Yr_Oth_Fees As Integer, ByVal Yr_Tot_Fees As Integer, ByVal fullname As String, ByVal IPAddress As String, ByVal SSOUserID As Int64, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(9) As SqlParameter
        Sql = "A_Modify_fee_Log"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@renewal_id", renewal_id)
        para(2) = New SqlParameter("@Yr_Tut_Fees", Yr_Tut_Fees)
        para(3) = New SqlParameter("@Yr_Oth_Fees", Yr_Oth_Fees)
        para(4) = New SqlParameter("@Yr_Tot_Fees", Yr_Tot_Fees)
        para(5) = New SqlParameter("@IPAddress", IPAddress)
        para(6) = New SqlParameter("@FullName", fullname)
        para(7) = New SqlParameter("@SSOUserID", SSOUserID)
        para(8) = New SqlParameter("@SSOdesID", SSOdesID)
        para(9) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function



    Public Function Update_renewal_eligiblity(ByVal stid As String, ByVal oper As String, ByVal old As String, ByVal nv As String, ByVal userid As String, ByVal FullName As String, ByVal IPAddress As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(8) As SqlParameter
        Sql = "A_modify_renewal_eligiblity"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@oper", oper)
        para(2) = New SqlParameter("@Old_value", old)
        para(3) = New SqlParameter("@new_value", nv)
        para(4) = New SqlParameter("@userid", userid)
        para(5) = New SqlParameter("@FullName", FullName)
        para(6) = New SqlParameter("@IPAddress", IPAddress)
        para(7) = New SqlParameter("@SSOdesID", SSOdesID)
        para(8) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Update_sahay_data(ByVal stid As String, ByVal tut As Integer, ByVal hos As Integer, ByVal boo As Integer, ByVal userid As String, ByVal FullName As String, ByVal IPAddress As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(8) As SqlParameter
        Sql = "A_modify_sahay"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@tut", tut)
        para(2) = New SqlParameter("@hos", hos)
        para(3) = New SqlParameter("@boo", boo)
        para(4) = New SqlParameter("@userid", userid)
        para(5) = New SqlParameter("@FullName", FullName)
        para(6) = New SqlParameter("@IPAddress", IPAddress)
        para(7) = New SqlParameter("@SSOdesID", SSOdesID)
        para(8) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function



    '--- Added by Abhishek  - 08/OCT/2014 -for Cancelling the Registration--'
    'Public Function Cancel_Registration(ByVal stid As String, ByVal fullname As String, ByVal IPAddress As String) As Integer
    '    Dim para(2) As SqlParameter
    '    Sql = "Cancel_Student_Registration"
    '    para(0) = New SqlParameter("@StudentId", stid)
    '    para(1) = New SqlParameter("@UserName", fullname)
    '    para(2) = New SqlParameter("@IPAddress", IPAddress)
    '    'iRetValDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
    '    iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
    '    Return iRetVal
    'End Function
    Public Function Cancel_Registration(ByVal stid As String, ByVal field_detail As String, ByVal old_value As String, ByVal new_value As String, ByVal userid As Int64, ByVal fullname As String, ByVal code As Int16, ByVal IPAddress As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(9) As SqlParameter
        Sql = "Cancel_Student_Registration"
        para(0) = New SqlParameter("@StudentId", stid)
        para(1) = New SqlParameter("@Field_Details", field_detail)
        para(2) = New SqlParameter("@Old_value", old_value)
        para(3) = New SqlParameter("@new_value", new_value)
        para(4) = New SqlParameter("@userid", userid)
        para(5) = New SqlParameter("@FullName", fullname)
        para(6) = New SqlParameter("@code", code)
        para(7) = New SqlParameter("@IPAddress", IPAddress)
        para(8) = New SqlParameter("@SSOdesID", SSOdesID)
        para(9) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function
    '--- Added by Abhishek  - 08/OCT/2014 -for Cancelling the Registration--'

    '--10/OCT/2014 - This Function Checks Perticular StudentID Data in STUDENTLOGIN TABLE - Added By Abhishek--'
    Public Function Find_StudentLogin_data(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Fetch_StudentLoginData_A"                 '"GET_Student_RegistrationData_A"
        para(0) = New SqlParameter("@StudentId", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    '--10/OCT/2014 - Added By Abhishek--'

    Public Function Fetch_data(ByVal stid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Scholarship_approval_Fetch_data"
        para(0) = New SqlParameter("@stid", stid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function get_ssodata_for_print(ByVal studentid As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "A_get_ssodata_for_print"
        para(0) = New SqlParameter("@StudentId", studentid)

        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)


        Return RetDS
    End Function

    Public Function get_ssodata_for_print_ren(ByVal studentid As String, ByVal retdiff As String) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_get_ssodata_for_print_ren"
        para(0) = New SqlParameter("@StudentId", studentid)
        para(1) = New SqlParameter("@renid", retdiff)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)


        Return RetDS
    End Function

    Public Function Update_Scholarship_Approval(ByVal c As Registration, ssoid As Int64, fullname As String) As Integer
        Dim para(8) As SqlParameter
        Sql = "Y_Stu_reg_Scholarship_approval"
        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@Enroll_no", c.Enroll_no)
        para(2) = New SqlParameter("@Eligible_amt_scholarship", c.Eligible_amt_scholarship)
        para(3) = New SqlParameter("@Final_tuition_fee", c.Final_tuition_fee)
        para(4) = New SqlParameter("@Other_Scholarship", c.Other_Scholarship)
        para(5) = New SqlParameter("@Details_remarks", c.Details_remarks)
        para(6) = New SqlParameter("@Tuition_fee_wiever", c.Tuition_fee_wiever)

        para(7) = New SqlParameter("@ssoid", ssoid)
        para(8) = New SqlParameter("@fullname", fullname)


        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)

        Return iRetVal
    End Function
    '======================================= Aashish 08/09/2015=====================================================

    Public Function Update_Scholarship_Approval_ren(ByVal c As Registration, ssoid As Int64, fullname As String, ByVal retdiff As Integer, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(11) As SqlParameter
        Sql = "A_Stu_reg_Scholarship_ren_approval"
        para(0) = New SqlParameter("@StudentId", c.StudentId)

        para(1) = New SqlParameter("@Enroll_no", c.Enroll_no)
        para(2) = New SqlParameter("@Eligible_amt_scholarship", c.Eligible_amt_scholarship)
        para(3) = New SqlParameter("@Final_tuition_fee", c.Final_tuition_fee)
        para(4) = New SqlParameter("@Other_Scholarship", c.Other_Scholarship)
        para(5) = New SqlParameter("@Details_remarks", c.Details_remarks)
        para(6) = New SqlParameter("@Tuition_fee_wiever", c.Tuition_fee_wiever)

        para(7) = New SqlParameter("@ssoid", ssoid)
        para(8) = New SqlParameter("@fullname", fullname)
        para(9) = New SqlParameter("@renewal_id", retdiff)
        para(10) = New SqlParameter("@SSOdesID", SSOdesID)
        para(11) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)

        Return iRetVal
    End Function

    '=============================================================================================================== 



    Public Function Generate_Excel() As DataSet
        Sql = "Y_Generate_Excel_Sheet"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function
    Public Function Update_SentTOBank(ByVal StudentId As String) As Integer
        Dim para(0) As SqlParameter
        Sql = "Y_Update_Sent_Bank_flag"
        para(0) = New SqlParameter("@StudentId", StudentId)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Update_SentTOBank_F(ByVal StudentId As String) As Integer
        Dim para(0) As SqlParameter
        Sql = "Y_Update_flag"
        para(0) = New SqlParameter("@StudentId", StudentId)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function Update_SentTOBank_N(ByVal StudentId As String) As Integer
        Dim para(0) As SqlParameter
        Sql = "Y_Update_flag_N"
        para(0) = New SqlParameter("@StudentId", StudentId)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function Bind_Recansile_date() As DataSet
        Sql = "Y_bind_date_Recnsile_Tag"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function
    Public Function Bind_Recansile_data(ByVal dates As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_bind_data_Recnsile_Tag"
        para(0) = New SqlParameter("@Send_to_Bank", dates)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function get_cancel_list(ByVal stuid As String, ByVal renid As Integer) As DataSet
        Dim para(1) As SqlParameter
        Sql = "A_get_cancel_list"
        para(0) = New SqlParameter("@studentid", stuid)
        para(1) = New SqlParameter("@renid", renid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function Update_Admission_history(ByVal c As Admission, ByVal IPaddress As String, ByVal Userid As String, ByVal Username As String, ByVal SSOdesID As Integer, ByVal SSOofficeID As Integer) As Integer
        Dim para(26) As SqlParameter
        Sql = "Y_Update_Hisrory_admission_details"
        para(0) = New SqlParameter("@StudentId", c.StudentId)
        para(1) = New SqlParameter("@University_Code", c.University_name)
        para(2) = New SqlParameter("@Oth_University", c.Oth_university)
        para(3) = New SqlParameter("@Programe_Code", c.programe_name)
        para(4) = New SqlParameter("@Oth_Programe", c.Oth_Programe)
        para(5) = New SqlParameter("@Institute_Code", c.Institute_Name)
        para(6) = New SqlParameter("@Oth_Institute", c.Oth_Institute)
        para(7) = New SqlParameter("@Type_Instute", c.Institute_type)
        para(8) = New SqlParameter("@Instute_Add", c.Instute_Add)
        para(9) = New SqlParameter("@Inst_State", c.State)
        para(10) = New SqlParameter("@Inst_District", c.District)
        para(11) = New SqlParameter("@Inst_Taluka", c.Taluka)
        para(12) = New SqlParameter("@Inst_Pincode", c.Pincode)
        para(13) = New SqlParameter("@Course_Code", c.Name_of_course)
        para(14) = New SqlParameter("@Oth_Course", c.Oth_Course)
        para(15) = New SqlParameter("@Duration_Course", c.Duration_Course)
        para(16) = New SqlParameter("@Yr_Tut_Fees", c.Yr_tut_fees)
        para(17) = New SqlParameter("@Yr_Oth_Fees", c.Other_fees)
        para(18) = New SqlParameter("@Yr_Tot_Fees", c.Tot_Fees)
        para(19) = New SqlParameter("@oth_state", c.oth_state)
        para(20) = New SqlParameter("@oth_district", c.oth_district)
        para(21) = New SqlParameter("@oth_taluka", c.oth_taluka)
        para(22) = New SqlParameter("@IPAddress", IPaddress)
        para(23) = New SqlParameter("@UserID", Userid)
        para(24) = New SqlParameter("@UserName", Username)
        para(25) = New SqlParameter("@SSOdesID", SSOdesID)
        para(26) = New SqlParameter("@SSOofficeID", SSOofficeID)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function Update_Fail_Recansile_tag(ByVal StudentId As String, ByVal dates As String) As Integer
        Dim para(1) As SqlParameter
        Sql = "Y_Update_Recnsile_flag"
        para(0) = New SqlParameter("@StudentId", StudentId)
        para(1) = New SqlParameter("@Send_to_Bank", dates)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    'fali tag convert to yes
    Public Function Update_Fail_Recansile_tag_Yes(ByVal StudentId As String, ByVal dates As String) As Integer
        Dim para(1) As SqlParameter
        Sql = "Y_Update_Recnsile_flag_Yes"
        para(0) = New SqlParameter("@StudentId", StudentId)
        para(1) = New SqlParameter("@Send_to_Bank", dates)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function Update_Scholarship_Recansile_tag_Pass(ByVal StudentId As String, ByVal dates As String) As Integer
        Dim para(1) As SqlParameter
        Sql = "Y_Update_Scholarship_Recnsile_yes"
        para(0) = New SqlParameter("@StudentId", StudentId)
        para(1) = New SqlParameter("@Send_to_Bank", dates)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Function truncate_table() As Integer

        Sql = "webservice_truncate_table"

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql)


        Return iRetVal
    End Function
    Public Function webservice_insert_seatno(ByVal appid As String, ByVal seatno As String) As Integer
        Dim para(1) As SqlParameter
        Sql = "webservice_insert_data"
        para(0) = New SqlParameter("@app_id", appid)
        para(1) = New SqlParameter("@seatno", seatno)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function

    Public Sub webservice_insert_seatno1(ByVal ds As DataTable)
        Try
            Dim conn As New SqlConnection()
            conn.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings("CMConn").ToString()
            Using bulkCopy As New SqlBulkCopy(conn.ConnectionString, SqlBulkCopyOptions.TableLock)
                bulkCopy.NotifyAfter = 10
                bulkCopy.BatchSize = 30
                bulkCopy.ColumnMappings.Add("app_id", "App_id")
                bulkCopy.ColumnMappings.Add("SeatNo", "Seatno")
                bulkCopy.DestinationTableName = "Cmpr_seatno"
                bulkCopy.WriteToServer(ds)
                ' VBShowMess("insert data...")
            End Using
            conn.Close()
        Catch ex As Exception
            VBShowMess("Error not insert data...")
        End Try


    End Sub
    Public Function get_ReportName() As DataSet
        Sql = "Y_Bind_Report_List_sp"
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS
    End Function
    Public Function get_FieldName(ByVal report_id As Int16) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_Bind_Field_List_sp"
        para(0) = New SqlParameter("@rpt_id", report_id)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function Field_visible_status(ByVal id As Int16, ByVal Visible As String, ByVal report_id As Int16) As Integer
        Dim para(2) As SqlParameter
        Sql = "Y_Update_Visible_status"
        para(0) = New SqlParameter("@id", id)
        para(1) = New SqlParameter("@visible", Visible)
        para(2) = New SqlParameter("@report_id", report_id)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return iRetVal
    End Function
    Public Function Bind_rpt_Dynamic_report(ByVal id As Int16) As DataSet
        Dim para(0) As SqlParameter
        Sql = "RPT_dynamic_report"
        para(0) = New SqlParameter("@Report_id", id)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function
    Public Function NewReport_configure(ByVal report_name As String) As Integer
        Dim para(0) As SqlParameter
        Sql = "Y_NewReport_sp"
        para(0) = New SqlParameter("@report_name", report_name)
        str = DB.ExecuteString(CommandType.StoredProcedure, Sql, para)
        Return str
    End Function
    Public Function NewReport_Header(ByVal id As Int16, ByVal report_hdr As String) As Integer
        Dim para(1) As SqlParameter
        Sql = "Y_Report_header_sp"
        para(0) = New SqlParameter("@Report_id", id)
        para(1) = New SqlParameter("@report_hdr", report_hdr)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return str
    End Function
    Public Function Get_report_header(ByVal report_id As Int16) As DataSet
        Dim para(0) As SqlParameter
        Sql = "RPT_Report_header"
        para(0) = New SqlParameter("@Report_id", report_id)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS
    End Function

    Public Function Check_Selection_Field(ByVal id As Int16) As Integer
        Dim para(0) As SqlParameter
        Sql = "Y_Rpt_Check_Selection_Field"
        para(0) = New SqlParameter("@Report_id", id)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)
        Return str
    End Function
    Public Function Field_Criteria() As DataSet
        '  Dim para(0) As SqlParameter
        Sql = "Rpt_Criteria_Field_sp"
        '  para(0) = New SqlParameter("@report_id", rptid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function
    Public Function Field_operator() As DataSet
        '  Dim para(0) As SqlParameter
        Sql = "Y_Bind_Logical_oprter_sp"
        '  para(0) = New SqlParameter("@report_id", rptid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function
    Public Function Field_OrderBY() As DataSet
        '  Dim para(0) As SqlParameter
        Sql = "Y_Bind_OrderBY_oprter_sp"
        '  para(0) = New SqlParameter("@report_id", rptid)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql)
        Return RetDS

    End Function
    Public Function Field_Option(ByVal id As String) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Rpt_Fetch_Field_option"
        'para(0) = New SqlParameter("@report_id", rptid)
        para(0) = New SqlParameter("@id", id)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function insert_logi_condi_value(ByVal rpt_id As Int16, ByVal id As Int16, ByVal logi As String, ByVal cond As String) As Integer
        Dim para(3) As SqlParameter
        Sql = "Y_insert_logical_condi_sp"
        para(0) = New SqlParameter("@rpt_id", rpt_id)
        para(1) = New SqlParameter("@id", id)
        para(2) = New SqlParameter("@Logical_op", logi)
        para(3) = New SqlParameter("@Cond_Value", cond)
        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function insert_Order_condi_value(ByVal rpt_id As Int16, ByVal id As Int16, ByVal orderby As String) As Integer
        Dim para(2) As SqlParameter
        Sql = "Y_insert_Order_condi_sp"
        para(0) = New SqlParameter("@rpt_id", rpt_id)
        para(1) = New SqlParameter("@id", id)
        para(2) = New SqlParameter("@Order_by", orderby)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
    Public Function fetch_logical_condi(ByVal rpt_id As Int16) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_fetch_logical_condi_sp"
        para(0) = New SqlParameter("@rpt_id", rpt_id)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function fetch_Order_BY(ByVal rpt_id As Int16) As DataSet
        Dim para(0) As SqlParameter
        Sql = "Y_fetch_Orderby_sp"
        para(0) = New SqlParameter("@rpt_id", rpt_id)
        RetDS = DB.ExecuteDataSet(CommandType.StoredProcedure, Sql, para)
        Return RetDS

    End Function
    Public Function Delete_logi_condi_value(ByVal rpt_id As Int16, ByVal id As Int16) As Integer
        Dim para(1) As SqlParameter
        Sql = "Y_Delete_logical_condi_sp"
        para(0) = New SqlParameter("@rpt_id", rpt_id)
        para(1) = New SqlParameter("@id", id)

        iRetVal = DB.ExecuteNonQuery(CommandType.StoredProcedure, Sql, para)


        Return iRetVal
    End Function
End Class
