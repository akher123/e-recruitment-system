(function () {

    'use strict';

    var controllerId = 'examTypesController';
    angular.module('app').controller(controllerId, examTypesController);
    examTypesController.$inject = ['$routeParams', 'examTypeService', 'notificationService', '$location'];

    function examTypesController($routeParams, examTypeService, notificationService, location) {

        /* jshint validthis:true */
      var vm = this;
        vm.examTypes = [];
        vm.addExamType = addExamType;
        vm.updateExamType = updateExamType;
        vm.deleteExamType = deleteExamType;
        vm.pageChanged = pageChanged;
        vm.onSearch = onSearch;
        vm.searchText = "";
        vm.pageSize =10;
        vm.pageNumber = 1;
        vm.total = 0;

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps!= '') {
          vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
          vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q != null && location.search().q!= '') {
          vm.searchText = location.search().q;
        }
        init();
        function init() {
			examTypeService.getExamTypes(vm.pageSize, vm.pageNumber, vm.searchText ).then(function (data) {
            vm.examTypes = data.result;
            vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addExamType() {
            var url = "/exam-type-create";
            location.path(url);
        }

        function updateExamType(examType) {
            var url = location.url('/exam-type-modify/' + examType.examTypeId);
          location.path(url.$$url);
        }

		function deleteExamType(examType) {
			examTypeService.deleteExamType(examType.examTypeId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
          var url = location.url('/exam-types');
          location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
          vm.pageNumber = 1;
          pageChanged();
        }
    }

})();
