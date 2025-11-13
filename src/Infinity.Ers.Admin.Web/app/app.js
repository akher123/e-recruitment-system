(function () {
    'use strict';

    var app = angular.module('app', [

        // Angular modules 
        'ngAnimate',
        'ngRoute',
        'ngSanitize',
        'ngResource',
        'ngCookies',
        'ui.router',
        'ui.bootstrap',
        'common',
        'angularFileUpload',
        'ngComboDatePicker',
        'angucomplete-alt',

        // 3rd Party Modules
        'common.services',
    ]);

    app.config(configure);

    configure.$inject = ['$httpProvider', '$compileProvider'];

    function configure($httpProvider, $compileProvider) {
        $httpProvider.defaults.useXDomain = true;
        $httpProvider.defaults.withCredentials = true;
        delete $httpProvider.defaults.headers.common["X-Requested-With"];

        $httpProvider.interceptors.push(function (appSettings, OidcManager) {
            return {
                'request': function (config) {

                    // if the access token has expired, we need to redirect to
                    // the login page.

                    if (OidcManager.OidcTokenManager().expired) {
                        OidcManager.OidcTokenManager().redirectForToken();
                    }

                    // if it's a request to the API, we need to provide the
                    // access token as bearer token.  
                    var mgr = OidcManager.OidcTokenManager();
                    //console.log($httpProvider.defaults.withCredentials);
                    // config.url = config.url.replace("{company}", mgr.profile.company_id);
                    if (config.url.indexOf(appSettings.scerpAPI) === 0 || config.url.indexOf(appSettings.IdentityServer) === 0 || config.url.indexOf(appSettings.identityServerAPI) === 0) {
                        config.headers.Authorization = 'Bearer ' + OidcManager.OidcTokenManager().access_token;

                    }

                    return config;
                }

            };
        });

    }

    app.run(['$route', '$rootScope', '$q', function ($route, $rootScope, $q) {
        $rootScope.$on('$routeChangeSuccess', function (event, current, previous) {
            if (current.$$route !== undefined) {
                $rootScope.title = current.$$route.title + ' | BPSC Admin Portal';
            } else {
                $rootScope.title = 'BPSC Admin Portal';
            }
        });
    }]);
})()