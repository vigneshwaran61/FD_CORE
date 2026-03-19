$(document).ready(function () {
    // GetConstitution();
    //GetTalDistrict();
    //Get_District();
});

function GetConstitution() {
    ExtendedAjaxCall('/BrokerCodeRequest/Get_Constitution', null, 'GET', function (result) {
        var htmlstr = "";
        if (result !== null && typeof (result) !== 'undefined') {
            console.log(result);
            if (result.status == "1") {
                $("#ddlConstitution").empty();
                $("#ddlConstitution").append($("<option/>", {
                    value: "0",
                    text: "Select"
                }));
                $.each(result.res.Table, function (i, row) {
                    $("#ddlConstitution").append($("<option/>", {
                        value: row.MISC_CD,
                        text: row.MISC_DESC
                    }));
                });
            }


        }
    }, null, null, null, false);

}

function GetEntityType(ConfigType, Dropdown) {
    ExtendedAjaxCall('/BrokerCodeRequest/GetConfigDetails?ConfigType=' + ConfigType, null, 'GET', function (result) {
        var htmlstr = "";
        if (result !== null && typeof (result) !== 'undefined') {
            console.log(result);
            if (result.status == "1") {
                $("#" + Dropdown).empty();
                $("#" + Dropdown).append($("<option/>", {
                    value: "0",
                    text: "Select"
                }));
                $.each(result.res.Table, function (i, row) {
                    $("#" + Dropdown).append($("<option/>", {
                        value: row.CONFIG_CODE,
                        text: row.CONFIG_NAME
                    }));
                });
            }


        }
    }, null, null, null, false);
}




$('#txtpincodeGST').on('keydown', function (e) {
    if (e.key === 'Tab') {
        e.preventDefault(); // Optional: prevent default tab behavior
        const value = $(this).val();
        //GetTalDistrict();
        GetVillage();
    }
});



$("#ddlvillage").on("change", function () {
    var selectedValue = $(this).val(); // Gets the value of the selected option

    ExtendedAjaxCall('/BrokerCodeRequest/GetTaluka?LocCode=' + selectedValue, null, 'GET', function (result) {
        var htmlstr = "";
        if (result !== null && typeof (result) !== 'undefined') {
            console.log(result);
            if (result.status == "1") {
                $("#ddltaluka").empty();
                $("#ddltaluka").append($("<option/>", {
                    value: "0",
                    text: "Select"
                }));
                $.each(result.res.Table, function (i, row) {
                    $("#ddltaluka").append($("<option/>", {
                        value: row.GEO_UNIQCD,
                        text: row.GEO_NAME
                    }));
                });
            }


        }
    }, null, null, null, false);
    // If you want to get custom attributes:
    //var custom1 = $(this).find("option:selected").attr("data-custom1");
    //var custom2 = $(this).find("option:selected").attr("data-custom2");

    //console.log("Selected Value:", selectedValue);
    //console.log("Selected Text:", selectedText);
    //console.log("Custom Attribute 1:", custom1);
    //console.log("Custom Attribute 2:", custom2);
});


$("#ddltaluka").on("change", function () {
    var selectedValue = $(this).val(); // Gets the value of the selected option

    ExtendedAjaxCall('/BrokerCodeRequest/GetDistrict?TalCode=' + selectedValue, null, 'GET', function (result) {
        var htmlstr = "";
        if (result !== null && typeof (result) !== 'undefined') {
            console.log(result);
            if (result.status == "1") {
                $("#ddlDistrict").empty();
                $("#ddlDistrict").append($("<option/>", {
                    value: "0",
                    text: "Select"
                }));
                $.each(result.res.Table, function (i, row) {
                    $("#ddlDistrict").append($("<option/>", {
                        value: row.GEO_UNIQCD,
                        text: row.GEO_NAME
                    }));
                });
            }


        }
    }, null, null, null, false);
    // If you want to get custom attributes:
    //var custom1 = $(this).find("option:selected").attr("data-custom1");
    //var custom2 = $(this).find("option:selected").attr("data-custom2");

    //console.log("Selected Value:", selectedValue);
    //console.log("Selected Text:", selectedText);
    //console.log("Custom Attribute 1:", custom1);
    //console.log("Custom Attribute 2:", custom2);
});


