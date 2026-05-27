Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO


Imports Renci.SshNet
Imports System
Imports System.Xml.Serialization
Imports System.Xml.XmlReader
Imports System.Xml

Public Class Bill_details
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1, ds2 As New DataSet
    Dim userid, officeid, cid, a, b, c, retval As New Integer
    Dim SqlStr As String


  

    Dim provider As System.Globalization.CultureInfo = New System.Globalization.CultureInfo("en-GB")
    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function

    Private Function SurroundingSub(ByVal s As String) As String

        Dim searchString As String = "\Yuva\"
        Dim startIndex As Integer = s.IndexOf(searchString)
        'searchString = "</" & searchString.Substring(1)
        'Dim endIndex As Integer = s.IndexOf(searchString)
        startIndex = startIndex + 6
        Dim substring As String = s.Substring(startIndex, s.Length - startIndex)
        Return substring
    End Function


    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        'Session("DesignationID") = 2058
        '' Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"
        'Session("Schyr") = 2017
        'Session("UserID") = 2058
        'Session("OfficeID") = 2058

        'Dim myds As DataSet = New DataSet()
        'Dim myTable As DataTable = New DataTable()
        'myTable.Columns.Add("RoleID")



        'Dim dr As DataRow = myTable.NewRow()
        'dr("RoleID") = 236S
        'Dim dr1 As DataRow = myTable.NewRow()
        'dr1("RoleID") = 236
        'myTable.Rows.Add(dr)
        'myTable.Rows.Add(dr1)
        'myTable.Rows(0)("RoleID") = 236
        'myds.Tables.Add(myTable)
        'Session("desdetail2") = myds
        'Session("RoleID") = myds
        'Session("Rolestr") = "236,231"
        'Session("Designation") = "abc"
        'Session("UserName") = "abc"
        'Session("FullName") = "abc"
        'Session("Schyr") = 2019
        Try
            If Session("Rolestr") = Nothing Then
                Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
                Response.End()

            End If
            Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
            Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            Dim host As String = HttpContext.Current.Request.Url.Host
            '  path = path.Replace("", "")
            Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))
            'If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
            'Else
            '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            '    Response.End()

            'End If
            If Session("Designation") = Nothing Or Session("Designation") = "" Then
                Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
                Response.End()

            End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            bind_reportyear(ddl_schyear)
            bind_commi(ddl_commi)
            ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))



        End If
    End Sub


    Public Sub bind_commi(ByVal ddl As DropDownList)
        Try

            Dim sqlstr As String
            sqlstr = "A_get_comm_data"
            objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)

            officeid = Convert.ToInt64(Session("OfficeID"))
            'officeid = 69560


            ds2 = objdl.Get_commCode_by_SSOId(officeid)
            Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))

            ddl.SelectedValue = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
            'ddl.Enabled = False


            'cid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
            cid = ddl_commi.SelectedValue







        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub
    Public Sub bind_reportyear(ByVal ddl As DropDownList)

        Try

            SqlStr = "A_Get_Schyr_report"

            objdl.GetYear(SqlStr, "year1", "id", ddl)

        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub


    Protected Sub bindsso()

        '  a = Convert.ToInt32(ds1.Tables(1).Rows(0)("Column1").ToString)
        '  b = Convert.ToInt32(ds1.Tables(2).Rows(0)("Column1").ToString)
        '  c = a + b
        '  lbl_ver.Text = a.ToString + "/" + c.ToString
        '  lbl_rec.Text = b.ToString + "/" + c.ToString
        '  Panel_keybord.Visible = True
        '  lbl_phase.Text = ds1.Tables(4).Rows(0)("name").ToString + "_Phase_" + ds1.Tables(3).Rows(0)("comm").ToString

    End Sub


   

    Protected Sub bindgrd()
        Try
           

            ds1 = objdl.get_bill_details(ddl_commi.SelectedValue, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))
            GVphase.DataSource = ds1.Tables(0)
            GVphase.DataBind()
                divDocVerification.Visible = True
                div_btn.Visible = True
           

            'If GVDocumentphase.Rows.Count < 1 Then
            '    objdl.VBShowMess("Phase is empty.")
            '    divDocVerification.Visible = False
            '    div_btn.Visible = False
            'Else
            '    divDocVerification.Visible = True
            '    div_btn.Visible = True
            'End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("UserID")
            Dim PageName = Path.GetFileName(Request.Path)
            Dim MethodName = System.Reflection.MethodBase.GetCurrentMethod().Name
            Dim Msg1 = _errMsg
            Dim EntryByIP_Address = Request.UserHostAddress
            Dim EntryByMAC_Address = getMacAddress()
            objdl.fnINSERT_CodeErrorMsg(UserID, PageName, MethodName, Msg1, EntryByIP_Address, EntryByMAC_Address, _errstck)
            Session("Generr") = _errMsg
            Response.Redirect("./GenericErrorsPage.aspx")

        Finally
            'Dim conn As New SqlConnection
            'If Content.State = ConnectionState.Open Then
            '    conn.Close()
            'End If
            'GC.Collect()
        End Try
    End Sub

    Protected Sub btn_new_Click(sender As Object, e As EventArgs) Handles btn_new.Click
        bindgrd()
    End Sub

    Protected Sub GVphase_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles GVphase.RowCommand


        Dim ds5 As DataSet
        ds5 = objdl.get_Docnumber()

        Dim ds6 As DataSet


        Session("docnumber") = Convert.ToInt32(ds5.Tables(0).Rows(0)("DocNumber"))



        If e.CommandName = "generatexml" Then
            Dim Index As Integer = Integer.Parse(e.CommandArgument.ToString())
            Dim selectedRow As GridViewRow = GVphase.Rows(Index)
            Session("billid") = GVphase.DataKeys(selectedRow.RowIndex).Value.ToString()
            Session("billno") = GVphase.Rows(Index).Cells(1).Text.ToString()
            Session("Studmobile") = GVphase.Rows(Index).Cells(3).Text.ToString()
            Session("Totalamount") = GVphase.Rows(Index).Cells(5).Text.ToString()


            '' ds6 = objdl.eupi_PushPaymentData("OR10", "6604", "Y", DateTime.Parse("20-01-2023", provider), DateTime.Parse("20-01-2025", provider), Session("billno"), Session("Totalamount"))

            ds = objdl.Generate_payment_xml(Session("docnumber"), Session("billno"))

            'Page.ClientScript.RegisterStartupScript(Me.[GetType](), "OpenWindow", "window.open('Frm_scoresheetparameter_report.aspx','_newtab');", True)
            'Response.Redirect("~/Frm_scoresheetparameter_report.aspx")
        End If


        If e.CommandName = "downloadxml" Then
            Dim Index As Integer = Integer.Parse(e.CommandArgument.ToString())
            Dim selectedRow As GridViewRow = GVphase.Rows(Index)
            Session("billid") = GVphase.DataKeys(selectedRow.RowIndex).Value.ToString()
            Session("billno") = GVphase.Rows(Index).Cells(1).Text.ToString()
            Session("Studmobile") = GVphase.Rows(Index).Cells(3).Text.ToString()
            Session("Totalamount") = GVphase.Rows(Index).Cells(5).Text.ToString()

            downloadxml()
            bindgrd()


 

       

            'Page.ClientScript.RegisterStartupScript(Me.[GetType](), "OpenWindow", "window.open('Frm_scoresheetparameter_report.aspx','_newtab');", True)
            'Response.Redirect("~/Frm_scoresheetparameter_report.aspx")
        End If


        If e.CommandName = "Uploadxml" Then
            bindgrd()
            Dim Index As Integer = Integer.Parse(e.CommandArgument.ToString())
            Dim selectedRow As GridViewRow = GVphase.Rows(Index)
            Session("billid") = GVphase.DataKeys(selectedRow.RowIndex).Value.ToString()
            Session("billno") = GVphase.Rows(Index).Cells(1).Text.ToString()
            Session("Studmobile") = GVphase.Rows(Index).Cells(3).Text.ToString()
            Session("Totalamount") = GVphase.Rows(Index).Cells(5).Text.ToString()
            Session("filename") = GVphase.Rows(Index).Cells(7).Text.ToString()
            UploadXML()





            'Page.ClientScript.RegisterStartupScript(Me.[GetType](), "OpenWindow", "window.open('Frm_scoresheetparameter_report.aspx','_newtab');", True)
            'Response.Redirect("~/Frm_scoresheetparameter_report.aspx")
        End If




    End Sub


    Private Sub downloadxml()
        Dim ds7 As DataSet
        Dim dsEntry As DataSet
        ds7 = objdl.XML_Download_DIG_Payment_Upload_PAKY(Session("billno"))

        If ds7.Tables(0).Rows.Count > 0 Then

            Dim xml As String = ds7.Tables(0).Rows(0).Item("XML")
            Dim FileName As String = ds7.Tables(0).Rows(0).Item("ReqFileName")
            xml = "<?xml version=" + """1.0""" + " encoding=" + """utf-8""" + " standalone=" + """yes" + """?>" + xml
            HttpContext.Current.Response.Buffer = True
            HttpContext.Current.Response.Clear()
            HttpContext.Current.Response.ContentType = "application/xml"
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=" + FileName)
            HttpContext.Current.Response.Write(xml)
            HttpContext.Current.Response.Flush()
            HttpContext.Current.Response.End()


        End If

    End Sub



    Private Sub UploadXML()

        Dim filename As String = ""
        Dim path As String = ""
        Dim pathBkp As String = ""
        Dim message As String = ""

        For i As Integer = 0 To Request.Files.Count - 1

            Dim sftpp As SftpClient = New SftpClient("10.154.2.71", "shodh", "nic123")
            ' Dim sftpp As SftpClient = New SftpClient("10.154.2.189", "admin", "nic@123")
            Try
                Try

                    Dim filenamesession As String
                    filenamesession = Session("filename").ToString()
                    Dim files As HttpPostedFile = Request.Files(i)
                    'files = Request.Files(i)
                    Dim filesize As Integer = files.ContentLength
                    If files.ContentLength > 0 Then
                        If (filenamesession = files.FileName) Then

                            Dim _xmlDoc1 As New XmlDocument
                            _xmlDoc1.Load(files.InputStream)

                            If (_xmlDoc1.DocumentElement.LastChild.Name <> "Signature") Then
                                ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Please upload only Digital Signed File..')</script>")
                                Return
                            End If

                            sftpp.Connect()
                            files = Request.Files(i)
                            Dim fs As Stream = files.InputStream
                            fs.Position = 0
                            Request.InputStream.Position = 0

                            filename = files.FileName
                            path = "PFMS\" & files.FileName
                            fs = files.InputStream
                            sftpp.UploadFile(fs, "/PaymentData/ToCPSMS/" & filename, True, Nothing)

                            fs.Position = 0

                            Request.InputStream.Position = 0
                            Dim filesBkp As HttpPostedFile = Request.Files(i)
                            filesBkp = Request.Files(i)
                            Dim filesBkpize As Integer = filesBkp.ContentLength
                            filename = filesBkp.FileName
                            pathBkp = "PFMS\" & filesBkp.FileName
                            Dim fsBkp As Stream = filesBkp.InputStream
                            sftpp.UploadFile(fsBkp, "/PaymentDataBackup/ToCPSMS/" & filename, True, Nothing)

                            fsBkp.Position = 0

                            Request.InputStream.Position = 0
                            Dim filesXML As HttpPostedFile = Request.Files(i)
                            Dim _xmlDoc As New XmlDocument
                            filesXML = Request.Files(i)
                            _xmlDoc.Load(filesXML.InputStream)





                            ds = objdl.XML_Download_DIG_Payment_SFTPFileUpload_PAKY(Session("billno"), _xmlDoc.InnerXml.ToString(), filename)


                            ' ''Save to database
                            _xmlDoc = Nothing
                            _xmlDoc1 = Nothing

                            message = "true"
                        Else
                            ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Invalid File Name')</script>")
                        End If
                    End If

                Catch ex As Exception
                    message = ex.Message
                    Throw ex
                Finally


                    sftpp.Disconnect()
                    'test.Delete()
                End Try

            Catch ex As Exception
                message = ex.Message
                Throw ex
            End Try

        Next
        'BindData()
        ' Return json(message, jsonrequestbehavior.allowget)

    End Sub


End Class