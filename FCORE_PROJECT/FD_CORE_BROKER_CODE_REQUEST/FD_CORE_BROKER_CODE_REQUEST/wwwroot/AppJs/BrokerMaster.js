var qryresult;
$(document).ready(function () {
    ClearField();
    EnableField();
    getAddProof();
    getIDProof();

    $("#ID_Exp_date").css('display', 'none');
    $("#ADD_Exp_date").css('display', 'none')

    $('#dvBrokerStatus').hide()
    $('#dvbtnBrokerStatus').hide()
    $("#txtNewRecord").attr("disabled", "disabled");
    var UserId = $('#txtUserid').val();
    $('#txtCreatedBy').text(UserId);
    $('#ddlBrkStatus').val("A");
    $('#txtNewRecord').val("");

    $('#preloader').hide();
    $('#dvBrokerStatus').hide();
    $('#dvbtnBrokerStatus').hide();
    $('#dvAdoCode').hide();
    $('#dvAdoName').hide();
    $("#lblmsg").hide();
    $("#btnQuery").attr("disabled", "disabled");
    $("#btnDelete").attr("disabled", "disabled");
    $("#btnModify").attr("disabled", "disabled");
    $("#btnSave").attr("disabled", "disabled");
    $("#btnAdd").attr("disabled", "disabled");
    //$("#btnAdd").removeAttr("disabled");


    //DisableField();
    ExtendedAjaxCall('/BrokerMaster/getPaymentType', null, 'GET', function (result) {
        if (result !== null && typeof (result) !== 'undefined') {
            if (result.length > 0) {
                $('#ddlPaymentType').empty();
                $('#ddlPaymentType').append("<option value='-1' data-row='0'>Select</option>");
                $.each(result, function (i, row) {

                    $('#ddlPaymentType').append("<option value='" + row['CONFIG_CODE'] + "'>" + row['CONFIG_NAME'] + "</option>");
                });
                $("#ddlPaymentType option[value=W]").attr('selected', 'selected');

            } else {
                $("#SpanError").text("Something went wrong");
            }
        } else {

            $("#SpanError").text("Something went wrong");
        }
        $('#preloader').hide();
    }, null, function () {
        $('#preloader').show();
    }, null, true);
    ExtendedAjaxCall('/BrokerMaster/getAccountType', null, 'GET', function (result) {
        if (result !== null && typeof (result) !== 'undefined') {
            if (result.length > 0) {
                $('#ddlAccountType').empty();
                $('#ddlAccountType').append("<option value='-1' data-row='0'>Select</option>");
                $.each(result, function (i, row) {

                    $('#ddlAccountType').append("<option value='" + row['CONFIG_CODE'] + "'>" + row['CONFIG_NAME'] + "</option>");
                });
                $("#ddlAccountType option[value=10]").attr('selected', 'selected');
            } else {
                $("#SpanError").text("Something went wrong");
            }
        } else {
            $("#SpanError").text("Something went wrong");
        }
        $('#preloader').hide();
    }, null, function () {
        $('#preloader').show();
    }, null, true);

    ExtendedAjaxCall('/BrokerMaster/getADO', null, 'GET', function (result) {
        if (result !== null && typeof (result) !== 'undefined') {
            if (result.length > 0) {
                $('#ddlADOYesNo').empty();
                $('#ddlADOYesNo').append("<option value='-1' data-row='0'>Select</option>");
                $.each(result, function (i, row) {

                    $('#ddlADOYesNo').append("<option value='" + row['CONFIG_CODE'] + "'>" + row['CONFIG_NAME'] + "</option>");
                });
                $("#ddlADOYesNo option[value=N]").attr('selected', 'selected');

            } else {
                $("#SpanError").text("Something went wrong");
            }
        } else {

            $("#SpanError").text("Something went wrong");
        }
        $('#preloader').hide();
    }, null, function () {
        $('#preloader').show();
    }, null, true);

    ExtendedAjaxCall('/BrokerMaster/GetBrokerStatus', null, 'GET', function (result) {
        if (result !== null && typeof (result) !== 'undefined') {
            if (result.length > 0) {
                $('#ddlBrkStatus').empty();
                $('#ddlBrkStatus').append("<option value='-1' data-row='0'>Select</option>");
                $.each(result, function (i, row) {

                    $('#ddlBrkStatus').append("<option value='" + row['CONFIG_CODE'] + "'>" + row['CONFIG_NAME'] + "</option>");
                });
            } else {

                $("#SpanError").text("Something went wrong");
            }
        } else {

            $("#SpanError").text("Something went wrong");
        }
        $('#preloader').hide();
    }, null, function () {
        $('#preloader').show();
    }, null, true);

    ExtendedAjaxCall('/BrokerMaster/GetFormAccess', null, 'GET', function (result) {
        if (result !== null && typeof (result) !== 'undefined') {
            if (result.length > 0) {
                if (result[0]["ADD_FLG"] == "YES") {
                    $("#txtUserAccessLevel").text(result[0]["USER_FORM_ACCESS_LEVEL"]);
                }
            } else {
                $("#SpanError").text("Something went wrong");
            }
        } else {

            $("#SpanError").text("Something went wrong");
        }
        $('#preloader').hide();
    }, null, function () {
        $('#preloader').show();
    }, null, true);

});

$('#txtDOBInc').datetextentry();
$('#txtAMFIValidUpto').datetextentry();
$('#txtAgreementDt').datetextentry();




//$('#txtDOBInc').datetextentry({
//    on_blur: function () {

//        let DOBVerify = $('#txtDOBInc').val();
//        if (ageCalculator(DOBVerify) > 100) {
//            $("#SpanError").text("DOB should not be over 100");
//            $("#txtDOBInc").focus();
//            $("#lblmsg").show();
//            return false;
//        }

//        if (DateNotGreaterThanTodaysDate(DOBVerify) == false) {
//            $("#SpanError").text("DOB should be less than today's date");
//            $("#txtDOBInc").focus();
//            $("#lblmsg").show();
//            return false;
//        }
//    }
//});

function errorModalOpen(txt) {
    $('#SpanError').text(txt);
    /*$('#CmnMdlError').modal();*/
}
/*-----------Code select---------------- */



//$(function () {
//    var today = new Date();
//    var dd = today.getDate();
//    var mm = today.getMonth() + 1;
//    var yyyy = today.getFullYear();

//    if (dd < 10) {
//        dd = '0' + dd;
//    }
//    if (mm < 10) {
//        mm = '0' + mm;
//    }
//    var today = yyyy + '-' + mm + '-' + dd;
//    $('#txtDOBInc').datetextentry('set_date', today);
//});


$('#btnClosePopUp').on('click', function (e) {
    $('#mdlActivateModal').hide();

});
$('#btnActDeactCancel').on('click', function (e) {
    $('#mdlActivateModal').hide();

});
var BrokStatus = "";
$('#btnDelete').on('click', function (e) {
    BrokStatus = "X";
    $('#dvDeActivemsg').show();
    $('#dvActivemsg').hide();
    $('#mdlActivateModal').show();
});
$('#btnActive').on('click', function (e) {
    BrokStatus = "A";
    $('#dvActivemsg').show();
    $('#dvDeActivemsg').hide();
    $('#mdlActivateModal').show();
});

//CODE BY SHASHI

$("#ddlSelectedId").on('change', function () {
    if ($(this).val().toUpperCase() == 'DL' || $(this).val().toUpperCase() == 'PP') {
        $("#ID_Exp_date").css('display', 'block');
    }
    else {
        $("#ID_Exp_date").css('display', 'none');
    }
})

$("#ddlSelectedAddId").on('change', function () {
    if ($(this).val().toUpperCase() == 'DL' || $(this).val().toUpperCase() == 'PP') {

        $("#ADD_Exp_date").css('display', 'block');
    }
    else {
        $("#ADD_Exp_date").css('display', 'none');
    }
})



function getAddProof() {

    ExtendedAjaxCall('/BrokerMaster/getAddProof', null, 'GET', function (result) {
        if (result !== null && typeof (result) !== 'undefined') {
            if (result.length > 0) {
                $('#ddlSelectedAddId').empty();
                $('#ddlSelectedAddId').append("<option value='-1' data-row='0'>Select</option>");
                $.each(result, function (i, row) {

                    $('#ddlSelectedAddId').append("<option value='" + row['MISC_CD'] + "'>" + row['MISC_DESC'] + "</option>");
                });
                $("#ddlSelectedAddId option[value=N]").attr('selected', 'selected');

            } else {
                $("#SpanError").text("Something went wrong");
            }
        } else {

            $("#SpanError").text("Something went wrong");
        }
        $('#preloader').hide();
    }, null, function () {
        $('#preloader').show();
    }, null, true);


}

function getIDProof() {

    ExtendedAjaxCall('/BrokerMaster/getIDProof', null, 'GET', function (result) {
        if (result !== null && typeof (result) !== 'undefined') {
            if (result.length > 0) {
                $('#ddlSelectedId').empty();
                $('#ddlSelectedId').append("<option value='-1' data-row='0'>Select</option>");
                $.each(result, function (i, row) {

                    $('#ddlSelectedId').append("<option value='" + row['MISC_CD'] + "'>" + row['MISC_DESC'] + "</option>");
                });
                $("#ddlSelectedId option[value=N]").attr('selected', 'selected');

            } else {
                $("#SpanError").text("Something went wrong");
            }
        } else {

            $("#SpanError").text("Something went wrong");
        }
        $('#preloader').hide();
    }, null, function () {
        $('#preloader').show();
    }, null, true);


}

$('#btnActDeactBrokerMaster').on('click', function (e) {
    $('#mdlActivateModal').hide();
    var BrokerCode = $('#txtBrokerCode').val().toUpperCase();
    var ActiveStatus = BrokStatus.toUpperCase();
    var BrokerMaster_Bo = {};
    BrokerMaster_Bo.BrokerCode = BrokerCode;
    BrokerMaster_Bo.BrokerStatus = ActiveStatus;

    ExtendedAjaxCall('/BrokerMaster/ActiveDeactiveBrokMaster'
        , BrokerMaster_Bo
        , 'POST'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                if (result.result == "Record has been Saved") {
                    ClearField();
                    EnableField();
                    $("#SpanError").text("Broker status changed successfully.");
                    $("#lblmsg").show();
                    $('#dvBrokerStatus').hide()
                    $('#dvbtnBrokerStatus').hide()
                    $("#txtNewRecord").attr("disabled", "disabled");
                    $("#btnDelete").attr("disabled", "disabled");
                    //$("#btnAdd").removeAttr("disabled");
                    var UserId = $('#txtUserid').val();
                    $('#txtCreatedBy').text(UserId);
                    $('#ddlBrkStatus').val("A");
                    $("#txtBrokerCode").removeAttr("disabled");
                    $("#txtNewRecord").removeAttr("disabled");
                    $("#ddlBrkStatus").removeAttr("disabled");
                    $("#ModalCode").removeAttr("disabled");
                    $("#lblmsg").show();
                    $("#btnModify").attr("disabled", "disabled");
                    $("#btnDelete").attr("disabled", "disabled");
                    $("#btnSave").attr("disabled", "disabled");
                    //$("#btnAdd").removeAttr("disabled");
                    $("#dvbtnBrokerStatus").hide();
                    $("#txtBrokerGroupCD").removeAttr("disabled");
                    $("#ModalGroupCD").removeAttr("disabled");
                }
            }
            else {
                $("#SpanError").text(result.result);
                $("#lblmsg").show();
                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);
});

