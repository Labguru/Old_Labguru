function Saving_Validation() {
    args = Saving_Validation.arguments;

    var tabStrip = $find(args[1]);
    var counter = 5;
    var TotalLength;
    var varCompField;
    var TabIndex;
    for (i = 0; i < args[0].length; i++) {

        if (args[0][i].id.lastIndexOf("_Input") != -1) {
            varCompField = $find(args[0][i].id.substring(0, args[0][i].id.length - args[0][i].id.substring(args[0][i].id.lastIndexOf("__") + 1, args[0][i].id.length).length));
            TotalLength = args[0][i].id.substring(0, args[0][i].id.length - args[0][i].id.substring(args[0][i].id.lastIndexOf("_") + 1, args[0][i].id.length).length).length;
            TabIndex = args[0][i].id.substring(args[0][i].id.indexOf("_") + 1, args[0][i].id.lastIndexOf("_Input") - 1);
        }
        else {
            varCompField = $find(args[0][i].id);
            TotalLength = args[0][i].id.length;
            TabIndex = args[0][i].id.substring(args[0][i].id.indexOf("_") + 1, args[0][i].id.lastIndexOf("_"));
        }
        if (varCompField != null && (parseInt)(args[0][i].id.lastIndexOf("_")) + 1 == TotalLength) {

            if (args[0][i].id.lastIndexOf("txt") == 0) {
                if (varCompField.get_value() == "") {
                    alert(args[counter]);
                    if (TabIndex != "" && TabIndex != "_") {
                        tabStrip.get_allTabs()[TabIndex].set_selected(true);
                    }
                    varCompField.focus();
                    return false;
                }
            }
            if (args[0][i].id.lastIndexOf("cmb") == 0) {
                if (varCompField.get_text() == "") {
                    alert(args[counter]);
                    if (TabIndex != "" && TabIndex != "_") {
                        tabStrip.get_allTabs()[TabIndex].set_selected(true);
                    }
                    varCompField.get_inputDomElement().focus();
                    return false;

                }
            }
            if (args[0][i].id.lastIndexOf("dtp") == 0) {
                if (varCompField.get_selectedDate() == null) {
                    alert(args[counter]);
                    if (TabIndex != "" && TabIndex != "_") {
                        tabStrip.get_allTabs()[TabIndex].set_selected(true);
                    }
                    varCompField.get_dateInput().focus();
                    return false;
                }
            }

            counter++;

        }


    }


    return true;
}

function GetDetail_Saving_Validation(msg1,msg2) {
    var varOrganizationUnit = $find("txtOrganizationUnitCode_");
    var varDeliveryMode = $find("cmbDeliveryMode_");

    if (varDeliveryMode.get_value() == 0) {        
            alert(msg2);
            varDeliveryMode.get_inputDomElement().focus();
            return false;
        }
        if (varOrganizationUnit.get_value() == "") {
            alert(msg1);
            varOrganizationUnit.focus();
            return false;
        }  
        return true;
    }
    
    function ConvertToDateTime(varSelectedDate) {
        
        arr = varSelectedDate.split("/");
        if (arr.length > 2) {
            var dt1 = arr[1];
            var mon1 = arr[0];
            var yr1 = arr[2].substring(0, 4);
            temp1 = mon1 + "/" + dt1 + "/" + yr1;
            var cfd = Date.parse(temp1);
            var date1 = new Date(cfd);
            return date1;
        }

//        arr = varSelectedDate.split("-");
//        if (arr.length > 2) {
//            var dt1 = arr[1];
//            var mon1 = arr[0];
//            var yr1 = arr[2].substring(0, 4);
//            temp1 = mon1 + "/" + dt1 + "/" + yr1;

//            var cfd = Date.parse(temp1);
//            var date1 = new Date(cfd);
//            return date1;
//        }
//        arr = varSelectedDate.split(".");
//        if (arr.length > 2) {
//            var dt1 = arr[1];
//            var mon1 = arr[0];
//            var yr1 = arr[2].substring(0, 4);
//            temp1 = mon1 + "/" + dt1 + "/" + yr1;

//            var cfd = Date.parse(temp1);
//            var date1 = new Date(cfd);
//            return date1;
//        }         
}

