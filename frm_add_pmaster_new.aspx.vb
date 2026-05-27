Imports System.Net.NetworkInformation
Imports System.IO
Imports System.Data.SqlClient

Public Class frm_add_pmaster_new
    Inherits System.Web.UI.Page

    Dim objdl As New Registration_DB
    Dim Val As New validations
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message As String
    Dim da As New SqlDataAdapter
    Dim ds3, ds As New DataSet
    Dim dsCheck As New DataSet
    Dim ds_edit As New DataSet
    Dim dat As String

    Dim irtn As Long
    Dim code, retVal, flag As Int16
    Dim field_val, Msg As String
    Dim iriRetVal As New Integer
    Dim objent As New Registration
    Dim o As New studata
    Dim Percentile, dec As Decimal
    Dim percentage As Decimal
    Dim gender, category As String
    Dim marty As String
    Dim sc_st As String
    Dim ph As String
    Dim tribal As String
    Dim stream As String
    Dim mob As Long
    Dim IPAddress As String

    Private Sub frm_add_master(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserName") = "Aashish"
        'Session("UserID") = 20
        'Session("Designation") = "Senior Technical Director"
        '' Session("Rolestr") = "236"
        'Session("Designation") = "Help desk"
        'Session("DesignationID") = 1582
        'Session("UserName") = "Aashish"
        'Session("UserID") = 120842
        'Session("Designation") = "Senior Technical Director"
        'Session("Designation") = "Help desk"
        'Session("Schyr") = 2016
        ' Session("RoleID") = 1079
  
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
            If rolestt.Tables(0).Rows(0)("flag").ToString = "Y" Then
            Else
                Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
                Response.End()
                '  ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('You are not authorised to use this module.Please contact department for further information.');window.location='Frm_Admin.aspx';", True)
            End If
            If Session("Designation") = Nothing Or Session("Designation") = "" Then
                Response.Write("<script>alert('You are not authorised to use this module.Please contact department for further information.'); window.location = 'uni_hod_home.aspx';</script>")
                Response.End()

            End If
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
    Private Function SurroundingSub(ByVal s As String) As String

        Dim searchString As String = "\Yuva\"
        Dim startIndex As Integer = s.IndexOf(searchString)
        'searchString = "</" & searchString.Substring(1)
        'Dim endIndex As Integer = s.IndexOf(searchString)
        startIndex = startIndex + 6
        Dim substring As String = s.Substring(startIndex, s.Length - startIndex)
        Return substring
    End Function

    Public Function getMacAddress() As String
        Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces()
        Return nics(0).GetPhysicalAddress.ToString
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If Not IsPostBack Then
            BindData()


        End If
        IPAddress = Request.UserHostAddress.ToString()
    End Sub

    Private Sub BindData()
        Try
            'Dim strQuery As String = "select CustomerID,ContactName,CompanyName" & _
            '                              " from customers"
            'Dim cmd As New SqlCommand(strQuery)

            ds3 = objdl.Bind_mprogall()
            GridView1.DataSource = ds3.Tables(0)
            GridView1.DataBind()
            ds = objdl.Bind_progmax()
            lbl_code.Text = "Maximum Programe_Code available for this master is =" + ds.Tables(0).Rows(0)("code").ToString()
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



    Protected Sub AddNewCustomer(ByVal sender As Object, ByVal e As EventArgs)
        Try
            If Integer.TryParse(DirectCast(GridView1.FooterRow.FindControl("txtPrograme_Code"), TextBox).Text, iriRetVal) = False Then
                message = "Please enter proper Programme code"
                objdl.VBShowMess(message)
                DirectCast(GridView1.FooterRow.FindControl("txtPrograme_Code"), TextBox).Focus()
                Exit Sub
            End If

            If DirectCast(GridView1.FooterRow.FindControl("txtPrograme_Name"), TextBox).Text = "" Then
                message = "Please enter proper Programme name"
                objdl.VBShowMess(message)
                DirectCast(GridView1.FooterRow.FindControl("txtPrograme_Name"), TextBox).Focus()
                Exit Sub
            End If


            Dim Programme_Code As Integer = Convert.ToInt32(DirectCast(GridView1.FooterRow _
                         .FindControl("txtPrograme_Code"), TextBox).Text)
            Dim Programme_Name As String = DirectCast(GridView1 _
                         .FooterRow.FindControl("txtPrograme_Name"), TextBox).Text
            'Dim SSO_OfficeId As Integer = Convert.ToInt32(DirectCast(GridView1 _
            '             .FooterRow.FindControl("txtSSO_OfficeId"), TextBox).Text)

            ' If University_Code = "" Then


            irtn = objdl.insert_progall(Programme_Code, Programme_Name, Session("UserID"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            If irtn = 2627 Then
                message = "The Programme code you are trying to insert is already exist.Please insert another code."
                objdl.VBShowMess(message)

                Exit Sub
            ElseIf irtn <> 0 Then
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Successfully Added.');window.location='frm_add_pmaster_new.aspx';", True)
            Else
                message = "There is some problem.Please try again."
                objdl.VBShowMess(message)
                Exit Sub
            End If

            'Dim con As New SqlConnection(strConnString)
            'Dim cmd As New SqlCommand()
            'cmd.CommandType = CommandType.Text
            'cmd.CommandText = "insert into customers(CustomerID, ContactName, " & _
            '     "CompanyName) values(@CustomerID, @ContactName, @CompanyName);" & _
            '     "select CustomerID,ContactName,CompanyName from customers"
            'cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = CustomerID
            'cmd.Parameters.Add("@ContactName", SqlDbType.VarChar).Value = Name
            'cmd.Parameters.Add("@CompanyName", SqlDbType.VarChar).Value = Company
            'GridView1.DataSource = GetData(cmd)
            'GridView1.DataBind()
            'BindData()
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


    Protected Sub EditCustomer(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        GridView1.EditIndex = e.NewEditIndex
        BindData()
    End Sub
    Protected Sub CancelEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        GridView1.EditIndex = -1
        BindData()
    End Sub
    Protected Sub UpdateCustomer(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)

        Try

            If DirectCast(GridView1.Rows(e.RowIndex).FindControl("txtPrograme_Name"), TextBox).Text = "" Then
                message = "Please enter proper Programme name"
                objdl.VBShowMess(message)
                DirectCast(GridView1.Rows(e.RowIndex).FindControl("txtPrograme_Name"), TextBox).Focus()
                Exit Sub
            End If



            Dim Programme_Code As Integer = Convert.ToInt32(DirectCast(GridView1.Rows(e.RowIndex) _
                                  .FindControl("lblPrograme_Code"), Label).Text)

            Dim Programme_Name As String = DirectCast(GridView1.Rows(e.RowIndex).FindControl("txtPrograme_Name"), TextBox).Text


            irtn = objdl.update_progall(Programme_Code, Programme_Name, Session("UserID"), IPAddress, Convert.ToInt32(Session("DesignationID")), Convert.ToInt32(Session("OfficeID")))
            If irtn <> 0 Then
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Successfully Updated.');window.location='frm_add_pmaster_new.aspx';", True)
            Else
                message = "There is some problem.Please try again."
                objdl.VBShowMess(message)

            End If

            '  Dim con As New SqlConnection(strConnString)
            'Dim cmd As New SqlCommand()
            'cmd.CommandType = CommandType.Text
            'cmd.CommandText = "update customers set ContactName=@ContactName," _
            '& "CompanyName=@CompanyName where CustomerID=@CustomerID;" _
            '& "select CustomerID,ContactName,CompanyName from customers"
            'cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = CustomerID
            'cmd.Parameters.Add("@ContactName", SqlDbType.VarChar).Value = Name
            'cmd.Parameters.Add("@CompanyName", SqlDbType.VarChar).Value = Company
            'GridView1.EditIndex = -1
            ' GridView1.DataSource = GetData(cmd)
            'BindData()

            'Response.Redirect("frm_add_master.aspx")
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
    Protected Sub DeleteCustomer(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim lnkRemove As LinkButton = DirectCast(sender, LinkButton)
            iriRetVal = lnkRemove.CommandArgument
            irtn = objdl.delete_uni(iriRetVal)
            If irtn <> 0 Then
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Successfully Deleted.');window.location='frm_add_master.aspx';", True)
            Else
                message = "There is some problem.Please try again."
                objdl.VBShowMess(message)

            End If
            ' Dim con As New SqlConnection(strConnString)
            'Dim cmd As New SqlCommand()
            'cmd.CommandType = CommandType.Text
            'cmd.CommandText = "delete from customers where " & _
            '"CustomerID=@CustomerID;" & _
            '"select CustomerID,ContactName,CompanyName from customers"
            'cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value _
            '    = lnkRemove.CommandArgument
            '' GridView1.DataSource = GetData(cmd)
            'GridView1.DataBind()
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
    Protected Sub OnPaging(ByVal sender As Object, ByVal e As GridViewPageEventArgs)
        BindData()
        GridView1.PageIndex = e.NewPageIndex
        GridView1.DataBind()
    End Sub





End Class