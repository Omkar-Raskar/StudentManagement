
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="StudentRegistration.aspx.cs"
    Inherits="StudentManagement.Web.StudentRegistration" MasterPageFile="~/Site.Master"%>



 <asp:Content
ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">

<h2>Student Registration</h2>


        <asp:ValidationSummary
            ID="vsRegistration"
            runat="server"
            HeaderText="Please correct these errors:"
            ForeColor="Red"
            ValidationGroup="Registration" />

        <br />

        <!-- Student Name -->
        <asp:Label
            ID="lblName"
            runat="server"
            Text="Student Name:" />

        <br />

        <asp:TextBox
            ID="txtStudentName"
            runat="server" />

        <asp:RequiredFieldValidator
            ID="rfvStudentName"
            runat="server"
            ControlToValidate="txtStudentName"
            ErrorMessage="Student name is required."
            Text="*"
            ForeColor="Red"
            Display="Dynamic"
            ValidationGroup="Registration" />

        <br /><br />

        <!-- Email -->
        <asp:Label
            ID="lblEmail"
            runat="server"
            Text="Email:" />

        <br />

        <asp:TextBox
            ID="txtEmail"
            runat="server" />

        <asp:RequiredFieldValidator
            ID="rfvEmail"
            runat="server"
            ControlToValidate="txtEmail"
            ErrorMessage="Email is required."
            Text="*"
            ForeColor="Red"
            Display="Dynamic"
            ValidationGroup="Registration" />

        <asp:RegularExpressionValidator
            ID="revEmail"
            runat="server"
            ControlToValidate="txtEmail"
            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
            ErrorMessage="Enter a valid email address."
            Text="*"
            ForeColor="Red"
            Display="Dynamic"
            ValidationGroup="Registration" />

        <br /><br />

        <!-- Confirm Email -->
        <asp:Label
            ID="lblConfirmEmail"
            runat="server"
            Text="Confirm Email:" />

        <br />

        <asp:TextBox
            ID="txtConfirmEmail"
            runat="server" />

        <asp:RequiredFieldValidator
            ID="rfvConfirmEmail"
            runat="server"
            ControlToValidate="txtConfirmEmail"
            ErrorMessage="Please confirm your email."
            Text="*"
            ForeColor="Red"
            Display="Dynamic"
            ValidationGroup="Registration" />

        <asp:CompareValidator
            ID="cvConfirmEmail"
            runat="server"
            ControlToValidate="txtConfirmEmail"
            ControlToCompare="txtEmail"
            Operator="Equal"
            Type="String"
            ErrorMessage="Email and Confirm Email must match."
            Text="*"
            ForeColor="Red"
            Display="Dynamic"
            ValidationGroup="Registration" />

        <br /><br />

        <!-- Age -->
        <asp:Label
            ID="lblAge"
            runat="server"
            Text="Age:" />

        <br />

        <asp:TextBox
            ID="txtAge"
            runat="server" />

        <asp:RequiredFieldValidator
            ID="rfvAge"
            runat="server"
            ControlToValidate="txtAge"
            ErrorMessage="Age is required."
            Text="*"
            ForeColor="Red"
            Display="Dynamic"
            ValidationGroup="Registration" />

        <asp:RangeValidator
            ID="rvAge"
            runat="server"
            ControlToValidate="txtAge"
            Type="Integer"
            MinimumValue="16"
            MaximumValue="100"
            ErrorMessage="Age must be between 16 and 100."
            Text="*"
            ForeColor="Red"
            Display="Dynamic"
            ValidationGroup="Registration" />

        <asp:CustomValidator
            ID="cvAge"
            runat="server"
            ControlToValidate="txtAge"
            OnServerValidate="cvAge_ServerValidate"
            ErrorMessage="Student must be at least 18 years old."
            Text="*"
            ForeColor="Red"
            Display="Dynamic"
            ValidationGroup="Registration" />

        <br /><br />

        <!-- Department -->
        <asp:Label
            ID="lblDepartment"
            runat="server"
            Text="Department:" />

        <br />

        <asp:DropDownList
            ID="ddlDepartment"
            runat="server">

            <asp:ListItem Text="-- Select Department --" Value="0" />
            <asp:ListItem Text="Computer Engineering" Value="1" />
            <asp:ListItem Text="Information Technology" Value="2" />
            <asp:ListItem Text="Mechanical Engineering" Value="3" />
            <asp:ListItem Text="Civil Engineering" Value="4" />

        </asp:DropDownList>

        <asp:RequiredFieldValidator
            ID="rfvDepartment"
            runat="server"
            ControlToValidate="ddlDepartment"
            InitialValue="0"
            ErrorMessage="Please select a department."
            Text="*"
            ForeColor="Red"
            Display="Dynamic"
            ValidationGroup="Registration" />

        <br /><br />

        <!-- Submit -->
        <asp:Button
            ID="btnRegister"
            runat="server"
            Text="Register Student"
            OnClick="btnRegister_Click"
            ValidationGroup="Registration" />

        <br /><br />

        <asp:Label
            ID="lblResult"
            runat="server"
            ForeColor="Green" />

 </asp:Content>

    