function ValidateTransactionDate(
    varTabStrip,
    varTransactionDate,
    varEntryDate,
    varTransactionDateLabel,
    varEntryDateLabel,
    varServerDate,
    varLoginFinYearStartingDate,
    varLoginFinYearEndingDate,
    varNullDate,
    varOUCalendarStartingDate,
    varNumEffectiveFrom,
    varNumEffectiveTo,
    varNumberingSystem,
    varMsgFinacialYearDateViolation,    
    varMsgServerDateViolation,
    varMsgOUStartingDateViolation,
    VarNumMsgEffectiveFromToViolation
   ) {
       
    TabIndex = varTransactionDate.substring(varTransactionDate.indexOf("_") + 1, varTransactionDate.lastIndexOf("_"));
    var TransactionDate = $find(varTransactionDate);
    var EntryDate = $find(varEntryDate);
    var NumberingSystem = $find(varNumberingSystem);
    var tabStrip = $find(varTabStrip);

//tesing by ashok ***********
//    var ServerDate = $find(varServerDate);
//    var FYStartingDate = $find(varLoginFinYearStartingDate);
//    var FYEndingDate = $find(varLoginFinYearEndingDate);

//    if (varTransactionDate < varLoginFinYearStartingDate || varTransactionDate > varLoginFinYearEndingDate) {
//            if (TabIndex != "" && TabIndex != "_") {
//                tabStrip.get_allTabs()[TabIndex].set_selected(true);
//            }
//            TransactionDate.get_dateInput().focus();
//            alert(varTransactionDateLabel + " " + varMsgFinacialYearDateViolation);
//            return false;
//        }

    //tesing end ************
    
    if (TransactionDate.get_selectedDate() < ConvertToDateTime(varLoginFinYearStartingDate) || TransactionDate.get_selectedDate() > ConvertToDateTime(varLoginFinYearEndingDate)) {
        if (TabIndex != "" && TabIndex != "_") {
            tabStrip.get_allTabs()[TabIndex].set_selected(true);
        }
        TransactionDate.get_dateInput().focus();
        alert(varTransactionDateLabel + " " + varMsgFinacialYearDateViolation);
        return false;
    }
    else if (TransactionDate.get_selectedDate() > ConvertToDateTime(varServerDate)) {
        if (TabIndex != "" && TabIndex != "_") {
            tabStrip.get_allTabs()[TabIndex].set_selected(true);
        }
        TransactionDate.get_dateInput().focus();
        alert(varTransactionDateLabel + " " + varMsgServerDateViolation);
        return false;
    }
    else if (TransactionDate.get_selectedDate() < ConvertToDateTime(varOUCalendarStartingDate.value)) {
        if (TabIndex != "" && TabIndex != "_") {
            tabStrip.get_allTabs()[TabIndex].set_selected(true);
        }
         
        TransactionDate.get_dateInput().focus();
        alert(varTransactionDateLabel + " " + varMsgOUStartingDateViolation);
        return false;
    }
    else if (NumberingSystem._value != "-1") {
    if (TransactionDate.get_selectedDate() < ConvertToDateTime(varNumEffectiveFrom.value)) {
            if (TabIndex != "" && TabIndex != "_") {
                tabStrip.get_allTabs()[TabIndex].set_selected(true);
            }
            TransactionDate.get_dateInput().focus();
            alert(varTransactionDateLabel + " " + VarNumMsgEffectiveFromToViolation);
            return false;
        }
        else if (NumberingSystem._value != varNullDate && TransactionDate.get_selectedDate() > ConvertToDateTime(varNumEffectiveTo.value)) {
            if (TabIndex != "" && TabIndex != "_") {
                tabStrip.get_allTabs()[TabIndex].set_selected(true);
            }
            TransactionDate.get_dateInput().focus();
            alert(varTransactionDateLabel + " " + VarNumMsgEffectiveFromToViolation);
            return false;
        }
    }
    if (EntryDate.get_selectedDate() > ConvertToDateTime(varServerDate)) {
        if (TabIndex != "" && TabIndex != "_") {
            tabStrip.get_allTabs()[TabIndex].set_selected(true);
        }
        EntryDate.get_dateInput().focus();
        alert(varEntryDateLabel + " " + varMsgServerDateViolation);
        return false;
    }
    else if (EntryDate.get_selectedDate() < ConvertToDateTime(varOUCalendarStartingDate.value)) {
        if (TabIndex != "" && TabIndex != "_") {
            tabStrip.get_allTabs()[TabIndex].set_selected(true);
        }
        EntryDate.get_dateInput().focus();
        alert(varEntryDateLabel + " " + varMsgOUStartingDateViolation);
        return false;
    }
    return true;
}

