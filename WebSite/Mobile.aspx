<%@ Page Language="C#" AutoEventWireup="true" Async="true" CodeBehind="Mobile.aspx.cs" Inherits="DentaSoft.Mobile" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script type='text/javascript' src='https://cdn.firebase.com/js/client/1.0.15/firebase.js'></script>
    <script src="//ajax.googleapis.com/ajax/libs/jquery/1.11.2/jquery.min.js"></script> 
    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
        <script type="text/javascript">


            function Set_FireBase_Value(Path, Json) {
                debugger;
                var updateMovieRef = buildEndPoint(Path);

                updateMovieRef.update(Json);
            }

            //$(document).ready(function () {
            //    debugger;
            //    if (document.getElementById("hdfid").value == "0") {
            //        document.getElementById("btnTest").click();
            //    }
            //    else {
            //        return;
            //    }

            //});
            var favMovies = new Firebase('https://illusion-dental-5d48c.firebaseio.com');

            function buildEndPoint(key) {
                return new Firebase('https://illusion-dental-5d48c.firebaseio.com/' + key);
            }
            function Set_Badge_Count(varFor, varChild, varPickupCount, varQueryCount, varCaseCount, varTotal) {
                debugger;
                var Child = "/Badge" + "/" + varChild;
                var updateMovieRef = buildEndPoint(Child);

                updateMovieRef.update({
                    PickUpCount: varPickupCount,
                    CaseSearchCount: varCaseCount,
                    CommunicationCount: varQueryCount,
                    Total: varTotal
                });

            }

            function Hi1() {
                debugger;
                alert("hi");
            }
            function Hi2() {
                debugger;
                alert("hi2");
            }
            function Set_OfficeList_Count(varChild, varBranchID, varCaseSearch_BranchCount, varCommunication_BranchCount, varCustomerID, varCustomerName) {
                debugger;
                var Child = "/OfficeList" + "/" + varChild + "/" + varBranchID;
                var updateMovieRef = buildEndPoint(Child);

                updateMovieRef.update({
                    CaseSearch_BranchCount: varCaseSearch_BranchCount,
                    Communication_BranchCount: varCommunication_BranchCount,
                    CustomerBranchID: varBranchID,
                    CustomerID: varCustomerID,
                    CustomerName: varCustomerName
                });
            }

            function Set_Query_Firebase(varTicketNo, varMessage, varCreateAt, varMessageType, varHasAttachement, varFrom, varUserID) {
                debugger;
                //SSSS(varUserID);

                var Child = "/Communications" + "/" + varTicketNo + "/Chat";
                var updateMovieRef = buildEndPoint(Child);
                updateMovieRef.push({
                    Message: varMessage,
                    CreateAt: varCreateAt,
                    MessageType: varMessageType,
                    HasAttachement: varHasAttachement,
                    From: varFrom,
                    UserID: varUserID,
                    URL: '',
                    Status: 1
                });
            }

            function SSSS(varChild) {
                debugger;
                var leadsRef = firebase.database().ref('https://illusion-dental-5d48c.firebaseio.com/Communications');
                leadsRef.on('value', function (snapshot) {
                    snapshot.forEach(function (childSnapshot) {
                        var childData = childSnapshot.val();
                    });
                });
            }


            sendToFirebase(message: string = '', type: string = 'Text', url: any = false) {let readObject = {};readObject[this.userID] = firebase.database.ServerValue.TIMESTAMP;
                this.messagesRef.push({Message: message,CreateAt: firebase.database.ServerValue.TIMESTAMP,MessageType: type,HasAttachment: type !== 'Text',From: this.user.Customer,UserID: this.userID,LoginTypeID: this.user.LoginTypeID,Status: 0,URL: url,TicketNo: this.ticket,Read: readObject,BadgeCount: this.badgeUsers, }).then((messageFromFirebase) => {let data = {Message: message,MessageType: type,URL: url,key: messageFromFirebase.key, };//send Push notification// this.sendPushNotification(data);
                    //send to Serverthis.sendMessageToServer(data); }); }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <div>
            <asp:Button ID="btnTest" runat="server" Text="Fire" OnClick="btnTest_Click" />
            <asp:Button ID="Button1" runat="server" Text="Fire" OnClientClick="FireBaseTransaction();" Visible="false" />
            <asp:HiddenField ID="hdfid" runat="server" Value="0" />
        </div>
    </form>
</body>
</html>
