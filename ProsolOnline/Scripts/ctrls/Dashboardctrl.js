(function () {
    'use strict';

    var app = angular.module('ProsolApp', ['cgBusy']);

    app.controller('DashboardController', function ($scope, $http, $timeout, $window, $filter) {


        $("#txtdte2").datepicker({
            numberOfMonths: 1, dateFormat: 'dd-M-yy',
            onSelect: function (selected) {
                $scope.dte = $('#txtdte2').val();
                var dt = new Date(selected);
                dt.setDate(dt.getDate());
                $("#txtdte3").datepicker("option", "minDate", dt);
                // $scope.Todate = $('#txtTo').val();
            }
        });
        $("#txtdte3").datepicker({
            numberOfMonths: 1, dateFormat: 'dd-M-yy',

        });

        $("#txtdte4").datepicker({
            numberOfMonths: 1, dateFormat: 'dd-M-yy',
            onSelect: function (selected) {
                $scope.dte4 = $('#txtdte4').val();
                var dt = new Date(selected);
                dt.setDate(dt.getDate());
                $("#txtdte5").datepicker("option", "minDate", dt);
                // $scope.Todate = $('#txtTo').val();
            }
        });
        $("#txtdte5").datepicker({
            numberOfMonths: 1, dateFormat: 'dd-M-yy',

        });

        $scope.dte = $filter('date')(new Date(), 'dd-MMM-yyyy'); //new Date().toLocaleDateString();
        $scope.dte1 = $filter('date')(new Date(), 'dd-MMM-yyyy'); //new Date().toLocaleDateString();

        $scope.dte4 = $filter('date')(new Date(), 'dd-MMM-yyyy'); //new Date().toLocaleDateString();
        $scope.dte5 = $filter('date')(new Date(), 'dd-MMM-yyyy'); //new Date().toLocaleDateString();


        // Total data
        $scope.overallinfoGO = function () {
            $scope.cgBusyPromises = $http({
                method: 'GET',
                url: '/Dashboard/overallinfo'
            }).success(function (response) {
                $scope.overall = response;

            }).error(function (data, status, headers, config) {

            });
        };
        $scope.overallinfoGO();

        //catalogue daywise history
        $scope.bindItemHistoryGO = function () {


            $scope.cgBusyPromises = $http({
                method: 'GET',
                url: '/Dashboard/BindItem',
                params: { dte: $scope.dte, dte1: $scope.dte1, role: "cat" }
            }).success(function (response) {
                $scope.ItemHistoryList = response;
                $scope.cgBusyPromises = $http({
                    method: 'GET',
                    url: '/Dashboard/overalldatalist',
                    params: { dte: $scope.dte, dte1: $scope.dte1, role: "cat" }
                }).success(function (response) {

                    if (response != false) {
                        $scope.overalldata = response;
                        $scope.showOverallReport = true;
                    }
                    else {
                        $scope.showOverallReport = false;
                        $scope.overalldata = [];
                    }
                }).error(function (data, status, headers, config) {

                });

            }).error(function (data, status, headers, config) {

            });






        };
        $scope.bindItemHistoryGO();

        //Qc datawise history
        $scope.bindItemHistoryQCGO = function () {




            $scope.cgBusyPromises = $http({
                method: 'GET',
                url: '/Dashboard/BindItem',
                params: { dte: $scope.dte4, dte1: $scope.dte5, role: "QC" }
            }).success(function (response) {
                $scope.ItemHistoryListQC = response;

                $scope.cgBusyPromises = $http({
                    method: 'GET',
                    url: '/Dashboard/overalldatalist',
                    params: { dte: $scope.dte4, dte1: $scope.dte5, role: "QC" }
                }).success(function (response) {

                    if (response != false) {

                        var resltobj = [];
                        var tot = 0;
                        angular.forEach(response, function (obj) {
                            resltobj.push(obj);
                            tot = tot + obj.Rev_pen;

                        })
                        $scope.overalldataQC = resltobj;
                        $scope.totAvail = tot;
                        $scope.showOverallReportQc = true;
                    }
                    else {
                        $scope.showOverallReportQc = false;
                        $scope.overalldataQC = [];
                    }
                }).error(function (data, status, headers, config) {

                });

            }).error(function (data, status, headers, config) {

            });
        };
        $scope.bindItemHistoryQCGO();
        $scope.showBatch = function () {

            $http({
                method: 'GET',
                url: '/Dashboard/getBatches'
            }).success(function (response) {

                $scope.BatchLst = response;



            }).error(function (data, status, headers, config) {
                // alert("error");
            });



        }
        $('#Userinfo').attr('style', 'display:none');

        var UserPopup = new jBox('Tooltip1', {
            attach: '#showinfo',
            closeButton: false,
            //animation: 'zoomIn',
            theme: 'TooltipBorder',
            trigger: 'click',
            width: 750,
            height: 250,
            adjustTracker: true,
            closeOnClick: 'body',
            closeOnEsc: true,
            animation: 'move',
            outside: 'y',
            content: jQuery('#Userinfo')
        });
        $scope.showUser = function (user, inx, role) {
            UserPopup.close();
            $scope.Name = user;

            $('#Userinfo').attr('style', 'display:block');

            $http({
                method: 'GET',
                url: '/Dashboard/ShowUserInfo',
                params: { user: user, role: role }
            }).success(function (response) {

                $scope.UserLst = response;
                UserPopup.open();
                var data4 = new google.visualization.DataTable();
                data4.addColumn('date', 'Day');
                data4.addColumn('number', 'Completed');
                data4.addColumn('number', 'Pending');
                data4.addColumn('number', 'Rework');
                angular.forEach(response, function (lst) {

                    data4.addRow([new Date(lst.UserName), Number(lst.Completed), Number(lst.Pending), Number(lst.Rework)])

                })

                var options = {
                    title: 'Cataloguer Over All Status',
                    legend: { position: 'top' },
                    vAxis: {
                        title: 'No.of items',
                        format: 'short'

                    },
                    hAxis: {
                        title: 'Date of Released',
                        format: 'd/M',
                        gridlines: { count: 15 }
                    }
                    //  hAxis: { title: 'Month/Year' }

                };

                var chart = new google.visualization.LineChart(document.getElementById('chart_div'));
                chart.draw(data4, options);

            }).error(function (data, status, headers, config) {
                // alert("error");
            });



        }
        $scope.showBatch();
        $scope.drawChart = function () {


            $http({
                method: 'GET',
                url: '/Dashboard/ShowProject'
            }).success(function (response) {


                var data4 = new google.visualization.DataTable();
                data4.addColumn('date', 'Day');
                data4.addColumn('number', 'Completed (' + $scope.overall.Rev_comp + ')');
                data4.addColumn('number', 'Planned');
                // data4.addColumn('number', 'Lagging');
                data4.addColumn('number', 'Delivered');
                angular.forEach(response, function (lst) {
                    data4.addRow([new Date(lst.date), Number(lst.completed), Number(lst.Actual), Number(lst.surplus)])

                })

                var options = {
                    title: 'Over All Status',
                    legend: { position: 'top' },
                    vAxis: {
                        title: 'No.of items',
                        format: 'short'

                    },
                    hAxis: {
                        title: 'Date of Released',
                        format: 'd/M',
                        gridlines: { count: 15 }
                    },
                    colors: ['#FF6347', '#6960EC', '#77DD77']

                };

                var chart4 = new google.visualization.LineChart(document.getElementById('chart_div4'));
                chart4.draw(data4, options);

            }).error(function (data, status, headers, config) {

            });
        }

        new jBox('Tooltip', {
            attach: '#showstatus',
            //width: 400,
            //height: 500,                   
            closeButton: false,
            //animation: 'zoomIn',
            theme: 'TooltipBorder',
            trigger: 'click',
            width: 400,
            height: 240,
            adjustTracker: true,
            closeOnClick: 'body',
            closeOnEsc: true,
            animation: 'move',
            //position: {
            //    x: 'center',
            //    y: 'center'
            //},
            outside: 'y',
            content: jQuery('#flowconId')
        });


    });
    app.controller('UploadController', function ($scope, $http, $timeout, $window, $rootScope, $filter) {
        $scope.viewadd = true;
        $scope.viewclose = false;
        $scope.shinsertupdate = false
        $scope.showfields = function () {
            $scope.shinsertupdate = true;
            $scope.viewadd = false;
            $scope.viewclose = true;

        };
        $scope.hidefields = function () {
            $scope.shinsertupdate = false;
            $scope.viewadd = true;
            $scope.viewclose = false;


        };
        $scope.ShowHide = false;
        $scope.files = [];

        $scope.LoadFileData = function (files) {
            $timeout(function () {
                $('#divNotifiy').attr('style', 'display: none');
            }, 3000);

            $rootScope.NotifiyRes = false;
            $scope.files = files;
            if (files[0] != null) {
                var ext = files[0].name.match(/\.(.+)$/)[1];
                if (angular.lowercase(ext) === 'pdf' || angular.lowercase(ext) === 'docx') {
                } else {

                    angular.element("input[type='file']").val(null);
                    files[0] == null;
                    $('#divNotifiy').attr('style', 'display: block');
                    $rootScope.Res = "Please Load valid PDF/WORD file";
                    $rootScope.Notify = "alert-danger";
                    $rootScope.NotifiyRes = true;

                }
            }
        };
        $scope.getuserinfo = function () {

            $http({
                method: 'GET',
                url: '/User/getusrinfo'
            }).success(function (response) {

                if (response.length == 0) {
                    $scope.showupload = false;
                }
                else {

                    $scope.showupload = true;
                }

            });
        }
        $scope.getuserinfo();
        $scope.UploadFile = function () {
            $timeout(function () {
                $('#divNotifiy').attr('style', 'display: none');
            }, 5000);

            if ($scope.files[0] != null) {


                $scope.ShowHide = true;
                $timeout(function () { $scope.NotifiyRes = false; }, 5000);

                var formData = new FormData();
                formData.append('image', $scope.files[0]);

                $rootScope.cgBusyPromises = $http({
                    url: "/Dashboard/Upload",
                    method: "POST",
                    headers: { "Content-Type": undefined },
                    transformRequest: angular.identity,
                    data: formData
                }).success(function (data, status, headers, config) {
                    $('#divNotifiy').attr('style', 'display: block');
                    $scope.getfiles()

                    $scope.ShowHide = false;
                    if (data == 2 || 0) {

                        $rootScope.Res = "File already exists"
                        $rootScope.Notify = "alert-danger";
                        $rootScope.NotifiyRes = true;
                    }
                    else {
                        $rootScope.Res = " File uploaded successfully"
                        $rootScope.Notify = "alert-info";
                        $rootScope.NotifiyRes = true;
                    }





                    $('.fileinput').fileinput('clear');

                }).error(function (data, status, headers, config) {
                    $rootScope.ShowHide = false;
                    $rootScope.Res = data;
                    $rootScope.Notify = "alert-danger";
                    $rootScope.NotifiyRes = true;


                });
            };
        }

        $scope.getfiles = function () {


            $rootScope.promise1 = $http({
                method: 'GET',
                url: "/Dashboard/fileslist",
            }).success(function (response) {
                $scope.Folderfiles = response;
            }).error(function (data, status, headers, config) {

            });


        };

        $scope.getfiles()

        $scope.Remove = function (x) {
            $timeout(function () {
                $('#divNotifiy').attr('style', 'display: none');
            }, 3000);
            $rootScope.promise = $http({
                method: 'GET',
                url: '/Dashboard/Deletefile?FileName=' + x
            }).success(function (response) {
                if (response == 1) {
                    $('#divNotifiy').attr('style', 'display: block');
                    $scope.getfiles()
                    $rootScope.Res = "File Deleted";
                    $rootScope.Notify = "alert-info";
                    $rootScope.NotifiyRes = true;
                }
            });

        };

    });

})();