function NumberingSystemCheck(varNumberingSystem,varTab, varTransactionNumber, varMsg) {

    var varNumberingSystem = $find(varNumberingSystem);
    var varTransactionNumber = $find(varTransactionNumber);
    var tabStrip = $find(varTab);
    if (tabStrip != null) {
        var TabIndex = varNumberingSystem._uniqueId.substring(varNumberingSystem._uniqueId.lastIndexOf("_") + 1, varNumberingSystem._uniqueId.lastIndexOf("_"));
    }
     if (varNumberingSystem.get_value() == -1) {

        if (varTransactionNumber.get_value() == "") {
            alert(varMsg);
           // if (TabIndex != null && TabIndex != "" && TabIndex != "_") {
                tabStrip.get_allTabs()[0].set_selected(true);
           // }
            varTransactionNumber.focus();
            return false;
        }
    }
}

//function JobEntryConditionalCheck(varTabStrip,varMsgReferenceImpressionNo, varMsgBadImpression, varMsgRedoResason, varMsgCorrectionReason, varMsgExpectedDeleivaryDate, varServerDate, varIsBadImpression) {

//    var JobEntry_Redo = 3038;
//    var JobEntry_Correction = 3040;
//    var varJobType = $find("cmbJobTypeSoftwareSubComponent_0_");
//    var tabStrip = $find(varTabStrip);
//    var varRefImpression = $find("txtReferenceImpressionNo");
//    var varBadImpression = $find("txtBadReasonCode");
//    var varRedoReason = $find("txtRedoReasonCode");
//    var varCorrectionReason = $find("txtCorrectionReasonCode");
//    var varExpectedDeliveryDate = $find("dtpExpectedDeliveryDate_1_");
//    var varTransactiondate = $find("dtpTransactiondate_0_");


//    if (varJobType.get_value() == JobEntry_Redo){// || varJobType.get_value() == JobEntry_Correction) {

//        if (varRefImpression.get_value() == "") {
//            alert(varMsgReferenceImpressionNo);
//            tabStrip.get_allTabs()[0].set_selected(true);
//            varRefImpression.focus();
//            return false;
//        }
//    }
//    if (varIsBadImpression.checked == true) {

//        if (varBadImpression.get_value() == "") {
//            alert(varMsgBadImpression);
//            tabStrip.get_allTabs()[4].set_selected(true);
//            varBadImpression.focus();
//            return false;
//        }
//    }

//    if (varJobType.get_value() == JobEntry_Redo) {

//        if (varRedoReason.get_value() == "") {
//            alert(varMsgRedoResason);
//            tabStrip.get_allTabs()[4].set_selected(true);
//            varRedoReason.focus();
//            return false;
//        }
//    }
//    if (varJobType.get_value() == JobEntry_Correction) {

//        if (varCorrectionReason.get_value() == "") {
//            alert(varMsgRedoResason);
//            tabStrip.get_allTabs()[4].set_selected(true);
//            varCorrectionReason.focus();
//            return false;
//        }
//    }

//    if (varExpectedDeliveryDate.get_selectedDate() < varServerDate || varExpectedDeliveryDate.get_selectedDate() < varTransactiondate.get_selectedDate()) {
//        alert(varMsgExpectedDeleivaryDate);
//        tabStrip.get_allTabs()[1].set_selected(true);
//        varExpectedDeliveryDate.get_dateInput().focus();
//        return false;
//    }
//    return true;
//}

