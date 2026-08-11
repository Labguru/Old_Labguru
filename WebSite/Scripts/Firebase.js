var favMovies = new Firebase('https://illusion-dental-5d48c.firebaseio.com');

var config = {
    apiKey: "AIzaSyAeAsx1UOrRVQ9m9zlwvmHiTsCuvLtO-J4",
    authDomain: "illusion-dental-5d48c.firebaseio.com",
    databaseURL: "https://illusion-dental-5d48c.firebaseio.com/illusion-dental-5d48c",
    storageBucket: "illusion-dental-5d48c.appspot.com"
};
var firebase = firebase.initializeApp(config);
//firebase.initializeApp(config);

function buildEndPoint(key) {
    return new Firebase('https://illusion-dental-5d48c.firebaseio.com/' + key);
}
function Set_Badge_Count(varFor, varChild, varPickupCount, varQueryCount, varCaseCount, varTotal) {
    // debugger;


    var Child = "/Badge" + "/" + varChild;
    var updateMovieRef = buildEndPoint(Child);

    updateMovieRef.update({
        PickUpCount: varPickupCount,
        CaseSearchCount: varCaseCount,
        CommunicationCount: varQueryCount,
        Total: varTotal
    });

}

function NewChatEvent(varChild, varTransactionNo, NewChatEvent) {
    // debugger;


    var Child = "NewChatEvent" + "/" + varTransactionNo + "/" + varChild;
    var updateMovieRef = buildEndPoint(Child);

    updateMovieRef.update({
        Communication_BranchCount: NewChatEvent
    });

}

function Set_OfficeList_Count(varChild, varBranchID, varCaseSearch_BranchCount, varCommunication_BranchCount, varCustomerID, varCustomerName) {
    debugger;
    var Child = "/NewOfficeChatEvent" + "/" + varBranchID + "/" + varChild;
    var updateMovieRef = buildEndPoint(Child);

    updateMovieRef.update({
        CaseSearch_BranchCount: varCaseSearch_BranchCount,
        Communication_BranchCount: varCommunication_BranchCount
    });
}

function Set_Query_Firebase(French, Spanish, varTicketNo, varMessage, varCreateAt, varMessageType, varHasAttachement, varFrom, varUserID, varURL) {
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
        URL: varURL,
        Status: 0,
        Read: "",
        LoginTypeID: 0,
        Translation: ({
            en: varMessage,
            fr: French,
            es: Spanish,
        })
    });
}

function NewQuery_OnFirebase(varBatchID, varChild, varDoctor, varPatient, varReferenceEntryNo, varTransctionNo, varImpNo) {
    // debugger;
    //SSSS(varUserID);
    var Child = "/NewQueryEvent" + "/" + varBatchID + "/" + varChild;
    var updateMovieRef = buildEndPoint(Child);
    var varStatus = "Pending";
    updateMovieRef.push({
        Doctor: varDoctor,
        Patient: varPatient,
        ReferenceEntryNo: varReferenceEntryNo,
        TicketNo: varTransctionNo,
        QueryStatus: varStatus,
        ImpressionNo: varImpNo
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

function Set_FireBase_Value(Path, Value) {
    var updateMovieRef = buildEndPoint(Path);

    updateMovieRef.update(Json);
}

//function saveToList(event) {
//    debugger;
//    edit("/Badge/24-1", 55, "CommunicationCount");
//    // edit("/Badge/24-1", 60, "Total");
//    // data[key]["24-1"].CommunicationCount

//    if (event.which == 13 || event.keyCode == 13) { // as the user presses the enter key, we will attempt to save the data
//        var movieName = document.getElementById('movieName').value.trim();
//        if (movieName.length > 0) {
//            saveToFB(movieName);
//        }
//        document.getElementById('movieName').value = '';
//        return false;
//    }
//};

//function saveToFB(movieName) {
//    // this will save data to Firebase
//    favMovies.update({
//        name: movieName
//    });
//};

//function refreshUI(list) {
//    var lis = '';
//    for (var i = 0; i < list.length; i++) {
//        lis += '<li data-key="' + list[i].key + '">' + list[i].name + ' [' + genLinks(list[i].key, list[i].name) + ']</li>';
//    };
//    document.getElementById('favMovies').innerHTML = lis;
//};

//function genLinks(key, mvName) {
//    var links = '';
//    links += '<a href="javascript:edit(\'' + key + '\',\'' + mvName + '\')">Edit</a> | ';
//    links += '<a href="javascript:del(\'' + key + '\',\'' + mvName + '\')">Delete</a>';
//    return links;
//};

//function edit(key, mvName, Node) {
//    debugger;
//    var movieName = prompt("Update the movie name", mvName); // to keep things simple and old skool :D
//    if (movieName && movieName.length > 0) {
//        // build the FB endpoint to the item in movies collection
//        var updateMovieRef = buildEndPoint(key);
//        updateMovieRef.update({
//            CommunicationCount: mvName
//        });
//        updateMovieRef.update({
//            Total: mvName
//        });
//    }
//}

//function del(key, mvName) {
//    var response = confirm("Are certain about removing \"" + mvName + "\" from the list?");
//    if (response == true) {
//        // build the FB endpoint to the item in movies collection
//        var deleteMovieRef = buildEndPoint(key);
//        deleteMovieRef.remove();
//    }
//}


//// this will get fired on inital load as well as when ever there is a change in the data
//favMovies.on("value", function (snapshot) {
//    debugger;
//    var data = snapshot.val();
//    var list = [];
//    for (var key in data) {
//        if (data.hasOwnProperty(key)) {
//            name = data[key].name ? data[key].name : '';
//            if (name.trim().length > 0) {
//                list.push({
//                    name: name,
//                    key: key
//                })
//            }
//        }
//    }
//    // refresh the UI
//    refreshUI(list);
//});

