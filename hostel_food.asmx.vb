Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports Newtonsoft.Json
Imports System.Web.Script.Services
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Data

<System.Web.Services.WebService(Namespace:="http://mysy.gujarat.gov.in/")>
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<ToolboxItem(False)>
Public Class hostel_food
    Inherits System.Web.Services.WebService

    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json)>
    Public Function GetHostelStudentsData(ByVal aadhar_hash256 As String) As DataSet
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        Dim cmd As New SqlCommand

        Try
            conn.Open()

            Dim ds As New DataSet()

            cmd.Connection = conn
            cmd.CommandText = "Food_data_forapi"
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@aadhar_hash256", SqlDbType.VarChar).Value = aadhar_hash256

            Dim da As New SqlDataAdapter(cmd)
            da.Fill(ds)

            ' Check if Aadhaar exists (data returned)
            If ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
                ' Aadhaar not found – return message
                Dim dt As New DataTable("Result")
                dt.Columns.Add("Message", GetType(String))
                dt.Rows.Add("Aadhar not found")
                ds.Tables.Add(dt)
            Else
                ' Aadhaar found – add success message
                Dim dt As New DataTable("Result")
                dt.Columns.Add("Message", GetType(String))
                dt.Rows.Add("Success")
                ds.Tables.Add(dt)
            End If

            Return ds

        Finally
            If cmd IsNot Nothing Then cmd.Dispose()
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try
    End Function

    'Public Function GetHostelStudentsData(ByVal aadharno As String) As DataSet
    '    Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
    '    Dim conn As New SqlConnection(constr)
    '    conn.Open()
    '    Dim cmd As New SqlCommand
    '    Try


    '        ' ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

    '        'IPAddress = getIPAddress()
    '        'If IPAddress = "172.16.31.13" Then




    '        Dim ds As New DataSet
    '        cmd.CommandTimeout = 0
    '        cmd.Connection = conn
    '        cmd.CommandText = "Food_data_forapi"
    '        cmd.CommandTimeout = 0
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.Parameters.Add("@aadhar_no", SqlDbType.VarChar)

    '        cmd.Parameters("@aadhar_no").Value = aadharno

    '        Dim da As New SqlDataAdapter(cmd)
    '        da.Fill(ds)
    '        cmd.Parameters.Clear()
    '        If conn.State = ConnectionState.Open Then
    '            conn.Close()
    '        End If
    '        Return ds
    '        'Else

    '        '    Return Nothing


    '        'End If

    '    Finally
    '        If cmd IsNot Nothing Then cmd.Dispose()
    '        If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
    '    End Try
    'End Function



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