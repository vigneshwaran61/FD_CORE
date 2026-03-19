$(document).ready(function () {
    CurrentDate();
     $("#btn_Excel").prop("disabled", true);
//================BUTTON CLICK EVENT START==================================================================
    $('#btn_Process').on('click', function (e) {
        if ($("#txt_ProcessDate").val() == "") {
            $("#MyValidationModal").show();
            $('#lbl_ModalMsg').text("Processing  Date should not be blank!");

        }
        else {
            var P_END_ENTRY_DT = $("#txt_ProcessDate").val();
            PROCESS_CNT(P_END_ENTRY_DT)
        }

    });

    $('#btn_Excel').on('click', function (e) {
        ExcelDownload()

    });



    $('#btnCancel').on('click', function () {
        $("#myClearModal").show();
        $('#lbl_CancelModalMsg').text("DO YOU WANT TO CLEAR THE RECORD?");
    });


    $('#btn_Excel').on('click', function (e) {
        ExcelDownload()

    });
   
    $('#btn_Quit').on('click', function (e) {
        ExtendedAjaxCall('/FD_CORE_AUTO_RENEWAL_PROCESS/QuitClick', null, 'GET', function (result) {
            if (result !== undefined && result !== null) {
                if (result.validRespose) {
                    location = result.msg;

                } else {

                }
            }
        }, null, null, null, false);
    });
 //=================BUTTON CLICK EVENT END========================================================================



 //=======================================MODAL OK CANCEL BUTTON CLICK EVENT START=======================================
    $('#btn_Validationok').on('click', function (e) {
        $("#MyValidationModal").hide();

    });

    $('#btn_ProcessValidationYes').on('click', function (e) {
        $("#MyProcessModal").hide();
        $("#mySaveConfirmationModal").show();
        $('#lbl_SaveConfirmationModalMsg').text("Do You Want Save The Auto Renewal Process ");

    });

    $('#btn_SaveConfirmationYes').on('click', function (e) {
        $("#mySaveConfirmationModal").hide();
        var P_END_ENTRY_DT = $("#txt_ProcessDate").val();
        ProcessData(P_END_ENTRY_DT)
        //$("#btn_Excel").prop("disabled", false);
    });

    $('#btn_SaveConfirmationNo').on('click', function (e) {
        $("#mySaveConfirmationModal").hide();
        $("#btn_Excel").prop("disabled", true);

    });

    $('#btn_ProcessValidationNo').on('click', function (e) {
        $("#MyProcessModal").hide();
        $("#ProcessNoModal").show();
        $('#lbl_ProcessNoMsg').text("Auto Renewal Process Cancelled!");
    });

    $('#btn_ProcessNo').on('click', function (e) {
        $("#ProcessNoModal").hide();


    });
    
    $('#btn_ProcessNo').on('click', function (e) {
        $("#ProcessNoModal").hide();


    });
    $('#btn_clearok').on('click', function (e) {
        $("#myClearModal").hide();
        $('#txt_ProcessDate').datetextentry('set_date', '2012-12-31');
        $('#txt_textarea').val("");
    });

    $('#btn_clearNo').on('click', function (e) {
        $("#myClearModal").hide();
       
    });
    $('#btn_ProcessCNTOK').on('click', function (e) {
        $("#ProcessCNTModal").hide();
       
    });
    $('#btn_SaveYes').on('click', function (e) {
        $("#MySaveModal").hide();
       
    });

 //=================================== MODAL OK CANCEL BUTTON CLICK EVENT END=========================================




//================================DATEPICKER START ==================================================================

    //datepicker
    $('#txt_ProcessDate').datetextentry({
        on_blur: function () {
            let StartREPDate = $('#txt_ProcessDate').val();
            if (StartREPDate == '') {

                $("#lblmsg").css('display', 'block');
                $("#preloader").hide();
                return false;
            }
        }
    });

   

 //===================================DATEPICKER END================================================================

});

// CURRENT DATE FUNCTION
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
    var today = yyyy + '-' + mm + '-' + dd;
    
    $('#txt_ProcessDate').datetextentry('set_date', today);
    
};



//PROCESS CNT FUNCTION
function PROCESS_CNT(P_END_ENTRY_DT) {
    ExtendedAjaxCall('/FD_CORE_AUTO_RENEWAL_PROCESS/Process_CNT_Data',
        P_END_ENTRY_DT,
        'POST',
        function (result) {
            if (result.Status == "1") {
                
                $("#MyProcessModal").show();
                $('#lbl_ProcessModalMsg').text(result.Data);
            }
           
            else 
            {
                $("#ProcessCNTModal").show();
                $('#lbl_ProcessCNTMsg').text(result.OutputData);
            }
            $('#preloader').hide();
           //(result.OutputData != 'null')
        }, null, function () {
            $('#preloader').show();
        }, null, true);
        //null, null, null, true);
};

//PROCESS FUNCTION
function ProcessData(P_END_ENTRY_DT) {
    ExtendedAjaxCall('/FD_CORE_AUTO_RENEWAL_PROCESS/ProcessData',
        P_END_ENTRY_DT,
        'POST',
        function (result) {
            console.log(result);
            if (result.Status == "1") {
                $("#MySaveModal").show();
                $('#lbl_SaveModalMsg').text(result.Data);
                $("#btn_Excel").prop("disabled", true);
            }
            else {

                $("#btn_Excel").prop("disabled", false);
            }


        }, null, null, null, true);
};

//EXCEL DOWNLOAD
function ExcelDownload() {
    $("#SpanError").text("");
    $("#tagscloud #FilePath").text("");
    $('#preloader').show();
    ExtendedAjaxCall('/FD_CORE_AUTO_RENEWAL_PROCESS/ExportExcel',
        null,
        'POST',

        function (data) {

            if (data !== null && typeof (data) !== 'undefined') {

                if (data.Status == 1) {

                    window.location = location.href.replace(location.pathname, '').replace(location.search, '') + '/' + location.pathname.toString().split('/')[1] + "/FD_CORE_AUTO_RENEWAL_PROCESS/Download";

                    // location = "/FD_CORE_AUTO_RENEWAL_PROCESS/Download";

                }
                else {
                    $("#SpanError").text(data.data);
                    $('#lblmsg').show();
                }

            } else {

                $("#SpanError").text("Something went wrong");
            }
            $('#preloader').hide();
        }, null, null, null, false);
}


