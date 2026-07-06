function authHeader() {

    return {

        "Authorization":
            "Bearer " +
            sessionStorage.getItem("token")
    };
}

const API =
    "https://localhost:7085/api/Visitor";

function employeeActionFormatter(
    cellvalue,
    options,
    row
) {

    if (row.status !== 'Pending') {

        return '';
    }

    return '<div style="display:flex;gap:10px;justify-content:center;">'

        + '<i class="fa-solid fa-pen-to-square"'

        + ' title="Edit"'

        + ' style="color:#0d6efd;cursor:pointer;font-size:15px;"'

        + ' onclick="editRow('

        + row.requestId +

        ')"></i>'

        + '<i class="fa-solid fa-trash"'

        + ' title="Delete"'

        + ' style="color:#dc3545;cursor:pointer;font-size:15px;"'

        + ' onclick="deleteRow('

        + row.requestId +

        ')"></i>'

        + '</div>';
}

function editRow(id) {

    window.location.href =
        '/Visitor/Create?id=' + id;
}

function loadGridData() {

    $.ajax({

        url:
            API + '/GetAllRequests',

        type: 'GET',

        headers: authHeader(),

        success: function (response) {

            console.log(response);
        },

        error: function (xhr) {

            console.log(xhr);
        }
    });
}

function deleteRow(id) {

    if (
        !confirm(
            'Are you sure you want to delete request #'
            + id +
            '?'
        )
    ) {

        return;
    }

    $.ajax({

        url:
            API + '/DeleteRequest/' + id,

        type: 'DELETE',

        headers: authHeader(),

        success: function () {

            alert(
                'Request deleted successfully.'
            );

            $("#grid")
                .jqGrid(
                    'setGridParam',
                    {
                        datatype: 'json'
                    }
                )
                .trigger('reloadGrid');
        },

        error: function (xhr) {

            alert(

                xhr.responseText ||

                'Delete failed.'
            );
        }
    });
}

$(document).ready(function () {

    loadGridData();

    $('#grid').jqGrid({

        url:
            API + '/GetAllRequests',

        datatype: 'json',

        mtype: 'GET',

        ajaxGridOptions: {

            headers: authHeader()
        },

        jsonReader: {

            root: function (obj) {

                return obj;
            },

            total: function (obj) {

                return 1;
            },

            records: function (obj) {

                return obj.length;
            }
        },

        colModel: [

            {
                label: 'ID',

                name: 'requestId',

                key: true,

                width: 50,

                sorttype: 'int'
            },

            {
                label: 'Visitor',

                name: 'visitorName',

                width: 130
            },

            {
                label: 'Mobile',

                name: 'mobileNumber',

                width: 105
            },

            {
                label: 'Company',

                name: 'companyName',

                width: 115
            },

            {
                label: 'Person To Meet',

                name: 'personToMeet',

                width: 120
            },

            {
                label: 'Purpose',

                name: 'purpose',

                width: 120
            },

            {
                label: 'Visit Date',

                name: 'visitDate',

                width: 95,

                formatter: function (v) {

                    return v
                        ? v.substring(0, 10)
                        : '';
                }
            },

            {
                label: 'Status',

                name: 'status',

                width: 95
            },

            {
                label: 'Remarks',

                name: 'remarks',

                width: 140
            },

            {
                label: 'Actions',

                name: 'actions',

                width: 90,

                align: 'center',

                formatter:
                    employeeActionFormatter,

                sortable: false,

                search: false
            }
        ],

        viewrecords: true,

        autowidth: true,

        rowNum: 10,

        pager: '#pager',

        loadonce: true
    });

    $('#grid').jqGrid('filterToolbar', {

        stringResult: true,

        searchOnEnter: false,

        defaultSearch: 'cn'
    });
});