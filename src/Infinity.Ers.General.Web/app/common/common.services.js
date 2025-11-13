(function () {
    "use strict";

    //window.baseAPIUrl = "http://103.48.16.114:8084/";//API URL
    //window.applicantWebUrl = "http://103.48.16.114:8082"

    window.baseAPIUrl = 'http://114.134.95.236:24111/';//API URL
    window.applicantWebUrl = "http://114.134.95.236:24127"
  

    var commonServie = angular.module("common.services", []);
    commonServie.constant("appSettings",
        {
            scerpAPI: window.baseAPIUrl,
          
        });


}());