function JobEntryConditionalCheck(varTabStrip, varMsgReferenceImpressionNo, varMsgBadImpression, varMsgRedoResason, varMsgCorrectionReason,varIsBadImpression) {

    var JobEntry_Redo = 3038;
    var JobEntry_Correction = 3040;
    var varJobType = $find("cmbJobTypeSoftwareSubComponent_0_");
    var tabStrip = $find(varTabStrip);
    var varRefImpression = $find("txtReferenceImpressionNo");
    var varBadImpression = $find("txtBadReasonCode");
    var varRedoReason = $find("txtRedoReasonCode");
    var varCorrectionReason = $find("txtCorrectionReasonCode");


    if (varJobType.get_value() == JobEntry_Redo) {// || varJobType.get_value() == JobEntry_Correction) {

        if (varRefImpression.get_value() == "") {
            alert(varMsgReferenceImpressionNo);
            tabStrip.get_allTabs()[0].set_selected(true);
            varRefImpression.focus();
            return false;
        }
    }
    if (varIsBadImpression.checked == true) {

        if (varBadImpression.get_value() == "") {
            alert(varMsgBadImpression);
            tabStrip.get_allTabs()[4].set_selected(true);
            varBadImpression.focus();
            return false;
        }
    }

    if (varJobType.get_value() == JobEntry_Redo) {

        if (varRedoReason.get_value() == "") {
            alert(varMsgRedoResason);
            tabStrip.get_allTabs()[4].set_selected(true);
            varRedoReason.focus();
            return false;
        }
    }
    if (varJobType.get_value() == JobEntry_Correction) {

        if (varCorrectionReason.get_value() == "") {
            alert(varMsgRedoResason);
            tabStrip.get_allTabs()[4].set_selected(true);
            varCorrectionReason.focus();
            return false;
        }
    }

//    if (varExpectedDeliveryDate.get_selectedDate() < varServerDate || varExpectedDeliveryDate.get_selectedDate() < varTransactiondate.get_selectedDate()) {
//        alert(varMsgExpectedDeleivaryDate);
//        tabStrip.get_allTabs()[1].set_selected(true);
//        varExpectedDeliveryDate.get_dateInput().focus();
//        return false;
//    }
    return true;
}

function JobOutDeliveryMode(varMsgCourier, varMsgTrackingNo) {

    var JobType_Courier = 1;
    var JobType_DeliveryBoy = 2;
    var varDeliveryMode = $find("cmbDeliveryMode_");
    var varCourier = $find("txtCouriercode");
    var varTrackingNo = $find("txttrackingno");

    if (varDeliveryMode.get_value() == JobType_Courier) {

        if (varCourier.get_value() == "") {
            alert(varMsgCourier);
            varCourier.focus();
            return false;
        }
        if (varTrackingNo.get_value() == "") {
            alert(varMsgTrackingNo);
            varTrackingNo.focus();
            return false;
        }
    }

    return true;
}   

function CheckForIsItemInserted(grd, msg) {
    var Grid = $find(grd);
    var masterTable = Grid.get_masterTableView();
    if (masterTable.get_isItemInserted() == true) {
        alert(msg);
        return false;
    }
    if (Mastergrid.isInEditModeByHierarchicalIndex(editedRow) == true) {
        alert(msg);
        return false;
    }
    return true;
}

function Check_For_Grid_Sufficient_Row_Information(grd, varDelete_Column_ColumnIndex, varIgnoreDeleteCol, msg) {
//    var Grid = $find(grd);
//    var masterTable = Grid.get_masterTableView();
//    varDeleteColumnCount = 0;
//    if (masterTable._data.VirtualItemCount == 0) {
//        alert(msg);
//        return false; // return true; CHANGES BY ASHOK
//    }
//    if (varIgnoreDeleteCol == false) {
//        var DataItems = masterTable.get_dataItems();
//        for (i = 0; i < DataItems.length; i++) {
//            if (DataItems[i]._element.cells[varDelete_Column_ColumnIndex] == true) {
//                varDeleteColumnCount++;
//            }  
//            if (varDeleteColumnCount == DataItems.length) {
//                alert(msg);
//                return false; // return true; CHANGES BY ASHOK
//            }
//        }
//    }
    return true;
}


