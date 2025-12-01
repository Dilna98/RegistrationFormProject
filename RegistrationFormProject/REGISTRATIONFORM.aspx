<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="REGISTRATIONFORM.aspx.cs" Inherits="RegistrationFormProject.REGISTRATIONFORM" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblName" runat="server" Text="NAME"></asp:Label>
        
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </div><div>
        <asp:Label ID="Label1" runat="server" Text="EMAIL"></asp:Label>
        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                </div><div>
        <asp:Label ID="Label2" runat="server" Text="GENDER"></asp:Label>
        <asp:RadioButton ID="RadioButton1" runat="server" Text="male" />
        <asp:RadioButton ID="RadioButton2" runat="server" OnCheckedChanged="RadioButton2_CheckedChanged" Text="female" />
                    </div><div>
        <asp:Label ID="Label3" runat="server" Text="DOB"></asp:Label>
        <asp:DropDownList ID="DropDownList1" runat="server">
            <asp:ListItem Value="-1">select</asp:ListItem>
        </asp:DropDownList>
        <asp:DropDownList ID="DropDownList2" runat="server">
            <asp:ListItem Value="-1">select</asp:ListItem>
        </asp:DropDownList>
        <asp:DropDownList ID="DropDownList3" runat="server">
            <asp:ListItem Value="-1">select</asp:ListItem>
        </asp:DropDownList></div>
        <div>
        <asp:Label ID="Label4" runat="server" Text="DEPT"></asp:Label>
        <asp:DropDownList ID="DropDownList4" runat="server">
            <asp:ListItem>ce</asp:ListItem>
        </asp:DropDownList></div>
        <div>
        <asp:Label ID="Label5" runat="server" Text="PASSWORD"></asp:Label>
        <asp:TextBox ID="TextBox3" runat="server" OnTextChanged="TextBox3_TextChanged"></asp:TextBox>
            </div><div>
        <asp:Label ID="Label6" runat="server" Text="SUBMIT"></asp:Label>
        <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" /></div>
    </form>
</body>
</html>
