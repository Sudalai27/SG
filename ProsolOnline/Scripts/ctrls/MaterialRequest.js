
var reqcont = angular.module('ProsolApp', ['cgBusy']);
reqcont.controller('req_load_controller', function ($scope, $window, $http, $timeout, $filter, $location) {

    $scope.hidetb1 = true;
    $scope.hidetb2 = true;
    $scope.hidetb3 = true;
    $scope.search = false;
    $scope.load = true;
    $scope.srcdisable = false;
    $scope.sResultbulk = [];
    $scope.sResultbulk_blktabl = [];
    $scope.Plantoptions = [];
    $scope.Storageoptions = [];
    $scope.Groupoptions = [];
    $scope.SubGroupoptions = [];
    $scope.Approveroptions = [];

    $scope.Plantoptions1 = [];
    $scope.Storageoptions1 = [];
    $scope.Groupoptions1 = [];
    $scope.SubGroupoptions1 = [];
    $scope.Approveroptions1 = [];

    $scope.add_button = true;
    $scope.update_button = false;

    $scope.tablerow1 = 0;
    $scope.ngdis = false;
    $scope.ngdis1 = false;

    $scope.show_loading_multiple = false;
    $scope.show_loading_single = false;

    $scope.fileList = [];
    $scope.attachment = [];
    $scope.imgList = [];

    $scope.MaterialTypeList=["ZSPR–Spares","ZCON–Consumables","ZSER–Service Material Codes","ZAST–Asset Material Codes"]
    $scope.LoadFileData = function (files) {
        $timeout(function () {
            $scope.NotifiyRes = false;
        }, 30000);
        $scope.NotifiyRes = false;
        $scope.$apply();
        $scope.fileList = files;
        if (files[0] != null) {
           
            var ext = files[0].name.match(/\.(.+)$/)[1];
            if (angular.lowercase(ext) === 'xls' || angular.lowercase(ext) === 'xlsx' || angular.lowercase(ext) === 'pdf' || angular.lowercase(ext) === 'docx'
                || angular.lowercase(ext) === 'doc' || angular.lowercase(ext) === 'txt' || angular.lowercase(ext) === 'png' || angular.lowercase(ext) === 'jpg'
                || angular.lowercase(ext) === 'jpeg') {
                if ((files[0].size / 1024) / 1024 > 3) {
                    $scope.size =( (files[0].size / 1024) / 1024).toFixed(2);
                    angular.element("input[type='file']").val(null);
                    files[0] = null;
                    $scope.Res = "Your file size is " +$scope.size+" MB. File size must be less than 3 MB";
                    $scope.Notify = "alert-danger";
                    $scope.NotifiyRes = true;
                    $scope.$apply();
                    $('#divNotifiy').attr('style', 'display: block');
                }
            } else {
                angular.element("input[type='file']").val(null);
                files[0] = null;
                $scope.Res = "Load EXCEL/TEXT/PDF/IMAGE files Only";
                $scope.Notify = "alert-danger";
                $scope.NotifiyRes = true;
                $scope.$apply();
                $('#divNotifiy').attr('style', 'display: block');
            }
        }

    };

    $scope.getItem = function () {
       // alert("hai")
        var url = $location.$$absUrl;
        if (url.indexOf("MaterialRequest?source") !== -1) {

            var arrId = url.split('source=');

            $scope.source1 = arrId[1];
        }
    };
    $scope.getItem();
    $scope.BindMaster = function () {
        $http({
            method: 'GET',
            url: '/Master/GetMaster'
        }).success(function (response) {

            $scope.MasterList = response;

        }).error(function (data, status, headers, config) {
            // alert("error");
        });
    };
    $scope.BindMaster();
    $scope.addImg = function () {
        $scope.attachment.push($scope.fileList[0]);

        $('.fileinput').fileinput('clear');
    };

    $scope.RemoveFile = function (indx) {
        if ($scope.imgList.length > 0) {
            $scope.attachment.splice(indx, 1);
            $scope.imgList.splice(indx, 1);
        }
    };

    // loading plant on load
    $http({
        method: 'GET',
        url: '/MaterialRequest/getplantCode_Name'
    }).success(function (result) {
        $scope.Plantoptions = result;
       
        // $scope.Plantoptions = $filter('filter')($scope.Plantoptions, { 'Islive': 'true' })
        $scope.Plantoptions1 = result;
        //  $scope.Plantoptions1 = $filter('filter')($scope.Plantoptions1, { 'Islive': 'true' })
    });

    //loading storage on plant change

    $scope.getStoragecode_name = function (plant) {
        var plantvalue = $scope.ddlplant;
        var planttitle = $.grep($scope.Plantoptions, function (plant) {
            return plant.Plantcode == plantvalue;
        })[0].Plantname;

        $http({
            method: 'GET',
            url: '/MaterialRequest/getStorageCode_Name',
            params: { Plantcode: plantvalue }
        }).success(function (result) {
            if (result.length > 0) {
                $scope.Storageoptions = result;
                // $scope.Storageoptions = $filter('filter')($scope.Storageoptions, { 'Islive': 'true' })
            }
            else {
                $scope.Storageoptions = [];
                $scope.ddlstorage = "";
            }
        });
    };

    // file control onchange
    $scope.LoadFileData1 = function (files) {
        $timeout(function () {
            $scope.NotifiyRes = false;
        }, 30000);
        $scope.NotifiyRes = false;
        $scope.$apply();
        $scope.files = files;
        if (files[0] != null) {
            var ext = files[0].name.match(/\.(.+)$/)[1];
            if (angular.lowercase(ext) === 'xls' || angular.lowercase(ext) === 'xlsx') {
            } else {
                angular.element("input[type='file']").val(null);
                files[0] = null;
                $scope.Res = "Load valid excel file";
                $scope.Notify = "alert-danger";
                $scope.NotifiyRes = true;
                $scope.$apply();
                $('#divNotifiy').attr('style', 'display: block');
            }
        }
    };


    $scope.visiable = function () {
        //  alert("hai");
        $scope.makevisiable = true;
    };

    $scope.visiable1 = function () {
        $scope.bindRejecteditems();
        $scope.makevisiable = false;
        $scope.Loadpop3();
    };
    $scope.visiable2 = function () {
        $scope.bindClarificationitems();
        $scope.makevisiable = false;
        $scope.Loadpop4();

    };
    $scope.visiable3 = function () {
        //   alert("hai");
        $scope.makevisiable = false;
        $scope.Loadpop2();
    };


    $scope.Loadfile1 = function () {

        if ($scope.files != null && $scope.files != undefined && $scope.files != "") {
            $timeout(function () {
                $('#divNotifiy').attr('style', 'display: none');
            }, 5000);
            $timeout(function () { $scope.NotifiyRes1 = false; }, 5000);
            var formData = new FormData();
            formData.append('file', $scope.files[0]);
            $scope.cgBusyPromises = $http({
                url: "/MaterialRequest/Load_Data",
                method: "POST",
                headers: { "Content-Type": undefined },
                transformRequest: angular.identity,
                data: formData
            }).success(function (response) {

                if (response == "Check File Format") {
                    $scope.Res = "Check file format";
                    $scope.Notify = "alert-danger";
                    $scope.NotifiyRes = true;
                    $('#divNotifiy').attr('style', 'display: block');
                }
                else if (response == "Uploaded File is Empty") {
                    $scope.Res = "Uploaded File is Empty";
                    $scope.Notify = "alert-danger";
                    $scope.NotifiyRes = true;
                    $('#divNotifiy').attr('style', 'display: block');

                }
                else if (response != null) {
                    $scope.hidetb2 = false;
                    $scope.sResultbulk = response;

                    // alert(angular.toJson($scope.sResultbulk));

                }

            }).error(function (data, status, headers, config) {

            });

        }

        else {
            $scope.Res = "Select file to be uploaded";
            $scope.Notify = "alert-danger";
            $scope.NotifiyRes = true;
            $('#divNotifiy').attr('style', 'display: block');
            //alert("hai");
            //$scope.files = "";

        }
    };

    // loading SL for multiple

    $scope.getStoragecode_name1 = function (plant1) {
        var plantvalue = $scope.ddlplant1;
        if (plantvalue != undefined) {
            var planttitle = $.grep($scope.Plantoptions1, function (plant1) {
                return plant1.Plantcode == plantvalue;
            })[0].Plantname;

            $http({
                method: 'GET',
                url: '/MaterialRequest/getStorageCode_Name',
                params: { Plantcode: plantvalue }
            }).success(function (result) {
                if (result.length > 0) {
                    $scope.Storageoptions1 = result;
                    // $scope.Storageoptions1 = $filter('filter')($scope.Storageoptions1, { 'Islive': 'true' })
                }
                else {
                    $scope.Storageoptions1 = [];
                    $scope.ddlstorage1 = "";
                }
            });
        }
    };

    // loading group godes
    $http({
        method: 'GET',
        url: '/MaterialRequest/getgroupCode_Name'
    }).success(function (result) {
        $scope.Groupoptions = result;
        $scope.Groupoptions1 = result;
    });

    // loading subgroup code
    $scope.getsubgroupCode_Name = function (group) {
        var groupvalue = $scope.ddlgroup;
        var grouptitle = $.grep($scope.Groupoptions, function (group) {
            return group.code == groupvalue;
        })[0].title;
        $http({
            method: 'GET',
            url: '/MaterialRequest/getsubgroupCode_Name',
            params: { groupcode: groupvalue }
        }).success(function (result) {
            if (result.length > 0) {
                $scope.SubGroupoptions = result;
            }
            else {
                $scope.SubGroupoptions = [];
                $scope.ddlsubgroup = "";
            }


        });
    };


    //loading sub group code for multiple

    $scope.getsubgroupCode_Name1 = function (group1) {
        var groupvalue = $scope.ddlgroup1;
        if (groupvalue != undefined) {
            var grouptitle = $.grep($scope.Groupoptions1, function (group1) {
                return group1.code == groupvalue;
            })[0].title;

            $http({
                method: 'GET',
                url: '/MaterialRequest/getsubgroupCode_Name',
                params: { groupcode: groupvalue }
            }).success(function (result) {
                if (result.length > 0) {
                    $scope.SubGroupoptions1 = result;
                }
                else {
                    $scope.SubGroupoptions1 = [];
                    $scope.ddlsubgroup1 = "";
                }

            });
        }
    };


    // loading approver id and names

    $http({
        method: 'GET',
        url: '/MaterialRequest/get_approvercode_name'
    }).success(function (result) {
        $scope.Approveroptions = result;
        $scope.Approveroptions1 = result;
    });


    // new request

    $scope.newRequest = function () {

        $scope.show_loading_single = true;
        $timeout(function () { $scope.NotifiyRes = false; }, 5000);
        $scope.ngdis1 = true;
        //alert("success");
        //var plantname = $scope.ddlplant;
        //var storagename = $scope.ddlstorage;
        //var groupname = $scope.ddlgroup;
        //var subgroupname = $scope.ddlsubgroup;
        //var approvername = $scope.ddlapprover;
        //var source_desc = $scope.source;
        //  alert("success");

        $scope.rows_single = [];
        $scope.rows_single.push({
            itemId: $scope.itemId, plant: $scope.ddlplant, storage_Location: $scope.ddlstorage, group: $scope.ddlgroup,
            subGroup: $scope.ddlsubgroup, source: $scope.source
        });

        var form_singlerequest = new FormData();
        form_singlerequest.append('Single_request', angular.toJson($scope.rows_single));
        form_singlerequest.append('files', $scope.fileList[0]);


        $scope.cgBusyPromises = $http({
            method: 'POST',
            url: '/MaterialRequest/newRequest',
            headers: { "Content-Type": undefined },
            transformRequest: angular.identity,
            data: form_singlerequest
            //?plant=' + plantname + '&storage=' + storagename + '&group=' + groupname + '&subgroup=' + subgroupname + '&approver=' + approvername + '&source=' + source_desc

        }).success(function (data) {
            if (data.success === false) {
                $scope.Res = data.errors;
                $scope.Notify = "alert-danger";
                $scope.NotifiyRes = true;
                $scope.ngdis1 = false;
                $scope.show_loading_single = false;
            }
            else {
                $('#sbtn').val('Request');
                $scope.bindRejecteditems();
                $scope.reset_reqform();
                $scope.Res = "Request sent successfully";
                $scope.Notify = "alert-info";
                $scope.NotifiyRes = true;
                $scope.ngdis1 = false;
                $scope.show_loading_single = false;
                $('.fileinput').fileinput('clear');
            }
        }).error(function (data) {
            $scope.Res = "Request failed";
            $scope.Notify = "alert-info";
            $scope.NotifiyRes = true;
            $scope.ngdis1 = false;
            $scope.show_loading_single = false;
        });
    };

    // Adding row to multiple values
    
    $scope.rows = [];
    $scope.addrowtobulktable = function (form) {
        if (form != false) {
            var planttitle = $.grep($scope.Plantoptions1, function (plant1) {
                return plant1.Plantcode == $scope.ddlplant1;
            })[0].Plantname;

            var storagetitle = $.grep($scope.Storageoptions1, function (storage1) {
                return storage1.Code == $scope.ddlstorage1;
            })[0].Title;

            if ($scope.codelogic1 == "Customized Code") {
                var grouptitle = $.grep($scope.Groupoptions1, function (group1) {
                    return group1.code == $scope.ddlgroup1;
                })[0].title;

                var subgrouptitle = $.grep($scope.SubGroupoptions1, function (subgroup1) {
                    return subgroup1.code == $scope.ddlsubgroup1;
                })[0].title;
            }


            //if ($scope.Materialtype != undefined && $scope.Materialtype != null && $scope.Materialtype != "")
            //    {
            //var materialtype = $.grep($scope.MasterList, function (x) {
            //    return x.Code == $scope.Materialtype;
            //})[0].Title;
            //}
            if ($scope.Industrysector != undefined && $scope.Industrysector != null && $scope.Industrysector != "") {
                var Industrysector = $.grep($scope.MasterList, function (x) {
                    return x.Code == $scope.Industrysector;
                })[0].Title;
            }
            if ($scope.MaterialStrategicGroup != undefined && $scope.MaterialStrategicGroup != null) {
                var MaterialStrategicGroup = $.grep($scope.MasterList, function (x) {
                    return x.Code == $scope.MaterialStrategicGroup;
                })[0].Title;
            }

            //var UnitPrice = $.grep($scope.MasterList, function (x) {
            //    return x.Code == $scope.UnitPrice;
            //})[0].Title;

            //  alert(materialtype)
            //var approvertitle = $.grep($scope.Approveroptions1, function (approver1) {
            //    return approver1.Userid == $scope.ddlapprover1;
            //})[0].UserName;
            //if ($scope.PartNo == "") {
            //    $scope.PartNo == null
            //}
         

            if ($scope.Noun != null && $scope.Modifier != null) {
                if ($scope.Modifier == "NO MODIFIER")
                {
                    if ($scope.source1 != null && $scope.source1 != "" && $scope.source1 != undefined) {

                        $scope.source1 = $scope.source1 + "   " + $scope.Noun ;
                    }
                    else {

                        $scope.source1 = "   " + $scope.Noun;
                    }
                }
                else {
                    if ($scope.source1 != null && $scope.source1 != "" && $scope.source1 != undefined) {

                        $scope.source1 = $scope.source1 + "   " + $scope.Noun + "," + $scope.Modifier;
                    }
                    else {

                        $scope.source1 = "   " + $scope.Noun + "," + $scope.Modifier;
                    }
                }
              
                $scope.charlist = [];
              
                angular.forEach($scope.Characteristics, function (value) {
                    
                    if (value.Value != null) {
                       
                        $scope.chr = value.Characteristic + ":" + value.Value
                        $scope.charlist.push($scope.chr);
                    }
                });
              
                if ($scope.charlist != null && $scope.charlist != undefined && $scope.charlist != "") {
                  
                    $scope.source1 = $scope.source1 + "," + $scope.charlist;
                    if ($scope.PartNo != undefined && $scope.PartNo != null && $scope.PartNo != "") {
                        $scope.source1 = $scope.source1 + "," +"Part No:"+ $scope.PartNo;
                    }
                    if ($scope.Manufacturer != null && $scope.Manufacturer != undefined && $scope.Manufacturer != "") {
                     
                        $scope.source1 = $scope.source1  + "," + $scope.Manufacturer;
                    }
                    
                }
                else {
                  
                    if ($scope.PartNo != null && $scope.PartNo != undefined && $scope.PartNo != "") {
                        
                        $scope.source1 = $scope.source1 + "," + "Part No:" + $scope.PartNo;
                        
                    }
                    if ($scope.Manufacturer != null && $scope.Manufacturer != undefined && $scope.Manufacturer != "") {
                        $scope.source1 = $scope.source1 + "," + $scope.Manufacturer;
                     
                    }
                }
               
            }
            
          
          
           
            $scope.attachment.push($scope.fileList[0]);
            if ($scope.fileList[0] != null) {

                $scope.rows.push({ Sequence: $scope.rows.length + 1, plant: $scope.ddlplant1, storage_Location: $scope.ddlstorage1, group: $scope.ddlgroup1, subGroup: $scope.ddlsubgroup1, Materialtype: $scope.Materialtype, MaterialStrategicGroup: $scope.MaterialStrategicGroup, UnitPrice: $scope.UnitPrice, source: $scope.source1, hplant: planttitle, hstorage_Location: storagetitle, hgroup: grouptitle, hsubGroup: subgrouptitle, hBatch: $scope.Batch, hsource: $scope.source1, hmaterialtype: $scope.Materialtype, hMaterialStrategicGroup: MaterialStrategicGroup, hUnitPrice: $scope.UnitPrice, hAttachment: $scope.fileList[0].name, attachment: $scope.fileList[0].name, Noun: $scope.Noun, Modifier: $scope.Modifier, Characteristics: $scope.Characteristics, Item_Type: $scope.Type, PartNo: $scope.PartNo, Manufacturer: $scope.Manufacturer, Batch: $scope.Batch, UOM: $scope.UOM, hUOM: $scope.UOM });
            }
            else {

                $scope.rows.push({ Sequence: $scope.rows.length + 1, plant: $scope.ddlplant1, storage_Location: $scope.ddlstorage1, group: $scope.ddlgroup1, subGroup: $scope.ddlsubgroup1, Materialtype: $scope.Materialtype,  MaterialStrategicGroup: $scope.MaterialStrategicGroup, UnitPrice: $scope.UnitPrice, source: $scope.source1, hplant: planttitle, hstorage_Location: storagetitle, hgroup: grouptitle, hsubGroup: subgrouptitle, hmaterialtype: $scope.Materialtype, hBatch: $scope.Batch, hMaterialStrategicGroup: MaterialStrategicGroup, hUnitPrice: $scope.UnitPrice, hsource: $scope.source1, hAttachment: "", attachment: "", Noun: $scope.Noun, Modifier: $scope.Modifier, Characteristics: $scope.Characteristics, Item_Type: $scope.Type, PartNo: $scope.PartNo, Manufacturer: $scope.Manufacturer, Batch: $scope.Batch, UOM: $scope.UOM, hUOM: $scope.UOM });
            }
            $scope.sResult = [];
           
            $scope.reset_reqform_multi();
        } else {
            angular.element('input.ng-invalid,select.ng-invalid').first().focus();
            alert("Please fill the highlighted mandatory field(s)");
        }

    };

    $scope.clear_fields1 = function () {
        $scope.reset();
        $scope.Plantoptions1 = "";
        $scope.Groupoptions1 = "";
        $scope.Approveroptions1 = "";
        $scope.SubGroupoptions1 = "";
        $scope.Storageoptions1 = "";
        $scope.source1 = "";
        $scope.source = "";

        $http({
            method: 'GET',
            url: '/MaterialRequest/getplantCode_Name'
        }).success(function (result) {
            $scope.Plantoptions1 = result;
            // alert("hi");
        });

        $http({
            method: 'GET',
            url: '/MaterialRequest/getgroupCode_Name'
        }).success(function (result) {
            $scope.Groupoptions1 = result;
        });

        $http({
            method: 'GET',
            url: '/MaterialRequest/get_approvercode_name'
        }).success(function (result) {
            $scope.Approveroptions1 = result;
        });
    };

    $scope.update_table = function () {
      
        var planttitle = $.grep($scope.Plantoptions1, function (plant1) {
            return plant1.Plantcode == $scope.ddlplant1;
        })[0].Plantname;

        var storagetitle = $.grep($scope.Storageoptions1, function (storage1) {
            return storage1.Code == $scope.ddlstorage1;
        })[0].Title;

        if ($scope.codelogic1 == "Customized Code") {
            var grouptitle = $.grep($scope.Groupoptions1, function (group1) {
                return group1.code == $scope.ddlgroup1;
            })[0].title;

            var subgrouptitle = $.grep($scope.SubGroupoptions1, function (subgroup1) {
                return subgroup1.code == $scope.ddlsubgroup1;
            })[0].title;
        }
      
        //if ($scope.Materialtype != undefined && $scope.Materialtype != null && $scope.Materialtype != "") {
        //    var materialtype = $.grep($scope.MasterList, function (x) {
        //        return x.Code == $scope.Materialtype;
        //    })[0].Title;
        //}
        //if ($scope.Industrysector != undefined && $scope.Industrysector != null && $scope.Industrysector != "") {
        //    var Industrysector = $.grep($scope.MasterList, function (x) {
        //        return x.Code == $scope.Industrysector;
        //    })[0].Title;
        //}
        if ($scope.MaterialStrategicGroup != undefined && $scope.MaterialStrategicGroup != null) {
            var MaterialStrategicGroup = $.grep($scope.MasterList, function (x) {
                return x.Code == $scope.MaterialStrategicGroup;
            })[0].Title;
        }

        if ($scope.Noun != null && $scope.Modifier != null) {
            
               
            if ($scope.Modifier == "NO MODIFIER") {
                if ($scope.source1 != null && $scope.source1 != "" && $scope.source1 != undefined) {

                    $scope.source1 = $scope.source1 + "   " + $scope.Noun;
                }
                else {

                    $scope.source1 = "   " + $scope.Noun;
                }
            }
            else {
                if ($scope.source1 != null && $scope.source1 != "" && $scope.source1 != undefined) {

                    $scope.source1 = $scope.source1 + "   " + $scope.Noun + "," + $scope.Modifier;
                }
                else {

                    $scope.source1 = "   " + $scope.Noun + "," + $scope.Modifier;
                }
            }
                $scope.charlist = [];
               
                angular.forEach($scope.Characteristics, function (value) {
                    if (value.Value != null) {
                       
                        $scope.chr = value.Characteristic + ":" + value.Value
                        $scope.charlist.push($scope.chr);
                    }
                });
              
                if ($scope.charlist != null && $scope.charlist != undefined && $scope.charlist != "") {
                   
                    $scope.source1 = $scope.source1 + "," + $scope.charlist;
                    if ($scope.PartNo != undefined && $scope.PartNo != null && $scope.PartNo != "") {
                        $scope.source1 = $scope.source1 + "," +"Part No:"+ $scope.PartNo;
                    }
                    if ($scope.Manufacturer != null && $scope.Manufacturer != undefined && $scope.Manufacturer != "") {
                     
                        $scope.source1 = $scope.source1  + "," + $scope.Manufacturer;
                    }
                    
                }
                else {
                  
                    if ($scope.PartNo != null && $scope.PartNo != undefined && $scope.PartNo != "") {
                        
                        $scope.source1 = $scope.source1 + "," + "Part No:" + $scope.PartNo;
                        
                    }
                    if ($scope.Manufacturer != null && $scope.Manufacturer != undefined && $scope.Manufacturer != "") {
                        $scope.source1 = $scope.source1 + "," + $scope.Manufacturer;
                     
                    }
                }
               
        }
      
        //  $scope.rows[$scope.tablerow1] = ({ Sequence: $scope.tablerow1 + 1, plant: $scope.ddlplant1, storage_Location: $scope.ddlstorage1, group: $scope.ddlgroup1, subGroup: $scope.ddlsubgroup1, source: $scope.source1,  hplant: planttitle, hstorage_Location: storagetitle, hgroup: grouptitle, hsubGroup: subgrouptitle, hsource: $scope.source1 });
        if ($scope.fileList[0] != null) {
            $scope.rows[$scope.tablerow1] = ({ Sequence: $scope.rows.length, plant: $scope.ddlplant1, storage_Location: $scope.ddlstorage1, group: $scope.ddlgroup1, subGroup: $scope.ddlsubgroup1, Materialtype: $scope.Materialtype, MaterialStrategicGroup: $scope.MaterialStrategicGroup, UnitPrice: $scope.UnitPrice, source: $scope.source1, hplant: planttitle, hstorage_Location: storagetitle, hgroup: grouptitle, hsubGroup: subgrouptitle, hBatch: $scope.Batch, hsource: $scope.source1, hmaterialtype: $scope.Materialtype, hMaterialStrategicGroup: MaterialStrategicGroup, hUnitPrice: $scope.UnitPrice, hAttachment: $scope.fileList[0].name, attachment: $scope.fileList[0].name, Noun: $scope.Noun, Modifier: $scope.Modifier, Characteristics: $scope.Characteristics, Item_Type: $scope.Type, PartNo: $scope.PartNo, Manufacturer: $scope.Manufacturer, Batch: $scope.Batch, UOM: $scope.UOM, hUOM: $scope.UOM });
        }
        else {
            $scope.rows[$scope.tablerow1] = ({ Sequence: $scope.rows.length, plant: $scope.ddlplant1, storage_Location: $scope.ddlstorage1, group: $scope.ddlgroup1, subGroup: $scope.ddlsubgroup1, Materialtype: $scope.Materialtype, MaterialStrategicGroup: $scope.MaterialStrategicGroup, UnitPrice: $scope.UnitPrice, source: $scope.source1, hplant: planttitle, hstorage_Location: storagetitle, hgroup: grouptitle, hsubGroup: subgrouptitle, hmaterialtype: $scope.Materialtype, hBatch: $scope.Batch, hMaterialStrategicGroup: MaterialStrategicGroup, hUnitPrice: $scope.UnitPrice, hsource: $scope.source1, hAttachment: "", attachment: "", Noun: $scope.Noun, Modifier: $scope.Modifier, Characteristics: $scope.Characteristics, Item_Type: $scope.Type, PartNo: $scope.PartNo, Manufacturer: $scope.Manufacturer, Batch: $scope.Batch, UOM: $scope.UOM, hUOM: $scope.UOM });
        }
       

        $scope.update_button = false;
        $scope.add_button = true;

        $scope.reset_reqform_multi();

    };

    // removerow(indexx)
    $scope.removerow = function (index) {
        $scope.reset_reqform_multi();
        $scope.add_button = true;
        $scope.update_button = false;
        if ($scope.rows.length > 1) {
            if ($window.confirm("Please confirm to remove row?")) {
                if ($scope.rows.length > 1) {
                    $scope.rows.length
                    $scope.rows.splice(index, 1);
                }
                var cunt = 1;
                angular.forEach($scope.rows, function (value, key) {
                    value.Sequence = cunt++;
                });
            }
            else {

            }
        }
        else {
            alert("You cant delete, better update this row");
        }
    };
   
    // update row 
    $scope.updaterow = function (index) {
       // if ($window.confirm("Please confirm to load Row to update?")) {
            $scope.add_button = false;
            $scope.update_button = true;
         
            $scope.Noun = $scope.rows[index].Noun;
            $scope.loadmodifier($scope.Noun)
            $scope.Modifier = $scope.rows[index].Modifier;
           
           //$scope.ChangeModifier();
            $scope.Characteristics = $scope.rows[index].Characteristics;
            $scope.tablerow1 = index;
            // alert($scope.rows[index].group);
            $scope.ddlplant1 = $scope.rows[index].plant;
            $scope.ddlgroup1 = $scope.rows[index].group;

          //  $scope.getsubgroupCode_Name1();
            $scope.getStoragecode_name1();

            $scope.ddlstorage1 = $scope.rows[index].storage_Location;
            $scope.ddlsubgroup1 = $scope.rows[index].subGroup;

            $scope.Materialtype = $scope.rows[index].Materialtype;
            $scope.Industrysector = $scope.rows[index].Industrysector;
        $scope.MaterialStrategicGroup = $scope.rows[index].MaterialStrategicGroup;
        $scope.UOM = $scope.rows[index].UOM;
            $scope.UnitPrice = $scope.rows[index].UnitPrice;

            $scope.Batch = $scope.rows[index].Batch;
            $scope.Type = $scope.rows[index].Item_Type;
           // if ($scope.Type == "OEM" || $scope.Type == "OPM") {
                $scope.ven = true;
                $scope.PartNo = $scope.rows[index].PartNo;
                $scope.Manufacturer = $scope.rows[index].Manufacturer;

           // }
            
        //  $scope.ddlapprover1 = $scope.rows[index].approver;
               
                if ($scope.rows[index].source.indexOf("   ") != -1) {

                   $scope.source1 = $scope.rows[index].source.split('   ')[0];
                    }
                    else {

                        $scope.source1 = $scope.rows[index].source;
                    }

               
            // $scope.reset_reqform_multi();

        //} else {

        //}
    };
    //Code Logic
    $scope.codelogic1 = '';
    $scope.GetCodeLogic = function () {
        $http({
            method: 'GET',
            url: '/Dictionary/Showdata'
        }).success(function (response) {
            $scope.codelogic1 = response.CODELOGIC;
            if (response.CODELOGIC === "Customized Code") {
                $scope.codeLogic = true;
                $scope.req_maincode = true;

            }
            else {
                $scope.codeLogic = false;
                $scope.req_maincode = false;
            }

        }).error(function (data, status, headers, config) {
            // alert("error");
        });
    }

    $scope.GetCodeLogic();

    // requesting bulk material items

    $scope.bulk_material_request = function () {
        $scope.show_loading_multiple = true;
        $timeout(function () { $scope.NotifiyRes = false; }, 5000);
        $scope.ngdis = true;
        var formvalues = new FormData();
        formvalues.append('Mul_request', angular.toJson($scope.rows));

        for (var i = 0; i < $scope.attachment.length; i++) {
            formvalues.append('files', $scope.attachment[i]);
        }
     

        $scope.cgBusyPromises = $http({
            url: "/MaterialRequest/bulk_material_request",
            method: "POST",
            headers: { "Content-Type": undefined },
            transformRequest: angular.identity,
            data: formvalues
        }).success(function (data) {
            if (data.success === false) {
                $scope.Res = data.errors;
                $scope.Notify = "alert-danger";
                $scope.NotifiyRes = true;
                $scope.ngdis = false;
                $scope.show_loading_multiple = false;
            }
            else {
                $scope.reset_reqform_multi();
                $scope.rows = [];
                $scope.Res = "Request sent successfully";
                  $scope.Notify = "alert-info";
                $scope.NotifiyRes = true;
                $scope.ngdis = false;
                $scope.show_loading_multiple = false;
                $scope.getApproved_Records();
            }

        }).error(function () {
            $scope.Res = "Error occured";
            $scope.Notify = "alert-danger";
            $scope.NotifiyRes = true;
            $scope.ngdis = false;
            $scope.show_loading_multiple = false;
        });
    };
    $scope.Req = {}
    $scope.checkdupApprove = function (Noun, Modifier, PartNo, Manufacturer) {
        var formData = new FormData();
        $scope.Req.Noun = $scope.Noun;
        $scope.Req.Modifier = $scope.Modifier;
        $scope.Req.PartNo = PartNo;
        $scope.Req.Manufacturer = Manufacturer;
        formData.append("dupchk", angular.toJson($scope.Req));

        formData.append("chars", angular.toJson($scope.Characteristics));
        $http({
            url: "/approver/checkApproveDuplicate",
            method: "POST",
            headers: { "Content-Type": undefined },
            transformRequest: angular.identity,
            data: formData
        }).success(function (response) {

            if (response == "") {
                alert("No dup found")
            }
            else {

                $scope.ApprovedupList = response;

                $('#divduplicate').attr('style', 'display: block');
            }

        }).error(function (data, status, headers, config) {

        });


    };
    $scope.closeData1 = function () {
        $scope.dis = false;
        $('#divduplicate').attr('style', 'display: none');
        $scope.ApprovedupList = null;
    };
    $scope.bulkupload_material_request = function () {
        $timeout(function () { $scope.NotifiyRes = false; }, 5000);
        $scope.ngdis = true;
        var formvalues = new FormData();
        formvalues.append('sResultbulk', angular.toJson($scope.sResultbulk));
        $scope.cgBusyPromises = $http({
            url: "/MaterialRequest/bulkupload_material_request",
            method: "POST",
            headers: { "Content-Type": undefined },
            transformRequest: angular.identity,
            data: formvalues
        }).success(function (data) {
            if (data === false) {
                $scope.Res = data.errors;
                $scope.Notify = "alert-danger";
                $scope.NotifiyRes = true;
                $scope.ngdis = false;
            }
            else if (data === true) {
                $scope.reset_reqform_multi();
                $scope.sResultbulk = [];
                $scope.Res = "Request sent successfully";
                $scope.Notify = "alert-info";
                $scope.NotifiyRes = true;
                $scope.ngdis = false;
            }
            else {
                $scope.Res = data;
                $scope.Notify = "alert-danger";
                $scope.NotifiyRes = true;
                $scope.ngdis = false;
            }

        }).error(function () {
            $scope.Res = "Error occured";
            $scope.Notify = "alert-danger";
            $scope.NotifiyRes = true;
            $scope.ngdis = false;
            // $scope.show_loading_multiple = false;
        });
    };

    $scope.reset_reqform_multi = function () {
        $scope.ddlplant1 = "";
        $scope.Storageoptions1 = [];
        $scope.ddlstorage1 = "";
        $scope.ddlgroup1 = "";
        $scope.SubGroupoptions1 = [];
        $scope.ddlsubgroup1 = "";
        $scope.source1 = "";
        $scope.Materialtype =null;
        $scope.Industrysector =null;
        $scope.MaterialStrategicGroup = null;
        $scope.UOM = null;
        $scope.UnitPrice = null;
        $scope.charlist = null;
        $scope.PartNo = null;
        $scope.Manufacturer = null;
        $scope.Batch = null;
        $scope.Type = null;
      //  $scope.ven = false;
       
        $scope.hidetb1 = true;
        $scope.hidetb2 = true;
        $scope.itemId = null;
        $scope.remark1 = "";
        $('.fileinput').fileinput('clear');

        $scope.rereq_btn = false;
        $scope.add_button = true;
        $scope.Noun = null;
       // $scope.Modifier = "";
        $scope.Modifier = null;
        $scope.Characteristics = null;
        $scope.s = true;
        $scope.t = true;;
        $scope.reqform_multi.$setPristine();
    };

    $scope.reset_reqform = function () {
        $scope.ddlplant = "";
        $scope.Storageoptions = [];
        $scope.ddlstorage = "";
        $scope.ddlgroup = "";
        $scope.SubGroupoptions = [];
        $scope.ddlsubgroup = "";
        $scope.source = "";
        //  $scope.ddlapprover = "";

        $scope.reqform.$setPristine();
    };


    //Rejected
    $scope.bindRejecteditems = function () {
        $http({
            method: 'GET',
            url: 'requestlog/getRejected_Records'
        }).success(function (result) {
            $scope.rows_rej = result;

            if (result.length > 0) {
                $scope.load_data_of_rejected(0);
            }
        });
    }
    $scope.bindRejecteditems();



    $scope.load_data_of_rejected = function (index) {
        // alert($scope.rows[index].requestId);
        var val = 0;
        //   alert(index);
        if ($scope.rows_rej.length > 0) {
            for (var res in $scope.rows_rej) {
                if (val === index) {
                    // alert("in");
                    $scope.rows_rej[val].itemStatus = "active";
                }
                else {
                    $scope.rows_rej[val].itemStatus = "inactive";
                }
                val = val + 1;
            }

            $http({
                method: 'GET',
                url: 'requestlog/getsingle_requested_record',
                params: { abcsony: $scope.rows_rej[index].itemId }
            }).success(function (result) {
                $scope.rej_visible = true;
                $scope.Req2 = {};
                $scope.Req2.itemId = result[0].itemId;
                $scope.Req2.requestId = result[0].requestId;
                $scope.Req2.plant = result[1].plant;
                $scope.Req2.storage_Location = result[1].storage_Location;
                $scope.Req2.group = result[1].group;
                $scope.Req2.subGroup = result[1].subGroup;
                $scope.Req2.requester = result[1].requester;
                $scope.Req2.source = result[0].source;
                $scope.Req2.requestedOn = result[0].requestedOn;
                $scope.Req2.approver = result[0].approver;
                $scope.Req2.reason_rejection = result[0].reason_rejection;
                $scope.Req2.Materialtype = result[0].Materialtype;
                $scope.Req2.UOM = result[0].UOM;
                $scope.Req2.Batch = result[0].Batch;
                $scope.Req2.Industrysector = result[1].Industrysector;
                $scope.Req2.MaterialStrategicGroup = result[1].MaterialStrategicGroup;
                $scope.Req2.UnitPrice = result[0].UnitPrice;
            });
        }
        else {
            $scope.rej_visible = false;
        }
    };

    $scope.DelRequest = function (Itemid) {

        if (confirm("Are you sure, delete this record?")) {

            $timeout(function () { $scope.NotifiyRes = false; }, 5000);

            $http({
                method: 'GET',
                url: '/MaterialRequest/DelRequest',
                params: { Itemid: Itemid }
            }).success(function (response) {
                if (response === true) {
                    $scope.Res = Itemid + " deleted";
                    $scope.Notify = "alert-info";
                    $scope.NotifiyRes = true;
                    $scope.bindRejecteditems();
                } else {
                    $scope.Res = Itemid + " delete failed";
                    $scope.Notify = "alert-danger";
                    $scope.NotifiyRes = true;

                }

            }).error(function (data, status, headers, config) {
                // alert("error");
            });
        }

    };

    $scope.clickToOpen = function (Itemcode) {
        //  alert(Itemcode);
        $scope.var = {};
        $http({
            method: 'GET',
            url: '/Search/GetItemDetail',
            params: { Itmcode: Itemcode }
        }).success(function (response) {
            if (response != '') {
                $scope.var = response;
                $scope.img = {};
                $http({
                    method: 'GET',
                    url: '/Search/GetImage?Noun=' + $scope.var.Noun + '&Modifier=' + $scope.var.Modifier
                }).success(function (response) {
                    if (response != '') {
                        $scope.img = response;

                    } else {
                        $scope.img = null;

                    }
                })

            } else {
                $scope.var = null;

            }

        }).error(function (data, status, headers, config) {
            // alert("error");
        });
        $scope.erp = {};
        $http({
            method: 'GET',
            url: '/Search/GetItemERP',
            params: { Itmcode: Itemcode }
        }).success(function (response) {
            // alert(angular.toJson(response));
            if (response != '') {
                $scope.erp = response;
            } else {
                $scope.var = null;

            }

        }).error(function (data, status, headers, config) {
            // alert("error");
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

    $scope.clickToremoverow = function (idx) {
        $scope.sResultbulk.splice(idx, 1);
    };
    $scope.clickToOpenBulkduplicates = function (src) {

      
        $scope.hidetb3 = false;
        $scope.sResultbulk_blktabl = {};
        //$scope.sResultbulk_blktabl = src;
        $http({
            method: 'GET',
            url: '/MaterialRequest/getpossibledup',
            params: { sKey: src.source }
        }).success(function (response) {
            
          
            if (response != null) {
                $scope.sResultbulk_blktabl = response;
                //alert(angular.toJson($scope.sResultbulk_blktabl.Percentage));
            } else {
                $scope.res = "Data not found";

            }

        })

       //alert(angular.toJson(src.table_blk));
        new jBox('Modal', {
            width: 550,
            height: 500,
            blockScroll: false,
            animation: 'zoomIn',
            draggable: 'title',
            closeButton: true,

            //width: 1200,
            //blockScroll: false,
            //animation: 'zoomIn',
            //draggable: false,
            //overlay: true,
            closeButton: true,
            content: jQuery('#cotentid123'),
            reposition: false,
            repositionOnOpen: false
        }).open();
    };

    $scope.getpossibledup = function () {
        $timeout(function () { $scope.NotifiyRes = false; }, 3000);
        if ($scope.source1 === "" || $scope.source1 == undefined) {
            $scope.Res = "Please enter value in the source text box to search"
            $scope.Notify = "alert-danger";
            $scope.NotifiyRes = true;
           // $timeout(function () { $rootScope.NotifiyRes = false; }, 3000);
        }
        else {
            $scope.search = true;
            $scope.load = false;
            //   $scope.source1 = " " + $scope.source1;
            $scope.sResult = {};
            $http({
                method: 'GET',
                url: '/MaterialRequest/getpossibledup',
                params: { sKey: $scope.source1 }
            }).success(function (response) {
                //  alert(angular.toJson(response));
                if (response != '') {
                    $scope.hidetb1 = false;
                    $scope.sResult = response;
                    $scope.Res = "Search results : " + response.length + " items."
                    $scope.Notify = "alert-info";
                    $scope.NotifiyRes = true;
                    $scope.search = false;
                    $scope.load = true;
                    new jBox('Modal', {
                        width: 800,
						height:600,
                        blockScroll: false,
                        animation: 'zoomIn',
                        draggable: false,
                        overlay: true,
                        closeButton: true,
                        content: jQuery('#cotentidnew'),
                        reposition: false,
                        repositionOnOpen: false
                    }).open();
                } else {
                    $scope.sResult = null;
                    $scope.Res = "No item found"
                    $scope.Notify = "alert-danger";
                    $scope.NotifiyRes = true;
                    $scope.search = false;
                    $scope.load = true;

                }

            }).error(function (data, status, headers, config) {
                // alert("error");
            });
        }
    }
    $scope.rereq_btn = false;
    $scope.editRequest = function (itemId) {
        
        $http({
            method: 'GET',
            url: 'requestlog/getsingle_requested_record',
            params: { abcsony: itemId }
        }).success(function (result) {
            $scope.rereq_btn = true;
            $scope.add_button = false;
            $scope.srcdisable = true;
          //  alert(angular.toJson(result));
            $scope.Noun = result[0].Noun;
            $scope.loadmodifier($scope.Noun);
            $scope.itemId = result[0].itemId;
           
            $scope.ddlplant1 = result[0].plant;
            $scope.getStoragecode_name1();
            $scope.ddlstorage1 = result[0].storage_Location;
            $scope.ddlgroup1 = result[0].group;
         //   $scope.getsubgroupCode_Name1();
            $scope.ddlsubgroup1 = result[0].subGroup;
            $scope.Batch = result[0].Batch;
            $scope.UOM = result[0].UOM;
            $scope.source1 = result[0].source;
            $scope.remark1 = result[0].reason_rejection;
            $scope.Materialtype = result[0].Materialtype;
            $scope.Industrysector = result[0].Industrysector;
            $scope.MaterialStrategicGroup = result[0].MaterialStrategicGroup;
           
            $scope.Modifier = result[0].Modifier;
            $scope.Characteristics = result[0].Characteristics;
            $scope.PartNo = result[0].PartNo;
            $scope.Manufacturer = result[0].Manufacturer;
            $scope.Type = result[0].Item_Type;
            $scope.UnitPrice = result[0].UnitPrice;
            $('#Sig').attr('class', 'active');
            $('#a1').attr('aria-expanded', 'true');

            $('#rej').attr('class', '');
            $('#a3').attr('aria-expanded', 'false');

            $('#clari').attr('class', '');
            $('#a4').attr('aria-expanded', 'false');

            $('#Single').attr('class', 'tab-pane active');
            $('#Rejected').attr('class', 'tab-pane');
            $('#Clarification').attr('class', 'tab-pane');


        });
    }

    //Clarification
    $scope.bindClarificationitems = function () {
        $http({
            method: 'GET',
            url: 'requestlog/getClarification_Records'
        }).success(function (result) {
            $scope.rows_clr = result;

            if (result.length > 0) {
                $scope.load_data_of_clarification(0);
            }
        });
    }
    $scope.bindClarificationitems();

    $scope.load_data_of_clarification = function (index) {
        // alert($scope.rows[index].requestId);
        var val = 0;
        //   alert(index);
        if ($scope.rows_clr.length > 0) {
            for (var res in $scope.rows_clr) {
                if (val === index) {
                    // alert("in");
                    $scope.rows_clr[val].itemStatus = "active";
                }
                else {
                    $scope.rows_clr[val].itemStatus = "inactive";
                }
                val = val + 1;
            }

            $http({
                method: 'GET',
                url: 'requestlog/getsingle_requested_record',
                params: { abcsony: $scope.rows_clr[index].itemId }
            }).success(function (result) {
                $scope.clr_visible = true;
                $scope.Req2 = {};
                $scope.Req2.itemId = result[0].itemId;
                $scope.Req2.requestId = result[0].requestId;
                $scope.Req2.plant = result[1].plant;
                $scope.Req2.storage_Location = result[1].storage_Location;
                $scope.Req2.group = result[1].group;
                $scope.Req2.subGroup = result[1].subGroup;
                $scope.Req2.requester = result[1].requester;
                $scope.Req2.source = result[0].source;
                $scope.Req2.requestedOn = result[0].requestedOn;
                $scope.Req2.approver = result[0].approver;
                $scope.Req2.reason_rejection = result[0].reason_rejection;
                $scope.Req2.Materialtype = result[0].Materialtype;
                $scope.Req2.Industrysector = result[1].Industrysector;
                $scope.Req2.MaterialStrategicGroup = result[1].MaterialStrategicGroup;
                $scope.Req2.Batch = result[0].Batch;
               
                $scope.Req2.UnitPrice = result[0].UnitPrice;
            });
        }
        else {
            $scope.clr_visible = false;
        }
    };

    // re-request

    $scope.ReRequest = function (reqform_multi) {
        if (reqform_multi != false) {
            var rows1 = [];
            $timeout(function () { $scope.NotifiyRes = false; }, 5000);
            var planttitle = $.grep($scope.Plantoptions1, function (plant1) {
                return plant1.Plantcode == $scope.ddlplant1;
            })[0].Plantname;

            var storagetitle = $.grep($scope.Storageoptions1, function (storage1) {
                return storage1.Code == $scope.ddlstorage1;
            })[0].Title;
            //var grouptitle = $.grep($scope.Groupoptions1, function (group1) {
            //    return group1.code == $scope.ddlgroup1;
            //})[0].title;
            //var subgrouptitle = $.grep($scope.SubGroupoptions1, function (subgroup1) {
            //    return subgroup1.code == $scope.ddlsubgroup1;
            //})[0].title;
            //var approvertitle = $.grep($scope.Approveroptions1, function (approver1) {
            //    return approver1.Userid == $scope.ddlapprover1;
            //})[0].UserName;




            $scope.attachment.push($scope.fileList[0]);
            if ($scope.fileList[0] != null) {
                rows1.push({ itemId: $scope.itemId, plant: $scope.ddlplant1, storage_Location: $scope.ddlstorage1, group: $scope.ddlgroup1, subGroup: $scope.ddlsubgroup1, Materialtype: $scope.Materialtype, Industrysector: $scope.Industrysector, MaterialStrategicGroup: $scope.MaterialStrategicGroup, source: $scope.source1, reason_rejection: $scope.remark1, attachment: $scope.fileList[0].name, Noun: $scope.Noun, Modifier: $scope.Modifier, Characteristics: $scope.Characteristics, PartNo: $scope.PartNo, Manufacturer: $scope.Manufacturer, Batch: $scope.Batch, UOM: $scope.UOM });
            }
            else {
                rows1.push({ itemId: $scope.itemId, plant: $scope.ddlplant1, storage_Location: $scope.ddlstorage1, group: $scope.ddlgroup1, subGroup: $scope.ddlsubgroup1, Materialtype: $scope.Materialtype, Industrysector: $scope.Industrysector, MaterialStrategicGroup: $scope.MaterialStrategicGroup, source: $scope.source1, reason_rejection: $scope.remark1, attachment: "", Noun: $scope.Noun, Modifier: $scope.Modifier, Characteristics: $scope.Characteristics, PartNo: $scope.PartNo, Manufacturer: $scope.Manufacturer, Batch: $scope.Batch, UOM: $scope.UOM });
            }


            var form_singlerequest = new FormData();
            form_singlerequest.append('Rerequest', angular.toJson(rows1));
            form_singlerequest.append('files', $scope.fileList[0]);


            $scope.cgBusyPromises = $http({
                method: 'POST',
                url: '/MaterialRequest/ReRequest',
                headers: { "Content-Type": undefined },
                transformRequest: angular.identity,
                data: form_singlerequest
                //?plant=' + plantname + '&storage=' + storagename + '&group=' + groupname + '&subgroup=' + subgroupname + '&approver=' + approvername + '&source=' + source_desc

            }).success(function (response) {
                if (response === false) {
                    $scope.Res = "Request failed";
                    $scope.Notify = "alert-danger";
                    $scope.NotifiyRes = true;
                    $scope.ngdis1 = false;
                    $scope.sResult = [];
                }
                else {

                    $scope.bindRejecteditems();
                    $scope.bindClarificationitems();

                    $scope.Res = "Request sent successfully";
                    $scope.Notify = "alert-info";
                    $scope.NotifiyRes = true;
                    $scope.ngdis1 = false;
                    $scope.sResult = [];
                    $scope.reset_reqform_multi();

                    $scope.rereq_btn = false;
                    $scope.add_button = true;
                    $scope.srcdisable = false;

                    $('.fileinput').fileinput('clear');
                }
            }).error(function (data) {

                $scope.Res = data.errors;
                $scope.Notify = "alert-danger";
                $scope.NotifiyRes = true;
                $scope.ngdis1 = false;
                $scope.sResult = [];
            });
        }
    };

    //approved
    $scope.rows_app = [];
    $scope.getApproved_Records = function () {
        $http({
            method: 'GET',
            url: 'requestlog/getApproved_Records'
        }).success(function (result) {
            $scope.rows_app = result;

            if (result.length > 0) {
                $scope.load_data_of_approved(0);
            }
        });
    }
    $scope.getApproved_Records();
    $scope.load_data_of_approved = function (index) {
        // alert($scope.rows[index].requestId);
        var val = 0;
        //   alert(index);
        if ($scope.rows_app.length > 0) {
            for (var res in $scope.rows_app) {
                if (val === index) {
                    // alert("in");
                    $scope.rows_app[val].Type = "active";
                }
                else {
                   $scope.rows_app[val].Type = "inactive";
                }
                val = val + 1;
            }

            $http({
                method: 'GET',
                url: 'requestlog/getsingle_requested_record',
                params: { abcsony: $scope.rows_app[index].itemId }
            }).success(function (result) {
                $scope.app_visible = true;
                $scope.Req1 = {};
                $scope.Req1.itemId = result[0].itemId;
                $scope.Req1.requestId = result[0].requestId;
                $scope.Req1.plant = result[1].plant;
                $scope.Req1.storage_Location = result[1].storage_Location;
                $scope.Req1.group = result[1].group;
                $scope.Req1.subGroup = result[1].subGroup;
                $scope.Req1.requester = result[1].requester;
                $scope.Req1.source = result[0].source;
                $scope.Req1.requestedOn = result[0].requestedOn;
                $scope.Req1.approver = result[0].approver;
                $scope.Req1.cataloguer = result[1].cataloguer;
                $scope.Req1.Materialtype = result[0].Materialtype;
                $scope.Req1.Industrysector = result[1].Industrysector;
                $scope.Req1.MaterialStrategicGroup = result[1].MaterialStrategicGroup;
                $scope.Req1.UOM = result[0].UOM;
                $scope.Req1.itemStatus = result[0].itemStatus;
                $scope.Req1.Batch = result[0].Batch;
                $scope.Req1.UnitPrice = result[0].UnitPrice;
            });

        }
        else {
            $scope.app_visible = false;
        }
    };

    $http({
        method: 'GET',
        url: '/Dictionary/GetNoun'
    }).success(function (response) {

        $scope.Nouns = response;

    }).error(function (data, status, headers, config) {
        alert("error");

    });

    $scope.s = true;
    $scope.t = true;
    $scope.ChangeModifier = function () {

        if ($scope.Modifier != null && $scope.Modifier != '') {
          
            $scope.cgBusyPromises = $http({
                method: 'GET',
                url: '/Dictionary/GetNounModifier',
                params: { Noun: $scope.Noun, Modifier: $scope.Modifier }
            }).success(function (response) {
                if (response != '') {
                   // $scope.NM1 = response.One_NounModifier;
                    $scope.Characteristics = response.ALL_NM_Attributes;


                }
                else $scope.Characteristics = null;

            }).error(function (data, status, headers, config) {
                // alert("error");

            });

            $http({
                method: 'GET',
                url: '/Dictionary/GetForamted',
                params: { Noun: $scope.Noun, Modifier: $scope.Modifier }
            }).success(function (response) {

                $scope.Type = response;
                $scope.ven = true;
               
                if ($scope.Type == "OPM" || $scope.Type == "OEM") {
                    $scope.ven = true;

                   
                }
                else {
                    $scope.ven = false;
                  
                }

            });
        }
        else {
            $scope.s = true;
            $scope.t = true;;
            // $scope.cat = null;
            $scope.Characteristics = null;
            //  $scope.equ = null;
        }
        //   $scope.getSimiliar();           

    };
    $scope.getUOMList = function () {
        $http.get('/Catalogue/getuomlist').success(function (response) {
            // alert('hi');
            $scope.uomList1 = response;
            //alert(angular.toJson($scope.uomList1))
        });
    }
    $scope.getUOMList();
    $scope.loadmodifier = function (noun) {
        if ($scope.Noun != null || $scope.Noun != undefined) {
            $scope.Noun = $scope.Noun.toUpperCase();
            // alert("mod");
            //alert(angular.toJson(noun));
            $http({
                method: 'GET',
                url: '/Dictionary/GetModifier',
                params: { Noun: noun }
            }).success(function (response) {

                $scope.Modifiers = response;

            }).error(function (data, status, headers, config) {

            });
        }


    }


    $scope.ClearItemss = function () {

        angular.forEach($scope.Characteristics, function (obj) {

            obj.Value = "";
        });

        $scope.LIST1 = null;
    }

    $scope.SelectCharater = function (Noun, Modifier, Attribute) {


        $http({
            method: 'GET',
            url: '/Catalogue/GetValues',
            params: { Noun: Noun, Modifier: Modifier, Attribute: Attribute }
        }).success(function (response) {
            $scope.Values = response;
        }).error(function (data, status, headers, config) {
            // alert("error");
        });


    };
    $scope.showuserMap = function (itmcode) {

        $http({
            method: 'GET',
            url: '/User/getItemstatusMap',
            params: { itmcde: itmcode }
        }).success(function (response) {
            $scope.itemstatusLst = response;

        }).error(function (data, status, headers, config) {
            // alert("error");
        });
    }
    $scope.Loadpop2 = function () {
        new jBox('Tooltip', {
            attach: '#showstatus1',
            //width: 400,
            //height: 500,                   
            closeButton: true,
            //animation: 'zoomIn',
            theme: 'TooltipBorder',
            trigger: 'click',
            width: 760,
            height: 250,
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
    }
    $scope.Loadpop3 = function () {
     //   alert("hai");
        new jBox('Tooltip', {
            attach: '#showstatus2',
            //width: 400,
            //height: 500,                   
            closeButton: true,
            //animation: 'zoomIn',
            theme: 'TooltipBorder',
            trigger: 'click',
            width: 760,
            height: 250,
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
    }
    $scope.Loadpop4 = function () {
        //   alert("hai");
        new jBox('Tooltip', {
            attach: '#showstatus3',
            //width: 400,
            //height: 500,                   
            closeButton: true,
            //animation: 'zoomIn',
            theme: 'TooltipBorder',
            trigger: 'click',
            width: 760,
            height: 250,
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
    }

    
});
reqcont.factory("AutoCompleteService", ["$http", function ($http) {
    return {
        search: function (term) {
            return $http({
                url: "/Dictionary/AutoCompleteNoun",
                params: { term: term },
                method: "GET"
            }).success(function (response) {
                return response.data;
            });
        }
    };
}]);
reqcont.filter('capitalize', function () {
    return function (input) {
        return (angular.isString(input) && input.length > 0) ? input.charAt(0).toUpperCase() + input.substr(1).toLowerCase() : input;
    }
});
reqcont.directive('capitalize', function () {
    return {
        require: 'ngModel',
        link: function (scope, element, attrs, modelCtrl) {
            var capitalize = function (inputValue) {
                if (inputValue == undefined) inputValue = '';
                var capitalized = inputValue.toUpperCase();
                if (capitalized !== inputValue) {
                    // see where the cursor is before the update so that we can set it back
                    var selection = element[0].selectionStart;
                    modelCtrl.$setViewValue(capitalized);
                    modelCtrl.$render();
                    // set back the cursor after rendering
                    element[0].selectionStart = selection;
                    element[0].selectionEnd = selection;
                }
                return capitalized;
            }
            modelCtrl.$parsers.push(capitalize);
            capitalize(scope[attrs.ngModel]); // capitalize initial value
        }
    };
});
//reqcont.directive('capitalize', function () {
//    return {
//        require: 'ngModel',
//        link: function (scope, element, attrs, modelCtrl) {
//            var capitalize = function (inputValue) {
//                if (inputValue == undefined) inputValue = '';
//                var capitalized = inputValue.capitalized;
//                if (capitalized !== inputValue) {
//                    // see where the cursor is before the update so that we can set it back
//                    var selection = element[0].selectionStart;
//                    modelCtrl.$setViewValue(capitalized);
//                    modelCtrl.$render();
//                    // set back the cursor after rendering
//                    element[0].selectionStart = selection;
//                    element[0].selectionEnd = selection;
//                }
//                return capitalized;
//            }
//            modelCtrl.$parsers.push(capitalize);
//            capitalize(scope[attrs.ngModel]); // capitalize initial value
//        }
//    };
//});

reqcont.directive("autoComplete", ["AutoCompleteService", function (AutoCompleteService) {
    return {
        restrict: "A",
        link: function (scope, elem, attr, ctrl) {
            elem.autocomplete({
                source: function (searchTerm, response) {

                    AutoCompleteService.search(searchTerm.term).success(function (autocompleteResults) {

                        response($.map(autocompleteResults, function (autocompleteResult) {
                            return {
                                label: autocompleteResult.Noun,
                                value: autocompleteResult
                            }
                        }))
                    });
                },
                minLength: 1,
                select: function (event, selectedItem, http) {
                    scope.Noun = selectedItem.item.value;

                    $.get("/Dictionary/GetModifier", { Noun: selectedItem.item.value }).success(function (response) {
                        scope.Modifiers = response;
                        scope.$apply();
                        event.preventDefault();
                    });

                }
            });

        }

    };
}]);
reqcont.factory("AutoCompleteService1", ["$http", function ($http) {
    return {
        search: function (term) {
            return $http({
                url: "/Catalogue/AutoCompleteVendor?term=" + term,
                method: "GET"
            }).success(function (response) {
                return response.data;
            });
        }
    };
}]);
reqcont.directive("autoComplete2", ["AutoCompleteService1", function (AutoCompleteService) {
    return {
        restrict: "A",
        link: function (scope, elem, attr, ctrl) {
            elem.autocomplete({
                source: function (searchTerm, response) {

                    AutoCompleteService.search(searchTerm.term).success(function (autocompleteResults) {

                        response($.map(autocompleteResults, function (autocompleteResult) {
                            return {
                                label: autocompleteResult.Name + (autocompleteResult.Name2 = autocompleteResult.Name2 == null ? '' : autocompleteResult.Name2) + (autocompleteResult.Name3 = autocompleteResult.Name3 == null ? '' : autocompleteResult.Name3) + (autocompleteResult.Name4 = autocompleteResult.Name4 == null ? '' : autocompleteResult.Name4) + (autocompleteResult.Acquiredby == null ? '' : ' (Acquired by ' + autocompleteResult.AcquiredCompanyName + ')'),
                                value: autocompleteResult
                            }
                        }))
                    });
                },
                minLength: 1,
                select: function (event, selectedItem, http) {
                    //if (selectedItem.item.value.AcquiredCompanyName == null) {
                    scope.Manufacturer = selectedItem.item.value.Name + (selectedItem.item.value.Name2 = selectedItem.item.value.Name2 == null ? '' : selectedItem.item.value.Name2) + (selectedItem.item.value.Name3 = selectedItem.item.value.Name3 == null ? '' : selectedItem.item.value.Name3) + (selectedItem.item.value.Name4 = selectedItem.item.value.Name4 == null ? '' : selectedItem.item.value.Name4);
                    //scope.rw.Code = selectedItem.item.value.Code;
                    // } else {

                    //  scope.rw.Name = selectedItem.item.value.AcquiredCompanyName;
                    //  scope.rw.Code = selectedItem.item.value.Acquiredby;
                    // }

                    //scope.uo.UOM = selectedItem.item.value.Unitname;
                    scope.$apply();
                    event.preventDefault();
                }
            });

        }

    };
}]);