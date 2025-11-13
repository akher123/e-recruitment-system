(function () {
    'use strict';
    angular.module('app').service('boardService', ['dataConstants', 'apiHttpService', boardService]);

    function boardService(dataConstants, apiHttpService) {
        var service = {
            getBoards: getBoards,
            getBoard: getBoard,
            saveBoard: saveBoard,
            deleteBoard: deleteBoard,
            updateBoard: updateBoard
        };

        return service;
        function getBoards(pageSize, pageNumber, searchText) {
            var url = dataConstants.BOARD_URL + 'get-boards?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getBoard(boardId) {
            var url = dataConstants.BOARD_URL + 'get-board?boardId=' + boardId;
            return apiHttpService.GET(url);
        }

        function saveBoard(data) {
            var url = dataConstants.BOARD_URL + 'save-board';
            return apiHttpService.POST(url, data);
        }

        function deleteBoard(boardId) {
            var url = dataConstants.BOARD_URL + 'delete-board/' + boardId;
            return apiHttpService.DELETE(url);
        }
        function updateBoard(boardId, data) {
            var url = dataConstants.BOARD_URL + 'update-board/' + boardId;
            return apiHttpService.PUT(url, data);
        }

    }
})();