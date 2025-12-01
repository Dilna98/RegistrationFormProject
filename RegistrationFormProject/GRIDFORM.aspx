<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GRIDFORM.aspx.cs" Inherits="RegistrationFormProject.GRIDFORM" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField DataField="ID" HeaderText="ID" />
                    <asp:BoundField />
                    <asp:BoundField DataField="NAME" HeaderText="NAME" />
                    <asp:BoundField DataField="EMAIL" HeaderText="EMAIL" />
                    <asp:BoundField DataField="GENDER" HeaderText="GENDER" />
                    <asp:BoundField DataField="DOB" HeaderText="DOB" />
                    <asp:BoundField DataField="DEPARTMENT" HeaderText="DEPARTMENT" />
                    <asp:BoundField DataField="TYPE" HeaderText="TYPE" />
                    <asp:BoundField DataField="PASSWORD" HeaderText="PASSWORD" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="LinkButton2" runat="server" 
                                CommandArgument='<%# Eval("ID") %>' OnClick="LinkButton2_Click">edit</asp:LinkButton>

                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="LinkButton3" runat="server" 
                                CommandArgument='<%# Eval("ID") %>' OnClick="LinkButton3_Click">Delete</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <asp:LinkButton ID="LinkButton1" runat="server">edit</asp:LinkButton>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
            <div>
    <asp:Label ID="Label7" runat="server" Text="ID"></asp:Label>

<asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
    </div>
        <div>
    <asp:Label ID="lblName" runat="server" Text="NAME"></asp:Label>

<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
    </div><div>
<asp:Label ID="Label1" runat="server" Text="EMAIL"></asp:Label>
<asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
        </div><div>
<asp:Label ID="Label2" runat="server" Text="GENDER"></asp:Label>
<asp:RadioButton ID="RadioButton1" runat="server" Text="male" GroupName="Male" />
<asp:RadioButton ID="RadioButton2" runat="server" Text="female" GroupName="Male" />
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
<asp:TextBox ID="TextBox3" runat="server" ></asp:TextBox>
    </div><div>
<asp:Label ID="Label6" runat="server" Text="SUBMIT"></asp:Label>
<asp:Button ID="Button1" runat="server" Text="update" OnClick="Button1_Click" /></div>
    </form>
</body>
</html>