$('#ddlBrkStatus').on('change', function (e) {
    var BrkStatus = $('#ddlBrkStatus').val();
    if (BrkStatus == "A") {
        $('#dvActivemsg').show();
        $('#dvDeActivemsg').hide();
        $('#mdlActivateModal').show();

    }
    else if (BrkStatus == "X") {
        $('#dvDeActivemsg').show();
        $('#dvActivemsg').hide();
        $('#mdlActivateModal').show();
    }
    else {
        $("#SpanError").text("Please select broker status");
        $("#ddlBrkStatus").focus();
        $("#lblmsg").show();
        return false;
    }

});

$('#txtBrokerCode').on('change', function (e) {
    debugger;

    var Code = $('#txtBrokerCode').val().toUpperCase().trim();
    if (Code == "") {
        $("#SpanError").text("Broker Code can not be blank");
        $("#txtBrokerCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else if (AlphaNumeric(Code) == false) {
        $("#SpanError").text("No Special Characters allowed !");
        $("#txtBrokerCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {

        qryresult = 0
        if (Code.toUpperCase() == "NEW") {
            ClearField();
            EnableField();
            $('#txtBrokerCode').val("NEW")
            $("#txtBrokerCode").attr("disabled", "disabled");
            $("#txtNewRecord").attr("disabled", "disabled");
            $("#ddlBrkStatus").attr("disabled", "disabled");
            $("#ModalCode").attr("disabled", "disabled");
            var UserId = $('#txtUserid').val();
            $('#txtCreatedBy').text(UserId);
            $('#ddlBrkStatus').val("A");

        }
        else {
            ExtendedAjaxCall('/BrokerMaster/ModalCode?strcode=' + Code
                , null
                , 'GET'
                , function (result) {
                    if (result != null && typeof (result) != 'undefined') {
                        //console.log(result);
                        if (result.length > 0) {
                            for (var i = 0; i < result.length; i++) {
                                if (result[i]["BROKER_CODE"].toUpperCase() == $('#txtBrokerCode').val().toUpperCase()) {
                                    qryresult = 1
                                    $('#txtBrokerCode').val(result[i]["BROKER_CODE"]);
                                    //$('#txtstateName').val(row["NAME"]);
                                    btnquery();
                                    $("#btnDelete").removeAttr("disabled");
                                    $("#btnModify").attr("disabled", "disabled");
                                    ModifyClick();
                                }
                            }
                            $("#btnSave").removeAttr("disabled");
                            // $("#btnSave").attr("enabled", "enabled");
                            $('#txtNewRecord').val("NEW RECORD");
                            $("#btnAdd").attr("disabled", "disabled");
                            $("#btnModify").attr("disabled", "disabled");

                            //if (qryresult == 0) {
                            //    if ($('#txtBrokerGroupCD').val() != "3010") {
                            //        $('#myModalCode').modal('show');
                            //        var Code = $('#txtFindModalCode').val();
                            //        var Desc = $('#txtBrokerName').val();
                            //        $('#tbldetailCode > tbody').html('');
                            //        var htmlstr = '';
                            //        $("#err2").text("");
                            //        $('#tbldetailCode').show();
                            //        var htmlstr = '';
                            //        SearchModalCode(Code, htmlstr);
                            //    }
                            //}
                        }
                        else {
                            $("#btnSave").removeAttr("disabled");
                            $('#txtNewRecord').val("NEW RECORD");
                            $("#btnAdd").attr("disabled", "disabled");

                            //if ($('#txtBrokerGroupCD').val() != "3010") {
                            //    $('#myModalCode').modal('show');
                            //    var Code = $('#txtFindModalCode').val();
                            //    var Desc = $('#txtBrokerName').val();
                            //    $('#tbldetailCode > tbody').html('');
                            //    var htmlstr = '';
                            //    $("#err2").text("");
                            //    $('#tbldetailCode').show();
                            //    var htmlstr = '';
                            //    SearchModalCode(Code, htmlstr);
                            //}
                        }
                    }
                    else {
                        errorModalOpen("Something went wrong");
                    }
                    $('#preloader').hide();
                }, null, function () {
                    $('#preloader').show();
            }, null, true);
         
        }

        /*get Broker ID*/
        ExtendedAjaxCall('/BrokerCodeRequest/Get_Brkoer_ID?BrokerCode=' + $('#txtBrokerCode').val().toUpperCase().trim()
            , null
            , 'GET'
            , function (result) {
                if (result != null && typeof (result) != 'undefined') {
                    //console.log(result);
                    if (result.status =="1") {
                        $('#hidid').val(result.msgOUT);
                    }
                    else {
                        $('#hidid').val("");
                    }
                }
                else {
                    errorModalOpen("Something went wrong");
                }
                $('#preloader').hide();
            }, null, null , null, true);


    }
});

/*Open modal with data*/
$('#ModalCode').on('click', function (e) {
    $('#myModalCode').modal('show');
    var Code = $('#txtBrokerCode').val();
    var Desc = $('#txtBrokerName').val();
    $('#tbldetailCode > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailCode').show();
    var htmlstr = '';
    SearchModalCode("", htmlstr);
});

/*button Search in modal*/
$('#btnModalCode').on('click', function (e) {
    var Code = $('#txtFindModalCode').val();
    var Desc = $('#txtBrokerName').val();
    $('#tbldetailCode > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailCode').show();
    var htmlstr = '';
    SearchModalCode(Code.toUpperCase(), htmlstr);

});

function SearchModalCode(Code, htmlstr) {

    ExtendedAjaxCall('/BrokerMaster/ModalCode?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                if (result.length > 0) {

                    $('#tbldetailCode> tbody').html('');
                    $.each(result, function (i, row) {
                        htmlstr += '<tr class="text-center">';
                        //htmlstr += "<td><input type='radio' data-row='" + JSON.stringify(row) + "' class='rdselect'></td>";
                        htmlstr += "<td><input type='radio' value='" + (i + 1) + "' name='BrMstCodeSelect'></td>";

                        htmlstr += '<td>' + row["NAME"] + '</td>';
                        htmlstr += '<td>' + row["BROKER_CODE"] + '</td>';
                        if (row["TDS_CERT_NAME"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["TDS_CERT_NAME"] + '</td>';
                        }
                        if (row["GL_CODE"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["GL_CODE"] + '</td>';
                        }
                        if (row["SUB_CODE"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["SUB_CODE"] + '</td>';
                        }
                        if (row["VIP_STAT"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["VIP_STAT"] + '</td>';
                        }
                        if (row["BK_PREMISES"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BK_PREMISES"] + '</td>';
                        }
                        if (row["BK_POSTBOX_NO"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BK_POSTBOX_NO"] + '</td>';
                        }
                        if (row["BK_PLACE_LANDMARK"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BK_PLACE_LANDMARK"] + '</td>';
                        }
                        if (row["BK_CITY_VILLAGE"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BK_CITY_VILLAGE"] + '</td>';
                        }
                        if (row["BK_ROAD_NAME"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BK_ROAD_NAME"] + '</td>';
                        }
                        if (row["BK_TALUK"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BK_TALUK"] + '</td>';
                        }
                        if (row["BK_DISTRICT"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BK_DISTRICT"] + '</td>';
                        }
                        if (row["BK_STATE"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BK_STATE"] + '</td>';
                        }
                        if (row["BK_PINCODE"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BK_PINCODE"] + '</td>';
                        }
                        if (row["BR_PHONE"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BR_PHONE"] + '</td>';
                        }
                        if (row["ITax_PAN"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["ITax_PAN"] + '</td>';
                        }
                        if (row["CONTACT"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["CONTACT"] + '</td>';
                        }
                        if (row["CONTACT_MOBILE_NO"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["CONTACT_MOBILE_NO"] + '</td>';
                        }
                        if (row["BRANCH"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["BRANCH"] + '</td>';
                        }
                        if (row["Despatch_Mode"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["Despatch_Mode"] + '</td>';
                        }
                        if (row["Party_Tax_Stat"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["Party_Tax_Stat"] + '</td>';
                        }
                        if (row["REC_STATUS"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["REC_STATUS"] + '</td>';
                        }
                        if (row["USER_ID"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["USER_ID"] + '</td>';
                        }
                        if (row["MODIFY_DT"] == null) {
                            htmlstr += '<td></td>';
                        }
                        else {
                            htmlstr += '<td>' + row["MODIFY_DT"] + '</td>';
                        }
                        htmlstr += '</tr>';
                    });
                    $('#tbldetailCode > tbody').append(htmlstr);
                }
            }
            else {

                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);

    $('#txtFindModalCode').val("");
}

/* Assign value on selection of radio button*/
$('#btnModalCodeOk').on('click', function (e) {
    //var radioValue = $("input[name='BrMstCodeSelect']:checked").val();
    var radioValue = $("input[name='BrMstCodeSelect']:checked");
    if (radioValue.length != null && radioValue != 'undefined') {
        var td = radioValue.closest("tr").find("td");

        $('#txtNewRecord').val("Existing");
        $('#txtBrokerCode').val(td.eq(2).text());
        $('#txtBrokerName').val(td.eq(1).text());
        var filters = $('#txtBrokerCode').val();
        $("#err2").text("");
        DisableField();
        $("#ddlBrkStatus").attr("disabled", "disabled");
        btnquery();
        $("#btnDelete").removeAttr("disabled");

        CloseModalCode();
        $("#btnModify").attr("disabled", "disabled");
        ModifyClick();
    }
});

/*Close modal*/
function CloseModalCode() {
    $("#myModalProduct").hide();
}

/*radio button selection*/
$('input[name="BrMstCodeSelect"]').on('change', function () {
    var val = $("input[name='BrMstCodeSelect']:checked").val();
    if (val == true) {
        $('input[name="BrMstCodeSelect"]').prop('checked', false);
    } else {
        $('input[name="BrMstCodeSelect"]').prop('checked', true);
    }
});


/*------------------------------Taxstatus Section ---------------------------------------*/

$('#txtTaxCode').on('change', function (e) {
    debugger;
    var Code = $('#txtTaxCode').val().toUpperCase();
    qryresult = 0;
    ExtendedAjaxCall('/BrokerMaster/SelectModalTaxStatus?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $.each(result, function (i, row) {
                        if (row["MISC_CD"] == Code) {
                            $('#txtTaxCode').val(row["MISC_CD"]);
                            $('#txtTaxStatus').val(row["MISC_DESC"]);
                            qryresult = 1;
                        }
                    });
                    if (qryresult == 0) {
                        $('#myModalTaxStatus').modal('show');
                        $('#tbldetailCode > tbody').html('');
                        var htmlstr = '';
                        $("#err2").text("");
                        $('#tbldetailCode').show();
                        var htmlstr = '';
                        SearchModalTaxStatus("", htmlstr);
                    }
                }
                else {
                    $('#myModalTaxStatus').modal('show');
                    $('#tbldetailCode > tbody').html('');
                    var htmlstr = '';
                    $("#err2").text("");
                    $('#tbldetailCode').show();
                    var htmlstr = '';
                    SearchModalTaxStatus("", htmlstr);
                }
            }
            else {
                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);
});

/*Open modal with data*/
$('#ModalTax').on('click', function (e) {
    $('#myModalTaxStatus').modal('show');
    //var Code = $('#txtTaxCode').val();
    var Code = "";
    $('#tbldetailCode > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailCode').show();
    var htmlstr = '';

    SearchModalTaxStatus("", htmlstr);
});

/*button search in modal*/
$('#btnModalTaxStatus').on('click', function (e) {
    var Code = $('#txtFindModalTaxStatus').val();
    $('#tbldetailTaxStatus > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailTaxStatus').show();
    var htmlstr = '';
    SearchModalTaxStatus(Code, htmlstr);
});

function SearchModalTaxStatus(Code, htmlstr) {
    ExtendedAjaxCall('/BrokerMaster/SelectModalTaxStatus?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $('#tbldetailTaxStatus> tbody').html('');
                    $.each(result, function (i, row) {
                        htmlstr += '<tr class="text-center">';
                        //htmlstr += "<td><input type='radio' data-row='" + JSON.stringify(row) + "' class='rdselect'></td>";
                        //htmlstr += "<td><input type='radio' value='" + (row["Id"]) + "' name='BrMstTaxStatusSelect'></td>";
                        htmlstr += "<td><input type='radio' value='" + (i + 1) + "' name='BrMstTaxStatusSelect'></td>";
                        htmlstr += '<td>' + row["MISC_DESC"] + '</td>';
                        htmlstr += '<td class="text-left">' + row["MISC_CD"] + '</td>';
                        htmlstr += '<td style="display:none;">' + row["Type"] + '</td>';
                        htmlstr += '</tr>';

                    });
                    $('#tbldetailTaxStatus > tbody').append(htmlstr);
                }
            }
            else {

                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);

    $('#txtFindModalTaxStatus').val("");
}

/* Assign value on selection of radio button*/
$('#btnModalTaxStatusOk').on('click', function (e) {

    var radioValue = $("input[name='BrMstTaxStatusSelect']:checked");
    if (radioValue.length != null && radioValue != 'undefined') {

        var td = radioValue.closest("tr").find("td");
        $('#txtTaxCode').val(td.eq(2).text());
        $('#txtTaxStatus').val(td.eq(1).text());
    }
});

function CloseModalTaxStatus() {
    $("#myModalTaxStatus").hide();
}

/*radio button selection*/
$('input[name="BrMstTaxStatusSelect"]').on('change', function () {
    var val = $("input[name='BrMstTaxStatusSelect']:checked").val();
    if (val == true) {
        $('input[name="BrMstTaxStatusSelect"]').prop('checked', false);
    } else {
        $('input[name="BrMstTaxStatusSelect"]').prop('checked', true);
    }
});

/*-----------------------------------Branch Section ------------------------------------------------*/
$('#txtBranchCode').on('change', function (e) {
    debugger;
    var Code = $('#txtBranchCode').val().toUpperCase();
    qryresult = 0;
    ExtendedAjaxCall('/BrokerMaster/SelectModalbranch?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $.each(result, function (i, row) {
                        if (row["BRANCH"] == Code) {
                            $('#txtBranchCode').val(row["BRANCH"]);
                            $('#txtBranch').val(row["BR_NAME"]);
                            qryresult = 1;
                        }
                    });
                    if (qryresult == 0) {
                        $('#myModalBranch').modal('show');
                        $('#tbldetailCode > tbody').html('');
                        var htmlstr = '';
                        $("#err2").text("");
                        $('#tbldetailCode').show();
                        var htmlstr = '';
                        SearchModalBranch("", htmlstr);
                    }
                }
                else {
                    $('#myModalBranch').modal('show');
                    $('#tbldetailCode > tbody').html('');
                    var htmlstr = '';
                    $("#err2").text("");
                    $('#tbldetailCode').show();
                    var htmlstr = '';
                    SearchModalBranch("", htmlstr);
                }
            }
            else {
                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);
});

/*Open modal with data*/
$('#ModalBranch').on('click', function (e) {
    $('#myModalBranch').modal('show');
    var Code = $('#txtBranchCode').val();
    $('#tbldetailCode > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailCode').show();
    var htmlstr = '';
    SearchModalBranch("", htmlstr);
});

/*Search in modal*/
$('#btnModalBranch').on('click', function (e) {
    var Code = $('#txtFindModalBranch').val();
    $('#tbldetailBranch > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailBranch').show();
    var htmlstr = '';
    SearchModalBranch(Code, htmlstr);

});

function SearchModalBranch(Code, htmlstr) {
    ExtendedAjaxCall('/BrokerMaster/SelectModalbranch?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $('#tbldetailBranch> tbody').html('');
                    $.each(result, function (i, row) {
                        htmlstr += '<tr class="text-center">';
                        //htmlstr += "<td><input type='radio' data-row='" + JSON.stringify(row) + "' class='rdselect'></td>";
                        htmlstr += "<td><input type='radio' value='" + (i + 1) + "' name='BrMstSelectBranch'></td>";
                        htmlstr += '<td>' + row["BR_NAME"] + '</td>';
                        htmlstr += '<td class="text-left">' + row["BRANCH"] + '</td>';
                        htmlstr += '<td style="display:none;">' + row["Type"] + '</td>';
                        htmlstr += '</tr>';
                    });
                    $('#tbldetailBranch > tbody').append(htmlstr);
                }
            }
            else {

                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);

    $('#txtFindModalBranch').val("");
}

/*Selection in modal*/
$('#btnModalBranchOk').on('click', function (e) {

    var radioValue = $("input[name='BrMstSelectBranch']:checked");
    if (radioValue.length != null && radioValue != 'undefined') {

        var td = radioValue.closest("tr").find("td");
        $('#txtBranchCode').val(td.eq(2).text());
        $('#txtBranch').val(td.eq(1).text());
    }
});

function CloseModalBranch() {
    $("#myModalBranch").hide();
}

$('input[name="BrMstSelectBranch"]').on('change', function () {
    var val = $("input[name='BrMstSelectBranch']:checked").val();
    if (val == true) {
        $('input[name="BrMstSelectBranch"]').prop('checked', false);
    } else {
        $('input[name="BrMstSelectBranch"]').prop('checked', true);
    }
});


/*------------------------------GroupCD section ---------------------------------*/
$('#txtBrokerGroupCD').on('change', function (e) {
    debugger;
    var Code = $('#txtBrokerGroupCD').val();
    qryresult = 0
    ExtendedAjaxCall('/BrokerMaster/ModalGroupCD?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $.each(result, function (i, row) {
                        if (row["BROKER_GRP"] == Code) {
                            $('#txtBrokerGroupCD').val(row["BROKER_GRP"]);
                            $('#txtBrokerGroupDescription').val(row["NAME"]);
                            qryresult = 1
                            if ($('#txtNewRecord').val() != "Existing") {
                                //if (row["BROKER_GRP"] == "3010") {
                                $('#txtBrokerCode').removeAttr("disabled");
                                $("#btnSave").removeAttr("disabled");
                                $('#txtNewRecord').val("NEW RECORD");
                                $("#btnAdd").attr("disabled", "disabled");

                                //}

                            }
                        }
                    });
                    if (qryresult == 0) {
                        $('#myModalGroupCD').modal('show');
                        $('#tbldetailCode > tbody').html('');
                        var htmlstr = '';
                        $("#err2").text("");
                        $('#tbldetailCode').show();
                        var htmlstr = '';
                        SearchModalGroupCD("", htmlstr);
                    }
                }
                else {
                    $('#myModalGroupCD').modal('show');
                    $('#tbldetailCode > tbody').html('');
                    var htmlstr = '';
                    $("#err2").text("");
                    $('#tbldetailCode').show();
                    var htmlstr = '';
                    SearchModalGroupCD("", htmlstr);
                }
            }
            else {
                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);
});


/*Open modal with data*/
$('#ModalGroupCD').on('click', function (e) {
    $('#myModalGroupCD').modal('show');
    var Code = $('#txtBrokerGroupCD').val();
    $('#tbldetailCode > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailCode').show();
    var htmlstr = '';
    SearchModalGroupCD("", htmlstr);
});

/*Search in modal*/
$('#btnModalGroupCD').on('click', function (e) {
    var Code = $('#txtFindModalGroupCD').val();
    $('#tbldetailGroupCD > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailGroupCD').show();
    var htmlstr = '';
    SearchModalGroupCD(Code, htmlstr);
});

function SearchModalGroupCD(Code, htmlstr) {

    ExtendedAjaxCall('/BrokerMaster/ModalGroupCD?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $('#tbldetailGroupCD> tbody').html('');
                    $.each(result, function (i, row) {
                        htmlstr += '<tr class="text-center">';
                        //htmlstr += "<td><input type='radio' data-row='" + JSON.stringify(row) + "' class='rdselect'></td>";
                        htmlstr += "<td><input type='radio' value='" + (i + 1) + "' name='BrMstSelectGroupCD'></td>";
                        htmlstr += '<td>' + row["BROKER_GRP"] + '</td>';
                        htmlstr += '<td class="text-left">' + row["NAME"] + '</td>';
                        /*htmlstr += '<td>' + row["DESCRIPTION"] + '</td>';*/
                        htmlstr += '<td style="display:none;">' + row["Type"] + '</td>';
                        htmlstr += '</tr>';
                    });
                    $('#tbldetailGroupCD > tbody').append(htmlstr);
                }
            }
            else {

                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);


    $('#txtFindModalGroupCD').val("");
}

/*Selection in modal*/
$('#btnModalGroupCDOk').on('click', function (e) {

    var radioValue = $("input[name='BrMstSelectGroupCD']:checked");
    if (radioValue.length != null && radioValue != 'undefined') {

        var td = radioValue.closest("tr").find("td");
        $('#txtBrokerGroupCD').val(td.eq(1).text());
        $('#txtBrokerGroupDescription').val(td.eq(2).text());

        if ($('#txtNewRecord').val() != "Existing") {
            //if (td.eq(1).text() == "3010") {
            $('#txtBrokerCode').removeAttr("disabled");
            $("#btnSave").removeAttr("disabled");
            $("#btnAdd").attr("disabled", "disabled");
            $('#txtNewRecord').val("NEW RECORD");

            //}
        }
    }

});


function CloseModalGroupCD() {
    $("#myModalGroupCD").hide();
}

$('input[name="BrMstSelectGroupCD"]').on('change', function () {
    var val = $("input[name='BrMstSelectGroupCD']:checked").val();
    if (val == true) {
        $('input[name="BrMstSelectGroupCD"]').prop('checked', false);
    } else {
        $('input[name="BrMstSelectGroupCD"]').prop('checked', true);
    }
});

/*----------------------------------BankMICR Section ----------------------------------*/

$('#txtBankMICR').on('change', function (e) {
    debugger;
    var Code = $('#txtBankMICR').val();
    qryresult = 0;
    ExtendedAjaxCall('/BrokerMaster/ModalBankMICR?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $.each(result, function (i, row) {
                        if (row["MICR_CODE"] == Code) {
                            $('#txtBankMICR').val(row["MICR_CODE"]);
                            $('#txtNEFT').val(row["NEFT_CODE"]);
                            $('#txtBankName').val(row["BANK_NAME"]);
                            $('#txtBankBranch').val(row["BANK_BRANCH"]);
                            qryresult = 1;
                        }
                    });
                    if (qryresult == 0) {
                        $('#myModalBankMICR').modal('show');
                        $('#tbldetailCode > tbody').html('');
                        var htmlstr = '';
                        $("#err2").text("");
                        $('#tbldetailCode').show();
                        var htmlstr = '';
                        SearchModalBankMICR("", htmlstr);
                    }
                }
                else {
                    $('#myModalBankMICR').modal('show');
                    $('#tbldetailCode > tbody').html('');
                    var htmlstr = '';
                    $("#err2").text("");
                    $('#tbldetailCode').show();
                    var htmlstr = '';
                    SearchModalBankMICR("", htmlstr);
                }
            }
            else {
                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);
});

/*Open modal with data*/
$('#ModalBankMICR').on('click', function (e) {
    $('#myModalBankMICR').modal('show');
    var Code = $('#txtBankMICR').val();
    $('#tbldetailBankMICR > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailBankMICR').show();
    var htmlstr = '';
    SearchModalBankMICR("", htmlstr);
});

/*Search in modal*/
$('#btnModalBankMICR').on('click', function (e) {
    var Code = $('#txtFindModalBankMICR').val();
    $('#tbldetailBankMICR > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailBankMICR').show();
    var htmlstr = '';
    SearchModalBankMICR(Code, htmlstr);

});

function SearchModalBankMICR(Code, htmlstr) {
    ExtendedAjaxCall('/BrokerMaster/ModalBankMICR?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $('#tbldetailBankMICR> tbody').html('');
                    $.each(result, function (i, row) {
                        htmlstr += '<tr class="text-center">';
                        //htmlstr += "<td><input type='radio' data-row='" + JSON.stringify(row) + "' class='rdselect'></td>";
                        htmlstr += "<td><input type='radio' value='" + (i + 1) + "' name='BrMstSelectBankMICR'></td>";
                        htmlstr += '<td>' + row["MICR_CODE"] + '</td>';
                        htmlstr += '<td>' + row["NEFT_CODE"] + '</td>';
                        htmlstr += '<td class="text-left">' + row["BANK_NAME"] + '</td>';
                        htmlstr += '<td class="text-left">' + row["BANK_BRANCH"] + '</td>';
                        htmlstr += '<td style="display:none;">' + row["Type"] + '</td>';
                        htmlstr += '</tr>';

                    });
                    $('#tbldetailBankMICR > tbody').append(htmlstr);
                }
            }
            else {

                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);



    $('#txtFindModalBankMICR').val("");
}

/*Selection in modal*/
$('#btnModalBankMICROk').on('click', function (e) {

    var radioValue = $("input[name='BrMstSelectBankMICR']:checked");
    if (radioValue.length != null && radioValue != 'undefined') {

        var td = radioValue.closest("tr").find("td");
        $('#txtBankMICR').val(td.eq(1).text());
        $('#txtNEFT').val(td.eq(2).text());
        $('#txtBankName').val(td.eq(3).text());
        $('#txtBankBranch').val(td.eq(4).text());
    }
});

function CloseModalMICR() {
    $("#myModalBankMICR").hide();
}

$('input[name="BrMstSelectBankMICR"]').on('change', function () {
    var val = $("input[name='BrMstSelectBankMICR']:checked").val();
    if (val == true) {
        $('input[name="BrMstSelectBankMICR"]').prop('checked', false);
    } else {
        $('input[name="BrMstSelectBankMICR"]').prop('checked', true);
    }
});


/*------------------------------------State section ---------------------------------*/
$('#txtstate').on('change', function (e) {
    debugger;
    var Code = $('#txtstate').val();
    qryresult = 0
    ExtendedAjaxCall('/BrokerMaster/ModalState?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $.each(result, function (i, row) {
                        if (row["STATE_CODE"] == Code) {
                            $('#txtstate').val(row["STATE_CODE"]);
                            $('#txtstateName').val(row["STATE_DES"]);
                            qryresult = 1
                        }
                    });
                    if (qryresult == 0) {
                        $('#myModalState').modal('show');
                        $('#tbldetailCode > tbody').html('');
                        var htmlstr = '';
                        $("#err2").text("");
                        $('#tbldetailCode').show();
                        var htmlstr = '';
                        SearchModalState("", htmlstr);
                    }
                }
                else {
                    $('#myModalState').modal('show');
                    $('#tbldetailCode > tbody').html('');
                    var htmlstr = '';
                    $("#err2").text("");
                    $('#tbldetailCode').show();
                    var htmlstr = '';
                    SearchModalState("", htmlstr);
                }
            }
            else {
                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);
});

/*Open modal with data*/
$('#ModalState').on('click', function (e) {
    $('#myModalState').modal('show');
    var Code = $('#txtstate').val();
    $('#tbldetailCode > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailCode').show();
    var htmlstr = '';
    SearchModalState("", htmlstr);
});

/*Search in modal*/
$('#btnModalState').on('click', function (e) {
    var Code = $('#txtFindModalState').val();
    $('#tbldetailState > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailState').show();
    var htmlstr = '';
    SearchModalState(Code, htmlstr);

});

function SearchModalState(Code, htmlstr) {
    ExtendedAjaxCall('/BrokerMaster/ModalState?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $('#tbldetailState> tbody').html('');
                    $.each(result, function (i, row) {
                        htmlstr += '<tr class="text-center">';
                        //htmlstr += "<td><input type='radio' data-row='" + JSON.stringify(row) + "' class='rdselect'></td>";
                        htmlstr += "<td><input type='radio' value='" + (i + 1) + "' name='BrMstSelectState'></td>";
                        htmlstr += '<td>' + row["STATE_CODE"] + '</td>';
                        htmlstr += '<td class="text-left">' + row["STATE_DES"] + '</td>';
                        htmlstr += '<td style="display:none;">' + row["Type"] + '</td>';
                        htmlstr += '</tr>';
                    });
                    $('#tbldetailState > tbody').append(htmlstr);
                }
            }
            else {
                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);

    $('#txtFindModalState').val("");
}
$('#txtBrokerName').on('change', function (e) {
    var BrokerName = $('#txtBrokerName').val().replace(/\s\s+/g, ' ').trim();
    $('#txtCertName').val(BrokerName);

});

/*Selection in modal*/
$('#btnModalStateOk').on('click', function (e) {

    var radioValue = $("input[name='BrMstSelectState']:checked");
    if (radioValue.length != null && radioValue != 'undefined') {

        var td = radioValue.closest("tr").find("td");
        $('#txtstate').val(td.eq(1).text());
        $('#txtstateName').val(td.eq(2).text());

    }
});

function CloseModalState() {
    $("#myModalState").hide();
}

$('input[name="BrMstSelectState"]').on('change', function () {
    var val = $("input[name='BrMstSelectState']:checked").val();
    if (val == true) {
        $('input[name="BrMstSelectState"]').prop('checked', false);
    } else {
        $('input[name="BrMstSelectState"]').prop('checked', true);
    }
});

/*------------------------------RMCode section -----------------------------*/
$('#txtRMCode').on('change', function (e) {
    debugger;
    var Code = $('#txtRMCode').val();
    if (code == "99999999") {

    }
    else {
        qryresult = 0
        ExtendedAjaxCall('/BrokerMaster/ModalRmCode?strcode=' + Code
            , null
            , 'GET'
            , function (result) {
                if (result != null && typeof (result) != 'undefined') {
                    //console.log(result);
                    if (result.length > 0) {
                        $.each(result, function (i, row) {
                            if (row["MISC_SHORT"] == Code) {
                                $('#txtRMCode').val(row["MISC_SHORT"]);
                                $('#txtRMName').val(row["MISC_DESC"]);
                                qryresult = 1
                            }
                        });
                        if (qryresult == 0) {
                            $('#myModalRMCode').modal('show');
                            $('#tbldetailCode > tbody').html('');
                            var htmlstr = '';
                            $("#err2").text("");
                            $('#tbldetailCode').show();
                            var htmlstr = '';
                            SearchModalRmCode("", htmlstr);
                        }
                    }
                    else {
                        $('#myModalRMCode').modal('show');
                        $('#tbldetailCode > tbody').html('');
                        var htmlstr = '';
                        $("#err2").text("");
                        $('#tbldetailCode').show();
                        var htmlstr = '';
                        SearchModalRmCode("", htmlstr);
                    }
                }
                else {
                    errorModalOpen("Something went wrong");
                }
                $('#preloader').hide();
            }, null, function () {
                $('#preloader').show();
            }, null, true);
    }
});

/*Open modal with data*/
$('#ModalRMCode').on('click', function (e) {
    $('#myModalRMCode').modal('show');
    /* $('#myModalCode').show();*/
    var Code = $('#txtRMCode').val();
    $('#tbldetailCode > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailCode').show();
    var htmlstr = '';
    SearchModalRmCode("", htmlstr);
});

/*Search in modal*/
$('#btnModalRmCode').on('click', function (e) {
    var Code = $('#txtFindModalRmCode').val();
    $('#tbldetailRmCode > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailRmCode').show();
    var htmlstr = '';
    //var table = $('#tbldetail').DataTable();
    //table.destroy();
    SearchModalRmCode(Code, htmlstr);

});

function SearchModalRmCode(Code, htmlstr) {
    ExtendedAjaxCall('/BrokerMaster/ModalRmCode?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $('#tbldetailRmCode> tbody').html('');

                    $.each(result, function (i, row) {

                        htmlstr += '<tr class="text-center">';
                        //htmlstr += "<td><input type='radio' data-row='" + JSON.stringify(row) + "' class='rdselect'></td>";
                        htmlstr += "<td><input type='radio' value='" + (i + 1) + "' name='BrMstSelectRmCode'></td>";
                        htmlstr += '<td>' + row["MISC_SHORT"] + '</td>';
                        htmlstr += '<td class="text-left">' + row["MISC_DESC"] + '</td>';
                        htmlstr += '<td style="display:none;">' + row["Type"] + '</td>';
                        htmlstr += '</tr>';
                    });
                    $('#tbldetailRmCode > tbody').append(htmlstr);
                }
            }
            else {
                errorModalOpen("Something went wrong");
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);
    $('#txtFindModalRmCode').val("");
}

/*Selection in modal*/
$('#btnModalRmCodeOk').on('click', function (e) {
    var radioValue = $("input[name='BrMstSelectRmCode']:checked").val();
    var myTab = document.getElementById('tbldetailRmCode');
    $('#txtRMCode').val(document.getElementById("tbldetailRmCode").rows[radioValue].cells[1].innerHTML)
    $('#txtRMName').val(document.getElementById("tbldetailRmCode").rows[radioValue].cells[2].innerHTML)
    //SelectRmCode(radioValue);
});

function SelectRmCode(radioValue) {
    $.ajax({
        url: '/BrokerMaster/SelectModalRmCode',
        type: 'Get',
        cache: false,
        async: true,
        data: { id: radioValue },
        //contentType: "application/json; charset=utf-8",
        //dataType: "json",

        success: function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    if (result[0]["MISC_DESC"] != null) {
                        $('#txtRMName').val(result[0].MISC_DESC);
                    }
                    if (result[0]["MISC_SHORT"] != null) {
                        $('#txtRMCode').val(result[0].MISC_SHORT);
                    }
                    CloseModalRmCode();
                }
            }
        },
    });
}

