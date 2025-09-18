(function () {
    'use strict';

    var app = angular.module('ProsolApp', ['cgBusy']);
    app.controller('Dashboard1Controller', function ($scope, $http, $timeout, $window, $filter) {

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

        $scope.showOverallReport = false;

        $scope.bindRequestHistory = function () {
            $scope.promise = $http({
                method: 'GET',
                url: '/Dashboard/BindRequestHistory',
                params: { dte: $scope.dte, dte1: $scope.dte1 }
            }).success(function (response) {
              
                $scope.ItemHistoryList = response;
                $scope.showOverallReport = true;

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
    })
})();