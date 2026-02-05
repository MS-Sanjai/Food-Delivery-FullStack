<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="~/Restaurant/RestaurantMaster.master"
    CodeBehind="RestaurantDashboard.aspx.cs"
    Inherits="FoodPortal.Restaurant.RestaurantDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Welcome, <asp:Label ID="lblUsername" runat="server" />!</h2>
    <!-- rest of your dashboard -->
</asp:Content>