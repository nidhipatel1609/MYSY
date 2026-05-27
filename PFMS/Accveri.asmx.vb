Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel

Imports Nic.LibApp
Imports Newtonsoft.Json
Imports System.Web.Script.Services
Imports System.Net.Http
Imports System.Net
Imports System.Data.SqlClient

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
' <System.Web.Script.Services.ScriptService()> _
<System.Web.Services.WebService(Namespace:="http://tempuri.org/")> _
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<ToolboxItem(False)> _
Public Class Accveri
    Inherits System.Web.Services.WebService

    <WebMethod()> _
    Public Function HelloWorld() As String
        Return "Hello World"
    End Function

    <WebMethod()> _
     <ScriptMethod(ResponseFormat:=ResponseFormat.Json)> _
    Public Function GenrateAccountVerFile() As ResultData
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim con As New SqlConnection(constr)
        Dim da As SqlDataAdapter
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
                Dim dt1 As DataTable = cls.GetBenAccVerificationData(DepartmentCode, dtDoc.Rows(0)("DocNumber").ToString())
                If (dt.Rows.Count > 0) Then


                    If (Convert.ToInt32(dt.Rows(0)("Result").ToString()) > 0) Then


                        dtDoc = clsDoc.UpdateDocFileName(dt.Rows(0)("Id").ToString(), dt.Rows(0)("Message").ToString() + ".XML")
                        JSONresult = JsonConvert.SerializeObject(dt)
                        Result.Result = Convert.ToInt32(dt.Rows(0)("Result").ToString())
                        Result.Message = dt.Rows(0)("Message").ToString()
                        Result.Table = JSONresult

                    End If
                End If
            End If
        End If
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