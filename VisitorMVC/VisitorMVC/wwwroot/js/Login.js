function validateLogin() {

    let isValid = true;

    $('#errUsername').text('');
    $('#errPassword').text('');

    var username =
        $('#username')
            .val()
            .trim();

    var password =
        $('#password')
            .val()
            .trim();

    if (!username) {

        $('#errUsername').text(
            'Username is required'
        );

        isValid = false;
    }

    if (!password) {

        $('#errPassword').text(
            'Password is required'
        );

        isValid = false;
    }

    return isValid;
}

function loginUser(event) {

    event.preventDefault();

    if (!validateLogin()) {

        return;
    }

    var username =
        $("#username")
            .val()
            .trim();

    var password =
        $("#password")
            .val()
            .trim();

    $.ajax({

        url:
            'https://localhost:7085/api/Auth/Login',

        type: 'POST',

        contentType:
            'application/json',

        data: JSON.stringify({

            username: username,

            password: password
        }),

        success: function (response) {

            sessionStorage.setItem(
                "token",
                response.token
            );

            sessionStorage.setItem(
                "role",
                response.role
            );

            sessionStorage.setItem(
                "username",
                response.username
            );

            $.ajax({

                url:
                    '/Account/SaveSession',

                type: 'POST',

                data: {

                    role: response.role,

                    username: response.username
                },

                success: function () {

                    if (
                        response.role === "ADMIN"
                    ) {

                        window.location.href =
                            '/Visitor/AdminApproval';
                    }

                    else {

                        window.location.href =
                            '/Visitor/MyRequests';
                    }
                }
            });
        },

        error: function () {

            $('#errPassword').text(
                'Invalid Username or Password'
            );
        }
    });
}