$("#ddlDistrict").on("change", function () {
    var selectedValue = $(this).val(); // Gets the value of the selected option

    ExtendedAjaxCall('/BrokerCodeRequest/GetState?DistCode=' + selectedValue, null, 'GET', function (result) {
        var htmlstr = "";
        if (result !== null && typeof (result) !== 'undefined') {
            console.log(result);
            if (result.status == "1") {
                $("#ddlstate").empty();
                $("#ddlstate").append($("<option/>", {
                    value: "0",
                    text: "Select"
                }));
                $.each(result.res.Table, function (i, row) {
                    $("#ddlstate").append($("<option/>", {
                        value: row.STATE_CODE,
                        text: row.GEO_NAME
                    }));
                });
            }


        }
    }, null, null, null, false);
    // If you want to get custom attributes:
    //var custom1 = $(this).find("option:selected").attr("data-custom1");
    //var custom2 = $(this).find("option:selected").attr("data-custom2");

    //console.log("Selected Value:", selectedValue);
    //console.log("Selected Text:", selectedText);
    //console.log("Custom Attribute 1:", custom1);
    //console.log("Custom Attribute 2:", custom2);
});


function GetVillage() {
    var Pincode = $('#txtpincodeGST').val();
    ExtendedAjaxCall('/BrokerCodeRequest/Get_Pincode_GST?Pincode=' + Pincode, null, 'GET', function (result) {
        var htmlstr = "";
        if (result !== null && typeof (result) !== 'undefined') {
            console.log(result);
            if (result.status == "1") {
                $("#ddlvillage").empty();
                $("#ddlvillage").append($("<option/>", {
                    value: "0",
                    text: "Select"
                }));
                $.each(result.res.Table, function (i, row) {
                    //$("#ddltaluka").append($("<option/>", {
                    //    value: row.GEO_UNIQCD,
                    //    text: row.TRIM(GEO_NAME)
                    //}).attr({ "LATITUDE", row.LATITUDE, "LONGTITUDE", row.LONGITUDE }));

                    $("#ddlvillage").append($("<option/>", {
                        value: row.GEO_UNIQCD,
                        text: row.GEO_NAME
                    }).attr({
                        "LATITUDE": row.LATITUDE,  // Replace ATTRIBUTE1 with your actual data
                        "LONGTITUDE": row.LONGITUDE   // Replace ATTRIBUTE2 with your actual data
                    }));
                });

                //LATITUDE
                //LONGITUDE
                //$('#ddlDistrict').val(result.res.Table[0].DISTRICT_DESC);
                //$('#ddlstate').val(result.res.Table[0].STATE_NAME);
                //$('#txtstatecode').val(result.res.Table[0].STATE_CODE);
            }


        }
    }, null, null, null, false);
}

function GetTalDistrict() {
    var Pincode = $('#txtpincode').val();
    ExtendedAjaxCall('/BrokerCodeRequest/Get_Pincode_GST?Pincode=' + Pincode, null, 'GET', function (result) {
        var htmlstr = "";
        if (result !== null && typeof (result) !== 'undefined') {
            console.log(result);
            if (result.status == "1") {
                $('#ddlDistrict').val(result.res.Table[0].DISTRICT_DESC);
                $('#ddlstate').val(result.res.Table[0].STATE_NAME);
                $('#txtstatecode').val(result.res.Table[0].STATE_CODE);
            }


        }
    }, null, null, null, false);
}

function Get_District() {
    ExtendedAjaxCall('/BrokerCodeRequest/Get_District', null, 'GET', function (result) {
        var htmlstr = "";
        if (result !== null && typeof (result) !== 'undefined') {
            console.log(result);
            if (result.status == "1") {
                $("#ddlDistrict").empty();
                $("#ddlDistrict").append($("<option/>", {
                    value: "0",
                    text: "Select"
                }));
                $.each(result.res.Table, function (i, row) {
                    $("#ddlDistrict").append($("<option/>", {
                        value: row.MISC_CD,
                        text: row.MISC_DESC
                    }));
                });
            }


        }
    }, null, null, null, false);
}