function CloseModalRmCode() {
    $("#myModalRmCode").hide();
}

$('input[name="BrMstSelectRmCode"]').on('change', function () {
    var val = $("input[name='BrMstSelectRmCode']:checked").val();
    if (val == true) {
        $('input[name="BrMstSelectRmCode"]').prop('checked', false);
    } else {
        $('input[name="BrMstSelectRmCode"]').prop('checked', true);
    }
});

/*-----------------------------------EMPSapCode section ------------------------------------*/

$('#txtEmpSapCode').on('change', function (e) {
    debugger;
    var Code = $('#txtEmpSapCode').val();
    if (code == "99999999") {

    }
    else {
        qryresult = 0
        ExtendedAjaxCall('/BrokerMaster/ModalEmpSapCode?strcode=' + Code
            , null
            , 'GET'
            , function (result) {
                if (result != null && typeof (result) != 'undefined') {
                    //console.log(result);
                    if (result.length > 0) {
                        $.each(result, function (i, row) {
                            if (row["EMPLOY_NO"] == Code) {
                                $('#txtEmpSapCode').val(row["EMPLOY_NO"]);
                                $('#txtMobilizedBy').val(row["EMPNAME"]);
                                qryresult = 1
                            }
                        });
                        if (qryresult == 0) {
                            $('#myModalEmpSapCode').modal('show');
                            $('#tbldetailCode > tbody').html('');
                            var htmlstr = '';
                            $("#err2").text("");
                            $('#tbldetailCode').show();
                            var htmlstr = '';
                            SearchModalEmpSapCode("", htmlstr);
                        }
                    }
                    else {
                        $('#myModalEmpSapCode').modal('show');
                        $('#tbldetailCode > tbody').html('');
                        var htmlstr = '';
                        $("#err2").text("");
                        $('#tbldetailCode').show();
                        var htmlstr = '';
                        SearchModalEmpSapCode("", htmlstr);
                    }
                }
                else {
                    errorModalOpen("Something went wrong");
                }
                $('#preloader').hide();
            }, null, function () {
                $('#preloader').show();
            }, null, true);
    }
});

