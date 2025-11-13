

(function () {

    'use strict';

    var controllerId = 'circularAddController';

    angular.module('app').controller(controllerId, circularAddController);
    circularAddController.$inject = ['$scope', '$routeParams', 'circularService', 'notificationService', '$location', 'OidcManager', 'FileUploader'];

    function circularAddController($scope,routeParams, circularService, notificationService, location, OidcManager, FileUploader) {
        var vm = this;
        vm.ministries = [];
        vm.manager = OidcManager.OidcTokenManager();
        vm.fileModel = {};
        vm.circularId = 0;
        vm.title = 'Cadre Circular Add';
        vm.circularVm = {};
       
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.isAllSelected = false;
        vm.circularForm = {};
        vm.toggaleCheck = toggaleCheck;
        if (routeParams.circularId !== undefined && routeParams.circularId !== '') {
          vm.circularId = routeParams.circularId;
          vm.saveButtonText = 'Update';
          vm.title = 'Cader Circular Update';
        }
        vm.dateOptions = {
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(),
            startingDay: 1,
            formatYear: 'yy'
        };

        Init();
        function Init() {
          circularService.getCircular(vm.circularId).then(function (data) {
              vm.circularVm = data.result;
              vm.ministries = data.result.ministries;
              vm.circularVm.circular.circularDate = convertDate(vm.circularVm.circular.circularDate);
              vm.circularVm.circular.validUptoDate = convertDate(vm.circularVm.circular.validUptoDate);
              vm.circularVm.circular.ageEstimationDate = convertDate(vm.circularVm.circular.ageEstimationDate);
                },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
          if (vm.circularId !== 0) {
                updateCircular();
            } else {
                insertCircular();
            }
        }

        function insertCircular() {
            circularService.saveCircular(vm.circularVm).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }

        function updateCircular() {
            circularService.updateCircular(vm.circularId, vm.circularVm).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/circulars";
            location.path(url);
        }
            function toggaleCheck() {
            angular.forEach(vm.circularVm.examinationCenters, function (item) {
                item.isActive = vm.isAllSelected;
                });
        }
            vm.optionToggled = function () {
                vm.isAllSelected = vm.circularVm.examinationCenters.every(function (itm) { return itm.isActive; })
            }

            vm.circularDateOptions = {
             dateDisabled: false,
            formatYear: 'yy',
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(),
            startingDay: 1
        };
        function circularDisabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 6);
        }
        vm.circularDateOpen = function () {
            vm.circularDatePopup.opened = true;
        };
        vm.circularDatePopup = {
            opened: false
        };

        vm.validUptoDateOptions = {
            dateDisabled: false,
            formatYear: 'yy',
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(),
            startingDay: 1
        };
        function validUptoDisabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 6);
        }
        vm.validUptoDateOpen = function () {
            vm.validUptoDatePopup.opened = true;
        };
        vm.validUptoDatePopup = {
            opened: false
        };



        vm.ageEstimationDateOptions = {
            dateDisabled: false,
            formatYear: 'yy',
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(),
            startingDay: 1
        };
        function ageEstimationDisabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 6);
        }
        vm.ageEstimationDateOpen = function () {
            vm.ageEstimationDatePopup.opened = true;
        };
        vm.ageEstimationDatePopup = {
            opened: false
        };

        function convertDate(date) {
            if (date != undefined && date != null) {
                return new Date(date);

            }
        }
     
        var uploader = $scope.uploader = new FileUploader({
            url: circularService.uplaodFileUrl(),
            queueLimit: 1,
            withCredentials: true,
            queueLimit: 1,
            headers: {
                'Authorization': 'Bearer ' + vm.manager.access_token,
                'Access-Control-Allow-Credentials': true
            }
        });

        // FILTERS

        uploader.filters.push({
            name: 'fileFilter',
            fn: function (item) {
                var type = '|' + item.type.slice(item.type.lastIndexOf('/') + 1) + '|';
                return '|pdf|'.indexOf(type) !== -1;
            }
        });
        uploader.filters.push({
            name: 'enforceMaxFileSize',
            fn: function (item) {
                return item.size <= 10485760000; // 10 MiB to bytes
            }
        });
    

        uploader.onWhenAddingFileFailed = function (item /*{File|FileLikeObject}*/, filter, options) {

            if (filter.name === 'fileFilter') {
                notificationService.displayError('Only pdf file is allowed');
            }

            if (filter.name === 'queueLimit') {
                notificationService.displayError('Only 1(one) file allowed to upload');
            }
            if (filter.name === 'enforceMaxFileSize') {
                notificationService.displayError('File size is ' + item.size + ' ' + 'byts');
            }
        };


        uploader.onCompleteItem = function (fileItem, response, status, headers) {
            if (response.isError) {
                notificationService.displayError(response.message);
                return;
            } else {
                vm.fileModel = response.result;
                vm.circularVm.circular.fileName = vm.fileModel.fileName;
                notificationService.displaySuccess('File uploaded successfully');
            }
        };
        console.info('uploader', uploader);
    }
})();
