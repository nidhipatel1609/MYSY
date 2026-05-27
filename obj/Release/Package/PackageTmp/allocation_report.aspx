<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="allocation_report.aspx.vb" Inherits="CMScholarship.allocation_report" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>


    <div   style="width: 100%; height: 100%" ;  >
        <table>
            <tr>
                <td>
                    Scholarship Year:
                </td>
                <td>
                    <asp:DropDownList ID="ddl_schyear" runat="server" AutoPostBack="True">
                    </asp:DropDownList>
                </td>
            </tr>
        
        </table>
            <table style="width: 1384px">
            <tr>



                <td align="center">


                    <asp:Label ID="lbl_ctdt" runat="server" Text="commissionerate:"></asp:Label>
                    <%--  <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>--%>
                    <asp:DropDownList ID="ddl_ctdt" runat="server" AutoPostBack="true">
                    </asp:DropDownList>
                </td>



                <td align="center">


                    <asp:Label ID="Label2" runat="server" Text="Institute:"></asp:Label>
                    <%--  <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>--%>
                    <asp:DropDownList ID="ddl_course" runat="server" AutoPostBack="true"></asp:DropDownList>
                </td>


                <td>
                    <asp:Label ID="Label3" runat="server" Text="Application Type:"></asp:Label>

                    <asp:DropDownList ID="ddl_apptype" runat="server" AutoPostBack="true">
                        <asp:ListItem Text="--Select--" Value="All"></asp:ListItem>
                        <asp:ListItem Text="Fresh" Value="F"></asp:ListItem>
                        <asp:ListItem Text="Renewal" Value="R"></asp:ListItem>

                    </asp:DropDownList>

                </td>


                <tr>

                    <td colspan="4"></td>
                </tr>




            </tr>

               

            <tr>

                <td colspan="4"></td>
            </tr>

        <%--    <tr>


                <td align="center" colspan="4">

                    <asp:Button ID="btn_allocate" runat="server" Text="Allocate" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" />

                    <asp:Button ID="btn_Viewstatus" runat="server" Text="View Status" BackColor="#561420" Font-Bold="True" Style="float: right; vertical-align: top;" ForeColor="White" />
                </td>
                <%-- style="position:relative; float:right;"--%>


                <%--  <td align="right" colspan="2">

                </td>--%>
          <%--  </tr>--%>

            <tr>

                <td colspan="4"></td>
            </tr>

            <tr>

                <td colspan="4"></td>
            </tr>

            <tr runat="server">
             <%--   <td align="center" colspan="2" runat="server" id="tr_activeuser" visible="true">
                   Assign To:
                    <asp:DropDownList ID="ddl_activeuser" runat="server" AutoPostBack="true" Height="16px" Width="250px"></asp:DropDownList>
                </td>--%>

                 <td align="center">
                                    <asp:Label ID="Label1" runat="server" Text="View Status:"></asp:Label>
                                    <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true">
                                       
                                        <asp:ListItem Text="All" Value="all" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Action not takenPending" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Reject" Value="R"></asp:ListItem>
                                        <asp:ListItem Text="Approved" Value="A"></asp:ListItem>
                                        <asp:ListItem Text="Action taken pending" Value="P"></asp:ListItem>
                                    </asp:DropDownList>

                                </td>

            </tr>


                 <tr runat="server" id="trallocateuser" visible="false">
                    
                          
                <td align="center" colspan="2" runat="server" id="tr_activeuser" visible="true">
                   Assign To:
                    <asp:DropDownList ID="ddl_activeuser" runat="server" AutoPostBack="true" Height="16px" Width="250px"></asp:DropDownList>
                </td>

                   

                </tr>

            <tr>
                <td colspan="3"></td>

            </tr>

                 <tr align="left" style="width: 1053px">
                        <td colspan="4" align="center">
                            <asp:TextBox ID="txt_search" runat="server" placeholder="    type search text" Width="30%"></asp:TextBox>
                            <%--                            <asp:TextBox ID="txtSearch" runat="server" AutoPostBack="true" onfocus="this.setSelectionRange(this.value.length, this.value.length);"
                                placeholder="    type search text" Width="30%"></asp:TextBox>--%>
                            <%--     <asp:TextBox ID="txtSearch" 
                runat="server" OnTextChanged="txtSearch_TextChanged" Height="20px" 
                Width="208px"  />--%>
                        </td>
                    </tr>

            <%--   <tr id="tr_view" runat="server" visible="false">
                

            </tr>--%>
        </table>
   </div>


    <asp:Panel ID="Pnl_data" runat="server" Visible="false" >
        <fieldset style="width: 90% ">
            <legend>-:Show Data:-</legend>
       
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana"
                Font-Size="8pt" WaitMessageFont-Size="14pt" InteractiveDeviceInfos="(Collection)"
                WaitMessageFont-Names="Verdana" Height="100%" Width="100%">
                <LocalReport ReportPath="Rpt_Total_Application.rdlc">
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="Total_Application" />
                        
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
            <br />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <%--<asp:Label ID="lbl_count" runat="server"
                Width="200px" ForeColor="#CC3300" style="font-weight: 700"></asp:Label>--%>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData"
                TypeName="CMScholarship.total_Appli_countTableAdapters.Y_Bank_infoDeleteTableAdapter">
            </asp:ObjectDataSource>
            
        </fieldset>
    </asp:Panel>
</asp:Content>
