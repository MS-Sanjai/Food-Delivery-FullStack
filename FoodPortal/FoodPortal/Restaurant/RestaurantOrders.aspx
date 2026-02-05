<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="~/Restaurant/RestaurantMaster.master"
    CodeBehind="RestaurantOrders.aspx.cs" Async="true"
    Inherits="FoodPortal.Restaurant.RestaurantOrders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />

    <style>
        body {
            background: #f8f9fa;
            font-family: 'Segoe UI', sans-serif;
        }

        .page-container {
            max-width: 1450px;
            margin: 30px auto;
            background: white;
            border-radius: 15px;
            box-shadow: 0 10px 35px rgba(0,0,0,0.1);
            overflow: hidden;
        }

        .page-header {
            background: linear-gradient(135deg, #2c3e50, #3498db);
            color: white;
            padding: 30px;
            text-align: center;
            font-size: 28px;
            font-weight: 600;
        }

        .nav-tabs {
            justify-content: center;
            background: #f1f3f5;
            border: none;
        }

            .nav-tabs .nav-link {
                border: none;
                border-radius: 0;
                padding: 15px 20px;
                font-weight: 600;
                color: #495057;
                transition: 0.3s;
            }

                .nav-tabs .nav-link.active {
                    background: white;
                    color: #e74c3c;
                    border-bottom: 4px solid #e74c3c;
                }

        .tab-content {
            padding: 30px;
        }

        .order-table th {
            background: #f8f9fa;
            color: #2c3e50;
            font-weight: 600;
        }

        .btn-sm {
            padding: 6px 12px;
            font-size: 13px;
            border-radius: 8px;
        }

        .collapse-card {
            background: #f8f9fa;
            border-radius: 10px;
            border: 1px solid #dee2e6;
            margin: 10px 0;
        }

        .empty-message {
            text-align: center;
            padding: 80px;
            color: #6c757d;
            font-size: 20px;
        }
    </style>

    <div class="page-container">
        <div class="page-header">Restaurant Order Management</div>

        <ul class="nav nav-tabs" role="tablist">
            <li class="nav-item"><a class="nav-link active" data-bs-toggle="tab" href="#pending">New Orders</a></li>
            <li class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#accepted">Confirmed</a></li>
            <li class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#preparing">Preparing</a></li>
            <li class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#ready">Ready</a></li>
            <li class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#pickedup">Picked Up</a></li>
            <li class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#completed">Delivered</a></li>
            <li class="nav-item"><a class="nav-link" data-bs-toggle="tab" href="#cancelled">Cancelled</a></li>
        </ul>

        <div class="tab-content">

            <div class="tab-pane fade show active" id="pending">
                <asp:GridView ID="gvPending" runat="server" AutoGenerateColumns="false" CssClass="table table-hover order-table" OnRowCommand="GridView_RowCommand" EmptyDataText="<div class='empty-message'>No new orders</div>">
                    <Columns>
                        <asp:TemplateField HeaderText="Order Details">
                            <ItemTemplate>
                                <tr>
                                    <td><strong>#<%# Eval("OrderId") %></strong></td>
                                    <td><%# Eval("CustomerName") %></td>
                                    <td><strong>AED <%# Eval("TotalAmount", "{0:N2}") %></strong></td>
                                    <td>
                                        <button type="button" class="btn btn-outline-info btn-sm" onclick="loadOrderItems(<%# Eval("OrderId") %>)" data-bs-toggle="collapse" data-bs-target="#items_<%# Eval("OrderId") %>">Items</button>
                                    </td>
                                    <td>
                                        <asp:Button runat="server" CommandName="Accept" CommandArgument='<%# Eval("OrderId") %>' Text="Accept" CssClass="btn btn-success btn-sm me-2" />
                                        <asp:Button runat="server" CommandName="Reject" CommandArgument='<%# Eval("OrderId") %>' Text="Reject" CssClass="btn btn-danger btn-sm" OnClientClick="return confirm('Cancel this order?');" />
                                    </td>
                                </tr>
                                <%# RenderCollapseRow(Eval("OrderId")) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <div class="tab-pane fade" id="accepted">
                <asp:GridView ID="gvAccepted" runat="server" AutoGenerateColumns="false" CssClass="table table-hover order-table" OnRowCommand="GridView_RowCommand" EmptyDataText="<div class='empty-message'>No confirmed orders</div>">
                    <Columns>
                        <asp:TemplateField HeaderText="Order Details">
                            <ItemTemplate>
                                <tr>
                                    <td><strong>#<%# Eval("OrderId") %></strong></td>
                                    <td><%# Eval("CustomerName") %></td>
                                    <td><strong>AED <%# Eval("TotalAmount", "{0:N2}") %></strong></td>
                                    <td>
                                        <button type="button" class="btn btn-outline-info btn-sm" onclick="loadOrderItems(<%# Eval("OrderId") %>)" data-bs-toggle="collapse" data-bs-target="#items_<%# Eval("OrderId") %>">Items</button></td>
                                    <td>
                                        <asp:LinkButton runat="server" CommandName="MoveToPending" CommandArgument='<%# Eval("OrderId") %>' CssClass="btn btn-outline-secondary btn-sm me-2"><i class="fa fa-arrow-left"></i> Back</asp:LinkButton>
                                        <asp:Button runat="server" CommandName="StartPreparing" CommandArgument='<%# Eval("OrderId") %>' Text="Start Cooking" CssClass="btn btn-primary btn-sm" />
                                    </td>
                                </tr>
                                <%# RenderCollapseRow(Eval("OrderId")) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <div class="tab-pane fade" id="preparing">
                <asp:GridView ID="gvPreparing" runat="server" AutoGenerateColumns="false" CssClass="table table-hover order-table" OnRowCommand="GridView_RowCommand" EmptyDataText="<div class='empty-message'>Nothing cooking</div>">
                    <Columns>
                        <asp:TemplateField HeaderText="Order Details">
                            <ItemTemplate>
                                <tr>
                                    <td><strong>#<%# Eval("OrderId") %></strong></td>
                                    <td><%# Eval("CustomerName") %></td>
                                    <td><strong>AED <%# Eval("TotalAmount", "{0:N2}") %></strong></td>
                                    <td>
                                        <button type="button" class="btn btn-outline-info btn-sm" onclick="loadOrderItems(<%# Eval("OrderId") %>)" data-bs-toggle="collapse" data-bs-target="#items_<%# Eval("OrderId") %>">Items</button></td>
                                    <td>
                                        <asp:LinkButton runat="server" CommandName="MoveToAccepted" CommandArgument='<%# Eval("OrderId") %>' CssClass="btn btn-outline-secondary btn-sm me-2"><i class="fa fa-arrow-left"></i> Back</asp:LinkButton>
                                        <asp:Button runat="server" CommandName="MarkReady" CommandArgument='<%# Eval("OrderId") %>' Text="Mark Ready" CssClass="btn btn-warning btn-sm text-white" />
                                    </td>
                                </tr>
                                <%# RenderCollapseRow(Eval("OrderId")) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <div class="tab-pane fade" id="ready">
                <asp:GridView ID="gvReady" runat="server" AutoGenerateColumns="false"
                    CssClass="table table-hover order-table" OnRowCommand="GridView_RowCommand"
                    OnRowDataBound="gvReady_RowDataBound"
                    EmptyDataText="<div class='empty-message'>No ready orders</div>">
                    <Columns>
                        <asp:TemplateField HeaderText="Order Details">
                            <ItemTemplate>
                                <tr>
                                    <td><strong>#<%# Eval("OrderId") %></strong></td>
                                    <td><%# Eval("CustomerName") %></td>
                                    <td><strong>AED <%# Eval("TotalAmount", "{0:N2}") %></strong></td>
                                    <td>
                                        <button type="button" class="btn btn-outline-info btn-sm" onclick="loadOrderItems(<%# Eval("OrderId") %>)" data-bs-toggle="collapse" data-bs-target="#items_<%# Eval("OrderId") %>">Items</button>
                                    </td>
                                    <td>
                                        <div class="d-flex align-items-center">
                                            <asp:DropDownList ID="ddlDeliveryStaff" runat="server" CssClass="form-select form-select-sm me-2" Style="width: 150px;">
                                            </asp:DropDownList>
                                            <asp:Button runat="server" CommandName="AssignAndDispatch" CommandArgument='<%# Eval("OrderId") %>' Text="Assign & Dispatch" CssClass="btn btn-primary btn-sm" />
                                        </div>
                                    </td>
                                </tr>
                                <%# RenderCollapseRow(Eval("OrderId")) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <div class="tab-pane fade" id="pickedup">
                <asp:GridView ID="gvPickedUp" runat="server" AutoGenerateColumns="false" CssClass="table table-hover order-table" OnRowCommand="GridView_RowCommand" EmptyDataText="<div class='empty-message'>No orders on the way</div>">
                    <Columns>
                        <asp:TemplateField HeaderText="Order Details">
                            <ItemTemplate>
                                <tr>
                                    <td><strong>#<%# Eval("OrderId") %></strong></td>
                                    <td><%# Eval("CustomerName") %></td>
                                    <td><strong>AED <%# Eval("TotalAmount", "{0:N2}") %></strong></td>
                                    <td>
                                        <button type="button" class="btn btn-outline-info btn-sm" onclick="loadOrderItems(<%# Eval("OrderId") %>)" data-bs-toggle="collapse" data-bs-target="#items_<%# Eval("OrderId") %>">Items</button></td>
                                    <td>
                                        <asp:LinkButton runat="server" CommandName="MoveToReady" CommandArgument='<%# Eval("OrderId") %>' CssClass="btn btn-outline-secondary btn-sm me-2"><i class="fa fa-arrow-left"></i> Back</asp:LinkButton>
                                        <asp:Button runat="server" CommandName="Complete" CommandArgument='<%# Eval("OrderId") %>' Text="Mark Delivered" CssClass="btn btn-success btn-sm" />
                                    </td>
                                </tr>
                                <%# RenderCollapseRow(Eval("OrderId")) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <div class="tab-pane fade" id="completed">
                <asp:GridView ID="gvCompleted" runat="server" AutoGenerateColumns="false" CssClass="table table-hover order-table" OnRowCommand="GridView_RowCommand" EmptyDataText="<div class='empty-message'>No completed orders</div>">
                    <Columns>
                        <asp:TemplateField HeaderText="Order Details">
                            <ItemTemplate>
                                <tr>
                                    <td><strong>#<%# Eval("OrderId") %></strong></td>
                                    <td><%# Eval("CustomerName") %></td>
                                    <td><strong>AED <%# Eval("TotalAmount", "{0:N2}") %></strong></td>
                                    <td>
                                        <button type="button" class="btn btn-outline-info btn-sm" onclick="loadOrderItems(<%# Eval("OrderId") %>)" data-bs-toggle="collapse" data-bs-target="#items_<%# Eval("OrderId") %>">Items</button></td>
                                    <td><span class="badge bg-success">Delivered</span></td>
                                </tr>
                                <%# RenderCollapseRow(Eval("OrderId")) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <div class="tab-pane fade" id="cancelled">
                <asp:GridView ID="gvCancelled" runat="server" AutoGenerateColumns="false" CssClass="table table-hover order-table" OnRowCommand="GridView_RowCommand" EmptyDataText="<div class='empty-message'>No cancelled orders</div>">
                    <Columns>
                        <asp:TemplateField HeaderText="Order Details">
                            <ItemTemplate>
                                <tr class="table-danger">
                                    <td><strong>#<%# Eval("OrderId") %></strong></td>
                                    <td><%# Eval("CustomerName") %></td>
                                    <td><strong>AED <%# Eval("TotalAmount", "{0:N2}") %></strong></td>
                                    <td>
                                        <button type="button" class="btn btn-outline-info btn-sm" onclick="loadOrderItems(<%# Eval("OrderId") %>)" data-bs-toggle="collapse" data-bs-target="#items_<%# Eval("OrderId") %>">Items</button></td>
                                    <td>
                                        <asp:LinkButton runat="server" CommandName="RestoreOrder" CommandArgument='<%# Eval("OrderId") %>' CssClass="btn btn-outline-dark btn-sm me-2"><i class="fa fa-undo"></i> Restore</asp:LinkButton>
                                        <span class="badge bg-danger">Cancelled</span>
                                    </td>
                                </tr>
                                <%# RenderCollapseRow(Eval("OrderId")) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

        </div>
    </div>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/signalr@2.4.3/jquery.signalR.min.js"></script>
    <script src="/signalr/hubs"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            if (typeof $.connection === "undefined") return;
            var orderHub = $.connection.orderHub;
            $.connection.hub.start().done(function () {
                orderHub.server.joinRestaurantGroup(<%= Session["CurrentRestaurantId"] %>);
            });
        });

        function loadOrderItems(orderId) {
            var container = $('#items_' + orderId + ' .collapse-card');
            if (container.data('loaded')) return;
            $.ajax({
                type: "POST",
                url: "RestaurantOrders.aspx/GetOrderItems",
                data: JSON.stringify({ orderId: orderId }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var data = response.d;
                    if (!data || data.length === 0) {
                        container.html('<div class="text-center text-muted">No items found</div>');
                        return;
                    }
                    var html = '<table class="table table-sm nested-table"><thead><tr><th>Item</th><th>Qty</th><th>Price</th><th>Total</th></tr></thead><tbody>';
                    data.forEach(function (row) {
                        var notesHtml = row.KitchenNotes ? `<div class="text-danger small"><strong>Note:</strong> ${row.KitchenNotes}</div>` : '';
                        html += `<tr><td>${row.ItemName}${notesHtml}</td><td>${row.Quantity}</td><td>AED ${parseFloat(row.Price).toFixed(2)}</td><td>AED ${parseFloat(row.Total).toFixed(2)}</td></tr>`;
                    });
                    html += '</tbody></table>';
                    container.html(html);
                    container.data('loaded', true);
                }
            });
        }
    </script>
</asp:Content>
