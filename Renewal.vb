Public Class Renewal
    Private _renewal_id As Integer
    Public Property renewal_id() As Integer
        Get
            Return _renewal_id
        End Get
        Set(ByVal value As Integer)
            _renewal_id = value
        End Set
    End Property

    Private _StudentId As String
    Public Property StudentId() As String
        Get
            Return _StudentId
        End Get
        Set(ByVal value As String)
            _StudentId = value
        End Set
    End Property
    Private _renewal_yr_no As Integer
    Public Property renewal_yr_no() As Integer
        Get
            Return _renewal_yr_no
        End Get
        Set(ByVal value As Integer)
            _renewal_yr_no = value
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



    Private _resultmarksheet As String
    Public Property resultmarksheet() As String
        Get
            Return _resultmarksheet
        End Get
        Set(ByVal value As String)
            _resultmarksheet = value
        End Set
    End Property


    Private _percentage As Single
    Public Property percentage() As Single
        Get
            Return _percentage
        End Get
        Set(ByVal value As Single)
            _percentage = value
        End Set
    End Property


    Private _Upercentage As Single
    Public Property Upercentage() As Single
        Get
            Return _Upercentage
        End Get
        Set(ByVal value As Single)
            _Upercentage = value
        End Set
    End Property

    Private _Applocked As String
    Public Property Applocked() As String
        Get
            Return _Applocked
        End Get
        Set(ByVal value As String)
            _Applocked = value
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

    Private _DocVerfyLocked As String
    Public Property DocVerfyLocked() As String
        Get
            Return _DocVerfyLocked
        End Get
        Set(ByVal value As String)
            _DocVerfyLocked = value
        End Set
    End Property

    Private _Yr_Tut_Fees As Integer
    Public Property Yr_Tut_Fees() As Integer
        Get
            Return _Yr_Tut_Fees
        End Get
        Set(ByVal value As Integer)
            _Yr_Tut_Fees = value
        End Set
    End Property
    Private _Yr_Oth_Fees As Integer
    Public Property Yr_Oth_Fees() As Integer
        Get
            Return _Yr_oth_Fees
        End Get
        Set(ByVal value As Integer)
            _Yr_Oth_Fees = value
        End Set
    End Property

    Private _Yr_Tot_Fees As Integer
    Public Property Yr_Tot_Fees() As Integer
        Get
            Return _Yr_Tot_Fees
        End Get
        Set(ByVal value As Integer)
            _Yr_Tot_Fees = value
        End Set
    End Property


    Private _UYr_Tut_Fees As Integer
    Public Property UYr_Tut_Fees() As Integer
        Get
            Return _UYr_Tut_Fees
        End Get
        Set(ByVal value As Integer)
            _UYr_Tut_Fees = value
        End Set
    End Property
    Private _UYr_Oth_Fees As Integer
    Public Property UYr_Oth_Fees() As Integer
        Get
            Return _UYr_Oth_Fees
        End Get
        Set(ByVal value As Integer)
            _UYr_Oth_Fees = value
        End Set
    End Property

    Private _UYr_Tot_Fees As Integer
    Public Property UYr_Tot_Fees() As Integer
        Get
            Return _UYr_Tot_Fees
        End Get
        Set(ByVal value As Integer)
            _UYr_Tot_Fees = value
        End Set
    End Property


   

    Private _Exam_system As String
    Public Property Exam_system() As String
        Get
            Return _Exam_system
        End Get
        Set(ByVal value As String)
            _Exam_system = value
        End Set
    End Property

    Private _Result_system As String
    Public Property Result_system() As String
        Get
            Return _Result_system
        End Get
        Set(ByVal value As String)
            _Result_system = value
        End Set
    End Property

    Private _Atten_above75 As String
    Public Property Atten_above75() As String
        Get
            Return _Atten_above75
        End Get
        Set(ByVal value As String)
            _Atten_above75 = value
        End Set
    End Property

    Private _Desp_action As String
    Public Property Desp_action() As String
        Get
            Return _Desp_action
        End Get
        Set(ByVal value As String)
            _Desp_action = value
        End Set
    End Property

    Private _Spi_from As Integer
    Public Property Spi_from() As Integer
        Get
            Return _Spi_from
        End Get
        Set(ByVal value As Integer)
            _Spi_from = value
        End Set
    End Property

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


    Private _desciplne_detail As String
    Public Property desciplne_detail() As String
        Get
            Return _desciplne_detail
        End Get
        Set(ByVal value As String)
            _desciplne_detail = value
        End Set
    End Property


    Private _sem1_obtain As Integer
    Public Property sem1_obtain() As Integer
        Get
            Return _sem1_obtain
        End Get
        Set(ByVal value As Integer)
            _sem1_obtain = value
        End Set
    End Property

    Private _sem1_total As Integer
    Public Property sem1_total() As Integer
        Get
            Return _sem1_total
        End Get
        Set(ByVal value As Integer)
            _sem1_total = value
        End Set
    End Property

    Private _sem2_obtain As Integer
    Public Property sem2_obtain() As Integer
        Get
            Return _sem2_obtain
        End Get
        Set(ByVal value As Integer)
            _sem2_obtain = value
        End Set
    End Property

    Private _sem2_total As Integer
    Public Property sem2_total() As Integer
        Get
            Return _sem2_total
        End Get
        Set(ByVal value As Integer)
            _sem2_total = value
        End Set
    End Property

    Private _sem1_gr As Single
    Public Property sem1_gr() As Single
        Get
            Return _sem1_gr
        End Get
        Set(ByVal value As Single)
            _sem1_gr = value
        End Set
    End Property


    Private _sem2_gr As Single
    Public Property sem2_gr() As Single
        Get
            Return _sem2_gr
        End Get
        Set(ByVal value As Single)
            _sem2_gr = value
        End Set
    End Property

    Private _sem1_eq As Single
    Public Property sem1_eq() As Single
        Get
            Return _sem1_eq
        End Get
        Set(ByVal value As Single)
            _sem1_eq = value
        End Set
    End Property


    Private _sem2_eq As Single
    Public Property sem2_eq() As Single
        Get
            Return _sem2_eq
        End Get
        Set(ByVal value As Single)
            _sem2_eq = value
        End Set
    End Property


    Private _Udesciplne_detail As String
    Public Property Udesciplne_detail() As String
        Get
            Return _Udesciplne_detail
        End Get
        Set(ByVal value As String)
            _Udesciplne_detail = value
        End Set
    End Property


    Private _Usem1_obtain As Integer
    Public Property Usem1_obtain() As Integer
        Get
            Return _Usem1_obtain
        End Get
        Set(ByVal value As Integer)
            _Usem1_obtain = value
        End Set
    End Property

    Private _Usem1_total As Integer
    Public Property Usem1_total() As Integer
        Get
            Return _Usem1_total
        End Get
        Set(ByVal value As Integer)
            _Usem1_total = value
        End Set
    End Property

    Private _Usem2_obtain As Integer
    Public Property Usem2_obtain() As Integer
        Get
            Return _Usem2_obtain
        End Get
        Set(ByVal value As Integer)
            _Usem2_obtain = value
        End Set
    End Property

    Private _Usem2_total As Integer
    Public Property Usem2_total() As Integer
        Get
            Return _Usem2_total
        End Get
        Set(ByVal value As Integer)
            _Usem2_total = value
        End Set
    End Property

    Private _Usem1_gr As Single
    Public Property Usem1_gr() As Single
        Get
            Return _Usem1_gr
        End Get
        Set(ByVal value As Single)
            _Usem1_gr = value
        End Set
    End Property


    Private _Usem2_gr As Single
    Public Property Usem2_gr() As Single
        Get
            Return _Usem2_gr
        End Get
        Set(ByVal value As Single)
            _Usem2_gr = value
        End Set
    End Property

    Private _Usem1_eq As Single
    Public Property Usem1_eq() As Single
        Get
            Return _Usem1_eq
        End Get
        Set(ByVal value As Single)
            _Usem1_eq = value
        End Set
    End Property


    Private _Usem2_eq As Single
    Public Property Usem2_eq() As Single
        Get
            Return _Usem2_eq
        End Get
        Set(ByVal value As Single)
            _Usem2_eq = value
        End Set
    End Property

    Private _UExam_system As String
    Public Property UExam_system() As String
        Get
            Return _UExam_system
        End Get
        Set(ByVal value As String)
            _UExam_system = value
        End Set
    End Property

    Private _UResult_system As String
    Public Property UResult_system() As String
        Get
            Return _UResult_system
        End Get
        Set(ByVal value As String)
            _UResult_system = value
        End Set
    End Property

    Private _UAtten_above75 As String
    Public Property UAtten_above75() As String
        Get
            Return _UAtten_above75
        End Get
        Set(ByVal value As String)
            _UAtten_above75 = value
        End Set
    End Property

    Private _UDesp_action As String
    Public Property UDesp_action() As String
        Get
            Return _UDesp_action
        End Get
        Set(ByVal value As String)
            _UDesp_action = value
        End Set
    End Property

    Private _USpi_from As Integer
    Public Property USpi_from() As Integer
        Get
            Return _USpi_from
        End Get
        Set(ByVal value As Integer)
            _USpi_from = value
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

    Private _Bank_AC As String
    Public Property Bank_AC() As String
        Get
            Return _Bank_AC
        End Get
        Set(ByVal value As String)
            _Bank_AC = value
        End Set
    End Property

    Private _Bank_state As String
    Public Property Bank_state() As String
        Get
            Return _Bank_state
        End Get
        Set(ByVal value As String)
            _Bank_state = value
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

    Private _hostel_status As String
    Public Property hostel_status() As String
        Get
            Return _hostel_status
        End Get
        Set(ByVal value As String)
            _hostel_status = value
        End Set
    End Property

    Private _hostel_type As String
    Public Property hostel_type() As String
        Get
            Return _hostel_type
        End Get
        Set(ByVal value As String)
            _hostel_type = value
        End Set
    End Property


    Private _hostel_room_no As String
    Public Property hostel_room_no() As String
        Get
            Return _hostel_room_no
        End Get
        Set(ByVal value As String)
            _hostel_room_no = value
        End Set
    End Property

    Private _hostel_block_no As String
    Public Property hostel_block_no() As String
        Get
            Return _hostel_block_no
        End Get
        Set(ByVal value As String)
            _hostel_block_no = value
        End Set
    End Property

    Private _hostel_add As String
    Public Property hostel_add() As String
        Get
            Return _hostel_add
        End Get
        Set(ByVal value As String)
            _hostel_add = value
        End Set
    End Property


    Private _hdistrict As Integer
    Public Property hdistrict() As Integer
        Get
            Return _hdistrict
        End Get
        Set(ByVal value As Integer)
            _hdistrict = value
        End Set
    End Property

    Private _htaluka As Integer
    Public Property htaluka() As Integer
        Get
            Return _htaluka
        End Get
        Set(ByVal value As Integer)
            _htaluka = value
        End Set
    End Property

    Private _hvillage As Integer
    Public Property hvillage() As Integer
        Get
            Return _hvillage
        End Get
        Set(ByVal value As Integer)
            _hvillage = value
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

    Private _Details_remarks As String
    Public Property Details_remarks() As String
        Get
            Return _Details_remarks
        End Get
        Set(ByVal value As String)
            _Details_remarks = value
        End Set
    End Property

    Private _Req_Document As String
    Public Property Req_Document() As String
        Get
            Return _Req_Document
        End Get
        Set(ByVal value As String)
            _Req_Document = value
        End Set
    End Property

    Private _Remain_Document As String
    Public Property Remain_Document() As String
        Get
            Return _Remain_Document
        End Get
        Set(ByVal value As String)
            _Remain_Document = value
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
    Private _STATE_CD As Int32
    Public Property STATE_CD() As Int32
        Get
            Return _STATE_CD
        End Get
        Set(ByVal value As Int32)
            _STATE_CD = value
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



End Class
