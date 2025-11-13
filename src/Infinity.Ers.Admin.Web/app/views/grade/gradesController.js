(function () {

    'use strict';

    var controllerId = 'gradesController';
    angular.module('app').controller(controllerId, gradesController);
    gradesController.$inject = ['$routeParams', 'gradeService', 'notificationService', '$location'];

    function gradesController($routeParams, gradeService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.grades = [];
        vm.addGrade = addGrade;
        vm.updateGrade = updateGrade;
        vm.deleteGrade = deleteGrade;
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
			gradeService.getGrades(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.grades = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addGrade() {
            var url = "/grade-create";
            location.path(url);
        }

        function updateGrade(grade) {
            var url = location.url('/grade-modify/' + grade.gradeId);
            location.path(url.$$url);
        }

        function deleteGrade(grade) {
            gradeService.deleteGrade(grade.gradeId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/grades');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
