(function () {
    'use strict';
    var controllerId = 'LeftSideBarNavigationController';
    angular
        .module('app')
        .controller(controllerId, ['$scope','OidcManager', 'moduleService', '$sce', '$route', 'routes', leftSideBarNavigation]);

    function leftSideBarNavigation($scope, OidcManager, moduleService, $sce, $route, routes) {
        var vm = this;
        vm.model = [];
        vm.isCurrent = isCurrent;
        vm.isChild = isChild;
        vm.menuChange = menuChange;
   
        if (!OidcManager.OidcTokenManager().expired) {
            init();
        }
   

        function init() {
            moduleService.getModuleFeaturs().then(function (data) {
                vm.model = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });

        }


        var a = 'something';

        function isCurrent(route) {
            if (!route.title || !$route.current || !$route.current.title) {
                return '';
            }

            var menu = route.title;
            return $route.current.title.substr(0, menu.length) === menu ? 'active' : '';
        }

        function isChild(route) {
            if (route.isChild) {
                return 'child';
            }

            return '';
        }

        function menuChange() {
            $('.user').parent().parent().parent().toggleClass("collaspe");
            $('.navbar-header').toggleClass("collL");
            $('.col-md-offset-2').toggleClass("bodyLeft");
        }

        // Sidebar height
        var screen_height = window.innerHeight;
        var height = screen_height - 74;
        var kk = $("#sidebar-wrapper").height(height);

    }

})();

