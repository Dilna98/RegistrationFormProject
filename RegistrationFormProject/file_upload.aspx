<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="file_upload.aspx.cs" Inherits="RegistrationFormProject.file_upload" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="HLO Staff"></asp:Label>
            <asp:DropDownList ID="DropDownList1" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
            </asp:DropDownList>
        </div>
        <asp:Label ID="Label2" runat="server" Text="photo"></asp:Label>
        <asp:FileUpload ID="FileUpload1" runat="server" />
        </div>
        <div>
        <asp:Button ID="Button1" runat="server" Text="UPLOAD" OnClick="Button1_Click" />
        <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
    </form>
</body>
</html>
