<%@ Page Title="Restaurant" Language="C#" MasterPageFile="~/Admin/AdminMaster.master" AutoEventWireup="true" CodeBehind="RestaurantList.aspx.cs" Inherits="FoodPortal.Restaurant.RestaurantList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .table th {
            background: #2c3e50;
            color: white;
        }

        .form-check-input:checked {
            background-color: #198754;
            border-color: #198754;
        }

        .small-select {
            width: 250px !important;
        }

        .form-check-label {
            font-size: 10px !important;
            font-weight: bold;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mb-3 d-flex justify-content-between align-items-center">

        <div style="flex: 1;">
            <label class="form-label fw-bold">Select Company</label>
            <asp:DropDownList ID="ddlCompany" runat="server"
                CssClass="form-select small-select"
                AutoPostBack="true"
                OnSelectedIndexChanged="ddlCompany_SelectedIndexChanged">
            </asp:DropDownList>
        </div>

        <div class="ms-3">
            <button type="button" class="btn btn-primary"
                data-bs-toggle="modal"
                data-bs-target="#addRestaurantModal">
                Add New Restaurant
            </button>
        </div>
    </div>

    <asp:GridView ID="gvRestaurants" runat="server" AutoGenerateColumns="False"
        CssClass="table table-bordered table-hover"
        OnRowCommand="gvRestaurants_RowCommand"
        OnRowDataBound="gvRestaurants_RowDataBound">

        <Columns>
            <asp:BoundField DataField="RestaurantId" HeaderText="ID" Visible="false" />
            <asp:BoundField DataField="Name" HeaderText="Name" />
            <asp:BoundField DataField="RestaurantName" HeaderText="RestaurantName" />
            <asp:BoundField DataField="Mobile" HeaderText="Mobile" />
            <asp:BoundField DataField="Whatsapp" HeaderText="Whatsapp" />
            <asp:BoundField DataField="Location" HeaderText="Location" />
            <asp:BoundField DataField="Street" HeaderText="Street" />
            <asp:BoundField DataField="EmiratesName" HeaderText="Emirates" />
            <asp:BoundField DataField="CountryName" HeaderText="Country" />
            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkEdit" runat="server" CssClass="btn btn-warning btn-sm"
                        CommandName="EditRestaurant"
                        CommandArgument='<%# Eval("RestaurantId") %>'>
                              Edit
                    </asp:LinkButton>

                    <asp:Button ID="btnCreateLogin" runat="server"
                        Text="Create Login"
                        CssClass="btn btn-success btn-sm"
                        CommandName="CreateLogin"
                        CommandArgument='<%# Eval("RestaurantId") %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

        <EmptyDataTemplate>
            <div class="alert alert-info text-center">No restaurants found.</div>
        </EmptyDataTemplate>
    </asp:GridView>

    <!-- ADD RESTAURANT MODAL -->
    <div class="modal fade" id="addRestaurantModal" tabindex="-1">
        <div class="modal-dialog modal-xl">
            <div class="modal-content">

                <div class="modal-header bg-primary text-white">
                    <h5 class="modal-title">Add Restaurant</h5>
                    <asp:Button class="btn-close btn-close-white" data-bs-dismiss="modal" runat="server" OnClick="btnCancel_Click" />

                </div>

                <div class="modal-body">
                    <div class="container-fluid">
                        <div class="row g-3">

                            <!-- Row 1 -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Select Company <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlCompanyModal" runat="server" CssClass="form-select" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Restaurant Code <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtCode" runat="server" CssClass="form-control" />
                            </div>

                            <!-- Row 2 -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">User Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Restaurant Name (EN)<span class="text-danger">*</span></label>
                                <asp:TextBox ID="textResName" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Telephone</label>
                                <asp:TextBox ID="txtTel" runat="server" CssClass="form-control" />
                            </div>

                            <!-- Row 3 -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Mobile <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold">WhatsApp</label>
                                <div class="d-flex align-items-center">
                                    <asp:TextBox ID="txtWhatsApp" runat="server" CssClass="form-control me-2" />
                                    <div class="form-check mb-0">
                                        <asp:CheckBox ID="chkSameAsMobile" runat="server" CssClass="form-check-input" onclick="copyMobileToWhatsapp()" />
                                        <label class="form-check-label small">Same</label>
                                    </div>
                                </div>
                            </div>

                            <!-- Row 4 -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Street / Building</label>
                                <asp:TextBox ID="txtStreet" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Location / Area</label>
                                <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" />
                            </div>

                            <!-- Row 5 -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Country <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlCountry" runat="server" AutoPostBack="true"
                                    CssClass="form-select" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Emirates / State <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlEmirates" runat="server" CssClass="form-select" />
                            </div>

                            <!-- Row 6 -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">From Date</label>
                                <asp:TextBox ID="txtFromDate" TextMode="Date" runat="server" CssClass="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold">To Date</label>
                                <asp:TextBox ID="txtToDate" TextMode="Date" runat="server" CssClass="form-control" />
                            </div>

                            <!-- Row 7 -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Type</label>
                                <asp:DropDownList ID="ddlType" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="">-- Select Type --</asp:ListItem>
                                    <asp:ListItem>Priority</asp:ListItem>
                                    <asp:ListItem>Sponsored</asp:ListItem>
                                    <asp:ListItem>Normal</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Review Visibility</label>
                                <asp:DropDownList ID="ddlReview" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="">-- Select --</asp:ListItem>
                                    <asp:ListItem>Visible</asp:ListItem>
                                    <asp:ListItem>Non-Visible</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <!-- Row 8 -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Menu Display</label>
                                <asp:DropDownList ID="ddlMenu" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="">-- Select Menu --</asp:ListItem>
                                    <asp:ListItem>PDF</asp:ListItem>
                                    <asp:ListItem>Listed</asp:ListItem>
                                    <asp:ListItem>Both</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <!-- After "Menu Display" or wherever you prefer -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Default Item Type</label>
                                <asp:DropDownList ID="ddlDefaultItemType" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="">-- Select default type --</asp:ListItem>
                                    <asp:ListItem Value="Veg">Veg</asp:ListItem>
                                    <asp:ListItem Value="Non-Veg">Non-Veg</asp:ListItem>
                                    <asp:ListItem Value="Egg">Egg</asp:ListItem>
                                </asp:DropDownList>
                                <small class="text-muted">Default type for new menu items</small>
                            </div>

                            <div class="col-md-6">
                                <label class="form-label fw-bold">Default Special Offer</label>
                                <asp:DropDownList ID="ddlDefaultSpecialOffer" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="No Offer">No Offer</asp:ListItem>
                                    <asp:ListItem Value="10%">10%</asp:ListItem>
                                    <asp:ListItem Value="20%">20%</asp:ListItem>
                                    <asp:ListItem Value="30%">30%</asp:ListItem>
                                    <asp:ListItem Value="40%">40%</asp:ListItem>
                                    <asp:ListItem Value="50%">50%</asp:ListItem>
                                    <asp:ListItem Value="60%">60%</asp:ListItem>
                                    <asp:ListItem Value="70%">70%</asp:ListItem>
                                    <asp:ListItem Value="80%">80%</asp:ListItem>
                                    <asp:ListItem Value="90%">90%</asp:ListItem>
                                </asp:DropDownList>
                                <small class="text-muted">Default offer for new menu items</small>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Group / Chain Name</label>
                                <asp:TextBox ID="txtGroupName" runat="server" CssClass="form-control" />
                            </div>

                            <!-- Row 9 -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Listing Description</label>
                                <asp:TextBox ID="txtListing" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" />
                            </div>
                            <%-- <div class="col-md-6">
                                <label class="form-label fw-bold">Status</label>
                                <asp:TextBox ID="txtStatus" runat="server" CssClass="form-control" Text="Active" ReadOnly="true" />
                            </div>--%>

                            <!-- Row 10 - File Uploads -->
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Logo</label>
                                <asp:FileUpload ID="fuLogo" runat="server" CssClass="form-control" />
                                <small class="text-muted">Recommended: 500×500 px</small>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold">Cover Photo</label>
                                <asp:FileUpload ID="fuCoverPic" runat="server" CssClass="form-control" />
                                <small class="text-muted">Recommended: 1920×600 px</small>
                            </div>

                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <asp:Button ID="btnCancel" runat="server" class="btn btn-secondary" data-bs-dismiss="modal" OnClick="btnCancel_Click" Text="Cancel" />
                    <asp:Button ID="btnSaveRestaurant" runat="server"
                        CssClass="btn btn-primary"
                        Text="Save Restaurant"
                        OnClick="btnSaveRestaurant_Click" />
                </div>

            </div>
        </div>
    </div>

    <!-- CREATE LOGIN MODAL -->
    <div class="modal fade" id="createLoginModal" tabindex="-1">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-success text-white">
                    <h5 class="modal-title">Create Restaurant Login</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hfRestaurantLoginId" runat="server" />
                    <label class="form-label fw-bold">Username</label>
                    <asp:TextBox ID="txtLoginUsername" runat="server" CssClass="form-control" ReadOnly="true" />

                    <label class="form-label fw-bold mt-3">Password</label>
                    <asp:TextBox ID="txtLoginPassword" runat="server" CssClass="form-control" TextMode="Password" />

                    <label class="form-label fw-bold mt-3">Confirm Password</label>
                    <asp:TextBox ID="txtLoginConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" />
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSaveLogin" runat="server"
                        CssClass="btn btn-success"
                        Text="Create Login"
                        OnClick="btnSaveLogin_Click" />
                </div>
            </div>
        </div>
    </div>

    <script>
        function OpenLoginModal(id, name) {
            document.getElementById("<%= hfRestaurantLoginId.ClientID %>").value = id;
            document.getElementById("<%= txtLoginUsername.ClientID %>").value = name;

            var modal = new bootstrap.Modal(document.getElementById('createLoginModal'));
            modal.show();
        }
        function clearFileUploads() {
            document.getElementById('<%= fuLogo.ClientID %>').value = "";
            document.getElementById('<%= fuCoverPic.ClientID %>').value = "";
        }
        function copyMobileToWhatsapp() {
            var cb = document.getElementById("<%= chkSameAsMobile.ClientID %>");
            var mobile = document.getElementById("<%= txtMobile.ClientID %>").value;
            var whatsapp = document.getElementById("<%= txtWhatsApp.ClientID %>");

            if (cb.checked) {
                whatsapp.value = mobile;
                whatsapp.readOnly = true;
            } else {
                whatsapp.readOnly = false;
                whatsapp.value = "";
            }
        }
        document.addEventListener('DOMContentLoaded',
            function () {
                document.getElementById('addModal')?.addEventListener('hidden.bs.modal', function () {
                    document.querySelectorAll('#addModal input[type=text], #addModal textarea').forEach(el => el.value = '');
                    document.getElementById('fuAddLogo').value = '';
                    chkAdd.checked = true;
                });
            }
    </script>

</asp:Content>
