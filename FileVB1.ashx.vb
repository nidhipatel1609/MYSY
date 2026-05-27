<%@ WebHandler Language="VB" Class="FileVB1" %>

Imports System
Imports System.Web
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Web.Services
Imports System.IO


Public Class FileVB1 : Implements IHttpHandler, System.Web.SessionState.IRequiresSessionState
    Dim ext As String
    Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest
        Dim id As String = context.Request.QueryString("Id")
        'Dim studentid As String = context.Request.QueryString("studentid")
        Dim studentid As String
        Dim docId As String
        Dim ren As String
        Dim str As String
        Dim i As Integer
        ' Dim strArr() As String
        Dim count As Integer
        str = id
        'Dim result As String() = input.Split(New String() {")("}, StringSplitOptions.None)
        Dim strArr() As String = str.Split(New String() {"$$"}, StringSplitOptions.None)
        docId = strArr(0).ToString
        studentid = strArr(1).ToString
        ren = strArr(2).ToString
        i = Convert.ToInt32(strArr(3).ToString)
        Dim bytes As Byte()
        Dim fileName As String, contentType As String
        ' Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        '  Using con As New SqlConnection(constr)
        '  Using cmd As New SqlCommand()
        'cmd.CommandText = "SELECT [Student_Id],[Doc_id],[Document_data],[Upload_date],[Certi_No],[doc_ext] FROM [Yuva].[dbo].[ScanDocREN] where student_id = '" + context.Session("strid") + "' AND Doc_id='" + docId + "'"
        Dim DSa As New DataSet
        'cmd.CommandTimeout = 0
        'cmd.Connection = con
        'If ren = "0" Then
        '    cmd.Parameters.Clear()
        '    cmd.CommandText = "A_get_stu_docs"
        '    cmd.CommandType = CommandType.StoredProcedure

        '    '  cmd.Parameters.Add("@StudentId", SqlDbType.VarChar)
        '    cmd.Parameters.AddWithValue("@StudentId", studentid)
        'Else
        '    cmd.Parameters.Clear()
        '    cmd.CommandText = "A_get_stu_docs_ren"
        '    cmd.CommandType = CommandType.StoredProcedure

        '    ' cmd.Parameters.Add("@StudentId", SqlDbType.VarChar)
        '    cmd.Parameters.AddWithValue("@StudentId", studentid)

        '    '  cmd.Parameters.Add("@renid", SqlDbType.Int)
        '    cmd.Parameters.AddWithValue("@renid", ren)
        'End If



        'con.Open()


        'Dim da As New SqlDataAdapter(cmd)
        'da.Fill(DSa)
        'con.Close()
        'cmd.Parameters.Clear()
        DSa = CType(context.Session("docds"), DataSet)
        bytes = DirectCast(DSa.Tables(0).Rows(i)("Document_data"), Byte())
        contentType = DSa.Tables(0).Rows(i)("doc_ext").ToString()

        ext = DSa.Tables(0).Rows(i)("doc_ext").ToString()

        fileName = DSa.Tables(0).Rows(i)("Doc_Name").ToString.ToUpper
        'Using sdr As SqlDataReader = cmd.ExecuteReader()
        '    sdr.Read()
        '    bytes = DirectCast(sdr("Document_data"), Byte())
        '    contentType = sdr("doc_ext").ToString()

        '    ext = sdr("doc_ext").ToString()
        'End Using
        '  con.Close()
        ' End Using
        'End Using

        context.Response.Buffer = True
        context.Response.Charset = ""
        If context.Request.QueryString("download") = "1" Then
            context.Response.AppendHeader("Content-Disposition", Convert.ToString("attachment; filename=") & fileName)
        End If
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache)

        If ext = ".pdf" Then
            context.Response.ContentType = "application/pdf"
        Else
            context.Response.ContentType = "image/jpeg"
        End If

        '   
        context.Response.BinaryWrite(bytes)
        context.Response.Flush()
        context.Response.[End]()
    End Sub

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class