<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index_Portal.aspx.cs" Inherits="DentaSoft.Index_Portal" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <!-- <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">  -->
    <title>Customer Login</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta name="description" content="Login and Registration Form with HTML5 and CSS3" />
    <meta name="keywords" content="html5, css3, form, switch, animation, :target, pseudo-class" />
    <meta name="author" content="Codrops" />
    <link rel="shortcut icon" href="../favicon.ico" />
    <link rel="stylesheet" type="text/css" href="css/demo.css" />
    <link rel="stylesheet" type="text/css" href="css/style.css" />
    <link rel="stylesheet" type="text/css" href="css/animate-custom.css" />
</head>
<body>
    <div class="container">
        <!-- Codrops top bar -->
        <div class="codrops-top">
            <div class="clr">
            </div>
        </div>
        <!--/ Codrops top bar -->
        <div align="center">
            <table>
                <tr>
                    <td>
                        <img src="image/LoginButton.jpg" alt="" style="width:85px;"/>
                    </td>
                    <td>
                        <header>
                            <h1 style="color: deepskyblue; animation: step-start; padding-bottom: 10px;">WELCOME TO LABGURU PORTAL
                            </h1>
                        </header>
                    </td>
                    <td>
                        <img src="image/LoginButton.jpg" alt="" style="width:85px;"/>
                    </td>
                </tr>
            </table>
        </div>
        <section>
            <div id="container_demo">
                <!-- hidden anchor to stop jump http://www.css3create.com/Astuce-Empecher-le-scroll-avec-l-utilisation-de-target#wrap4  -->
                <a class="hiddenanchor" id="toregister"></a>
                <a class="hiddenanchor" id="tologin"></a>
                <div id="wrapper">
                    <div id="login" class="animate form" style="background-image: Url('image/dental_bg.jpg'); background-repeat: no-repeat; background-position: center; background-size: 100%; border-color: #6EC6F6; border-width: 3px; height: 65%; border-radius: 40px;">
                        <form id="frmLogin" runat="server" defaultbutton="btnCPUserLogin">
                            <asp:ScriptManager ID="ScriptManager1" runat="server">
                            </asp:ScriptManager>
                            <asp:UpdatePanel ID="upnlLogin" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnCPUserLogin" EventName="Click" />
                                </Triggers>
                                <ContentTemplate>
                                  <h1 style="text-align:center" >Customer Login</h1>  
                                    <p>
                                        <label for="username" class="uname" data-icon="u">Your Username </label>
                                        <input id="txtCPUser" runat="server" name="username" required="required" type="text" placeholder="myusername" />
                                    </p>
                                    <p>
                                        <label for="password" class="youpasswd" data-icon="p">Your Password </label>
                                        <input id="txtCPPassword" runat="server" name="password"
                                            required="required"
                                            type="password" placeholder="eg. X8df!90EO" />
                                    </p>
                                    <p class="keeplogin">
                                        <input type="checkbox" name="loginkeeping" id="loginkeeping" value="loginkeeping" />
                                        <label for="loginkeeping">Keep me logged in</label>
                                    </p>
                                    <p class="login button">
                                        <asp:Button ID="btnCPUserLogin" Text="Login" runat="server" OnClick="btnCPUserLogin_Click" Width="100px" />
                                    </p>

                                    <p class="login button" style="text-align: left; color: Red;">
                                        <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                                    </p>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </form>
                    </div>



                </div>
            </div>
        </section>
    </div>
</body>
</html>
