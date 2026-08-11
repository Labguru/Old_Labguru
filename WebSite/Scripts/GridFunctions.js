var masterTable;var Mastergrid;var editedRow;
function GetGridObject(sender, eventArgs) {masterTable = sender.get_masterTableView();Mastergrid = sender;}
function AddNewRow(grd) {var Grid = $find(grd.id);masterTable = Grid.get_masterTableView();if (masterTable.get_dataItems().length == 0 && masterTable.get_isItemInserted() == false) {masterTable.fireCommand("InitInsert", 0);}}
function InsertAndCancel(grd, index, itemCount) {var Grid = $find(grd);masterTable = Grid.get_masterTableView();if (event.keyCode == 27) {masterTable.cancelInsert();event.keyCode = 0;Grid.focus;}if (event.keyCode == 89 && event.ctrlKey == true) {fireCommand(grd, index, itemCount);}}
function fireCommand(grd, index, itemCount) {var Grid = $find(grd);masterTable = Grid.get_masterTableView();if (index == -1) {masterTable.fireCommand("PerformInsert");}else {masterTable.fireCommand("Update", index);}}
function MoveRight(grd, index, itemCount) {if (event.keyCode == 9 && event.shiftKey == false) {fireCommand(grd, index, itemCount);}}
function AddNewItem(index, itemCount) {if (index == -1) {masterTable.fireCommand("InitInsert");}else if (parseInt(index) + 1 == itemCount) {masterTable.fireCommand("InitInsert");}}
function GetItemIndex(sender, eventArgs) {editedRow = eventArgs.get_itemIndexHierarchical();if (masterTable.PageCount > 1) {if ((parseInt(editedRow) + 1) == masterTable.PageSize) {document.getElementById("hdfSoftwareSubComponentID").value = parseInt(editedRow) + 1;document.getElementById("btnGetData").click();}if (editedRow == 0 && event.keyCode != 71) {document.getElementById("hdfSoftwareSubComponentID").value = editedRow;document.getElementById("btnGetData").click();}}var grid = document.getElementById("grdItemInformation");}
var varItemEdited = false;
function UpdateClick(sender, eventArgs) {
    masterTable = sender.get_masterTableView();
    Mastergrid = sender;
    if (masterTable.get_isItemInserted() == false && Mastergrid._editIndexes.length == 0) {
        if (event.keyCode == 69 && event.shiftKey == true) {
            if (editedRow != null) {
                if (masterTable._dataItems[editedRow]._element.cells[0].childNodes[0].disabled == false) {
                    masterTable.fireCommand("Edit", editedRow);
                    varItemEdited = true;
                }
            }
        }

        if (event.keyCode == 68 && event.shiftKey == true) {
            if (editedRow != null) {
                masterTable.fireCommand("Delete", editedRow);
            }
        }
    }
    if (event.keyCode == 85 && event.shiftKey == true) {
        if (editedRow != null) {
            masterTable.fireCommand("Update", editedRow);
        }
    }
    //}
}


function RowCreated(sender, eventArgs) {
    var dataItem = eventArgs.get_gridDataItem();
    for (var i = 0; i < dataItem.get_element().cells.length; i++) {
        dataItem._element.cells[i].onmouseover = function() {
            this.className = "HoverClass"; 
        };
        dataItem.get_element().cells[i].onmouseout = function() {
            var cssName = this.selected ? "HoverClass" : "DefaultClass"
            this.className = cssName;
            return;
        };
        dataItem.get_element().cells[i].onclick = function() {
            this.selected = this.selected == true ? false : true;
            this.className = "ClickClass";
        };
    }
}
//varRate, varQuantity, varTotalAmount
function GetActualRate() {

    var args = GetActualRate.arguments;

    if (args[0].value != "" && args[1].value != "") {
        args[2].value = args[0].value * args[1].value;

    }
}

function Search_Data(txt) {


    // if (txt.value != "" && txtChanged == true) {
    //txt.focus();
    // document.getElementById("btnGetData").click();
    // txtChanged = false;
    //  for (i = 0; i < masterTable._columnsInternal.length; i++) {

    // alert(masterTable._columnsInternal[1]._data.UniqueName);
    //masterTable._columnsInternal[i]._owner.HeaderRow.tabIndex = -1;
    //   }
    // masterTable._columnsInternal[2]._element.focus;
    //var a=   masterTable._columnsInternal[5]._element.focus;
    //  }
}
var txtChanged = false;
function CheckChange(txt) {

    txtChanged = true;
}


