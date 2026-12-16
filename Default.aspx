<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="StudentManagement.Web._Default" MasterPageFile="~/Site.Master" %>


      <asp:Content
ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<h2>THis is not main registration page</h2>
    
<h2>Student Registration Form</h2>

<div>

    <asp:HiddenField
    ID="hfStudentId"
    runat="server" />

    <asp:Label
    ID="lblMessage"
    runat="server">
</asp:Label>

<br /><br />
    Student Name:
    <asp:TextBox
    ID="txtStudentName"
    runat="server"
    AutoPostBack="true"
    OnTextChanged="txtStudentName_TextChanged">
</asp:TextBox>

<br />

<asp:Label
    ID="lblNameResult"
    runat="server">
</asp:Label>

<br />

<div>
    Email:
    <asp:TextBox
        ID="txtEmail"
        runat="server">
    </asp:TextBox>
</div>

<br />

<div>
    <h2>Student Course Selection</h2>

<div>
    <asp:Label
        ID="lblDepartment"
        runat="server"
        Text="Select Department:">
    </asp:Label>

    <asp:DropDownList
        ID="ddlDepartment"
        runat="server"
        AutoPostBack="true"
        OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">

        <asp:ListItem Text="Select Department"
            Value="" />

        <asp:ListItem Text="Computer Engineering"
            Value="CE" />

        <asp:ListItem Text="Information Technology"
            Value="IT" />

        <asp:ListItem Text="Mechanical Engineering"
            Value="ME" />

        <asp:ListItem Text="Civil Engineering"
            Value="CV" />

    </asp:DropDownList>
</div>

<br />

<div>
    <asp:Label
        ID="lblCourse"
        runat="server"
        Text="Select Course:">
    </asp:Label>

    <asp:DropDownList
        ID="ddlCourse"
        runat="server">

        <asp:ListItem
            Text="Select Department First"
            Value="" />

    </asp:DropDownList>
</div>

<br />

<asp:Label
    ID="Label1"
    runat="server">
</asp:Label>

</div>


<br />

<div>
    Gender:

    <asp:RadioButton
        ID="rbMale"
        runat="server"
        GroupName="Gender"
        Text="Male" />

    <asp:RadioButton
        ID="rbFemale"
        runat="server"
        GroupName="Gender"
        Text="Female" />
</div>

<br />

<div>
    <asp:CheckBox
    ID="chkTerms"
    runat="server"
    Text="I accept Terms and Conditions"
    AutoPostBack="true"
    OnCheckedChanged="chkTerms_CheckedChanged">
</asp:CheckBox>

<br />

<asp:Label
    ID="lblTermsResult"
    runat="server">
</asp:Label>
</div>

<br />

<asp:Button
    ID="btnRegister"
    runat="server"
    Text="Register Student"
    OnClick="btnRegister_Click" />

<br />
<br />

    <br /><br />

<asp:Button
    ID="btnSubmit"
    runat="server"
    Text="Submit"
    OnClick="btnSubmit_Click" />

    <asp:Button
    ID="btnSaveTheme"
    runat="server"
    Text="Save Theme"
    OnClick="btnSaveTheme_Click" />

    <asp:Button
    ID="btnSaveSession"
    runat="server"
    Text="Save Student Session"
    OnClick="btnSaveSession_Click" />

    <asp:Button
    ID="btnOpenDetails"
    runat="server"
    Text="Open Student Details"
    OnClick="btnOpenDetails_Click" />

    <asp:Button
    ID="btnOpenStudent"
    runat="server"
    Text="View Student 101"
    OnClick="btnOpenStudent_Click" />

    <asp:Button
    ID="btnTransfer"
    runat="server"
    Text="Transfer to Student Details"
    OnClick="btnTransfer_Click" />

<asp:Label
    ID="lblResult"
    runat="server">
</asp:Label>


</asp:Content>