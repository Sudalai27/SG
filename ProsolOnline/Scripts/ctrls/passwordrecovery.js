var pr_body = angular.module("pr_app", ['cgBusy']);

pr_body.controller('pr_controller',
    function ($scope, $window, $http) {
        $scope.date = new Date();

        $scope.sendemail_forPR = function () {
            if ($scope.emaill === "") {
                $scope.Error1 = "Enter registered email id";
            }
            else{
            $scope.promise1 = $http({
                method: 'GET',
                url: '/passwordrecovery/sendemail_forPR',
                params :{email: $scope.emaill}
            }).success(function (data) {
               
                if (data === "Expire") {
                    $scope.Error1 = "You exist the limit of sending only 5 emails per day, Please Contact Administrator";

                }
                else if (data.result === true) {
                    $scope.Error1 = "New password link has been sent, check your email";

                }
                else {
                     $scope.Error1 = "New password link has been sent, check your email";
                    // alert("Invalid Email");
                   /* $scope.Error1 = "Enter registered email id";*/
                }
            }).error(function (result) {

            });
            }
        }
    }
    )


pr_body.controller('pru_controller',
    function ($scope, $window, $http,$location) {
        $scope.date = new Date();
        $scope.error123 = "";
      
        $scope.updatepasswordpage = function () {
            
            $scope.error123 = "";
            if ($scope.pw == $scope.cpw) {
              
                //$scope.promise1 = $http({
                    //method: 'GET',
                    //url: '/passwordrecovery/updatepassword',
                    //params: { pswd: $scope.pw, userid: $location.search().num$123, rndm: $location.search().num$coda }
                    //?pswd=' + $scope.pw + '&userid=' + $location.search().num$123 + '&rndm=' + $location.search().num$coda //'userid=' + $location.search().userid

                    var formData = new FormData();
                    formData.append("pswd", $scope.pw);
                    formData.append("userid", $location.search().num$123);
                    formData.append("rndm", $location.search().num$coda);
                $scope.promise1 = $http({
                        method: 'POST',
                        url: '/passwordrecovery/updatepassword',
                        headers: { "Content-Type": undefined },
                        transformRequest: angular.identity,
                         data: formData,
                }).success(function (data) {

                    if (data.result === true) {
                        alert("Password has been changed successfully");
                        window.location = "http://localhost:15505/login/Index"
                    }
                    else {
                        $scope.error123 = "Password does not meet the password policy";
                        $scope.pw = "";
                    }

                }).error(function (result) {

                });
            }
            else
            {
               
                $scope.error123 = "Password missmatch";
            }
           
        }
        $scope.pwdres = false
        $scope.checkpassword = function () {
            if ($scope.pw != null) {
                var formData = new FormData();
                formData.append("Password", $scope.pw);
                formData.append("userid", $location.search().num$123);
                $scope.promise1 = $http({
                    method: 'POST',
                    url: '/User/CheckpasswordRec',
                    headers: { "Content-Type": undefined },
                    transformRequest: angular.identity,
                    data: formData,
                }).success(function (response) {
                    $scope.pwdres = response;
                }).error(function (data, status, headers, config) {

                });
            }
        }
    }
    )
