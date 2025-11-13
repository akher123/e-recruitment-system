(function () {

    'use strict';

    var controllerId = 'applicantResultAddController';

    angular.module('app').controller(controllerId, applicantResultAddController);
    applicantResultAddController.$inject = ['$scope','$routeParams', 'applicantResultService', 'notificationService', '$location', 'OidcManager', 'FileUploader'];

    function applicantResultAddController($scope,
        routeParams, applicantResultService, notificationService, location, OidcManager, FileUploader) {
        var vm = this;
        vm.applicantResultId = 0;
        vm.title = 'Result Add';
        vm.applicantResult = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.applicantResultForm = {};
        vm.circulars = [];
        vm.circularDetails = [];
        vm.examTypes = [];
        vm.manager = OidcManager.OidcTokenManager();
        vm.fileModel = {};
        vm.getCircularDetailByCircular = getCircularDetailByCircular;
        if (routeParams.applicantResultId !== undefined && routeParams.applicantResultId !== '') {
            vm.applicantResultId = routeParams.applicantResultId;
            vm.saveButtonText = 'Update';
            vm.title = 'Result Update';
        }

        Init();
        function Init() {
            applicantResultService.getApplicantResult(vm.applicantResultId).then(function (data) {
                vm.applicantResult = data.result.applicantResult;
                vm.circulars = data.result.circulars;
                vm.circularDetails = data.result.circularDetails;
                vm.examTypes = data.result.examTypes;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.applicantResultId !== 0 && vm.applicantResultId !== '') {
                updateApplicantResult();
            } else {
                insertApplicantResult();
            }
        }

        function insertApplicantResult() {
            applicantResultService.saveApplicantResult(vm.applicantResult).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateApplicantResult() {
            applicantResultService.updateApplicantResult(vm.applicantResultId, vm.applicantResult).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }


        function getCircularDetailByCircular(circularId) {
            applicantResultService.getCircularDetailByCircular(circularId).then(function (data) {
                vm.circularDetails = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/applicant-results";
            location.path(url);
        }
        var uploader = $scope.uploader = new FileUploader({
            url: applicantResultService.uplaodFileUrl(),
            queueLimit: 1,
            withCredentials: true,
            queueLimit: 1,
            headers: {
                'Authorization': 'Bearer ' + vm.manager.access_token,
                'Access-Control-Allow-Credentials': true
            }
        });

        uploader.filters.push({
            name: 'fileFilter',
            fn: function (item) {
                var allowedExtensions = ['xlsx', 'xls'];
                var ext = item.name.split('.').pop(); //get the file extension
                return allowedExtensions.indexOf(ext) !== -1;
            }
        });
        uploader.filters.push({
            name: 'enforceMaxFileSize',
            fn: function (item) {
                return item.size <= 10485760000; // 1000 MiB to bytes
            }
        });


        uploader.onWhenAddingFileFailed = function (item /*{File|FileLikeObject}*/, filter, options) {

            if (filter.name === 'fileFilter') {
                notificationService.displayError('Only xlsx and xls file is allowed');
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
                vm.applicantResult.filePath = vm.fileModel.fileName;
                notificationService.displaySuccess('File uploaded successfully');
            }
        };

        console.info('uploader', uploader);


    }

})();
