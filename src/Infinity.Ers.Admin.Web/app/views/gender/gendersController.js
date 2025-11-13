(function () {

    'use strict';
    var controllerId = 'gendersController';
    angular.module('app').controller(controllerId, gendersController);
    gendersController.$inject = ['$routeParams', 'genderService', 'notificationService', '$location'];

    function gendersController($routeParams, genderService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.genders = [];
        vm.addGender = addGender;
        vm.updateGender = updateGender;
        vm.deleteGender = deleteGender;
        vm.pageChanged = pageChanged;
        vm.searchText = "";
        vm.onSearch = onSearch;
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;

        if (location.search().ps !== undefined && location.search().ps !== null && location.search().ps !== '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn !== null && location.search().pn !== '') {
            vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q !== null && location.search().q !== '') {
            vm.searchText = location.search().q;
        }
        init();
        function init() {
            genderService.getGenders(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.genders = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addGender() {
            var url = "/gender-create";
            location.path(url);
        }

        function updateGender(gender) {
            var url = location.url('/gender-modify/' + gender.genderId);
            location.path(url.$$url);
        }

        function deleteGender(gender) {
            genderService.deleteGender(gender.genderId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/genders');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
