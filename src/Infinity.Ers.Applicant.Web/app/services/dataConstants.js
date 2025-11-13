
(function () {
    "use strict";
    angular.module("app").constant("dataConstants", {
        CIRCULAR_URL: baseAPIUrl + 'api/admin/circulars/',
        APPLICANT_URL: baseAPIUrl + 'api/applicant/applicants/',
        EMPLOYMENT_URL: baseAPIUrl + 'api/applicant/employments/',
        EDUCATIONAL_QUALIFICATION_URL: baseAPIUrl + 'api/applicant/educational-qualifications/',
        MEMBERSHIP_URL: baseAPIUrl + 'api/applicant/memberships/',
        TRAINING_URL: baseAPIUrl + 'api/applicant/trainings/',
        APPLICATION_URL: baseAPIUrl + 'api/applicant/applications/',
        DASHBOARD_URL: baseAPIUrl + 'api/applicant/dashboards/',
        PAYMENT_URL: baseAPIUrl + 'api/applicant/payments/',
        FEEDBACK_URL: baseAPIUrl + 'api/applicant/feed-backs/'
    });

})();