function MoveNext(a) {
    //    var objParent = parent;
    //    for (var i = 0; i <= objParent.ChildNodes; i++)
    //        if (child.id == e.id) {
    //        objParent.childNodes[i + 1].focus();
    //        break;
    a.focus();
}

function Saving_Validation1() {

    if (masterTable.get_isItemInserted() == true || Mastergrid._editIndexes.length != 0) {
        alert("Row in Edit Mode");
    }
}
function Saving_Validation1() {

    if (masterTable._data.VirtualItemCount == 0) {
        alert("Insufficient row in grid");
    }
    if (masterTable._data.VirtualItemCount > 0) {
        var DataItems = masterTable.get_dataItems()
        for (i = 0; i < DataItems.length; i++) {

            if (DataItems[i]._element.cells[1].childNodes[0].alt) {

            }
            //alert(DataItems[i]._element.cells[1].childNodes[0].alt);
            if (i == 9) {
                // setPage(i);
                // Saving_Validation1();
            }
        }

    }
}

function setPage(i) {
    document.getElementById("hdfSoftwareSubComponentID").value = parseInt(i) + 1;
    document.getElementById("btnGetData").click();
}
   
function SetItemCode(sender, eventArgs) {
    var grid = sender;
    var MasterTable = grid.get_masterTableView();
    var row = MasterTable.get_dataItems()[eventArgs.get_itemIndexHierarchical()];
    editedRow = eventArgs.get_itemIndexHierarchical();

    if (masterTable.get_isItemInserted() == false && sender.isInEditModeByHierarchicalIndex(editedRow) == false) {
        var row = MasterTable.get_dataItems()[eventArgs.get_itemIndexHierarchical()];
        if (document.getElementById("hdfItemCommandLabelName") != null) {
            arr = document.getElementById("hdfItemCommandLabelName").value.split(",");
            if (arr.length > 1) {
                var cell = MasterTable.getCellByColumnUniqueName(row, arr[0]).innerHTML;
                document.getElementById(arr[1]).innerText = cell;
            }
        }
    }
}

var varOperator1ClientID = "";
var varOperator2ClientID = "";
function Calculation() {

    args = Calculation.arguments;

    if (document.getElementById(varOperator1ClientID).value != "" && document.getElementById(varOperator2ClientID).value != "") {
        args[1].value = document.getElementById(varOperator1ClientID).value * document.getElementById(varOperator2ClientID).value; //document.getElementById(document.getElementById('hdfOperator1').value).value * args[2].value;

    }
}





function Check_For_Grid_Sufficient_Row_Information(grd, varDelete_Column_ColumnIndex, varIgnoreDeleteCol, msg) {
//    varDeleteColumnCount = 0;
//    if (masterTable._data.VirtualItemCount == 0) {
//        alert(msg);
//        return false;
//    }
//    if (varIgnoreDeleteCol == false) {
//        var DataItems = masterTable.get_dataItems();
//        for (i = 0; i < DataItems.length; i++) {
//            if (DataItems[i]._element.cells[varDelete_Column_ColumnIndex] == true) {
//                varDeleteColumnCount++;
//            }
//            if (varDeleteColumnCount == DataItems.length) {
//                alert(msg);
//                return false;
//            }
//        }
//    }
    return true;
}


