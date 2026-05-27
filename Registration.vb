Imports Microsoft.VisualBasic
Public Class Registration
    Private _StudentId As String
    Public Property StudentId() As String
        Get
            Return _StudentId
        End Get
        Set(ByVal value As String)
            _StudentId = value
        End Set
    End Property
    Private _HSCBoardId As Int16
    Public Property HSCBoardId() As Int16
        Get
            Return _HSCBoardId
        End Get
        Set(ByVal value As Int16)
            _HSCBoardId = value
        End Set
    End Property
    Private _HSCStreamId As Int16
    Public Property HSCStreamId() As Int16
        Get
            Return _HSCStreamId
        End Get
        Set(ByVal value As Int16)
            _HSCStreamId = value
        End Set
    End Property

    Private _itr_flag As String
    Public Property itr_flag() As String
        Get
            Return _itr_flag
        End Get
        Set(ByVal value As String)
            _itr_flag = value
        End Set
    End Property


    Private _HSCYear As String
    Public Property HSCYear() As String
        Get
            Return _HSCYear
        End Get
        Set(ByVal value As String)
            _HSCYear = value
        End Set
    End Property
    Private _HSCSeatNo As String
    Public Property HSCSeatNo() As String
        Get
            Return _HSCSeatNo
        End Get
        Set(ByVal value As String)
            _HSCSeatNo = value
        End Set
    End Property


    Private _Parent_stat As String
    Public Property Parent_stat() As String
        Get
            Return _Parent_stat
        End Get
        Set(ByVal value As String)
            _Parent_stat = value
        End Set
    End Property


    Private _HSCMonth As Int16
    Public Property HSCMonth() As Int16
        Get
            Return _HSCMonth
        End Get
        Set(ByVal value As Int16)
            _HSCMonth = value
        End Set
    End Property

    Private _STATE_CD As Int32
    Public Property STATE_CD() As Int32
        Get
            Return _STATE_CD
        End Get
        Set(ByVal value As Int32)
            _STATE_CD = value
        End Set
    End Property


    Private _Gujcet_JEE As String
    Public Property Gujcet_JEE() As String
        Get
            Return _Gujcet_JEE
        End Get
        Set(ByVal value As String)
            _Gujcet_JEE = value
        End Set
    End Property
    Private _school_address As String
    Public Property school_address() As String
        Get
            Return _school_address
        End Get
        Set(ByVal value As String)
            _school_address = value
        End Set
    End Property

    Private _Bank_AC As String
    Public Property Bank_AC() As String
        Get
            Return _Bank_AC
        End Get
        Set(ByVal value As String)
            _Bank_AC = value
        End Set
    End Property

    Private _Bank_ID As String
    Public Property Bank_ID() As String
        Get
            Return _Bank_ID
        End Get
        Set(ByVal value As String)
            _Bank_ID = value
        End Set
    End Property


    Private _Student As String
    Public Property Student() As String
        Get
            Return _Student
        End Get
        Set(ByVal value As String)
            _Student = value
        End Set
    End Property
    Private _Father_ServiceIn As String
    Public Property Father_ServiceIn() As String
        Get
            Return _Father_ServiceIn
        End Get
        Set(ByVal value As String)
            _Father_ServiceIn = value
        End Set
    End Property


    Private _Father_mob As String
    Public Property Father_mob() As String
        Get
            Return _Father_mob
        End Get
        Set(ByVal value As String)
            _Father_mob = value
        End Set
    End Property


    Private _mother_mob As String
    Public Property mother_mob() As String
        Get
            Return _mother_mob
        End Get
        Set(ByVal value As String)
            _mother_mob = value
        End Set
    End Property



    Private _Father_proffession_othr As String
    Public Property Father_proffession_othr() As String
        Get
            Return _Father_proffession_othr
        End Get
        Set(ByVal value As String)
            _Father_proffession_othr = value
        End Set
    End Property
    Private _Mother_proffession_othr As String
    Public Property Mother_proffession_othr() As String
        Get
            Return _Mother_proffession_othr
        End Get
        Set(ByVal value As String)
            _Mother_proffession_othr = value
        End Set
    End Property

    Private _DOB As DateTime
    Public Property DOB() As DateTime
        Get
            Return _DOB
        End Get
        Set(ByVal value As DateTime)
            _DOB = value
        End Set
    End Property

    Private _Gender As String
    Public Property Gender() As String
        Get
            Return _Gender
        End Get
        Set(ByVal value As String)
            _Gender = value
        End Set
    End Property


    Private _Category As String
    Public Property Category() As String
        Get
            Return _Category
        End Get
        Set(ByVal value As String)
            _Category = value
        End Set
    End Property

    Private _MobileNo As Decimal
    Public Property MobileNo() As Decimal
        Get
            Return _MobileNo
        End Get
        Set(ByVal value As Decimal)
            _MobileNo = value
        End Set
    End Property

    Private _STDCode As Decimal
    Public Property STDCode() As Decimal
        Get
            Return _STDCode
        End Get
        Set(ByVal value As Decimal)
            _STDCode = value
        End Set
    End Property

    Private _PhoneNo As Decimal
    Public Property PhoneNo() As Decimal
        Get
            Return _PhoneNo
        End Get
        Set(ByVal value As Decimal)
            _PhoneNo = value
        End Set
    End Property


    Private _EmailID As String
    Public Property EmailID() As String
        Get
            Return _EmailID
        End Get
        Set(ByVal value As String)
            _EmailID = value
        End Set
    End Property


    Private _CAdd1 As String
    Public Property CAdd1() As String
        Get
            Return _CAdd1
        End Get
        Set(ByVal value As String)
            _CAdd1 = value
        End Set
    End Property


    Private _CCity As String
    Public Property CCity() As String
        Get
            Return _CCity
        End Get
        Set(ByVal value As String)
            _CCity = value
        End Set
    End Property

    Private _CDistID As Int16
    Public Property CDistID() As Int16
        Get
            Return _CDistID
        End Get
        Set(ByVal value As Int16)
            _CDistID = value
        End Set
    End Property

    Private _CTalukaID As String
    Public Property CTalukaID() As String
        Get
            Return _CTalukaID
        End Get
        Set(ByVal value As String)
            _CTalukaID = value
        End Set
    End Property

    Private _CPinCode As Decimal
    Public Property CPinCode() As Decimal
        Get
            Return _CPinCode
        End Get
        Set(ByVal value As Decimal)
            _CPinCode = value
        End Set
    End Property

    Private _Father As String
    Public Property Father() As String
        Get
            Return _Father
        End Get
        Set(ByVal value As String)
            _Father = value
        End Set
    End Property

    Private _LossAs As String
    Public Property LossAs() As String
        Get
            Return _LossAs
        End Get
        Set(ByVal value As String)
            _LossAs = value
        End Set
    End Property
    Private _Martyr_PH As String
    Public Property Martyr_PH() As String
        Get
            Return _Martyr_PH
        End Get
        Set(ByVal value As String)
            _Martyr_PH = value
        End Set
    End Property
    Private _ServiceIn As Int16
    Public Property ServiceIn() As Int16
        Get
            Return _ServiceIn
        End Get
        Set(ByVal value As Int16)
            _ServiceIn = value
        End Set
    End Property

    Private _father_Profession As Int16
    Public Property father_Profession() As Int16
        Get
            Return _father_Profession
        End Get
        Set(ByVal value As Int16)
            _father_Profession = value
        End Set
    End Property

    Private _Father_Education As Int16
    Public Property Father_Education() As Int16
        Get
            Return _Father_Education
        End Get
        Set(ByVal value As Int16)
            _Father_Education = value
        End Set
    End Property

    Private _ISCitizen As String
    Public Property ISCitizen() As String
        Get
            Return _ISCitizen
        End Get
        Set(ByVal value As String)
            _ISCitizen = value
        End Set
    End Property


    Private _NameOfMother As String
    Public Property NameOfMother() As String
        Get
            Return _NameOfMother
        End Get
        Set(ByVal value As String)
            _NameOfMother = value
        End Set
    End Property

   

    Private _Mother_Profession As String
    Public Property Mother_Profession() As String
        Get
            Return _Mother_Profession
        End Get
        Set(ByVal value As String)
            _Mother_Profession = value
        End Set
    End Property

    Private _Motherr_Education As String
    Public Property Motherr_Education() As String
        Get
            Return _Motherr_Education
        End Get
        Set(ByVal value As String)
            _Motherr_Education = value
        End Set
    End Property
    Private _Other_Income As String
    Public Property Other_Income() As String
        Get
            Return _Other_Income
        End Get
        Set(ByVal value As String)
            _Other_Income = value
        End Set
    End Property

    Private _Mother_Income As String
    Public Property Mother_Income() As String
        Get
            Return _Mother_Income
        End Get
        Set(ByVal value As String)
            _Mother_Income = value
        End Set
    End Property

    Private _Father_Income As String
    Public Property Father_Income() As String
        Get
            Return _Father_Income
        End Get
        Set(ByVal value As String)
            _Father_Income = value
        End Set
    End Property

    Private _Total_Income As Decimal
    Public Property Total_Income() As Decimal
        Get
            Return _Total_Income
        End Get
        Set(ByVal value As Decimal)
            _Total_Income = value
        End Set
    End Property

    Private _SDistID As Int16
    Public Property SDistID() As Int16
        Get
            Return _SDistID
        End Get
        Set(ByVal value As Int16)
            _SDistID = value
        End Set
    End Property

    Private _STalukaID As Int16
    Public Property STalukaID() As Int16
        Get
            Return _STalukaID
        End Get
        Set(ByVal value As Int16)
            _STalukaID = value
        End Set
    End Property

    Private _SVIllage As Int16
    Public Property SVIllage() As Int16
        Get
            Return _SVIllage
        End Get
        Set(ByVal value As Int16)
            _SVIllage = value
        End Set
    End Property

    Private _School_Name As String
    Public Property School_Name() As String
        Get
            Return _School_Name
        End Get
        Set(ByVal value As String)
            _School_Name = value
        End Set
    End Property

    Private _School_LL_PhoneNo As Decimal
    Public Property School_LL_PhoneNo() As Decimal
        Get
            Return _School_LL_PhoneNo
        End Get
        Set(ByVal value As Decimal)
            _School_LL_PhoneNo = value
        End Set
    End Property


    

    Private _Percentage As Decimal
    Public Property Percentage() As Decimal
        Get
            Return _Percentage
        End Get
        Set(ByVal value As Decimal)
            _Percentage = value
        End Set
    End Property

    Private _Percentile As Decimal
    Public Property Percentile() As Decimal
        Get
            Return _Percentile
        End Get
        Set(ByVal value As Decimal)
            _Percentile = value
        End Set
    End Property


    Private _Pr_Sci As Decimal
    Public Property Pr_Sci() As Decimal
        Get
            Return _Pr_Sci
        End Get
        Set(ByVal value As Decimal)
            _Pr_Sci = value
        End Set
    End Property



    Private _Diploma_type As String
    Public Property Diploma_type() As String
        Get
            Return _Diploma_type
        End Get
        Set(ByVal value As String)
            _Diploma_type = value
        End Set
    End Property




    Private _SSCBoardId As Int16
    Public Property SSCBoardId() As Int16
        Get
            Return _SSCBoardId
        End Get
        Set(ByVal value As Int16)
            _SSCBoardId = value
        End Set
    End Property
    Private _SSC_School_Name As String
    Public Property SSC_School_Name() As String
        Get
            Return _SSC_School_Name
        End Get
        Set(ByVal value As String)
            _SSC_School_Name = value
        End Set
    End Property
    Private _SSC_Percentage As Decimal
    Public Property SSC_Percentage() As Decimal
        Get
            Return _SSC_Percentage
        End Get
        Set(ByVal value As Decimal)
            _SSC_Percentage = value
        End Set
    End Property
    Private _Gaurdian_name As String
    Public Property Gaurdian_name() As String
        Get
            Return _Gaurdian_name
        End Get
        Set(ByVal value As String)
            _Gaurdian_name = value
        End Set
    End Property
    Private _Relation_applicnt As Int16
    Public Property Relation_applicnt() As Int16
        Get
            Return _Relation_applicnt
        End Get
        Set(ByVal value As Int16)
            _Relation_applicnt = value
        End Set
    End Property
    Private _Occupation As Int16
    Public Property Occupation() As Int16
        Get
            Return _Occupation
        End Get
        Set(ByVal value As Int16)
            _Occupation = value
        End Set
    End Property
    Private _Curnt_Address As String
    Public Property Curnt_Address() As String
        Get
            Return _Curnt_Address
        End Get
        Set(ByVal value As String)
            _Curnt_Address = value
        End Set
    End Property
    Private _Permnt_Address As String
    Public Property Permnt_Address() As String
        Get
            Return _Permnt_Address
        End Get
        Set(ByVal value As String)
            _Permnt_Address = value
        End Set
    End Property
    Private _House As String
    Public Property House() As String
        Get
            Return _House
        End Get
        Set(ByVal value As String)
            _House = value
        End Set
    End Property
    Private _Lengh_stay As Int16
    Public Property Lengh_stay() As Int16
        Get
            Return _Lengh_stay
        End Get
        Set(ByVal value As Int16)
            _Lengh_stay = value
        End Set
    End Property
    Private _Nature_Assest As String
    Public Property Nature_Assest() As String
        Get
            Return _Nature_Assest
        End Get
        Set(ByVal value As String)
            _Nature_Assest = value
        End Set
    End Property
    Private _DistID As Int16
    Public Property DistID() As Int16
        Get
            Return _DistID
        End Get
        Set(ByVal value As Int16)
            _DistID = value
        End Set
    End Property
    Private _Branch_code As Int16
    Public Property Branch_code() As Int16
        Get
            Return _Branch_code
        End Get
        Set(ByVal value As Int16)
            _Branch_code = value
        End Set
    End Property
    Private _Uni_name As String
    Public Property Uni_name() As String
        Get
            Return _Uni_name
        End Get
        Set(ByVal value As String)
            _Uni_name = value
        End Set
    End Property
    Private _Alloted_institute As String
    Public Property Alloted_institute() As String
        Get
            Return _Alloted_institute
        End Get
        Set(ByVal value As String)
            _Alloted_institute = value
        End Set
    End Property
    Private _Add_institute As String
    Public Property Add_institute() As String
        Get
            Return _Add_institute
        End Get
        Set(ByVal value As String)
            _Add_institute = value
        End Set
    End Property
    Private _Course_Name As Int16
    Public Property Course_Name() As Int16
        Get
            Return _Course_Name
        End Get
        Set(ByVal value As Int16)
            _Course_Name = value
        End Set
    End Property
    Private _Course_duration As Int16
    Public Property Course_duration() As Int16
        Get
            Return _Course_duration
        End Get
        Set(ByVal value As Int16)
            _Course_duration = value
        End Set
    End Property
    Private _Tution_fee As Int16
    Public Property Tution_fee() As Int16
        Get
            Return _Tution_fee
        End Get
        Set(ByVal value As Int16)
            _Tution_fee = value
        End Set
    End Property
    Private _Other_fee As Int16
    Public Property Other_fee() As Int16
        Get
            Return _Other_fee
        End Get
        Set(ByVal value As Int16)
            _Other_fee = value
        End Set
    End Property
    Private _SSCYear As String
    Public Property SSCYear() As String
        Get
            Return _SSCYear
        End Get
        Set(ByVal value As String)
            _SSCYear = value
        End Set
    End Property
    Private _Sercive As Int16
    Public Property Sercive() As Int16
        Get
            Return _Sercive
        End Get
        Set(ByVal value As Int16)
            _Sercive = value
        End Set
    End Property
    Private _Yr_Tution_fee As Int16
    Public Property Yr_Tution_fee() As Int16
        Get
            Return _Yr_Tution_fee
        End Get
        Set(ByVal value As Int16)
            _Yr_Tution_fee = value
        End Set
    End Property
    Private _Yr_Other_fee As Int16
    Public Property Yr_Other_fee() As Int16
        Get
            Return _Yr_Other_fee
        End Get
        Set(ByVal value As Int16)
            _Yr_Other_fee = value
        End Set
    End Property
    Private _KYC_proof As Int16
    Public Property KYC_proof() As Int16
        Get
            Return _KYC_proof
        End Get
        Set(ByVal value As Int16)
            _KYC_proof = value
        End Set
    End Property
    Private _KYC_no As Int16
    Public Property KYC_no() As Int16
        Get
            Return _KYC_no
        End Get
        Set(ByVal value As Int16)
            _KYC_no = value
        End Set
    End Property
    Private _Margin_mony As Decimal
    Public Property Margin_mony() As Decimal
        Get
            Return _Margin_mony
        End Get
        Set(ByVal value As Decimal)
            _Margin_mony = value
        End Set
    End Property
    Private _loan As Decimal
    Public Property loan() As Decimal
        Get
            Return _loan
        End Get
        Set(ByVal value As Decimal)
            _loan = value
        End Set
    End Property

    Private _KYC_proof_other As String
    Public Property KYC_proof_other() As String
        Get
            Return _KYC_proof_other
        End Get
        Set(ByVal value As String)
            _KYC_proof_other = value
        End Set
    End Property
    Private _Req_Doc As String
    Public Property Req_Doc() As String
        Get
            Return _Req_Doc
        End Get
        Set(ByVal value As String)
            _Req_Doc = value
        End Set
    End Property
    Private _Remain_Doc As String
    Public Property RemainDoc As String
        Get
            Return _Remain_Doc
        End Get
        Set(ByVal value As String)
            _Remain_Doc = value
        End Set
    End Property
    Private _BankInfo_Lock As String
    Public Property BankInfo_Lock() As String
        Get
            Return _BankInfo_Lock
        End Get
        Set(ByVal value As String)
            _BankInfo_Lock = value
        End Set
    End Property

    Private _School_taluka As String
    Public Property School_taluka() As String
        Get
            Return _School_taluka
        End Get
        Set(ByVal value As String)
            _School_taluka = value
        End Set
    End Property

    Private _School_dist As String
    Public Property School_dist() As String
        Get
            Return _School_dist
        End Get
        Set(ByVal value As String)
            _School_dist = value
        End Set
    End Property
    Private _PH As String
    Public Property PH() As String
        Get
            Return _PH
        End Get
        Set(ByVal value As String)
            _PH = value
        End Set
    End Property
    Private _Disability As Int16
    Public Property Disability() As Int16
        Get
            Return _Disability
        End Get
        Set(ByVal value As Int16)
            _Disability = value
        End Set
    End Property

    Private _Percentage_disability As Decimal
    Public Property Percentage_disability() As Decimal
        Get
            Return _Percentage_disability
        End Get
        Set(ByVal value As Decimal)
            _Percentage_disability = value
        End Set
    End Property
    Private _std As Int16
    Public Property std() As Int16
        Get
            Return _std
        End Get
        Set(ByVal value As Int16)
            _std = value
        End Set
    End Property
    Private _bpl As String
    Public Property bpl() As String
        Get
            Return _bpl
        End Get
        Set(ByVal value As String)
            _bpl = value
        End Set
    End Property
    Private _bpl_cardNo As String
    Public Property bpl_cardNo() As String
        Get
            Return _bpl_cardNo
        End Get
        Set(ByVal value As String)
            _bpl_cardNo = value
        End Set
    End Property
    Private _Groups As String
    Public Property Groups() As String
        Get
            Return _Groups
        End Get
        Set(ByVal value As String)
            _Groups = value
        End Set
    End Property
    Private _Enroll_no As String
    Public Property Enroll_no() As String
        Get
            Return _Enroll_no
        End Get
        Set(ByVal value As String)
            _Enroll_no = value
        End Set
    End Property


    Private _Details_remarks As String
    Public Property Details_remarks() As String
        Get
            Return _Details_remarks
        End Get
        Set(ByVal value As String)
            _Details_remarks = value
        End Set
    End Property


    Private _Tuition_fee_wiever As String
    Public Property Tuition_fee_wiever() As String
        Get
            Return _Tuition_fee_wiever
        End Get
        Set(ByVal value As String)
            _Tuition_fee_wiever = value
        End Set
    End Property


    Private _Other_Scholarship As String
    Public Property Other_Scholarship() As String
        Get
            Return _Other_Scholarship
        End Get
        Set(ByVal value As String)
            _Other_Scholarship = value
        End Set
    End Property


    Private _Eligible_amt_scholarship As Decimal
    Public Property Eligible_amt_scholarship() As Decimal
        Get
            Return _Eligible_amt_scholarship
        End Get
        Set(ByVal value As Decimal)
            _Eligible_amt_scholarship = value
        End Set
    End Property

    Private _Final_tuition_fee As Decimal
    Public Property Final_tuition_fee() As Decimal
        Get
            Return _Final_tuition_fee
        End Get
        Set(ByVal value As Decimal)
            _Final_tuition_fee = value
        End Set
    End Property

    '----------- 20/JUL/2015 -----------------'

    'Private _aadhar_no As Decimal
    'Public Property aadhar_no() As Decimal
    '    Get
    '        Return _aadhar_no
    '    End Get
    '    Set(ByVal value As Decimal)
    '        _aadhar_no = value
    '    End Set
    'End Property

    Private _aadhar_no As String
    Public Property aadhar_no() As String
        Get
            Return _aadhar_no
        End Get
        Set(ByVal value As String)
            _aadhar_no = value
        End Set
    End Property

    Private _ration_card_no As String
    Public Property ration_card_no() As String
        Get
            Return _ration_card_no
        End Get
        Set(ByVal value As String)
            _ration_card_no = value
        End Set
    End Property

    Private _ration_memberid As String
    Public Property ration_memberid() As String
        Get
            Return _ration_memberid
        End Get
        Set(ByVal value As String)
            _ration_memberid = value
        End Set
    End Property

    Private _bpl_score As Decimal
    Public Property bpl_score() As Decimal
        Get
            Return _bpl_score
        End Get
        Set(ByVal value As Decimal)
            _bpl_score = value
        End Set
    End Property

    Private _EWardno As Decimal
    Public Property EWardno() As Decimal
        Get
            Return _EWardno
        End Get
        Set(ByVal value As Decimal)
            _EWardno = value
        End Set
    End Property


    '----------- 20/JUL/2015 ------------------'
    '=============== 05 oct 2015================
    Private _PAN_Mother As String
    Public Property PAN_Mother() As String
        Get
            Return _PAN_Mother
        End Get
        Set(ByVal value As String)
            _PAN_Mother = value
        End Set
    End Property

    Private _PAN_Father As String
    Public Property PAN_Father() As String
        Get
            Return _PAN_Father
        End Get
        Set(ByVal value As String)
            _PAN_Father = value
        End Set
    End Property


    Private _Aadhaar_Mother As String
    Public Property Aadhaar_Mother() As String
        Get
            Return _Aadhaar_Mother
        End Get
        Set(ByVal value As String)
            _Aadhaar_Mother = value
        End Set
    End Property

    Private _Aadhaar_Father As String
    Public Property Aadhaar_Father() As String
        Get
            Return _Aadhaar_Father
        End Get
        Set(ByVal value As String)
            _Aadhaar_Father = value
        End Set
    End Property


    '=============== 05 oct 2015================



    Private _sch_year As Int16
    Public Property sch_year() As Int16
        Get
            Return _sch_year
        End Get
        Set(ByVal value As Int16)
            _sch_year = value
        End Set
    End Property

    Private _AadhVerfyLock As String
    Public Property AadhVerfyLock() As String
        Get
            Return _AadhVerfyLock
        End Get
        Set(ByVal value As String)
            _AadhVerfyLock = value
        End Set
    End Property


    Private _reg_req As String
    Public Property reg_req() As String
        Get
            Return _reg_req
        End Get
        Set(ByVal value As String)
            _reg_req = value
        End Set
    End Property

    Private _comp_req As String
    Public Property comp_req() As String
        Get
            Return _comp_req
        End Get
        Set(ByVal value As String)
            _comp_req = value
        End Set
    End Property

    Private _Bank_name As String
    Public Property Bank_name() As String
        Get
            Return _Bank_name
        End Get
        Set(ByVal value As String)
            _Bank_name = value
        End Set
    End Property

    Private _Branch_name As String
    Public Property Branch_name() As String
        Get
            Return _Branch_name
        End Get
        Set(ByVal value As String)
            _Branch_name = value
        End Set
    End Property


    Private _Bank_ifsc_code As String
    Public Property Bank_ifsc_code() As String
        Get
            Return _Bank_ifsc_code
        End Get
        Set(ByVal value As String)
            _Bank_ifsc_code = value
        End Set
    End Property

    Private _Bank_district As String
    Public Property Bank_district() As String
        Get
            Return _Bank_district
        End Get
        Set(ByVal value As String)
            _Bank_district = value
        End Set
    End Property


    Private _MsgId As String
    Public Property MsgId() As String
        Get
            Return _MsgId
        End Get
        Set(ByVal value As String)
            _MsgId = value
        End Set
    End Property


    Private _NbOfTxs As String
    Public Property NbOfTxs() As String
        Get
            Return _NbOfTxs
        End Get
        Set(ByVal value As String)
            _NbOfTxs = value
        End Set
    End Property

    Private _CtrlSum As String
    Public Property CtrlSum() As String
        Get
            Return _CtrlSum
        End Get
        Set(ByVal value As String)
            _CtrlSum = value
        End Set
    End Property
    Private _UserID As String
    Public Property UserID() As String
        Get
            Return _UserID
        End Get
        Set(ByVal value As String)
            _UserID = value
        End Set
    End Property

    Private _OfficeID As String
    Public Property OfficeID() As String
        Get
            Return _OfficeID
        End Get
        Set(ByVal value As String)
            _OfficeID = value
        End Set
    End Property


    Private _DesigID As String
    Public Property DesigID() As String
        Get
            Return _DesigID
        End Get
        Set(ByVal value As String)
            _DesigID = value
        End Set
    End Property


    Private _SchmeCd As String
    Public Property SchmeCd() As String
        Get
            Return _SchmeCd
        End Get
        Set(ByVal value As String)
            _SchmeCd = value
        End Set
    End Property


    Private _IPAddress As String
    Public Property IPAddress() As String
        Get
            Return _IPAddress
        End Get
        Set(ByVal value As String)
            _IPAddress = value
        End Set
    End Property


    Private _MACAddress As String
    Public Property MACAddress() As String
        Get
            Return _MACAddress
        End Get
        Set(ByVal value As String)
            _MACAddress = value
        End Set
    End Property

    Private _BankAccountDetailsDataTable As DataTable
    Public Property BankAccountDetailsDataTable() As DataTable
        Get
            Return _BankAccountDetailsDataTable
        End Get
        Set(ByVal value As DataTable)
            _BankAccountDetailsDataTable = value
        End Set
    End Property



End Class