function Check_For_Grid_Repeated_Rows(grd,varDelete_Column_ColumnIndex, varIgnoreDeleteCol, varRepeatedRowColIndex, msg) {
    var Grid = $find(grd);
    var masterTable = Grid.get_masterTableView();
    var DataItems = masterTable.get_dataItems()
    var varTotalColumnCount = masterTable._columnsInternal.length;
    var varMatchedColumnCount;
    var varArrayCounter;
    arr = varRepeatedRowColIndex.split(",");
    //alert(grd);


    if (arr.length == 0) {
        if (varIgnoreDeleteCol) {
            for (varLoop1 = 0; varLoop1 < DataItems.length; varLoop1++) {
                for (varLoop2 = varLoop1 + 1; varLoop2 < DataItems.length; varLoop2++) {
                    varMatchedColumnCount = 0;
                    for (varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++) {
                        if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue) {
                            varMatchedColumnCount++;
                        }
                        if (varMatchedColumnCount == varTotalColumnCount) {
                            alert(msg);
                            return false;
                        }
                    }
                }
            }
        }
        //Consider delete column
        else {
            for (varLoop1 = 0; varLoop1 < DataItems.length; varLoop1++) {
                for (varLoop2 = varLoop1 + 1; varLoop2 < DataItems.length; varLoop2++) {
                    varMatchedColumnCount = 0;
                    for (varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++) {
                        if (varColumnLoop == varDelete_Column_ColumnIndex) {
                            if (DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue == true) {
                                break;
                            }
                        }

                        if (varColumnLoop == varDelete_Column_ColumnIndex) {
                            if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == true) {
                                break;
                            }
                        }

                        if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue) {
                            varMatchedColumnCount++;
                        }

                        if (varMatchedColumnCount == varTotalColumnCount) {
                            alert(msg);
                            return false;
                        }
                    }
                }
            }
        }
    }
    else {
        if (varIgnoreDeleteCol == true) {

            for (varLoop1 = 0; varLoop1 < DataItems.length; varLoop1++) {
                for (varLoop2 = varLoop1 + 1; varLoop2 < DataItems.length; varLoop2++) {
                    varMatchedColumnCount = 0;
                    varArrayCounter = 0;

                    for (varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++) {
                        if ((varArrayCounter + 1 <= arr.length)) {
                            if (varColumnLoop == arrArg_ColIndex[varArrayCounter]) {
                                varArrayCounter++;
                                if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue) {
                                    varMatchedColumnCount++;
                                }
                                if (varMatchedColumnCount == arr.length) {
                                    alert(msg);
                                    return false;
                                }
                            }
                        }
                    }
                }
            }

        }
        else {
            for (varLoop1 = 0; varLoop1 < DataItems.length; varLoop1++) {

                for (varLoop2 = varLoop1 + 1; varLoop2 < DataItems.length; varLoop2++) {
                    varMatchedColumnCount = 0;
                    varArrayCounter = 0;

                    for (varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++) {

                        if ((varArrayCounter + 1 <= arr.length)) {


                            if (varColumnLoop == varDelete_Column_ColumnIndex) {
                                if (DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue == true) {
                                    break;
                                }
                            }

                            if (varColumnLoop == varDelete_Column_ColumnIndex) {
                                if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == true) {
                                    break;
                                }
                            }

                            if (varColumnLoop == arr[varArrayCounter]) {
                                varArrayCounter++;

                                if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue) {
                                    varMatchedColumnCount++;
                                }
                                if (varMatchedColumnCount == arr.length) {
                                    alert(msg);
                                    return false;
                                }
                            }
                        }
                    }
                }
            }
        }

    }

    return true;
}

