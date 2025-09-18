(function () {
    'use strict';

    var app = angular.module('ProsolApp', ['cgBusy']);
    app.controller('DashboardController', function ($scope, $http, $timeout, $window, $filter) {

        $("#txtdte").datepicker({
            numberOfMonths: 1, dateFormat: 'dd-M-yy',
            onSelect: function (selected) {
                $scope.dte = $('#txtdte').val();
                var dt = new Date(selected);
                dt.setDate(dt.getDate());
                $("#txtdte1").datepicker("option", "minDate", dt);
                // $scope.Todate = $('#txtTo').val();
            }
        });
        $("#txtdte1").datepicker({
            numberOfMonths: 1, dateFormat: 'dd-M-yy',

        });

        $scope.dte = $filter('date')(new Date(), 'dd-MMM-yyyy'); //new Date().toLocaleDateString();
        $scope.dte1 = $filter('date')(new Date(), 'dd-MMM-yyyy'); //new Date().toLocaleDateString();
        // Item History
        $scope.showOverallReport = false;
        $scope.bindItemHistory = function () {
            $scope.promise = $http({
                method: 'GET',
                url: '/Dashboard/BindRequest',
                params: { dte: $scope.dte, dte1: $scope.dte1 }
            }).success(function (response) {
                $scope.ItemHistoryList = response;

            
                //$scope.promise = $http({
                //    method: 'GET',
                //    url: '/Dashboard/overalldt',
                //    params: { dte: $scope.dte, dte1: $scope.dte1 }
                //}).success(function (response) {

                //    if (response != false) {
                //        $scope.overalldata = response;
                //        $scope.showOverallReport = true;
                //    }
                //    else {
                //        $scope.showOverallReport = false;
                //        $scope.overalldata = [];
                //    }
                //}).error(function (data, status, headers, config) {

                //});



            }).error(function (data, status, headers, config) {

            });






        };
       





        $scope.clickToOpen = function (dte, idx) {

            var i = 0;
            angular.forEach($scope.ItemHistoryList, function (lst1) {
                $('#' + i).attr("style", "");
                i++;
            });
            $('#' + idx).attr("style", "background-color:#a5ec92");

            $http({
                method: 'GET',
                url: '/Dashboard/BindDate',
                params: { dte: dte }
            }).success(function (response) {
                $scope.ItemHistoryList1 = response;
                // alert(angular.toJson($scope.ItemHistoryList1));
            }).error(function (data, status, headers, config) {

            });


            new jBox('Modal', {
                width: 1200,
                blockScroll: false,
                animation: 'zoomIn',
                draggable: false,
                overlay: true,
                closeButton: true,
                content: jQuery('#cotentid'),
                reposition: false,
                repositionOnOpen: false
            }).open();

        };

        $scope.clickToOpen2 = function (CODA_REF, idx) {

            var i = 0;
            angular.forEach($scope.ItemHistoryList1, function (lst1) {
                $('#' + i).attr("style", "");
                i++;
            });
            $('#' + idx).attr("style", "background-color:#a5ec92");

            $http({
                method: 'GET',
                url: '/Dashboard/BindItemtime',
                params: { CODA_REF: CODA_REF }
            }).success(function (response) {
                $scope.ItemHistoryList2 = response;
                // alert(angular.toJson($scope.ItemHistoryList1));
            }).error(function (data, status, headers, config) {

            });
            new jBox('Modal', {
                width: 550,
                height: 500,
                blockScroll: false,
                animation: 'zoomIn',
                draggable: 'title',
                closeButton: true,
                content: jQuery('#conId5'),
                //content: $('#simItems').html(),
                title: 'Click here to drag me around',
                overlay: false,

                reposition: false,
                repositionOnOpen: false,
                position: {
                    x: 'right',
                    y: 'right'
                }
            }).open();
            

        };

    });

})();