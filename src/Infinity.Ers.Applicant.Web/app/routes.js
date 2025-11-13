(function () {
    'use strict';
    var app = angular.module('app');
    app.constant('routes', getRoutes());
    app.config(['$routeProvider', '$locationProvider', 'routes', routeConfigurator]);

    function routeConfigurator($routeProvider, $locationProvider, routes) {
        routes.forEach(function (r) {
            setRoute(r.url, r.config);
        });
       // $locationProvider.html5Mode(true);
        $routeProvider.otherwise({ redirectTo: '/dashboard' });
        function setRoute(url, definition) {
            definition.resolve = angular.extend(definition.resolve || {});
            $routeProvider.when(url, definition);
        }
    }
    function check(OidcManager, $location) {
        if (!OidcManager.OidcTokenManager().expired) {
            $location.path('/dashboard');

        } else {
            $location.path('/blankpage');
        }

    }

    function getRoutes() {
        return [
            {
                url: '/blankpage',
                config: {
                    template: '<p></p>',
                    title: 'e-Recruitment',
                }
            },
            {
                url: '/dashboard',
                config: {
                    templateUrl: 'app/views/dahboard/dashboards.html',
                    controller: 'dashboardsController',
                    controllerAs: 'vm',
                    title: 'Applicants DashBoard',
                    resolve: {
                        "check": check
                    }
                }

            },

            //-------------Personal Detail-------

            {
                url: '/applicants',
                config: {
                    templateUrl: 'app/views/applicant/applicants.html',
                    controller: 'applicantsController',
                    controllerAs: 'vm',
                    title: 'Personl Detail'
                }

            },
            {
                url: '/applicant-create',
                config: {
                    templateUrl: 'app/views/applicant/applicantAdd.html',
                    controller: 'applicantAddController',
                    controllerAs: 'vm',
                    title: 'Personl Detail'
                }

            },
            //-------------Upload-------
            {
                url: '/signatures',
                config: {
                    templateUrl: 'app/views/upload/upload-signature.html',
                    controller: 'signatureUploadController',
                    controllerAs: 'vm',
                    title: 'Upload Signature'
                }

            },
            {
                url: '/photographs',
                config: {
                    templateUrl: 'app/views/upload/upload-picture.html',
                    controller: 'pictureUploadController',
                    controllerAs: 'vm',
                    title: 'Upload Picture'
                }

            },




            //-------------Membership-------
            {
                url: '/memberships',
                config: {
                    templateUrl: 'app/views/membership/memberships.html',
                    controller: 'membershipsController',
                    controllerAs: 'vm',
                    title: "Applicant's membership"
                }
            }, {
                url: '/membership-create',
                config: {
                    templateUrl: 'app/views/membership/membershipAdd.html',
                    controller: 'membershipAddController',
                    controllerAs: 'vm',
                    title: "Applicant's membership"
                }
            },
            {
                url: "/membership-modify/:membershipId",
                config: {
                    templateUrl: "app/views/membership/membershipAdd.html",
                    controller: "membershipAddController",
                    controllerAs: "vm",
                    title: "Applicant's membership"
                }
            },
            //-------------Applicant's Employment-------
            {
                url: '/employments',
                config: {
                    templateUrl: 'app/views/employments/employments.html',
                    controller: 'employmentsController',
                    controllerAs: 'vm',
                    title: "Applicant's Employment"
                }
            }, {
                url: '/employment-create',
                config: {
                    templateUrl: 'app/views/employments/employmentAdd.html',
                    controller: 'employmentAddController',
                    controllerAs: 'vm',
                    title: "Applicant's Employment"
                }
            },
            {
                url: "/employment-modify/:employmentId",
                config: {
                    templateUrl: "app/views/employments/employmentAdd.html",
                    controller: "employmentAddController",
                    controllerAs: "vm",
                    title: "Applicant's Employment"
                }
            },
            //-------------Applicant's Educational-Qualifications-------
            {
                url: '/educational-qualifications',
                config: {
                    templateUrl: 'app/views/educational-qualification/educationalQualifications.html',
                    controller: 'educationalQualificationsController',
                    controllerAs: 'vm',
                    title: "Applicant's Educational-Qualification"
                }
            }, {
                url: '/educational-qualification-create',
                config: {
                    templateUrl: 'app/views/educational-qualification/educationalQualificationAdd.html',
                    controller: 'educationalQualificationAddController',
                    controllerAs: 'vm',
                    title: "Applicant's Educational-Qualification"
                }
            },
            {
                url: "/educational-qualification-modify/:educationQualificationId",
                config: {
                    templateUrl: "app/views/educational-qualification/educationalQualificationAdd.html",
                    controller: "educationalQualificationAddController",
                    controllerAs: "vm",
                    title: "Applicant's Educational-Qualification"
                }
            },
            //-------------Applicant's Membership-------
            {
                url: '/memberships',
                config: {
                    templateUrl: 'app/views/membership/memberships.html',
                    controller: 'membershipsController',
                    controllerAs: 'vm',
                    title: "Applicant's Membership Info"
                }
            }, {
                url: '/membership-create',
                config: {
                    templateUrl: 'app/views/membership/membershipAdd.html',
                    controller: 'membershipAddController',
                    controllerAs: 'vm',
                    title: "Applicant's Membership Info"
                }
            },
            {
                url: "/membership-modify/:membershipId",
                config: {
                    templateUrl: "app/views/membership/membershipAdd.html",
                    controller: "membershipAddController",
                    controllerAs: "vm",
                    title: "Applicant's Membership Info"
                }
            },

            //-------------Applicant's Training-------
            {
                url: '/trainings',
                config: {
                    templateUrl: 'app/views/training/trainings.html',
                    controller: 'trainingsController',
                    controllerAs: 'vm',
                    title: "Applicant's Training Info"
                }
            }, {
                url: '/training-create',
                config: {
                    templateUrl: 'app/views/training/trainingAdd.html',
                    controller: 'trainingAddController',
                    controllerAs: 'vm',
                    title: "Applicant's Training Info"
                }
            },
            {
                url: "/training-modify/:trainingId",
                config: {
                    templateUrl: "app/views/training/trainingAdd.html",
                    controller: "trainingAddController",
                    controllerAs: "vm",
                    title: "Applicant's Training Info"
                }
            },
            //-------------Applicant's Resume-------
            {
                url: '/view-resumes',
                config: {
                    templateUrl: 'app/views/resume/resume.html',
                    controller: 'resumesController',
                    controllerAs: 'vm',
                    title: "Applicant's Resume"
                }

            },

            //-------------Applications-------
            //-------------Cadre Applications-------
            {
                url: '/cadres',
                config: {
                    templateUrl: 'app/views/application/cadre/cadreApplications.html',
                    controller: 'cadreApplicationsController',
                    controllerAs: 'vm',
                    title: "Cadre Applications"
                }
            },

            {
                url: '/cadre-list/:circularId',
                config: {
                    templateUrl: 'app/views/application/cadre/cadreList.html',
                    controller: 'cadreListController',
                    controllerAs: 'vm',
                    title: "Cadre List"
                }

            },
            //-------------Non-Cadre Applications-------
            {
                url: '/non-cadres',
                config: {
                    templateUrl: 'app/views/application/nonCadre/nonCadreApplications.html',
                    controller: 'nonCadreApplicationsController',
                    controllerAs: 'vm',
                    title: "Cadre Applications"
                }

            },
            {
                url: '/non-cadre-circular-post/:circularId',
                config: {
                    templateUrl: 'app/views/application/nonCadre/nonCadreDetail.html',
                    controller: 'nonCadreCircularDetailsController',
                    controllerAs: 'vm',
                    title: "Circular Details"
                }

            },
            {
                url: '/non-cadre-application-form/:circularDetailId',
                config: {
                    templateUrl: 'app/views/application/nonCadre/nonCadreApplicationForm.html',
                    controller: 'nonCadreApplicationController',
                    controllerAs: 'vm',
                    title: "Non-Cadre Application Form"
                }

            },

            {
                url: '/non-cadre-application-list',
                config: {
                    templateUrl: 'app/views/application/application-form-download/nonCadreApplicationFormDownloads.html',
                    controller: 'nonCadreApplicationFormDownloadsController',
                    controllerAs: 'vm',
                    title: "Non-Cadre Application Form Download"
                }

            },
            {
                url: '/cadre-application-list',
                config: {
                    templateUrl: 'app/views/application/application-form-download/cadreApplicationFormDownloads.html',
                    controller: 'cadreApplicationFormDownloadsController',
                    controllerAs: 'vm',
                    title: "Cadre Application Form Download"
                }

            },

            //Non-Cadre Payment
            {
                url: '/non-cadre-payments',
                config: {
                    templateUrl: 'app/views/payment/non-cadre/nonCadrePayments.html',
                    controller: 'nonCadrePaymentsController',
                    controllerAs: 'vm',
                    title: "Non-cadre Payment"
                }

            },

            {
                url: '/non-cadre-payment-for-applicationId/:applicationId',
                config: {
                    templateUrl: 'app/views/payment/non-cadre/nonCadreApplicationPayments.html',
                    controller: 'nonCadreApplicationPaymentsController',
                    controllerAs: 'vm',
                    title: "Non-Cadre Application Payment"
                }

            },
            //Cadre Payment
            {
                url: '/cadre-payments',
                config: {
                    templateUrl: 'app/views/payment/cadre/cadrePayments.html',
                    controller: 'cadrePaymentsController',
                    controllerAs: 'vm',
                    title: "Cadre Payment"
                }
            },
            {
                url: '/cadre-payment-for-applicationId/:applicationId',
                config: {
                    templateUrl: 'app/views/payment/cadre/cadreApplicationPayments.html',
                    controller: 'cadreApplicationPaymentsController',
                    controllerAs: 'vm',
                    title: "Cadre Application Payment"
                }

            },
            //Admit Card
            {
                url: '/non-cadre-admit-card',
                config: {
                    templateUrl: 'app/views/admit-card/non-cadre/nonCadreAdmitCards.html',
                    controller: 'nonCadreAdmitCardsController',
                    controllerAs: 'vm',
                    title: "Non-Cadre Application Payment"
                }

            },
            {
                url: '/cadre-admit-card',
                config: {
                    templateUrl: 'app/views/admit-card/cadre/cadreAdmitCards.html',
                    controller: 'cadreAdmitCardsController',
                    controllerAs: 'vm',
                    title: "Cadre Application Payment"
                }

            },
            //Seat Plan
            {
                url: '/non-cadre-seat-plans',
                config: {
                    templateUrl: 'app/views/application/seat-plan/seatPlans.html',
                    controller: 'seatPlansController',
                    controllerAs: 'vm',
                    title: "Non-Cadre Seat Plan"
                }

            },
            {
                url: '/cadre-seat-plans',
                config: {
                    templateUrl: 'app/views/application/seat-plan/cadreSeatPlans.html',
                    controller: 'cadreSeatPlansController',
                    controllerAs: 'vm',
                    title: "Cadre Seat Plan"
                }

            },
            //-------------Result-------
            {
                url: '/non-cadre-results',
                config: {
                    templateUrl: 'app/views/result/results.html',
                    controller: 'resultsController',
                    controllerAs: 'vm',
                    title: "Cadre Result"
                }
            },
            {
                url: '/cadre-results',
                config: {
                    templateUrl: 'app/views/result/cadreResults.html',
                    controller: 'cadreResultsController',
                    controllerAs: 'vm',
                    title: "Cadre Result"
                }
            },
             //-------------Not-matching-circulars-------
            {
                url: '/not-matching-posts',
                config: {
                    templateUrl: 'app/views/active-circular/active-circulars.html',
                    controller: 'activeCircularsController',
                    controllerAs: 'vm',
                    title: "Active Circular List"
                }
            },
            //-------------Frequently asked question-------
            {
                url: '/faqs',
                config: {
                    templateUrl: 'app/views/faq/faqs.html',
                    controller: 'faqsController',
                    controllerAs: 'vm',
                    title: "FAQ"
                }
            },
            //-------------Feedback-------
            {
                url: '/feed-backs',
                config: {
                    templateUrl: 'app/views/feed-back/feedBacks.html',
                    controller: 'feedBacksController',
                    controllerAs: 'vm',
                    title: "Feedback"
                }
            },
        ];
    }
})();
