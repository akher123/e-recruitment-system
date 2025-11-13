

(function () {

    'use strict';

    var controllerId = 'nonCadreCircularAddController';

    angular.module('app').controller(controllerId, nonCadreCircularAddController);
    nonCadreCircularAddController.$inject = ['$scope', '$routeParams', 'nonCadreCircularService', 'notificationService', '$location', 'OidcManager', 'FileUploader'];

    function nonCadreCircularAddController($scope,routeParams, circularService, notificationService, location, OidcManager, FileUploader) {
        var vm = this;
        vm.ministries = [];
        vm.manager = OidcManager.OidcTokenManager();
        vm.fileModel = {};
        vm.circularId = 0;
        vm.title = 'Non Cadre Circular Add';
        vm.circular = {};
       
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.circularForm = {};
    
        if (routeParams.circularId !== undefined && routeParams.circularId !== '') {
          vm.circularId = routeParams.circularId;
          vm.saveButtonText = 'Update';
          vm.title = 'Non Cadre Circular Update';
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
              vm.circular = data.result.circular;
              vm.ministries = data.result.ministries;
              vm.circular.circularDate = convertDate(vm.circular.circularDate);
              vm.circular.validUptoDate = convertDate(vm.circular.validUptoDate);
              vm.circular.ageEstimationDate = convertDate(vm.circular.ageEstimationDate);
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
          circularService.saveCircular(vm.circular).then(function (data) {
            close();
            },
            function (errorMessage) {
             notificationService.displayError(errorMessage.message);
                });
        }

        function updateCircular() {
          circularService.updateCircular(vm.circularId, vm.circular).then(function (data) {
            close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/non-cadre-circulars";
            location.path(url);
        }

        vm.circularDateOptions = {
            dateDisabled: circularDisabled,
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
            dateDisabled: validUptoDisabled,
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
            dateDisabled: ageEstimationDisabled,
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
                vm.circular.fileName = vm.fileModel.fileName;
                notificationService.displaySuccess('Picture uploaded successfully');
            }
        };

        console.info('uploader', uploader);

    }
})();
