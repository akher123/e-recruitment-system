(function () {
    'use strict';
    var controllerId = 'circularDetailAddController';
    angular.module('app').controller(controllerId, circularDetailAddController);
    circularDetailAddController.$inject = ['$routeParams','circularService', '$scope','dataConstants', 'dateConstants', 'circularDetailService', 'notificationService', '$location'];

    function circularDetailAddController(routeParams, circularService, $scope, dataConstants, dateConstants, circularDetailService, notificationService, location) {
        var vm = this;
        vm.circularDetailId = 0;
        vm.title = 'Circular Post';
        vm.circularDetail = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.selected = {};
        vm.circular = {};
        vm.circularDetailForm = {};
        vm.remoteUrl = dataConstants.CIRCULAR_DETAIL_URL + 'filter-cadre-posts?searchStr=';
        if (routeParams.circularDetailId !== undefined && routeParams.circularDetailId !== '') {
            vm.circularDetailId = routeParams.circularDetailId;
            vm.saveButtonText = 'Update';
            vm.title = 'Circular Post Update';
        }
        if (routeParams.circularId !== undefined && routeParams.circularId !== '') {
            vm.circularId = routeParams.circularId;
        }
        Init();
        function Init() {
            circularDetailService.getCircularDetail(vm.circularDetailId, vm.circularId).then(function (data) {
                vm.circularDetail = data.result;
                var obj = { value: vm.circularDetail.postId, text: vm.circularDetail.post.postName + " [" + vm.circularDetail.post.postCode + "] " };
                changeInputValue(obj);
               // getCircular();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            vm.circularDetail.postId = vm.selected.originalObject.value;
            if (vm.circularDetailId !== 0) {
                updateCircularDetail();
            } else {
                insertCircularDetail();
            }
        }

        function insertCircularDetail() {
            circularDetailService.saveCircularDetail(vm.circularDetail).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function updateCircularDetail() {
            circularDetailService.updateCircularDetail(vm.circularDetailId, vm.circularDetail).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = location.url('/circular-details/' + vm.circularId);
            location.path(url.$$url);
        }

        function changeInputValue(obj) {
            $scope.$broadcast('angucomplete-alt:changeInput', 'postId', obj);
        }
        function getCircular() {
            circularService.getCircular(vm.circularId).then(function (data) {
                vm.circular = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
    }
})();