/*Open modal with data*/
$('#ModalEmpSapCode').on('click', function (e) {
    $('#myModalEmpSapCode').modal('show');
    var Code = $('#txtEmpSapCode').val();
    $('#tbldetailCode > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailCode').show();
    var htmlstr = '';
    SearchModalEmpSapCode("", htmlstr);
});

/*Search in modal*/
$('#btnModalEmpSapCode').on('click', function (e) {
    var Code = $('#txtFindModalEmpSapCode').val();
    $('#tbldetailEmpSapCode > tbody').html('');
    var htmlstr = '';
    $("#err2").text("");
    $('#tbldetailEmpSapCode').show();
    var htmlstr = '';
    SearchModalEmpSapCode(Code, htmlstr);

});

function SearchModalEmpSapCode(Code, htmlstr) {
    ExtendedAjaxCall('/BrokerMaster/ModalEmpSapCode?strcode=' + Code
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                //console.log(result);
                if (result.length > 0) {
                    $('#tbldetailEmpSapCode> tbody').html('');
                    $.each(result, function (i, row) {
                        htmlstr += '<tr class="text-center">';
                        //htmlstr += "<td><input type='radio' data-row='" + JSON.stringify(row) + "' class='rdselect'></td>";
                        htmlstr += "<td><input type='radio' value='" + (i + 1) + "' name='BrMstSelectEmpSapCode'></td>";
                        htmlstr += '<td>' + row["EMPLOY_NO"] + '</td>';
                        htmlstr += '<td class="text-left">' + row["EMPNAME"] + '</td>';
                        htmlstr += '<td class="text-left">' + row["COMPNAY"] + '</td>';
                        htmlstr += '<td style="display:none;">' + row["Type"] + '</td>';
                        htmlstr += '</tr>';
                    });
                    $('#tbldetailEmpSapCode > tbody').append(htmlstr);
                }
            }
            else {

                errorModalOpen("Something went wrong");
            }
            //$('#preloader').hide();
        }, null, null, null, true);

    $('#txtFindModalEmpSapCode').val("");
}

