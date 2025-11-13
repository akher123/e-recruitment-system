(function () {
    "use strict";

    //window.baseAPIUrl = "http://103.48.16.114:8084/";//API URL
    //window.identityServerUrl = "http://103.48.16.114:8083/core";
    //window.identityServerAPI = "http://103.48.16.114:8083/";
    //window.general_WebUrl = "http://103.48.16.114:8086"

    window.baseAPIUrl = 'http://114.134.95.236:24111/';//API URL
    window.identityServerUrl = "http://114.134.95.236:24116/core";
    window.identityServerAPI = "http://114.134.95.236:24116/";
    window.general_WebUrl = "http://114.134.95.236:24234"

    var commonServie = angular.module("common.services", []);

    commonServie.constant("appSettings",
        {
            scerpAPI: window.baseAPIUrl,
            IdentityServer: window.identityServerUrl,
            identityServerAPI: window.identityServerAPI
        });

    // oidc manager for dep injection
    commonServie.factory("OidcManager", function () {

        //// configure manager, including session management support
        var config = {
            authority: window.identityServerUrl,
            client_id: "applicant-ers-api-client",
            redirect_uri: window.location.protocol + "//" + window.location.host + "/callback.html",
            post_logout_redirect_uri: window.general_WebUrl + "/index.html",
            // these two will be done dynamically from the buttons clicked, but are
            // needed if you want to use the silent_renew
            response_type: "id_token token",
            scope: "openid profile applicant-ers-api-scope infinity-ers-identity-api-scope roles all_claims",

            // silent renew will get a new access_token via an iframe 
            // just prior to the old access_token expiring (60 seconds prior)
            silent_redirect_uri: window.location.protocol + "//" + window.location.host + "/silent-renew.html",
            automaticSilentRenew: true,
            silent_renew: true,

        };

        var manager = new OidcTokenManager(config);

        return {
            OidcTokenManager: function () {
                return manager;
            }
        };
    });

}());