function Check_For_Grid_Repeated_Rows(grd, varDelete_Column_ColumnIndex, varIgnoreDeleteCol, varRepeatedRowColIndex, msg) {
//    var Grid = $find(grd);
//    var masterTable = Grid.get_masterTableView();
//    var DataItems = masterTable.get_dataItems()
//    var varTotalColumnCount = masterTable._columnsInternal.length;
//    var varMatchedColumnCount;
//    var varArrayCounter;
//    arr = varRepeatedRowColIndex.split(",");
//    alert(grd);


//    if (arr.length == 0) {
//        if (varIgnoreDeleteCol) {
//            for (varLoop1 = 0; varLoop1 < DataItems.length; varLoop1++) {
//                for (varLoop2 = varLoop1 + 1; varLoop2 < DataItems.length; varLoop2++) {
//                    varMatchedColumnCount = 0;
//                    for (varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++) {
//                        if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue) {
//                            varMatchedColumnCount++;
//                        }
//                        if (varMatchedColumnCount == varTotalColumnCount) {
//                            alert(msg);
//                            return false;
//                        }
//                    }
//                }
//            }
//        }
//        //Consider delete column
//        else {
//            for (varLoop1 = 0; varLoop1 < DataItems.length; varLoop1++) {
//                for (varLoop2 = varLoop1 + 1; varLoop2 < DataItems.length; varLoop2++) {
//                    varMatchedColumnCount = 0;
//                    for (varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++) {
//                        if (varColumnLoop == varDelete_Column_ColumnIndex) {
//                            if (DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue == true) {
//                                break;
//                            }
//                        }

//                        if (varColumnLoop == varDelete_Column_ColumnIndex) {
//                            if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == true) {
//                                break;
//                            }
//                        }

//                        if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue) {
//                            varMatchedColumnCount++;
//                        }

//                        if (varMatchedColumnCount == varTotalColumnCount) {
//                            alert(msg);
//                            return false;
//                        }
//                    }
//                }
//            }
//        }
//    }
//    else {
//        if (varIgnoreDeleteCol == true) {

//            for (varLoop1 = 0; varLoop1 < DataItems.length; varLoop1++) {
//                for (varLoop2 = varLoop1 + 1; varLoop2 < DataItems.length; varLoop2++) {
//                    varMatchedColumnCount = 0;
//                    varArrayCounter = 0;

//                    for (varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++) {
//                        if ((varArrayCounter + 1 <= arr.length)) {
//                            if (varColumnLoop == arrArg_ColIndex[varArrayCounter]) {
//                                varArrayCounter++;
//                                if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue) {
//                                    varMatchedColumnCount++;
//                                }
//                                if (varMatchedColumnCount == arr.length) {
//                                    alert(msg);
//                                    return false;
//                                }
//                            }
//                        }
//                    }
//                }
//            }

//        }
//        else {
//            for (varLoop1 = 0; varLoop1 < DataItems.length; varLoop1++) {

//                for (varLoop2 = varLoop1 + 1; varLoop2 < DataItems.length; varLoop2++) {
//                    varMatchedColumnCount = 0;
//                    varArrayCounter = 0;

//                    for (varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++) {

//                        if ((varArrayCounter + 1 <= arr.length)) {


//                            if (varColumnLoop == varDelete_Column_ColumnIndex) {
//                                if (DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue == true) {
//                                    break;
//                                }
//                            }

//                            if (varColumnLoop == varDelete_Column_ColumnIndex) {
//                                if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == true) {
//                                    break;
//                                }
//                            }

//                            if (varColumnLoop == arr[varArrayCounter]) {
//                                varArrayCounter++;

//                                if (DataItems[varLoop1]._element.cells[varColumnLoop].childNodes[0].nodeValue == DataItems[varLoop2]._element.cells[varColumnLoop].childNodes[0].nodeValue) {
//                                    varMatchedColumnCount++;
//                                }
//                                if (varMatchedColumnCount == arr.length) {
//                                    alert(msg);
//                                    return false;
//                                }
//                            }
//                        }
//                    }
//                }
//            }
//        }

//    }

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

function GridEditUpdateDelete(keycode, masterTable, Mastergrid) {

    if (editedRow != null) {
        // control +1
        if ((keycode == 49 || keycode == 97) && event.ctrlKey == true) {
            if (masterTable.get_isItemInserted() == true) {
                masterTable.fireCommand("PerformInsert");
            }
            else if (masterTable.get_isItemInserted() == false && Mastergrid._editIndexes.length != 0) {
                masterTable.fireCommand("Update", editedRow);
            }
        }
        // control +2
        else if (masterTable.get_isItemInserted() == false && Mastergrid._editIndexes.length == 0 && (keycode == 50 || keycode == 98) && event.ctrlKey == true) {
            if (masterTable._dataItems[editedRow]._element.cells[0].childNodes[0].disabled == false) {
                masterTable.fireCommand("Edit", editedRow);
            }
        }
        // control +3
        else if ((masterTable.get_isItemInserted() == true || Mastergrid._editIndexes.length != 0) && (keycode == 51 || keycode == 99) && event.ctrlKey == true) {
            if (masterTable.get_isItemInserted() == true) {
                masterTable.cancelInsert();
            } else {
                masterTable.cancelUpdate(editedRow);
            }
        }
        // control +4
        else if (masterTable.get_isItemInserted() == false && Mastergrid._editIndexes.length == 0 && (keycode == 52 || keycode == 100) && event.ctrlKey == true) {
            masterTable.fireCommand("Delete", editedRow);
        }
    }
}
     