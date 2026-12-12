<%@ Page Language="C#" MasterPageFile="~/MasterPages/MainMaster.Master" AutoEventWireup="true" CodeBehind="~/Instructors.aspx.cs" Inherits="EndPoint.WebForm.Instructors" %>

<asp:Content runat="server" ID="HeadSection" ContentPlaceHolderID="HeadContent">
    <link href="./Assets/Styles/UsersStyle.css" rel="stylesheet" />
</asp:Content>

<asp:Content runat="server" ID="TitleSection" ContentPlaceHolderID="TitleContent">
    PracticeProject - Instructors
</asp:Content>

<asp:Content runat="server" ID="UsersContent" ContentPlaceHolderID="MainContent">
    <div class="page-container">

        <header class="page-header">
            <div class="header-icon">
                <svg viewBox="0 0 24 24">
                    <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" />
                    <circle cx="9" cy="7" r="4" />
                    <path d="M22 21v-2a4 4 0 0 0-3-3.87" />
                    <path d="M16 3.13a4 4 0 0 1 0 7.75" />
                </svg>
            </div>

            <h1>Instructors Page</h1>
            <p>Welcome to your personal workspace</p>
        </header>

        <section class="content-card">

            <div class="video-container">

                <div class="video-heading">
                    <div>
                        <h2>Welcome!</h2>
                        <p>We're glad to have you here.</p>
                    </div>

                    <span class="status-indicator">
                        <span class="status-dot"></span>
                        Online
                    </span>
                </div>

                <div class="video-frame">
                    <video class="welcome-video" autoplay loop playsinline>
                        <source src="./Assets/Videos/usersPageVideo.mp4" type="video/mp4" />
                    </video>
                </div>

                <div class="video-caption">
                    <span class="caption-line"></span>
                    <span>PracticeProject</span>
                    <span class="caption-line"></span>
                </div>
            </div>

            <div class="footer-section">
                <div class="footer-text">
                    <span class="footer-title">Your workspace</span>
                    <span class="footer-description">Have a productive day!</span>
                </div>
            </div>
        </section>

        <footer class="page-footer">
            <span>PracticeProject</span>
            <span>Built for learning and growth</span>
        </footer>
    </div>
</asp:Content>
