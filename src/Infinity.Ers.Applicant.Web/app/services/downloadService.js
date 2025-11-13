(function () {
    'use strict';
    angular.module('app').service('downloadService', ['$http', 'notificationService', downloadService]);

    function downloadService($http, notificationService) {
        var service = {
            downloadFile: downloadFile,
        };

        return service;

        function downloadFile(url) {
            $http({
                method: 'GET',
                url: url,
                responseType: 'arraybuffer'

            }).success(function (data, status, headers) {
                var disposition = headers('content-disposition');

                var filename = disposition.split(';')[1].trim().split('=')[1];
                filename = filename.replace('"', "");
                filename = filename.replace('pdf"', "pdf");
                var contentType = headers['content-type'];
                var linkElement = document.createElement('a');
                try {
                    var blob = new Blob([data], { type: contentType });
                    var url = window.URL.createObjectURL(blob);
                    linkElement.setAttribute('href', url);
                    linkElement.setAttribute("download", filename);
                    var clickEvent = new MouseEvent("click", {
                        "view": window,
                        "bubbles": true,
                        "cancelable": false
                    });
                    linkElement.dispatchEvent(clickEvent);
                } catch (ex) {
                    notificationService.displayError('Error on download file');
                }

            }).error(function (errorMessage) {
                notificationService.displayError('Error on download file');
            });
        }
    }
})();