	(function () {
		'use strict';
        angular.module('app').service('applicantResultService', ['dataConstants', 'apiHttpService', applicantResultService]);
        function applicantResultService(dataConstants, apiHttpService) {
			var service = {
                getApplicantResults: getApplicantResults,
                getApplicantResult: getApplicantResult,
                saveApplicantResult: saveApplicantResult,
				updateApplicantResult: updateApplicantResult,
                deleteApplicantResult: deleteApplicantResult,
                getCircularDetailByCircular: getCircularDetailByCircular,
                processOneApplicantResult: processOneApplicantResult,
                getTempApplicantResults: getTempApplicantResults,
                processFinalApplicantResult: processFinalApplicantResult,
                uplaodFileUrl: uplaodFileUrl
			};

			return service;
            function getApplicantResults(pageSize, pageNumber, searchString) {
                var url = dataConstants.APPLICANT_RESULT_URL + 'get-applicant-results?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchString;
               
                return apiHttpService.GET(url);
			}

            function getApplicantResult(applicantResultId) {
                var url = dataConstants.APPLICANT_RESULT_URL + 'get-applicant-result?applicantResultId=' + applicantResultId;
				return apiHttpService.GET(url);
			}

            function saveApplicantResult(data) {
                var url = dataConstants.APPLICANT_RESULT_URL + 'save-applicant-result';
				return apiHttpService.POST(url, data);
			}

            function updateApplicantResult(applicantResultId, data) {
                alert(applicantResultId);
                var url = dataConstants.APPLICANT_RESULT_URL + 'update-applicant-result/' + applicantResultId;
				return apiHttpService.PUT(url, data);
			}

            function deleteApplicantResult(applicantResultId) {
                var url = dataConstants.APPLICANT_RESULT_URL + 'delete-applicant-result/' + applicantResultId;
				return apiHttpService.DELETE(url);
            }

            function getCircularDetailByCircular(circularId) {
                var url = dataConstants.APPLICANT_RESULT_URL + 'get-circular-detail-select-models/' + circularId;
                return apiHttpService.GET(url);
            }
            function processOneApplicantResult(applicantResultId,data) {
        
                var url = dataConstants.APPLICANT_RESULT_URL + 'process-one-applicant-result/' + applicantResultId;
                return apiHttpService.PUT(url, data);
            }
            function processFinalApplicantResult(applicantResultId) {
                var url = dataConstants.APPLICANT_RESULT_URL + 'process-final-applicant-result/' + applicantResultId;
                return apiHttpService.PUT(url);
            }
            
            function getTempApplicantResults(applicantResultId) {
      
                var url = dataConstants.APPLICANT_RESULT_URL + 'get-temp-applicant-results?applicantResultId=' + applicantResultId;
                return apiHttpService.GET(url);
            }
            function uplaodFileUrl() {
                var url = dataConstants.Upload_FILE_URL + 'upload-result';
                return url;
            }
		}
	})();