(function () {
    'use strict';
    angular.module('app').service('applicationService', ['dataConstants', 'apiHttpService', applicationService]);
    function applicationService(dataConstants, apiHttpService) {
        var service = {
            getCadreApplications: getCadreApplications,
            getNonCadreApplications: getNonCadreApplications,
            getNonCadreCircularDetail: getNonCadreCircularDetail,
            getNonCadreApplicationForm: getNonCadreApplicationForm,
            saveNonCadreApplication: saveNonCadreApplication,
            getCadreList: getCadreList,
            getChoiceList: getChoiceList,
            saveCadreApplication: saveCadreApplication,
            getNonCadreApplicationList: getNonCadreApplicationList,
            downloadNonCadreApplicationForm: downloadNonCadreApplicationForm,
            getCadreApplicationList: getCadreApplicationList,
            downloadCadreApplicationForm: downloadCadreApplicationForm,
            GetNonCadreAdmitCard: GetNonCadreAdmitCard,
            GetCadreAdmitCard: GetCadreAdmitCard,
            downloadNonCadreAdmitCard: downloadNonCadreAdmitCard,
            downloadCadreAdmitCard: downloadCadreAdmitCard,
            getDownlaodFileUrl: getDownlaodFileUrl,
            getSeatPlans: getSeatPlans,
            getCadreSeatPlans: getCadreSeatPlans,
            getActiveCirculars: getActiveCirculars,
            getNotEligeiblePost: getNotEligeiblePost
        };

        return service;
        function getCadreApplications() {
            var url = dataConstants.APPLICATION_URL + 'get-cadre-circulars';
            return apiHttpService.GET(url);
        }

        function getNonCadreApplications() {
            var url = dataConstants.APPLICATION_URL + 'get-non-cadre-circulars';
            return apiHttpService.GET(url);
        }


        function getNonCadreCircularDetail(circularId) {
            var url = dataConstants.APPLICATION_URL + 'get-non-cadre-circular-details?circularId=' + circularId;
            return apiHttpService.GET(url);
        }


        function getNonCadreApplicationForm(circularDetailId) {
            var url = dataConstants.APPLICATION_URL + 'get-non-cadre-application-form?circularDetailId=' + circularDetailId;
            return apiHttpService.GET(url);
        }


        function saveNonCadreApplication(data) {
            var url = dataConstants.APPLICATION_URL + 'save-non-cadre-application';
            return apiHttpService.POST(url, data);
        }

        function getCadreList(data) {
            var url = dataConstants.APPLICATION_URL + 'get-cadre-application?circularId=' + data;
            return apiHttpService.GET(url);
        }

        function getChoiceList(cadreTypeId, circularId) {
            var url = dataConstants.APPLICATION_URL + 'get-choice-list?cadreTypeId=' + cadreTypeId + "&circularId=" + circularId;
            return apiHttpService.GET(url);
        }

        function saveCadreApplication(data) {
            var url = dataConstants.APPLICATION_URL + 'save-cadre-application';
            return apiHttpService.POST(url, data);
        }

        function getNonCadreApplicationList() {
            var url = dataConstants.APPLICATION_URL + 'get-non-cadre-application-list';
            return apiHttpService.GET(url);
        }

        function downloadNonCadreApplicationForm(applicationId, circularDetailId) {
            return dataConstants.APPLICATION_URL + 'download-non-cadre-application-form?applicationId=' + applicationId + "&circularDetailId=" + circularDetailId;
        }

        function getCadreApplicationList() {
            var url = dataConstants.APPLICATION_URL + 'get-cadre-application-list';
            return apiHttpService.GET(url);
        }

        function downloadCadreApplicationForm(applicationId) {
            return dataConstants.APPLICATION_URL + 'download-cadre-application-form?applicationId=' + applicationId;
        }

        function GetNonCadreAdmitCard() {
            var url = dataConstants.APPLICATION_URL + 'get-non-cadre-admit-card';
            return apiHttpService.GET(url);
        }

        function GetCadreAdmitCard() {
            var url = dataConstants.APPLICATION_URL + 'get-cadre-admit-card';
            return apiHttpService.GET(url);
        }

        function downloadNonCadreAdmitCard(applicationId) {
            return dataConstants.APPLICATION_URL + 'download-non-cadre-admit-card?applicationId=' + applicationId;
        }

        function downloadCadreAdmitCard(applicationId) {
            return dataConstants.APPLICATION_URL + 'download-cadre-admit-card?applicationId=' + applicationId;
        }
        function getDownlaodFileUrl(fileName) {
            return dataConstants.APPLICATION_URL + 'download-file/' + fileName;
        }
        function getSeatPlans() {
            var url = dataConstants.APPLICATION_URL + 'get-seat-plans';
            return apiHttpService.GET(url);
        }
        function getCadreSeatPlans() {
            var url = dataConstants.APPLICATION_URL + 'get-cadre-seat-plans';
            return apiHttpService.GET(url);
        }
        function getActiveCirculars() {
            var url = dataConstants.CIRCULAR_URL + 'get-active-circulars';
            return apiHttpService.GET(url);
        }

        function getNotEligeiblePost(circularId) {
            var url = dataConstants.APPLICATION_URL + 'get-not-eligible-posts?circularId=' + circularId;
            return apiHttpService.GET(url);
        }
    }
})();