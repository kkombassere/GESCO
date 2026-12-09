<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FrmLogin.aspx.cs" Inherits="GESCO.FrmLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title><%: Page.Title %> - SCOLARITE ISSP</title>
    <asp:PlaceHolder runat="server">
        <%: Scripts.Render("~/bundles/modernizr") %>
    </asp:PlaceHolder>
    <webopt:bundlereference runat="server" path="~/Content/css" />
</head>
<body>
    <form id="form1" runat="server">
        <a href=""></a>
   		<div align=center style="left: 430px; position: absolute; top: 125px; border-right: silver thin solid; border-top: silver thin solid; border-left: silver thin solid; border-bottom: silver thin solid; background-color: #ffffff;">
		            <section id="loginForm">
               <div style="font-weight: bold; text-transform: uppercase; color: navy;">ISSP</div>
			<asp:Login ID="AppLogin" runat="server" BackColor="#FFFBD6" BorderColor="#FFDFAD" BorderPadding="4"
                            BorderStyle="Solid" BorderWidth="1px" Font-Names="Verdana" Font-Size="1em"
                            ForeColor="#333333" OnAuthenticate="AppLogin_Authenticate" OnLoggedIn="AppLogin_LoggedIn" OnLoggingIn="AppLogin_LoggingIn" OnLoginError="AppLogin_LoginError" Height="168px" Width="441px" LoginButtonText="Se connecter" PasswordLabelText="Mot de Passe:" RememberMeText="Memoriser." TitleText="Authentification" UserNameLabelText="Nom Utilisateur:">
                            <TitleTextStyle BackColor="#5D7B9D" Font-Bold="True" Font-Size="1em" ForeColor="White" />
                            <InstructionTextStyle Font-Italic="True" ForeColor="Black" />
                            <TextBoxStyle Font-Size="0.9em" />
                            <LoginButtonStyle BackColor="#FFFBFF" BorderColor="#CCCCCC" BorderStyle="Solid" BorderWidth="1px"
                                Font-Names="Verdana" Font-Size="0.9em" ForeColor="#284775" />
             </asp:Login>
             <div style="color:Navy">ISSP - Système de GEstion de la SCOlarité(GESCO) 1.0</div>
             <asp:Label id="LbMessage" runat="server" Width="544px" Height="36px" Font-Bold="True" Font-Size="10pt"
							ForeColor="Red"></asp:Label>
                </section>
		 </div>	
 
    </form>
   
</body>
</html>
