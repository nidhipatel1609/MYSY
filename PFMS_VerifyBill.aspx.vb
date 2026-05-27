Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO


Imports Renci.SshNet
Imports System
Imports System.Xml.Serialization
Imports System.Xml.XmlReader
Imports System.Xml


Public Class PFMS_VerifyBill
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB
    Dim objent As New Registration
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
    Public Sub bind_commi(ByVal ddl As DropDownList)
        Try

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


            'ds1 = objdl.get_phase_for_commi(cid, rbl_app.SelectedValue, Convert.ToInt32(ddl_schyear.SelectedValue), Convert.ToInt32(ddl_ren.SelectedValue))





            'ddl_phase.DataSource = ds1.Tables(0)

            'ddl_phase.DataTextField = "phase_name"
            'ddl_phase.DataValueField = "phase_id"
            'ddl_phase.DataBind()
           
            Panel_keybord.Visible = True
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



    Protected Sub GVphase_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles GVphase.RowCommand


   


        If e.CommandName = "generatexml" Then



            Dim ds5 As DataSet
            ds5 = objdl.get_Docnumber()

            Dim ds6 As DataSet


            Session("docnumber") = Convert.ToInt32(ds5.Tables(0).Rows(0)("DocNumber"))



           



                Dim Index As Integer = Integer.Parse(e.CommandArgument.ToString())
                Dim selectedRow As GridViewRow = GVphase.Rows(Index)
                Session("billid") = GVphase.DataKeys(selectedRow.RowIndex).Value.ToString()
            Session("billno") = GVphase.Rows(Index).Cells(1).Text.ToString()

            Dim cell5Control As LinkButton = selectedRow.Cells(5).FindControl("tot_attend_upload")
            Session("Toatlstu") = cell5Control.Text
            Session("Totalamount") = GVphase.Rows(Index).Cells(6).Text.ToString()
            Session("Billdescription") = GVphase.Rows(Index).Cells(4).Text.ToString()




            Dim ds9 As DataSet


            ds9 = objdl.PFMS_Chechk_Bill_XML_generatedOrnot(Session("billid"))

            If ds9.Tables(0).Rows.Count > 0 Then

                objdl.VBShowMess("XML for this Bill is Already Generated")
            Else





                ds6 = objdl.PFMS_GetPaymentData(Session("billid"), Session("Toatlstu"), Session("Totalamount"), Session("docnumber"), Session("Billdescription"))


                Dim result As Integer
                result = ds6.Tables(0).Rows(0)("Result").ToString

                If (result = 0) Then
                    objdl.VBShowMess("XML for this Bill is Not Generated")

                Else

                    bindbatchhistory()
                    objdl.VBShowMess("XML for this Bill is Generated Sucessfully")
                    Session("billfilename") = GVphase.Rows(Index).Cells(8).Text.ToString()

                End If
                bindbatchhistory()
            End If
        End If


        If e.CommandName = "downloadxml" Then
            Dim Index As Integer = Integer.Parse(e.CommandArgument.ToString())
            Dim selectedRow As GridViewRow = GVphase.Rows(Index)
            Session("billid") = GVphase.DataKeys(selectedRow.RowIndex).Value.ToString()
            Session("billno") = GVphase.Rows(Index).Cells(1).Text.ToString()
            Dim cell5Control As LinkButton = selectedRow.Cells(5).FindControl("tot_attend_upload")
            Session("Toatlstu") = cell5Control.Text
            Session("Totalamount") = GVphase.Rows(Index).Cells(6).Text.ToString()
            Session("billfilename") = GVphase.Rows(Index).Cells(9).Text.ToString()
            Session("Billdescription") = GVphase.Rows(Index).Cells(4).Text.ToString()


            downloadxml()


            bindbatchhistory()

        End If

        If e.CommandName = "Uploadxml" Then
            Dim Index As Integer = Integer.Parse(e.CommandArgument.ToString())
            Dim selectedRow As GridViewRow = GVphase.Rows(Index)
            Session("billid") = GVphase.DataKeys(selectedRow.RowIndex).Value.ToString()
            Session("billno") = GVphase.Rows(Index).Cells(1).Text.ToString()
            Dim cell5Control As LinkButton = selectedRow.Cells(5).FindControl("tot_attend_upload")
            Session("Toatlstu") = cell5Control.Text
            Session("Totalamount") = GVphase.Rows(Index).Cells(6).Text.ToString()
            Session("billfilename") = GVphase.Rows(Index).Cells(9).Text.ToString()
            Session("Billdescription") = GVphase.Rows(Index).Cells(3).Text.ToString()

            UploadXML()


            bindbatchhistory()

        End If




    End Sub


    Public Sub Totalbeni(ByVal sender As Object, ByVal e As EventArgs)


        Dim arg As String()
        ReDim arg(1)
        arg = CType(sender, LinkButton).CommandArgument.ToString().Split(";")
        Session("billid") = Convert.ToInt32(arg(0))
        Session("phaseidbill") = Convert.ToInt32(arg(1))
        Session("Status") = "ALL"

        Session("pagename") = "Verifiy_bill"

        Response.Redirect("~/PFMS_Total_benificary_bill_generated_Detail.aspx")

    End Sub



    Public Sub TotalAccp(ByVal sender As Object, ByVal e As EventArgs)


        Dim arg As String()
        ReDim arg(1)
        arg = CType(sender, LinkButton).CommandArgument.ToString().Split(";")
        Session("billid") = Convert.ToInt32(arg(0))
        Session("phaseidbill") = Convert.ToInt32(arg(1))
        Session("Status") = "ACCP"

        Session("pagename") = "Verifiy_bill"

        Response.Redirect("~/PFMS_Total_benificary_bill_generated_Detail.aspx")

    End Sub


    Public Sub TotalRJCT(ByVal sender As Object, ByVal e As EventArgs)


        Dim arg As String()
        ReDim arg(1)
        arg = CType(sender, LinkButton).CommandArgument.ToString().Split(";")
        Session("billid") = Convert.ToInt32(arg(0))
        Session("phaseidbill") = Convert.ToInt32(arg(1))
        Session("Status") = "RJCT"

        Session("pagename") = "Verifiy_bill"

        Response.Redirect("~/PFMS_Total_benificary_bill_generated_Detail.aspx")

    End Sub




    Public Sub TotalPend(ByVal sender As Object, ByVal e As EventArgs)


        Dim arg As String()
        ReDim arg(1)
        arg = CType(sender, LinkButton).CommandArgument.ToString().Split(";")
        Session("billid") = Convert.ToInt32(arg(0))
        Session("phaseidbill") = Convert.ToInt32(arg(1))
        Session("Status") = DBNull.Value

        Session("pagename") = "Verifiy_bill"
        div_bill.Visible = True
        div_batchhistory.Visible = False
        Response.Redirect("~/PFMS_Total_benificary_bill_generated_Detail.aspx")

    End Sub

    Protected Sub bindbatchhistory()



        Panel2.Visible = True
        div_batchhistory.Visible = True
        GVphase.Visible = True

        ds1 = objdl.PFMS_payment_Reqlxml_detail(ddl_commi.SelectedValue, ddl_phase.SelectedValue)
        GVphase.DataSource = ds1.Tables(0)
        GVphase.DataBind()



    End Sub

   

    

    Protected Sub btn_getdata_Click(sender As Object, e As EventArgs) Handles btn_getdata.Click
        bindbatchhistory()
    End Sub

    Protected Sub ddl_commi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_commi.SelectedIndexChanged
        ds1 = objdl.select_phaseby_ctdt(ddl_commi.SelectedValue)





        ddl_phase.DataSource = ds1.Tables(0)

        ddl_phase.DataTextField = "phase_name"
        ddl_phase.DataValueField = "phase_id"
        ddl_phase.DataBind()
    End Sub
    Private Sub downloadxml()
        Dim ds7 As DataSet
        Dim dsEntry As DataSet
        ds7 = objdl.Download_payment_xml(Session("billno"), Session("billfilename"))

        If ds7.Tables(0).Rows.Count > 0 Then

            Dim xml As String = ds7.Tables(0).Rows(0).Item("XmlDoc")
            Dim FileName As String = ds7.Tables(0).Rows(0).Item("XmlFileName")
            xml = "<?xml version=" + """1.0""" + " encoding=" + """utf-8""" + " standalone=" + """yes" + """?>" + xml


            Dim FileName1 As String = FileName.Replace(".", "_UN.")
            HttpContext.Current.Response.Buffer = True
            HttpContext.Current.Response.Clear()
            HttpContext.Current.Response.ContentType = "application/xml"
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=" + FileName1)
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
                    filenamesession = Session("billfilename").ToString()
                    Dim files As HttpPostedFile = Request.Files(i)
                    'files = Request.Files(i)
                    Dim filesize As Integer = files.ContentLength
                    Dim FILE_EXT As String = ""
                    FILE_EXT = System.IO.Path.GetExtension(files.FileName)
                    If files.ContentLength > 0 Then
                        If (filenamesession = files.FileName) Then

                            Dim _xmlDoc1 As New XmlDocument
                            _xmlDoc1.Load(files.InputStream)

                            If (_xmlDoc1.DocumentElement.LastChild.Name <> "Signature") Then
                                ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('Please upload only Digital Signed File..')</script>")
                                Return
                            End If

                            If (FILE_EXT.ToLower() <> ".xml") Then


                                ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<Script>alert('Please upload Document in xml format.')</Script>")
                                Return
                            End If

                            
                              
                            If (filenamesession.ToUpper() = Convert.ToString(files.FileName).ToUpper()) Then

                                'Dim _xmlDoc2 As XmlDocument = New XmlDocument()
                                '_xmlDoc2.Load(files.InputStream)
                                Dim MsgIdNodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("MsgId")
                                Dim MsgId As String = (MsgIdNodes(0)).InnerText
                                Dim NbOfTxsNodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("NbOfTxs")
                                Dim NbOfTxs As String = (NbOfTxsNodes(0)).InnerText
                                Dim CtrlSumNodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("CtrlSum")
                                Dim CtrlSum As String = (CtrlSumNodes(0)).InnerText
                                Dim SchmeCdNodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("SchmeCd")
                                Dim SchmeCd As String = (SchmeCdNodes(0)).InnerText

                                Dim dt As DataTable = New DataTable()
                                dt.Columns.Add("PFMS_Ben_Request_Id_PrTry_Id")
                                dt.Columns.Add("Bank_Account_Number_BBan")
                                dt.Columns.Add("Bank_Name_BICFI")
                                dt.Columns.Add("Branch_Id_BrnchId")
                                dt.Columns.Add("Total_Payment_Amount")
                                dt.Columns.Add("Beni_Code_CPSMSId")
                                dt.Columns.Add("Beneficiary_Name")
                                dt.Columns.Add("scheme_code")

                                Dim EndToEndIdNodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("EndToEndId")
                                Dim BBANNodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("BBAN")
                                Dim BICFINodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("BICFI")
                                Dim BrnchIdNodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("BrnchId")
                                Dim InstdAmtNodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("InstdAmt")
                                Dim CPSMSIdNodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("CPSMSId")
                                Dim BeneficiaryNameNodes As XmlNodeList = _xmlDoc1.GetElementsByTagName("Nm")
                                Dim schemecode As XmlNodeList = _xmlDoc1.GetElementsByTagName("SchmeCd")

                                For index As Integer = 0 To EndToEndIdNodes.Count - 1
                                    Dim drow As DataRow = dt.NewRow()
                                    drow("PFMS_Ben_Request_Id_PrTry_Id") = EndToEndIdNodes(index).InnerText
                                    drow("Bank_Account_Number_BBan") = BBANNodes(index).InnerText
                                    drow("Bank_Name_BICFI") = BICFINodes(index).InnerText
                                    drow("Branch_Id_BrnchId") = BrnchIdNodes(index).InnerText
                                    drow("Total_Payment_Amount") = InstdAmtNodes(index + index).InnerText
                                    drow("Beni_Code_CPSMSId") = CPSMSIdNodes(index).InnerText
                                    drow("Beneficiary_Name") = BeneficiaryNameNodes(index + 2).InnerText
                                    drow("scheme_code") = schemecode(index).InnerText
                                    dt.Rows.Add(drow)
                                Next
   

                                objent.MsgId = Convert.ToString(MsgId) & ".xml"
                                objent.NbOfTxs = Convert.ToInt32(NbOfTxs)
                                objent.CtrlSum = Convert.ToDouble(CtrlSum)
                                objent.UserID = Convert.ToInt64(Session("UserID"))
                                objent.OfficeID = Convert.ToInt64(Session("OfficeID"))

                                objent.DesigID = Convert.ToInt32(Session("DesignationID"))
                                objent.SchmeCd = SchmeCd
                                objent.IPAddress = Request.UserHostAddress
                                objent.MACAddress = Request.UserHostName
                                objent.BankAccountDetailsDataTable = dt


                                Dim ds8 As DataSet
                                ds8 = objdl.PFMS_PYMT_Check_BillXmlData(objent.MsgId, objent.NbOfTxs, objent.CtrlSum, objent.SchmeCd, objent.UserID, objent.OfficeID,
                                      objent.IPAddress, objent.MACAddress, objent.DesigID, objent.BankAccountDetailsDataTable)



                                If (ds8.Tables.Count > 0 And ds8.Tables(0).Rows.Count > 0) Then



                                    retval = Convert.ToInt32(ds8.Tables(0).Rows(0)("RetVal"))

                                    If (retval < 0) Then

                                        Dim msg As String = Convert.ToString(ds8.Tables(0).Rows(0)("Msg"))

                                        ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<Script>alert('" + msg + "')</Script>")

                                        Return
                                    End If
                                    If (retval = 1) Then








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
                                        ClientScript.RegisterStartupScript(GetType(String), "PopupScript", "<script>alert('File Uploaded Sucessfully')</script>")
                                        Return
                                        message = "true"

                                    End If

                                End If
                            End If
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

   
    Protected Sub GVphase_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GVphase.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim mytotsale As Label = CType(e.Row.FindControl("lbl_generatexmldate"), Label)
            Dim buttongen As Button = CType(e.Row.FindControl("btn_geneatexml"), Button)
            Dim uploadxmldt As Label = CType(e.Row.FindControl("lbl_uploadxmldate"), Label)
            Dim uploadbutton As Button = CType(e.Row.FindControl("btn_uploadxml"), Button)
            Dim downloadxmldt As Label = CType(e.Row.FindControl("lbl_downloaddatedate"), Label)
            Dim downloadbutton As Button = CType(e.Row.FindControl("btn_Downloadxml"), Button)
            Dim FileUpload1 As FileUpload = CType(e.Row.FindControl("FileUpload1"), FileUpload)
            Dim status As String = (e.Row.Cells(9).Text)



            If mytotsale IsNot Nothing Then
                If mytotsale.Text = "" Then




                    buttongen.Visible = True

                    mytotsale.Visible = False

                Else
                    buttongen.Visible = False

                    mytotsale.Visible = True
                End If
            Else
                buttongen.Visible = True
            End If


            'e.Row.Cells(8).Text = lbl_generatexmldate.text


            If uploadxmldt IsNot Nothing Then
                If uploadxmldt.Text = "" Then
                    uploadbutton.Visible = True
                    downloadbutton.Visible = True

                Else
                    uploadbutton.Visible = False
                    uploadxmldt.Visible = True
                    FileUpload1.Visible = False
                    downloadbutton.Visible = False
                    downloadxmldt.Visible = True
                End If
            Else
                uploadbutton.Visible = True


            End If
        End If
    End Sub

    Protected Sub GVphase_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVphase.SelectedIndexChanged
        div_batchhistory.Visible = True
        div_bill.Visible = False
    End Sub
End Class