<%@ Page Title="Bienvenue" Language="C#" MasterPageFile="~/Main2.Master" AutoEventWireup="true" CodeBehind="ContentPage2.aspx.cs" Inherits="GESCO._ContentPage2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   <%-- <link href="Content/jquery-ui.css" rel="stylesheet" />
    <script src="Scripts/jquery-ui.js"></script>
     <script type="text/javascript" lang="javascript">
         $(function () {

             $("input[id$='textboxDate']").datepicker({
                 dateFormat: 'dd/mm/yy',
             });
         });
    </script>--%>
    <style type="text/css">
        .auto-style1 {
            color: #990000;
        }
    </style>
</asp:Content>


<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
        <h2><%: Title %> sur le Systeme de <span class="auto-style1">GE</span>stion de la <span class="auto-style1">SCO</span>larité(<span class="auto-style1">GESCO</span>) de l'ISSP!</h2>

<%--    <div>
 
        <table><tr><td>
            <asp:Label ID="Label1" runat="server" Text="Select Date"></asp:Label>
            </td><td>
                <asp:TextBox ID="textboxDate" runat="server"></asp:TextBox>
            </td></tr></table>
    </div>

        <h2>Bienvenue sur le Systeme de Gestion de la Scolarité(GESCO) de l'ISSP! </h2>
        <p class="lead">We're all about transportation toys. You can order 
                any of our toys today. Each toy listing has detailed 
                information to help you choose the right toy.</p>--%>

    </asp:Content>
