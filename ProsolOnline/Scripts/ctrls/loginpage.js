var loginbody = angular.module('loginctrl', []);

loginbody.controller('logincontroller',
function($scope,$window,$http){
    
    $scope.date = new Date();
    $scope.Captchacall = function () {
      
        $http({
            method: 'GET',
            url: '/login/RandomString',
            headers: { "Content-Type": undefined },
            transformRequest: angular.identity,
        }).success(function (data) {
            $scope.Captchaa = data;
    })
    }
    $scope.Captchacall();
    $scope.checklogin_details = function () {
        
        var formData = new FormData();
        formData.append("UserName", $scope.login.UserName);
        formData.append("Password", $scope.login.Password);
        formData.append("Captcha", $scope.login.CAPTCHA);
        $http({
            method: 'POST',
            url: '/login/checklogin_details',
            headers: { "Content-Type": undefined },
            transformRequest: angular.identity,
            data: formData,
            //$http({
            //    method: 'GET',
            //    url: '/login/checklogin_details',
            //    params :{UserName: $scope.login.UserName , Password: $scope.login.Password}
            }).success(function (data) {
            // alert(data)
                if (data.result === 'Active')
                {
                  
                    window.location = "/Dashboard/HomeIndex";
                } else if (data.result === 'InActive') {
                    $scope.Error1 = "Access denied";
                }
                else if (data.result === 'Expired') {
                    $scope.Error1 = "Software has expired, please contact administrator";
                }
                else if (data.result.includes('Locked')) {
                  //  alert("1")
                  //  alert(data.result)
                    $scope.Error1 = data.result;
                }
                else if (data.result === 'Captcha') {
                    $scope.Error1 = "Captcha is not valid";
                    $scope.Captchacall();
                }
                else {
                    $scope.Error1 = "Invalid Username or Password";
                }

            }).error(function (result) {

            });
        
       
      
    }






});



loginbody.directive('passwordValidate', function () {
    return {
        require: 'ngModel',
        link: function (scope, elm, attrs, ctrl) {
            ctrl.$parsers.unshift(function (viewValue) {

                scope.pwdValidLength = (viewValue && viewValue.length >= 8 ? 'valid' : undefined);
                scope.pwdHasLetter = (viewValue && /[A-z]/.test(viewValue)) ? 'valid' : undefined;
                scope.pwdHasNumber = (viewValue && /\d/.test(viewValue)) ? 'valid' : undefined;

                if (scope.pwdValidLength && scope.pwdHasLetter && scope.pwdHasNumber) {
                    ctrl.$setValidity('pwd', true);
                    return viewValue;
                } else {
                    ctrl.$setValidity('pwd', false);
                    return undefined;
                }

            });
        }
    };
});

