var favMovies = new Firebase('https://illusion-messenger.firebaseio.com/');

var config = {
    apiKey: "AIzaSyAFDZ9UPTMiDTjT4qAG0d9uVeOdhL-2PBw",
    authDomain: "illusion-messenger.firebaseapp.com",
    databaseURL: "https://illusion-messenger.firebaseio.com",
    storageBucket: "illusion-messenger.appspot.com"
};
firebase.initializeApp(config);
var database = firebase.database();

function buildEndPoint(key) {
    return new Firebase('https://illusion-messenger.firebaseio.com/' + key);
}
function Set_Chat_Firebase(varPath, varValue) {
    debugger;  
    database.ref(varPath).set(varValue);
}
function Set_GroupChat_Firebase(varGroupCode, varMessage, varTopicCode, varCreateAt) {
    debugger;

    var Child = "/Communications" + "/" + varGroupCode + "/" + varTopicCode + "/Chat/";
    var updateMovieRef = buildEndPoint(Child);

    var varFrom = 'System'
    var varUserID = 0
    var varURL = false
    var varHasAttachement = false
    var varMessageType = "Text"
    var varMessageLanguage = 'en'

    updateMovieRef.push({
        Message: varMessage,
        CreateAt: varCreateAt,
        MessageType: varMessageType,
        HasAttachement: varHasAttachement,
        From: varFrom,
        UserID: varUserID,
        MessageLanguage:varMessageLanguage,
        URL: varURL,
        Status: 0,
        TopicCode:varTopicCode,
        Read: "",        
        Translation: ({
            en: varMessage           
        })
    });
}