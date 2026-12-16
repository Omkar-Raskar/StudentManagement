<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentList.aspx.cs" Inherits="StudentManagement.Web.StudentList" MasterPageFile="~/Site.Master"%>

<%@ Register
    Src="~/UserControls/MessagePanel.ascx"
    TagPrefix="uc"
    TagName="MessagePanel" %>l
    
     <asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <h2>Student List</h2>

        <asp:Label
            ID="lblMessage"
            runat="server">
        </asp:Label>

        <br /><br />

        <asp:GridView
    ID="gvStudents"
    runat="server"
    AutoGenerateColumns="False"
    DataKeyNames="StudentId"
    BorderWidth="1"
    CellPadding="8"
    GridLines="Both"
    OnRowCommand="gvStudents_RowCommand"
    OnRowEditing="gvStudents_RowEditing"
    OnRowCancelingEdit="gvStudents_RowCancelingEdit"
    OnRowUpdating="gvStudents_RowUpdating"
    OnRowDeleting="gvStudents_RowDeleting">

            <Columns>

                <asp:BoundField
                    DataField="StudentId"
                    HeaderText="Student ID" />

                <asp:TemplateField HeaderText="Student Name">
    <ItemTemplate>
        <%# Eval("StudentName") %>
    </ItemTemplate>
    <EditItemTemplate>
        <asp:TextBox
            ID="txtEditStudentName"
            runat="server"
            Text='<%# Bind("StudentName") %>' />
    </EditItemTemplate>
</asp:TemplateField>

<asp:TemplateField HeaderText="Email">
    <ItemTemplate>
        <%# Eval("Email") %>
    </ItemTemplate>
    <EditItemTemplate>
        <asp:TextBox
            ID="txtEditEmail"
            runat="server"
            Text='<%# Bind("Email") %>' />
    </EditItemTemplate>
</asp:TemplateField>

<asp:TemplateField HeaderText="Age">
    <ItemTemplate>
        <%# Eval("Age") %>
    </ItemTemplate>
    <EditItemTemplate>
        <asp:TextBox
            ID="txtEditAge"
            runat="server"
            Text='<%# Bind("Age") %>' />
    </EditItemTemplate>
</asp:TemplateField>

                <asp:BoundField
                    DataField="DepartmentName"
                    HeaderText="Department" />

                <asp:CommandField
    ShowEditButton="True"
    EditText="Edit"
    UpdateText="Update"
    CancelText="Cancel"
    HeaderText="Actions" />

                <asp:TemplateField HeaderText="Delete">
    <ItemTemplate>

        <asp:Button
            ID="btnDelete"
            runat="server"
            Text="Delete"
            CommandName="Delete"
            OnClientClick="return confirm('Are you sure you want to delete this student?');" />

    </ItemTemplate>
</asp:TemplateField>

                
<asp:TemplateField HeaderText="Action">
    <ItemTemplate>

        <asp:Button
            ID="btnViewDetails"
            runat="server"
            Text="View Details"
            CommandName="ViewStudent"
            CommandArgument='<%# Eval("StudentId") %>' />

    </ItemTemplate>
</asp:TemplateField>


            </Columns>

            <EmptyDataTemplate>
                No students found.
            </EmptyDataTemplate>

        </asp:GridView>

     </asp:Content>

