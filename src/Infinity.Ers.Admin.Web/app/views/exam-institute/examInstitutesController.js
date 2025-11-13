(function () {

    'use strict';
    var controllerId = 'examInstitutesController';
    angular.module('app').controller(controllerId, examInstitutesController);
    examInstitutesController.$inject = ['$routeParams', 'examInstituteService', 'notificationService', '$location'];

    function examInstitutesController($routeParams, examInstituteService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.examInstitutes = [];
        vm.addExamInstitute = addExamInstitute;
        vm.updateExamInstitute = updateExamInstitute;
        vm.deleteExamInstitute = deleteExamInstitute;
        vm.pageChanged = pageChanged;
        vm.searchText = "";
        vm.onSearch = search;
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps != '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
            vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q != null && location.search().q != '') {
            vm.searchText = location.search().q;
        }
    
        init();
        function init() {
            examInstituteService.getExamInstitutes(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.examInstitutes = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addExamInstitute() {
            var url = "/exam-institute-create";
            location.path(url);
        }

        function updateExamInstitute(examInstitute) {
            var url = location.url('/exam-institute-modify/' + examInstitute.examInstituteId);
            location.path(url.$$url);
        }

        function deleteExamInstitute(examInstitute) {
            examInstituteService.deleteExamInstitute(examInstitute.examInstituteId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/exam-institutes');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function search() {
            vm.pageNumber = 1;
            pageChanged();
        }

    }

})();
