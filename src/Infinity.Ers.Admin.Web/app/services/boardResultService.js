(function () {
    'use strict';
    angular.module('app').service('boardResultService', ['dataConstants', 'apiHttpService', boardResultService]);

    function boardResultService(dataConstants, apiHttpService) {
        var service = {
            getBoardResults: getBoardResults,
            getBoardResult: getBoardResult,
            saveBoardResult: saveBoardResult,
            updateBoardResult: updateBoardResult,
            deleteBoardResult: deleteBoardResult
        };

        return service;
        function getBoardResults(ps, pn, qs) {
            var url = dataConstants.BOARD_RESULT_URL + 'get-board-results';
            return apiHttpService.GET(url);
        }

        function getBoardResult(boardResultId) {
            var url = dataConstants.BOARD_RESULT_URL + 'get-board-result?boardResultId=' + boardResultId;
            return apiHttpService.GET(url);
        }

        function saveBoardResult(data) {
            var url = dataConstants.BOARD_RESULT_URL + 'save-board-result';
            return apiHttpService.POST(url, data);
        }

        function updateBoardResult(boardResultId, data) {
            var url = dataConstants.BOARD_RESULT_URL + 'update-board-result/' + boardResultId;
            return apiHttpService.PUT(url, data);
        }

        function deleteBoardResult(boardResultId) {
            var url = dataConstants.BOARD_RESULT_URL + 'delete-board-result/' + boardResultId;
            return apiHttpService.DELETE(url);
        }

      
     


    }
})();