function Check_For_Grid_Information_Selected(varSelect_ColumnIndex, msg) {
    var DataItems = masterTable.get_dataItems();
    for (i = 0; i < DataItems.length; i++) {
        if (DataItems[i]._element.cells[varSelect_ColumnIndex].childNodes[0].childNodes[0].status == true) {
            return true;
        }
    }
    alert(msg);
    return false;

}

//new grid Repeadted Row for Impression Numbner

function Check_For_Grid_Repeated_Rows_For_ImpressionNumber(grd, IsTrueDelete , evarDelete_Column_ColumnIndex, varIgnoreDeleteCol, varRepeatedRowColIndex, msg) {
    var Grid = $find(grd);
    var masterTable = Grid.get_masterTableView();
    var DataItems = masterTable.get_dataItems();
    var varTotalColumnCount = masterTable._columnsInternal.length;
    var varMatchedColumnCount;
    var varArrayCounter;
    myarr = IsTrueDelete.split(",");
    //arr = masterTable._columnsInternal.length
    arr = varRepeatedRowColIndex.split(",");   
    if (arr.length != 0) {
        for (varLoop1 = 0; varLoop1 < masterTable._columnsInternal.length; varLoop1++) {
            if (Boolean.parse(myarr[varLoop1]) == false) {
                for (varLoop2 = 0; varLoop2 < masterTable._columnsInternal.length; varLoop2++) {                    
                        if (varLoop1 != varLoop2) {
                            if (Boolean.parse(myarr[varLoop2]) == false) {
                                if (DataItems[varLoop1].get_cell(arr[0]).innerHTML == DataItems[varLoop2].get_cell(arr[0]).innerHTML) {
                                    if (DataItems[varLoop1].get_cell(arr[1]).innerHTML == 0 || DataItems[varLoop2].get_cell(arr[1]).innerHTML == 0) {
                                        alert(msg);
                                        return false;
                                    }
                                    if (DataItems[varLoop1].get_cell(arr[1]).innerHTML == DataItems[varLoop2].get_cell(arr[1]).innerHTML) {
                                        if (DataItems[varLoop1].get_cell(arr[2]).innerHTML == 0 || DataItems[varLoop2].get_cell(arr[2]).innerHTML == 0) {
                                            alert(msg);
                                            return false;
                                        }
                                        if (DataItems[varLoop1].get_cell(arr[2]).innerHTML == DataItems[varLoop2].get_cell(arr[2]).innerHTML) {
                                            alert(msg);
                                            return false;
                                        }
                                    }
                                }
                            }
                        }
                }
            }//end if
        }
    }
}
    
// date validation by ashok
//var dateFormat = function() {
//    var token = /d{1,4}|m{1,4}|yy(?:yy)?|([HhMsTt])\1?|[LloSZ]|"[^"]*"|'[^']*'/g,
//		timezone = /\b(?:[PMCEA][SDP]T|(?:Pacific|Mountain|Central|Eastern|Atlantic) (?:Standard|Daylight|Prevailing) Time|(?:GMT|UTC)(?:[-+]\d{4})?)\b/g,
//		timezoneClip = /[^-+\dA-Z]/g,
//		pad = function(val, len) {
//		    val = String(val);
//		    len = len || 2;
//		    while (val.length < len) val = "0" + val;
//		    return val;
//		};

//    // Regexes and supporting functions are cached through closure
//    return function(date, mask, utc) {
//        var dF = dateFormat;

//        // You can't provide utc if you skip other args (use the "UTC:" mask prefix)
//        if (arguments.length == 1 && Object.prototype.toString.call(date) == "[object String]" && !/\d/.test(date)) {
//            mask = date;
//            date = undefined;
//        }

//        // Passing date through Date applies Date.parse, if necessary
//        date = date ? new Date(date) : new Date;
//        if (isNaN(date)) throw SyntaxError("invalid date");

//        mask = String(dF.masks[mask] || mask || dF.masks["default"]);

//        // Allow setting the utc argument via the mask
//        if (mask.slice(0, 4) == "UTC:") {
//            mask = mask.slice(4);
//            utc = true;
//        }