$("#btnsubmit").click(function () {
    if ($('#ddlEntityType option:selected').val() == "0") {
        $('#ErrorMsg').text('Please select Entity Type');
        $("#ddlEntityType").focus();
        return false;
    }
    else if ($('#txtEntityCode').val() == "") {
        $('#ErrorMsg').text('Please enter Entity code');
        $("#txtEntityCode").focus();
        return false;
    }
    else if ($('#ddlConstitution option:selected').val() == "0") {
        $('#ErrorMsg').text('Please select constitution');
        $("#ddlConstitution").focus();
        return false;
    }
    else if ($('#txtPAN').val() == "") {
        $('#ErrorMsg').text('Please enter PAN');
        $("#txtPAN").focus();
        return false;
    }
    else if ($('#ddlregentity option:selected').val() == "0") {
        $('#ErrorMsg').text('Please select GST Registered Entity');
        $("#ddlregentity").focus();
        return false;
    }
    else if ($('#txthsncode').val() == "") {
        $('#ErrorMsg').text('Please enter HSn Code & SAC');
        $("#txthsncode").focus();
        return false;
    }
    else if ($('#txtcontactno').val() == "") {
        $('#ErrorMsg').text('Please enter contact name');
        $("#txtcontactno").focus();
        return false;
    }
    else if ($('#txtpincodeGST').val() == "") {
        $('#ErrorMsg').text('Please enter Pin code');
        $("#txtpincode").focus();
        return false;
    }
    else if ($('#ddlstate option:selected').val() == "") {
        $('#ErrorMsg').text('Please Enter State');
        $("#ddlstate").focus();
        return false;
    }
    else if ($('#ddlDistrict option:selected').val() == "") {
        $('#ErrorMsg').text('Please Enter District');
        $("#ddlDistrict").focus();
        return false;
    }
    else if ($('#ddltaluka option:selected').val() == "") {
        $('#ErrorMsg').text('Please Enter Taluka');
        $("#ddltaluka").focus();
        return false;
    }
    else if ($('#ddlvillag option:selected').val() == "") {
        $('#ErrorMsg').text('Please Enter Village');
        $("#ddlvillage").focus();
        return false;
    }
    else if ($('#txtpremises').val() == "") {
        $('#ErrorMsg').text('Please enter premises');
        $("#txtpremises").focus();
        return false;
    }
    else if ($('#txtroadname').val() == "") {
        $('#ErrorMsg').text('Please enter Road name');
        $("#txtroadname").focus();
        return false;
    }

    else if ($('#txtmobileno').val() == "") {
        $('#ErrorMsg').text('Please enter Mobile no');
        $("#txtmobileno").focus();
        return false;
    }
    else if ($('#txtphoneno').val() == "") {
        $('#ErrorMsg').text('Please enter Phone no');
        $("#txtphoneno").focus();
        return false;
    }
    else if ($('#txtemailid').val() == "") {
        $('#ErrorMsg').text('Please enter Email ID');
        $("#txtemailid").focus();
        return false;
    }
    else {
        $('#ErrorMsg').text('');
        var ObjGSTRegBO = {};
        ObjGSTRegBO.BrokerCode = $('#txtBrokerCode').val();
        ObjGSTRegBO.BrokerName = $('#txtBrokerName').val();
        ObjGSTRegBO.P_ENTITY_CODE = $('#txtEntityCode').val().toUpperCase();;
        ObjGSTRegBO.P_SUPPLIER_NAME = $('#txtEntityNamee').val();
        ObjGSTRegBO.P_LOCATION_CODE = $('#ddlvillage option:selected').val();
        ObjGSTRegBO.P_LOCATION_NAME = $('#ddlvillage option:selected').text();
        ObjGSTRegBO.P_PAN = $('#txtPAN').val();
        ObjGSTRegBO.P_CONSTITUTION = $('#ddlConstitution option:selected').val();
        ObjGSTRegBO.P_PRIMARY_CONTACT_PERSON = $('#txtmobileno').val();
        ObjGSTRegBO.P_PREMISES = $('#txtpremises').val();
        ObjGSTRegBO.P_ROAD_NAME = $('#txtroadname').val();
        ObjGSTRegBO.P_LOCATION_VILLAGE = $('#ddlvillage option:selected').text();
        ObjGSTRegBO.P_TALUK = $('#ddltaluka option:selected').text();
        ObjGSTRegBO.P_TALUK_CODE = $('#ddltaluka option:selected').val();
        ObjGSTRegBO.P_DISTRICT = $('#ddlDistrict option:selected').text();
        ObjGSTRegBO.P_DISTRICT_CODE = $('#ddlDistrict option:selected').val()
        ObjGSTRegBO.P_STATE = $('#ddlstate option:selected').text();
        ObjGSTRegBO.P_PINCODE = $('#txtpincodeGST').val();
        ObjGSTRegBO.P_PHONE_NO = $('#txtphoneno').val();
        ObjGSTRegBO.P_MOBILE_NO = $('#txtmobileno').val();
        ObjGSTRegBO.P_EMAIL_ID = $('#txtemailid').val();
        ObjGSTRegBO.P_HSN_CODE_SAC = $('#txthsncode').val();
        ObjGSTRegBO.P_SERVICE_CATEGORY = $('#txtservicecategory').val();
        ObjGSTRegBO.P_GSTPAYABLEON = "";
        ObjGSTRegBO.P_DATA_SOURCE = "FDCORE";
        ObjGSTRegBO.P_DB_SOURCE = "FDCORE";
        ObjGSTRegBO.P_ENTITY_STATE_CODE = $('#ddlstate option:selected').val();
        ObjGSTRegBO.P_LONGITUDE = $('#ddlvillage option:selected').attr('longtitude');
            ObjGSTRegBO.P_LATITUDE = $('#ddlvillage option:selected').attr('latitude');
        ObjGSTRegBO.P_CONTRACT_NO = $('#txtcontactno').val();
        ObjGSTRegBO.P_AADHAR_NO = $('#txtAdharno').val();
        ObjGSTRegBO.P_GST_STATE_CODE = $('#ddlstate option:selected').val();
        ObjGSTRegBO.P_ENTRY_SOURCE = $('#ddlentitysource option:selected').text();
        ObjGSTRegBO.P_USER_ID = "";
        ObjGSTRegBO.P_IP_ADDRESS = "";
        ObjGSTRegBO.P_TFR_FLAG = "";
        ObjGSTRegBO.P_TFR_DATE = "";
        ObjGSTRegBO.P_GST_DECLARATION = "";
        ObjGSTRegBO.P_GSTIN_UIN = $('#txtAddProofNo').val();

        ObjGSTRegBO.LV_BROKER_ID = $('#hidid').val();
        ObjGSTRegBO.P_MAKER_REMARKS = "";
        ObjGSTRegBO.P_AUTH_ID = "";
        ObjGSTRegBO.P_AUTH_REMARKS = "";
        ObjGSTRegBO.P_AUTH_STATUS = "";
        ObjGSTRegBO.P_AUTH_DATE = "";

        ExtendedAjaxCall('/BrokerCodeRequest/Insert_GST_Details', ObjGSTRegBO, 'POST', function (result) {

            if (result.status == "1") {
                console.log(result.msg);
                $('#SpanError').text(result.msg);
                $('#lblmsg').show();
                //res
                $('#txtGSTNumber').val(result.res);
                $('#txtGSTStateCode').val(result.gastinstatus);
                $('#ModalGSTReg').hide();
                $('#ErrorMsg').text("");
                $('#txtEntityCode').val("");
                $('#txtEntityNamee').val("");
                $('#txtPAN').val("");
                $('#txthsncode').val("");
                $('#txtservicecategory').val("");
                $('#txtcontactno').val("");
                $('#txtpincodeGST').val("");
                $('#txtpremises').val("");
                $('#txtroadname').val("");
                $('#txtmobileno').val("");
                $('#txtphoneno').val("");
                $('#txtemailid').val("");
                $('#ddlvillage').val('0');
                $('#ddltaluka').val('0');
                $('#ddlDistrict').val('0');
                $('#ddlstate').val('0');
            }

        }, null, null, false);
    }

});


