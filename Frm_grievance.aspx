<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/index.Master"
    CodeBehind="Frm_grievance.aspx.vb" Inherits="CMScholarship.Frm_grievance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="grievdes/font-awesome.css" rel="stylesheet" type="text/css" />
    <link href="grievdes/new.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        /* @import url('https://fonts.googleapis.com/css?family=Open+Sans:300,400,600');
@import url('https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.css');*/
        @import '~/grievdes/font-awesome.css';
        @import '!/grievdes/new.css';
        *
        {
            font-family: 'Open Sans' , sans-serif;
            font-size: 12px;
        }
        
        body
        {
            background-color: #ececec;
        }
        
        .container
        {
            margin: 50px 0 0 100px;
        }
        
        .tile
        {
            width: 160px;
            height: 180px;
            border-radius: 4px;
            box-shadow: 2px 2px 4px 0 rgba(0,0,0,0.15);
            margin-top: 20px;
            margin-left: 20px;
            float: left;
        }
        
        .tile.wide
        {
            width: 340px;
        }
        
        .tile .header
        {
            height: 120px;
            background-color: #f4f4f4;
            border-radius: 4px 4px 0 0;
            color: white;
            font-weight: 300;
        }
        
        .tile.wide .header .left, .tile.wide .header .right
        {
            width: 160px;
            float: left;
        }
        
        .tile .header .count
        {
            font-size: 48px;
            text-align: center;
            padding: 10px 0 0;
        }
        
        .tile .header .title
        {
            font-size: 20px;
            text-align: center;
        }
        
        .tile .body
        {
            height: 60px;
            border-radius: 0 0 4px 4px;
            color: #333333;
            background-color: white;
        }
        
        .tile .body .title
        {
            text-align: center;
            font-size: 20px;
            padding-top: 2%;
        }
        
        .tile.wide .body .title
        {
            padding: 4%;
        }
        
        .tile.job .header
        {
            background: linear-gradient(to bottom right, #609931, #87bc27);
        }
        
        .tile.job .body
        {
            color: #609931;
        }
        
        .tile.resource .header
        {
            background: linear-gradient(to bottom right, #ef7f00, #f7b200);
        }
        
        .tile.resource .body
        {
            color: #ef7f00;
        }
        
        .tile.quote .header
        {
            background: linear-gradient(to bottom right, #1f6abb, #4f9cf2);
        }
        
        .tile.quote .body
        {
            color: #1f6abb;
        }
        
        .tile.invoice .header
        {
            background: linear-gradient(to bottom right, #0aa361, #1adc88);
        }
        
        .tile.invoice .body
        {
            color: #0aa361;
        }
        .style1
        {
            height: 32px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <table id="tbl_reg2" runat="server"  
            style="border-style: solid; border-color: #561420;" align="center">
            <tr>
                <td class="style5" align="right">
                    Mobile No
                </td>
                <td class="style6">
                    <asp:TextBox ID="txt_mobl" runat="server" MaxLength="10" onkeypress="return isNumberKey(event)"></asp:TextBox>
                    <asp:Button ID="btn_getotp" runat="server" Text="Get OTP" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" BorderColor="#561420" />
                &nbsp;
                </td>
            </tr>
            <tr>
                <td align="right" width="35%">
                    Mobile verification (Please enter Mobile OTP)
                </td>
          
                <td  >
                    <asp:TextBox ID="txt_verM" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center">
                    <asp:Button ID="btn_reg" runat="server" Text="Confirm" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" BorderColor="#561420" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btn_cancel" runat="server" Text="Cancel" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" BorderColor="#561420" />
                </td>
            </tr>
        </table>
    </div>
    <div id="div_g" visible="false" runat="server">
        <table id="tbl_reg" runat="server" visible="false" style="border-style: solid; border-color: #561420">
            <tr>
                <td id="Td2" align="center" colspan="2" style="height: 17px; width: 50%; color: #EAE8DC;
                    background-color: #561420">
                    <asp:Label runat="server" ID="lbl_firsttime" Text="Grievance Module"></asp:Label>
                </td>
            </tr>
            <%--       <tr>
            <td>
                Select University
            </td>
            <td class="style4">
                <asp:DropDownList ID="ddl_unil" runat="server">
                </asp:DropDownList>
            </td>
        </tr>--%>
            <%--    <tr>
            <td>
                Enrollment
            </td>
            <td>
                <asp:TextBox ID="txt_enroll" runat="server"></asp:TextBox>
            </td>
        </tr>--%>
    

            <tr>
                <td class="style5" align="right">
                    Help center name
                </td>
                <td class="style6">
                    <asp:DropDownList ID="ddl_helpcenter" runat="server" Height="24px" 
                        Width="483px">
                    </asp:DropDownList>
                </td>
            </tr>
              <tr>
                <td class="style5" align="right">
                   Student Seat/Enrollment No:
                </td>
                <td class="style6">
                      <asp:TextBox ID="txt_Seat" runat="server" Width="477px"></asp:TextBox>
                </td>
            </tr>
                  <tr>
                <td class="style5" align="right">
                  Student Name:
                </td>
                <td class="style6">
                      <asp:TextBox ID="txt_stuname" runat="server" Width="476px"></asp:TextBox>
                </td>
            </tr>
                              <tr runat="server" id="Tr2">
              <td class="style5" align="right">
                    mobile no: 
                </td>
                <td  align="left" >
                    <asp:Label ID="lbl_mob" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>

             <tr runat="server" id="Tr1">
              <td class="style5" align="right">
                    Feedback/Suggestion: 
                </td>
                <td  align="left" >
                    <asp:TextBox ID="txt_Gre" runat="server" Height="202px" TextMode="MultiLine" 
                        Width="944px"></asp:TextBox>
                </td>
            </tr>
 

            <tr runat="server" id="rw_reg_btn">
                <td colspan="2" align="center" class="style1">
                    <asp:Button ID="btn_reg0" runat="server" Text="Register" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" BorderColor="#561420" />
                    &nbsp;
                    <asp:Button ID="btn_cancel0" runat="server" Text="Cancel" BackColor="#561420" Font-Bold="True"
                        ForeColor="White" BorderColor="#561420" />
                </td>
            </tr>
            <tr>
                <td class="style8">
                    &nbsp;
                </td>
            </tr>
        </table>
        <div runat="server" id="stat_panel" visible="false" class="container">
            <div class="tile job">
                <div class="header">
                    <div class="count">
                        1</div>
                    <div class="title">
                        Jobs</div>
                </div>
                <div class="body">
                    <div class="title">
                        Awaiting Reallocation</div>
                </div>
            </div>
            <div class="tile job">
                <div class="header">
                    <div class="count">
                        4</div>
                    <div class="title">
                        Jobs</div>
                </div>
                <div class="body">
                    <div class="title">
                        Awaiting Scope of Works</div>
                </div>
            </div>
            <div class="tile wide resource">
                <div class="header">
                    <div class="left">
                        <div class="count">
                            2</div>
                        <div class="title">
                            Resources</div>
                    </div>
                    <div class="right">
                        <div class="count">
                            34</div>
                        <div class="title">
                            Jobs Affected</div>
                    </div>
                </div>
                <div class="body">
                    <div class="title">
                        Resource Availability</div>
                </div>
            </div>
            <div class="tile wide quote">
                <div class="header">
                    <div class="left">
                        <div class="count">
                            2</div>
                        <div runat="server" id="id_Q" class="title">
                            Quotes</div>
                    </div>
                    <div class="right">
                        <div class="count">
                            £2,450</div>
                        <div class="title">
                            Total Value</div>
                    </div>
                </div>
                <div class="body">
                    <div class="title">
                        Quotes Awaiting Approval</div>
                </div>
            </div>
            <div class="tile wide invoice">
                <div class="header">
                    <div class="left">
                        <div class="count">
                            6</div>
                        <div class="title">
                            Invoices</div>
                    </div>
                    <div class="right">
                        <div class="count">
                            £4,876</div>
                        <div class="title">
                            Total Value</div>
                    </div>
                </div>
                <div class="body">
                    <div class="title">
                        Invoices Awaiting Approval</div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
