<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Admin.Master" CodeBehind="Verification_distribution.aspx.vb" Inherits="CMScholarship.Verification_distribution" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%--<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">--%>

    <asp:Content ID="Content3" ContentPlaceHolderID="Head" runat="server">
        <style type="text/css">
        .modelPopupBack
        {
            background-color: #808080;
            filter: alpha(opacity=60);
            opacity: 0.6;
        }
    </style>
    <style type="text/css">
        /* Main Classes */
        .myinput[type="checkbox"]:before
        {
            position: relative;
            display: block;
            width: 11px;
            height: 11px;
            border: 1px solid #808080;
            content: "";
            background: #FFF;
        }
        
        .myinput[type="checkbox"]:after
        {
            position: relative;
            display: block;
            left: 2px;
            top: -11px;
            width: 7px;
            height: 7px;
            border-width: 1px;
            border-style: solid;
            border-color: #B3B3B3 #dcddde #dcddde #B3B3B3;
            content: "";
            background-image: linear-gradient(135deg, #B1B6BE 0%, #FFF 100%);
            background-repeat: no-repeat;
            background-position: center;
        }
        
        .myinput[type="checkbox"]:checked:after
        {
            background-image: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAcAAAAHCAQAAABuW59YAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAIGNIUk0AAHolAACAgwAA+f8AAIDpAAB1MAAA6mAAADqYAAAXb5JfxUYAAAB2SURBVHjaAGkAlv8A3QDyAP0A/QD+Dam3W+kCAAD8APYAAgTVZaZCGwwA5wr0AvcA+Dh+7UX/x24AqK3Wg/8nt6w4/5q71wAAVP9g/7rTXf9n/+9N+AAAtpJa/zf/S//DhP8H/wAA4gzWj2P4lsf0JP0A/wADAHB0Ngka6UmKAAAAAElFTkSuQmCC'), linear-gradient(135deg, #B1B6BE 0%, #FFF 100%);
        }
        
        .myinput[type="checkbox"]:disabled:after
        {
            -webkit-filter: opacity(0.4);
        }
        
        .myinput[type="checkbox"]:not(:disabled):checked:hover:after
        {
            background-image: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAcAAAAHCAQAAABuW59YAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAIGNIUk0AAHolAACAgwAA+f8AAIDpAAB1MAAA6mAAADqYAAAXb5JfxUYAAAB2SURBVHjaAGkAlv8A3QDyAP0A/QD+Dam3W+kCAAD8APYAAgTVZaZCGwwA5wr0AvcA+Dh+7UX/x24AqK3Wg/8nt6w4/5q71wAAVP9g/7rTXf9n/+9N+AAAtpJa/zf/S//DhP8H/wAA4gzWj2P4lsf0JP0A/wADAHB0Ngka6UmKAAAAAElFTkSuQmCC'), linear-gradient(135deg, #8BB0C2 0%, #FFF 100%);
        }
        
        .myinput[type="checkbox"]:not(:disabled):hover:after
        {
            background-image: linear-gradient(135deg, #8BB0C2 0%, #FFF 100%);
            border-color: #85A9BB #92C2DA #92C2DA #85A9BB;
        }
        
        .myinput[type="checkbox"]:not(:disabled):hover:before
        {
            border-color: #3D7591;
        }
        
        /* Large checkboxes */
        .myinput.large
        {
            height: 22px;
            width: 22px;
        }
        
        .myinput.large[type="checkbox"]:before
        {
            width: 20px;
            height: 20px;
        }
        
        .myinput.large[type="checkbox"]:after
        {
            top: -20px;
            width: 16px;
            height: 16px;
        }
        
        /* Custom checkbox */
        .myinput.large.custom[type="checkbox"]:checked:after
        {
            background-image: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAEAAAABACAYAAACqaXHeAAAABmJLR0QA/wD/AP+gvaeTAAALSklEQVR4nO2abXAW1RXHf2c3oQFtO+oMDiHhTeVFUKoQSXB0fBtpqYXwEnXG1mkrL2pnaGf8oE47Fr+0Tqcz/WKttQzjjNMPyKtgpRbt1LZCErRIBIpIJJAExtZRkUACPHtPP+w+u3f32efZTeK35mRunt27d+85/3PPPS/3eWCERmiERmiE/n9JKj3U/q7JxugTgiwEGQe4IvYrYn0kp9LYR0n/YEWTMv2oh9KLyJ/AeUZG157IySB1tmjavmMLVGQTcGlxWD7wmsCYF3AWSeIylWcfjlkiNRPfGMKs1nT9XZPV0EEq+KEDVx2cMuIKTxE5TQY4De5sGV17PA8PJ63TGH2CIYNXbPCqGrZS0kRLPE191xqrJN4TgK+DeTwNVxpVpXUGe96/rgg+CTwufJzyrH7aGInNF8lTVIL416FcAujCHMyAMgoAGRtnFoHXA//F23UUPdWHXFaD01SPc+vEcEhF4GWUlcLf+tBYX6gIBPNWF6a1B/18ABn3VdwFVyEzxgJyZQaDJKc4mbPHT4hIfWxYAL6w7h1IgHQa63HuvRakZD9mgE72VdjzdhRQxWw4iGnrSQwVqtY0IlMuPy6j6yalYUtSqg9Q2BkTIDAvb9eHJeABTGs35uWDwbOgKfF71L9XRdUETRPN7y+OK30XUIPZcKAUPD4/79XDoPpqHvBlFeA4+gzomUjtgfmdOhMXymq+Eg5EgoarWwSt+H8WwDJNMf7YmCKK4Isrny6H9nyhwC+HpQAZPekYjiwHzsSizmU1ZRnHlWASwIugjaWIAGjRGoqgQ+AmUoYqGMVsPoRp664oA2injKnvHZYCAKRmwl8Q9zqQ54EToJ7TVJ/F3FfCxoOo8QFFq2qtqJoQYNzEo/6iogjAe5sPYnafyOTPhYu/yAseMlLhJCkqF1f97gVgRebEjXU4y6ajInEzJi1SJN61namCbvo32n4yj4jrql94ZJUguTOushaQKhii1S88sgrR57JWQlu7MRsPgfG3g+3oSlc8bhGhgzSKbjmMtvdW5BW09dW1/1k9GPA+piGQonJx9bPPovJo5uCGWmT5jCA/0eD96H+aSMXwr9uOQGuKty+l9dW1n6yUtWtNnsFxbkMk/bRzgrfhvX+YfScnZA5uGA/LpgVKgPLgi5MLbPsA2vL4MhkyeEgoQFUdzvWuwJE1oFNBq22Bo70bxXmzpQPzdlc2p7m1sGy6n8eEU6YnQpIbPOuraz8bMngAt3ih+uFX6D/3Og5rgLH2s3RSP0eaPhbtG4Duz6i4R09+AacH0OlXEIbIxBhRkFcOQ4U4H9/znw8LPFgWoP3dT6E8HSt2LO9dsvpFZxeEKd3age7OtgSdOw7TPC1Imy0LUHC2H0HyePuGOqRlNjiO7zFEgsgRNAuDVc94iPQCsYOTSAHnTnSCTIletoGWUYCV5KhR2Lof3ZNdhuuccXjN02Lg3R1HkL15wNfD8usRxwEC4CIITqDUsgqw+rUPcZZIzfg3LAV0nwdGYZebJQoIlKDW6ocJiwmU0AF7cljCnHEUFk8FBPfVIzi5Vr4eLQGfYgUW6HQFAOhpcGfb5XAPwpRIQktYjZtq/LmG4Q0Bmmf5962VlSDvnqTKGLRKcPaeygd+2awonBaBqUbAlCjSWOV5qASrn+DgJEqElJdKuWblFJoY4QujzbOgsR4wFZvsO4mztzdznDaMxyydaYXRuGyV84oKWFQXRltAj9UwUPUmyPzK+7/YVyxWAvOPbQv/3tm2H2nNdTRXlszcOsyS6xDXtczdCc29dBsEaxo6xbJ+AJSB0AJEJg9Qw10gPweOAoVBS5uI7WbRdZh5E8gR0lKbmTMer3mmD0btqZXMBc9HHw8tFe4/NskU9CHUPKkYt1i9oVEFGB5uGIPzSgdO+6CO6zFz6igsnok4ru/0xEGC5nt9yxKsKJDfESoovx1yKgzgnel8So33dMz0kwpQg3oGZ3sH7t58SvBurMVbPAucKh90lgKQqD+/Aj5FuX5Q1WCSHOfiunwjlSxHF29fjn1XoI9R+baMqe8tcyqck8R1kIz9qIq7Yz/O3hz1QkDuv7oREQqLZ+cr1/LZ8XngGOgWLrq/ka/VfgJlj8XzkSnwvXhsil+LgrN9H077R4Oe2323CwEKS2705yLy6hGv+LUoO8U1q2XM1d15+QzNCZ7rHm8KFx4EXavoqPQwaHC3tSGtR4fCIiQzdwrekoZcYdCploky+qpBeduyFuCXxidW4MgaNToVqC6GHzUFRCRweASCBFkXfqrggz8yLPAAzjtHQcAsbQz8mkRn1Vas9xmbL+dAxC+Na14D7ghX1X+SKIRSkiDjIVt3I62HM5mbGyehrou7tzNzrDZcg1l2s1UBplrB61LlPCKjJx3Lq4B0CxgY8zhi7ihuZxGJlGDn2sHqh8uu6oPfcyiTsZlzFRebG4I5Fbet8laR9g9wFEzLLeDYZ/UxK1ignn5kzhYdriAiHtCFyEvU8CuR+v7YvGnMtL+nE3TK4Mphg2z+O+w5kA1+7jUUljRaDJWqHe04bdlbRm+ajrbcNtRyeDc1hTtFJg8U5yuXB9Tl8o9WFSZb3oI9HWTFeNNwDd7S+WGGJ46DuC7e4kZM49TM96X9ELLxb4EVJg9BMgWez8Co2Ffn5RTQEwNIWkHhX4sCm/+K7H4PwavYtGEqZtktiOsGmZvVHBez+Ga0aVrmPE77+8jGN5GgLI6FyEyZ9bs5FKAppXGSxN/3m99Adu8je+VnYJbfFqa1dmobpriOi9d8K6bp2sz5pK0DXt5lnQdEwDOo3r5JV0BN4RlgdzRhikZR2PQ6vP1uNvibZmBa7gDHAXwvLkHpGm9+n2m+DdM0K4cS9iMb/hx3xqmy2p8aS5LSvxyVyQPUqF8aS0pprAobd+YEPxNtudvf61bIInBepc33C7rkdsz86zPnp+092PAaFfPxmGHoi2Uf5SEFMSu+/5wgD2eOnTcbbflWsFsSZ2mJs4NQHNucVXG27gq2WAY13gD3L7IqwmAOsCpDdlFz+h6RmReKHRln/wlAIGblg+sEXZl1mKFNN0DLwsDsiwtsCVfOAhBrOwjMuBpOn0Z6T1XkR89JONMHM6clnd8FkEOgP6Om7jGRsTFrHpQF6IoHHlPk15kDm+aiLfeA9c2wv+AlJ6pptNMtuKvliqig8a3ugVxWJyI/kD+89GLWuCIN6jxAMQ+BR8XWeAPcuyjc88WVjfZ/0QdYiQtRv+tVPWyDx3+qzro/PqqY57P4K4WfDAZTWQWoqqNne1Zpf/cB7e+5oP09KqOqZoh6lG1NDXD/Uh9cAErsLK1o2uGfFQGC6EBNekEjoE7d1B+JeusrymC8icNWgF8M9exCzO9RZoJWA1B7JWW98fyb0PuWBkADkYuih4qwlZHe1JN1+nnX5FQlrF1rqL92JZj1FU6TOoatAM6Nehz0jkAdkcf+5t0ghhLTmz8PvW95aWpq39vbIRb37eaAuAu0Sj8yfcfUb10F09f1vp473hIpYdZK8NanbAGDFn46GAWkOkFz9ngnMCX1V6KdnbB9O5zsgcsuh9vvhMZ54btf/g8lwz4V4V4ZM3FTMIPww0UrEH4MTAD2o/qkrN/xz4zJ0zjFyZztOg8yClIyqph5a1lQQ/upbJaIst+5ZMI3hjhRKlUohlLK4PDDOgOM7flI2FjMx34uJWPzjPHnY1rKS8OidCdoisVQHiVASQaXoojyP30vr5CUd7NPWgZJ6b8UvZSgGIJ0JQSmH/v5m20NwX0CVKnTq9ziJB7qrh0O2DQqWwzJGPcuCb8n1AIk93UlaxALf5bZl6PwnfMgrTh8Ry4Zv2MQE4zQCI3QCI3QCGXQ/wAc5L1rvo7n7gAAAABJRU5ErkJggg=='), linear-gradient(135deg, #B1B6BE 0%, #FFF 100%);
        }
        
        .myinput.large.custom[type="checkbox"]:not(:disabled):checked:hover:after
        {
            background-image: url('data:image/png;base64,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'), linear-gradient(135deg, #8BB0C2 0%, #FFF 100%);
        }
    </style>
    <script type="text/javascript">


        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode != 46 && charCode > 31
            && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

    </script>
    <script type="text/javascript">
        function confirmation() {
            if (confirm('You cannot modify data after lock, are you sure you want to Lock?')) {
                return true;
            } else {
                return false;
            }
        }
    </script>
    <script type="text/javascript">
        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        specialKeys.push(9); //Tab
        specialKeys.push(46); //Delete
        specialKeys.push(36); //Home
        specialKeys.push(35); //End
        specialKeys.push(37); //Left
        specialKeys.push(39); //Right
        function IsAlphaNumeric(e) {
            var keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
            var ret = ((keyCode >= 48 && keyCode <= 57) || (keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) || (specialKeys.indexOf(e.keyCode) != -1 && e.charCode != e.keyCode));
            document.getElementById("error").style.display = ret ? "none" : "inline";
            return ret;
        }
    </script>

    <style type="text/css">
        .style16
        {
            height: 19px;
        }
        .style17
        {
            width: 33%;
            height: 19px;
        }
        .style18
        {
            width: 33%;
            margin-left: 80px;
        }
        .style19
        {
            width: 33%;
            margin-left: 80px;
            height: 19px;
        }
        .style20
        {
            width: 60%;
            margin-left: 80px;
            height: 19px;
        }
        .Login
        {
            width: 77%;
        }
        .style21
        {
            height: 19px;
            width: 19%;
        }
        .style22
        {
            width: 19%;
        }
        .style23
        {
            height: 19px;
            width: 20%;
        }
        .style24
        {
            width: 20%;
        }
    </style>
</asp:Content>
    
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

     <asp:scriptmanager id="ScriptManager1" runat="server">
    </asp:scriptmanager>
    
            <asp:Panel ID="Panel1" runat="server">
                <div id="Unidetails" runat="server" visible="true">
                    <%--<asp:ListItem Value="2" Selected="True">NIT-IIT</asp:ListItem>--%>

                         <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
                      <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                    <asp:DropDownList ID="DropDownList1" runat="server"></asp:DropDownList>
                    <fieldset style="width: 90%">
                        <legend>-: Student Summery:- </legend>
                 <%--       <asp:GridView ID="GVuni" runat="server" AutoGenerateColumns="False" align="center"
                            HeaderStyle-Height="30px" BackColor="White" BorderColor="#561420" BorderStyle="Solid"
                            BorderWidth="1px" CellPadding="4" ForeColor="#561420" Width="100%">
                            <Columns>
                                <%--  <asp:BoundField DataField="University_Code" HeaderText="uni_code"  />--%>
                                <%--<asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDownload" ForeColor="#561420" DataField="enrollpending" Text="select" CommandArgument='<%#Eval("CT_DT").ToString() + ";" + Eval("University_Code").ToString() + ";" +Eval("Programe_Code").ToString() + ";" +Eval("Institute_Code").ToString() + ";" +Eval("CourseID").ToString()%>'
                                            runat="server" OnClick="select_student"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                               <%-- <asp:BoundField DataField="University_Name" HeaderText="University" />
                                <asp:BoundField DataField="Programe_Name" HeaderText="Programe" />
                                <asp:BoundField DataField="Instute_Name" HeaderText="Institute" />
                                <asp:BoundField DataField="Course_Name" HeaderText="Course" />
                                <asp:BoundField DataField="Studentlock" HeaderText="Student lock" />
                                <asp:BoundField DataField="Helpcenterlock" HeaderText="Helpcenter lock" />
                                <asp:BoundField DataField="Enrollconfirmed" HeaderText="Enroll confirmed" />
                                <asp:BoundField DataField="Sahay_Pending" HeaderText="Sahay Pending" ItemStyle-ForeColor="Red" />
                                <%-- <asp:BoundField DataField="Sahay_lock_Pending" HeaderText="Sahay lock Pending" ItemStyle-ForeColor="Red" />--%>
                           <%-- </Columns>
                                  <EmptyDataTemplate>
                                No Record Available</EmptyDataTemplate>
                            <EditRowStyle ForeColor="#561420" />
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <HeaderStyle BackColor="#561420" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#99CCCC" ForeColor="#561420" HorizontalAlign="Left" />
                            <RowStyle BackColor="White" ForeColor="#561420" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                            <SortedAscendingCellStyle BackColor="#EDF6F6" />
                            <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                            <SortedDescendingCellStyle BackColor="#D6DFDF" />
                            <SortedDescendingHeaderStyle BackColor="#002876" />
                        </asp:GridView>--%>
                    </fieldset>
                </div>
                </asp:Panel>
</asp:Content>
