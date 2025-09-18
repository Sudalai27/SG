var appcont = angular.module('ProsolApp', ['cgBusy']);






appcont.controller('app_controller',
    function ($scope, $window, $http, $timeout) {
        $scope.search = false;
        $scope.load = true;
        new jBox('Tooltip', {
            attach: '#showstatus',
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
        $scope.Loadpop = function () {
            new jBox('Tooltip', {
                attach: '#showstatus',
                //width: 400,
                //height: 500,                   
                closeButton: true,
                //animation: 'zoomIn',
                theme: 'TooltipBorder',
                trigger: 'click',
                width: 650,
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

        $scope.Loadpop1 = function () {
            new jBox('Tooltip', {
                attach: '#showstatus1',
                //width: 400,
                //height: 500,                   
                closeButton: true,
                //animation: 'zoomIn',
                theme: 'TooltipBorder',
                trigger: 'click',
                width: 600,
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
        }
        $scope.Loadpop2 = function () {
            new jBox('Tooltip', {
                attach: '#showstatus2',
                //width: 400,
                //height: 500,                   
                closeButton: true,
                //animation: 'zoomIn',
                theme: 'TooltipBorder',
                trigger: 'click',
                width: 600,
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
        }
        $scope.Downloadfile = function (itemId) {

            $window.open('/approver/Downloadfile?Itemcode=' + itemId);

        };
        $scope.showuserMap = function (itmcode) {
           
            $http({
                method: 'GET',
                url: '/User/getItemstatusMap',
                params :{itmcde: itmcode}
            }).success(function (response) {
                $scope.itemstatusLst = response;

            }).error(function (data, status, headers, config) {
                // alert("error");
            });



        }

        $scope.rows = [];
        $scope.rows_app = [];
        $scope.rows_rej = [];
        $scope.req_visible = false;

        $scope.cataloguerlist = [];

        $scope.cb_approve = true;
        $scope.cb_reject = false;
        $scope.rejecttxt_show = false;
        $scope.model_reject = "";
        $scope.chk_txt_validation = false;
        $scope.cata_valid = false;
        $scope.ngdis = false;



        $http({
            method: 'GET',
            url: 'approver/getRequested_Records'
        }).success(function (result) {

            //Grid load
            $scope.rows = result;

            //Form Load with first item
            $scope.load_data_to_approve(0);

        });

        $http({
            method: 'GET',
            url: 'approver/getApproved_Records'
        }).success(function (result) {
            $scope.rows_app = result;

            if (result.length > 0) {
                $scope.load_data_of_approved(0);
            }
        });

        $http({
            method: 'GET',
            url: 'approver/getRejected_Records'
        }).success(function (result) {
            $scope.rows_rej = result;

            if (result.length > 0) {
                $scope.load_data_of_rejected(0);
            }
        });

        $scope.uncheckreject = function (cb) {
            
            if ($scope.cb_reject == true && $scope.cb_approve == true) {
                $scope.cb_reject = false;
            }
            if ($scope.cb_approve == true) {
                $scope.model_reject = "";
                $scope.rejecttxt_show = false;
                $scope.cata_validtxt = false;
            }
            if ($scope.cb_approve == false) {
                $scope.cb_reject = true;
                $scope.model_reject = "";
                $scope.rejecttxt_show = true;
            }

        };

        $scope.chk_vali = function () {
            if ($scope.model_reject == "") {
                $scope.chk_txt_validation = true;
            }
            else {
                $scope.chk_txt_validation = false;
            }

        };

        $scope.clarify = function (cb) {           
          
                $scope.model_reject = "";
                $scope.rejecttxt_show = true;
               
           
        };

        $scope.load_data_pending = function () {
            $http({
                method: 'GET',
                url: 'approver/getRequested_Records'
            }).success(function (result) {
                $scope.rows = result;
                $scope.load_data_to_approve(0);
               
            });

            $http({
                method: 'GET',
                url: 'approver/getApproved_Records'
            }).success(function (result) {
                $scope.rows_app = result;

                if (result.length > 0) {
                    $scope.load_data_of_approved(0);
                }
            });

            $http({
                method: 'GET',
                url: 'approver/getRejected_Records'
            }).success(function (result) {
                $scope.rows_rej = result;

                if (result.length > 0) {
                    $scope.load_data_of_rejected(0);
                }
            });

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
       
        $scope.checkdupApprove = function () {
          
            var formData = new FormData();
            formData.append("dupchk", angular.toJson($scope.Req));

           formData.append("chars", angular.toJson($scope.Characteristics));
                    $http({
                        url: "/approver/checkApproveDuplicate",
                        method: "POST",
                        headers: { "Content-Type": undefined },
                        transformRequest: angular.identity,
                        data: formData
                    }).success(function (response) {
                       
                        if (response=="") {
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

        $scope.slcteditem = [];
        $scope.singlechk = function (Itemcode, indx) {
            if ($('#chk' + indx).is(':checked')) {
              
         //angular.forEach($scope.rows, function (lst) {
         //           if (lst.itemId == Itemcode) {
                      
                        $scope.slcteditem.push(Itemcode);
                      //  alert(angular.toJson($scope.slcteditem));
                   // }

               // });
                $scope.selected = $scope.slcteditem.length;
            }
            else {
                var index = $scope.slcteditem.indexOf(Itemcode);
                $scope.slcteditem.splice(index, 1);


            }

        }
        $scope.Approve_item = function () {           
          //  if ($scope.selected > 0)
           // {
                   if ($window.confirm("Do you want to approve item ?")) {

                    $timeout(function () { $scope.NotifiyRes = false; }, 5000);

                    //if ($scope.cb_approve == true)
                    //{
                    //    $scope.cata_valid = true;
                    //    $scope.cata_validtxt = false;
                    //}
                    //else
                   


                        
                    $scope.Req.itemStatus = 'approved';
          
                    $scope.Req.Characteristics = $scope.Characteristics;
                   
                    // $scope.Req.cataloguer = $scope.ddlcataloguer;
                     
                        var formData = new FormData();
                        formData.append('values', angular.toJson($scope.slcteditem));
                        formData.append('val', angular.toJson($scope.Req));
                        formData.append('sts', $scope.Req.itemStatus);

                        $scope.cgBusyPromises = $http({
                            method: 'POST',
                            url: '/approver/submit_approvalnew',
                            headers: { "Content-Type": undefined },
                            transformRequest: angular.identity,
                            data: formData
                        }).success(function (data) {
                     
                            if (data>0) {
                                // $scope.reset_reqform();
                                $scope.Res = data + " items approved successfully";
                                $scope.Notify = "alert-info";
                                $scope.NotifiyRes = true;
                                $scope.ngdis1 = false;
                                $scope.model_reject = "";
                                $scope.load_data_pending();
                                $scope.show_loading = false;
                            }
                            else
                            {
                                $scope.Res = "Please select atleast one item to approve";
                                $scope.Notify = "alert-danger";
                                $scope.NotifiyRes = true;
                                $scope.ngdis1 = false;
                                $scope.model_reject = "";
                                $scope.load_data_pending();
                                $scope.show_loading = false;
                            }
                     
                        }).error(function (data) {
                            $scope.Res = data;
                            $scope.Notify = "alert-danger";
                            $scope.NotifiyRes = true;
                            $scope.ngdis1 = false;
                            $scope.show_loading = false;
                        });
                   }
                 
                }
        $scope.Reject_item = function () {
            if ($scope.model_reject == undefined || $scope.model_reject == null || $scope.model_reject == "") {
                alert(angular.toJson("Please Provide Remarks for Reject"));
            } else {
                if ($window.confirm("Do you want to reject item ?")) {

                    $timeout(function () { $scope.NotifiyRes = false; }, 5000);

                    //if ($scope.cb_approve == true)
                    //{
                    //    $scope.cata_valid = true;
                    //    $scope.cata_validtxt = false;
                    //}
                    //else






                    $scope.Req.itemStatus = 'rejected';
                    $scope.Req.reason_rejection = $scope.model_reject;

                    var formData = new FormData();
                    formData.append('values', angular.toJson($scope.Req));

                    $scope.cgBusyPromises = $http({
                        method: 'POST',
                        url: '/approver/submit_approval',
                        headers: { "Content-Type": undefined },
                        transformRequest: angular.identity,
                        data: formData
                    }).success(function (data) {
                        //alert(data);
                        if (data === false) {
                            $scope.Res = data.errors;
                            $scope.Notify = "alert-danger";
                            $scope.NotifiyRes = true;
                            $scope.ngdis1 = false;
                            $scope.model_reject = "";
                            $scope.load_data_pending();
                            $scope.show_loading = false;
                        }

                        else {
                            $scope.Res = $scope.Req.itemId + " rejected successfully";
                            $scope.Notify = "alert-info";
                            $scope.NotifiyRes = true;
                            $scope.ngdis1 = false;
                            $scope.model_reject = "";
                            $scope.load_data_pending();
                            $scope.show_loading = false;

                        }
                    }).error(function (data) {
                        $scope.Res = "Request Failed";
                        $scope.Notify = "alert-info";
                        $scope.NotifiyRes = true;
                        $scope.ngdis1 = false;
                        $scope.show_loading = false;
                    });
                }
            }
              
          
            
                    }
                
            
        


        $scope.getcataloguernames_id = function () {
            $http({

                method: 'GET',
                url: 'approver/getcataloguernames_id'
            }).success(function (result) {
                $scope.cataloguerlist = result;
            })

        };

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
                    url: 'approver/getsingle_requested_record',
                    params :{abcsony: $scope.rows_rej[index].itemId}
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
                    $scope.Req2.attachment = result[0].attachment;
                    $scope.Req2.Materialtype = result[0].Materialtype;
                    $scope.Req2.Industrysector = result[1].Industrysector;
                    $scope.Req2.MaterialStrategicGroup = result[1].MaterialStrategicGroup;
                    $scope.Req2.Batch = result[0].Batch;
                    $scope.Req2.UOM = result[1].UOM;
                    $scope.Req2.UnitPrice = result[0].UnitPrice;
                    //$scope.Req2.Materialtype = result[0].Materialtype;
                    //$scope.Req2.Industrysector = result[0].Industrysector;
                    //$scope.Req2.MaterialStrategicGroup = result[0].MaterialStrategicGroup;
                    //$scope.Req2.UnitPrice = result[0].UnitPrice;
                });
            }
            else
            {
                $scope.rej_visible = false;
            }
        };

        $scope.load_data_of_approved = function (index) {
            // alert($scope.rows[index].requestId);
            var val = 0;
            //   alert(index);
            if ($scope.rows_app.length > 0) {
                for (var res in $scope.rows_app) {
                    if (val === index) {
                        // alert("in");
                        $scope.rows_app[val].itemStatus = "active";
                    }
                    else {
                        $scope.rows_app[val].itemStatus = "inactive";
                    }
                    val = val + 1;
                }

                $http({
                    method: 'GET',
                    url: 'approver/getsingle_requested_record',
                    params : {abcsony: $scope.rows_app[index].itemId}
                }).success(function (result) {
                    $scope.app_visible = true;
                    $scope.Req1 = {};
                    $scope.Req1.itemId = result[0].itemId;
                    //alert();
                    $scope.Req1.requestId = result[0].requestId;
                    $scope.Req1.plant = result[1].plant;
                    $scope.Req1.storage_Location = result[1].storage_Location;
                    $scope.Req1.group = result[1].group;
                    $scope.Req1.subGroup = result[1].subGroup;
                    $scope.Req1.requester = result[1].requester;
                    $scope.Req1.source = result[0].source;
                    $scope.Req1.requestedOn = result[0].requestedOn;
                    $scope.Req1.approver = result[0].approver;
                    $scope.Req1.Materialtype = result[0].Materialtype;
                    $scope.Req1.Industrysector = result[1].Industrysector;
                    $scope.Req1.MaterialStrategicGroup = result[1].MaterialStrategicGroup;
                    $scope.Req1.Batch = result[0].Batch;
                    $scope.Req1.UOM = result[0].UOM;
                    $scope.Req1.UnitPrice = result[0].UnitPrice;
                   // $scope.Req1.cataloguer = result[1].cataloguer;
                    $scope.Req1.attachment = result[0].attachment;
                  
                });

            }
            else
            {
                $scope.app_visible = false;
            }
        };
        $scope.ChangeModifier = function () {

            if ($scope.Req.Modifier != null && $scope.Req.Modifier != '') {

                $scope.cgBusyPromises = $http({
                    method: 'GET',
                    url: '/Dictionary/GetNounModifier',
                    params: { Noun: $scope.Req.Noun, Modifier: $scope.Req.Modifier }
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
                    params: { Noun: $scope.Req.Noun, Modifier: $scope.Req.Modifier }
                }).success(function (response) {

                    $scope.Req.Item_Type = response;
                    $scope.ven = true;

                    //if ($scope.Type == "OPM" || $scope.Type == "OEM") {
                    //    $scope.ven = true;


                    //}
                    //else {
                    //    $scope.ven = false;

                    //}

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
        $scope.getUOMList = function () {
            $http.get('/Catalogue/getuomlist').success(function (response) {
                // alert('hi');
                $scope.uomList1 = response;
                //alert(angular.toJson($scope.uomList1))
            });
        }
        $scope.getUOMList();
        $scope.loadmodifier = function (noun) {
          //  $scope.Req.Noun = $scope.Req.Noun.toUpperCase();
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
        $scope.getpossibledup = function () {
            $timeout(function () { $scope.NotifiyRes = false; }, 3000);
            if ($scope.Req.source === "" || $scope.Req.source == undefined) {
                $scope.Res = "Please enter value to search"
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
                    params: { sKey: $scope.Req.source }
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
                            height: 600,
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
        $scope.load_data_to_approve = function (index) {
            $scope.cb_approve = true;
            $scope.cb_reject = false;
            $scope.rejecttxt_show = false;
                
            $scope.cataloguerlist = [];
           // $scope.getcataloguernames_id();
            var val = 0;
            if ($scope.rows.length > 0) {
                for (var res in $scope.rows) {
                    if (val === index) {
                        $scope.rows[val].itemStatus = "active";
                    }
                    else {
                        $scope.rows[val].itemStatus = "inactive";
                    }
                    val = val + 1;
                }

                $http({
                    method: 'GET',
                    url: 'approver/getsingle_requested_record',
                    params:{abcsony:$scope.rows[index].itemId}
                }).success(function (result) {                 
                   // alert(angular.toJson(result));
                    $scope.Req = {};
                    $scope.Req.itemId = result[0].itemId;
                    $scope.Req.requestId = result[0].requestId;
                    $scope.Req.plant = result[1].plant + ' / ' + result[0].plant;
                     $scope.Req.storage_Location = result[1].storage_Location + ' / ' + result[0].storage_Location;
                   
                    $scope.Req.group = result[1].group;
                    $scope.Req.subGroup = result[1].subGroup;
                    $scope.Req.requester = result[1].requester;
                    $scope.Req.source = result[0].source;
                    $scope.Req.requestedOn = result[0].requestedOn;
                    $scope.Req.approver = result[0].approver;
                    $scope.Req.Batch = result[0].Batch;
                    $scope.Req.UOM = result[0].UOM;
                    if (result[0].Materialtype != null)
                    {
                        $scope.Req.Materialtype = result[0].Materialtype;
                    }
                        
                    else
                    {
                        $scope.Req.Materialtype=null
                    }
                    if (result[1].Industrysector != null || result[0].Industrysector != null) {
                        $scope.Req.Industrysector = result[1].Industrysector + ' / ' + result[0].Industrysector;
                    }

                    else {
                        $scope.Req.Industrysector = null
                    }
                    
                        $scope.Req.MaterialStrategicGroup = result[0].MaterialStrategicGroup;
                   
                          $scope.Req.UnitPrice = result[0].UnitPrice;
                    $scope.Req.attachment = result[0].attachment;
                    $scope.Req.Noun = result[0].Noun;
                //    $scope.loadmodifier($scope.Req.Noun)
                    $scope.Req.Modifier = result[0].Modifier;
                    $scope.Characteristics = result[0].Characteristics;
                    
                    $scope.Req.Item_Type = result[0].Item_Type;
                    $scope.Req.PartNo = result[0].PartNo;
                    $scope.Req.Manufacturer = result[0].Manufacturer;
                    $scope.req_visible = true;
                });
                //$scope.Req.Noun = null;
                //$scope.Req.Modifier = null;
                //$scope.Characteristics = null;
            }
            else
            {
                $scope.req_visible = false;
                $scope.Req = {};
                $scope.Req.itemId = "";
                $scope.Req.requestId = "";
                $scope.Req.plant = "";
                $scope.Req.storage_Location = "";
                $scope.Req.group = "";
                $scope.Req.subGroup = "";
                $scope.Req.requester = "";
                $scope.Req.source = "";
                $scope.Req.requestedOn = "";
                $scope.Req.approver = "";
                $scope.Req.Industrysector = "";
                $scope.Req.Industrysector = "";
                $scope.Req.MaterialStrategicGroup = "";
                $scope.Req.UnitPrice = "";
                $scope.Req.attachment = "";
            }
        };
        $scope.reverseSort = false;

        $scope.sortrequester = function (Column) {
            $scope.reverseSort = ("requester" == Column) ? !$scope.reverseSort : false;
            $scope.sortColumn = Column;


        }

        $scope.getSortClass = function (Column) {
            if ($scope.sortColumn == Column) {
                return $scope.reverseSort ? 'arrow-down' : 'arrow-up'
            }
            return '';
        }
    });
appcont.factory("AutoCompleteService", ["$http", function ($http) {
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
appcont.filter('capitalize', function () {
    return function (input) {
        return (angular.isString(input) && input.length > 0) ? input.charAt(0).toUpperCase() + input.substr(1).toLowerCase() : input;
    }
});
appcont.directive('capitalize', function () {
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
appcont.directive("autoComplete", ["AutoCompleteService", function (AutoCompleteService) {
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
                    scope.Req.Noun = selectedItem.item.value;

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
appcont.factory("AutoCompleteService1", ["$http", function ($http) {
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
appcont.directive("autoComplete2", ["AutoCompleteService1", function (AutoCompleteService) {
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
