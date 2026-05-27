' NOTE: You can use the "Rename" command on the context menu to change the class name "test2" in code, svc and config file together.
Imports System.Data
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.ServiceModel
Imports System.Runtime.Serialization
Imports System.Web.Script.Serialization
Imports System
Imports System.Collections.Generic

Imports System.ServiceModel.Activation
Imports System.ServiceModel.Web

Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.IO




<AspNetCompatibilityRequirements(RequirementsMode:=AspNetCompatibilityRequirementsMode.Required)>
Public Class test2
    Implements Itest2



    Public Function Getstudentdata(StudentId As String, renewal_no As Integer, apptype As Integer) As String Implements Itest2.Getstudentdata
        ' If System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType.Ssl3 Or SecurityProtocolType.Tls) Then System.Net.ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
        '| 0x300 | 0xc00)
        'ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
        'ServicePointManager.SecurityProtocol = CType(768, SecurityProtocolType)
        ' ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Dim conn As New SqlConnection(constr)
        conn.Open()
        Dim cmd As New SqlCommand
        ' cmd = New SqlCommand("A_check_stu_stat", conn)
        Try


            'Dim ds As DataSet
            'cmd.CommandTimeout = 0
            'cmd.Connection = conn
            'cmd.CommandText = "A_check_stu_stat"
            'cmd.CommandTimeout = 0
            'cmd.CommandType = CommandType.StoredProcedure


            'cmd.Parameters.AddWithValue("@StudentId", StudentId)
            'cmd.Parameters.AddWithValue("@retdiff", renewal_no)
            'cmd.Parameters.AddWithValue("@apptype", apptype)
            'Dim dt As DataTable
            'Dim sda As SqlDataAdapter
            'cmd.Connection = conn
            'sda.SelectCommand = cmd

            ''  Dim customers As New studentdata()
            Dim customerstr As String
            'sda.Fill(dt)
            '+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            'Dim ds As New DataTable
            'cmd.CommandTimeout = 0
            'cmd.Connection = conn
            'cmd.CommandText = "A_check_stu_stat"
            'cmd.CommandTimeout = 0
            'cmd.CommandType = CommandType.StoredProcedure

            'cmd.Parameters.AddWithValue("@StudentId", StudentId)
            'cmd.Parameters.AddWithValue("@apptype", renewal_no)
            'cmd.Parameters.AddWithValue("@apptype", apptype)

            'Dim da As New SqlDataAdapter(cmd)
            'da.Fill(ds)
            'cmd.Parameters.Clear()
            'If conn.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            ' Return ds

            'Dim da As SqlDataAdapter = New SqlDataAdapter("A_check_stu_stat", conn)
            'da.SelectCommand.CommandType = CommandType.StoredProcedure
            'da.SelectCommand.Parameters.Add("@StudentId", SqlDbType.VarChar).Value = StudentId
            'da.SelectCommand.Parameters.Add("@retdiff", SqlDbType.Int).Value = renewal_no
            'da.SelectCommand.Parameters.Add("@apptype", SqlDbType.Int).Value = apptype
            'Dim dt As DataTable = New DataTable()
            'da.Fill(dt)


            Dim ds As New DataSet
            cmd.CommandTimeout = 0
            cmd.Connection = conn
            cmd.CommandText = "A_check_stu_stat"
            cmd.CommandTimeout = 0
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@StudentId", SqlDbType.VarChar)
            cmd.Parameters("@StudentId").Value = StudentId
            cmd.Parameters.Add("@retdiff", SqlDbType.Int)
            cmd.Parameters("@retdiff").Value = renewal_no
            cmd.Parameters.Add("@apptype", SqlDbType.Int)
            cmd.Parameters("@apptype").Value = apptype
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(ds)
            cmd.Parameters.Clear()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            ' Return ds


            customerstr = DataTableToJSONWithJavaScriptSerializer(ds.Tables(0))

            Dim Str As String
            Str = customerstr

            ' Str = Str.Replace(""", "")
            '  Str = Str.Replace("\"", "")
            '   Str = Str

            Return Str

        Finally
            'If cmd IsNot Nothing Then cmd.Dispose()
            'If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
        End Try







    End Function
    Public Function DataTableToJSONWithJavaScriptSerializer(ByVal table As DataTable) As String
        Dim jsSerializer As JavaScriptSerializer = New JavaScriptSerializer()
        Dim parentRow As List(Of Dictionary(Of String, Object)) = New List(Of Dictionary(Of String, Object))()
        Dim childRow As Dictionary(Of String, Object)

        For Each row As DataRow In table.Rows
            childRow = New Dictionary(Of String, Object)()

            For Each col As DataColumn In table.Columns
                childRow.Add(col.ColumnName, row(col))
            Next

            parentRow.Add(childRow)
        Next

        Return jsSerializer.Serialize(parentRow)
    End Function

    Public Class GetstudentDetails
        Public Property stuname As String
        Public Property stuid As String

    End Class


End Class
