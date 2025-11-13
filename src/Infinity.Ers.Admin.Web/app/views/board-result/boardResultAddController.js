(function () {

    'use strict';

    var controllerId = 'boardResultAddController';

    angular.module('app').controller(controllerId, boardResultAddController);
    boardResultAddController.$inject = ['$routeParams', 'dataConstants', 'boardResultService', 'notificationService', '$location'];

    function boardResultAddController(routeParams, bpscDataConstants, boardResultService, notificationService, location) {
        var vm = this;
        vm.boardResultId = 0;
        vm.boardResult = {};
        vm.examCategories = [];
        vm.examinations = [];
        vm.educationBoards = [];
        vm.passingYears = [];
        vm.courseDurations = [];
        vm.groups = [];
        vm.results = [];

        vm.title = 'Education Board Data Add';
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.boardResultForm = {};
        //--------------------------------------------------------------------------------------

        vm.dateOptions = {
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(),
            startingDay: 0,
            formatYear: 'yy'
        };

        function dateOfBirthDisabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 7);
        }

        vm.dateOfBirthPopUp = {
            opened: false
        };


        vm.dateOfBirthOpen = function () {
            vm.dateOfBirthPopUp.opened = true;
        };

        function convertDate(date) {
            if (date != undefined && date != null) {
                var convertedDate = new Date(date);
                return convertedDate;
            }
        }

        //----------------------------------------------------------------------------------------

        function resultPublishDateDisabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 6);
        }

        vm.resultPublishDatePopUp = {
            opened: false
        };

        vm.resultPublishDateOpen = function () {
            vm.resultPublishDatePopUp.opened = true;
        };

        if (routeParams.boardResultId !== undefined && routeParams.boardResultId !== '') {
            vm.boardResultId = routeParams.boardResultId;
            vm.saveButtonText = 'Update';
            vm.title = 'Education Board Data Update';
        }
        Init();
        function Init() {
            boardResultService.getBoardResult(vm.boardResultId).then(function (data) {
                vm.boardResult = data.result.boardResult;
                vm.boardResult.dateOfBirth = convertDate(vm.boardResult.dateOfBirth);
                vm.boardResult.resultPublishDate = convertDate(vm.boardResult.resultPublishDate);
                vm.examCategories = data.result.examCategories;
                vm.examinations = data.result.examinations;
                vm.educationBoards = data.result.educationBoards;
                vm.results = data.result.results;
                vm.groups = data.result.groups;
                vm.passingYears = data.result.passingYears;
                vm.courseDurations = data.result.courseDurations;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.boardResultId !== 0 && vm.boardResultId !== '') {
                updateBoardResult();
            } else {
                insertBoardResult();
            }
        }

        function insertBoardResult() {
            boardResultService.saveBoardResult(vm.boardResult).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateBoardResult() {
            boardResultService.updateBoardResult(vm.boardResultId, vm.boardResult).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/board-results";
            location.path(url);
        }
    }
})();
