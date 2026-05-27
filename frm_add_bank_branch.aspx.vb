
Imports System.Data.SqlClient
Imports System.EventArgs
Public Class frm_add_bank_branch
    Inherits System.Web.UI.Page

    Dim objdl As New Registration_DB
    Dim objbank As New bank
    Dim Val As New validations
    Dim strid As String
    Dim sb As New System.Text.StringBuilder()
    Dim message As String
    Dim da As New SqlDataAdapter
    Dim ds3 As New DataSet
    Dim dsCheck As New DataSet
    Dim ds_edit As New DataSet
    Dim irtn As Long
    Dim code As Int16
    Dim field_val As String
    Dim iriRetVal As New Integer
    Dim objent As New Registration
    Dim Percentile As Decimal
    Dim percentage As Decimal
    Dim gender As String
    Dim marty As String
    Dim sc_st As String
    Dim ph As String
    Dim tribal, SqlStr As String
    Dim stream, satd As String
    Dim reneli As DataSet
    Dim flag As Integer = 0

    Private Sub Page_Init(sender As Object, e As System.EventArgs) Handles Me.Init


        'Session("Designation") = "ha"
        'Session("DesignationID") = 1582
        'Session("DesignationID") = 1582
        'Session("Designation") = "Help Desk Controller"
        'Session("UserID") = 72
        'Session("FullName") = "A J Desai"
        'Session("UserName") = "Aashish"

        If Session("Designation") = Nothing Or Session("Designation") = "" Then
            Response.Redirect("Frm_Admin.aspx")
        End If
    End Sub




    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
  
        If Not IsPostBack Then
            BindState()
            BindBank()
            BindDistrict(DDLState.SelectedValue)




        End If
    End Sub

    Private Sub BindBank()
        ddl_bank.DataSource = objdl.get_Bank()
        ddl_bank.DataTextField = "Bank_NM"
        ddl_bank.DataValueField = "Bank_CD"
        ddl_bank.DataBind()
    End Sub




    Private Sub BindState()
        DDLState.DataSource = objdl.GET_State()
        DDLState.DataTextField = "State"
        DDLState.DataValueField = "Code"
        DDLState.DataBind()

        DDLState.SelectedValue = 24
    End Sub

    Private Sub BindDistrict(ByVal StateId As Int16)
        DDLDistrict.DataSource = objdl.get_District(StateId)
        DDLDistrict.DataTextField = "Dist_NM"
        DDLDistrict.DataValueField = "Dist_CD"
        DDLDistrict.DataBind()
    End Sub


   
    

    Protected Sub btn_search_Click(sender As Object, e As EventArgs) Handles btn_search.Click
        Dim ifscdta As DataSet
        ifscdta = objdl.get_Bank_by_ifsc(txt_ifsc.Text)
        If ifscdta.Tables(0).Rows.Count > 0 Then
            SqlStr = "There is a branch exist in database having IFS Code =" + txt_ifsc.Text + " !!!"
            objdl.VBShowMess(SqlStr)


        Else
            SqlStr = "No branch data having IFS Code =" + txt_ifsc.Text + " !!!"
            objdl.VBShowMess(SqlStr)




        End If
    End Sub

    Protected Sub rbl_state_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbl_state.SelectedIndexChanged
        If rbl_state.SelectedValue = 0 Then

            rw_state.Visible = False
            rw_district.Visible = False
         
            txt_city.Visible = True

            txt_district.Visible = False
            txt_state.Visible = False


            DDLState.Visible = True
            DDLDistrict.Visible = True

        Else
            rw_state.Visible = True
            rw_district.Visible = True
           
            txt_city.Visible = True
            txt_district.Visible = True
            txt_state.Visible = True
         
            DDLState.Visible = False
            DDLDistrict.Visible = False

        End If
    End Sub

  

   
    Protected Sub validation()
        flag = 0
        If txt_ifsc.Text = "" Then
            SqlStr = "Please enter ifs code"
            objdl.VBShowMess(SqlStr)
            flag = 1
            txt_ifsc.Focus()
            Exit Sub
        End If
        If txt_micr.Text = "" Then
            SqlStr = "Please enter micr code"
            objdl.VBShowMess(SqlStr)
            flag = 1
            txt_micr.Focus()
            Exit Sub
        End If
        If txt_branch.Text = "" Then
            SqlStr = "Please enter branch name"
            objdl.VBShowMess(SqlStr)
            flag = 1
            txt_branch.Focus()
            Exit Sub
        End If
        If txt_address.Text = "" Then
            SqlStr = "Please enter branch address"
            objdl.VBShowMess(SqlStr)
            flag = 1
            txt_address.Focus()
            Exit Sub
        End If
        If txt_contact.Text = "" Then
            SqlStr = "Please enter branch contact"
            objdl.VBShowMess(SqlStr)
            flag = 1
            txt_contact.Focus()
            Exit Sub
        End If

        If rbl_state.SelectedValue = 0 Then
           

            If DDLDistrict.SelectedItem Is Nothing Then
                SqlStr = "Please select branch address details(district)"
                objdl.VBShowMess(SqlStr)
                flag = 1
                DDLDistrict.Focus()
                Exit Sub
            End If
            If DDLDistrict.SelectedValue = 0 Then
                SqlStr = "Please select branch address details(district)"
                objdl.VBShowMess(SqlStr)
                flag = 1
                DDLDistrict.Focus()
                Exit Sub
            End If
            If txt_city.Text = "" Then
                SqlStr = "Please enter branch city/village name"
                objdl.VBShowMess(SqlStr)
                flag = 1
                txt_city.Focus()
                Exit Sub
            End If
        Else

            If txt_state.Text = "" Then
                SqlStr = "Please enter branch state name"
                objdl.VBShowMess(SqlStr)
                flag = 1
                txt_state.Focus()
                Exit Sub
            End If
            If txt_statecode.Text = "" Then
                SqlStr = "Please enter branch state code"
                objdl.VBShowMess(SqlStr)
                flag = 1
                txt_statecode.Focus()
                Exit Sub
            End If
            If txt_district.Text = "" Then
                SqlStr = "Please enter branch district"
                objdl.VBShowMess(SqlStr)
                flag = 1
                txt_district.Focus()
                Exit Sub
            End If
            If txt_distcode.Text = "" Then
                SqlStr = "Please enter branch district code"
                objdl.VBShowMess(SqlStr)
                flag = 1
                txt_distcode.Focus()
                Exit Sub
            End If
            If txt_city.Text = "" Then
                SqlStr = "Please enter branch city/village name"
                objdl.VBShowMess(SqlStr)
                flag = 1
                txt_city.Focus()
                Exit Sub
            End If
                   End If



    End Sub

    Protected Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        validation()
        If flag = 1 Then
            Exit Sub
        End If
        objbank.BANK_CD = ddl_bank.SelectedValue
        objbank.BANK_IFSC_CD = txt_ifsc.Text
        objbank.MICR_CD = txt_micr.Text
        objbank.BANK_NM = txt_branch.Text

        objbank.ADDRESS = txt_address.Text
        objbank.CONTACT = txt_contact.Text

        If rbl_state.SelectedValue = 0 Then
            objbank.CITY_NM = txt_city.Text
            objbank.STATE_CD = DDLState.SelectedValue
            objbank.STATE_NM = DDLState.SelectedItem.Text
            objbank.DISTRICT_NM = DDLDistrict.SelectedItem.Text
            objbank.DISTRICT_CD = DDLDistrict.SelectedValue
        Else
            objbank.CITY_NM = txt_city.Text
            objbank.STATE_CD = txt_statecode.Text
            objbank.STATE_NM = txt_state.Text

            objbank.DISTRICT_NM = txt_district.Text
            objbank.DISTRICT_CD = txt_distcode.Text
        End If
        iriRetVal = objdl.insert_bank(objbank)
        If iriRetVal = 2627 Then
            SqlStr = "Already exist"
            objdl.VBShowMess(SqlStr)

        ElseIf iriRetVal <> 0 Then
            SqlStr = "Successfully added"
            objdl.VBShowMess(SqlStr)
        Else
            SqlStr = "Please check bank data"
            objdl.VBShowMess(SqlStr)
        End If


    End Sub


End Class