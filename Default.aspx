<%@ Page Title="GESCO" Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GESCO._Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title><%: Page.Title %> - SCOLARITE ISSP</title>
    <asp:PlaceHolder runat="server">
        <%: Scripts.Render("~/bundles/modernizr") %>
    </asp:PlaceHolder>
    <webopt:bundlereference runat="server" path="~/Content/css" />
    <style type="text/css">
        .auto-style1 {
            font-size: 14px;
            text-align:center; 
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" style="font-family: Cambria, Cochin, Georgia, Times, 'Times New Roman', serif; text-align:center; font-size:18px ">
   		 <br />
         <br />
        <div style="border: thin solid silver; left: 330px; text-align:center; position: absolute; top: 125px; background-color: #ffffff;">
		            <section id="loginForm">
               <div style="font-weight: bold; background-color:#FFFBD6; text-transform: uppercase; color: navy;">ISSP<br />
                   <br />
                        </div>
             <div style="color:Navy" class="auto-style1">
                 <br />
                        <div>
                            <asp:label id="LbVersion" runat="server" Width="162px" Font-Bold="True"  Font-Size="11pt" > Version de GESCO</asp:label>
                            <asp:DropDownList ID="ChoixVersion" runat="server" Height="30px" Width="281px" OnSelectedIndexChanged="ChoixVersion_SelectedIndexChanged" AutoPostBack="True">
                                <asp:ListItem selected="true" Text="Selectionner une version" Value=""></asp:ListItem>
                                <asp:ListItem Text="Ancienne version" Value="Old"></asp:ListItem>
                                <asp:ListItem Text="Nouvelle Version" Value="New"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                  <br />
                 <asp:Label id="LbMessage" runat="server" Width="544px" Height="36px" Font-Bold="True" Font-Size="10pt"
							ForeColor="Red"></asp:Label>
                 <br />
                 Système de GEstion de la SCOlarité(GESCO) 1.0</div>
                </section>
		 </div>	
 
    </form>
   
</body>
</html>