(function () {
    'use strict';
    var controllerId = 'nonCadreCircularDetailAddController';
    angular.module('app').controller(controllerId, nonCadreCircularDetailAddController);
    nonCadreCircularDetailAddController.$inject = ['$routeParams','circularService', '$scope','dataConstants', 'dateConstants', 'circularDetailService', 'notificationService', '$location'];

    function nonCadreCircularDetailAddController(routeParams, circularService, $scope, dataConstants, dateConstants, circularDetailService, notificationService, location) {
        var vm = this;
        vm.circularDetailId = 0;
        vm.title = 'Circular Post';
        vm.circularDetailVm = {};
        vm.isAllSelected = false;
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.toggaleCheck = toggaleCheck;
        vm.selected = {};
        vm.circular = {};
        vm.circularDetailForm = {};
        vm.remoteUrl = dataConstants.CIRCULAR_DETAIL_URL + 'filter-non-posts?searchStr=';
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
            circularDetailService.getNonCadreCircularDetail(vm.circularDetailId, vm.circularId).then(function (data) {
                vm.circularDetailVm = data.result;
                var obj = { value: vm.circularDetailVm.circularDetail.postId, text: vm.circularDetailVm.circularDetail.post.postName + " [" + vm.circularDetailVm.circularDetail.post.postCode + "] " };
                changeInputValue(obj);
               // getCircular();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            vm.circularDetailVm.circularDetail.postId = vm.selected.originalObject.value;
            if (vm.circularDetailId !== 0) {
                updateCircularDetail();
            } else {
                insertCircularDetail();
            }
        }

        function insertCircularDetail() {
            circularDetailService.saveNonCadreCircularDetail(vm.circularDetailVm).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function updateCircularDetail() {
            circularDetailService.updateNonCadreCircularDetail(vm.circularDetailId, vm.circularDetailVm).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = location.url('/non-cadre-circular-details/' + vm.circularId);
            location.path(url.$$url);
        }

        function changeInputValue(obj) {
            $scope.$broadcast('angucomplete-alt:changeInput', 'postId', obj);
        }
        function toggaleCheck() {
           
            angular.forEach(vm.circularDetailVm.examinationCenters, function (item) {
                item.isActive = vm.isAllSelected;
            });
        }
        vm.optionToggled = function () {
            vm.isAllSelected = vm.circularVm.examinationCenters.every(function (itm) { return itm.isActive; })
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