/*Selection in modal*/
$('#btnModalEmpSapCodeOk').on('click', function (e) {

    var radioValue = $("input[name='BrMstSelectEmpSapCode']:checked");
    if (radioValue.length != null && radioValue != 'undefined') {

        var td = radioValue.closest("tr").find("td");
        $('#txtEmpSapCode').val(td.eq(1).text());
        $('#txtMobilizedBy').val(td.eq(2).text());
    }
});



function CloseModalEmpSapCode() {
    $("#myModalEmpSapCode").hide();
}

$('input[name="BrMstSelectEmpSapCode"]').on('change', function () {
    var val = $("input[name='BrMstSelectEmpSapCode']:checked").val();
    if (val == true) {
        $('input[name="BrMstSelectEmpSapCode"]').prop('checked', false);
    } else {
        $('input[name="BrMstSelectEmpSapCode"]').prop('checked', true);
    }
});

$('#btnAdd').on('click', function (e) {
    ClearField();
    EnableField();
    $('#dvBrokerStatus').hide();
    $('#dvbtnBrokerStatus').hide();

    //$("#txtBrokerCode").attr("disabled", "disabled");
    $("#txtNewRecord").attr("disabled", "disabled");
    //$("#ddlBrkStatus").attr("disabled", "disabled");
    //$("#ModalCode").attr("disabled", "disabled");
    var UserId = $('#txtUserid').val();
    $('#txtCreatedBy').text(UserId);
    $('#ddlBrkStatus').val("A");
    $("#btnSave").removeAttr("disabled");

});

$('#btnQuery').on('click', function (e) {
    var filters = $('#txtBrokerCode').val();
    $("#err2").text("");
    DisableField();
    $("#ddlBrkStatus").attr("disabled", "disabled");
    btnquery();

});

