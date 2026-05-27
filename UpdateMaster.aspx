<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="UpdateMaster.aspx.vb" Inherits="CMScholarship.UpdateMaster" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
    <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
        AllowSorting="True" AutoGenerateColumns="False" DataSourceID="DSSelect">
        <Columns>
            <asp:CommandField ShowSelectButton="True" />
            <asp:BoundField DataField="Programe_Code" HeaderText="Programe_Code" 
                SortExpression="Programe_Code" />
            <asp:BoundField DataField="Programe_Name" HeaderText="Programe_Name" 
                SortExpression="Programe_Name" />
            <asp:BoundField DataField="University_Code" HeaderText="University_Code" 
                SortExpression="University_Code" />
            <asp:CommandField ShowEditButton="True" />
        </Columns>
    </asp:GridView>
    <asp:SqlDataSource ID="DSSelect" runat="server" 
            SelectCommand="SELECT * FROM [MPrograme]"
        updatecommand="update [MPrograme] set [University_Code] =  @University_Code "
        ConnectionString="<%$ ConnectionStrings:CMConn %>" >
       <UpdateParameters>
            <asp:Parameter type="Int16" Name="University_Code" />

         </UpdateParameters>
        
        
        </asp:SqlDataSource>






      <%--  <asp:SqlDataSource ID="productDataSource" Runat="server"
            SelectCommand="SELECT [ProductName], [ProductID], 
            [UnitPrice], [UnitsInStock] FROM [Products]"
            UpdateCommand="UPDATE [Products] SET [ProductName] = 
              @ProductName, [UnitPrice] = @UnitPrice, [UnitsInStock] = 
              @UnitsInStock WHERE [ProductID] = @original_ProductID"
            ConnectionString="<%$ ConnectionStrings:NWConnectionString %>">
            <UpdateParameters>
                <asp:Parameter Type="String" 
                  Name="ProductName"></asp:Parameter>
                <asp:Parameter Type="Decimal" 
                  Name="UnitPrice"></asp:Parameter>
                <asp:Parameter Type="Int16" 
                  Name="UnitsInStock"></asp:Parameter>
                <asp:Parameter Type="Int32" Name="ProductID"></asp:Parameter>
            </UpdateParameters>
        </asp:SqlDataSource>

--%>






    </form>
</body>
</html>
