Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
'Imports Nic.LibApp
Imports Newtonsoft.Json
Imports System.Web.Script.Services
Imports System.Net.Http
Imports System.Net

Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data

Imports System.Net.NetworkInformation
Imports System.IO

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
' <System.Web.Script.Services.ScriptService()> _
<System.Web.Services.WebService(Namespace:="http://mysy.gujarat.gov.in/")>
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<ToolboxItem(False)> _
Public Class Account_verification_service
    Inherits System.Web.Services.WebService


    <WebMethod()> _
     <ScriptMethod(ResponseFormat:=ResponseFormat.Json)> _
    Public Function GenrateAccountVerFile() As ResultData
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()


        Dim dt As DataTable = New DataTable("BenVerData")



        Dim JSONresult As String
        JSONresult = JsonConvert.SerializeObject("")
        Dim Result As ResultData = New ResultData()
        Dim DepartmentCode As String
        DepartmentCode = "234"
        Result.Result = 0
        Result.Message = "Initiated"
        Result.Table = JSONresult
        Dim clsDoc As clsEUPIData = New clsEUPIData()
        Dim dtDoc As DataTable = clsDoc.GetFileDoc(DepartmentCode, "Verification")
        If (dtDoc.Rows.Count > 0) Then



            If (Convert.ToInt32(dtDoc.Rows(0)("Result").ToString()) > 0) Then


                Dim cls As clsEUPIData = New clsEUPIData()
                Dim dt1 As DataTable = cls.GetBenAccVerificationData(DepartmentCode, 0)
                'Dim dt1 As DataTable = cls.GetBenAccVerificationData(DepartmentCode, dtDoc.Rows(0)("DocNumber").ToString())
                If (dt1.Rows.Count > 0) Then


                   

                    If (Convert.ToInt32(dt1.Rows(0)("Result").ToString()) > 0) Then


                        '    dtDoc = clsDoc.UpdateDocFileName(dt1.Rows(0)("Id").ToString(), dt1.Rows(0)("Message").ToString() + ".XML")
                        '    JSONresult = JsonConvert.SerializeObject(dt1)
                        '    Result.Result = Convert.ToInt32(dt1.Rows(0)("Result").ToString())
                        '    Result.Message = dt1.Rows(0)("Message").ToString()
                        '    Result.Table = JSONresult


                        Result.Result = Convert.ToInt32(dt1.Rows(0)("Result").ToString())
                        Result.Message = dt1.Rows(0)("Message").ToString()
                        Result.Table = JSONresult

                    End If
                End If
            End If
        End If
    End Function



    <WebMethod()> _
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json)> _
    Public Function IsBenAccountVerData() As ResultData
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()


        ' Dim dt As DataTable = New DataTable("BenVerData")

        Dim retVal As Long

        Dim JSONresult As String
        JSONresult = JsonConvert.SerializeObject("")
        Dim Result As ResultData = New ResultData()
        Dim DepartmentCode As String
        DepartmentCode = "234"
        Result.Result = 0
        Result.Message = "Initiated"
        Result.Table = JSONresult
        Dim clsDoc As clsEUPIData = New clsEUPIData()
        Try
            retVal = clsDoc.IsBenAccVerificationData()
            Dim dsEntry As DataSet
            dsEntry = New DataSet






            Dim cls As clsEUPIData = New clsEUPIData()
            Result.Result = cls.IsBenAccVerificationData()

            If Result.Result > 0 Then
                Result.Message = "Successfull"
                Result.Table = JSONresult
            Else
                Result.Message = "There Is No Data To Proccess"
                Result.Table = JSONresult
            End If


            'If dsEntry.Tables("eupi_IsAccVerData").Rows.Count > 0 Then

            '    Result.Result = dsEntry.Tables("eupi_IsAccVerData").Rows(0).Item("CountResult")
            '    Result.Message = "Successfull"





            'Else

            '    Result.Result = 0
            '    Result.Message = "There Is No Data To Proccess"

            'End If



            'If retVal <> 0 Then
            '    If dsEntry.Tables("eupi_IsAccVerData").Rows.Count > 0 Then





            '        Result.Result = dsEntry.Tables("eupi_IsAccVerData").Rows(0).Item("CountResult")
            '        Result.Message = "Successfull"





            '    Else

            '        Result.Result = 0
            '        Result.Message = "There Is No Data To Proccess"

            '    End If
            'End If

        Catch ex As Exception
            Result.Result = 0
            Result.Message = "Error : " + ex.Message.ToString()
            Result.Table = JSONresult

        End Try
        Return Result




    End Function



    <WebMethod()> _
     <ScriptMethod(ResponseFormat:=ResponseFormat.Json)> _
    Public Function GetAccountVerificationReqXml() As ResultData
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()


        Dim dt As DataTable = New DataTable("BenVerData")



        Dim JSONresult As String
        JSONresult = JsonConvert.SerializeObject("")
        Dim Result As ResultData = New ResultData()
        Dim DepartmentCode As String
        DepartmentCode = "234"
        Result.Result = 0
        Result.Message = "Initiated"
        Result.Table = JSONresult
        Dim clsDoc As clsEUPIData = New clsEUPIData()
        Dim dtDoc As DataTable = clsDoc.GetAccountVerificationReqXml()
        Try

     
        If (dtDoc.Rows.Count > 0) Then



           


                    JSONresult = JsonConvert.SerializeObject(dtDoc)
                    Result.Result = 1
                    Result.Message = "Successfull"
                    Result.Table = JSONresult

                  
                        '    dtDoc = clsDoc.UpdateDocFileName(dt1.Rows(0)("Id").ToString(), dt1.Rows(0)("Message").ToString() + ".XML")
                        '    JSONresult = JsonConvert.SerializeObject(dt1)
                        '    Result.Result = Convert.ToInt32(dt1.Rows(0)("Result").ToString())
                        '    Result.Message = dt1.Rows(0)("Message").ToString()
                        '    Result.Table = JSONresult


        Else
           
            Result.Result = 0
            Result.Message = "There Is No XML Doc To Proccess."
            Result.Table = JSONresult


        End If
            dtDoc.Dispose()
        Catch ex As Exception
            Result.Result = 0
            Result.Message = "Error : " + ex.Message.ToString()
            Result.Table = JSONresult


        End Try
        Return Result



    End Function




    Public Class ResultData
        Private _Result As Int64
        Private _Message As String
        Private _Table As String
        Public Property Result() As Int64
            Get
                Return _Result
            End Get
            Set(value As Int64)
                _Result = value
            End Set
        End Property
        Public Property Message() As String
            Get
                Return _Message
            End Get
            Set(value As String)
                _Message = value
            End Set
        End Property
        Public Property Table() As String
            Get
                Return _Table
            End Get
            Set(value As String)
                _Table = value
            End Set
        End Property
    End Class
End Class