function btnquery() {
    var filters = $('#txtBrokerCode').val();
    $("#err2").text("");
    DisableField();

    $("#ddlBrkStatus").attr("disabled", "disabled");
    $("#txtBrokerGroupCD").attr("disabled", "disabled");
    $("#ModalGroupCD").attr("disabled", "disabled");
    $("#ModalTax").attr("disabled", "disabled");
    $("#ModalBranch").attr("disabled", "disabled");
    $("#ModalBankMICR").attr("disabled", "disabled");
    $("#ModalState").attr("disabled", "disabled");
    $("#ModalRMCode").attr("disabled", "disabled");
    $("#btnUploadfile").attr("disabled", "disabled");
    $("#ModalEmpSapCode").attr("disabled", "disabled");
    ExtendedAjaxCall('/BrokerMaster/CodeQuery?strcode=' + filters
        , null
        , 'GET'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                console.log(result);
                if (result.length > 0) {
                    $('#txtNewRecord').val("Existing");
                    if (result[0]["REC_STATUS"].toUpperCase() == "X") {
                        $("#dvbtnBrokerStatus").show();
                        $("#btnDelete").attr("disabled", "disabled");
                    }
                    else if (result[0]["REC_STATUS"].toUpperCase() == "A") {
                        $("#btnDelete").removeAttr("disabled");
                    }
                    //$("#dvBrokerStatus").show();
                    $('#ddlBrkStatus').val(result[0]["REC_STATUS"] != null ? result[0]["REC_STATUS"] : "");
                    $('#txtTaxCode').val(result[0]["PARTY_TAX_STAT"] != null ? result[0]["PARTY_TAX_STAT"] : "");
                    $('#txtTaxStatus').val(result[0]["TAX_DESCRIPTION"] != null ? result[0]["TAX_DESCRIPTION"] : "");
                    $('#txtBranchCode').val(result[0]["BRANCH"] != null ? result[0]["BRANCH"] : "");
                    $('#txtBranch').val(result[0]["BRANCH_DESCRIPTION"] != null ? result[0]["BRANCH_DESCRIPTION"] : "");
                    $('#txtBrokerName').val(result[0]["NAME"] != null ? result[0]["NAME"] : "");
                    $('#txtCertName').val(result[0]["TDS_CERT_NAME"] != null ? result[0]["TDS_CERT_NAME"] : "");
                    $('#txtPremises').val(result[0]["BK_PREMISES"] != null ? result[0]["BK_PREMISES"] : "");
                    $('#txtPlace').val(result[0]["BK_PLACE_LANDMARK"] != null ? result[0]["BK_PLACE_LANDMARK"] : "");
                    $('#txtRoadName').val(result[0]["BK_ROAD_NAME"] != null ? result[0]["BK_ROAD_NAME"] : "");
                    $('#txtTaluk').val(result[0]["BK_TALUK"] != null ? result[0]["BK_TALUK"] : "");
                    $('#txtDistrict').val(result[0]["BK_DISTRICT"] != null ? result[0]["BK_DISTRICT"] : "");
                    $('#txtstate').val(result[0]["STATE_CODE"] != null ? result[0]["STATE_CODE"] : "");
                    $('#txtstateName').val(result[0]["BK_STATE"] != null ? result[0]["BK_STATE"] : "");
                    $('#txtPinCode').val(result[0]["BK_PINCODE"] != null ? result[0]["BK_PINCODE"] : "");
                    $('#txtphone').val(result[0]["BR_PHONE"] != null ? result[0]["BR_PHONE"] : "");
                    $('#txtPan').val(result[0]["ITAX_PAN"] != null ? result[0]["ITAX_PAN"] : "");
                    $('#txtContact').val(result[0]["CONTACT"] != null ? result[0]["CONTACT"] : "");
                    $('#txtMobile').val(result[0]["CONTACT_MOBILE_NO"] != null ? result[0]["CONTACT_MOBILE_NO"] : "");
                    $('#txtPBNo').val(result[0]["BK_POSTBOX_NO"] != null ? result[0]["BK_POSTBOX_NO"] : "");
                    $('#txtBrokerGroupCD').val(result[0]["BROKER_GROUP_CODE"] != null ? result[0]["BROKER_GROUP_CODE"] : "");
                    $('#txtBrokerGroupDescription').val(result[0]["BROKER_GROUP_DESCRIPTION"] != null ? result[0]["BROKER_GROUP_DESCRIPTION"] : "");
                    $('#txtNEFT').val(result[0]["NEFT_CODE"] != null ? result[0]["NEFT_CODE"] : "");
                    $('#txtBankMICR').val(result[0]["BANK_MICR"] != null ? result[0]["BANK_MICR"] : "");
                    $('#txtBankName').val(result[0]["BANK_NAME"] != null ? result[0]["BANK_NAME"] : "");
                    $('#txtBankBranch').val(result[0]["BK_BRANCH"] != null ? result[0]["BK_BRANCH"] : "");
                    $('#ddlAccountType').val(result[0]["AC_TYPE"] != null ? result[0]["AC_TYPE"] : -1);
                    $('#txtAccountNo').val(result[0]["ACCNO"] != null ? result[0]["ACCNO"] : "");
                    var DOBInc = (result[0]["BR_DOB"] != null ? result[0]["BR_DOB"].substring(0, 10) : "");
                    $('#txtDOBInc').datetextentry('set_date', DOBInc.split("-").reverse().join("-"));
                    //$('#txtDOBInc').val(result[0]["BR_DOB"] != null ? result[0]["BR_DOB"].substring(0, 10).replaceAll("-", "/") : "");
                    $('#txtRMCode').val(result[0]["RM_CODE"] != null ? result[0]["RM_CODE"] : "");
                    $('#txtRMName').val(result[0]["RM_NAME"] != null ? result[0]["RM_NAME"] : "");
                    $('#txtEmialId').val(result[0]["EMAIL"] != null ? result[0]["EMAIL"] : "");
                    $('#ddlPaymentType').val(result[0]["INT_PAY_TYPE"] != null ? result[0]["INT_PAY_TYPE"] : -1);
                    $('#ddlAMFInd').val(result[0]["AMFICERT"] != null ? result[0]["AMFICERT"] : "");
                    $('#txtARNNo').val(result[0]["AMFIID"] != null ? result[0]["AMFIID"] : "");
                    $('#txtCityVillage').val(result[0]["BK_CITY_VILLAGE"] != null ? result[0]["BK_CITY_VILLAGE"] : "");
                    var AMFIValidUpto = (result[0]["VALID_UPTO"] != null ? result[0]["VALID_UPTO"].substring(0, 10) : "");
                    $('#txtAMFIValidUpto').datetextentry('set_date', AMFIValidUpto.split("-").reverse().join("-"));
                    var AGREEMENT_DATE = (result[0]["AGREEMENT_DATE"] != null ? result[0]["AGREEMENT_DATE"].substring(0, 10) : "");
                    $('#txtAgreementDt').datetextentry('set_date', AGREEMENT_DATE.split("-").reverse().join("-"));

                    //$('#txtAMFIValidUpto').val(result[0]["VALID_UPTO"] != null ? result[0]["VALID_UPTO"].substring(0, 10).replaceAll("-", "/") : "");

                    //$('#txtValidUpto').val(result[0]["VALID_UPTO"] != null ? result[0]["VALID_UPTO"].substring(0, 10).replaceAll("-", "/") : "");
                    //$('#txtServiceTaxNo').val(result[0]["ST_REG"] != null ? result[0]["ST_REG"] : "");
                    //$('#txtTaxNo').val(result[0][""] != null ? result[0][""] : "");
                    $('#txtRemarks').val(result[0]["REMARK"] != null ? result[0]["REMARK"] : "");
                    $('#ddlADOYesNo').val(result[0]["ADO_IND"] != null ? result[0]["ADO_IND"] : -1);
                    if (result[0]["ADO_IND"] == "Y") {
                        $('#dvAdoCode').show();
                        $('#dvAdoName').show();
                        $('#txtAdoCode').val(result[0]["ADO_CODE"] != null ? result[0]["ADO_CODE"] : "");
                    }
                    $('#txtEmpSapCode').val(result[0]["EMP_CODE"] != null ? result[0]["EMP_CODE"] : "");
                    $('#txtMobilizedBy').val(result[0]["EMP_NAME"] != null ? result[0]["EMP_NAME"] : "");
                    $('#txtGSTNumber').val(result[0]["GSTIN_UIN"] != null ? result[0]["GSTIN_UIN"] : "");
                    $('#txtGSTStateCode').val(result[0]["GST_STATE_CODE"] != null ? result[0]["GST_STATE_CODE"] : "");
                    $('#txtCreatedBy').val(result[0]["CREATED_USER"] != null ? result[0]["CREATED_USER"] : "");
                    $('#txtCreatedOn').val(result[0]["CREATED_DT"] != null ? result[0]["CREATED_DT"].replaceAll("-", "/") : "");
                    //$('#txtCreatedOn').val(result[0]["CREATED_DT"] != null ? result[0]["CREATED_DT"].substring(0, 10).replaceAll("-", "/") : "");
                    $('#txtModifiedBy').val(result[0]["MODIFIED_USER"] != null ? result[0]["MODIFIED_USER"] : "");
                    $('#txtModifiedOn').val(result[0]["MODIFY_DT"] != null ? result[0]["MODIFY_DT"].substring(0, 10).replaceAll("-", "/") : "")

                    $('#txtAdharno').val(result[0]["AADHAR_NO"] != null ? result[0]["AADHAR_NO"] : "");
                    $('#ddlSelectedId').val(result[0]["KYC_ID_PROOF_CODE"] != null ? result[0]["KYC_ID_PROOF_CODE"] : -1);
                    $('#txtIdProofNo').val(result[0]["KYC_ID_PROOF_NO"] != null ? result[0]["KYC_ID_PROOF_NO"] : "");
                    $('#ddlSelectedAddId').val(result[0]["KYC_ADD_PROOF_CODE"] != null ? result[0]["KYC_ADD_PROOF_CODE"] : -1);
                    $('#txtAddProofNo').val(result[0]["KYC_ADD_PROOF_NO"] != null ? result[0]["KYC_ADD_PROOF_NO"] : "");

 $('#txtMSMEReg').val(result[0].MSME_REG_NO != null ? result[0].MSME_REG_NO : "");
                    $("#ddlMSME").val($("#ddlMSME option:contains('" + result[0].MSME_STATUS + "')").val());;


                    if (result[0]["KYC_ID_PROOF_CODE"] != null && result[0]["KYC_ID_PROOF_CODE"] != "null") {
                        if (result[0]["KYC_ID_PROOF_CODE"].toUpperCase() == "DL" || result[0]["KYC_ID_PROOF_CODE"].toUpperCase() == "PP") {

                            $("#ID_Exp_date").css('display', 'block');

                            var ID_EXPIRY_DATE = (result[0]["KYC_ID_PROOF_EXPDATE"] != null ? result[0]["KYC_ID_PROOF_EXPDATE"].substring(0, 10) : "");
                            $('#dtIdExp').datetextentry('set_date', ID_EXPIRY_DATE.split("-").reverse().join("-"));
                        }
                    }


                    if (result[0]["KYC_ADD_PROOF_CODE"] != null && result[0]["KYC_ADD_PROOF_CODE"] != "null") {
                        if (result[0]["KYC_ADD_PROOF_CODE"].toUpperCase() == "DL" || result[0]["KYC_ADD_PROOF_CODE"].toUpperCase() == "PP") {

                            $("#ADD_Exp_date").css('display', 'block');

                            var ADD_EXPIRY_DATE = (result[0]["KYC_ADD_PROOF_EXPDATE"] != null ? result[0]["KYC_ADD_PROOF_EXPDATE"].substring(0, 10) : "");
                            $('#dtAddExp').datetextentry('set_date', ADD_EXPIRY_DATE.split("-").reverse().join("-"));

                        }
                    }
                    $("#ModalGroupCD").attr("disabled", "disabled");
                    $("#txtBrokerGroupCD").attr("disabled", "disabled");


                    $('#txtDOBInc').prop('disabled', true);
                    $('#txtAMFIValidUpto').prop('disabled', true);
                    $('#txtAgreementDt').prop('disabled', true);
                    $('.jq-dte-day').prop('disabled', true);
                    $('.jq-dte-month').prop('disabled', true);
                    $('.jq-dte-year').prop('disabled', true);

                    
                    




                }
            }
            else {

                errorModalOpen("Something went wrong");
            }
            //$('#preloader').hide();
        }, null, null, null, true);
}
function ModifyClick() {
    //$("#ddlBrkStatus").attr("disabled", "disabled");
    $("#ModalCode").attr("disabled", "disabled");
    $("#btnAdd").attr("disabled", "disabled");

    if ($('#ddlBrkStatus').val().toUpperCase() == "X") {
        $("#txtBrokerGroupCD").attr("disabled", "disabled");
        $("#ModalGroupCD").attr("disabled", "disabled");
        $("#dvbtnBrokerStatus").show();
        $("#ddlBrkStatus").removeAttr("disabled");
        $("#SpanError").text("This Broker is inactive please make active first for modify.");
    }
    else {
        $("#txtBrokerGroupCD").removeAttr("disabled");
        $("#ModalGroupCD").removeAttr("disabled");
        /*comment by Anjali*/
       // EnableField();
        /*comment by Anjali*/
        $("#txtBrokerCode").attr("disabled", "disabled");
        $("#txtNewRecord").attr("disabled", "disabled");
        $("#btnModify").attr("disabled", "disabled");
        $("#btnSave").removeAttr("disabled");

    }
}
$('#btnModify').on('click', function (e) {
    ModifyClick();
});

$('#btnCancel').on('click', function (e) {
    EnableField();
    ClearField();
    //$("#btnAdd").removeAttr("disabled");
    $("#btnAdd").attr("disabled", "disabled");

    //$("#txtBrokerCode").removeAttr("disabled");
    //$("#txtNewRecord").removeAttr("disabled");
    //$("#ddlBrkStatus").removeAttr("disabled");
    $("#ModalCode").removeAttr("disabled");
    //$("#txtBrokerCode").attr("disabled", "disabled");
    $('#dvBrokerStatus').hide()
    $('#dvbtnBrokerStatus').hide()
    $("#txtNewRecord").val("");
    //$("#txtNewRecord").attr("disabled", "disabled");
    //$("#ddlBrkStatus").attr("disabled", "disabled");
    //$("#ModalCode").attr("disabled", "disabled");
    var UserId = $('#txtUserid').val();
    $('#txtCreatedBy').text(UserId);
    $('#ddlBrkStatus').val("A");
    $("#lblmsg").hide();
});

// Case-insensitive searching (Note - remove the below script for Case sensitive search )
$.expr[":"].contains = $.expr.createPseudo(function (arg) {
    return function (elem) {
        return $(elem).text().toUpperCase().indexOf(arg.toUpperCase()) >= 0;
    };
});

