<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Restaurant/RestaurantMaster.master"
    CodeBehind="RestaurantMenu.aspx.cs" Inherits="FoodPortal.Restaurant.RestaurantMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <title>Menu Management - FoodPortal</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css" rel="stylesheet" />
    <style>
        .table img {
            width: 70px;
            height: 70px;
            object-fit: cover;
            border-radius: 8px;
        }

        img.rounded {
            border-radius: 8px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid py-4">
        <!-- Header -->
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h3 class="fw-bold text-primary mb-0">Menu Management
            </h3>
            <div>
                <button type="button" class="btn btn-outline-info me-2" data-bs-toggle="modal" data-bs-target="#categoryModal">
                    Manage Main Categories
                </button>
                <button type="button" class="btn btn-success shadow-sm" id="btnAddNew" data-bs-toggle="modal" data-bs-target="#menuModal">
                    Add New Item
                </button>
            </div>
        </div>
        <!-- Menu Items Grid -->
        <div class="card shadow">
            <div class="card-body p-0">
                <asp:GridView ID="gvMenuItems" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-hover table-bordered mb-0" DataKeyNames="MenuItemId"
                    OnRowEditing="gvMenuItems_RowEditing" OnRowDeleting="gvMenuItems_RowDeleting">
                    <Columns>
                        <asp:TemplateField HeaderText="Image">
    <ItemTemplate>
        <img src='<%# string.IsNullOrEmpty(Eval("ImagePath")?.ToString()) 
                        ? "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMTAwIiBoZWlnaHQ9IjEwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMTAwJSIgaGVpZ2h0PSIxMDAlIiBmaWxsPSIjZWVlIi8+PHRleHQgeD0iNTAlIiB5PSI1MCUiIGZvbnQtc2l6ZT0iMTQiIHRleHQtYW5jaG9yPSJtaWRkbGUiIGZpbGw9IiM5OTkiPlRoZXJlIGlzIG5vIGltYWdlPC90ZXh0Pjwvc3ZnPg==" 
                        : Eval("ImagePath") %>'
             style="width:80px; height:80px; object-fit:cover; border-radius:8px;"
             alt="Menu item" 
             loading="lazy" />
    </ItemTemplate>
</asp:TemplateField>
                        <asp:BoundField DataField="MainCategoryName" HeaderText="Main Category" />
                        <asp:BoundField DataField="SubCategory" HeaderText="Sub Category" />
                        <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                        <asp:BoundField DataField="ItemNameArabic" HeaderText="Item Name (Arabic)" />
                        <asp:BoundField DataField="PriceSmall" HeaderText="Small" DataFormatString="{0:0.00}" />
                        <asp:BoundField DataField="PriceMedium" HeaderText="Medium" DataFormatString="{0:0.00}" />
                        <asp:BoundField DataField="PriceLarge" HeaderText="Large" DataFormatString="{0:0.00}" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" CommandName="Edit" CssClass="btn btn-sm btn-warning text-white me-1">
                                    Edit
                                </asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="Delete" CssClass="btn btn-sm btn-danger"
                                    OnClientClick="return confirm('Delete this item?');">
                                    Delete
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="text-center py-5 text-muted">
                            <p>No menu items yet. Click "Add New Item" to start!</p>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </div>
    <!-- ADD / EDIT MENU ITEM MODAL -->
    <div class="modal fade" id="menuModal" tabindex="-1">
        <div class="modal-dialog modal-xl">
            <div class="modal-content">
                <div class="modal-header bg-primary text-white">
                    <h5 class="modal-title">Add / Edit Menu Item</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hfMenuItemId" runat="server" />
                    <div class="row g-3">
                        <!-- MAIN CATEGORY (Dropdown from table) -->
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Main Category <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlMainCategory" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                        </div>
                        <!-- SUB CATEGORY (Free text - stays in TBL_MenuItems) -->
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Sub Category</label>
                            <asp:TextBox ID="txtSubCategory" runat="server" CssClass="form-control"
                                placeholder="e.g., Chicken, Mutton, Veg, Spicy, Cheese" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Item Name</label>
                            <asp:TextBox ID="txtItemName" runat="server" CssClass="form-control" placeholder="Chicken Biryani" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Item Name (Arabic) <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtItemNameArabic" runat="server" CssClass="form-control text-end"
                                dir="rtl" placeholder="اسم المطعم بالعربية" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Item Code</label>
                            <asp:TextBox ID="txtItemCode" runat="server" CssClass="form-control" placeholder="CHKBIR" />
                        </div>
                      
                        <div class="col-12">
                            <label class="form-label">Description</label>
                            <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" />
                        </div>
                        <div class="col-12">
                            <label class="form-label">Upload Image</label>
                            <asp:FileUpload ID="fuImage" runat="server" CssClass="form-control" />
                            <small class="text-muted">Leave empty to keep current image</small>
                        </div>
                        <div class="col-md-4">
                            <label>Price Small</label>
                            <asp:TextBox ID="txtPriceSmall" runat="server" CssClass="form-control" placeholder="0.00" />
                        </div>
                        <div class="col-md-4">
                            <label>Price Medium</label>
                            <asp:TextBox ID="txtPriceMedium" runat="server" CssClass="form-control" placeholder="0.00" />
                        </div>
                        <div class="col-md-4">
                            <label>Price Large</label>
                            <asp:TextBox ID="txtPriceLarge" runat="server" CssClass="form-control" placeholder="0.00" />
                        </div>
                        <div class="col-md-4">
                            <label>Stock Quantity</label>
                            <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" Text="0" />
                        </div>
                        <div class="col-md-4">
                            <label>Status</label>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Value="Available">Available</asp:ListItem>
                                <asp:ListItem Value="Not Available">Not Available</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label fw-bold">Default Item Type</label>
                            <asp:DropDownList ID="ddlDefaultItemType" runat="server" CssClass="form-select">
                                <asp:ListItem Value="">-- Select default type --</asp:ListItem>
                                <asp:ListItem Value="Veg">Veg</asp:ListItem>
                                <asp:ListItem Value="Non-Veg">Non-Veg</asp:ListItem>
                                <asp:ListItem Value="Egg">Egg</asp:ListItem>
                            </asp:DropDownList>
                            <small class="text-muted">Default type for new menu items</small>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSave" runat="server" Text="Save Menu Item" CssClass="btn btn-primary px-4"
                        OnClick="btnSave_Click" />
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                </div>
            </div>
        </div>
    </div>
    <!-- MANAGE MAIN CATEGORIES MODAL -->
    <div class="modal fade" id="categoryModal" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header bg-success text-white">
                    <h5 class="modal-title">Manage Main Categories</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hfCategoryId" runat="server" />
                    <div class="mb-3">
                        <label class="form-label">Category Name</label>
                        <asp:TextBox ID="txtCategoryName" runat="server" CssClass="form-control"
                            placeholder="e.g., Biryani, Pizza, Drinks, Desserts" />
                    </div>
                    <div class="mb-3">
    <label class="form-label fw-bold">Default Kitchen Notes</label>
    <div class="input-group mb-2">
        <input type="text" id="txtNoteInput" class="form-control" placeholder="Type a note (e.g. Extra Spicy)" />
        <button type="button" class="btn btn-primary" onclick="addNoteTag()">Add Note</button>
    </div>
    <div id="notesContainer" class="d-flex flex-wrap gap-2 p-2 border rounded bg-light" style="min-height: 45px;">
    </div>
    <asp:HiddenField ID="hfNotesJson" runat="server" />
</div>
                    <div class="mb-3">
    <label class="form-label">Category Image</label>
    <asp:FileUpload ID="fuCategoryImage" runat="server" CssClass="form-control" />
    <small class="text-muted">JPG / PNG recommended (max 2MB suggested)</small>
</div>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSaveCategory" runat="server" Text="Save Category"
                        CssClass="btn btn-success" OnClick="btnSaveCategory_Click" />
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
    <!-- Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
    <!-- Clear form when Add New clicked -->
    <script type="text/javascript">
        document.getElementById('btnAddNew')?.addEventListener('click',
            function () {
                document.getElementById('<%= hfMenuItemId.ClientID %>').value = '';
                document.getElementById('<%= ddlMainCategory.ClientID %>').selectedIndex = 0;
                document.getElementById('<%= txtSubCategory.ClientID %>').value = '';
                document.getElementById('<%= txtItemName.ClientID %>').value = '';
                document.getElementById('<%= txtItemCode.ClientID %>').value = '';
                document.getElementById('<%= txtDescription.ClientID %>').value = '';
                document.getElementById('<%= txtPriceSmall.ClientID %>').value = '';
                document.getElementById('<%= txtPriceMedium.ClientID %>').value = '';
                document.getElementById('<%= txtPriceLarge.ClientID %>').value = '';
                document.getElementById('<%= txtQuantity.ClientID %>').value = '0';
                document.getElementById('<%= ddlStatus.ClientID %>').selectedIndex = 0;
                document.getElementById('<%= fuImage.ClientID %>').value = '';
            });
        function addNoteTag() {
            const input = document.getElementById('txtNoteInput');
            const container = document.getElementById('notesContainer');
            const hiddenField = document.getElementById('<%= hfNotesJson.ClientID %>');
    const noteText = input.value.trim();

    if (noteText === "") return;

    // Create the tag element
    const tag = document.createElement('span');
    tag.className = "badge bg-info text-dark d-flex align-items-center p-2";
    tag.innerHTML = `${noteText} <i class="bi bi-x-circle-fill ms-2 cursor-pointer" onclick="this.parentElement.remove(); updateNotesHiddenField();" style="cursor:pointer"></i>`;
    
    container.appendChild(tag);
    input.value = ""; // Clear input
    updateNotesHiddenField();
}

function updateNotesHiddenField() {
    const container = document.getElementById('notesContainer');
    const tags = container.querySelectorAll('span');
    const notesArray = Array.from(tags).map(t => t.innerText.trim());
    
    // Join them back with commas for the backend to process
    document.getElementById('<%= hfNotesJson.ClientID %>').value = notesArray.join(',');
}
    </script>
</asp:Content>
