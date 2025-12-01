<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="datasource.aspx.cs" Inherits="RegistrationFormProject.datasource" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:DataList ID="DataList1" runat="server" DataKeyField="ID" DataSourceID="SqlDataSource1" RepeatDirection="Horizontal">
                <ItemTemplate>
                    Id<asp:Label ID="Label1" runat="server" Text='<%# Eval("ID") %>'></asp:Label>
                    <br />
                    name<asp:Label ID="Label2" runat="server" Text='<%# Eval("NAME") %>'></asp:Label>
                    <br />
                    photo<asp:Image ID="Image1" runat="server" ImageUrl='<%# "upimage/"+Eval("Filename") %>' Height="110px" Width="303px" />
                </ItemTemplate>
            </asp:DataList>
            <asp:SqlDataSource ID="SqlDataSource1" runat="server"
                ConnectionString="Data Source=DILNA\SQLEXPRESS;Initial Catalog=REGISTRATION_DB;Integrated Security=True"
                ProviderName="System.Data.SqlClient"
                SelectCommand="select * from file_upload inner join REG_TABLE on REG_TABLE.ID=file_upload.ID"
                ></asp:SqlDataSource>
        </div>
    </form>
</body>
</html>
