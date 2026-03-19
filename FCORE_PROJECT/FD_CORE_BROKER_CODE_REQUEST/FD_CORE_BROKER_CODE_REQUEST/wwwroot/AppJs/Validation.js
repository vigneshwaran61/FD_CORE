var EntityDocument = [];
var rowcount = 0;
let FileUploadFlag = "N";
$('#btnSave').on('click', function (e) {
    rowcount = rowcount + 1;
    var BrokerStatus = $('#ddlBrkStatus').val();
    var BrokerCode = $('#txtBrokerCode').val();
    var BrokerName = $('#txtBrokerName').val().replace(/\s\s+/g, ' ').trim(); /*(.replace(/\s+/g, ''); remove all space)*/
    var PanNo = $('#txtPan').val().replace(/\s+/g, '').trim().toUpperCase();
    var EmailId = $('#txtEmialId').val().toUpperCase();
    var DOB = $('#txtDOBInc').val();
    var MobileNo = $('#txtMobile').val();
    var BankAccountNo = $('#txtAccountNo').val();
    var BankMICR = $('#txtBankMICR').val();
    var Branch = $('#txtBranch').val();
    var Taxastatus = $('#txtTaxCode').val();
    var NeftCode = $('#txtNEFT').val();
    var Premises = $('#txtPremises').val()
    var StateCode = $('#txtstate').val();
    var StateDescription = $('#txtstateName').val();
    var Pincode = $('#txtPinCode').val();
    var PageStatus = $('#txtNewRecord').val();
    var BranchCode = $('#txtBranchCode').val();
    var CertName = $('#txtCertName').val();
    var Place = $('#txtPlace').val();
    var RoadName = $('#txtRoadName').val();
    var Taluk = $('#txtTaluk').val();
    var District = $('#txtDistrict').val();
    var phone = $('#txtphone').val();
    var Contact = $('#txtContact').val();
    var PBNo = $('#txtPBNo').val();
    var BrokerGroupCode = $('#txtBrokerGroupCD').val();
    var BrokerGroupDescription = $('#txtBrokerGroupDescription').val();
    var BankBranch = $('#txtBankBranch').val();
    var BankName = $('#txtBankName').val();
    var RMCode = $('#txtRMCode').val();
    var RMName = $('#txtRMName').val();
    var PaymentType = $('#ddlPaymentType').val();
    var AccountType = $('#ddlAccountType').val();
    var AMFInd = $('#ddlAMFInd').val();
    var ARNNo = $('#txtARNNo').val();
    var CityVillage = $('#txtCityVillage').val();
    var AMFIValidUpto = $('#txtAMFIValidUpto').val();
    //var ServiceTaxNo = $('#txtServiceTaxNo').val();
    var ServiceTaxNo = "";
    var Remarks = $('#txtRemarks').val();
    var ADOYesNo = $('#ddlADOYesNo').val();
    var ADOCode = $('#txtAdoCode').val();

    var EmpSapCode = $('#txtEmpCode').html();
    var MobilizedBy = $('#txtEmpSapCode').val();
    var MobilizedByName = $('#txtMobilizedBy').val();
    var GSTNumber = $('#txtGSTNumber').val();
    var GSTStateCode = $('#txtGSTStateCode').val();
    var Errormsg = $("#SpanError").text();
    var P_AGREEMENT_DATE = $('#txtAgreementDt').val();
    var ID_Proof_Exp_Date = $("#dtIdExp").val();
    var Add_Proof_Exp_Date = $("#dtAddExp").val();
    var Aadhar_No = $("#txtAdharno").val();
    var Selected_Id = $('#ddlSelectedId :selected').val();
    var ID_Proof_No = $("#txtIdProofNo").val();
    var Selected_Add_Proof = $('#ddlSelectedAddId :selected').val();
    var Add_Proof_No = $("#txtAddProofNo").val();
    var ID_Proof_Exp_Date = $("#dtIdExp").val();
    var Add_Proof_Exp_Date = $("#dtAddExp").val();


    //KYCUpload.push({
    //    CKYCBNo: rowcount.toString(),
    //    CKYCRelTypeCount: "01",
    //    CKYCImageSequence: rowcount.toString(),
    //    CKYCImageType: RelType,
    //    CKYCDocType: DocType,
    //    CKYCDocSubType: SubDocType,
    //    CKyc_ID_Number: IdNumber,
    //    CKyc_ID_Expiry_Date: ExpDate,
    //    CKYCImageData: Data,
    //    CKYCImageExtension: Ext,
    //    CkyCFolio_No: GFolio_No,
    //    CKYCCategory: category,
    //    CKYCDocCode: DocCode,
    //    CKYCFileName: FileName,
    //    CKYCDMSId: DmsId,
    //    CKYCDmsURL: DmsURL
    //});

    obj = {};
    obj.CKYCBNo = "";
    obj.CKYCRelTypeCount = "";
    obj.CKYCImageSequence = "";
    obj.CKYCImageType = "";
    obj.CKYCDocType = "";
    obj.CKYCDocSubType = "";
    obj.CKyc_ID_Number = "";
    obj.CKyc_ID_Expiry_Date = "";
    obj.CKYCImageData = "";
    obj.CKYCImageExtension = "";
    obj.CkyCFolio_No = "";
    obj.CKYCCategory = "";
    obj.CKYCDocCode = "";
    obj.CKYCBOFOLIONO = "";
    obj.CKYCFileName = "";
    obj.CKYCFilePath = "";
    obj.CKYCDmsURL = "";
    obj.CKYCISMASKED = "";



    //if (BrokerGroupCode == "3010") {
    if (PageStatus != "Existing") {

        if (BrokerCode == "") {
            $("#SpanError").text("Broker Code cannot be blank");
            $("#txtBrokerCode").focus();
            $('#lblmsg').show();
            return false;
        }
    }
    if (PageStatus == "Existing") {
        $("#myModal").modal('hide');
        if (BrokerCode == "") {
            $("#SpanError").text("Broker Code cannot be blank");
            $("#txtBrokerCode").focus();
            $('#lblmsg').show();
            return false;
        }
        else {
            var flag = SpecialCharacter(BrokerCode);
            if (!flag) {
                $('#lblmsg').show();
                return false;
            }
        }
    }
    else {
        $("#myModal").modal('hide');
    }

    if (BrokerStatus == "-1") {
        if (PageStatus != "Existing") {
            BrokerStatus = "A";
        }
    }
    if (BrokerName == "") {
        $("#SpanError").text("Name cannot be blank");
        $("#txtBrokerName").focus();
        $('#lblmsg').show();
        return false;
    }
    else {
        if (BrokerName.length > 50) {
            $("#SpanError").text("Name length cannot exceed 50 characters");
            $("#txtBrokerName").focus();
            $('#lblmsg').show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }
        //else {

        //if (SpecialCharacter(BrokerName) == false) {
        //    $("#SpanError").text("No Special characters are allowed in name");
        //    $('#lblmsg').show();
        //    return false;

        //}
        //if (Character(BrokerName) == false) {
        //    $("#SpanError").text("Name should be character only");
        //    $("#txtBrokerName").focus();
        //    $('#lblmsg').show();
        //    return false;
        //}


        //}
    }
    if (Taxastatus == "") {
        $("#SpanError").text("Tax Status cannot be blank");
        $("#txtTaxCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (BranchCode == "") {
        $("#SpanError").text("Branch cannot be blank");
        $("#txtBranchCode").focus();
        $("#lblmsg").show();

        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (BranchCode != "" && Branch == "") {
        $("#SpanError").text("Branch is not valid.");
        $("#txtBranchCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (PanNo == "") {
        $("#SpanError").text("PanNo cannot be blank");
        $("#txtPan").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        var regex = /([A-Z]){5}([0-9]){4}([A-Z]){1}$/;
        if (!regex.test(PanNo.toUpperCase())) {
            $("#SpanError").text("PAN Number is not Proper,Plz Verify PANNO/IT STATUS");
            $("#txtPan").focus();
            $("#lblmsg").show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }
    }

    if (PaymentType == "-1") {
        $("#SpanError").text("Payment Type Cannot Be Blank");
        $("#ddlPaymentType").focus();
        $("#lblmsg").show();

        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (PaymentType == "R") {
        if (BankMICR == "") {
            $("#SpanError").text("Bank MICR cannot be blank");
            $("#txtBankMICR").focus();
            $("#lblmsg").show();

            return false;
        }
        if (Numeric(BankMICR) == false) {
            $("#SpanError").text("Bank MICR should be numeric field");
            $("#txtBankMICR").focus();
            $("#lblmsg").show();
            return false;
        }
        if (NeftCode == "") {
            $("#SpanError").text("Neft Code cannot be blank");
            $("#txtNEFT").focus();
            $("#lblmsg").show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }
    }
    if (PaymentType == "R") {
        if (BankAccountNo.length < 8) {
            $("#SpanError").text("Account Number should not be lesser than 8 digits, Plz Verify & Correct");
            $("#txtAccountNo").focus();
            $("#lblmsg").show();
            return false;
        }
    }
    if (AccountType == -1) {
        $("#SpanError").text("Select AccountType");
        $("#ddlAccountType").focus();
        $("#lblmsg").show();

        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (BankAccountNo == "") {
        $("#SpanError").text("Bank Account Number cannot be blank");
        $("#txtAccountNo").focus();
        $("#lblmsg").show();
        return false;
    } else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    //if (BrokerGroupCode == "") {
    //    $("#SpanError").text("Broker Group Code cannot be blank");
    //    $("#txtBrokerGroupCD").focus();
    //    $("#lblmsg").show();
    //    return false;
    //}

    //if (EmailId == "") {
    //    $("#SpanError").text("EmailId cannot be blank");
    //    $("#txtEmialId").focus();
    //    $("#lblmsg").show();
    //    return false;
    //} else
    //if (ValidateEmailId(EmailId) == false) {
    //    $("#SpanError").text("Invalid EmailId not in a proper format");
    //    $("#txtEmialId").focus();
    //    $("#lblmsg").show();
    //    return false;
    //}
    //else {
    //    $("#SpanError").text("");
    //    $("#lblmsg").hide();
    // }
    if (DOB == "") {
        $("#SpanError").text("DOB cannot be blank");
        $("#txtDOBInc").focus();
        $("#lblmsg").show();

        return false;
    }
    else {
        //var D = DOB.split("/");
        //DOBVerify = D[1] + "/" + D[0] + "/" + D[2];

        DOBVerify = DOB;
        //if (validatedate(DOBVerify) == false) {
        //    $("#SpanError").text("DOB should be dd/mm/yyyy format");
        //    $("#txtDOBInc").focus();
        //    $("#lblmsg").show();
        //    return false;
        //}
        if (ageCalculator(DOBVerify) > 100) {
            $("#SpanError").text("DOB should not be over 100");
            $("#txtDOBInc").focus();
            $("#lblmsg").show();
            return false;
        }

        //if (TodaysDate(DOBVerify) == false) {
        //    $("#SpanError").text("DOB should be less than today's date");
        //    $("#txtDOBInc").focus();
        //    $("#lblmsg").show();
        //    return false;
        //}
        if (DateNotGreaterThanTodaysDate(DOBVerify) == false) {
            $("#SpanError").text("DOB should be less than today's date");
            $("#txtDOBInc").focus();
            $("#lblmsg").show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }

    }
    if (MobileNo == "") {
        $("#SpanError").text("Mobile Number cannot be blank");
        $("#txtMobile").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        if (MobileNo.length > 10) {
            $("#SpanError").text("Mobile Number length cannot exceed 10 charater");
            $("#txtMobile").focus();
            $("#lblmsg").show();
            return false;
        }
        if (MobileNo.length != 10) {
            $("#SpanError").text("Please check Mobile No length upto 10 digit");
            $("#txtMobile").focus();
            $("#lblmsg").show();
            return false;
        }
        if (Numeric(MobileNo) == false) {
            $("#SpanError").text("Mobile Number should be numeric field");
            $("#txtMobile").focus();
            $("#lblmsg").show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }
    }

    if (Premises == "") {
        $("#SpanError").text("Premises cannot be blank");
        $("#txtPremises").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (StateCode == "") {
        $("#SpanError").text("State Cannot be blank");
        $("#txtstate").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (StateDescription == "") {
        $("#SpanError").text("State Code/Name Cannot be blank");
        $("#txtstate").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (Pincode == "") {
        $("#SpanError").text("Pincode cannot be blank");
        $("#txtPinCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (Pincode.length != "6") {
        $("#SpanError").text("Pincode length is 6 digit only.");
        $("#txtPinCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (RMCode == "") {
        $("#SpanError").text("RMcode cannot be blank");
        $("#txtRMCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    //if (RMName == "") {
    //    $("#SpanError").text("Please select valid RMCode");
    //    $("#txtRMCode").focus();
    //    $("#lblmsg").show();
    //    return false;
    //}
    //else {
    //    $("#SpanError").text("");
    //    $("#lblmsg").hide();
    //}
    if (CertName == "") {
        $("#SpanError").text("Certificate name cannot be blank");
        $("#txtCertName").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    //if (AMFIValidUpto != "") {
    //    if (validatedate(AMFIValidUpto) == false) {
    //        $("#SpanError").text("AMFIValidUpto should be dd/mm/yyyy format");
    //        $("#txtAMFIValidUpto").focus();
    //        $("#lblmsg").show();
    //        return false;
    //    }
    //}
    //else {
    //    $("#SpanError").text("");
    //    $("#lblmsg").hide();
    //}
    if (MobilizedBy == "") {
        $("#SpanError").text("Please select valid Mobilized by Emp. SAP Code Other than FD Dept");
        $("#txtEmpSapCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (RMCode == MobilizedBy) {
        $("#SpanError").text("RM CODE & Employee Code Both Cannot be Same");
        $("#txtRMCode").focus();
        $("#lblmsg").show();
        return false;
    }

    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }




  
    if (Selected_Id == "-1" || Selected_Id == undefined) {
        $("#SpanError").text("Please select id proof");
        $("#ddlSelectedId").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }

  

    if (ID_Proof_No == "" ) {
        $("#SpanError").text("Id No cannot be blank");
        $("#txtIdProofNo").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }

    if (Selected_Id == 'DL' || Selected_Id == 'PP') {
        if (ID_Proof_Exp_Date == "") {
            $("#SpanError").text("Please enter ID proof expiry date");
            $("#dtIdExp").focus();
            $("#lblmsg").show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }
    }

    if (Selected_Add_Proof == "-1" || Selected_Add_Proof == undefined) {
        $("#SpanError").text("Please select Address proof");
        $("#ddlSelectedAddId").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }

  

    if (Add_Proof_No == "") {
        $("#SpanError").text("Address Proof no cannot be blank");
        $("#txtAddProofNo").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (Selected_Add_Proof == 'DL' || Selected_Add_Proof == 'PP') {
        if (Add_Proof_Exp_Date == "") {
            $("#SpanError").text("Please enter Address ID proof expiry date");
            $("#dtAddExp").focus();
            $("#lblmsg").show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }
    }

    $("#myModal").modal('show');
});

function checkvalidate() {

}
$('#btnCancelBrokMast').on('click', function (e) {
    $("#myModal").modal('hide');
});

$('#btnsaveBrokerMaster').on('click', function (e) {
    $("#myModal").modal('hide');
    $("#SpanError").text("");
    var BrokerStatus = $('#ddlBrkStatus').val().toUpperCase();
    var BrokerCode = $('#txtBrokerCode').val().toUpperCase();
    var BrokerName = $('#txtBrokerName').val().replace(/\s\s+/g, ' ').trim().toUpperCase(); /*(.replace(/\s+/g, ''); remove all space)*/
    var PanNo = $('#txtPan').val().replace(/\s+/g, '').trim().toUpperCase();
    var EmailId = $('#txtEmialId').val().toUpperCase();
    var DOB = $('#txtDOBInc').val().toUpperCase();
    var MobileNo = $('#txtMobile').val().toUpperCase();
    var BankAccountNo = $('#txtAccountNo').val().toUpperCase();
    var BankMICR = $('#txtBankMICR').val().toUpperCase();
    var Branch = $('#txtBranch').val().toUpperCase();
    var Taxastatus = $('#txtTaxCode').val().toUpperCase();
    var NeftCode = $('#txtNEFT').val().toUpperCase();
    var Premises = $('#txtPremises').val().toUpperCase();
    var StateCode = $('#txtstate').val().toUpperCase();
    var StateDescription = $('#txtstateName').val().toUpperCase();
    var Pincode = $('#txtPinCode').val().toUpperCase();
    var PageStatus = $('#txtNewRecord').val().toUpperCase();
    var BranchCode = $('#txtBranchCode').val().toUpperCase();
    var CertName = $('#txtCertName').val().toUpperCase();
    var Place = $('#txtPlace').val().toUpperCase();
    var RoadName = $('#txtRoadName').val().toUpperCase();
    var Taluk = $('#txtTaluk').val().toUpperCase();
    var District = $('#txtDistrict').val().toUpperCase();
    var phone = $('#txtphone').val().toUpperCase().toUpperCase();
    var Contact = $('#txtContact').val().toUpperCase();
    var PBNo = $('#txtPBNo').val().toUpperCase();
    var BrokerGroupCode = $('#txtBrokerGroupCD').val().toUpperCase();
    var BrokerGroupDescription = $('#txtBrokerGroupDescription').val().toUpperCase();
    var BankBranch = $('#txtBankBranch').val().toUpperCase();
    var BankName = $('#txtBankName').val().toUpperCase();
    var RMCode = $('#txtRMCode').val().toUpperCase();
    var RMName = $('#txtRMName').val().toUpperCase();
    var PaymentType = $('#ddlPaymentType').val().toUpperCase();
    var AccountType = $('#ddlAccountType').val().toUpperCase();
    var AMFInd = $('#ddlAMFInd').val();
    var ARNNo = $('#txtARNNo').val().toUpperCase();
    var CityVillage = $('#txtCityVillage').val().toUpperCase();
    var AMFIValidUpto = $('#txtAMFIValidUpto').val().toUpperCase();
    //var ServiceTaxNo = $('#txtServiceTaxNo').val();
    var ServiceTaxNo = "";
    var Remarks = $('#txtRemarks').val().toUpperCase();
    var ADOYesNo = $('#ddlADOYesNo').val();
    var ADOCode = $('#txtAdoCode').val().toUpperCase();
    var EmpSapCode = $('#txtEmpCode').html().toUpperCase();
    var MobilizedBy = $('#txtEmpSapCode').val().toUpperCase();
    var MobilizedByName = $('#txtMobilizedBy').val().toUpperCase();
    var GSTNumber = $('#txtGSTNumber').val().toUpperCase();
    var GSTStateCode = $('#txtGSTStateCode').val().toUpperCase();
    var P_AGREEMENT_DATE = $('#txtAgreementDt').val().toUpperCase();
    var Errormsg = $("#SpanError").text();
    var Aadhar_No = $("#txtAdharno").val();
    var Selected_Id = $('#ddlSelectedId :selected').val();
    var ID_Proof_No = $("#txtIdProofNo").val();
    var Selected_Add_Proof = $('#ddlSelectedAddId :selected').val();
    var Add_Proof_No = $("#txtAddProofNo").val();
    var ID_Proof_Exp_Date = $("#dtIdExp").val();
    var Add_Proof_Exp_Date = $("#dtAddExp").val();
    var UCIC_No = $("#txtUCICNo").val();
    var UCICSUBMISSION = "";
    var GST_NO = $('#txtGSTNumber').val();
    var GST_NO = $('#txtGSTNumber').val();
    var KYC_DOC_STATUS = "";
    var MAKER_ID = "";
    var MAKER_REMARKS = "";
    var MAKER_STATUS = "";
    var MAKER_ENTRY_DATE = "";
    var AUTH_ID = "";
    var AUTH_REMARKS = "";
    var AUTH_STATUS = "";
    var AUTH_DATE = "";
    var STATUS = "";
    var COMMUNICATION_MODE = "";
    var COMMUNICATION_SENT = "";
    var COMMUNICATION_DATE = "";
    var MSME_STATUS = $('#ddlMSME option:selected').text();
    var MSME_REG_NO = $('#txtMSMEReg').val();


    if (PageStatus != "Existing") {
        if (BrokerCode == "") {
            $("#SpanError").text("Broker Code cannot be blank");
            $("#txtBrokerCode").focus();
            $('#lblmsg').show();
            return false;
        }
    }
    if (PageStatus == "Existing") {
        $("#myModal").modal('hide');
        if (BrokerCode == "") {
            $("#SpanError").text("Broker Code cannot be blank");
            $("#txtBrokerCode").focus();
            $('#lblmsg').show();
            return false;
        }
        else {
            var flag = SpecialCharacter(BrokerCode);
            if (!flag) {
                $('#lblmsg').show();
                return false;
            }
        }
    }
    else {
        $("#myModal").modal('hide');
    }

    if (BrokerStatus == "-1") {
        if (PageStatus != "Existing") {
            BrokerStatus = "A";
        }
    }
    if (BrokerName == "") {
        $("#SpanError").text("Name cannot be blank");
        $("#txtBrokerName").focus();
        $('#lblmsg').show();
        return false;
    }
    else {
        if (BrokerName.length > 50) {
            $("#SpanError").text("Name length cannot exceed 50 characters");
            $("#txtBrokerName").focus();
            $('#lblmsg').show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }
        //else {

        //if (SpecialCharacter(BrokerName) == false) {
        //    $("#SpanError").text("No Special characters are allowed in name");
        //    $('#lblmsg').show();
        //    return false;

        //}
        //if (Character(BrokerName) == false) {
        //    $("#SpanError").text("Name should be character only");
        //    $("#txtBrokerName").focus();
        //    $('#lblmsg').show();
        //    return false;
        //}


        //}
    }
    if (Taxastatus == "") {
        $("#SpanError").text("Tax Status cannot be blank");
        $("#txtTaxCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (BranchCode == "") {
        $("#SpanError").text("Branch cannot be blank");
        $("#txtBranchCode").focus();
        $("#lblmsg").show();

        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (BranchCode != "" && Branch == "") {
        $("#SpanError").text("Branch is not valid.");
        $("#txtBranchCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (PanNo == "") {
        $("#SpanError").text("PanNo cannot be blank");
        $("#txtPan").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        var regex = /([A-Z]){5}([0-9]){4}([A-Z]){1}$/;
        if (!regex.test(PanNo.toUpperCase())) {
            $("#SpanError").text("PAN Number is not Proper,Plz Verify PANNO/IT STATUS");
            $("#txtPan").focus();
            $("#lblmsg").show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }
    }

    if (PaymentType == "-1") {
        $("#SpanError").text("Payment Type Cannot Be Blank");
        $("#ddlPaymentType").focus();
        $("#lblmsg").show();

        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (PaymentType == "R") {
        if (BankMICR == "") {
            $("#SpanError").text("Bank MICR cannot be blank");
            $("#txtBankMICR").focus();
            $("#lblmsg").show();

            return false;
        }
        if (Numeric(BankMICR) == false) {
            $("#SpanError").text("Bank MICR should be numeric field");
            $("#txtBankMICR").focus();
            $("#lblmsg").show();
            return false;
        }
        if (NeftCode == "") {
            $("#SpanError").text("Neft Code cannot be blank");
            $("#txtNEFT").focus();
            $("#lblmsg").show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }
    }

    if (AccountType == -1) {
        $("#SpanError").text("Select AccountType");
        $("#ddlAccountType").focus();
        $("#lblmsg").show();

        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (BankAccountNo == "") {
        $("#SpanError").text("Bank Account Number cannot be blank");
        $("#txtAccountNo").focus();
        $("#lblmsg").show();
        return false;
    } else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (PaymentType == "R") {
        if (BankAccountNo.length < 8) {
            $("#SpanError").text("Account Number should not be lesser than 8 digits, Plz Verify & Correct");
            $("#txtAccountNo").focus();
            $("#lblmsg").show();
            return false;
        }
    }
    //if (BrokerGroupCode == "") {
    //    $("#SpanError").text("Broker Group Code cannot be blank");
    //    $("#txtBrokerGroupCD").focus();
    //    $("#lblmsg").show();
    //    return false;
    //}

    //if (EmailId == "") {
    //    $("#SpanError").text("EmailId cannot be blank");
    //    $("#txtEmialId").focus();
    //    $("#lblmsg").show();
    //    return false;
    //} else
    //if (ValidateEmailId(EmailId) == false) {
    //    $("#SpanError").text("Invalid EmailId not in a proper format");
    //    $("#txtEmialId").focus();
    //    $("#lblmsg").show();
    //    return false;
    //}
    //else {
    //    $("#SpanError").text("");
    //    $("#lblmsg").hide();
   // }
    if (DOB == "") {
        $("#SpanError").text("DOB cannot be blank");
        $("#txtDOBInc").focus();
        $("#lblmsg").show();

        return false;
    }
    else {
        //var D = DOB.split("/");
        //DOBVerify = D[1] + "/" + D[0] + "/" + D[2];

        DOBVerify = DOB;
        //if (validatedate(DOBVerify) == false) {
        //    $("#SpanError").text("DOB should be dd/mm/yyyy format");
        //    $("#txtDOBInc").focus();
        //    $("#lblmsg").show();
        //    return false;
        //}
        if (ageCalculator(DOBVerify) > 100) {
            $("#SpanError").text("DOB should not be over 100");
            $("#txtDOBInc").focus();
            $("#lblmsg").show();
            return false;
        }
        if (DateNotGreaterThanTodaysDate(DOBVerify) == false) {
            $("#SpanError").text("DOB should be less than today's date");
            $("#txtDOBInc").focus();
            $("#lblmsg").show();
            return false;
        }

        //if (TodaysDate(DOBVerify) == false) {
        //    $("#SpanError").text("DOB should be less than today's date");
        //    $("#txtDOBInc").focus();
        //    $("#lblmsg").show();
        //    return false;
        //}
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }

    }
    if (MobileNo == "") {
        $("#SpanError").text("Mobile Number cannot be blank");
        $("#txtMobile").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        if (MobileNo.length > 10) {
            $("#SpanError").text("Mobile Number length cannot exceed 10 charater");
            $("#txtMobile").focus();
            $("#lblmsg").show();
            return false;
        }
        if (MobileNo.length != 10) {
            $("#SpanError").text("Please check Mobile No length upto 10 digit");
            $("#txtMobile").focus();
            $("#lblmsg").show();
            return false;
        }
        if (Numeric(MobileNo) == false) {
            $("#SpanError").text("Mobile Number should be numeric field");
            $("#txtMobile").focus();
            $("#lblmsg").show();
            return false;
        }
        else {
            $("#SpanError").text("");
            $("#lblmsg").hide();
        }
    }

    if (Premises == "") {
        $("#SpanError").text("Premises cannot be blank");
        $("#txtPremises").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (StateCode == "") {
        $("#SpanError").text("State Cannot be blank");
        $("#txtstate").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (StateDescription == "") {
        $("#SpanError").text("State Code/Name Cannot be blank");
        $("#txtstate").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (Pincode == "") {
        $("#SpanError").text("Pincode cannot be blank");
        $("#txtPinCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (Pincode.length != "6") {
        $("#SpanError").text("Pincode length should be 6 digit");
        $("#txtPinCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (RMCode == "") {
        $("#SpanError").text("RMcode cannot be blank");
        $("#txtRMCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    //if (RMName == "") {
    //    $("#SpanError").text("Please select valid RMCode");
    //    $("#txtRMCode").focus();
    //    $("#lblmsg").show();
    //    return false;
    //}
    //else {
    //    $("#SpanError").text("");
    //    $("#lblmsg").hide();
    //}
    if (MobilizedBy == "") {
        $("#SpanError").text("Please select valid Mobilized by Emp. SAP Code Other than FD Dept");
        $("#txtEmpSapCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (CertName == "") {
        $("#SpanError").text("Certificate name cannot be blank");
        $("#txtCertName").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    //if (AMFIValidUpto != "") {
    //    if (validatedate(AMFIValidUpto) == false) {
    //        $("#SpanError").text("AMFIValidUpto should be dd/mm/yyyy format");
    //        $("#txtAMFIValidUpto").focus();
    //        $("#lblmsg").show();
    //        return false;
    //    }
    //}
    //else {
    //    $("#SpanError").text("");
    //    $("#lblmsg").hide();
    //}
    if (RMCode == MobilizedBy) {
        $("#SpanError").text("RM CODE & Employee Code Both Cannot be Same");
        $("#txtRMCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if ($('#txtNewRecord').val() == "NEW RECORD" & FileUploadFlag == "N") {
        $("#SpanError").text("Please Upload file");
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    if (Aadhar_No == "" && $('#txtTaxCode').val() == "I") {
        $("#SpanError").text("Please Enter Aadhar no");
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
    //if ($('#ddlMSME option:selected').val() == "Y" && $('#txtMSMEReg').val() == "") {
    //    $("#SpanError").text("MSME ");
    //    $("#txtRMCode").focus();
    //    $("#lblmsg").show();
    //    return false;
    //}
    var BrokerMaster_Bo = {};
    BrokerMaster_Bo.BrokerCode = BrokerCode;
    BrokerMaster_Bo.BrokerID = $('#hidid').val();
    BrokerMaster_Bo.BrokerName = BrokerName;
    BrokerMaster_Bo.PAN = PanNo;
    BrokerMaster_Bo.EmailID = EmailId;
    BrokerMaster_Bo.DOBIncDt = DOB;
    BrokerMaster_Bo.Mobile = MobileNo;
    BrokerMaster_Bo.AccountNo = BankAccountNo;
    BrokerMaster_Bo.BankMICR = BankMICR;
    BrokerMaster_Bo.Branch = Branch;
    BrokerMaster_Bo.TaxStatus = Taxastatus;
    BrokerMaster_Bo.NEFT = NeftCode;
    BrokerMaster_Bo.Premises = Premises;
    BrokerMaster_Bo.State = StateCode;
    BrokerMaster_Bo.StateDescription = StateDescription;
    BrokerMaster_Bo.PinCode = Pincode;
    BrokerMaster_Bo.PageStatus = PageStatus;
    BrokerMaster_Bo.BranchCode = BranchCode;
    BrokerMaster_Bo.CertName = CertName;
    BrokerMaster_Bo.Place = Place;
    BrokerMaster_Bo.RoadName = RoadName;
    BrokerMaster_Bo.Taluk = Taluk;
    BrokerMaster_Bo.District = District;
    BrokerMaster_Bo.Phone = phone;
    BrokerMaster_Bo.Contact = Contact;
    BrokerMaster_Bo.PBNo = PBNo;
    BrokerMaster_Bo.BrokerGroupCode = BrokerGroupCode;
    BrokerMaster_Bo.BrokerGroupDescription = BrokerGroupDescription;
    BrokerMaster_Bo.BankBranch = BankBranch;
    BrokerMaster_Bo.BankName = BankName;
    BrokerMaster_Bo.RMCode = RMCode;
    BrokerMaster_Bo.RMName = RMName;
    BrokerMaster_Bo.PaymentType = PaymentType;
    BrokerMaster_Bo.AccountType = AccountType;
    BrokerMaster_Bo.BrokerStatus = BrokerStatus;
    BrokerMaster_Bo.AMFIInd = AMFInd;
    BrokerMaster_Bo.ARNNo = ARNNo;
    BrokerMaster_Bo.CityVillage = CityVillage;
    BrokerMaster_Bo.AMFIValidUpto = AMFIValidUpto;
    BrokerMaster_Bo.ServiceTaxNo = ServiceTaxNo;
    //BrokerMaster.ValidUpto = ValidUpto;
    //BrokerMaster. = TaxNo;
    BrokerMaster_Bo.Remarks = Remarks;
    BrokerMaster_Bo.ADOYesNo = ADOYesNo;
    BrokerMaster_Bo.ADOCode = ADOCode;
    BrokerMaster_Bo.EmpSAPCode = EmpSapCode;
    BrokerMaster_Bo.Mobilisedby = MobilizedBy;
    BrokerMaster_Bo.MobilisedbyName = MobilizedByName;
    BrokerMaster_Bo.GSTNumber = GSTNumber;
    BrokerMaster_Bo.GSTStateCode = GSTStateCode;
    BrokerMaster_Bo.P_AGREEMENT_DATE = P_AGREEMENT_DATE;
    BrokerMaster_Bo.AADHAR_NO = Aadhar_No;
    BrokerMaster_Bo.ID_PROOF = Selected_Id;
    BrokerMaster_Bo.ID_PROOF_NO = ID_Proof_No;
    BrokerMaster_Bo.ADD_PROOF = Selected_Add_Proof;
    BrokerMaster_Bo.ADD_PROOF_NO = Add_Proof_No;
    BrokerMaster_Bo.ID_PROOF_EXP_DATE = ID_Proof_Exp_Date;
    BrokerMaster_Bo.ADD_PROOF_EXP_DATE = Add_Proof_Exp_Date;
    BrokerMaster_Bo.UCIC = UCIC_No;
    BrokerMaster_Bo.UCIC_SUBMISSION = UCICSUBMISSION;
    BrokerMaster_Bo.GST_NO = GST_NO;
    BrokerMaster_Bo.KYC_DOC_STATUS = KYC_DOC_STATUS;
    BrokerMaster_Bo.MAKER_ID = MAKER_ID;
    BrokerMaster_Bo.MAKER_REMARKS = MAKER_REMARKS;
    BrokerMaster_Bo.MAKER_STATUS = MAKER_STATUS;
    BrokerMaster_Bo.MAKER_ENTRY_DATE = MAKER_ENTRY_DATE;
    BrokerMaster_Bo.AUTH_ID = AUTH_ID;
    BrokerMaster_Bo.AUTH_REMARKS = AUTH_REMARKS;
    BrokerMaster_Bo.AUTH_STATUS = AUTH_STATUS;
    BrokerMaster_Bo.AUTH_DATE = AUTH_DATE;
    BrokerMaster_Bo.COMMUNICATION_MODE = COMMUNICATION_MODE;
    BrokerMaster_Bo.COMMUNICATION_SENT = COMMUNICATION_SENT;
    BrokerMaster_Bo.COMMUNICATION_DATE = COMMUNICATION_DATE;
    BrokerMaster_Bo.MSME_STATUS = MSME_STATUS;
    BrokerMaster_Bo.MSME_REG_NO = MSME_REG_NO;




    if (Errormsg == "") {
        if (PageStatus == "NEW RECORD") {
            SaveBrokerMater(BrokerMaster_Bo)

        }
        //else {
        //    UpdateBrokerMater(BrokerMaster_Bo)
        //}
    }

});


$('#btnUploadfile').on('click', function (e) {
    if ($('#Inputfile').val() == "") {
        $("#SpanError").text("Please select file to upload");
        $("#lblmsg").show();
        return false;
    }
    else if ($('#txtBrokerCode').val() == "") {
        $("#SpanError").text("Please enter broker code");
        $("#lblmsg").show();
        return false;
    }
    //else if ($('#txtAdharno').val() == "") {
    //    $("#SpanError").text("Please enter Aadhar no");
    //    $("#lblmsg").show();
    //    return false;
    //}
    else if ($('#ddlSelectedId option:selected').val() == "-1") {
        $("#SpanError").text("Please select ID Proof");
        $("#lblmsg").show();
        return false;
    }
    else if ($('#txtIdProofNo').val() == "") {
        $("#SpanError").text("Please enter ID Proof no");
        $("#lblmsg").show();
        return false;
    }
    else if ($('#ddlSelectedAddId option:selected').val() == "-1") {
        $("#SpanError").text("Please select address proof");
        $("#lblmsg").show();
        return false;
    }
    else if ($('#txtAddProofNo').val() == "") {
        $("#SpanError").text("Please enter address proof no");
        $("#lblmsg").show();
        return false;
    }
    else {
        //$('#Inputfile')
        var files = $('#Inputfile')[0].files;
        const fileInput = $('#Inputfile')[0].files[0];
        var strString = $('#ddlSelectedId option:selected').text();
        var DocSubType = $('#ddlSelectedId option:selected').text();
        var S1 = strString.split('-');
        var formData = new FormData();
        formData.append('DocFile', fileInput);
        //formData.append("DocType", S1[0].replace(/\s+/g, ''));

        var fileName = fileInput.name;
        var extension = fileName.substring(fileName.lastIndexOf('.') + 1).toLowerCase();
        // var fileName = fileInput.name;

        //obj = {};
        //obj.CKYCBNo = "";
        //obj.CKYCRelTypeCount = "";
        //obj.CKYCImageSequence = "";
        //obj.CKYCImageType = fileInput.type;;
        //obj.CKYCDocType = strString;
        //obj.CKYCDocSubType = DocSubType;
        //obj.CKyc_ID_Number = $('#txtIdProofNo').val();
        //obj.CKyc_ID_Expiry_Date = $('#dtIdExp').val();
        //obj.CKYCImageData = "";
        //obj.CKYCImageExtension = extension;
        //obj.CkyCFolio_No = "";
        //obj.CKYCCategory = "IDENTPRF";
        //obj.CKYCDocCode = $('#ddlSelectedId option:selected').val();
        //obj.CKYCBOFOLIONO = "";
        //obj.CKYCFileName = fileName;
        //obj.CKYCFilePath = "";
        //obj.CKYCDmsURL = "";
        //obj.CKYCISMASKED = "";

        formData.append("DocFile", fileInput); // This is the actual file
        formData.append("CKYCFileName", fileInput.name);
        formData.append("CKYCImageType", fileInput.type);
        formData.append("CKYCImageExtension", fileInput.name.split('.').pop().toLowerCase());
        formData.append("CKyc_ID_Number", $('#hidid').val());
        formData.append("CKyc_ID_Expiry_Date", $('#dtIdExp').val());
        formData.append("CKYCDocCode", $('#txtIdProofNo').val());
        formData.append("CKYCDocType", strString);
        formData.append("CKYCDocSubType", DocSubType);
        formData.append("CKYCCategory", "IDENTPRF");


        $.ajax({
            url: '/WA_FD_CORE_BROKER_CODE_REQUEST/BrokerCodeRequest/SaveData', // Replace with your actual endpoint
          //  url: '/BrokerCodeRequest/SaveData', // Replace with your actual endpoint
            type: 'POST',
            data: formData,
            contentType: false,
            processData: false,
            success: function (response) {
                console.log("Success:", response.result);
                $("#SpanError").text(response.result);
                $("#lblmsg").show();
                FileUploadFlag = "Y";
            },
            error: function (error) {
                console.error("Error:", error);
            }
        });
    }
    


    
});


$('#ddlMSME').change(function () {
    var selectedValue = $(this).val();
    var regNo = $('#registrationNo').val().trim();

    if (selectedValue === 'Y') {
        $('#txtMSMEReg').attr('required', true);
    } else {
        $('#registrationNo').removeAttr('required');
        $('#errorMsg').hide();
    }
});



$('#btn_DedupeResult').on('click', function (e) {
  // alert("Hiiiiiiiiiiiiiiiiii")
    //var BrokerStatus = $('#ddlBrkStatus').val().toUpperCase();
    var BrokerCode = $('#txtBrokerCode').val().toUpperCase();
    var BrokerName = $('#txtBrokerName').val().replace(/\s\s+/g, ' ').trim().toUpperCase(); /*(.replace(/\s+/g, ''); remove all space)*/
    var PanNo = $('#txtPan').val().replace(/\s+/g, '').trim().toUpperCase();
    var EmailId = $('#txtEmialId').val().toUpperCase();
    var DOB = $('#txtDOBInc').val().toUpperCase();
    var MobileNo = $('#txtMobile').val().toUpperCase();
    var BankAccountNo = $('#txtAccountNo').val().toUpperCase();
  //  var BankMICR = $('#txtBankMICR').val().toUpperCase();
   // var Branch = $('#txtBranch').val().toUpperCase();
    var Taxastatus = $('#txtTaxCode').val().toUpperCase();
  //  var NeftCode = $('#txtNEFT').val().toUpperCase();
    var Premises = $('#txtPremises').val().toUpperCase();
    var StateCode = $('#txtstate').val().toUpperCase();
    //var StateDescription = $('#txtstateName').val().toUpperCase();
    var Pincode = $('#txtPinCode').val().toUpperCase();
  //  var PageStatus = $('#txtNewRecord').val().toUpperCase();
   // var BranchCode = $('#txtBranchCode').val().toUpperCase();
    // var CertName = $('#txtCertName').val().toUpperCase();
    var StateDescription = $('#txtstateName').val();
    var Place = $('#txtPlace').val().toUpperCase();
    var RoadName = $('#txtRoadName').val().toUpperCase();
    var Taluk = $('#txtTaluk').val().toUpperCase();
    var District = $('#txtDistrict').val().toUpperCase();
    var phone = $('#txtphone').val().toUpperCase().toUpperCase();
   // var Contact = $('#txtContact').val().toUpperCase();
    //var PBNo = $('#txtPBNo').val().toUpperCase();
    //var BrokerGroupCode = $('#txtBrokerGroupCD').val().toUpperCase();
    //var BrokerGroupDescription = $('#txtBrokerGroupDescription').val().toUpperCase();
    //var BankBranch = $('#txtBankBranch').val().toUpperCase();
    //var BankName = $('#txtBankName').val().toUpperCase();
    //var RMCode = $('#txtRMCode').val().toUpperCase();
    //var RMName = $('#txtRMName').val().toUpperCase();
    //var PaymentType = $('#ddlPaymentType').val().toUpperCase();
    //var AccountType = $('#ddlAccountType').val().toUpperCase();
    //var AMFInd = $('#ddlAMFInd').val();
    //var ARNNo = $('#txtARNNo').val().toUpperCase();
    var CityVillage = $('#txtCityVillage').val().toUpperCase();
   // var AMFIValidUpto = $('#txtAMFIValidUpto').val().toUpperCase();
    //var ServiceTaxNo = $('#txtServiceTaxNo').val();
    //var ServiceTaxNo = "";
    //var Remarks = $('#txtRemarks').val().toUpperCase();
    //var ADOYesNo = $('#ddlADOYesNo').val();
    //var ADOCode = $('#txtAdoCode').val().toUpperCase();
    //var EmpSapCode = $('#txtEmpCode').html().toUpperCase();
    //var MobilizedBy = $('#txtEmpSapCode').val().toUpperCase();
    //var MobilizedByName = $('#txtMobilizedBy').val().toUpperCase();
    //var GSTNumber = $('#txtGSTNumber').val().toUpperCase();
    //var GSTStateCode = $('#txtGSTStateCode').val().toUpperCase();
    //var P_AGREEMENT_DATE = $('#txtAgreementDt').val().toUpperCase();
    //var Errormsg = $("#SpanError").text();

 $("#SpanError").text("");
   $("#lblmsg").hide();
    
    var BrokerMaster_Bo = {};
    BrokerMaster_Bo.BrokerCode = BrokerCode;
    BrokerMaster_Bo.BrokerName = BrokerName;
    BrokerMaster_Bo.PAN = PanNo;
    BrokerMaster_Bo.EmailID = EmailId;
    BrokerMaster_Bo.DOBIncDt = DOB;
    BrokerMaster_Bo.Mobile = MobileNo;
    BrokerMaster_Bo.AccountNo = BankAccountNo;
   
    BrokerMaster_Bo.TaxStatus = Taxastatus;
    BrokerMaster_Bo.Premises = Premises;
    //BrokerMaster_Bo.State = StateCode;
    BrokerMaster_Bo.State = StateDescription;
    BrokerMaster_Bo.PinCode = Pincode;
    
    BrokerMaster_Bo.Place = Place;
    BrokerMaster_Bo.RoadName = RoadName;
    BrokerMaster_Bo.Taluk = Taluk;
    BrokerMaster_Bo.District = District;
    BrokerMaster_Bo.Phone = phone;
    
    BrokerMaster_Bo.CityVillage = CityVillage;
    
    
   
    AjaxGetDedupeUrl(BrokerMaster_Bo)

});
function TodaysDate(date) {

    var isvalid = true;
    var Userdate = Userdateformat(date)
    var myDate = new Date(Userdate);
    //var customDate = Currentdateformat();
    //var today = new Date(customDate);
    //2019 - 01 - 12T00: 00: 00
    var today = new Date();
    var Sdd = today.getDate();
    var Smm = today.getMonth() + 1;
    var Syyyy = today.getFullYear();

    //var Udd = myDate.getDate();
    //var Umm = myDate.getMonth() + 1;
    //var Uyyyy = myDate.getFullYear();

    let dateformat = /^(0?[1-9]|[1-2][0-9]|3[01])[\/](0?[1-9]|1[0-2])[\/]\d{4}$/;
    if (date.match(dateformat)) {
        let datepart = [];
        let operator = date.split('/');
        if (operator.length > 1) {
            datepart = date.split('/');
        }
        let Udd = parseInt(datepart[0]);
        let Umm = parseInt(datepart[1]);
        let Uyyyy = parseInt(datepart[2]);

        if (Uyyyy > Syyyy) {
            isvalid = false;

        } else if (Uyyyy == Syyyy) {
            if (Umm > Smm) {
                isvalid = false;

            }
            else if (Umm == Smm) {
                if (Udd == Sdd) {
                    isvalid = false;
                }
                else if (Udd > Sdd) {
                    isvalid = false;
                }
            }
        }
    }



    return isvalid;
}
function AlphaNumeric(string) {
    //Regex for Valid Characters i.e. Alphabets and Numbers.
    var regex = /^[A-Za-z0-9-]+$/
    var isValid = regex.test(string);
    return isValid;
}
function Character(string) {
    //Regex for Valid Characters i.e. Alphabets and Numbers.
    var regex = /^[A-Za-z ]*$/;
    var isValid = regex.test(string);
    return isValid;
}

function Numeric(number) {
    var regex = /^[0-9\s]*$/;
    isValid = regex.test(number);
    return isValid;
}
function validatedate(dateString) {
    //let dateformat = /^(0?[1-9]|1[0-2])[\/](0?[1-9]|[1-2][0-9]|3[01])[\/]\d{4}$/;
    /*(0[1-9]|[12][0-9]|3[01])[/](0[1-9]|1[012])[/]\d{4}*/

    let dateformat = /^(0?[1-9]|[1-2][0-9]|3[01])[\/](0?[1-9]|1[0-2])[\/]\d{4}$/;

    // Match the date format through regular expression      
    if (dateString.match(dateformat)) {
        let operator = dateString.split('/');

        // Extract the string into month, date and year      
        let datepart = [];
        if (operator.length > 1) {
            datepart = dateString.split('/');
        }
        let day = parseInt(datepart[0]);
        let month = parseInt(datepart[1]);
        let year = parseInt(datepart[2]);

        // Create list of days of a month      
        let ListofDays = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
        if (month == 1 || month > 2) {
            if (day > ListofDays[month - 1]) {
                ///This check is for Confirming that the date is not out of its range      
                return false;
            }
        } else if (month == 2) {
            let leapYear = false;
            if ((!(year % 4) && year % 100) || !(year % 400)) {
                leapYear = true;
            }
            if ((leapYear == false) && (day >= 29)) {
                return false;
            } else
                if ((leapYear == true) && (day > 29)) {
                    $("#SpanError").text("Invalid date format!");
                    return false;
                }
        }
    } else {
        //$("#SpanError").text("Should be dd/mm/yyyy format");
        return false;
    }
    return true;
}

function SpecialCharacter(data) {
    //Regex for Valid Characters i.e. Alphabets, Numbers and Space.
    var regex = /^[A-Za-z0-9 -]+$/
    //Validate TextBox value against the Regex.
    var isValid = regex.test(data);
    if (!isValid) {
        // $("#SpanError").text("No Special characters are allowed");
    }
    return isValid;
}

function ValidateEmailId(email) {
    var regex = /^(?:\w+\.?)*\w+@(?:\w+\.)+\w+$/;
    //var regex = /^([a-zA-Z0-9_\.\-\+])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    if (!regex.test(email)) {
        return false;
    } else {
        return true;
    }
}

function ageCalculator(dateString) {
    var dob = new Date(dateString);
    //calculate month difference from current date in time  
    var month_diff = Date.now() - dob.getTime();

    //convert the calculated difference in date format  
    var age_dt = new Date(month_diff);

    //extract year from date      
    var year = age_dt.getUTCFullYear();

    //now calculate the age of the user  
    var age = Math.abs(year - 1970);

    //display the calculated age  
    return age;

}

function TDate(UserDate) {
    /*var ToDate = new Date();*/
    var customDate = Currentdateformat();
    if (new Date(UserDate).getDate() >= new Date(customDate).getDay()) {
        $("#SpanError").text("DOB should be less then today's date");
        $("#lblmsg").show();
        return false;
    }

    return true;
}

const today = new Date();

//function formatDate(date, format) {
//    const map = {
//        mm: date.getMonth() + 1,
//        dd: date.getDate(),
//        yy: date.getFullYear().toString().slice(-2),
//        yyyy: date.getFullYear()
//    }

//    return format.replace(/mm|dd|yy|yyy/gi, matched => map[matched])
//}
function Currentdateformat() {
    var today = new Date();
    var dd = today.getDate();
    var mm = today.getMonth() + 1;

    var yyyy = today.getFullYear();
    if (dd < 10) {
        dd = '0' + dd;
    }
    if (mm < 10) {
        mm = '0' + mm;
    }
    var today = mm + '/' + dd + '/' + yyyy;

    return today;
}
function CurrentDate() {
    var today = new Date();
    var dd = today.getDate();
    var mm = today.getMonth() + 1;

    var yyyy = today.getFullYear();
    if (dd < 10) {
        dd = '0' + dd;
    }
    if (mm < 10) {
        mm = '0' + mm;
    }
    var today = dd + '-' + mm + '-' + yyyy;

    return today;
}

function Userdateformat(strdate) {
    var Customedate = new Date(strdate);
    var dd = Customedate.getDate();
    var mm = Customedate.getMonth() + 1;

    var yyyy = Customedate.getFullYear();
    if (dd < 10) {
        dd = '0' + dd;
    }
    if (mm < 10) {
        mm = '0' + mm;
    }
    var today = mm + '/' + dd + '/' + yyyy;

    return today;
}

function DateNotGreaterThanTodaysDate(date) {
    var todaysdate = CurrentDate()
    var isvalid = true;
    if (date != null && todaysdate != null) {
        let datepart = [];
        let Dateoperator = date.split('-');
        if (Dateoperator.length > 1) {
            datepart = date.split('-');
        }
        let dd = parseInt(Dateoperator[2]);
        let mm = parseInt(Dateoperator[1]);
        let yyyy = parseInt(Dateoperator[0]);

        let Todatepart = [];
        let Tooperator = todaysdate.split('-');
        if (Tooperator.length > 1) {
            Todatepart = todaysdate.split('-');
        }
        let Todd = parseInt(Todatepart[0]);
        let Tomm = parseInt(Todatepart[1]);
        let Toyyyy = parseInt(Todatepart[2]);
        if (yyyy > Toyyyy) {
            isvalid = false;

        } else if (yyyy == Toyyyy) {
            if (mm > Tomm) {
                isvalid = false;

            }
            else if (mm == Tomm) {
                if (dd > Todd) {
                    isvalid = false;

                }
            }
        }
    }

    return isvalid;
}


function SaveBrokerMater(BrokerMaster) {

    ExtendedAjaxCall('/BrokerCodeRequest/Save_BrokerMaster'
        , BrokerMaster
        , 'POST'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                if (result.result.includes("SUCCES") == true) {
                    console.log(result);
                    var outputmsg = result.result;
                    $("#SpanError").text(outputmsg);
                    ClearAllField();
                    $("#txtBrokerCode").removeAttr("disabled");
                    $("#txtNewRecord").removeAttr("disabled");
                    $("#ddlBrkStatus").removeAttr("disabled");
                    $("#ModalCode").removeAttr("disabled");
                    $("#lblmsg").show();
                    $("#btnModify").attr("disabled", "disabled");
                    $("#btnDelete").attr("disabled", "disabled");
                    $("#dvbtnBrokerStatus").hide();
                    $("#txtBrokerGroupCD").removeAttr("disabled");
                    $("#ModalGroupCD").removeAttr("disabled");
                    $("#txtMSMEReg").removeAttr("disabled");
                    $("#btnSave").attr("disabled", "disabled");

                    //$("#btnAdd").removeAttr("disabled");
                }
                else {
                    console.log(result);
                    var outputmsg = result.result;
                    $("#SpanError").text(outputmsg);
                    $("#lblmsg").show();
                }
                //if (outputmsg == "SUCCESS") {
                //    $("#SpanError").text("Broker Code (" + outputmsg + " ) Created Successfully");
                //    ClearField();
                //    document.getElementById("ModalCode").disabled = false;
                //}
                //else {
                //    $("#SpanError").text(outputmsg);
                //}

            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);
}

function UpdateBrokerMater(BrokerMaster) {
    //var objdata = JSON.stringify(BrokerMaster);
    //console.log(objdata);

    ExtendedAjaxCall('/BrokerMaster/Save_BrokerMaster'
        , BrokerMaster
        , 'POST'
        , function (result) {
            debugger;
            if (result != null && typeof (result) != 'undefined') {
                if (result.result.includes("SUCCES") == true) {
                    console.log(result);
                    var outputmsg = result.result;
                    $("#SpanError").text(outputmsg);
                    ClearAllField();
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
                else {
                    console.log(result);
                    var outputmsg = result.result;
                    $("#SpanError").text(outputmsg);
                    $("#lblmsg").show();
                }
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);
}

function AjaxGetDedupeUrl(BrokerMaster_Bo) {

    ExtendedAjaxCall('/BrokerMaster/Save_VerifyAnddedupeResult' ,
        BrokerMaster_Bo,
        'POST',
        function (result) {
            console.log(result.result)
            if (result.status == "1") {
                console.log(result.result)
               
                if (result != "NO DATA FOUND" || result != "null" || result != "") {
                    window.open(result.result);
                    
                }
            }

            /*$('#preloader').hide();*/
        }, null, null, null, true);
};

function ClearAllField() {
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

    $('#ddlSelectedId').val("-1");
    $('#txtIdProofNo').val("");
    $('#ddlSelectedAddId').val("-1");
    $('#txtAddProofNo').val("");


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
    $('#Inputfile').val('');
    $('#txtAdharno').val('');
    $('#ddlMSME').val('-1');
    $('#txtMSMEReg').val('');
    //$('#txtNewRecord').val("NEW RECORD");
    //$('#ddlBrkStatus').val("A");
    //$('#txtBrokerCode').val("");
    //$('#txtTaxStatus').val("");
    //$('#txtTaxCode').val("");
    //$('#txtBranchCode').val("");
    //$('#txtBrokerName').val("");
    //$('#txtCertName').val("");
    //$('#txtPremises').val("");
    //$('#txtPlace').val("");
    //$('#txtRoadName').val("");
    //$('#txtTaluk').val("");
    //$('#txtDistrict').val("");
    //$('#txtstate').val("");
    //$('#txtstateName').val("");
    //$('#txtPinCode').val("");
    //$('#txtphone').val("");
    //$('#txtPan').val("");
    //$('#txtContact').val("");
    //$('#txtMobile').val("");
    //$('#txtBranch').val("");
    //$('#txtPBNo').val("");
    //$('#txtTaxStatus').val("");
    //$('#txtBrokerGroupCD').val("");
    //$('#txtBrokerGroupDescription').val("");
    //$('#txtNEFT').val("");
    //$('#txtBankBranch').val("");
    //$('#txtBankMICR').val("");
    //$('#txtBankName').val("");
    //$('#txtAccountNo').val("");
    //$('#ddlAccountType').val(-1);
    //$('#txtEmialId').val("");
    //$('#txtDOBInc').val("");
    //$('#txtRMCode').val("");
    //$('#txtRMName').val("");
    //$('#txtEmialId').val("");
    //$('#ddlPaymentType').val(-1);
    //$('#ddlAMFInd').val("N");
    //$('#txtARNNo').val("");
    //$('#txtCityVillage').val("");
    //$('#txtAMFIValidUpto').val("");
    ////$('#txtServiceTaxNo').val("");
    ///* $('#txtValidUpto').val("");*/
    ///* $('#txtTaxNo').val("");*/
    //$('#txtRemarks').val("");
    //$('#ddlADOYesNo').val(-1);
    //$('#txtEmpSapCode').val("");
    //$('#txtMobilizedBy').val("");
    //$('#txtGSTNumber').val("");
    //$('#txtGSTStateCode').val("");
    //$('#txtCreatedBy').val("");
    //$('#txtCreatedOn').val("");
    //$('#txtModifiedBy').val("");
    //$('#txtModifiedOn').val("");
}
$(document).ready(function () {

    $('.RemoveSpace').keypress(function (e) {
        var v1 = $(this).val();
        $(this).val(v1.trim());
        $(this).val().replace(/\s\s+/g, ' ').trim();
    });
    $('.RemoveAllSpace').keypress(function (e) {
        var v1 = $(this).val();
        $(this).val(v1.trim());
        $(this).val().replace(/\s+/g, '').trim();
    });


    //var BrokerMaster_Bo = {};
    //BrokerMaster_Bo.BrokerCode = '123';
    //SaveBrokerMater(BrokerMaster_Bo);



});

$('#txtBrokerCode').on('blur', function (e) {
    debugger;
    var Name = $('#txtBrokerCode').val();
    if (Name.trim() == "") {
        $("#SpanError").text("Broker Code can not be blank");
        $("#txtBrokerCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
});

$('#txtBrokerName').on('blur', function (e) {
    debugger;
    var Name = $('#txtBrokerName').val();
    if (Name.trim() == "") {
        $("#SpanError").text("Name is empty !");
        $("#txtBrokerName").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
});

$('#txtTaxCode').on('blur', function (e) {
    debugger;
    var taxCode = $('#txtTaxCode').val();
    if (taxCode.trim() == "") {
        $("#SpanError").text("Tax code is empty !");
        $("#txtTaxCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
});

$('#txtBranchCode').on('blur', function (e) {
    debugger;
    var Branch = $('#txtBranchCode').val();
    if (Branch.trim() == "") {
        $("#SpanError").text("Branch is empty !");
        $("#txtBranchCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
});
$('#txtPan').on('blur', function (e) {
    debugger;
    var PanNo = $('#txtPan').val();
    var ItaxStatus = $('#txtTaxCode').val();
    if (PanNo.trim() == "") {
        $("#SpanError").text("PAN Number Cannot be Blank");
        $("#txtPan").focus();
        $("#lblmsg").show();
        return false;
    }
    else {

        ValidatePan(PanNo, ItaxStatus);
        //$("#SpanError").text("");
        //$("#lblmsg").hide();
    }
});
$('#txtPinCode').on('blur', function (e) {
    debugger;
    var PinCode = $('#txtPinCode').val();
    if (PinCode.trim() == "") {
        $("#SpanError").text("Pincode is empty !");
        $("#txtPinCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
});

$('#ddlPaymentType').on('blur', function (e) {
    debugger;
    var Paytype = $('#ddlPaymentType').val();
    if (Paytype.trim() == "-1") {
        $("#SpanError").text("Payment Type Cannot Be Blank !");
        $("#ddlPaymentType").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
});
$('#txtAccountNo').on('blur', function (e) {
    debugger;
    var AccNo = $('#txtAccountNo').val();
    if (AccNo.trim() == "") {
        $("#SpanError").text("Account No Cannot Be Blank !");
        $("#txtAccountNo").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
});
$('#txtBankMICR').on('blur', function (e) {
    debugger;
    var MICR = $('#txtBankMICR').val();
    if (MICR.trim().length < "9") {
        $("#SpanError").text("MICR Code Should be 9 digits only !");
        $("#txtBankMICR").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
});
$('#txtBankMICR').on('blur', function (e) {
    debugger;
    var MICR = $('#txtBankMICR').val();
    if (Numeric(MICR.trim()) != true) {
        $("#SpanError").text("MICR Code Should be 9 digits only !");
        $("#txtBankMICR").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
});
$('#txtRMCode').on('blur', function (e) {
    debugger;
    var RMCode = $('#txtRMCode').val();
    if (RMCode.trim() == "") {
        $("#SpanError").text("Please enter RM code  !");
        $("#txtRMCode").focus();
        $("#lblmsg").show();
        return false;
    }
    else {
        $("#SpanError").text("");
        $("#lblmsg").hide();
    }
});

function ValidatePan(PanNo,ItaxStatus) {
    var BrokerCode = $('#txtBrokerCode').val();
    var Status = $('#txtNewRecord').val();
    ExtendedAjaxCall('/BrokerMaster/ValidatePan?PanNo='+ PanNo + '&ItaxStatus='+ ItaxStatus
        , null
        , 'POST'
        , function (result) {
            if (result != null && typeof (result) != 'undefined') {
                if (result.data !== "TRUE") {
                    console.log(result);
                    if (Status.toUpperCase() == "EXISTING") {
                        if (!result.data.includes(BrokerCode)) {
                            var outputmsg = result.data;
                            $("#SpanError").text(outputmsg);
                            $("#lblmsg").show();
                        }
                    } else {
                        var outputmsg = result.data;
                         $('#txtPan').focus();
                         $("#SpanError").text(outputmsg);
                         $("#lblmsg").show();
                       
                        

                    }
                    
                }
                else {
                    console.log(result);
                    var outputmsg = "";
                    $("#SpanError").text(outputmsg);
                    $("#lblmsg").hide();
                }
            }
            $('#preloader').hide();
        }, null, function () {
            $('#preloader').show();
        }, null, true);
}

$('#ddlSelectedId').change(function () {
    const selected = $(this).val();

    if (selected === 'AAD' || selected === 'AC') {
        $('#txtIdProofNo').on('input', function () {
            this.value = this.value.replace(/\D/g, '');
            if (this.value.length > 4) {
                this.value = this.value.slice(0, 4);
            }
        });
    } else {
        // Remove the restriction if not Aadhar
        $('#txtIdProofNo').off('input');
    }
});

$('#ddlSelectedAddId').change(function () {
    const selected = $(this).val();

    if (selected === 'AC' || selected === 'AAD') {
        $('#txtAddProofNo').on('input', function () {
            this.value = this.value.replace(/\D/g, '');
            if (this.value.length > 4) {
                this.value = this.value.slice(0, 4);
            }
        });
    } else {
        // Remove the restriction if not Aadhar
        $('#txtAddProofNo').off('input');
    }
});