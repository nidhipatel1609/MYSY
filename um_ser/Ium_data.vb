Imports System.Data
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.ServiceModel
Imports System.Runtime.Serialization
Imports System.ServiceModel.Web
Imports System.ServiceModel.Activation
Imports System.Net.Http

' NOTE: You can use the "Rename" command on the context menu to change the interface name "Ium_data" in both code and config file together.
<ServiceContract()>
Public Interface Ium_data

    '
    <OperationContract()>
    <WebInvoke(Method:="POST", RequestFormat:=WebMessageFormat.Json, ResponseFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.Wrapped, UriTemplate:="Getstudata")>
    Function Getstudata(ByVal app As Integer, ByVal renewal_no As Integer, ByVal Standard As String, ByVal Board As Integer, ByVal Stream As Integer, ByVal PassingYear As Integer, ByVal seatno As String, ByVal password As String, ByVal timetsamp As String, ByVal apiid As String) As um_da
End Interface


<DataContract()>
Public Class um_da
    Public Sub New()
        '  Me.CustomersTable = New DataTable("CustomersData")
        ' Me.CustomersTable = New DataTable("CustomersData")
        '?app={app}&renewal_no={renewal_no}&Standard={Standard}&Board={Board}&Stream={Stream}&PassingYear={PassingYear}&seatno={seatno}&password={password}&timetsamp={timetsamp}&apiid={apiid}
        '   Me.STR = New String("STR")
    End Sub

    <DataMember()>
    Public Property Applicaion_type() As String
        Get
            Return Applicaion_typ
        End Get
        Set(value As String)
            Applicaion_typ = value
        End Set
    End Property
    Public Applicaion_typ As String


    <DataMember()>
    Public Property Student_Name() As String
        Get
            Return Student_Nam
        End Get
        Set(value As String)
            Student_Nam = value
        End Set
    End Property
    Public Student_Nam As String

    <DataMember()>
    Public Property Seat_Enrollment() As String
        Get
            Return Seat_Enrollmen
        End Get
        Set(value As String)
            Seat_Enrollmen = value
        End Set
    End Property
    Public Seat_Enrollmen As String

    <DataMember()>
    Public Property Scholarship_year() As String
        Get
            Return Scholarship_yea
        End Get
        Set(value As String)
            Scholarship_yea = value
        End Set
    End Property
    Public Scholarship_yea As String


    <DataMember()>
    Public Property Department() As String
        Get
            Return Departmen
        End Get
        Set(value As String)
            Departmen = value
        End Set
    End Property
    Public Departmen As String

    <DataMember()>
    Public Property Help_Center() As String
        Get
            Return Help_Cente
        End Get
        Set(value As String)
            Help_Cente = value
        End Set
    End Property
    Public Help_Cente As String


    <DataMember()>
    Public Property Co_ordinator() As String
        Get
            Return Co_ordinato
        End Get
        Set(value As String)
            Co_ordinato = value
        End Set
    End Property
    Public Co_ordinato As String


    <DataMember()>
    Public Property Application_locked_by_student() As String
        Get
            Return Application_locked_by_studen
        End Get
        Set(value As String)
            Application_locked_by_studen = value
        End Set
    End Property
    Public Application_locked_by_studen As String



    <DataMember()>
    Public Property verified_submitted_at_help_center() As String
        Get
            Return verified_submitted_at_help_cente
        End Get
        Set(value As String)
            verified_submitted_at_help_cente = value
        End Set
    End Property
    Public verified_submitted_at_help_cente As String


    <DataMember()>
    Public Property Application_sanctioned_by_commissionerate() As String
        Get
            Return Application_sanctioned_by_commissionerat
        End Get
        Set(value As String)
            Application_sanctioned_by_commissionerat = value
        End Set
    End Property
    Public Application_sanctioned_by_commissionerat As String


    <DataMember()>
    Public Property Reason() As String
        Get
            Return Reaso
        End Get
        Set(value As String)
            Reaso = value
        End Set
    End Property
    Public Reaso As String

    <DataMember()>
    Public Property Remarks() As String
        Get
            Return Remark
        End Get
        Set(value As String)
            Remark = value
        End Set
    End Property
    Public Remark As String

    <DataMember()>
    Public Property Pending_document_upload_status() As String
        Get
            Return Pending_document_upload_statu
        End Get
        Set(value As String)
            Pending_document_upload_statu = value
        End Set
    End Property
    Public Pending_document_upload_statu As String

    <DataMember()>
    Public Property Book_Sahay_info() As String
        Get
            Return Book_Sahay_inf
        End Get
        Set(value As String)
            Book_Sahay_inf = value
        End Set
    End Property
    Public Book_Sahay_inf As String

    <DataMember()>
    Public Property Hostel_Sahay_info() As String
        Get
            Return Hostel_Sahay_inf
        End Get
        Set(value As String)
            Hostel_Sahay_inf = value
        End Set
    End Property
    Public Hostel_Sahay_inf As String

    <DataMember()>
    Public Property Tuition_Sahay_info() As String
        Get
            Return Tuition_Sahay_inf
        End Get
        Set(value As String)
            Tuition_Sahay_inf = value
        End Set
    End Property
    Public Tuition_Sahay_inf As String

    <DataMember()>
    Public Property Phase_info() As String
        Get
            Return Phase_inf
        End Get
        Set(value As String)
            Phase_inf = value
        End Set
    End Property
    Public Phase_inf As String



    <DataMember()>
    Public Property Sahay_disbursed_to_student() As String
        Get
            Return Sahay_disbursed_to_studen
        End Get
        Set(value As String)
            Sahay_disbursed_to_studen = value
        End Set
    End Property
    Public Sahay_disbursed_to_studen As String




    '<DataMember()>
    'Public Property authentic() As String
    '    Get
    '        Return authenti
    '    End Get
    '    Set(value As String)
    '        authenti = value
    '    End Set
    'End Property
    'Public authenti As String


    Private _code As String
    <DataMember()>
    Public Property code() As String
        Get
            Return _code
        End Get
        Set(ByVal Value As String)

            _code = Value

        End Set
    End Property

    Private _msg As String
    <DataMember()>
    Public Property msg() As String
        Get
            Return _msg
        End Get
        Set(ByVal Value As String)

            _msg = Value

        End Set
    End Property
  


End Class