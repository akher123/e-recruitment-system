(function () {

    'use strict';

    var controllerId = 'boardsController';
    angular.module('app').controller(controllerId, boardsController);
    boardsController.$inject = ['$routeParams', 'boardService', 'notificationService', '$location'];

    function boardsController($routeParams, boardService, notificationService, location) {
        /* jshint validthis:true */
        var vm = this;
        vm.boards = [];
        vm.addBoard = addBoard;
        vm.updateBoard = updateBoard;
        vm.deleteBoard = deleteBoard;
        vm.pageChanged = pageChanged;
        vm.searchText = '';
        vm.onSearch = onSearch;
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
            boardService.getBoards(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.boards = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addBoard() {
            var url = "/board-create";
            location.path(url);
        }

        function updateBoard(board) {
            var url = location.url('/board-modify/' + board.boardId);
            location.path(url.$$url);
        }

        function deleteBoard(board) {
            boardService.deleteBoard(board.boardId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/boards');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
