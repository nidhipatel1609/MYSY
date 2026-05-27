Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms
Imports System.IO
Imports CMScholarship.SSO_WebService

Public Class Rpt_active_user_list
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim SqlStr As String
    Dim schyr As Integer
    Dim objAdminService As New SSO_WebService.SSOService
    Private Sub Rpt_Total_count_Application_Init(sender As Object, e As System.EventArgs) Handles Me.Init

        'Session("Designation") = "ha"
        'Session("DesignationID") = 1582

        'Session("DesignationID") = 2058
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017

        'Dim myds As DataSet = New DataSet()
        'Dim myTable As DataTable = New DataTable()
        'myTable.Columns.Add("RoleID")
        'Dim dr As DataRow = myTable.NewRow()
        'dr("RoleID") = 231
        'Dim dr1 As DataRow = myTable.NewRow()
        'dr1("RoleID") = 236
        'myTable.Rows.Add(dr)
        'myTable.Rows.Add(dr1)
        'myTable.Rows(0)("RoleID") = 231
        'myds.Tables.Add(myTable)
        'Session("desdetail2") = myds
        'Session("RoleID") = myds
        'Session("Rolestr") = "236,231"
        'Session("Designation") = "abc"
        'Session("UserName") = "abc"
        'Session("FullName") = "abc"
        'Session("Schyr") = 2019


        If Session("Rolestr") = Nothing Then
            Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
            Response.End()

        End If
        Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
        Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
        Dim host As String = HttpContext.Current.Request.Url.Host
        '  path = path.Replace("", "")
        Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))
        If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
        Else
            Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            Response.End()

        End If
        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            Response.End()

        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If IsPostBack = False Then


            AddHandler ReportViewer1.Drillthrough, AddressOf ReportViewer1_Drillthrough
            Session("schyear") = schyr
            bind(schyr)
        End If
        ' lbl_count.Text = "No. of Times Site Visited:. " & Application("logsitecounte").ToString()
    End Sub



    Public Sub bind(ByVal schyr As Integer)
        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ZoomMode = Microsoft.Reporting.WebForms.ZoomMode.PageWidth
        ReportViewer1.SizeToReportContent = True
        ReportViewer1.ShowRefreshButton = True
        ReportViewer1.ShowToolBar = True
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        Dim obj As New DBmanager
        Dim ds_record As DataSet
        Dim res As Integer



        ds_record = objAdminService.getUsersByApplication(127, Session("LiveTokan").ToString)






        'ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Rpt_CategoryWise_Total")
        'ds_group = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Total_GroupWise_count")
        If ds_record.Tables(0).Rows.Count > 0 Then

            Pnl_data.Visible = True

            'ReportViewer1.LocalReport.ReportPath = "Rpt_Total_Application.rdlc"
            ReportViewer1.LocalReport.ReportPath = ".\rpt_active_user_list.rdlc"


            Dim encrDecrpOBJ As New Nic.Security.EncryptDecrypt("nicadmsso")
            Dim Fld As String = Nothing
            Dim Tbl As String = Nothing
            Dim Cnd As String = Nothing
            Fld = encrDecrpOBJ.Encrypt("distinct UserProfile.UserID,User_Name,Email,Mob,First_Name+' '+Middle_Name+' '+Last_Name as FullName,Office_Eng,Designation_Eng,RoleID,officedefi")
            Tbl = encrDecrpOBJ.Encrypt("UserProfile INNER JOIN APP_Roles ON UserProfile.AppID=APP_Roles.AppId INNER JOIN User_AppRole ON  App_Roles.RID=User_AppRole.RoleID and  UserProfile.UserID=User_AppRole.UserID")
            Cnd = encrDecrpOBJ.Encrypt(" UserProfile.AppID ='127' and Status=1")
            '                Cnd = encrDecrpOBJ.Encrypt("ODID='" + ddlOfficeCategory.SelectedValue.ToString() + "' and DesiID='" + ddlDesignation.SelectedValue.ToString() + "' and AppID in (" + ConfigurationManager.AppSettings["appid"].ToString() + "," + ConfigurationManager.AppSettings["appid"].ToString() + ") and Status=1");
            Dim objadminservice As New SSOService()
            Dim ds As New DataSet()
            ds = objadminservice.getMData(Fld, Tbl, Cnd, Session("LiveTokan").ToString)

            'Dim Fld1 As String = Nothing
            'Dim Tbl1 As String = Nothing
            'Dim Cnd1 As String = Nothing
            'Fld1 = encrDecrpOBJ.Encrypt("distinct UserProfile.UserID as userid,First_Name+' '+Middle_Name+' '+Last_Name+' '+Office_Eng as Full_name")
            'Tbl1 = encrDecrpOBJ.Encrypt("UserProfile INNER JOIN APP_Roles ON UserProfile.AppID=APP_Roles.AppId INNER JOIN User_AppRole ON  App_Roles.RID=User_AppRole.RoleID and  UserProfile.UserID=User_AppRole.UserID")
            'Cnd1 = encrDecrpOBJ.Encrypt(" UserProfile.AppID ='127' and Status=1")
            ''                Cnd = encrDecrpOBJ.Encrypt("ODID='" + ddlOfficeCategory.SelectedValue.ToString() + "' and DesiID='" + ddlDesignation.SelectedValue.ToString() + "' and AppID in (" + ConfigurationManager.AppSettings["appid"].ToString() + "," + ConfigurationManager.AppSettings["appid"].ToString() + ") and Status=1");

            'Dim ds1 As New DataSet()
            'ds1 = objadminservice.getMData(Fld1, Tbl1, Cnd1, Session("LiveTokan").ToString)




            'res = objdl.A_set_active_HC(ds1.Tables(0))

            Dim reportDSDetail As ReportDataSource
            reportDSDetail = New ReportDataSource("ds_active_user", ds.Tables(0))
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
    End Sub

    'Private Sub ReportViewer1_Drillthrough(sender As Object, e As Microsoft.Reporting.WebForms.DrillthroughEventArgs) Handles ReportViewer1.Drillthrough


    '     ReportViewer1.LocalReport.EnableHyperlinks = True
    '    Dim obj As DBmanager = New DBmanager

    '    Dim localReport As LocalReport = DirectCast(e.Report, LocalReport)

    '    Dim reportDSDetail As New ReportDataSource
    '    Dim reportDSDetail1 As New ReportDataSource

    '    Dim objr1 As ReportParameterInfoCollection = localReport.GetParameters()




    '    Dim Sqlparam(3) As SqlParameter
    '    Dim ds As New DataSet()

    '    Sqlparam(0) = New SqlParameter("@comm", objr1.Item(0).Values(0).ToString())
    '    Sqlparam(1) = New SqlParameter("@UniCode", objr1.Item(1).Values(0).ToString())
    '    Sqlparam(2) = New SqlParameter("@InstCode", objr1.Item(2).Values(0).ToString())
    '    Sqlparam(3) = New SqlParameter("@course", objr1.Item(3).Values(0).ToString())


    '    ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "A_get_stu_com_Uni_Inst_Course_Summary", Sqlparam)
    '    reportDSDetail = New ReportDataSource("ds_stu", ds.Tables(0))



    '    localReport.DataSources.Add(reportDSDetail)
    '    localReport.Refresh()
    'End Sub

    Protected Sub ReportViewer1_Drillthrough(sender As Object, e As Microsoft.Reporting.WebForms.DrillthroughEventArgs) Handles ReportViewer1.Drillthrough
        Dim obj As DBmanager = New DBmanager
        Dim localReport As LocalReport = DirectCast(e.Report, LocalReport)
        Dim objr As ReportParameterInfoCollection
        Dim ds, DsUser2 As New DataSet()
        Dim reportDSDetail As ReportDataSource
        Dim uid As Integer

        schyr = Session("schyear")
        Dim DrillThroughValues As ReportParameterInfoCollection = e.Report.GetParameters()
        'Dim parameterName As Type = Type.GetType(DrillThroughValues(1).Values(0).ToString())


        'For Each d As ReportParameterInfo In DrillThroughValues
        '    str = d.Values(0).ToString().Trim()




        'Next
        'If DrillThroughValues.Count = "4" Then


        'objr = e.Report.GetParameters()
        objr = localReport.GetParameters()
        uid = Convert.ToInt32(objr.Item(0).Values(0).ToString())

        DsUser2 = objAdminService.getUserAppRole(uid, 127, Session("LiveTokan").ToString)
        reportDSDetail = New ReportDataSource("ds_user_role", DsUser2.Tables(0))
        localReport.DataSources.Add(reportDSDetail)
        'Else
        'objr = localReport.GetParameters()
        'Dim Sqlparam(1) As SqlParameter
        'Try

        '    Sqlparam(0) = New SqlParameter("@Title", objr.Item(0).Values(0).ToString())
        '    Sqlparam(1) = New SqlParameter("@group ", objr.Item(1).Values(0).ToString())
        '    ds = obj.ExecuteDataSet(CommandType.StoredProcedure, "Y_Total_GroupWise_count_sub", Sqlparam)
        '    reportDSDetail = New ReportDataSource("DataSet1", ds.Tables(0))
        '    localReport.DataSources.Add(reportDSDetail)
        'Catch ex As Exception
        '    objdl.VBShowMess("NullReferenceException: " & ex.Message)

        'End Try









        '' Pnl_data.Visible = True


        'End If
    End Sub


End Class