function ClearField() {
    $("#btnQuery").attr("disabled", "disabled");
    $("#btnModify").attr("disabled", "disabled");
    $("#btnSave").attr("disabled", "disabled");
    $('#txtNewRecord').val("NEW RECORD");
    $('#ddlBrkStatus').val("A");
    $('#txtBrokerCode').val("");
    $('#txtTaxStatus').val("");
    $('#txtTaxCode').val("");
    $('#txtBranchCode').val("");
    $('#txtBrokerName').val("");
    $('#txtCertName').val("");
    $('#txtPremises').val("");
    $('#txtPlace').val("");
    $('#txtRoadName').val("");
    $('#txtTaluk').val("");
    $('#txtDistrict').val("");
    $('#txtstate').val("");
    $('#txtstateName').val("");
    $('#txtPinCode').val("");
    $('#txtphone').val("");
    $('#txtPan').val("");
    $('#txtContact').val("");
    $('#txtMobile').val("");
    $('#txtBranch').val("");
    $('#txtPBNo').val("");
    $('#txtTaxStatus').val("");
    $('#txtBrokerGroupCD').val("");
    $('#txtBrokerGroupDescription').val("");
    $('#txtNEFT').val("");
    $('#txtBankBranch').val("");
    $('#txtBankMICR').val("");
    $('#txtBankName').val("");
    $('#txtAccountNo').val("");
    $('#ddlAccountType').val(10);
    $('#txtEmialId').val("");
    $('#txtDOBInc').datetextentry('set_date', '');
    $('#txtRMCode').val("");
    $('#txtRMName').val("");
    $('#txtEmialId').val("");
    $('#ddlPaymentType').val("W");
    $('#ddlAMFInd').val("N");
    $('#txtARNNo').val("");
    $('#txtCityVillage').val("");
    $('#txtAMFIValidUpto').datetextentry('set_date', '');
    $('#txtAgreementDt').datetextentry('set_date', '');

    //$('#txtServiceTaxNo').val("");
    /* $('#txtValidUpto').val("");*/
    /* $('#txtTaxNo').val("");*/
    $('#txtRemarks').val("");
    $('#ddlADOYesNo').val("N");
    $('#txtEmpSapCode').val("");
    $('#txtMobilizedBy').val("");
    $('#txtGSTNumber').val("");
    $('#txtGSTStateCode').val("");
    $('#txtCreatedBy').val("");
    $('#txtCreatedOn').val("");
    $('#txtModifiedBy').val("");
    $('#txtModifiedOn').val("");

    $("#txtAdharno").val("");
    $("#ddlSelectedId").val("-1");
    $("#txtIdProofNo").val("");
    $("#dtIdExp").datetextentry('set_date', '');
    $("#ddlSelectedAddId").val("-1");
    $("#txtAddProofNo").val("");
    $("#dtAddExp").datetextentry('set_date', '');
    $("#ID_Exp_date").css('display', 'none');
    $("#ADD_Exp_date").css('display', 'none');
    $("#SpanError").text("");
}

function DisableField() {

    $("#txtTaxStatus").attr("disabled", "disabled");
    $("#txtBrokerName").attr("disabled", "disabled");
    $("#txtCertName").attr("disabled", "disabled");
    $("#txtPremises").attr("disabled", "disabled");
    $("#txtPlace").attr("disabled", "disabled");
    $("#txtRoadName").attr("disabled", "disabled");
    $("#txtTaluk").attr("disabled", "disabled");
    $("#txtDistrict").attr("disabled", "disabled");
    $("#txtstate").attr("disabled", "disabled");
    $("#txtPinCode").attr("disabled", "disabled");
    $("#txtphone").attr("disabled", "disabled");
    $("#txtPan").attr("disabled", "disabled");
    $("#txtContact").attr("disabled", "disabled");
    $("#txtMobile").attr("disabled", "disabled");
    $("#txtBranch").attr("disabled", "disabled");
    $("#txtPBNo").attr("disabled", "disabled");
    $("#txtTaxStatus").attr("disabled", "disabled");
    $("#txtBrokerGroupCD").attr("disabled", "disabled");
    $("#txtBrokerGroupDescription").attr("disabled", "disabled");
    $("#txtNEFT").attr("disabled", "disabled");
    $("#txtBankBranch").attr("disabled", "disabled");
    $("#txtBankMICR").attr("disabled", "disabled");
    $("#txtBankName").attr("disabled", "disabled");
    $("#txtAccountNo").attr("disabled", "disabled");
    $("#ddlAccountType").attr("disabled", "disabled");
    $("#txtEmialId").attr("disabled", "disabled");
    $("#txtDOBInc").attr("disabled", "disabled");
    $("#txtRMCode").attr("disabled", "disabled");
    $("#txtRMName").attr("disabled", "disabled");
    $("#txtEmialId").attr("disabled", "disabled");
    $("#ddlPaymentType").attr("disabled", "disabled");
    $("#ddlAMFInd").attr("disabled", "disabled");
    $("#txtARNNo").attr("disabled", "disabled");
    $("#txtCityVillage").attr("disabled", "disabled");
    $("#txtAMFIValidUpto").attr("disabled", "disabled");
    //$("#txtServiceTaxNo").attr("disabled", "disabled");
    $("#txtRemarks").attr("disabled", "disabled");
    $("#ddlADOYesNo").attr("disabled", "disabled");
    $("#txtEmpSapCode").attr("disabled", "disabled");
    $("#txtMobilizedBy").attr("disabled", "disabled");
    $("#txtGSTNumber").attr("disabled", "disabled");
    $("#txtGSTStateCode").attr("disabled", "disabled");
    $("#ddlBrkStatus").attr("disabled", "disabled");
    $("#txtTaxCode").attr("disabled", "disabled");
    $("#txtstateName").attr("disabled", "disabled");
    $("#txtServiceTaxNo").attr("disabled", "disabled");
    $("#txtBranchCode").attr("disabled", "disabled");
    $("#txtTaxCode").attr("disabled", "disabled");
    $("#txtBrokerGroupCD").attr("disabled", "disabled");
    $("#txtBankMICR").attr("disabled", "disabled");
    $("#txtstate").attr("disabled", "disabled");
    $("#txtEmpSapCode").attr("disabled", "disabled");
    $("#txtBrokerCode").attr("disabled", "disabled");
    $('#txtAdoCode').attr("disabled", "disabled");
    $('#txtAdoName').attr("disabled", "disabled");


    $('#txtAdharno').attr("disabled", "disabled");
    $('#ddlSelectedId').attr("disabled", "disabled");
    $('#txtIdProofNo').attr("disabled", "disabled");
    $('#ddlSelectedAddId').attr("disabled", "disabled");
    $('#txtAddProofNo').attr("disabled", "disabled");
    $('#btnHD_UploadDocument').attr("disabled", "disabled");
    $('#ddlMSME').attr("disabled", "disabled");
    $('#txtMSMEReg').attr("disabled", "disabled");
    $('#ModalGroupCD').attr("disabled", "disabled");
    $('#txtBrokerGroupCD').attr("disabled", "disabled");


}

function EnableField() {

    $("#txtTaxStatus").removeAttr("disabled");
    $("#txtBranchCode").removeAttr("disabled");
    $("#txtBrokerName").removeAttr("disabled");
    $("#txtCertName").removeAttr("disabled");
    $("#txtPremises").removeAttr("disabled");
    $("#txtPlace").removeAttr("disabled");
    $("#txtRoadName").removeAttr("disabled");
    $("#txtTaluk").removeAttr("disabled");
    $("#txtDistrict").removeAttr("disabled");
    $("#txtstate").removeAttr("disabled");
    $("#txtPinCode").removeAttr("disabled");
    $("#txtphone").removeAttr("disabled");
    $("#txtPan").removeAttr("disabled");
    $("#txtContact").removeAttr("disabled");
    $("#txtMobile").removeAttr("disabled");
    $("#txtBranch").removeAttr("disabled");
    $("#txtPBNo").removeAttr("disabled");
    $("#txtTaxStatus").removeAttr("disabled");
    $("#txtBrokerGroupCD").removeAttr("disabled");
    $("#txtBrokerGroupDescription").removeAttr("disabled");
    $("#txtNEFT").removeAttr("disabled");
    $("#txtBankBranch").removeAttr("disabled");
    $("#txtBankMICR").removeAttr("disabled");
    $("#txtBankName").removeAttr("disabled");
    $("#txtAccountNo").removeAttr("disabled");
    $("#ddlAccountType").removeAttr("disabled");
    $("#txtEmialId").removeAttr("disabled");
    $("#txtDOBInc").removeAttr("disabled");
    $("#txtRMCode").removeAttr("disabled");
    $("#txtRMName").removeAttr("disabled");
    $("#txtEmialId").removeAttr("disabled");
    $("#ddlPaymentType").removeAttr("disabled");
    $("#ddlAMFInd").removeAttr("disabled");
    $("#txtARNNo").removeAttr("disabled");
    $("#txtCityVillage").removeAttr("disabled");
    $("#txtAMFIValidUpto").removeAttr("disabled");
    //$("#txtServiceTaxNo").removeAttr("disabled");
    $("#txtValidUpto").removeAttr("disabled");
    $("#txtTaxNo").removeAttr("disabled");
    $("#txtRemarks").removeAttr("disabled");
    $("#ddlADOYesNo").removeAttr("disabled");
    $("#txtEmpSapCode").removeAttr("disabled");
    $("#txtMobilizedBy").removeAttr("disabled");
    $("#txtGSTNumber").removeAttr("disabled");
    $("#txtGSTStateCode").removeAttr("disabled");
    $("#ddlBrkStatus").removeAttr("disabled");
    $("#txtTaxCode").removeAttr("disabled");
    $("#txtstateName").removeAttr("disabled");
    $("#txtServiceTaxNo").removeAttr("disabled");
    $("#txtBranchCode").removeAttr("disabled");
    $("#txtTaxCode").removeAttr("disabled");
    $("#txtBrokerGroupCD").removeAttr("disabled");
    $("#txtBankMICR").removeAttr("disabled");
    $("#txtstate").removeAttr("disabled");
    $("#txtEmpSapCode").removeAttr("disabled");
    $("#txtBrokerCode").removeAttr("disabled");
    $('#txtAdoCode').removeAttr("disabled");
    $('#txtAdoName').removeAttr("disabled");

    $('#txtAdharno').removeAttr("disabled");
    $('#ddlSelectedId').removeAttr("disabled");
    $('#txtIdProofNo').removeAttr("disabled");
    $('#ddlSelectedAddId').removeAttr("disabled");
    $('#txtAddProofNo').removeAttr("disabled");
    $('#ddlMSME').removeAttr("disabled");
    $('#txtMSMEReg').removeAttr("disabled");
    $('#txtBrokerGroupCD').removeAttr("disabled");
    $('#ModalGroupCD').removeAttr("disabled");
    $('#txtTaxCode').removeAttr("disabled");
    $('#ModalTax').removeAttr("disabled");
    $('#txtBranchCode').removeAttr("disabled");
    $('#ModalBranch').removeAttr("disabled");
    $('#txtBankMICR').removeAttr("disabled");
    $('#ModalBankMICR').removeAttr("disabled");
    $('#txtstate').removeAttr("disabled");
    $('#ModalState').removeAttr("disabled");
    $('#txtRMCode').removeAttr("disabled");
    $('#ModalRMCode').removeAttr("disabled");
    $('#btnUploadfile').removeAttr("disabled");
    $('#ModalEmpSapCode').removeAttr("disabled");
    $('#txtEmpSapCode').removeAttr("disabled");


    $('#txtDOBInc').prop('disabled', false);
    $('#txtAMFIValidUpto').prop('disabled', false);
    $('#txtAgreementDt').prop('disabled', false);
    $('.jq-dte-day').prop('disabled', false);
    $('.jq-dte-month').prop('disabled', false);
    $('.jq-dte-year').prop('disabled', false);


}

function ClearCode() {
    $('#txtBrokerCode').val("");
}

