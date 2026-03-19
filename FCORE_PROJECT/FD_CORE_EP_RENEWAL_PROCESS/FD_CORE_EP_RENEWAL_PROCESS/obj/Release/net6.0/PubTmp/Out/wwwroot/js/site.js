$(document).ready(function () {
    //ExtendedAjaxCall('/Home/GetMenuDetails'
    //    , null
    //    , 'GET'
    //    , function (result) {
    //        if (result != null && typeof (result) != 'undefined') {
    //            var mainmenu = result["mainMenu"]
    //            var submenu = result["subMenu"]
    //            var htmlstr = '';
    //            buildMenu(htmlstr, mainmenu, submenu);
    //        }

    //    }, null, null, null, true);

    function buildMenu(htmlstr, mainmenu, submenu) {
        htmlstr = '';
        $.each(mainmenu, function (i, Headerrow) {
            var htmlstr1 = '';
            var htmlstr2 = ''
            htmlstr1 += '<li class="nav-item dropdown">';
            htmlstr1 += '<a class="nav-link dropdown-toggle menu_1" data-bs-toggle="dropdown" href="#" id="SubMenu0' + i + '">';
            htmlstr1 += ' <span class="lft_menu_txt">' + Headerrow["MenuName"] + '</span>';
            htmlstr1 += '</a>';
            htmlstr2 = ''
            htmlstr2 += '<div class="dropdown-menu MenuLevl2" id="FrontDeskMenu' + i + '">';
            $.each(submenu, function (i, Bodyrow) {
                if (Headerrow["MenuId"] == Bodyrow["MenuId"]) {
                    //htmlstr2 += '<a class="dropdown-item" href=' + Bodyrow["SubMenuName"].replace(" ", "") + '>';
                    // htmlstr2 += '<a class="dropdown-item" href="/Default/SubMenuClick?ProgramId='+Bodyrow["ProgramId"]+'&MenuId='+Bodyrow["MenuId"]+'">';
                    htmlstr2 += '<div onclick="Click(this);" code="' + Bodyrow["ProgramId"] + ';' + Bodyrow["MenuId"] + '"><a class="dropdown-item">';
                    htmlstr2 += '<span class="">' + Bodyrow["SubMenuName"] + '</span>';
                    htmlstr2 += '</a></div>';
                }
            });
            htmlstr2 += '</div>';
            htmlstr1 += htmlstr2
            htmlstr1 += '</li>';
            $('#Menu').append(htmlstr1);
        });
    }

    setTimeout(function () {

        $("#search").keyup(function () {
            var Strsearch = $(this).val();

            if (Strsearch != "" && Strsearch.length >= 3) {
                $("#Menu").hide();

                ExtendedAjaxCall('/Home/GetSearchmenu?Search=' + Strsearch
                    , null
                    , 'GET'
                    , function (result) {
                        if (result != null && typeof (result) != 'undefined') {

                            $("#searchResult").empty();

                            $.each(result, function (i, Bodyrow) {
                                var name = Bodyrow['SubMenuName'];
                                var urlhtml = ''
                                urlhtml += '<li>';
                                urlhtml += '<a href=' + Bodyrow['SubMenuName'].replace(" ", "") + '>';
                                urlhtml += '<span value=' + Bodyrow["MenuId"] + '>' + name + '</span></a>';
                                urlhtml += '</li></a>';
                                $("#searchResult").append(urlhtml);
                            });
                            $("#searchResult").show();
                        }

                    }, null, null, null, true);
            }
            else {
                //$("#searchResult").empty();
                $("#searchResult").hide();
                $("#Menu").show();
            }
        });

    }, 1000);

    $('#preloader').hide();

});

function Click(code) {
    var rowid = $(code).attr('code');
    var data = { code: rowid }
    ExtendedAjaxCall('/Default/SubMenuClick/' + data.code, null, 'GET', function (result) {
        if (result !== undefined && result !== null) {
            if (result.validRespose) {
                location = result.msg;

            } else {

            }
        }
    }, null, null, null, false);
}