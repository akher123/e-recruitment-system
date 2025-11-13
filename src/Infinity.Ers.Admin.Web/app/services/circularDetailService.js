(function () {
    'use strict';
    angular.module('app').service('circularDetailService', ['dataConstants', 'apiHttpService', circularDetailService]);

    function circularDetailService(dataConstants, apiHttpService) {
        var service = {
            getCircularDetails: getCircularDetails,
            getCircularDetail: getCircularDetail,
            getNonCadreCircularDetail: getNonCadreCircularDetail,
            saveCircularDetail: saveCircularDetail,
            updateCircularDetail: updateCircularDetail,
            saveNonCadreCircularDetail: saveNonCadreCircularDetail,
            updateNonCadreCircularDetail: updateNonCadreCircularDetail,
            deleteCircularDetail: deleteCircularDetail
        };

        return service;
        function getCircularDetails(circularId, ps, pn, qs) {
            var url = dataConstants.CIRCULAR_DETAIL_URL + 'get-circular-details?circularId=' + circularId + "&ps=" + ps + "&pn=" + pn+"&qs="+qs;
            return apiHttpService.GET(url);
        }

        function getCircularDetail(circularDetailId, circularId) {
            var url = dataConstants.CIRCULAR_DETAIL_URL + 'get-circular-detail?circularDetailId=' + circularDetailId + "&circularId=" + circularId;
            return apiHttpService.GET(url);
        }
        function getNonCadreCircularDetail(circularDetailId, circularId) {
            var url = dataConstants.CIRCULAR_DETAIL_URL + 'get-non-cadre-circular-detail?circularDetailId=' + circularDetailId + "&circularId=" + circularId;
            return apiHttpService.GET(url);
        }
        
        function saveCircularDetail(data) {
            var url = dataConstants.CIRCULAR_DETAIL_URL + 'save-circular-detail';
            return apiHttpService.POST(url, data);
        }

        function updateCircularDetail(circularDetailId, data) {
            var url = dataConstants.CIRCULAR_DETAIL_URL + 'update-circular-detail/' + circularDetailId;
            return apiHttpService.PUT(url, data);
        }
        function saveNonCadreCircularDetail(data) {
            var url = dataConstants.CIRCULAR_DETAIL_URL + 'save-non-cadre-circular-detail';
            return apiHttpService.POST(url, data);
        }

        function updateNonCadreCircularDetail(circularDetailId, data) {
            var url = dataConstants.CIRCULAR_DETAIL_URL + 'update-non-cadre-circular-detail/' + circularDetailId;
            return apiHttpService.PUT(url, data);
        }
        function deleteCircularDetail(circularDetailId) {
            var url = dataConstants.CIRCULAR_DETAIL_URL + 'delete-circular-detail/' + circularDetailId;
            return apiHttpService.DELETE(url);
        }


    }
})();