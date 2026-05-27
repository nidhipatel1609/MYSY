' NOTE: You can use the "Rename" command on the context menu to change the class name "um_prnt" in code, svc and config file together.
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
Imports System.Text
Imports System.Security.Cryptography

Imports System.Web.Configuration
Imports System.Web.UI

Imports Microsoft.Reporting.WebForms
Imports System.Reflection

<AspNetCompatibilityRequirements(RequirementsMode:=AspNetCompatibilityRequirementsMode.Required)>
Public Class um_prnt
    Implements Ium_prnt
    Dim objdl As New Registration_DB

    Dim encr As New EncryDecry
    Dim ds, dsd, ds1, ds2, ds3, ds4, ds5 As New DataSet
    Dim retdiff As Integer
    Dim yeardata As String
    Dim StudentId As String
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
            cmd1.Parameters.AddWithValue("@service_type", "Print")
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



    Public Function Getprnt(ByVal app As Integer, ByVal renewal_no As Integer, ByVal Standard As String, ByVal Board As Integer, ByVal Stream As Integer, ByVal PassingYear As Integer, ByVal seatno As String, ByVal password As String, ByVal timetsamp As String, ByVal apiid As String) As um_pr Implements Ium_prnt.Getprnt

        Try
            password = encr.Decrypt(password)
            apiid = encr.Decrypt(apiid)
        Catch ex As Exception
            Dim um_pr_obj As New um_pr

            ds = save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, password, timetsamp, apiid, 1005)
            um_pr_obj.code = "1005"
            um_pr_obj.msg = "Issue in Password Decryption."
            Return um_pr_obj
            Exit Function
        End Try

        Dim StudentId As String
        StudentId = objdl.StudentId(Board, Standard, Stream, PassingYear, seatno)


        Dim str1 = UCase("select,drop,update,insert,grant,alter,revoke,union,truncate,delete,xp_,.,<,>,;,*,#,%,^,&,|,$,',:,?,(,),+,,,_,!,~,\\,/Script")
        Dim exist As Integer = 0

        Dim pass As String = ""
        pass = FormsAuthentication.HashPasswordForStoringInConfigFile(password.ToString, "sha1")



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
            Dim um_pr_obj As New um_pr
        
            ds = save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, pass, timetsamp, apiid, 1002)
            um_pr_obj.code = "1002"
            um_pr_obj.msg = "Incorrect Input Parameter.Kindly Check"
            Return um_pr_obj
            Exit Function
        End If


        If apiid = "umangnic" Then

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

            dsd = save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, pass, timetsamp, apiid, 1000)
            If dsd.Tables(0).Rows(0)("erorcode") = "1000" Then


                Try

                    Dim ReportViewer1 As New ReportViewer
                    Dim customerstr As String


                    StudentId = objdl.StudentId(Board, Standard, Stream, PassingYear, seatno)


                    'Dim str1 = UCase("select,drop,update,insert,grant,alter,revoke,union,truncate,delete,xp_,.,<,>,;,*,#,%,^,&,|,$,',:,?,(,),+,,,_,!,~,\\,/Script")
                    'Dim exist As Integer = 0

                    'Dim ns As String = ""
                    'ns = FormsAuthentication.HashPasswordForStoringInConfigFile(password.ToString, "sha1")
                    'Dim pwdString As String = Get_Passwd(StudentId.ToString, ns, password.ToString)

                    'Dim StudentId As String
                    'StudentId = StudentId
                    'Try

                    ReportViewer1.ShowParameterPrompts = False
                    ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
                    ReportViewer1.SizeToReportContent = True
                    ReportViewer1.ShowRefreshButton = True
                    ReportViewer1.ShowToolBar = True
                    ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local




                    If app = 0 Then
                        Dim obj As New DBmanager
                        ' Dim ds As New DataSet
                        Dim sqlparam As SqlParameter


                        sqlparam = New SqlParameter("@StudentId", StudentId)
                        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A", sqlparam)
                        ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "SP_RPT_Enclosures", sqlparam)

                        Dim _Massembly As Assembly
                        _Massembly = Assembly.GetExecutingAssembly()

                        Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.Rpt_PrintForm.rdlc"))
                        ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
                        Dim objreportdata As New ReportDataSource("DS_PrintReport", ds.Tables(0))
                        Dim objreportdata1 As New ReportDataSource("DS_Enclosures", ds1.Tables(0))
                        ReportViewer1.LocalReport.DataSources.Add(objreportdata)
                        ReportViewer1.LocalReport.DataSources.Add(objreportdata1)

                    Else

                        ds4 = objdl.Loadyr(StudentId, "A_Get_Rmain_Yr")

                        yeardata = ds4.Tables(0).Rows(0)("ID").ToString() + " (" + ds4.Tables(0).Rows(0)("byear").ToString() + ")"


                        'Try
                        retdiff = Convert.ToInt32(objdl.get_renew_year_diff(StudentId))
                        Dim obj As New DBmanager
                        ' Dim ds As New DataSet
                        Dim sqlparam As SqlParameter
                        Dim sqlparam1(1) As SqlParameter

                        sqlparam = New SqlParameter("@StudentId", StudentId)
                        sqlparam1(0) = New SqlParameter("@StudentId", StudentId)
                        sqlparam1(1) = New SqlParameter("@renewalid", retdiff)
                        ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "RPT_PrintApplForm_A_ren", sqlparam)

                        ds1 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_SP_ren_RPT_Enclosures", sqlparam1)
                        ds2 = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_Student_Renewal_yeardata_Select", sqlparam1)

                        '------------ Code For BARCODE-ADDED on 04/AUG/2014--------------------------------------------------------'
                        Dim _Massembly As Assembly
                        _Massembly = Assembly.GetExecutingAssembly()
                        Dim mainReport As New StreamReader(_Massembly.GetManifestResourceStream("CMScholarship.printform_renew.rdlc"))
                        ReportViewer1.LocalReport.LoadReportDefinition(mainReport)
                        Dim objreportdata As New ReportDataSource("DS_PrintReport", ds.Tables(0))
                        Dim objreportdata1 As New ReportDataSource("DS_Enclosures", ds1.Tables(0))
                        Dim objreportdata2 As New ReportDataSource("DS_PrintRenewReport", ds2.Tables(0))
                        ' Dim objreportdata3 As New ReportDataSource("ds_year", ds3.Tables(0))
                        '  Dim objreportdata4 As New ReportDataSource("DS_fresh_select", ds5.Tables(0))
                        ReportViewer1.LocalReport.DataSources.Add(objreportdata)
                        ReportViewer1.LocalReport.DataSources.Add(objreportdata1)
                        ReportViewer1.LocalReport.DataSources.Add(objreportdata2)
                        ' ReportViewer1.LocalReport.DataSources.Add(objreportdata3)
                        ' ReportViewer1.LocalReport.DataSources.Add(objreportdata4)
                        Dim reportparametre As New ReportParameter("ReportParameter1", yeardata)
                        ReportViewer1.LocalReport.SetParameters(reportparametre)

                    End If




                    Dim _Sassembly1 As Assembly
                    _Sassembly1 = Assembly.GetExecutingAssembly()
                    Dim subReport1 As New StreamReader(_Sassembly1.GetManifestResourceStream("CMScholarship.BarcodeSubReport.rdlc"))
                    ReportViewer1.LocalReport.LoadSubreportDefinition("BarcodeSubReport", subReport1)
                    AddHandler ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandlerAttachment
                    '  Session("AttachmentDS") = "SP_Barcode"



                    Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
                    Dim streamids As String() = Nothing
                    Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
                    Dim format As String = "PDF"
                    Dim contentType As String
                    deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
                    ' Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
                    Dim bytes As Byte() = ReportViewer1.LocalReport.Render("PDF", Nothing, contentType, encoding, extension, streamids, warnings)



                    customerstr = Convert.ToBase64String(bytes)
                    Dim str As String
                    str = customerstr


                    Dim um_pr_obj As New um_pr
                    um_pr_obj.code = dsd.Tables(0).Rows(0)("erorcode").ToString
                    um_pr_obj.msg = dsd.Tables(0).Rows(0)("errortext").ToString
                    um_pr_obj.binstr = str
                    Return um_pr_obj
                Catch ex As Exception
                    Dim um_pr_obj As New um_pr
                    um_pr_obj.code = "1003"
                    um_pr_obj.msg = "Server Issue .Kindly Try after sometime."
                    ds = save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, pass, timetsamp, apiid, 1003)
                    Return um_pr_obj
                    Exit Function
                Finally

                End Try
            Else
                Dim um_pr_obj As New um_pr
                um_pr_obj.code = dsd.Tables(0).Rows(0)("erorcode").ToString

                um_pr_obj.msg = dsd.Tables(0).Rows(0)("errortext").ToString

                um_pr_obj.binstr = "N/A"
                Return um_pr_obj
            End If

        Else

            Dim um_pr_obj As New um_pr
            um_pr_obj.code = "1001"
            um_pr_obj.msg = "Please Enter Valid API Key"
            save_request(app, renewal_no, Standard, Board, Stream, PassingYear, seatno, pass, timetsamp, apiid, 1001)
            Return um_pr_obj



        End If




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

    Public Function GPBarcodeSubReportData(ByVal Barcode As String) As DataSet
        Dim dsBarcode = New DataSet
        dsBarcode.Tables.Add("Barcode")
        dsBarcode.Tables("Barcode").Columns.Add("Barcode", GetType(Byte()))
        dsBarcode.Tables("Barcode").Columns.Add("ApplicationNo", System.Type.GetType("System.String"))
        Dim drEntryPage As DataRow
        drEntryPage = dsBarcode.Tables("Barcode").NewRow()
        Dim temp As String

        temp = Barcode
        Dim sImage As System.Drawing.Image

        sImage = Zen.Barcode.BarcodeDrawFactory.Code128WithChecksum.Draw(temp, 30)
        Dim ms = New System.IO.MemoryStream()
        sImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
        drEntryPage("Barcode") = ms.ToArray()
        drEntryPage("ApplicationNo") = "Student ID : " & temp
        dsBarcode.Tables("Barcode").Rows.Add(drEntryPage)
        Return dsBarcode
    End Function
    Public Sub SubreportProcessingEventHandlerAttachment(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
        e.DataSources.Add(New ReportDataSource("BarcodeSelect", GPBarcodeSubReportData(StudentId).Tables("Barcode")))
    End Sub
End Class
