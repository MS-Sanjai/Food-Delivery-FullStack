<%@ Page Title="Companies" Language="C#" MasterPageFile="~/Admin/AdminMaster.master"
    AutoEventWireup="true" CodeBehind="CompanyList.aspx.cs" Inherits="FoodPortal.Company.CompanyList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .table th { background: #2c3e50; color: white; }
        .form-check-input:checked { background-color: #198754; border-color: #198754; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h2>All Companies</h2>
        <button type="button" class="btn btn-success btn-lg" data-bs-toggle="modal" data-bs-target="#addModal">
            <i class="fas fa-plus"></i> Add New Company
        </button>
    </div>
    <hr />

    <!-- Hidden Field -->
    <asp:HiddenField ID="hdnEditCompanyId" runat="server" Value="0" />

    <!-- GridView -->
    <div class="table-responsive">
        <asp:GridView ID="gvCompanies" runat="server" AutoGenerateColumns="False"
            CssClass="table table-hover table-bordered" OnRowCommand="gvCompanies_RowCommand">
            <Columns>
                <asp:BoundField DataField="CompanyId" HeaderText="ID" Visible="false" />
                <asp:BoundField DataField="Name" HeaderText="Company Name" />
                <asp:BoundField DataField="ContactPerson" HeaderText="Contact Person" />
                <asp:BoundField DataField="MobileNumber" HeaderText="Mobile" />
                <asp:BoundField DataField="WhatsAppNumber" HeaderText="WhatsApp" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Location" HeaderText="Location" />
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CssClass="btn btn-warning btn-sm"
                            CommandArgument='<%# Eval("CompanyId") %>' CommandName="EditCompany">
                            <i class="fas fa-edit"></i> Edit
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div class="alert alert-info text-center">No companies found.</div>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>

    <!-- ADD MODAL -->
    <div class="modal fade" id="addModal" tabindex="-1">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header bg-success text-white">
                    <h5 class="modal-title">Add New Company</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label>Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtAddName" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ErrorMessage="Required" ForeColor="Red" ControlToValidate="txtAddName" runat="server" Display="Dynamic" />
                        </div>
                        <div class="col-md-6">
                            <label>Contact Person <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtAddContact" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ErrorMessage="Required" ForeColor="Red" ControlToValidate="txtAddContact" runat="server" Display="Dynamic" />
                        </div>
                        <div class="col-md-6">
                            <label>Mobile Number <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtAddMobile" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ErrorMessage="Required" ForeColor="Red" ControlToValidate="txtAddMobile" runat="server" Display="Dynamic" />
                        </div>
                        <div class="col-md-6">
                            <label>WhatsApp Number</label>
                            <asp:TextBox ID="txtAddWhatsApp" runat="server" CssClass="form-control" />
                            <div class="form-check mt-2">
                                <input type="checkbox" class="form-check-input" id="chkSameAsMobileAdd" checked>
                                <label class="form-check-label" for="chkSameAsMobileAdd">Same as Mobile Number</label>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <label>Email</label>
                            <asp:TextBox ID="txtAddEmail" runat="server" CssClass="form-control" TextMode="Email" />
                        </div>
                        <div class="col-md-6">
                            <label>Location</label>
                            <asp:TextBox ID="txtAddLocation" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-12">
                            <label>Logo</label>
                            <asp:FileUpload ID="fuAddLogo" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnAddSave"  ValidationGroup="addGroup" runat="server" Text="Save Company" CssClass="btn btn-success" OnClick="btnAddSave_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- EDIT MODAL -->
    <div class="modal fade" id="editModal" tabindex="-1">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header bg-warning text-dark">
                    <h5 class="modal-title">Edit Company</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label>Name <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEditName" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ErrorMessage="Required" ForeColor="Red" ControlToValidate="txtEditName" runat="server" Display="Dynamic" />
                        </div>
                        <div class="col-md-6">
                            <label>Contact Person <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEditContact" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ErrorMessage="Required" ForeColor="Red" ControlToValidate="txtEditContact" runat="server" Display="Dynamic" />
                        </div>
                        <div class="col-md-6">
                            <label>Mobile Number <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEditMobile" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ErrorMessage="Required" ForeColor="Red" ControlToValidate="txtEditMobile" runat="server" Display="Dynamic" />
                        </div>
                        <div class="col-md-6">
                            <label>WhatsApp Number</label>
                            <asp:TextBox ID="txtEditWhatsApp" runat="server" CssClass="form-control" />
                            <div class="form-check mt-2">
                                <input type="checkbox" class="form-check-input" id="chkSameAsMobileEdit">
                                <label class="form-check-label" for="chkSameAsMobileEdit">Same as Mobile Number</label>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <label>Email</label>
                            <asp:TextBox ID="txtEditEmail" runat="server" CssClass="form-control" TextMode="Email" />
                        </div>
                        <div class="col-md-6">
                            <label>Location</label>
                            <asp:TextBox ID="txtEditLocation" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnUpdate" runat="server" Text="Update Company" ValidationGroup="editGroup" CssClass="btn btn-warning" OnClick="btnUpdate_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- JavaScript for WhatsApp Sync + Clear Fields -->
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            // ADD MODAL: Sync WhatsApp with Mobile
            const mobileAdd = document.getElementById('<%= txtAddMobile.ClientID %>');
            const whatsappAdd = document.getElementById('<%= txtAddWhatsApp.ClientID %>');
            const chkAdd = document.getElementById('chkSameAsMobileAdd');

            function syncAdd() {
                if (chkAdd.checked) {
                    whatsappAdd.value = mobileAdd.value;
                    whatsappAdd.readOnly = true;
                } else {
                    whatsappAdd.readOnly = false;
                }
            }

            chkAdd?.addEventListener('change', syncAdd);
            mobileAdd?.addEventListener('input', syncAdd);
            syncAdd(); // Initial

            // EDIT MODAL: Sync WhatsApp
            const mobileEdit = document.getElementById('<%= txtEditMobile.ClientID %>');
            const whatsappEdit = document.getElementById('<%= txtEditWhatsApp.ClientID %>');
            const chkEdit = document.getElementById('chkSameAsMobileEdit');

            function syncEdit() {
                if (chkEdit.checked) {
                    whatsappEdit.value = mobileEdit.value;
                    whatsappEdit.readOnly = true;
                } else {
                    whatsappEdit.readOnly = false;
                }
            }

            chkEdit?.addEventListener('change', syncEdit);
            mobileEdit?.addEventListener('input', syncEdit);

            // Clear Add Modal on Close
            document.getElementById('addModal')?.addEventListener('hidden.bs.modal', function () {
                document.querySelectorAll('#addModal input[type=text], #addModal textarea').forEach(el => el.value = '');
                document.getElementById('fuAddLogo').value = '';
                chkAdd.checked = true;
            });
        });
    </script>
</asp:Content>