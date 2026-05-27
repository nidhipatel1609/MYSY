Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO


Imports Renci.SshNet
Imports System
Imports System.Xml.Serialization
Imports System.Xml.XmlReader
Imports System.Xml
Imports Renci.SshNet.Sftp
Public Class PFMS_Genarate_Batch_XML
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim ds, ds1, ds2 As New DataSet
    Dim userid, officeid, cid, a, b, c, retval As New Integer
    Dim SqlStr As String
    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function
    Protected Sub Page_init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Session("DesignationID") = 2058
        ' Session("DesignationID") = 1582
        Session("Designation") = "Help Desk Controller"
        Session("UserID") = 72
        Session("FullName") = "A J Desai"
        Session("UserName") = "Aashish"
        Session("Schyr") = 2017
        Session("UserID") = 2058
        Session("OfficeID") = 2058

        Dim myds As DataSet = New DataSet()
        Dim myTable As DataTable = New DataTable()
        myTable.Columns.Add("RoleID")



        Dim dr As DataRow = myTable.NewRow()
        dr("RoleID") = 236S
        Dim dr1 As DataRow = myTable.NewRow()
        dr1("RoleID") = 236
        myTable.Rows.Add(dr)
        myTable.Rows.Add(dr1)
        myTable.Rows(0)("RoleID") = 236
        myds.Tables.Add(myTable)
        Session("desdetail2") = myds
        Session("RoleID") = myds
        Session("Rolestr") = "236,231"
        Session("Designation") = "abc"
        Session("UserName") = "abc"
        Session("FullName") = "abc"
        Session("Schyr") = 2019
        Try
            'If Session("Rolestr") = Nothing Then
            '    Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
            '    Response.End()

            'End If
            'Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri
            'Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
            'Dim host As String = HttpContext.Current.Request.Url.Host
            ''  path = path.Replace("", "")
            'Dim rolestt As DataSet = objdl.get_role_access(path, Session("Rolestr"))
            'If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
            'Else
            '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            '    Response.End()

            'End If
            'If Session("Designation") = Nothing Or Session("Designation") = "" Then
            '    Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
            '    Response.End()

            'End If
        Catch ext As System.Threading.ThreadAbortException
        Catch ex As Exception
            Dim _errstck As String = ex.StackTrace.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            Dim _errMsg As String = ex.Message.ToString().Replace("'", "").Replace(",", "").Replace(".", "").Replace(vbCr, "").Replace(vbLf, "").Replace(":", "")
            ClientScript.RegisterStartupScript(GetType(String), "", "<script>alert('Please try Again:" + _errMsg + "');</script>")
            Dim UserID = Session("strid")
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

            bind_commi(ddl_commi)
            ddl_commi.Items.Insert(0, New ListItem("--Select Commissionarate--", -1))



        End If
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
            Dim UserID = Session("strid")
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
    Public Sub bind_commi(ByVal ddl As DropDownList)


        Dim sqlstr As String
        sqlstr = "A_get_comm_data"
        objdl.DDLFill(sqlstr, "CT_Name", "CT_DT", ddl)

        officeid = Convert.ToInt64(Session("OfficeID"))
        ' officeid = 69560


        ds2 = objdl.Get_commCode_by_SSOId(officeid)
        Session("cid") = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))

        ddl.SelectedValue = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))
        'ddl.Enabled = False


        cid = Convert.ToInt32(ds2.Tables(0).Rows(0)("CT_DT"))




        Panel_keybord.Visible = True

    End Sub
    Protected Sub btn_getdata_Click(sender As Object, e As EventArgs) Handles btn_getdata.Click


        bindbatchhistory()
    End Sub
    Protected Sub bindbatchhistory()

        Dim selectedValue As String = ddl_phase.SelectedValue
        Dim parts As String() = selectedValue.Split(" - ")
        Dim phaseId As String
        Dim renwid As Integer
        ' Check if parts contain at least one element and compare with a target phase_id
        If parts.Length > 0 Then


            phaseId = parts(0)
            renwid = parts(2)
        End If


        Panel2.Visible = True
        div_batchhistory.Visible = True
        GridView1.Visible = True

        ds1 = objdl.PFMS_Batch_histrory(ddl_commi.SelectedValue, phaseId, renwid)
        GridView1.DataSource = ds1.Tables(0)
        GridView1.DataBind()



    End Sub

    Public Sub viewbeni(ByVal sender As Object, ByVal e As EventArgs)


        Dim arg As String()
        ReDim arg(1)
        arg = CType(sender, LinkButton).CommandArgument.ToString().Split(";")
        Session("batchid") = Convert.ToInt32(arg(0))
        Session("phaseidbatch") = Convert.ToInt32(arg(1))
        Session("pagename") = "generate_batch xml"
        Response.Redirect("~/PFMS_Print_Batch_Generated_data.aspx")

    End Sub


    Public Sub Totalbeni(ByVal sender As Object, ByVal e As EventArgs)


        Dim arg As String()
        ReDim arg(1)
        arg = CType(sender, LinkButton).CommandArgument.ToString().Split(";")
        Session("batchid") = Convert.ToInt32(arg(0))
        Session("phaseidbatch") = Convert.ToInt32(arg(1))
        Session("pagename") = "generate_batch xml"
        Response.Redirect("~/PFMS_Total_benificary_batch_generated_Detail.aspx")

    End Sub
    Protected Sub ddl_commi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_commi.SelectedIndexChanged
        ds1 = objdl.select_phaseby_ctdt(ddl_commi.SelectedValue)

        ds1.Tables(0).Columns.Add("CombinedFieldValue", GetType(String), "phase_id + ' - ' + renid")



        ddl_phase.DataSource = ds1.Tables(0)

        ddl_phase.DataTextField = "phase_name"
        ddl_phase.DataValueField = "CombinedFieldValue"
        ddl_phase.DataBind()
    End Sub
    Protected Sub GridView1_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles GridView1.RowCommand

      

        Dim ds5 As DataSet

        ds5 = objdl.get_Docnumberbenificary()

        Dim ds6 As DataSet


        Session("docnumber") = Convert.ToInt32(ds5.Tables(0).Rows(0)("DocNumber"))




        If e.CommandName = "generatexml" Then


            Dim ds9 As DataSet

            Dim Index As Integer = Integer.Parse(e.CommandArgument.ToString())
            Dim selectedRow As GridViewRow = GridView1.Rows(Index)
            Session("batchid") = GridView1.DataKeys(selectedRow.RowIndex).Value.ToString()
            Session("batchid") = GridView1.Rows(Index).Cells(1).Text.ToString()
            Session("phaseidbatch") = GridView1.Rows(Index).Cells(2).Text.ToString()

            ds9 = objdl.PFMS_Chechk_Batch_XML_generatedOrnot(Session("batchid"))

            If ds9.Tables(0).Rows.Count > 0 Then

                objdl.VBShowMess("XML for this Batch is Already Generated")
            Else






             
                Session("batchid") = GridView1.DataKeys(selectedRow.RowIndex).Value.ToString()
                Session("batchid") = GridView1.Rows(Index).Cells(1).Text.ToString()
                Session("phaseidbatch") = GridView1.Rows(Index).Cells(2).Text.ToString()





                ds6 = objdl.Generate_Benificiary_Registration_xml(Session("docnumber"), Session("batchid"))
                Dim result As Integer
                result = ds6.Tables(0).Rows(0)("Result").ToString

                If (result = 0) Then
                    objdl.VBShowMess("XML for this Batch is Not Generated")

                Else

                    bindbatchhistory()

                    Session("downloadfilename") = GridView1.Rows(Index).Cells(8).Text.ToString()
                    Session("beniregifilename") = GridView1.Rows(Index).Cells(8).Text.ToString()
                    Dim ds7 As DataSet
                    Dim dsEntry As DataSet

                    ds7 = objdl.Download_Benificiary_xml(Session("batchid"), Session("downloadfilename"))

                    If ds7.Tables(0).Rows.Count > 0 Then


                        Dim path As String = ""
                        Dim pathBkp As String = ""
                        Dim message As String = ""



                        Dim _xmlDoc1 As New XmlDocument

                        Dim XMLString As String = ds7.Tables(0).Rows(0).Item("XmlDoc")
                        Dim FileName As String = ds7.Tables(0).Rows(0).Item("XmlFileName")
                        XMLString = "<?xml version=" + """1.0""" + " encoding=" + """utf-8""" + " standalone=" + """yes" + """?>" + XMLString
                        _xmlDoc1.LoadXml(XMLString)


                        Dim xml As New MemoryStream()
                        _xmlDoc1.Save(xml)

                        xml.Position = 0
                        _xmlDoc1.Load(xml)

                        Dim sftpp As SftpClient = New SftpClient("10.154.2.71", "shodh", "nic123")


                        'Dim _xmlDoc1 As New XmlDocument
                        '_xmlDoc1.Load(xml)



                        sftpp.Connect()
                        'files = Request.Files(xml)
                        'Dim fs As Stream = files.InputStream
                        'fs.Position = 0
                        'Request.InputStream.Position = 0

                        'FileName = FileName
                        'path = "PFMS\" & FileName
                        'fs = files.InputStream
                        xml.Position = 0

                        Request.InputStream.Position = 0

                        Dim fs As Stream = xml
                        sftpp.UploadFile(fs, "/BeneficiaryData/ToCPSMS/" & FileName, True, Nothing)

                        xml.Position = 0

                        Request.InputStream.Position = 0
                        'Dim filesBkp As HttpPostedFile = Request.Files(xml)
                        ''filesBkp = Request.Files(xml)
                        'Dim filesBkpize As Integer = filesBkp.ContentLength
                        'FileName = filesBkp.FileName
                        'pathBkp = "PFMS\" & filesBkp.FileName
                        Dim fsBkp As Stream = xml
                        sftpp.UploadFile(fsBkp, "/BeneficiaryDataBackup/ToCPSMS/" & FileName, True, Nothing)

                        fsBkp.Position = 0

                        'Request.InputStream.Position = 0
                        'Dim filesXML As HttpPostedFile = Request.Files(xml)
                        'Dim _xmlDoc As New XmlDocument
                        'filesXML = Request.Files(xml)
                        '_xmlDoc.Load(filesXML.InputStream)

                    End If
                    objdl.VBShowMess("XML for this Batch is Generated Sucessfully")
                    'Dim _xmlDoc1 As New XmlDocument


                    '_xmlDoc1 = GridView1.Rows(Index).Cells(13).Text.ToString()

                    'Session("xmlfile") = xml

                    'UploadXML()
                    'bindbatchhistory()



                End If
            End If

        End If
            If e.CommandName = "viewbeni" Then
                Dim Index As Integer = Integer.Parse(e.CommandArgument.ToString())
                Dim selectedRow As GridViewRow = GridView1.Rows(Index)
                Session("batchid") = GridView1.DataKeys(selectedRow.RowIndex).Value.ToString()
                Session("batchid") = GridView1.Rows(Index).Cells(1).Text.ToString()
                Session("phaseidbatch") = GridView1.Rows(Index).Cells(2).Text.ToString()
                Session("downloadfilename") = GridView1.Rows(Index).Cells(8).Text.ToString()

                Page.ClientScript.RegisterStartupScript(Me.[GetType](), "OpenWindow", "window.open('PFMS_BEnificiary_Registration_pdf.aspx','_newtab');", True)

                bindbatchhistory()






                'Page.ClientScript.RegisterStartupScript(Me.[GetType](), "OpenWindow", "window.open('Frm_scoresheetparameter_report.aspx','_newtab');", True)
                'Response.Redirect("~/Frm_scoresheetparameter_report.aspx")
            End If

            If e.CommandName = "downloadxml" Then
                Dim Index As Integer = Integer.Parse(e.CommandArgument.ToString())
                Dim selectedRow As GridViewRow = GridView1.Rows(Index)
                Session("batchid") = GridView1.DataKeys(selectedRow.RowIndex).Value.ToString()
                Session("batchid") = GridView1.Rows(Index).Cells(1).Text.ToString()
                Session("phaseidbatch") = GridView1.Rows(Index).Cells(2).Text.ToString()
                Session("downloadfilename") = GridView1.Rows(Index).Cells(8).Text.ToString()

                downloadxml()
                bindbatchhistory()






                'Page.ClientScript.RegisterStartupScript(Me.[GetType](), "OpenWindow", "window.open('Frm_scoresheetparameter_report.aspx','_newtab');", True)
                'Response.Redirect("~/Frm_scoresheetparameter_report.aspx")
            End If
            If e.CommandName = "Uploadxml" Then
                Dim Index As Integer = Integer.Parse(e.CommandArgument.ToString())
                Dim selectedRow As GridViewRow = GridView1.Rows(Index)
                Session("batchid") = GridView1.DataKeys(selectedRow.RowIndex).Value.ToString()
                Session("batchid") = GridView1.Rows(Index).Cells(1).Text.ToString()
                Session("phaseidbatch") = GridView1.Rows(Index).Cells(2).Text.ToString()
                Session("uploadfilename") = GridView1.Rows(Index).Cells(8).Text.ToString()

                UploadXML()
                bindbatchhistory()




                'Page.ClientScript.RegisterStartupScript(Me.[GetType](), "OpenWindow", "window.open('Frm_scoresheetparameter_report.aspx','_newtab');", True)
                'Response.Redirect("~/Frm_scoresheetparameter_report.aspx")
            End If









    End Sub

    Public Class ResponseFile
        Public Property ResponseFileName As String
        Public Property PreFix As String
        Public Property PostFix As Int32
    End Class


    Private Sub downloadxml()
        Dim ds7 As DataSet
        Dim dsEntry As DataSet
        ds7 = objdl.Download_Benificiary_xml(Session("batchid"), Session("downloadfilename"))

        If ds7.Tables(0).Rows.Count > 0 Then

            Dim xml As String = ds7.Tables(0).Rows(0).Item("XmlDoc")
            Dim FileName As String = ds7.Tables(0).Rows(0).Item("XmlFileName")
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
                    filenamesession = Session("uploadfilename").ToString()
                    Dim files As HttpPostedFile = Request.Files(i)
                    'files = Request.Files(i)
                    Dim filesize As Integer = files.ContentLength
                    If files.ContentLength > 0 Then
                        If (filenamesession = files.FileName) Then

                            Dim _xmlDoc1 As New XmlDocument
                            _xmlDoc1.Load(files.InputStream)



                            sftpp.Connect()
                            files = Request.Files(i)
                            Dim fs As Stream = files.InputStream
                            fs.Position = 0
                            Request.InputStream.Position = 0

                            filename = files.FileName
                            path = "PFMS\" & files.FileName
                            fs = files.InputStream
                            sftpp.UploadFile(fs, "/BeneficiaryData/ToCPSMS/" & filename, True, Nothing)

                            fs.Position = 0

                            Request.InputStream.Position = 0
                            Dim filesBkp As HttpPostedFile = Request.Files(i)
                            filesBkp = Request.Files(i)
                            Dim filesBkpize As Integer = filesBkp.ContentLength
                            filename = filesBkp.FileName
                            pathBkp = "PFMS\" & filesBkp.FileName
                            Dim fsBkp As Stream = filesBkp.InputStream
                            sftpp.UploadFile(fsBkp, "/BeneficiaryDataBackup/ToCPSMS/" & filename, True, Nothing)

                            fsBkp.Position = 0

                            Request.InputStream.Position = 0
                            Dim filesXML As HttpPostedFile = Request.Files(i)
                            Dim _xmlDoc As New XmlDocument
                            filesXML = Request.Files(i)
                            _xmlDoc.Load(filesXML.InputStream)





                            ds = objdl.PFMS_UpdateAccountVerificationReqXmlUploadStatus(Session("uploadfilename"))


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

    Protected Sub GridView1_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridView1.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim mytotsale As Label = CType(e.Row.FindControl("lbl_generatexml"), Label)
            Dim buttongen As Button = CType(e.Row.FindControl("btn_geneatexml"), Button)
           
          

            If mytotsale IsNot Nothing Then
                If mytotsale.Text = "" Then
                    buttongen.Visible = True
                Else
                    buttongen.Visible = False
                    mytotsale.Visible = True

                End If

            End If
        End If




    End Sub
End Class