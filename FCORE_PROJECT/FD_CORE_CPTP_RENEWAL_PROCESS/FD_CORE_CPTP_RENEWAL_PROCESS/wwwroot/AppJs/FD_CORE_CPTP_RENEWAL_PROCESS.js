$(document).ready(function () {
   

//==================TAB EVENT START================================================================
    

//=====================TAB EVENT END===================================================================


 //================BUTTON CLICK EVENT START==================================================================
    $('#btn_Process').on('click', function (e) {
        if ($("#txt_ProcessDate").val() == "") {
            $("#MyValidationModal").show();
            $('#lbl_ModalMsg').text("Processing  Date should not be blank!");

        }
        else
        {
            var P_END_ENTRY_DT = $("#txt_ProcessDate").val();
            ValidateProcess(P_END_ENTRY_DT)
        }

    });

    $('#btn_Excel').on('click', function (e) {
        ExcelDownload()
       
    });

   

    $('#btnCancel').on('click', function () {
        $("#myClearModal").show();
        $('#lbl_CancelModalMsg').text("DO YOU WANT TO CLEAR THE RECORD?");
    });

    $('#btn_Quit').on('click', function (e) {
        ExtendedAjaxCall('/FD_CORE_CPTP_RENEWAL_PROCESS/QuitClick', null, 'GET', function (result) {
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
    $('#btn_ProcessValidationok').on('click', function (e) {
        $("#MyProcessValidationModal").hide();
        var P_END_ENTRY_DT = $("#txt_ProcessDate").val();
        PROCESS(P_END_ENTRY_DT)
    });

    $('#btn_Validationok').on('click', function (e) {
        $("#MyValidationModal").hide();

    });

    $('#btn_Processok').on('click', function (e) {
        $("#MyProcessModal").hide();

    });

    $('#btn_clearok').on('click', function (e) {
        $("#myClearModal").hide();
        $('#txt_ProcessDate').datetextentry("set_date", "");//datetextentry('set_date', '2012-12-31');
        $('#txt_textarea').val("");
    });

    $('#btn_clearNo').on('click', function (e) {
        $("#myClearModal").hide();
       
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




//DATE VALIDATION FUNCTION
function FunctionValidateDate(P_END_ENTRY_DATE) {
    ExtendedAjaxCall('/FD_CORE_CPTP_RENEWAL_PROCESS/FunctionValidate',
        P_END_ENTRY_DATE,
        'POST',
        function (result) {
            console.log(result);
            if (result.Status == "1") {
                $("#MyProcessModal").show();
                $('#lbl_ProcessModalMsg').text(result.Data);
            }
            else {
               
           }

            
        }, null, null, null, true);
};

//PROCESS BUTTON VALIDATION FUNCTION
function ValidateProcess(P_END_ENTRY_DT) {
    ExtendedAjaxCall('/FD_CORE_CPTP_RENEWAL_PROCESS/ValidateProcess',
        P_END_ENTRY_DT,
        'POST',
        function (result) {
            console.log(result);
            if ((result.Status == "1") && (result.Data != "") && (result.Data != "null")) {
                $("#MyProcessValidationModal").show();
                $('#lbl_ProcessValidationModalMsg').text(result.Data);
            }
            //else {

            //  $('#divmsg').html(result.OutputData);
            // }


        }, null, null, null, true);
};


//PROCESS FUNCTION
function PROCESS(P_END_ENTRY_DT) {
    ExtendedAjaxCall('/FD_CORE_CPTP_RENEWAL_PROCESS/CptpReversalProcessData',
        P_END_ENTRY_DT,
        'POST',
        function (result) {
            if (result.Status == "1") {
                console.log(result);
                $("#MyProcessModal").show();
                $('#lbl_ProcessModalMsg').text(result.Data);
            }
            else if (result.OutputData !='null')
            {
                $('#txt_textarea').text(result.OutputData);
            }
            //else
            //{

            //}
            $('#preloader').hide();
           
        }, null, function () {
            $('#preloader').show();
        }, null, true);
        //null, null, null, true);
};

//EXCEL DOWNLOAD
function ExcelDownload() {
    $("#SpanError").text("");
    $("#tagscloud #FilePath").text("");
    $('#preloader').show();
    ExtendedAjaxCall('/FD_CORE_CPTP_RENEWAL_PROCESS/ExportExcel',
         null,
         'POST',

         function (data) {

            if (data !== null && typeof (data) !== 'undefined') {

                if (data.Status == 1) {

                    window.location = location.href.replace(location.pathname, '').replace(location.search, '') + '/' + location.pathname.toString().split('/')[1] + "/FD_CORE_CPTP_RENEWAL_PROCESS/Download";

                   // location = "/FD_CORE_CPTP_RENEWAL_PROCESS/Download";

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