(function () {

    'use strict';
    var controllerId = 'boardResultsController';
    angular.module('app').controller(controllerId, boardResultsController);
    boardResultsController.$inject = ['$routeParams', 'boardResultService', 'notificationService', '$location'];

    function boardResultsController($routeParams, boardResultService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.boardResults = [];
        vm.addBoardResult = addBoardResult;
        vm.updateBoardResult = updateBoardResult;
        vm.deleteBoardResult = deleteBoardResult;
        
        init();
        function init() {
            boardResultService.getBoardResults().then(function (data) {
                vm.boardResults = data.result;

                console.log(vm.boardResults);
                //vm.boardResult.resultPublishDate = convertDate(vm.boardResult.resultPublishDate);
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addBoardResult() {
            var url = "/board-result-create";
            location.path(url);
        }

        function updateBoardResult(boardResult) {
            var url = location.url('/board-result-modify/' + boardResult.boardResultId);
            location.path(url.$$url);
        }

        function deleteBoardResult(boardResult) {
            boardResultService.deleteBoardResult(boardResult.boardResultId).then(function (data) {
                init();
            });
        }
        function convertDate(date) {
            if (date != undefined && date != null) {
                var convertedDate = new Date(date);
                return convertedDate;

            }
        }
        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }

      
    }

})();
