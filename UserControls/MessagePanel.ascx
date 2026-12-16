<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MessagePanel.ascx.cs" Inherits="StudentManagement.Web.UserControls.MessagePanel" %>



<asp:Panel
    ID="pnlMessage"
    runat="server"
    Visible="False"
    Style="padding: 12px; margin-bottom: 15px; border-radius: 5px;">

    <asp:Label
        ID="lblMessage"
        runat="server">
    </asp:Label>

</asp:Panel>