/*!
 =========================================================
 * Bootstrap Wizard - v1.1.1
 ========================================================= 
 * Product Page: https://www.creative-tim.com/product/bootstrap-wizard
 * Copyright 2017 Creative Tim (http://www.creative-tim.com)
 * Licensed under MIT (https://github.com/creativetimofficial/bootstrap-wizard/blob/master/LICENSE.md) 
 ========================================================= 
 * The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.
 */
// Get Shit Done Kit Bootstrap Wizard Functions

searchVisible = 0;
transparent = true;

$(document).ready(function () {
       
    /*  Activate the tooltips      */
    $('[rel="tooltip"]').tooltip();

    // Code for the Validator
    var $loginFormValidator = $('#loginForm').validate({
        rules: {
            ClientId: {
                required: true
            },
            Username: {
                required: true
            },
            Password: {
                required: true
            }
        },
        messages: {
            ClientId: 'You MUST enter the Client ID!',
            Username: 'Enter your username!',
            Password: 'Enter your password!'
        }
    });

    var $otpFormValidator = $('#verifyForm').validate({
        rules: {
            OTP: 'required'
        },
        messages: {
            OTP: 'You MUST enter the OTP code!'
        }
    });

    var $changeFormValidator = $('#changeForm').validate({
        rules: {
            OTP: 'required'
        },
        messages: {
            OTP: 'You MUST enter the OTP code!'
        }
    });

    var $forgotFormValidator = $('#forgotForm').validate({
        rules: {
            ClientId: {
                required: true
            },
            Username: {
                required: true
            }
        },
        messages: {
            ClientId: 'You MUST enter the Client ID!',
            Username: 'Enter your username!'
        }
    });

    var $sqFormValidator = $('#verifySecQstnForm').validate({
        rules: {
            QstnAnswer: {
                required: true
            }
        },
        messages: {
            QstnAnswer: 'You MUST enter the answer!'
        }
    });

    // Login Wizard Initialization
    $('.login-wizard').bootstrapWizard({
        'tabClass': 'nav nav-pills',
        'nextSelector': '.btn-next',
        'previousSelector': '.btn-previous',
        onNext: function (tab, navigation, index) { 
            if (index === 1) {
                var myForm = $('#loginForm');
                var $valid = myForm.valid();
                if (!$valid) {
                    $loginFormValidator.focusInvalid();
                    return false;
                } else {
                    submitForm(myForm, 1);
                }
            } else if (index === 2) {
                if ($('#verifyForm').length) {
                    var otpForm = $('#verifyForm');
                    var $validOTP = otpForm.valid();
                    if (!$validOTP) {
                        $otpFormValidator.focusInvalid();
                        return false;
                    } else {
                        submitForm(otpForm, 2);
                    }
                } else if ($('#changeForm').length) {
                    var changeForm = $('#changeForm');
                    var $validChange = changeForm.valid();
                    if (!$validChange) {
                        $changeFormValidator.focusInvalid();
                        return false;
                    } else {
                        submitForm(changeForm, 3);
                    }
                } else {
                    return false;
                }
            }
        },
        onInit: function (tab, navigation, index) {

            //check number of tabs and fill the entire row
            var $total = navigation.find('li').length;
            $width = 100 / $total;
            var $wizard = navigation.closest('.wizard-card');

            $display_width = $(document).width();

            if ($display_width < 600 && $total > 3) {
                $width = 50;
            }

            navigation.find('li').css('width', $width + '%');
            $first_li = navigation.find('li:first-child a').html();
            $moving_div = $('<div class="moving-tab">' + $first_li + '</div>');
            $('.wizard-card .wizard-navigation').append($moving_div);
            refreshAnimation($wizard, index);
            $('.moving-tab').css('transition', 'transform 0s');
        },
        onTabClick: function (tab, navigation, index) {

            var $valid = $('.wizard-card form').valid();

            if (!$valid) {
                return false;
            } else {
                return true;
            }
        },
        onTabShow: function (tab, navigation, index) {
            var $total = navigation.find('li').length;
            var $current = index + 1;

            var $wizard = navigation.closest('.wizard-card');

            // If it's the last tab then hide the last button and show the finish instead
            if ($current >= $total) {
                $($wizard).find('.btn-next').hide();
                $($wizard).find('.btn-finish').show();
            } else {
                $($wizard).find('.btn-next').show();
                $($wizard).find('.btn-finish').hide();
            }

            button_text = navigation.find('li:nth-child(' + $current + ') a').html();

            setTimeout(function () {
                $('.moving-tab').text(button_text);
            }, 150);

            refreshAnimation($wizard, index);
        }
    });

    // Forgot Wizard Initialization
    $('.forgot-wizard').bootstrapWizard({
        'tabClass': 'nav nav-pills',
        'nextSelector': '.btn-next',
        'previousSelector': '.btn-previous',
        onNext: function (tab, navigation, index) {
            if (index === 1) {
                var myForm = $('#forgotForm');
                var $valid = myForm.valid();
                if (!$valid) {
                    $forgotFormValidator.focusInvalid();
                    return false;
                } else {
                    submitForm(myForm, 10);
                }
            } else if (index === 2) {
                var sqForm = $('#verifySecQstnForm');
                var $validSQ = sqForm.valid();
                if (!$validSQ) {
                    $sqFormValidator.focusInvalid();
                    return false;
                } else {
                    submitForm(sqForm, 11);
                }
            }
        },
        onInit: function (tab, navigation, index) {

            //check number of tabs and fill the entire row
            var $total = navigation.find('li').length;
            $width = 100 / $total;
            var $wizard = navigation.closest('.wizard-card');

            $display_width = $(document).width();

            if ($display_width < 600 && $total > 3) {
                $width = 50;
            }

            navigation.find('li').css('width', $width + '%');
            $first_li = navigation.find('li:first-child a').html();
            $moving_div = $('<div class="moving-tab">' + $first_li + '</div>');
            $('.wizard-card .wizard-navigation').append($moving_div);
            refreshAnimation($wizard, index);
            $('.moving-tab').css('transition', 'transform 0s');
        },
        onTabClick: function (tab, navigation, index) {

            var $valid = $('.wizard-card form').valid();

            if (!$valid) {
                return false;
            } else {
                return true;
            }
        },
        onTabShow: function (tab, navigation, index) {
            var $total = navigation.find('li').length;
            var $current = index + 1;

            var $wizard = navigation.closest('.wizard-card');

            // If it's the last tab then hide the last button and show the finish instead
            if ($current >= $total) {
                $($wizard).find('.btn-next').hide();
                $($wizard).find('.btn-finish').show();
            } else {
                $($wizard).find('.btn-next').show();
                $($wizard).find('.btn-finish').hide();
            }

            button_text = navigation.find('li:nth-child(' + $current + ') a').html();

            setTimeout(function () {
                $('.moving-tab').text(button_text);
            }, 150);

            refreshAnimation($wizard, index);
        }
    });

    $('.set-full-height').css('height', 'auto');
});