function CloseGSTModal() {
    $('#ModalGSTReg').hide();
}

function limitDigits(elem, maxLength) {
    if (elem.value.length > maxLength) {
        elem.value = elem.value.slice(0, maxLength);
    }
}


function EDITGST() {
    /*Enable properties*/
    $('#ddlentitysource').attr('disabled', false);
    $('#ddlEntityType').attr('disabled', false);
    $('#txtEntityCode').attr('disabled', false);
    $('#txtEntityNamee').attr('disabled', false);
    $('#ddlConstitution').attr('disabled', false);
    $('#txtPAN').attr('disabled', false);
    $('#ddlregentity').attr('disabled', false);
    $('#txthsncode').attr('disabled', false);
    $('#txtservicecategory').attr('disabled', false);
    $('#txtcontactno').attr('disabled', false);
    $('#txtpremises').attr('disabled', false);
    $('#txtroadname').attr('disabled', false);
    $('#txtmobileno').attr('disabled', false);
    $('#txtphoneno').attr('disabled', false);
    $('#txtemailid').attr('disabled', false);
    $('#btnsubmit').attr('disabled', false);
    $('#txtpincodeGST').attr('disabled', false);
    $('#ddlvillage').attr('disabled', false);
    $('#ddltaluka').attr('disabled', false);
    $('#ddlDistrict').attr('disabled', false);
    $('#ddlstate').attr('disabled', false);
    /*Enable properties*/
}


$('#txtpremises').on('input', function () {
    let value = $(this).val();
    let sanitized = value.replace(/[^a-zA-Z0-9\s,.-]/g, '');
    $(this).val(sanitized);
});
$('#txtroadname').on('input', function () {
    let value = $(this).val();
    let sanitized = value.replace(/[^a-zA-Z0-9\s,.-]/g, '');
    $(this).val(sanitized);
});


$('#txtemailid').on('blur', function () {
    let email = $(this).val();
    let emailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;

    if (!emailPattern.test(email)) {
        $('#ErrorMsg').text('Please enter a valid email address.');
    } else {
        $('#ErrorMsg').text('');
    }
});