function ClearTaxStatus() {
    $("#txtTaxCode").val("");
    $("#txtTaxStatus").val("");

}
function ClearBranch() {
    $("#txtBranchCode").val("");
    $("#txtBranch").val("");
}
function ClearGroupCD() {
    $("#txtBrokerGroupCD").val("");
    $("#txtBrokerGroupDescription").val("");
}
function ClearBankMICR() {
    $('#txtBankMICR').val("");
    $('#txtNEFT').val("");
    $('#txtBankName').val("");
    $('#txtBankBranch').val("");
}
function ClearState() {
    $("#txtstate").val("");
    $("#txtstateName").val("");
}
function ClearRMCode() {
    $("#txtRMCode").val("");
    $("#txtRMName").val("");
}
function ClearMobilizedBy() {
    $("#txtEmpSapCode").val("");
    $("#txtMobilizedBy").val("");
}
$('#ddlADOYesNo').on('change', function (e) {
    var ADOYesNo = $('#ddlADOYesNo').val();
    if (ADOYesNo == "Y") {
        $('#dvAdoCode').show();
        $('#dvAdoName').show();
    }
    else {
        $('#dvAdoCode').hide();
        $('#dvAdoName').hide();
    }
});




$('#ModalGSTEntry').on('click', function (e) {

    if ($('#txtAddProofNo').val().trim() === "" || $('#ddlSelectedAddId option:selected').val() === "-1") {

        $('#ModalGSTReg').hide();
        $('#lblmsg').show();
        $('#SpanError').text("Before GST Registration please select address proof and Address proof No");
        $('#txtAddProofNo').focus();
        return false;
    }
    else {

        var BrokerCode = $('#txtBrokerCode').val().toUpperCase();
        ExtendedAjaxCall('/BrokerCodeRequest/Get_GST_Details?BrokerCode=' + BrokerCode, null, 'GET', function (result) {
            var htmlstr = "";
            if (result !== null && typeof (result) !== 'undefined') {
                console.log(result);
                if (result.status == "1") {
                    $('#ModalGSTReg').show();
                    $('#tblGSTDtl').show();
                    $('#ErrorMsg').text(result.msgOUT);
                    $('#btnedit').show();

                    /*disable properties*/
                    $('#ddlentitysource').attr('disabled', 'disabled');
                    $('#ddlEntityType').attr('disabled', 'disabled');
                    $('#txtEntityCode').attr('disabled', 'disabled');
                    $('#txtEntityNamee').attr('disabled', 'disabled');
                    $('#ddlConstitution').attr('disabled', 'disabled');
                    $('#txtPAN').attr('disabled', 'disabled');
                    $('#ddlregentity').attr('disabled', 'disabled');
                    $('#txthsncode').attr('disabled', 'disabled');
                    $('#txtservicecategory').attr('disabled', 'disabled');
                    $('#txtcontactno').attr('disabled', 'disabled');
                    $('#txtpremises').attr('disabled', 'disabled');
                    $('#txtroadname').attr('disabled', 'disabled');
                    $('#txtmobileno').attr('disabled', 'disabled');
                    $('#txtphoneno').attr('disabled', 'disabled');
                    $('#txtemailid').attr('disabled', 'disabled');
                    $('#btnsubmit').attr('disabled', 'disabled');
                    $('#txtpincodeGST').attr('disabled', 'disabled');
                    $('#ddlvillage').attr('disabled', 'disabled');
                    $('#ddltaluka').attr('disabled', 'disabled');
                    $('#ddlDistrict').attr('disabled', 'disabled');
                    $('#ddlstate').attr('disabled', 'disabled');
                    /*disable properties*/

                   // $('#txtAddProofNo').focus();
                    $('#txtEntityNameGST').val(result.res.Table[0].ENTITY_TYPE);
                    $('#txtEntityCodeGST').val(result.res.Table[0].ENTITY_CODE);
                    $('#txtEntityNameTypeGST').val(result.res.Table[0].ENTITY_NAME);
                   
                    GetEntityType("Entity_Type", "ddlEntityType");
                    
                    GetEntityType("Entry_Source", "ddlentitysource");
                    $('#ddlentitysource').text(result.res.Table[0].Entry_Source);

                    $("#ddlentitysource").val($("#ddlentitysource option:contains('" + result.res.Table[0].ENTRY_SOURCE + "')").val());

                    $('#ddlEntityType').val('B');
                    $('#txtEntityCode').val(result.res.Table[0].ENTITY_CODE);
                    $('#txtEntityNamee').val(result.res.Table[0].ENTITY_NAME);
                    $('#txtEntityNamee').val(result.res.Table[0].ENTITY_NAME);
                    GetConstitution();
                    //$('#ddlConstitution').text(result.res.Table[0].CONSTITUTION);
                    $("#ddlConstitution").val($("#ddlConstitution option:contains('" + result.res.Table[0].CONSTITUTION + "')").val());
                   
                    
                    $('#txtPAN').val(result.res.Table[0].PAN);
                    GetEntityType("GST_Reg_Entity", "ddlregentity");
                    $("#ddlregentity").val($("#ddlregentity option:contains('" + result.res.Table[0].ISABUSINESSENTITY + "')").val());
                    //$('#ddlregentity').val(result.res.Table[0].PAN);
                    $('#txthsncode').val(result.res.Table[0].HSN_CODE_SAC);
                    $('#txtservicecategory').val(result.res.Table[0].SERVICECATEGORY);
                    $('#txtcontactno').val(result.res.Table[0].PRIMARY_CONTACT_PERSON);
                    
                   
                    $('#txtpremises').val(result.res.Table[0].PREMISES);
                    $('#txtroadname').val(result.res.Table[0].ROAD_NAME);
                    $('#txtmobileno').val(result.res.Table[0].MOBILE_NO);
                    $('#txtphoneno').val(result.res.Table[0].PHONE_NO);
                    $('#txtemailid').val(result.res.Table[0].MAILINGNAME_EMAIL_ID);
                    $('#txtpincodeGST').val(result.res.Table[0].PINCODE).trigger('change');;
                    GetVillage();

                    //$('#ddlvillage').val(result.res.Table[0].LOCATION_CODE).trigger('change');;
                    $("#ddlvillage").val($("#ddlvillage option:contains('" + result.res.Table[0].LOCATIONNAME + "')").val()).trigger('change');;
                    $("#ddltaluka").val($("#ddltaluka option:contains('" + result.res.Table[0].TALUK + "')").val()).trigger('change');;
                    $("#ddlDistrict").val($("#ddlDistrict option:contains('" + result.res.Table[0].DISTRICT + "')").val()).trigger('change');;
                    $("#ddlstate").val($("#ddlstate option:contains('" + result.res.Table[0].STATE + "')").val()).trigger('change');;
                    //$('#ddltaluka').val(result.res.Table[0].TALUK_CODE).trigger('change');;
                    //$('#ddlDistrict').val(result.res.Table[0].DISTRICT_CODE).trigger('change');;
                    //$('#ddlstate').val(result.res.Table[0].STATE).trigger('change');;
                  

                    $('#tblGSTDtl > tbody').empty();
                    /*Bind GST Table*/
                    var htmlstr = "";
                    htmlstr += '<tr class="text-center">';
                    htmlstr += '<td>' + (result.res.Table[0].GSTREGISTRATIONSTATUS ) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].STATE) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].GSTIN_UIN) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].DISTRICT) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].TALUK) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].TALUK) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].PREMISES) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].ROAD_NAME) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].PINCODE) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].PHONE_NO) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].MOBILE_NO) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].MAILINGNAME_EMAIL_ID) + '</td>';
                    htmlstr += '<td>' + (result.res.Table[0].MAILINGNAME_EMAIL_ID) + '</td>';
                   
                    htmlstr += '</tr>';

                    $('#tblGSTDtl > tbody').append(htmlstr);

                   // GetVillage();
                }
                else {
                    $('#SpanError').text("");
                    $('#lblmsg').hide();
                    $('#ModalGSTReg').show();
                    $('#tblGSTDtl').hide();
                    GetConstitution();
                    GetEntityType("Entity_Type", "ddlEntityType");
                    GetEntityType("GST_Reg_Entity", "ddlregentity");
                    GetEntityType("Entry_Source", "ddlentitysource");
                    $('#btnedit').hide();



                    $('#ErrorMsg').text("");
                    $('#txtEntityNameGST').val("");
                    $('#txtEntityCodeGST').val("");
                    $('#txtEntityNameTypeGST').val("");
                    $('#ddlentitysource').val("0");
                    $("#ddlentitysource").removeAttr("disabled");
                    $('#ddlEntityType').val("0");
                    $("#ddlEntityType").removeAttr("disabled");
                    $('#txtEntityCode').val("");
                    $("#txtEntityCode").removeAttr("disabled");
                    $('#txtEntityNamee').val("");
                    $("#txtEntityNamee").removeAttr("disabled");
                    $('#ddlConstitution').val("0");
                    $("#ddlConstitution").removeAttr("disabled");
                    $('#txtPAN').val("");
                    $("#txtPAN").removeAttr("disabled");
                    $('#ddlregentity').val("0");
                    $("#ddlregentity").removeAttr("disabled");
                    $('#txthsncode').val("");
                    $("#txthsncode").removeAttr("disabled");
                    $('#txtservicecategory').val("");
                    $("#txtservicecategory").removeAttr("disabled");
                    $('#txtcontactno').val("");
                    $("#txtcontactno").removeAttr("disabled");
                    $('#txtpincodeGST').val("");
                    $("#txtpincodeGST").removeAttr("disabled");
                    $('#ddlvillage').val("0");
                    $("#ddlvillage").removeAttr("disabled");
                    $('#ddltaluka').val("0");
                    $("#ddltaluka").removeAttr("disabled");
                    $('#ddlDistrict').val("0");
                    $("#ddlDistrict").removeAttr("disabled");
                    $('#ddlstate').val("0");
                    $("#ddlstate").removeAttr("disabled");
                    $('#txtpremises').val("");
                    $("#txtpremises").removeAttr("disabled");
                    $('#txtroadname').val("");
                    $("#txtroadname").removeAttr("disabled");
                    $('#txtmobileno').val("");
                    $("#txtmobileno").removeAttr("disabled");
                    $('#txtphoneno').val("");
                    $("#txtphoneno").removeAttr("disabled");
                    $('#txtemailid').val("");
                    $("#txtemailid").removeAttr("disabled");
                    $("#btnsubmit").removeAttr("disabled");

                }


            }
        }, null, null, null, false);
       // if ($('#txtNewRecord').val == "EXISTING") {
           
            //GetGSTDetails();
        //}
        //else {
        
        //$('#SpanError').text("");
        //$('#lblmsg').hide();
        //$('#ModalGSTReg').show();
        //GetConstitution();
        //GetEntityType("Entity_Type", "ddlEntityType");
        //GetEntityType("GST_Reg_Entity", "ddlregentity");
        //GetEntityType("Entry_Source", "ddlentitysource");
    //}

   
    }

  
  

});

function GetGSTDetails() {
    var BrokerCode = $('#txtBrokerCode').val();
    ExtendedAjaxCall('/BrokerCodeRequest/Get_GST_Details?BrokerCode=' + BrokerCode, null, 'GET', function (result) {
        var htmlstr = "";
        if (result !== null && typeof (result) !== 'undefined') {
            console.log(result);
            if (result.status == "1") {
               
            }


        }
    }, null, null, null, false);
}


$('#ddlMSME').on('change', function () {
    const osvStatus = $(this).val();

    if (osvStatus === 'Y') {
        $('#txtMSMEReg').prop('disabled', false);
        
    } else {
        $('#txtMSMEReg').prop('disabled', true);
    }
});