$(window).resize(function(){
    $('.wizard-card').each(function(){
        $wizard = $(this);
        index = $wizard.bootstrapWizard('currentIndex');
        refreshAnimation($wizard, index);

        $('.moving-tab').css({
            'transition': 'transform 0s'
        });
    });
});

function refreshAnimation($wizard, index){
    total_steps = $wizard.find('li').length;
    move_distance = $wizard.width() / total_steps;
    step_width = move_distance;
    move_distance *= index;

    $wizard.find('.moving-tab').css('width', step_width);
    $('.moving-tab').css({
        'transform':'translate3d(' + move_distance + 'px, 0, 0)',
        'transition': 'all 0.3s ease-out'

    });
}

function debounce(func, wait, immediate) {
	var timeout;
	return function() {
		var context = this, args = arguments;
		clearTimeout(timeout);
		timeout = setTimeout(function() {
			timeout = null;
			if (!immediate) func.apply(context, args);
		}, wait);
		if (immediate && !timeout) func.apply(context, args);
	};
}

function submitForm(form, typ) {
    var url = form.attr('action');   

    $.post(url, form.serialize(), function (data) {
        if (typ === 1) {
            $('#verify-otp-content').html(data);
        } else if (typ === 2 || typ === 3) {
            $('#finish-content').html(data);

            if ($('#twendesasa').length) {
                $('.btn-finish').hide();
                $('.btn-previous').hide();
            }

            if ($('#changeForm').length) {
                $('.btn-finish').click(function (e) {
                    e.preventDefault();
                    var myForm = $('#changeForm');
                    submitForm(myForm, 3);
                });
            }
        } else if (typ === 10) {
            $('#verify-sq-content').html(data);
        }
        else if (typ === 11) {
            $('#complete-content').html(data);
            if ($('#ikosawa').length) {
                $('.btn-finish').hide();
                $('.btn-previous').hide();
            }
        }
    }).done(function () {
        //alert("second success");
    }).fail(function () {
        //alert("error");
    }).always(function () {
        //alert("finished");
    });
}
