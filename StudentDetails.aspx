
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="StudentDetails.aspx.cs"
    Inherits="StudentManagement.Web.StudentDetails" MasterPageFile="~/Site.Master"%>

      <asp:Content
ID="Content1"
ContentPlaceHolderID="MainContent"
runat="server">



        <h2>Student Details</h2>

        <p>
            <strong>Student ID:</strong>
            <asp:Label ID="lblStudentId" runat="server" />
        </p>

        <p>
            <strong>Student Name:</strong>
            <asp:Label ID="lblStudentName" runat="server" />
        </p>

        <p>
            <strong>Email:</strong>
            <asp:Label ID="lblEmail" runat="server" />
        </p>

        <p>
            <strong>Age:</strong>
            <asp:Label ID="lblAge" runat="server" />
        </p>

        <p>
            <strong>Department:</strong>
            <asp:Label ID="lblDepartment" runat="server" />
        </p>

        <asp:Label ID="lblMessage" runat="server" />

        <br /><br />

        <asp:HyperLink
            ID="lnkBack"
            runat="server"
            NavigateUrl="~/StudentList.aspx"
            Text="Back to Student List" />

   </asp:Content>