Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Reflection

Public Class uni_hod_home
    Inherits System.Web.UI.Page
    Dim objdl As New Registration_DB

    Dim SqlStr, message As String

    Private Sub uni_hod_home(sender As Object, e As System.EventArgs) Handles Me.Init


        If Session("Rolestr") = Nothing Then
            Response.Write("<script>alert('You have logged out from admin module. Please login again.'); window.location = 'frm_admin.aspx';</script>")
            Response.End()

        End If




    End Sub
    Protected Function GetAlertMessage(ByVal errMessage As String) As String
        Dim sb As New System.Text.StringBuilder()
        sb.Append("popWin=alert('")
        sb.Append(errMessage.ToString().Trim().Replace("'", "").Replace(ControlChars.Quote, ""))
        sb.Append("');")
        Return sb.ToString()
    End Function

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init




    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        If IsPostBack = False Then

            RegenerateId()
            bind_reportyear(ddl_sch_year)
            lbl_name.Text = Session("UserName").ToString()
            '+ " " + Session("Rolestr").ToString
            Dim uname As Label
            uname = Master.FindControl("uname")
            uname.Text = Session("UserName").ToString()
            Session("schyear") = ddl_sch_year.SelectedValue

            ViewState("HDN_user") = Session("UserID")
            If Session("Schyr") Is Nothing Then
                Session("Schyr") = ddl_sch_year.SelectedValue
                Dim schyr As Label
                schyr = Master.FindControl("schyr")
                schyr.Text = "Scholarship Year: " + Session("Schyr").ToString()
            Else
                ddl_sch_year.SelectedValue = Convert.ToInt32(Session("Schyr"))


            End If

        End If
        If Not ViewState("HDN_user") Is Nothing Then
            If ViewState("HDN_user").ToString <> Session("UserID").ToString Then

                'Session.Clear()
                'Session.Abandon()
                'Session.RemoveAll()
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), Guid.NewGuid().ToString(), "alert('Session timeout please login again');window.location='frm_stu_notice.aspx';", True)
                Exit Sub
            Else
            End If
        End If



    End Sub
    Public Sub RegenerateId()
        Try
            Dim manager = New SessionIDManager()
            Dim oldId As String = manager.GetSessionID(Context)
            Dim newId As String = manager.CreateSessionID(Context)
            Dim isAdd, isRedir As Boolean
            manager.SaveSessionID(Context, newId, isRedir, isAdd)
            Dim ctx = HttpContext.Current.ApplicationInstance
            Dim mods As HttpModuleCollection = ctx.Modules
            Dim ssm = CType(mods.[Get]("Session"), SessionStateModule)
            Dim fields = ssm.[GetType]().GetFields(BindingFlags.NonPublic Or BindingFlags.Instance)
            Dim store As SessionStateStoreProviderBase = Nothing
            Dim rqIdField As FieldInfo = Nothing
            Dim rqLockIdField As FieldInfo = Nothing
            Dim rqStateNotFoundField As FieldInfo = Nothing

            For Each Field In fields
                If Field.Name.Equals("_store") Then store = CType(Field.GetValue(ssm), SessionStateStoreProviderBase)
                If Field.Name.Equals("_rqId") Then rqIdField = Field
                If Field.Name.Equals("_rqLockId") Then rqLockIdField = Field
                If Field.Name.Equals("_rqSessionStateNotFound") Then rqStateNotFoundField = Field
            Next

            Dim lockId As Object = rqLockIdField.GetValue(ssm)
            If (lockId IsNot Nothing) AndAlso (oldId IsNot Nothing) Then store.ReleaseItemExclusive(Context, oldId, lockId)
            rqStateNotFoundField.SetValue(ssm, True)
            rqIdField.SetValue(ssm, newId)
            Session.Remove(oldId)
        Catch ex As Exception
        Finally
        End Try
    End Sub
    Public Sub bind_reportyear(ByVal ddl As DropDownList)



        SqlStr = "A_Get_Schyr_report"

        objdl.GetYear(SqlStr, "year1", "id", ddl)

    End Sub

    Protected Sub btn_get_Click(sender As Object, e As EventArgs) Handles btn_get.Click
        lbl_name.Text = Session("UserName").ToString()
    End Sub

    Protected Sub ddl_sch_year_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddl_sch_year.SelectedIndexChanged
        Session("Schyr") = ddl_sch_year.SelectedValue
        Dim schyr As Label
        schyr = Master.FindControl("schyr")
        schyr.Text = "Scholarship Year: " + Session("Schyr").ToString()
    End Sub



End Class