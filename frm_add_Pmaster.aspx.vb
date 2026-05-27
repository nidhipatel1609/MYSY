Imports System.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.IO
Public Class frm_add_Pmaster
    Inherits System.Web.UI.Page

    Dim objdl As New Registration_DB
    Dim Val As New validations
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message As String
    Dim da As New SqlDataAdapter
    Dim ds3, ds2 As New DataSet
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
    Dim sc_st, SqlStr As String
    Dim ph As String
    Dim tribal As String
    Dim stream As String
    Dim mob As Long
    Dim ddp As DropDownList
    Dim IPAddress As String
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
    Private Sub frm_add_master(sender As Object, e As System.EventArgs) Handles Me.Init
        'Session("UserName") = "Aashish"
        'Session("UserID") = 20
        'Session("Designation") = "Senior Technical Director"

        'Session("Designation") = "Help desk"
        'Session("DesignationID") = 1582
        'If Session("Rolestr").ToString.Contains("236") Or Session("Rolestr").ToString.Contains("236") Then
        'Else

        'End If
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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then


                SqlStr = "Y_Bind_university_sp"
                objdl.DDLFill(SqlStr, "University_Name", "University_Code", ddluni)
                ddluni.Items.Insert(0, New ListItem("--Select University--", 0))


                'SqlStr = "A_Bind_AllPrograme_sp"
                'objdl.DDLFill(SqlStr, "Programe_Name", "Programe_Code", ddlprog)
                'ddlprog.Items.Insert(0, New ListItem("--Select Programme--", 0))

                'BindData()
            End If
            IPAddress = Request.UserHostAddress.ToString()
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

    Private Sub BindData(ByVal unicode As Integer)
        Try
            'Dim strQuery As String = "select CustomerID,ContactName,CompanyName" & _
            '                              " from customers"
            'Dim cmd As New SqlCommand(strQuery)

            ds3 = objdl.Bind_prog(unicode)
            If ds3.Tables(0).Rows.Count <> 0 Then


                GridView1.DataSource = ds3.Tables(0)
                GridView1.DataBind()
                ddp = DirectCast(GridView1.FooterRow.FindControl("ddlPrograme_Name"), DropDownList)
                SqlStr = "A_bind_MProgall_sp"
                objdl.DDLFill(SqlStr, "Programe_Name", "Programe_Code", ddp)
                ddp.Items.Insert(0, New ListItem("--Select Programme--", 0))


            Else

                ds3.Tables(0).Rows.Add(ds3.Tables(0).NewRow())
                GridView1.DataSource = ds3.Tables(0)
                GridView1.DataBind()
                GridView1.Rows(0).Cells(1).Text = "No Data Found!"
                ddp = DirectCast(GridView1.FooterRow.FindControl("ddlPrograme_Name"), DropDownList)
                SqlStr = "A_bind_MProgall_sp"
                objdl.DDLFill(SqlStr, "Programe_Name", "Programe_Code", ddp)
                ddp.Items.Insert(0, New ListItem("--Select Programme--", 0))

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



    Protected Sub AddNewCustomer(ByVal sender As Object, ByVal e As EventArgs)

        'If Integer.TryParse(DirectCast(GridView1.FooterRow.FindControl("txtPrograme_Code"), TextBox).Text, iriRetVal) = False Then
        '    message = "Please enter proper programe code"
        '    objdl.VBShowMess(message)
        '    DirectCast(GridView1.FooterRow.FindControl("txtPrograme_Code"), TextBox).Focus()
        '    Exit Sub
        'End If

        'If DirectCast(GridView1.FooterRow.FindControl("txtPrograme_Name"), TextBox).Text = "" Then
        '    message = "Please enter proper programe name"
        '    objdl.VBShowMess(message)
        '    DirectCast(GridView1.FooterRow.FindControl("txtPrograme_Name"), TextBox).Focus()
        '    Exit Sub
        'End If
        Try
            ddp = DirectCast(GridView1.FooterRow.FindControl("ddlPrograme_Name"), DropDownList)

            If ddp.SelectedValue = 0 Then

                message = "Please select any one programme"
                objdl.VBShowMess(message)
                ddp.Focus()
                Exit Sub

            End If


            Dim University_Code As Integer = ddluni.SelectedValue
            Dim Programe_Code As Integer = Convert.ToInt32(DirectCast(GridView1.FooterRow _
                         .FindControl("lblPrograme_Code"), Label).Text)
            Dim Programe_Name As String = DirectCast(GridView1 _
                         .FooterRow.FindControl("ddlPrograme_Name"), DropDownList).SelectedItem.Text

            Dim std As Integer = DirectCast(GridView1 _
                         .FooterRow.FindControl("ddlEduStd"), DropDownList).SelectedValue


            'Dim SSO_OfficeId As Integer = Convert.ToInt32(DirectCast(GridView1 _
            '             .FooterRow.FindControl("txtSSO_OfficeId"), TextBox).Text)

            ' If University_Code = "" Then


            irtn = objdl.insert_prog(University_Code, Programe_Code, Programe_Name, std, Session("UserID"), IPAddress)
            If irtn = 2627 Then
                message = "The programe code you are trying to insert is already exist.Please insert another code."
                objdl.VBShowMess(message)

                Exit Sub
            ElseIf irtn <> 0 Then
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Successfully Added.');window.location='frm_add_Pmaster.aspx';", True)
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
        BindData(ddluni.SelectedValue)
        'BindData()

    End Sub
    Protected Sub CancelEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        GridView1.EditIndex = -1
        'BindData()
        BindData(ddluni.SelectedValue)

    End Sub
    Protected Sub UpdateCustomer(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)

        Try
            'If Integer.TryParse(DirectCast(GridView1.Rows(e.RowIndex).FindControl("lblPrograme_Name"), TextBox).Text, iriRetVal) = False Then
            '    message = "Please enter proper programe code"
            '    objdl.VBShowMess(message)
            '    DirectCast(GridView1.Rows(e.RowIndex).FindControl("txtPrograme_Code"), TextBox).Focus()
            '    Exit Sub
            'End If

            If DirectCast(GridView1.Rows(e.RowIndex).FindControl("txtPrograme_Name"), TextBox).Text = "" Then
                message = "Please enter proper programe name"
                objdl.VBShowMess(message)
                DirectCast(GridView1.Rows(e.RowIndex).FindControl("txtPrograme_Name"), TextBox).Focus()
                Exit Sub
            End If

            Dim University_Code As Integer = ddluni.SelectedValue
            Dim Programe_Code As Integer = Convert.ToInt32(DirectCast(GridView1.Rows(e.RowIndex) _
                         .FindControl("lblPrograme_Code"), Label).Text)
            Dim Programe_Name As String = DirectCast(GridView1 _
                         .Rows(e.RowIndex).FindControl("txtPrograme_Name"), TextBox).Text

            Dim std As Integer = DirectCast(GridView1 _
                         .Rows(e.RowIndex).FindControl("ddlEduStd"), DropDownList).SelectedValue







            irtn = objdl.update_prog(University_Code, Programe_Code, Programe_Name, std, Session("UserID"), IPAddress)
            If irtn <> 0 Then
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Successfully Updated.');window.location='frm_add_Pmaster.aspx';", True)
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
        ' BindData()
        GridView1.PageIndex = e.NewPageIndex
        GridView1.DataBind()
    End Sub





    Protected Sub GridView1_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
        'Dim ddluniedit As DropDownList
        'ddluniedit = DirectCast(GridView1.Rows(e.Row.RowIndex).FindControl("ddluni"), DropDownList)
        'ds2 = objdl.Bind_University()
        'ddluniedit.DataSource = ds2
        'ddluniedit.DataTextField = "University_Name"
        'ddluniedit.DataValueField = "University_Code"
        'ddluniedit.DataBind()
    End Sub


    Protected Sub ddluni_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddluni.SelectedIndexChanged

        If ddluni.SelectedValue <> 0 Then
            BindData(ddluni.SelectedValue)
            pnl_grd.Visible = True
        Else
            pnl_grd.Visible = False
        End If





    End Sub

    Protected Sub ddp_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            ddp = DirectCast(GridView1.FooterRow.FindControl("ddlPrograme_Name"), DropDownList)
            If ddp.SelectedValue = 0 Then
                DirectCast(GridView1.FooterRow _
                         .FindControl("lblPrograme_Code"), Label).Text = ""

            Else

                DirectCast(GridView1.FooterRow _
                         .FindControl("lblPrograme_Code"), Label).Text = ddp.SelectedValue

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
End Class