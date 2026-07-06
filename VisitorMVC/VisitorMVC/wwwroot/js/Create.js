function authHeader() {

    return {

        "Authorization":
            "Bearer " +
            sessionStorage.getItem("token")
    };
}

const API_BASE =
    "https://localhost:7085/api/Visitor";

$(document).ready(function () {

    const params =
        new URLSearchParams(
            window.location.search
        );

    const id =
        parseInt(
            params.get('id') || '0'
        );

    if (id > 0) {

        $('#requestId').val(id);

        loadRequest(id);
    }
});

function loadRequest(id) {

    $.ajax({

        url:
            API_BASE +
            "/GetRequestById/" +
            id,

        type: "GET",

        headers: authHeader(),

        success: function (response) {

            $('#visitorName')
                .val(response.visitorName);

            $('#mobileNumber')
                .val(response.mobileNumber);

            $('#companyName')
                .val(response.companyName);

            $('#personToMeet')
                .val(response.personToMeet);

            $('#purpose')
                .val(response.purpose);

            if (response.visitDate) {

                $('#visitDate').val(

                    response.visitDate
                        .substring(0, 10)
                );
            }
        },

        error: function () {

            alert(
                "Failed to load request."
            );
        }
    });
}

function validate() {

    let isValid = true;

    const mobileRegex =
        /^[6-9]\d{9}$/;

    $('#errName').text('');

    $('#errMobile').text('');

    $('#errCompany').text('');

    $('#errPerson').text('');

    $('#errPurpose').text('');

    $('#errDate').text('');

    if (
        !$('#visitorName')
            .val()
            .trim()
    ) {

        $('#errName').text(
            'Visitor Name is required.'
        );

        isValid = false;
    }

    if (
        !mobileRegex.test(

            $('#mobileNumber')
                .val()
                .trim()
        )
    ) {

        $('#errMobile').text(

            'Enter valid 10 digit mobile number.'
        );

        isValid = false;
    }

    if (
        !$('#companyName')
            .val()
            .trim()
    ) {

        $('#errCompany').text(

            'Company Name is required.'
        );

        isValid = false;
    }

    if (
        !$('#personToMeet')
            .val()
            .trim()
    ) {

        $('#errPerson').text(

            'Person To Meet is required.'
        );

        isValid = false;
    }

    if (
        !$('#purpose')
            .val()
            .trim()
    ) {

        $('#errPurpose').text(
            'Purpose is required.'
        );

        isValid = false;
    }

    if (!$('#visitDate').val()) {

        $('#errDate').text(
            'Visit Date is required.'
        );

        isValid = false;
    }

    return isValid;
}

function saveRequest() {

    if (!validate()) {

        return;
    }

    const id =

        parseInt(
            $('#requestId').val()
        ) || 0;

    const payload = {

        requestId: id,

        visitorName:

            $('#visitorName')
                .val()
                .trim(),

        mobileNumber:

            $('#mobileNumber')
                .val()
                .trim(),

        companyName:

            $('#companyName')
                .val()
                .trim(),

        personToMeet:

            $('#personToMeet')
                .val()
                .trim(),

        purpose:

            $('#purpose')
                .val()
                .trim(),

        visitDate:
            $('#visitDate').val(),

        remarks: "New Request",

        status: "Pending"
    };

    const isEdit = id > 0;

    $.ajax({

        url:

            isEdit

                ? API_BASE +
                "/UpdateRequest"

                : API_BASE +
                "/AddRequest",

        type:

            isEdit
                ? "PUT"
                : "POST",

        headers: authHeader(),

        contentType:
            "application/json",

        data:
            JSON.stringify(payload),

        success: function () {

            alert(

                isEdit

                    ? "Request Updated Successfully"

                    : "Request Added Successfully"
            );

            window.location.href =
                "/Visitor/MyRequests";
        },

        error: function (xhr) {

            alert(

                "Error: " +

                (
                    xhr.responseText ||

                    "Something went wrong"
                )
            );
        }
    });
}