//        var _ = utc ? "getUTC" : "get",
//			d = date[_ + "Date"](),
//			D = date[_ + "Day"](),
//			m = date[_ + "Month"](),
//			y = date[_ + "FullYear"](),
//			H = date[_ + "Hours"](),
//			M = date[_ + "Minutes"](),
//			s = date[_ + "Seconds"](),
//			L = date[_ + "Milliseconds"](),
//			o = utc ? 0 : date.getTimezoneOffset(),
//			flags = {
//			    d: d,
//			    dd: pad(d),
//			    ddd: dF.i18n.dayNames[D],
//			    dddd: dF.i18n.dayNames[D + 7],
//			    m: m + 1,
//			    mm: pad(m + 1),
//			    mmm: dF.i18n.monthNames[m],
//			    mmmm: dF.i18n.monthNames[m + 12],
//			    yy: String(y).slice(2),
//			    yyyy: y,
//			    h: H % 12 || 12,
//			    hh: pad(H % 12 || 12),
//			    H: H,
//			    HH: pad(H),
//			    M: M,
//			    MM: pad(M),
//			    s: s,
//			    ss: pad(s),
//			    l: pad(L, 3),
//			    L: pad(L > 99 ? Math.round(L / 10) : L),
//			    t: H < 12 ? "a" : "p",
//			    tt: H < 12 ? "am" : "pm",
//			    T: H < 12 ? "A" : "P",
//			    TT: H < 12 ? "AM" : "PM",
//			    Z: utc ? "UTC" : (String(date).match(timezone) || [""]).pop().replace(timezoneClip, ""),
//			    o: (o > 0 ? "-" : "+") + pad(Math.floor(Math.abs(o) / 60) * 100 + Math.abs(o) % 60, 4),
//			    S: ["th", "st", "nd", "rd"][d % 10 > 3 ? 0 : (d % 100 - d % 10 != 10) * d % 10]
//			};

//        return mask.replace(token, function($0) {
//            return $0 in flags ? flags[$0] : $0.slice(1, $0.length - 1);
//        });
//    };
//} ();

//// Some common format strings
//dateFormat.masks = {
//    "default": "ddd mmm dd yyyy HH:MM:ss",
//    shortDate: "m/d/yy",
//    mediumDate: "mmm d, yyyy",
//    longDate: "mmmm d, yyyy",
//    fullDate: "dddd, mmmm d, yyyy",
//    shortTime: "h:MM TT",
//    mediumTime: "h:MM:ss TT",
//    longTime: "h:MM:ss TT Z",
//    isoDate: "yyyy-mm-dd",
//    isoTime: "HH:MM:ss",
//    isoDateTime: "yyyy-mm-dd'T'HH:MM:ss",
//    isoUtcDateTime: "UTC:yyyy-mm-dd'T'HH:MM:ss'Z'"
//};

//// Internationalization strings
//dateFormat.i18n = {
//    dayNames: [
//		"Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat",
//		"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"
//	],
//    monthNames: [
//		"Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec",
//		"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"
//	]
//};

//// For convenience...
//Date.prototype.format = function(mask, utc) {
//    return dateFormat(this, mask, utc);
//};
//////


//function valDateFmt(datefmt) {
//    myOption = -1;
//    for (i = 0; i < datefmt.length; i++) { if (datefmt[i].checked) { myOption = i; } }
//    if (myOption == -1) { alert("You must select a date format"); return ' '; }
//    return datefmt[myOption].value;
//}

