<%@ Page Title="Payment Setup" Language="C#" MasterPageFile="~/Restaurant/RestaurantMaster.master" AutoEventWireup="true" CodeBehind="PaymentSettings.aspx.cs" Inherits="FoodPortal.Restaurant.PaymentSettings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-7">
                <div class="card shadow border-0">
                    <div class="card-header bg-white border-bottom-0 pt-4 text-center">
                        <img src="../assets/images/stripe-logo.png" alt="Stripe" style="height: 40px;" />
                    </div>
                    <div class="card-body p-5 text-center">
                        
                        <asp:MultiView ID="mvStripe" runat="server" ActiveViewIndex="0">
                            
                            <%-- View 0: Initial Connection Request --%>
                            <asp:View ID="vwStart" runat="server">
                                <h3 class="fw-bold">Payout Settings</h3>
                                <p class="text-muted mb-4">Set up your bank account to receive 90% of every customer payment automatically. Securely powered by Stripe Connect.</p>
                                <div class="bg-light p-3 rounded mb-4 text-start">
                                    <small class="d-block mb-1"><i class="bi bi-shield-check me-2"></i> No monthly fees</small>
                                    <small class="d-block mb-1"><i class="bi bi-lightning-charge me-2"></i> Instant payout routing</small>
                                    <small class="d-block"><i class="bi bi-safe me-2"></i> PCI Level 1 Security</small>
                                </div>
                                <asp:Button ID="btnConnect" runat="server" Text="Set Up Payouts" 
                                    CssClass="btn btn-primary btn-lg w-100 rounded-pill" OnClick="btnConnect_Click" />
                            </asp:View>

                            <%-- View 1: Already Connected Status --%>
                            <asp:View ID="vwConnected" runat="server">
                                <div class="mb-3">
                                    <i class="bi bi-check-circle-fill text-success" style="font-size: 4rem;"></i>
                                </div>
                                <h3 class="text-success fw-bold">Active & Verified</h3>
                                <p class="text-muted">Your restaurant is ready to accept online payments. Your share is automatically deposited into your bank.</p>
                                
                                <div class="border rounded p-3 mb-4">
                                    <span class="text-muted d-block small">Connected ID</span>
                                    <asp:Label ID="lblStripeId" runat="server" CssClass="fw-bold font-monospace"></asp:Label>
                                </div>

                                <asp:Button ID="btnDashboard" runat="server" Text="Go to Stripe Dashboard" 
                                    CssClass="btn btn-outline-dark w-100 mb-2" OnClick="btnDashboard_Click" />
                                <small class="text-muted">Manage your bank details and view payout history on Stripe.</small>
                            </asp:View>

                        </asp:MultiView>

                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>