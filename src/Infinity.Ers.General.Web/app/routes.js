
(function () {
    'use strict';

    var app = angular.module('app');
    app.constant('routes', getRoutes());
    app.config(['$routeProvider', 'routes', routeConfigurator]);

    function routeConfigurator($routeProvider, routes) {

        routes.forEach(function (r) {
            setRoute(r.url, r.config);
        });
   
        $routeProvider.otherwise({ redirectTo: '/general-home' });
        function setRoute(url, definition) {
            definition.resolve = angular.extend(definition.resolve || {});
            $routeProvider.when(url, definition);
        }
    }

    function getRoutes() {

        return [

            //-------------Home-------
            {
                url: '/general-home',
                config: {
                    templateUrl: 'app/views/general-home/general-homes.html',
                    controller: 'generalHomesController',
                    controllerAs: 'vm',
                    title: 'Official Home Page'
                }
            },
            {
                url: '/notice-detials/:noticeSubGroupId',
                config: {
                    templateUrl: 'app/views/general-home/noticeDetails.html',
                    controller: 'noticeDetailsController',
                    controllerAs: 'vm',
                    title: 'Notice Details'
                }
            }
        ];
    }


})();
