(function () {
    'use strict';

    var controllerId = 'cadreTypesController';
    angular.module('app').controller(controllerId, cadreTypesController);
    cadreTypesController.$inject = ['$routeParams', 'cadreTypeService', 'notificationService', '$location'];

    function cadreTypesController($routeParams, cadreTypeService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.cadreTypes = [];
        vm.addCadreType = addCadreType;
        vm.updateCadreType = updateCadreType;
        vm.deleteCadreType = deleteCadreType;

        init();
        function init() {
            cadreTypeService.getCadreTypes().then(function (data) {
                vm.cadreTypes = data.result;
                console.log(data);
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addCadreType() {
            var url = "/cadre-type-create";
            location.path(url);
        }

        function updateCadreType(cadreType) {
            var url = location.url('/cadre-type-modify/' + cadreType.cadreTypeId);
            location.path(url.$$url);
        }

        function deleteCadreType(cadreType) {
            cadreTypeService.deleteCadreType(cadreType.cadreTypeId).then(function (data) {
                init();
            });
        }

    }

})();
