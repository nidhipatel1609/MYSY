' NOTE: You can use the "Rename" command on the context menu to change the class name "um_data" in code, svc and config file together.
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
Imports System.Text
Imports System.Security.Cryptography
Imports System.Net.Http

<AspNetCompatibilityRequirements(RequirementsMode:=AspNetCompatibilityRequirementsMode.Required)>
Public Class um_data
    Implements Ium_data
    Dim encr As New EncryDecry

    Dim objdl As New Registration_DB
    Dim print_result As Object
    Dim ds As New DataSet

    Public Function Get_Passwd(ByVal usernm As String, ByVal PwdSalt As String, ByVal EncStr As String) As String
        Dim msg As String
        Try
            Dim ret_PWD As String


            ret_PWD = objdl.RetrivePassword(usernm)

            If ret_PWD = "-999" Then
                msg = "User Does Not Exist "
            Else
                Dim Encryption64 As New Encryption64
                Encryption64 = Nothing
                ret_PWD = Enc(ret_PWD.ToLower, PwdSalt)
                If EncStr = ret_PWD Then
                    msg = "T"
                Else
                    msg = "Invalid USERNAME or PASSWORD ! "
                End If
            End If

        Catch ex As Exception
            Throw ex
        Finally
        End Try

        Return msg
    End Function

    Public Function Enc(ByVal s As String, ByVal salt As String) As String
        Dim str As String = ""
        Dim I As Int16
        Dim TmpS As String
        Try
            TmpS = salt
            If s.Length <= TmpS.Length Then
                For I = 0 To s.Length - 1
                    str = str + s.Chars(I) + TmpS.Chars(I)
                Next
            Else
                For I = 0 To TmpS.Length - 1
                    str = str + s.Chars(I) + TmpS.Chars(I)
                Next
            End If
            str = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(str, "sha1")

        Catch ex As Exception
            Throw ex
        Finally
        End Try

        Return str.ToLower()
    End Function

    Public Function save_request(ByVal app As Integer, ByVal renewal_no As Integer, ByVal Standard As String, ByVal Board As Integer, ByVal Stream As Integer, ByVal PassingYear As Integer, ByVal seatno As String, ByVal password As String, ByVal timetsamp As String, ByVal apiid As String, ByVal code As Integer) As DataSet
        Dim constr1 As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
        Using con As New SqlConnection(constr1)
            Dim cmd1 As New SqlCommand

            Dim ds9 As New DataSet
            cmd1.CommandTimeout = 0
            cmd1.Connection = con
            cmd1.CommandText = "A_Umang_service_log"
            cmd1.CommandTimeout = 0
            cmd1.CommandType = CommandType.StoredProcedure


            cmd1.Parameters.AddWithValue("@app", app)
            cmd1.Parameters.AddWithValue("@renewal_no", renewal_no)
            cmd1.Parameters.AddWithValue("@Standard", Standard)

            cmd1.Parameters.AddWithValue("@Board", Board)
            cmd1.Parameters.AddWithValue("@Stream", Stream)
            cmd1.Parameters.AddWithValue("@PassingYear", PassingYear)
            cmd1.Parameters.AddWithValue("@seatno", seatno)

            cmd1.Parameters.AddWithValue("@password", password)
            cmd1.Parameters.AddWithValue("@timetsamp", timetsamp)
            cmd1.Parameters.AddWithValue("@service_type", "status")
            cmd1.Parameters.AddWithValue("@code", code)

            Using sda As New SqlDataAdapter()
                cmd1.Connection = con
                sda.SelectCommand = cmd1
                sda.Fill(ds9)
                cmd1.Parameters.Clear()
                If con.State = ConnectionState.Open Then
                    con.Close()
                End If
                Return ds9
            End Using

        End Using
    End Function




    Public Function Getstudata(ByVal app As Integer, ByVal renewal_no As Integer, ByVal Standard As String, ByVal Board As Integer, ByVal Stream As Integer, ByVal PassingYear As Integer, ByVal seatno As String, ByVal password As String, ByVal timetsamp As String, ByVal apiid As String) As um_da Implements Ium_data.Getstudata
        Dim apiidstr As String

        Try
            password = encr.Decrypt(password)
            apiidstr = encr.Decrypt(apiid)



        Catch ex As Exception
            Dim um_pr_obj As New um_da
          
            ds = save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, password, timetsamp, apiid, 1005)
            um_pr_obj.code = ds.Tables(0).Rows(0)("erorcode").ToString
            um_pr_obj.msg = ds.Tables(0).Rows(0)("errortext").ToString
            Return um_pr_obj
            Exit Function
        End Try


        Dim StudentId As String
        StudentId = objdl.StudentId(Board, Standard, Stream, PassingYear, seatno)


        Dim str1 = UCase("select,drop,update,insert,grant,alter,revoke,union,truncate,delete,xp_,.,<,>,;,*,#,%,^,&,|,$,',:,?,(,),+,,,_,!,~,\\,/Script")
        Dim exist As Integer = 0

        Dim pass As String = ""
        pass = FormsAuthentication.HashPasswordForStoringInConfigFile(password.ToString, "sha1")

        Dim customerstr As String

        Dim flag As Integer = 0
        If Integer.TryParse(app, Nothing) Then
        Else
            flag = 1
        End If

        If app = 0 Or app = 1 Then
        Else
            flag = 1
        End If

        If (app = 0 And renewal_no = 0) Or (app = 1 And renewal_no > 0) Then

        Else
            flag = 1
        End If




        If Standard = "H" Or Standard = "S" Or Standard = "D" Then
        Else
            flag = 1
        End If

        If Integer.TryParse(renewal_no, Nothing) Then
        Else
            flag = 1
        End If

        If Integer.TryParse(Board, Nothing) Then
        Else
            flag = 1
        End If

        If Integer.TryParse(Stream, Nothing) Then
        Else
            flag = 1
        End If
        If seatno.Length > 0 Then
        Else
            flag = 1
        End If


        If Integer.TryParse(PassingYear, Nothing) Then
            If PassingYear.ToString.Length = 4 Then

            Else
                flag = 1
            End If
        Else
            flag = 1
        End If


        If timetsamp.ToString.Length <> 0 Then

        Else
            flag = 1
        End If

        If flag <> 0 Then
            Dim um_pr_obj As New um_da
    
            ds = save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, pass, timetsamp, apiid, 1002)
            um_pr_obj.code = ds.Tables(0).Rows(0)("erorcode").ToString
            um_pr_obj.msg = ds.Tables(0).Rows(0)("errortext").ToString
            Return um_pr_obj
            Exit Function
        End If

        If apiidstr = "umangnic" Then

            Try

                Dim constr As String = ConfigurationManager.ConnectionStrings("CMConn").ConnectionString
                Dim conn As New SqlConnection(constr)
                conn.Open()
                Dim cmd As New SqlCommand






                'Dim StudentId As String
                'StudentId = objdl.StudentId(Board, Standard, Stream, PassingYear, seatno)


                'Dim str1 = UCase("select,drop,update,insert,grant,alter,revoke,union,truncate,delete,xp_,.,<,>,;,*,#,%,^,&,|,$,',:,?,(,),+,,,_,!,~,\\,/Script")
                'Dim exist As Integer = 0

                'Dim pass As String = ""
                'pass = FormsAuthentication.HashPasswordForStoringInConfigFile(password.ToString, "sha1")

                'Dim customerstr As String


                Dim ds1 As New DataSet
                cmd.CommandTimeout = 0
                cmd.Connection = conn
                cmd.CommandText = "A_check_stu_stat_uma"
                cmd.CommandTimeout = 0
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.Add("@StudentId", SqlDbType.VarChar)
                cmd.Parameters("@StudentId").Value = StudentId
                cmd.Parameters.Add("@retdiff", SqlDbType.Int)
                cmd.Parameters("@retdiff").Value = renewal_no
                cmd.Parameters.Add("@apptype", SqlDbType.Int)
                cmd.Parameters("@apptype").Value = app
                cmd.Parameters.Add("@pass", SqlDbType.NVarChar)
                cmd.Parameters("@pass").Value = pass
                Dim da As New SqlDataAdapter(cmd)
                da.Fill(ds1)
                cmd.Parameters.Clear()
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
                ' Return ds

                ' string jsonString = JsonSerializer.Serialize(weatherForecast, options);
                '  Dim Str As String



                ds = save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, pass, timetsamp, apiid, 1000)

                If ds.Tables(0).Rows(0)("erorcode").ToString = "1000" Then
                    Dim um_da As New um_da
                    um_da.Applicaion_type = ds1.Tables(0).Rows(0)("Applicaion_type").ToString
                    um_da.Student_Name = ds1.Tables(0).Rows(0)("Student_Name").ToString
                    um_da.Seat_Enrollment = ds1.Tables(0).Rows(0)("Seat_Enrollment").ToString
                    um_da.Scholarship_year = ds1.Tables(0).Rows(0)("Scholarship_year").ToString
                    um_da.Department = ds1.Tables(0).Rows(0)("Department").ToString
                    um_da.Help_Center = ds1.Tables(0).Rows(0)("Help_Center").ToString
                    um_da.Co_ordinator = ds1.Tables(0).Rows(0)("Co_ordinator").ToString
                    um_da.Application_locked_by_student = ds1.Tables(0).Rows(0)("Application_locked_by_student").ToString
                    um_da.verified_submitted_at_help_center = ds1.Tables(0).Rows(0)("verified_submitted_at_help_center").ToString
                    um_da.Application_sanctioned_by_commissionerate = ds1.Tables(0).Rows(0)("Application_sanctioned_by_commissionerate").ToString
                    um_da.Reason = ds1.Tables(0).Rows(0)("Reason").ToString
                    um_da.Remarks = ds1.Tables(0).Rows(0)("Remarks").ToString
                    um_da.Pending_document_upload_status = ds1.Tables(0).Rows(0)("Pending_document_upload_status").ToString
                    um_da.Tuition_Sahay_info = ds1.Tables(0).Rows(0)("Tuition_Sahay_info").ToString
                    um_da.Book_Sahay_info = ds1.Tables(0).Rows(0)("Book_Sahay_info").ToString
                    um_da.Hostel_Sahay_info = ds1.Tables(0).Rows(0)("Hostel_Sahay_info").ToString
                    um_da.Phase_info = ds1.Tables(0).Rows(0)("Phase_info").ToString
                    um_da.Sahay_disbursed_to_student = ds1.Tables(0).Rows(0)("Sahay_disbursed_to_student").ToString
                    'um_da.authentic = ds1.Tables(0).Rows(0)("authentic").ToString
                    um_da.code = ds.Tables(0).Rows(0)("erorcode").ToString
                    um_da.msg = ds.Tables(0).Rows(0)("errortext").ToString
                    Return um_da
                Else
                    Dim um_pr_obj As New um_da
                    um_pr_obj.code = ds.Tables(0).Rows(0)("erorcode").ToString
                    um_pr_obj.msg = ds.Tables(0).Rows(0)("errortext").ToString
                    ds = save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, pass, timetsamp, apiid, ds.Tables(0).Rows(0)("erorcode").ToString)
                    Return um_pr_obj
                    Exit Function
                End If




            Catch ex As Exception
                Dim um_pr_obj As New um_da

                ds = save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, pass, timetsamp, apiid, 1003)
                um_pr_obj.code = "1003"
                um_pr_obj.msg = "Server Issue .Kindly Try after sometime."
                Return um_pr_obj
                Exit Function
            Finally
                'If cmd IsNot Nothing Then cmd.Dispose()
                'If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()
            End Try


        Else

            Dim um_pr_obj As New um_da

            ds = save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, pass, timetsamp, apiid, 1001)
            um_pr_obj.code = ds.Tables(0).Rows(0)("erorcode").ToString
            um_pr_obj.msg = ds.Tables(0).Rows(0)("errortext").ToString
            Return um_pr_obj

        End If




    End Function

    Public Function DataTableToJSONWithStringBuilder(ByVal table As DataTable) As String
        Dim JSONString = New StringBuilder()

        If table.Rows.Count > 0 Then
            JSONString.Append("[")

            For i As Integer = 0 To table.Rows.Count - 1
                JSONString.Append("{")

                For j As Integer = 0 To table.Columns.Count - 1

                    If j < table.Columns.Count - 1 Then
                        JSONString.Append("""" & table.Columns(j).ColumnName.ToString() & """:" & """" + table.Rows(i)(j).ToString() & """,")
                    ElseIf j = table.Columns.Count - 1 Then
                        JSONString.Append("""" & table.Columns(j).ColumnName.ToString() & """:" & """" + table.Rows(i)(j).ToString() & """")
                    End If
                Next

                If i = table.Rows.Count - 1 Then
                    JSONString.Append("}")
                Else
                    JSONString.Append("},")
                End If
            Next

            JSONString.Append("]")
        End If

        Return JSONString.ToString()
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
