<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMaster.master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="FoodPortal.Admin.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h2><i class="bi bi-speedometer2 text-primary"></i> Admin Dashboard</h2>
        <p class="text-muted">Welcome back, <strong><%= Session["AdminUser"] %></strong></p>
    </div>

    <div class="row g-4">
        <div class="col-md-4">
            <div class="card p-4 text-center">
                <h5><i class="bi bi-building text-info"></i> Total Companies</h5>
                <h3 class="text-info">12</h3>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card p-4 text-center">
                <h5><i class="bi bi-shop text-success"></i> Total Restaurants</h5>
                <h3 class="text-success">89</h3>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card p-4 text-center">
                <h5><i class="bi bi-cart-check text-warning"></i> Orders Today</h5>
                <h3 class="text-warning">156</h3>
            </div>
        </div>
    </div>
</asp:Content>