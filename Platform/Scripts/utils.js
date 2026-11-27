$(document).ready(function () {
    $('.summernote').summernote();
    
    
    var params = new URLSearchParams(window.location.search);
    var tab = params.get("tab");
    if (tab != null) {
        document.getElementById(tab).click();
    }



    $(".number-input").on("change", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d]/g, ''));
    });
    $(".number-input").on("keyup", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d]/g, ''));
    });
    $(".number-input").on("keydown", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d]/g, ''));
    });


    $(".number-input-point").on("change", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d.]/g, ''));
    });
    $(".number-input-point").on("keyup", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d.]/g, ''));
    });
    $(".number-input-point").on("keydown", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d.]/g, ''));
    });


    $(".number-input-comma").on("change", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d,]/g, ''));
    });
    $(".number-input-comma").on("keyup", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d,]/g, ''));
    });
    $(".number-input-comma").on("keydown", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d,]/g, ''));
    });




    $(".character-input").on("change", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^[a-zA-Z]*$/, ''));
    });
    $(".character-input").on("keyup", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^[a-zA-Z]*$/, ''));
    });
    $(".character-input").on("keydown", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^[a-zA-Z]*$/, ''));
    });

    $(".alphanumeric-input").on("change", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^([a-zA-Z0-9 _-]+)$/, ''));
    });
    $(".alphanumeric-input").on("keyup", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^([a-zA-Z0-9 _-]+)$/, ''));
    });
    $(".alphanumeric-input").on("keydown", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^([a-zA-Z0-9 _-]+)$/, ''));
    });


    

});
function PrintRecord(elem, height, width) {
    var mywindow = window.open('', 'PRINT', 'height=' + height, 'width=' + width);

    mywindow.document.write('<html><head><title>' + document.title + '</title>');
    mywindow.document.write('</head><body >');
    mywindow.document.write(document.getElementById(elem).innerHTML);
    mywindow.document.write('</body></html>');

    mywindow.document.close(); // necessary for IE >= 10
    mywindow.focus(); // necessary for IE >= 10*/

    mywindow.print();
    mywindow.close();

    return true;
}
function copyToClipboard(event) {
    /* Get the text field */
    var copyText = event.currentTarget.firstElementChild.nextElementSibling.value

    /* Copy the text inside the text field */
    navigator.clipboard.writeText(copyText);

    /* Alert the copied text */
    alert("Copied: " + copyText);
}
function loadDropdownList(container, url, table, fieldValue, fieldDisplay, parameters, selected) {
    var urlFinal = "";

    if (parameters == null) {
        urlFinal = url + "/?table=" + table + "&fieldValue=" + fieldValue + "&fieldDisplay=" + fieldDisplay 
    } else {
        urlFinal = url + "/?table=" + table + "&fieldValue=" + fieldValue + "&fieldDisplay=" + fieldDisplay + "&parameters=" + JSON.stringify(parameters)
    }
    $.get(urlFinal, function (data, status) {

        var list = JSON.parse(data);
        for (let i = 0; i < list.length; i++) {
            let obj = list[i];

            console.log(obj.name);
            console.log(obj.value);

            var option = document.createElement("option");
            option.value = obj.value;
            option.text = obj.name;
            if (obj.value == selected) {
                option.selected = true;
            }
            container.add(option);
        }


    });
}

function saveTableValue(url, table, fieldColumn, idColumn, fieldValue, idValue) {
    var urlFinal = "";

    urlFinal = url + "/?table=" + table + "&fieldColumn=" + fieldColumn + "&idColumn=" + idColumn + "&fieldValue=" + fieldValue + "&idValue=" + idValue
    $.get(urlFinal, function (data, status) {
    });
}

function validationEndDateMustNotBeSmallThanStartDate(startDate, endDate, qty, total) {
    var mStart = moment(startDate.value);
    var mEnd = moment(endDate.value);
    if (mEnd.isBefore(mStart)) {
        endDate.value = "";
        qty.value = "";
        total.value = "";
        alert("End Date can not be smaller than Start Date");
    }
}

function selectItemByValue(elmnt, value) {

    for (var i = 0; i < elmnt.options.length; i++) {
        if (elmnt.options[i].value === value) {
            elmnt.selectedIndex = i;
            break;
        }
    }
}
function selectItemByName(elmnt, value) {
    
    for (var i = 0; i < elmnt.options.length; i++) {        
        if (elmnt.options[i].text === value) {
            elmnt.selectedIndex = i;
            break;
        }
    }
}

function confirmationAlertLink(stitle, sconfirmButtonText, sdenyButtonText, url ){
	Swal.fire({
	  title: stitle,
	  showDenyButton: true,
	  showCancelButton: true,
	  confirmButtonText: sconfirmButtonText,
	  denyButtonText: sdenyButtonText,
	}).then((result) => {
	  if (result.isConfirmed) {
		location.href = url;
	  } else if (result.isDenied) {
		Swal.fire('Operation Cancelled!', '', 'info')
	  }
	})
}

function loadReportAjax(url, container, return_url) {

    


    $.ajax({
        url: '/Reporting/View?name=' + url + '&ajax=yes&return_url=' + btoa(return_url),
        type: "GET",
        success: function (response) {
            document.getElementById(container).innerHTML = response;
            $(".select2").select2();
            $(".table").DataTable();
            $('.autoComplete').autoComplete({ minLength: 3 });

            var params = new URLSearchParams(window.location.search);
            var tab = params.get("tab");
            if (tab != null) {
                document.getElementById(tab).click();
            }
        }
    });
}
function loadReportTableAjax(url, container) {
    $.ajax({
        url: "/Reporting/View?name=" + url + "&ajax=yes&table=yes",
        type: "GET",
        success: function (response) {
            $("#"+container).empty().append(response);
            $(".select2").select2();
            $(".table").DataTable();
            $('.autoComplete').autoComplete({ minLength: 3 });

            var params = new URLSearchParams(window.location.search);
            var tab = params.get("tab");
            if (tab != null) {
                document.getElementById(tab).click();
            }
        }


    });
}

function loadAjax(url, container) {
    $.ajax({
        url: url,
        type: "GET",
        success: function (response) {
            $("#" + container).empty().append(response);
            $(".select2").select2();
            $(".table").DataTable();
            $('.autoComplete').autoComplete({ minLength: 3 });
        }
    });
}