//function chkdate(objName) {
//    var strDatestyle = "US"; //United States date style
//    //var strDatestyle = "EU";  //European date style
//    var strDate;
//    var strDateArray;
//    var strDay;
//    var strMonth;
//    var strYear;
//    var intday;
//    var intMonth;
//    var intYear;
//    var booFound = false;
//    var datefield = objName;
//    var strSeparatorArray = new Array("-", "/", ".", " ");
//    var intElementNr;
//    var err = 0;
//    var strMonthArray = new Array(12);
//    strMonthArray[0] = "Jan";
//    strMonthArray[1] = "Feb";
//    strMonthArray[2] = "Mar";
//    strMonthArray[3] = "Apr";
//    strMonthArray[4] = "May";
//    strMonthArray[5] = "Jun";
//    strMonthArray[6] = "Jul";
//    strMonthArray[7] = "Aug";
//    strMonthArray[8] = "Sep";
//    strMonthArray[9] = "Oct";
//    strMonthArray[10] = "Nov";
//    strMonthArray[11] = "Dec";
//    //strDate = datefield.value;
//    strDate = datefield;
//    if (strDate.length < 1) {
//        return true;
//    }
//    for (intElementNr = 0; intElementNr < strSeparatorArray.length; intElementNr++) {
//        if (strDate.indexOf(strSeparatorArray[intElementNr]) != -1) {
//            strDateArray = strDate.split(strSeparatorArray[intElementNr]);
//            if (strDateArray.length != 3) {
//                err = 1;
//                return false;
//            }
//            else {
//                strDay = strDateArray[0];
//                strMonth = strDateArray[1];
//                strYear = strDateArray[2];
//                break;//new added
//            }
//            booFound = true;
//        }
//    }
//    if (booFound == false) {
//        if (strDate.length > 5) {
//            strDay = strDate.substr(0, 2);
//            strMonth = strDate.substr(2, 2);
//            strYear = strDate.substr(4);
//        }
//    }
//    if (strYear.length == 2) {
//        strYear = '20' + strYear;
//    }
//    // US style
//    if (strDatestyle == "US") {
//        strTemp = strDay;
//        strDay = strMonth;
//        strMonth = strTemp;
//    }
//    intday = parseInt(strDay, 10);
//    if (isNaN(intday)) {
//        err = 2;
//        return false;
//    }
//    intMonth = parseInt(strMonth, 10);
//    if (isNaN(intMonth)) {
//        for (i = 0; i < 12; i++) {
//            if (strMonth.toUpperCase() == strMonthArray[i].toUpperCase()) {
//                intMonth = i + 1;
//                strMonth = strMonthArray[i];
//                i = 12;
//            }
//        }
//        if (isNaN(intMonth)) {
//            err = 3;
//            return false;
//        }
//    }
//    intYear = parseInt(strYear, 10);
//    if (isNaN(intYear)) {
//        err = 4;
//        return false;
//    }
//    if (intMonth > 12 || intMonth < 1) {
//        err = 5;
//        return false;
//    }
//    if ((intMonth == 1 || intMonth == 3 || intMonth == 5 || intMonth == 7 || intMonth == 8 || intMonth == 10 || intMonth == 12) && (intday > 31 || intday < 1)) {
//        err = 6;
//        return false;
//    }
//    if ((intMonth == 4 || intMonth == 6 || intMonth == 9 || intMonth == 11) && (intday > 30 || intday < 1)) {
//        err = 7;
//        return false;
//    }
//    if (intMonth == 2) {
//        if (intday < 1) {
//            err = 8;
//            return false;
//        }
//        if (LeapYear(intYear) == true) {
//            if (intday > 29) {
//                err = 9;
//                return false;
//            }
//        }
//        else {
//            if (intday > 28) {
//                err = 10;
//                return false;
//            }
//        }
//    }
//    if (strDatestyle == "US") {
//        datefield.value = strMonthArray[intMonth - 1] + " " + intday + " " + strYear;
//    }
//    else {
//        datefield.value = intday + " " + strMonthArray[intMonth - 1] + " " + strYear;
//    }
//    return true;
//}
//function LeapYear(intYear) {
//    if (intYear % 100 == 0) {
//        if (intYear % 400 == 0) { return true; }
//    }
//    else {
//        if ((intYear % 4) == 0) { return true; }
//    }
//    return false;
//}
//function doDateCheck(from, to) {
//    if (Date.parse(from.value) <= Date.parse(to.value)) {
//        alert("The dates are valid.");
//    }
//    else {
//        if (from.value == "" || to.value == "")
//            alert("Both dates must be entered.");
//        else
//            alert("To date must occur after the from date.");
//    }
//}