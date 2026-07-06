function authHeader() {

    return {

        "Authorization":
            "Bearer " +
            sessionStorage.getItem("token")
    };
}

const API =
    "https://localhost:7085/api/Visitor";

$(document).ready(function () {

    $('#grid').jqGrid({

        url:
            API + '/GetPendingRequests',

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

                width: 45
            },

            {
                label: 'Visitor',

                name: 'visitorName',

                width: 110
            },

            {
                label: 'Mobile',

                name: 'mobileNumber',

                width: 100
            },

            {
                label: 'Company',

                name: 'companyName',

                width: 100
            },

            {
                label: 'Person To Meet',

                name: 'personToMeet',

                width: 110
            },

            {
                label: 'Purpose',

                name: 'purpose',

                width: 120,

                formatter: function (v) {

                    if (!v) {

                        return '';
                    }

                    var short =

                        v.length > 20

                            ? v.substring(0, 20) + '…'

                            : v;

                    return '<span title="' +

                        v.replace(/"/g, '&quot;') +

                        '">' +

                        short +

                        '</span>';
                }
            },

            {
                label: 'Visit Date',

                name: 'visitDate',

                width: 90,

                formatter: function (v) {

                    return v
                        ? v.substring(0, 10)
                        : '';
                }
            },

            {
                label: 'Status',

                name: 'status',

                width: 90,

                formatter: statusBadge
            },

            {
                label: 'Actions',

                name: 'actions',

                width: 160,

                formatter:
                    adminActionFormatter,

                sortable: false
            }
        ],

        viewrecords: true,

        autowidth: true,

        width:
            jQuery(window).width() - 40,

        rowNum: 10,

        pager: '#pager',

        loadonce: false
    });

    $('#grid').jqGrid('filterToolbar', {

        stringResult: true,

        searchOnEnter: false,

        defaultSearch: 'cn'
    });
});

function statusBadge(val) {

    const map = {

        'Pending':
            'background:#fff3cd;color:#856404;',

        'Approved':
            'background:#d1e7dd;color:#0f5132;',

        'Rejected':
            'background:#f8d7da;color:#842029;'
    };

    const s = map[val] || '';

    return '<span style="padding:2px 10px;border-radius:12px;font-size:12px;font-weight:600;'

        + s +

        '">'

        + (val || '')

        + '</span>';
}

function adminActionFormatter(
    cellvalue,
    options,
    row
) {

    if (row.status !== 'Pending') {

        return '';
    }

    return '<div style="display:flex;gap:10px;justify-content:center;">'

        + '<button class="btn btn-sm btn-success"'

        + ' style="padding:2px 10px;"'

        + ' onclick="approveRow('

        + row.requestId +

        ')">'

        + '<i class="fa fa-check"></i> Approve</button>'

        + '<button class="btn btn-sm btn-danger"'

        + ' style="padding:2px 10px;"'

        + ' onclick="openRejectModal('

        + row.requestId +

        ')">'

        + '<i class="fa fa-times"></i> Reject</button>'

        + '</div>';
}

function approveRow(id) {

    if (
        !confirm(
            'Approve request #' + id + '?'
        )
    ) {

        return;
    }

    $.ajax({

        url:
            API + '/ApproveRequest/' + id,

        type: 'PUT',

        headers: authHeader(),

        success: function () {

            alert(
                'Request #' +
                id +
                ' approved successfully.'
            );

            $('#grid')
                .trigger('reloadGrid');
        },

        error: function (xhr) {

            alert(
                xhr.responseText ||
                'Approval failed.'
            );
        }
    });
}

function openRejectModal(id) {

    $('#rejectId').val(id);

    $('#rejectRemarks').val('');

    $('#errRemarks').text('');

    $('#rejectModal')
        .css('display', 'flex');
}

function closeRejectModal() {

    $('#rejectModal').hide();
}

function submitReject() {

    const id =

        parseInt(
            $('#rejectId').val()
        );

    const remarks =

        $('#rejectRemarks')
            .val()
            .trim();

    if (!remarks) {

        $('#errRemarks')
            .text(
                'Remarks are required.'
            );

        return;
    }

    $.ajax({

        url:
            API + '/RejectRequest',

        type: 'PUT',

        headers: authHeader(),

        contentType:
            'application/json',

        data: JSON.stringify({

            id: id,

            remarks: remarks
        }),

        success: function () {

            closeRejectModal();

            alert(
                'Request #' +
                id +
                ' rejected.'
            );

            $('#grid')
                .trigger('reloadGrid');
        },

        error: function (xhr) {

            alert(
                xhr.responseText ||
                'Rejection failed.'
            );
        }
    });
}