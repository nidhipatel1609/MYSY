Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net.NetworkInformation


Public Class allocation_report
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim SqlStr As String
    Dim schyr As Integer


    Dim dss, dsw, ds2, ds8 As DataSet
    Dim officeid, rval As Integer
    Dim strid, tcase As String
    Dim IPAddress As String
    Dim msg, message As String
    Dim cms_sec As New CMS_Security
    Dim objupds As New UploadDocumentDB
    Dim objupdl As New UploadDocument
    Private verify As AadharVerifySJED
    Dim flag As Int16 = 1
    Dim extensionsave As String = ""
    Dim ctdt As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then
            bind_reportyear(ddl_schyear)
            schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
            Session("schyear") = schyr

            getct_dt()


            If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("SuperUser").ToString) Then
                trallocateuser.Visible = True
                getdata()
            Else
                trallocateuser.Visible = False
            End If


            bind(schyr)






            'schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
            'Session("schyear") = schyr
            'bind(schyr)
        End If
    End Sub
    Public Sub bind_reportyear(ByVal ddl As DropDownList)



        SqlStr = "A_Get_Schyr_report"

        objdl.GetYear(SqlStr, "year1", "id", ddl)
        ' ddl.Items.Insert(0, New ListItem("All", 0))
    End Sub
    Public Sub getdata()
        'Try
        Dim DsUser, DsUser2, DsUser3 As New DataSet
        Dim dtuser As New DataTable
        Dim DRow As DataRow = dtuser.NewRow()


        Dim objAdminService As New SSO_WebService.SSOService
        Dim encrDecrpOBJ As New Nic.Security.EncryptDecrypt("nicadmsso")
        Dim rolid As String

        If (ddl_ctdt.SelectedValue = 1) Then
            Session("rolidvalue") = 359

        End If
        If (ddl_ctdt.SelectedValue = 2) Then
            Session("rolidvalue") = 361
        End If
        If (ddl_ctdt.SelectedValue = 7) Then
            Session("rolidvalue") = 360
        End If
        DsUser = objAdminService.getMData(encrDecrpOBJ.Encrypt("A.UserID,B.OfficeID,A.User_Name,B.DesiID,concat(A.UserID ,',',B.OfficeID ,',', B.DesiID) as ssoids," & _
            "concat(A.First_Name ,' ', A.Middle_Name ,' ', A.Last_name ,'','  (',E.name_e,') ' ,'','  (',F.name_e,') ') as uname"), encrDecrpOBJ.Encrypt("User_Master A inner join User_Map B on A.UserID=B.UserID and B.Status=1 " & _
            "inner join User_AppRole C on A.UserID=C.UserID inner join App_Roles D on C.RoleID=D.RID inner join office E on B.OfficeID= E.OfficeID inner join designation F on B.DesiID=F.DesiID"), encrDecrpOBJ.Encrypt("D.APPID=127 and C.RoleID=" & Session("rolidvalue")), Session("LiveTokan").ToString())
        'DsUser = objAdminService.getMData(encrDecrpOBJ.Encrypt("UserID,OfficeID,User_Name,DesiID,concat(UserID ,',',OfficeID ,',', DesiID) as ssoids,concat(First_Name ,' ', Middle_Name ,' ', Last_name) as uname"), encrDecrpOBJ.Encrypt("UserProfile"), encrDecrpOBJ.Encrypt("UserID=" + Session("UserID").ToString() + "And APPID=127 and Status=1"), Session("LiveTokan").ToString())
        'DsUser = objAdminService.getMData(encrDecrpOBJ.Encrypt("UserID,OfficeID,User_Name,DesiID,concat(UserID ,',',OfficeID ,',', DesiID) as ssoids,concat(First_Name ,' ', Middle_Name ,' ', Last_name) as uname"), encrDecrpOBJ.Encrypt("UserProfile"), encrDecrpOBJ.Encrypt("OfficeID=" + Session("OfficeID").ToString() + "And APPID=127 and Status=1"), Session("LiveTokan").ToString())


        encrDecrpOBJ = Nothing



        If DsUser Is Nothing Or DsUser.Tables.Count = 0 Or DsUser.Tables(0).Rows.Count = 0 Then

        Else


            'For i As Integer = 0 To DsUser.Tables(0).Rows.Count - 1
            '    Label7.Text = DsUser.Tables(0).Rows.Count

            '    Dim uid As String
            '    uid = DsUser.Tables(0).Rows(i)("UserID").ToString()

            '    DsUser3 = objAdminService.getUserAppRole(uid, 127, Session("LiveTokan").ToString())

            '    If DsUser3.Tables(0).Rows.Count > 1 Then
            '        Label8.Text = DsUser3.Tables(0).Rows.Count()


            '        For i1 As Integer = 0 To DsUser3.Tables(0).Rows.Count - 1
            '            Dim role As String
            '            role = DsUser3.Tables(0).Rows(i1)("roleid").ToString()

            '            ddl_role.DataBind()

            '            ddl_role.Items.Insert(0, New ListItem(role, role))


            '            If (role = Session("rolidvalue")) Then



            '                Dim useractive As String
            '                Dim usersso As String
            '                useractive = DsUser.Tables(0).Rows(i)("uname").ToString()
            '                usersso = DsUser.Tables(0).Rows(i)("ssoids").ToString()
            '                ddl_activeuser.DataBind()

            '                ddl_activeuser.Items.Insert(0, New ListItem(useractive, usersso))
            '            End If
            '        Next



            '    End If

            'Next


            If DsUser.Tables(0).Rows.Count > 1 Then

                ddl_activeuser.DataSource = DsUser.Tables(0)
                'ddl_activeuser.DataTextField = "UserID"
                'ddl_activeuser.DataValueField = "UserID"
                'ddl_activeuser.DataValueField = "ssoids"
                ddl_activeuser.DataTextField = "uname"
                ddl_activeuser.DataValueField = "ssoids"

                ddl_activeuser.DataBind()
                ddl_activeuser.Items.Insert(0, New ListItem("--ALL--", 0))
            Else
                'setsession(0)
            End If

        End If
        'End If
        'Catch ex As Exception
        '    Throw ex
        'End Try
    End Sub
    Public Sub getct_dt()
        'Try


        officeid = Convert.ToInt64(Session("OfficeID"))
        ' officeid = 69560



        ds2 = objdl.Get_commCode_by_SSOId(officeid)

        If ds2.Tables(0).Rows.Count > 0 Then

            ctdt = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
            dss = objdl.A_get_course_bycommi(ctdt)

            Dim dss2 As DataSet

            dss2 = objdl.A_get_commi(ctdt)




            If dss2.Tables(0).Rows.Count > 0 Then
                ddl_ctdt.DataSource = dss2.Tables(0)
                ddl_ctdt.DataTextField = "CT_Name"
                ddl_ctdt.DataValueField = "CT_DT"

                ddl_ctdt.DataBind()


            End If


            If dss.Tables(0).Rows.Count > 0 Then

                ddl_course.DataSource = dss.Tables(0)
                ddl_course.DataTextField = "Instute_Name"
                ddl_course.DataValueField = "Institute_Code"

                ddl_course.DataBind()
                ddl_course.Items.Insert(0, New ListItem("--Select All---", 0))

            End If


        Else

            msg = "Please contact MYSY Cordinator to map your university"
            objdl.VBShowMess(msg)


        End If
        'Catch ext As System.Threading.ThreadAbortException
        'Catch ex As Exception
        '    Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
        '    ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
        '    Dim UserID = Session("OfficeID")
        '    Dim PageName = Path.GetFileName(Request.Path)
        '    Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
        '    Dim Msg1 = _errMsg
        '    Dim EntryByIP_Address = Request.UserHostAddress
        '    Dim EntryByMAC_Address = getMacAddress()
        '    objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
        '    Session("Generr") = _errMsg
        '    Response.Redirect("./GenericErrorsPage.aspx")

        'Finally
        '    'Dim conn As New SqlConnection
        '    'If Content.State = ConnectionState.Open Then
        '    '    conn.Close()
        '    'End If
        '    'GC.Collect()
        'End Try
    End Sub
    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function

    'Public Sub getdata()
    '    'Try
    '    Dim DsUser, DsUser2 As New DataSet
    '    Dim dtuser As New DataTable
    '    Dim DRow As DataRow = dtuser.NewRow()


    '    Dim objAdminService As New SSO_WebService.SSOService
    '    Dim encrDecrpOBJ As New Nic.Security.EncryptDecrypt("nicadmsso")



    '    DsUser = objAdminService.getMData(encrDecrpOBJ.Encrypt("UserID,OfficeID,User_Name,DesiID,concat(UserID ,',',OfficeID ,',', DesiID) as ssoids,concat(First_Name ,' ', Middle_Name ,' ', Last_name) as uname"), encrDecrpOBJ.Encrypt("UserProfile"), encrDecrpOBJ.Encrypt("OfficeID=" + Session("OfficeID").ToString() + "And APPID=127 and Status=1"), Session("LiveTokan").ToString())
    '    encrDecrpOBJ = Nothing


    '    'DsUser = objdl.A_gettestmdata_sso(Session("OfficeID").ToString())

    '    If DsUser Is Nothing Or DsUser.Tables.Count = 0 Or DsUser.Tables(0).Rows.Count = 0 Then
    '        'Label1.Text = "nothing"
    '    Else



    '        'If DsUser.Tables(0).Rows.Count > 1 Then

    '        '    ddl_activeuser.DataSource = DsUser.Tables(0)
    '        '    'ddl_activeuser.DataTextField = "UserID"
    '        '    'ddl_activeuser.DataValueField = "UserID"s
    '        '    'ddl_activeuser.DataValueField = "ssoids"
    '        '    ddl_activeuser.DataTextField = "uname"
    '        '    ddl_activeuser.DataValueField = "ssoids"

    '        '    ddl_activeuser.DataBind()
    '        '    ddl_activeuser.Items.Insert(0, New ListItem("--Select--", 0))
    '        'Else
    '        '    'setsession(0)
    '        'End If

    '    End If
    '    'End If
    '    'Catch ex As Exception
    '    '    Throw ex
    '    'End Try
    'End Sub
    Public Sub bind(ByVal schyr As Integer)
        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record As DataSet
        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        Dim alldata As String
        Dim strArr() As String
        If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("SuperUser").ToString) Then
            trallocateuser.Visible = True
            ' getdata()
        Else
            trallocateuser.Visible = False
        End If





        If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("SuperUser").ToString) Then



            alldata = "All"
            'If (ddl_activeuser.SelectedValue) Then
          





        Else
            alldata = "notall"
        End If


            Dim sqlparam(6) As SqlParameter


            sqlparam(0) = New SqlParameter("@InstCode", ddl_course.SelectedValue)
            sqlparam(1) = New SqlParameter("@sch_year", ddl_schyear.SelectedValue)
            sqlparam(2) = New SqlParameter("@appstatus", DropDownList1.SelectedValue)
            sqlparam(3) = New SqlParameter("@app_type", ddl_apptype.SelectedValue)
            sqlparam(4) = New SqlParameter("@alldata", alldata)
        sqlparam(5) = New SqlParameter("@ssouserid", Session("UserID"))



        If (ddl_activeuser.SelectedValue = "0") Then
            sqlparam(6) = New SqlParameter("@ddlalocateto", "0")
        Else
            strArr = ddl_activeuser.SelectedValue.Split(",")
            sqlparam(6) = New SqlParameter("@ddlalocateto", strArr(0))
        End If

        'sqlparam(6) = New SqlParameter("@ddlalocateto", Session("UserID"))

            'If Session("Rolestr").ToString.Contains(ConfigurationManager.AppSettings("SuperUser").ToString) Then

            '    sqlparam(6) = New SqlParameter("@ddlalocateto", strArr(0))
            'Else
            '    sqlparam(6) = New SqlParameter("@ddlalocateto", "0")
            'End If

            ds_record = obj.ExecuteDataSet(CommandType.StoredProcedure, "Allocation_report", sqlparam)

            If ds_record.Tables(0).Rows.Count > 0 Then

                Pnl_data.Visible = True

                'ReportViewer1.LocalReport.ReportPath = "Rpt_Total_Application.rdlc"
                ReportViewer1.LocalReport.ReportPath = ".\Allocation_report.rdlc"

                Dim reportDSDetail As ReportDataSource
                reportDSDetail = New ReportDataSource("DataSet1", ds_record.Tables(0))
                'reportDSDetail1 = New ReportDataSource("DS_Applcation_summary", ds.Tables(0))
                'reportDSDetail_grp = New ReportDataSource("DS_GroupSummary", ds_group.Tables(0))

                ReportViewer1.LocalReport.DataSources.Clear()
                ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
                'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail1)
                'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail_grp)




                'Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
                'Dim streamids As String() = Nothing
                'Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
                'Dim format As String = "PDF"

                'deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
                'Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
                'Response.Clear()

                'If format = "PDF" Then
                '    Response.ContentType = "application/pdf"
                '    Response.AddHeader("Content-disposition", "filename=Report1.pdf")

                'End If

                'Response.OutputStream.Write(bytes, 0, bytes.Length)
                'Response.OutputStream.Flush()
                'Response.OutputStream.Close()
                'Response.Flush()
                'Response.Close()

                ReportViewer1.LocalReport.Refresh()
            Else
                'Pnl_data.Visible = False
                ' ReportViewer1.Dispose()
                ReportViewer1.Reset()

                objdl.VBShowMess("No Record founds.")
            End If
            'officeid = Convert.ToInt64(Session("OfficeID"))
            '' officeid = 69560



            'ds2 = objdl.A_studata_for_verification_distribution(ddl_course.SelectedValue, schyr, ddl_apptype.SelectedValue, txt_search.Text)

            'If ds2.Tables(0).Rows.Count > 0 Then
            '    Pnl_data.Visible = True
            '    ReportViewer1.LocalReport.ReportPath = ".\Allocation_report.rdlc"
            '    Dim reportDSDetail As ReportDataSource
            '    reportDSDetail = New ReportDataSource("ds_commwise", ds2.Tables(0))
            '    ReportViewer1.LocalReport.DataSources.Clear()
            '    ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            '    ReportViewer1.LocalReport.Refresh()

            'Else
            ''Pnl_data.Visible = False
            '' ReportViewer1.Dispose()
            'ReportViewer1.Reset()

            'objdl.VBShowMess("No Record founds.")
            'End If





            'If ds_record.Tables(0).Rows.Count > 0 Then

            '    Pnl_data.Visible = True

            '    'ReportViewer1.LocalReport.ReportPath = "Rpt_Total_Application.rdlc"
            '    ReportViewer1.LocalReport.ReportPath = ".\Coomwise_summery.rdlc"

            '    Dim reportDSDetail As ReportDataSource
            '    reportDSDetail = New ReportDataSource("ds_commwise", ds_record.Tables(0))
            '    'reportDSDetail1 = New ReportDataSource("DS_Applcation_summary", ds.Tables(0))
            '    'reportDSDetail_grp = New ReportDataSource("DS_GroupSummary", ds_group.Tables(0))

            '    ReportViewer1.LocalReport.DataSources.Clear()
            '    ReportViewer1.LocalReport.DataSources.Add(reportDSDetail)
            '    'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail1)
            '    'ReportViewer1.LocalReport.DataSources.Add(reportDSDetail_grp)




            '    'Dim mimeType As String = "", encoding As String = "", extension As String = "", deviceInfo As String = ""
            '    'Dim streamids As String() = Nothing
            '    'Dim warnings As Microsoft.Reporting.WebForms.Warning() = Nothing
            '    'Dim format As String = "PDF"

            '    'deviceInfo = "<DeviceInfo><SimplePageHeaders> True </SimplePageHeaders></DeviceInfo>"
            '    'Dim bytes As Byte() = ReportViewer1.LocalReport.Render(format, deviceInfo, mimeType, encoding, extension, streamids, warnings)
            '    'Response.Clear()

            '    'If format = "PDF" Then
            '    '    Response.ContentType = "application/pdf"
            '    '    Response.AddHeader("Content-disposition", "filename=Report1.pdf")

            '    'End If

            '    'Response.OutputStream.Write(bytes, 0, bytes.Length)
            '    'Response.OutputStream.Flush()
            '    'Response.OutputStream.Close()
            '    'Response.Flush()
            '    'Response.Close()

            '    ReportViewer1.LocalReport.Refresh()
            'Else
            '    'Pnl_data.Visible = False
            '    ' ReportViewer1.Dispose()
            '    ReportViewer1.Reset()

            '    objdl.VBShowMess("No Record founds.")
            'End If
    End Sub

    Protected Sub DropDownList1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownList1.SelectedIndexChanged
        bind(schyr)
    End Sub

    Protected Sub ddl_apptype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_apptype.SelectedIndexChanged
        bind(schyr)
    End Sub

    Protected Sub ddl_course_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_course.SelectedIndexChanged
        bind(schyr)
    End Sub

    Protected Sub ddl_schyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_schyear.SelectedIndexChanged

        schyr = Convert.ToInt32(ddl_schyear.SelectedValue)
        bind(schyr)
        Session("schyear") = schyr
        ' ReportViewer1.LocalReport.Refresh()

    End Sub

    Protected Sub ddl_activeuser_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_activeuser.SelectedIndexChanged
        bind(schyr)
    End Sub
End Class