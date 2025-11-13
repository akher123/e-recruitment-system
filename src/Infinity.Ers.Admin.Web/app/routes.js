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
                    title: 'BPSC Admin',
                }
            },
            {
                url: '/dashboard',
                config: {
                    templateUrl: 'app/views/dashboard/dashboards.html',
                    controller: 'dashboardsController',
                    controllerAs: 'vm',
                    title: 'Admins Dashbord',
                    resolve: {
                        "check": check
                    }
                }
            },
            {
                url: '/get-cadre-circular-detail-information/:circularId',
                config: {
                    templateUrl: 'app/views/dashboard/cadreDetails.html',
                    controller: 'cadreDetailsController',
                    controllerAs: 'vm',
                    title: 'Cadre Circular Details'
                }
            },

            {
                url: '/get-non-cadre-circular-detail-information/:circularDetailId',
                config: {
                    templateUrl: 'app/views/dashboard/nonCadreDetails.html',
                    controller: 'nonCadreDetailsController',
                    controllerAs: 'vm',
                    title: 'Non-Cadre Circular Details'
                }
            },
            //-------------Module-------
            {
                url: '/modules',
                config: {
                    templateUrl: 'app/views/module/modules.html',
                    controller: 'modulesController',
                    controllerAs: 'vm',
                    title: 'Module'
                }
            }, {
                url: '/module-create',
                config: {
                    templateUrl: 'app/views/module/moduleAdd.html',
                    controller: 'moduleAddController',
                    controllerAs: 'vm',
                    title: 'Module'
                }
            }, {
                url: "/module-modify/:moduleId",
                config: {
                    templateUrl: 'app/views/module/moduleAdd.html',
                    controller: 'moduleAddController',
                    controllerAs: 'vm',
                    title: 'Module'
                }
            },
            //-------------Features-------
            {
                url: '/features',
                config: {
                    templateUrl: 'app/views/feature/features.html',
                    controller: 'featuresController',
                    controllerAs: 'vm',
                    title: 'Feature'
                }
            }, {
                url: '/feature-create',
                config: {
                    templateUrl: 'app/views/feature/featureAdd.html',
                    controller: 'featureAddController',
                    controllerAs: 'vm',
                    title: 'Feature'
                }
            }, {
                url: "/feature-modify/:featureId",
                config: {
                    templateUrl: 'app/views/feature/featureAdd.html',
                    controller: 'featureAddController',
                    controllerAs: 'vm',
                    title: 'Feature'
                }
            },
            //------------------------Role----------------------------------
            {
                url: '/roles',
                config: {
                    templateUrl: 'app/views/role/roles.html',
                    controller: 'RolesController',
                    controllerAs: 'vm',
                    title: 'Role'
                }
            }, {
                url: '/role-create',
                config: {
                    templateUrl: 'app/views/role/roleAdd.html',
                    controller: 'RoleAddController',
                    controllerAs: 'vm',
                    title: 'Role'
                }
            }, {
                url: "/role-modify/:roleId",
                config: {
                    templateUrl: "app/views/role/roleAdd.html",
                    controller: "RoleAddController",
                    controllerAs: "vm",
                    title: "Role"
                }
            },
            {
                url: "/role-features/:roleId",
                config: {
                    templateUrl: "app/views/role-feature/roleFeatures.html",
                    controller: "roleFeaturesController",
                    controllerAs: "vm",
                    title: "Role"
                }
            },
            //----------------------------------------------------------
            {
                url: '/users',
                config: {
                    templateUrl: 'app/views/user/users.html',
                    controller: 'UsersController',
                    controllerAs: 'vm',
                    title: 'User'
                }
            }, {
                url: '/user-create',
                config: {
                    templateUrl: 'app/views/user/userAdd.html',
                    controller: 'UserAddController',
                    controllerAs: 'vm',
                    title: 'User'
                }
            },
            {
                url: "/user-modify/:userId",
                config: {
                    templateUrl: "app/views/user/userAdd.html",
                    controller: "UserAddController",
                    controllerAs: "vm",
                    title: "User"
                }
            },
            {
                url: "/user-roles/:userId",
                config: {
                    templateUrl: "app/views/user-role/userRoles.html",
                    controller: "UserRolesController",
                    controllerAs: "vm",
                    title: "User Role"
                }
            },


            //-------------Post Group-------
            {
                url: '/post-groups',
                config: {
                    templateUrl: 'app/views/post-group/postGroups.html',
                    controller: 'postGroupsController',
                    controllerAs: 'vm',
                    title: 'Post Group'
                }
            }, {
                url: '/post-group-create',
                config: {
                    templateUrl: 'app/views/post-group/postGroupAdd.html',
                    controller: 'postGroupAddController',
                    controllerAs: 'vm',
                    title: 'Post Group'
                }
            }, {
                url: "/post-group-modify/:postGroupId",
                config: {
                    templateUrl: 'app/views/post-group/postGroupAdd.html',
                    controller: 'postGroupAddController',
                    controllerAs: 'vm',
                    title: 'Post Group'
                }
            },
            //-------------Post Sub Group-------
            {
                url: '/post-sub-groups',
                config: {
                    templateUrl: 'app/views/post-sub-group/postSubGroups.html',
                    controller: 'postSubGroupsController',
                    controllerAs: 'vm',
                    title: 'Post Sub Group'
                }
            }, {
                url: '/post-sub-group-create',
                config: {
                    templateUrl: 'app/views/post-sub-group/postSubGroupAdd.html',
                    controller: 'postSubGroupAddController',
                    controllerAs: 'vm',
                    title: 'Post Sub Group'
                }
            }, {
                url: "/post-sub-group-modify/:postSubGroupId",
                config: {
                    templateUrl: 'app/views/post-sub-group/postSubGroupAdd.html',
                    controller: 'postSubGroupAddController',
                    controllerAs: 'vm',
                    title: 'Post Sub Group'
                }
            },

            //-------------Post Group-------
            {
                url: '/posts',
                config: {
                    templateUrl: 'app/views/post/posts.html',
                    controller: 'postsController',
                    controllerAs: 'vm',
                    title: 'Post'
                }
            }, {
                url: '/post-create',
                config: {
                    templateUrl: 'app/views/post/postAdd.html',
                    controller: 'postAddController',
                    controllerAs: 'vm',
                    title: 'Post'
                }
            }, {
                url: "/post-modify/:postId",
                config: {
                    templateUrl: 'app/views/post/postAdd.html',
                    controller: 'postAddController',
                    controllerAs: 'vm',
                    title: 'Post'
                }
            },
            //-------------Exam Type-------
            {
                url: '/exam-types',
                config: {
                    templateUrl: 'app/views/exam-type/examTypes.html',
                    controller: 'examTypesController',
                    controllerAs: 'vm',
                    title: 'Exam Type'
                }
            }, {
                url: '/exam-type-create',
                config: {
                    templateUrl: 'app/views/exam-type/examTypeAdd.html',
                    controller: 'examTypeAddController',
                    controllerAs: 'vm',
                    title: 'Exam Type'
                }
            }, {
                url: "/exam-type-modify/:examTypeId",
                config: {
                    templateUrl: 'app/views/exam-type/examTypeAdd.html',
                    controller: 'examTypeAddController',
                    controllerAs: 'vm',
                    title: 'ExamType'
                }
            },
            //-------------Examination Center -------
            {
                url: '/examination-centers',
                config: {
                    templateUrl: 'app/views/examination-center/examinationCenters.html',
                    controller: 'examinationCentersController',
                    controllerAs: 'vm',
                    title: 'Examination Center'
                }
            }, {
                url: '/examination-center-create',
                config: {
                    templateUrl: 'app/views/examination-center/examinationCenterAdd.html',
                    controller: 'examinationCenterAddController',
                    controllerAs: 'vm',
                    title: 'Examination Center'
                }
            }, {
                url: "/examination-center-modify/:examinationCenterId",
                config: {
                    templateUrl: 'app/views/examination-center/examinationCenterAdd.html',
                    controller: 'examinationCenterAddController',
                    controllerAs: 'vm',
                    title: 'Examination Center'
                }
            },

            //-------------Department-------
            {
                url: '/departments',
                config: {
                    templateUrl: 'app/views/department/departments.html',
                    controller: 'departmentsController',
                    controllerAs: 'vm',
                    title: 'Department'
                }
            }, {
                url: '/department-create',
                config: {
                    templateUrl: 'app/views/department/departmentAdd.html',
                    controller: 'departmentAddController',
                    controllerAs: 'vm',
                    title: 'Department'
                }
            }, {
                url: "/department-modify/:departmentId",
                config: {
                    templateUrl: 'app/views/department/departmentAdd.html',
                    controller: 'departmentAddController',
                    controllerAs: 'vm',
                    title: 'Department'
                }
            },
            //-------------Circular-------
            {
                url: '/circulars',
                config: {
                    templateUrl: 'app/views/circular/circulars.html',
                    controller: 'circularsController',
                    controllerAs: 'vm',
                    title: 'Circular'
                }
            }, {
                url: '/circular-create',
                config: {
                    templateUrl: 'app/views/circular/circularAdd.html',
                    controller: 'circularAddController',
                    controllerAs: 'vm',
                    title: 'Circular'
                }
            }, {
                url: "/circular-modify/:circularId",
                config: {
                    templateUrl: 'app/views/circular/circularAdd.html',
                    controller: 'circularAddController',
                    controllerAs: 'vm',
                    title: 'Circular'
                }
            },

            //-------------Circular Detail-------
            {
                url: '/circular-details/:circularId',
                config: {
                    templateUrl: 'app/views/circular-detail/circularDetails.html',
                    controller: 'circularDetailsController',
                    controllerAs: 'vm',
                    title: 'Circular Detail Post'
                }
            }, {
                url: '/circular-detail-create/:circularId',
                config: {
                    templateUrl: 'app/views/circular-detail/circularDetailAdd.html',
                    controller: 'circularDetailAddController',
                    controllerAs: 'vm',
                    title: 'Circular Detail'
                }
            },
            {
                url: "/circular-detail-modify/:circularDetailId/:circularId",
                config: {
                    templateUrl: 'app/views/circular-detail/circularDetailAdd.html',
                    controller: 'circularDetailAddController',
                    controllerAs: 'vm',
                    title: 'Circular Detail'
                }
            },

            //------------Non cadre-Circular-------
            {
                url: '/non-cadre-circulars',
                config: {
                    templateUrl: 'app/views/non-cadre-circular/circulars.html',
                    controller: 'nonCadreCircularsController',
                    controllerAs: 'vm',
                    title: 'Circular'
                }
            }, {
                url: '/non-cadre-circular-create',
                config: {
                    templateUrl: 'app/views/non-cadre-circular/circularAdd.html',
                    controller: 'nonCadreCircularAddController',
                    controllerAs: 'vm',
                    title: 'Circular'
                }
            }, {
                url: "/non-cadre-circular-modify/:circularId",
                config: {
                    templateUrl: 'app/views/non-cadre-circular/circularAdd.html',
                    controller: 'nonCadreCircularAddController',
                    controllerAs: 'vm',
                    title: 'Circular'
                }
            },
            //-----------Non Cadre--Circular Detail-------
            {
                url: '/non-cadre-circular-details/:circularId',
                config: {
                    templateUrl: 'app/views/non-cadre-circular-detail/circularDetails.html',
                    controller: 'nonCadreCircularDetailsController',
                    controllerAs: 'vm',
                    title: 'Non Cadre Circular Detail Post'
                }
            }, {
                url: '/non-cadre-circular-detail-create/:circularId',
                config: {
                    templateUrl: 'app/views/non-cadre-circular-detail/circularDetailAdd.html',
                    controller: 'nonCadreCircularDetailAddController',
                    controllerAs: 'vm',
                    title: 'Non Cadre Circular Detail'
                }
            },
            {
                url: "/non-cadre-circular-detail-modify/:circularDetailId/:circularId",
                config: {
                    templateUrl: 'app/views/non-cadre-circular-detail/circularDetailAdd.html',
                    controller: 'nonCadreCircularDetailAddController',
                    controllerAs: 'vm',
                    title: 'Non Cadre Circular Detail'
                }
            },
            //-------------Designation-------
            {
                url: '/designations',
                config: {
                    templateUrl: 'app/views/designation/designations.html',
                    controller: 'designationsController',
                    controllerAs: 'vm',
                    title: 'Designation'
                }
            },
            {
                url: '/designation-create',
                config: {
                    templateUrl: 'app/views/designation/designationAdd.html',
                    controller: 'designationAddController',
                    controllerAs: 'vm',
                    title: 'Designation'
                }
            },
            {
                url: "/designation-modify/:designationId",
                config: {
                    templateUrl: 'app/views/designation/designationAdd.html',
                    controller: 'designationAddController',
                    controllerAs: 'vm',
                    title: 'Designation'
                }
            },
            //-------------Board-------
            {
                url: '/boards',
                config: {
                    templateUrl: 'app/views/board/boards.html',
                    controller: 'boardsController',
                    controllerAs: 'vm',
                    title: 'Board'
                }
            },
            {
                url: '/board-create',
                config: {
                    templateUrl: 'app/views/board/boardAdd.html',
                    controller: 'boardAddController',
                    controllerAs: 'vm',
                    title: 'Board'
                }
            },
            {
                url: "/board-modify/:boardId",
                config: {
                    templateUrl: 'app/views/board/boardAdd.html',
                    controller: 'boardAddController',
                    controllerAs: 'vm',
                    title: 'Board'
                }
            },
            //-------------Divission-------
            {
                url: '/divissions',
                config: {
                    templateUrl: 'app/views/divission/divissions.html',
                    controller: 'divissionsController',
                    controllerAs: 'vm',
                    title: 'Divission'
                }
            }, {
                url: '/divission-create',
                config: {
                    templateUrl: 'app/views/divission/divissionAdd.html',
                    controller: 'divissionAddController',
                    controllerAs: 'vm',
                    title: 'Divission'
                }
            }, {
                url: "/divission-modify/:divissionId",
                config: {
                    templateUrl: 'app/views/divission/divissionAdd.html',
                    controller: 'divissionAddController',
                    controllerAs: 'vm',
                    title: 'Divission'
                }
            },
            //-------------District-------
            {
                url: '/districts',
                config: {
                    templateUrl: 'app/views/district/districts.html',
                    controller: 'districtsController',
                    controllerAs: 'vm',
                    title: 'District'
                }
            }, {
                url: '/district-create',
                config: {
                    templateUrl: 'app/views/district/districtAdd.html',
                    controller: 'districtAddController',
                    controllerAs: 'vm',
                    title: 'Divission'
                }
            }, {
                url: "/district-modify/:districtId",
                config: {
                    templateUrl: 'app/views/district/districtAdd.html',
                    controller: 'districtAddController',
                    controllerAs: 'vm',
                    title: 'District'
                }
            },
            //-------------Gender-------
            {
                url: '/genders',
                config: {
                    templateUrl: 'app/views/gender/genders.html',
                    controller: 'gendersController',
                    controllerAs: 'vm',
                    title: 'Gender'
                }
            },
            {
                url: '/gender-create',
                config: {
                    templateUrl: 'app/views/gender/genderAdd.html',
                    controller: 'genderAddController',
                    controllerAs: 'vm',
                    title: 'Gender'
                }
            },
            {
                url: "/gender-modify/:genderId",
                config: {
                    templateUrl: 'app/views/gender/genderAdd.html',
                    controller: 'genderAddController',
                    controllerAs: 'vm',
                    title: 'Gender'
                }
            },
            //------------Grade------------------
            {
                url: '/grades',
                config: {
                    templateUrl: 'app/views/grade/grades.html',
                    controller: 'gradesController',
                    controllerAs: 'vm',
                    title: 'Grade'
                }
            },
            {
                url: '/grade-create',
                config: {
                    templateUrl: 'app/views/grade/gradeAdd.html',
                    controller: 'gradeAddController',
                    controllerAs: 'vm',
                    title: 'Grade'
                }
            },
            {
                url: "/grade-modify/:gradeId",
                config: {
                    templateUrl: 'app/views/grade/gradeAdd.html',
                    controller: 'gradeAddController',
                    controllerAs: 'vm',
                    title: 'Grade'
                }
            },
            //-------------Employment Type-------
            {
                url: '/employment-types',
                config: {
                    templateUrl: 'app/views/employment-type/employmentTypes.html',
                    controller: 'employmentTypesController',
                    controllerAs: 'vm',
                    title: 'EmploymentType'
                }
            },
            {
                url: '/employment-type-create',
                config: {
                    templateUrl: 'app/views/employment-type/employmentTypeAdd.html',
                    controller: 'employmentTypeAddController',
                    controllerAs: 'vm',
                    title: 'EmploymentType'
                }
            },
            {
                url: "/employment-type-modify/:employmentTypeId",
                config: {
                    templateUrl: 'app/views/employment-type/employmentTypeAdd.html',
                    controller: 'employmentTypeAddController',
                    controllerAs: 'vm',
                    title: 'EmploymentType'
                }
            },

            //-------------Exam Category-------
            {
                url: '/exam-categories',
                config: {
                    templateUrl: 'app/views/exam-category/examCategories.html',
                    controller: 'examCategoriesController',
                    controllerAs: 'vm',
                    title: 'Exam Category'
                }
            },
            {
                url: '/exam-category-create',
                config: {
                    templateUrl: 'app/views/exam-category/examCategoryAdd.html',
                    controller: 'examCategoryAddController',
                    controllerAs: 'vm',
                    title: 'Exam Category'
                }
            },
            {
                url: "/exam-category-modify/:examCategoryId",
                config: {
                    templateUrl: 'app/views/exam-category/examCategoryAdd.html',
                    controller: 'examCategoryAddController',
                    controllerAs: 'vm',
                    title: 'Exam Category'
                }
            },

            //-------------Examination-------
            {
                url: '/examinations',
                config: {
                    templateUrl: 'app/views/examination/examinations.html',
                    controller: 'examinationsController',
                    controllerAs: 'vm',
                    title: 'Examination'
                }
            },
            {
                url: '/examination-create',
                config: {
                    templateUrl: 'app/views/examination/examinationAdd.html',
                    controller: 'examinationAddController',
                    controllerAs: 'vm',
                    title: 'Examination'
                }
            },
            {
                url: "/examination-modify/:examinationId",
                config: {
                    templateUrl: 'app/views/examination/examinationAdd.html',
                    controller: 'examinationAddController',
                    controllerAs: 'vm',
                    title: 'Examination'
                }
            },

            //-------------Upazilla-------
            {
                url: '/upazillas',
                config: {
                    templateUrl: 'app/views/upazilla/upazillas.html',
                    controller: 'upazillasController',
                    controllerAs: 'vm',
                    title: 'Upazilla'
                }
            }, {
                url: '/upazilla-create',
                config: {
                    templateUrl: 'app/views/upazilla/upazillaAdd.html',
                    controller: 'upazillaAddController',
                    controllerAs: 'vm',
                    title: 'Upazilla'
                }
            }, {
                url: "/upazilla-modify/:upazillaId",
                config: {
                    templateUrl: 'app/views/upazilla/upazillaAdd.html',
                    controller: 'upazillaAddController',
                    controllerAs: 'vm',
                    title: 'Upazilla'
                }
            },
            //-------------Ethnic Group-------
            {
                url: '/ethnic-groups',
                config: {
                    templateUrl: 'app/views/ethnic-group/ethnicGroups.html',
                    controller: 'ethnicGroupsController',
                    controllerAs: 'vm',
                    title: 'Ethnic Group'
                }
            },
            {
                url: '/ethnic-group-create',
                config: {
                    templateUrl: 'app/views/ethnic-group/ethnicGroupAdd.html',
                    controller: 'ethnicGroupAddController',
                    controllerAs: 'vm',
                    title: 'Ethnic Group'
                }
            },
            {
                url: "/ethnic-group-modify/:ethnicGroupId",
                config: {
                    templateUrl: 'app/views/ethnic-group/ethnicGroupAdd.html',
                    controller: 'ethnicGroupAddController',
                    controllerAs: 'vm',
                    title: 'Ethnic Group'
                }
            },
            //-------------Freedom Fighter-------
            {
                url: '/freedom-fighters',
                config: {
                    templateUrl: 'app/views/freedom-fighter/freedomFighters.html',
                    controller: 'freedomFightersController',
                    controllerAs: 'vm',
                    title: 'FreedomFighter'
                }
            },
            {
                url: '/freedom-fighter-create',
                config: {
                    templateUrl: 'app/views/freedom-fighter/freedomFighterAdd.html',
                    controller: 'freedomFighterAddController',
                    controllerAs: 'vm',
                    title: 'FreedomFighter'
                }
            },
            {
                url: "/freedom-fighter-modify/:freedomFighterId",
                config: {
                    templateUrl: 'app/views/freedom-fighter/freedomFighterAdd.html',
                    controller: 'freedomFighterAddController',
                    controllerAs: 'vm',
                    title: 'FreedomFighter'
                }
            },
            //-------------Subject-------
            {
                url: '/subjects',
                config: {
                    templateUrl: 'app/views/subject/subjects.html',
                    controller: 'subjectsController',
                    controllerAs: 'vm',
                    title: 'Subject'
                }
            },
            {
                url: '/subject-create',
                config: {
                    templateUrl: 'app/views/subject/subjectAdd.html',
                    controller: 'subjectAddController',
                    controllerAs: 'vm',
                    title: 'Subject'
                }
            },
            {
                url: "/subject-modify/:subjectId",
                config: {
                    templateUrl: 'app/views/subject/subjectAdd.html',
                    controller: 'subjectAddController',
                    controllerAs: 'vm',
                    title: 'Subject'
                }
            },
            //-------------Handicapped-------
            {
                url: '/handicappeds',
                config: {
                    templateUrl: 'app/views/handicapped/handicappeds.html',
                    controller: 'handicappedsController',
                    controllerAs: 'vm',
                    title: 'Handicapped'
                }
            },
            {
                url: '/handicapped-create',
                config: {
                    templateUrl: 'app/views/handicapped/handicappedAdd.html',
                    controller: 'handicappedAddController',
                    controllerAs: 'vm',
                    title: 'Handicapped'
                }
            },
            {
                url: "/handicapped-modify/:handicappedId",
                config: {
                    templateUrl: 'app/views/handicapped/handicappedAdd.html',
                    controller: 'handicappedAddController',
                    controllerAs: 'vm',
                    title: 'Handicapped'
                }
            },
            //-------------Post Subject-------
            {
                url: '/post-subjects/:postId',
                config: {
                    templateUrl: 'app/views/post-subject/postSubjects.html',
                    controller: 'postSubjectsController',
                    controllerAs: 'vm',
                    title: 'Post Subject'
                }
            },
            //-------------Blood Group-------
            {
                url: '/blood-groups',
                config: {
                    templateUrl: 'app/views/blood-group/bloodGroups.html',
                    controller: 'bloodGroupsController',
                    controllerAs: 'vm',
                    title: 'Blood Group'
                }
            },
            {
                url: '/blood-group-create',
                config: {
                    templateUrl: 'app/views/blood-group/bloodGroupAdd.html',
                    controller: 'bloodGroupAddController',
                    controllerAs: 'vm',
                    title: 'Blood Group'
                }
            },
            {
                url: "/blood-group-modify/:bloodGroupId",
                config: {
                    templateUrl: 'app/views/blood-group/bloodGroupAdd.html',
                    controller: 'bloodGroupAddController',
                    controllerAs: 'vm',
                    title: 'Blood Group'
                }
            },

            //-------------Religion-------
            {
                url: '/religions',
                config: {
                    templateUrl: 'app/views/religion/religions.html',
                    controller: 'religionsController',
                    controllerAs: 'vm',
                    title: 'Religion'
                }
            },
            {
                url: '/religion-create',
                config: {
                    templateUrl: 'app/views/religion/religionAdd.html',
                    controller: 'religionAddController',
                    controllerAs: 'vm',
                    title: 'Religion'
                }
            },
            {
                url: "/religion-modify/:religionId",
                config: {
                    templateUrl: 'app/views/religion/religionAdd.html',
                    controller: 'religionAddController',
                    controllerAs: 'vm',
                    title: 'Religion'
                }
            },

            //---------MaritalType--------

            {
                url: '/marital-types',
                config: {
                    templateUrl: 'app/views/marital-type/maritalTypes.html',
                    controller: 'maritalTypesController',
                    controllerAs: 'vm',
                    title: 'Marital Type'
                }
            },
            {
                url: '/marital-type-create',
                config: {
                    templateUrl: 'app/views/marital-type/maritalTypeAdd.html',
                    controller: 'maritalTypeAddController',
                    controllerAs: 'vm',
                    title: 'Marital Type'
                }
            },
            {
                url: '/marital-type-modify/:maritalTypeId',
                config: {
                    templateUrl: 'app/views/marital-type/maritalTypeAdd.html',
                    controller: 'maritalTypeAddController',
                    controllerAs: 'vm',
                    title: 'MaritalType'
                }
            },

            //-------------Country-------
            {
                url: '/countrys',
                config: {
                    templateUrl: 'app/views/country/countrys.html',
                    controller: 'countrysController',
                    controllerAs: 'vm',
                    title: 'Country'
                }
            }, {
                url: '/country-create',
                config: {
                    templateUrl: 'app/views/country/countryAdd.html',
                    controller: 'countryAddController',
                    controllerAs: 'vm',
                    title: 'Country'
                }
            }, {
                url: "/country-modify/:countryId",
                config: {
                    templateUrl: 'app/views/country/countryAdd.html',
                    controller: 'countryAddController',
                    controllerAs: 'vm',
                    title: 'Country'
                }
            },

            //-------------Result-------
            {
                url: '/results',
                config: {
                    templateUrl: 'app/views/result/results.html',
                    controller: 'resultsController',
                    controllerAs: 'vm',
                    title: 'Result'
                }
            },
            {
                url: '/result-create',
                config: {
                    templateUrl: 'app/views/result/resultAdd.html',
                    controller: 'resultAddController',
                    controllerAs: 'vm',
                    title: 'Result'
                }
            },
            {
                url: "/result-modify/:resultId",
                config: {
                    templateUrl: 'app/views/result/resultAdd.html',
                    controller: 'resultAddController',
                    controllerAs: 'vm',
                    title: 'Result '
                }
            },
            //-------------Organization-------
            {
                url: '/organizations',
                config: {
                    templateUrl: 'app/views/organization/organizations.html',
                    controller: 'organizationsController',
                    controllerAs: 'vm',
                    title: 'Organization'
                }
            },
            {
                url: '/organization-create',
                config: {
                    templateUrl: 'app/views/organization/organizationAdd.html',
                    controller: 'organizationAddController',
                    controllerAs: 'vm',
                    title: 'Organization'
                }
            },
            {
                url: "/organization-modify/:organizationId",
                config: {
                    templateUrl: 'app/views/organization/organizationAdd.html',
                    controller: 'organizationAddController',
                    controllerAs: 'vm',
                    title: 'Organization'
                }
            },
            //-------------Examination-Subject-------
            {
                url: '/exam-subjects',
                config: {
                    templateUrl: 'app/views/exam-subject/examSubjects.html',
                    controller: 'examSubjectsController',
                    controllerAs: 'vm',
                    title: 'Examination-Subject'
                }
            },
            {
                url: '/exam-subject-create',
                config: {
                    templateUrl: 'app/views/exam-subject/examSubjectAdd.html',
                    controller: 'examSubjectAddController',
                    controllerAs: 'vm',
                    title: 'Examination-Subject'
                }
            },
            {
                url: "/exam-subject-modify/:examSubjectId",
                config: {
                    templateUrl: 'app/views/exam-subject/examSubjectAdd.html',
                    controller: 'examSubjectAddController',
                    controllerAs: 'vm',
                    title: 'Examination-Subject'
                }
            },

            //-------------Cadre-Type-------
            {
                url: '/cadre-types',
                config: {
                    templateUrl: 'app/views/cadre-type/cadreTypes.html',
                    controller: 'cadreTypesController',
                    controllerAs: 'vm',
                    title: 'Cadre Type'
                }
            },
            {
                url: '/cadre-type-create',
                config: {
                    templateUrl: 'app/views/cadre-type/cadreTypeAdd.html',
                    controller: 'cadreTypeAddController',
                    controllerAs: 'vm',
                    title: 'Cadre Type'
                }
            },
            {
                url: "/cadre-type-modify/:cadreTypeId",
                config: {
                    templateUrl: 'app/views/cadre-type/cadreTypeAdd.html',
                    controller: 'cadreTypeAddController',
                    controllerAs: 'vm',
                    title: 'Cadre Type'
                }
            },
            //-------------Basic Report-------
            {
                url: '/reports',
                config: {
                    templateUrl: 'app/views/report/reports.html',
                    controller: 'reportsController',
                    controllerAs: 'vm',
                    title: 'Basic Report'
                }
            },
            //-------------Employee-------
            {
                url: '/employees',
                config: {
                    templateUrl: 'app/views/employee/employees.html',
                    controller: 'employeesController',
                    controllerAs: 'vm',
                    title: 'Employee'
                }
            }, {
                url: '/employee-create',
                config: {
                    templateUrl: 'app/views/employee/employeeAdd.html',
                    controller: 'employeeAddController',
                    controllerAs: 'vm',
                    title: 'Employee'
                }
            },

            {
                url: "/employee-modify/:employeeId",
                config: {
                    templateUrl: 'app/views/employee/employeeAdd.html',
                    controller: 'employeeAddController',
                    controllerAs: 'vm',
                    title: 'Employee'
                }
            },
            //-------------Basic Dbf-------
            {
                url: '/dbf-extractions',
                config: {
                    templateUrl: 'app/views/dbf-extraction/dbf-extractions.html',
                    controller: 'dbfExtractionsController',
                    controllerAs: 'vm',
                    title: 'Database File'
                }
            },

            //-------------Approval Detail-------
            {
                url: '/cadre-circular-approvals',
                config: {
                    templateUrl: 'app/views/approval-detail/cadre-circular-approvals.html',
                    controller: 'cadreCularApprovalsController',
                    controllerAs: 'vm',
                    title: 'Cader Circular Approval'
                }
            },
            {
                url: '/non-cadre-circular-approvals',
                config: {
                    templateUrl: 'app/views/approval-detail/non-cadre-circular-approvals.html',
                    controller: 'nonCadreCularApprovalsController',
                    controllerAs: 'vm',
                    title: 'Non Cader Circular Approval'
                }
            },
            //Examination Institute
            {
                url: '/exam-institutes',
                config: {
                    templateUrl: 'app/views/exam-institute/examInstitutes.html',
                    controller: 'examInstitutesController',
                    controllerAs: 'vm',
                    title: "Examination Institute"
                }
            },
            {
                url: '/exam-institute-create',
                config: {
                    templateUrl: 'app/views/exam-institute/examInstituteAdd.html',
                    controller: 'examInstituteAddController',
                    controllerAs: 'vm',
                    title: "Examination Institute"
                }
            },
            {
                url: "/exam-institute-modify/:examInstituteId",
                config: {
                    templateUrl: "app/views/exam-institute/examInstituteAdd.html",
                    controller: "examInstituteAddController",
                    controllerAs: "vm",
                    title: "Examination Institute"
                }
            },

            //Seat Plan
            {
                url: '/seat-plans',
                config: {
                    templateUrl: 'app/views/seat-plan/seatPlans.html',
                    controller: 'seatPlansController',
                    controllerAs: 'vm',
                    title: "Seat Plan"
                }
            },
            {
                url: '/seat-plan-create',
                config: {
                    templateUrl: 'app/views/seat-plan/seatPlanAdd.html',
                    controller: 'seatPlanAddController',
                    controllerAs: 'vm',
                    title: "Seat Plan"
                }
            },
            {
                url: "/seat-plan-modify/:seatPlanId",
                config: {
                    templateUrl: "app/views/seat-plan/seatPlanAdd.html",
                    controller: "seatPlanAddController",
                    controllerAs: "vm",
                    title: "Seat Plan"
                }
            },
            //-------------Ministry-------
            {
                url: '/ministries',
                config: {
                    templateUrl: 'app/views/ministry/ministries.html',
                    controller: 'ministriesController',
                    controllerAs: 'vm',
                    title: 'Ministry'
                }
            }, {
                url: '/ministry-create',
                config: {
                    templateUrl: 'app/views/ministry/ministryAdd.html',
                    controller: 'ministryAddController',
                    controllerAs: 'vm',
                    title: 'Ministry'
                }
            }, {
                url: "/ministry-modify/:ministryId",
                config: {
                    templateUrl: 'app/views/ministry/ministryAdd.html',
                    controller: 'ministryAddController',
                    controllerAs: 'vm',
                    title: 'Ministry'
                }
            },

            //-------------Result-------
            {
                url: '/applicant-results',
                config: {
                    templateUrl: 'app/views/applicant-result/applicantResults.html',
                    controller: 'applicantResultsController',
                    controllerAs: 'vm',
                    title: 'Result'
                }
            }, {
                url: '/applicant-result-create',
                config: {
                    templateUrl: 'app/views/applicant-result/applicantResultAdd.html',
                    controller: 'applicantResultAddController',
                    controllerAs: 'vm',
                    title: 'Result'
                }
            }, {
                url: "/applicant-result-modify/:applicantResultId",
                config: {
                    templateUrl: 'app/views/applicant-result/applicantResultAdd.html',
                    controller: 'applicantResultAddController',
                    controllerAs: 'vm',
                    title: 'Result'
                }
            },
            , {
                url: "/temp-applicant-results/:applicantResultId",
                config: {
                    templateUrl: 'app/views/applicant-temp-result/applicantTempResults.html',
                    controller: 'applicantTempResultsController',
                    controllerAs: 'vm',
                    title: 'Applicant Temp Result'
                }
            },
            //-----------------------FAQ Questions------------------------------------
            {
                url: '/faq-questions',
                config: {
                    templateUrl: 'app/views/faq-question/faqQuestions.html',
                    controller: 'faqQuestionsController',
                    controllerAs: 'vm',
                    title: "FAQ Question"
                }
            },
            {
                url: '/faq-question-create',
                config: {
                    templateUrl: 'app/views/faq-question/faqQuestionAdd.html',
                    controller: 'faqQuestionAddController',
                    controllerAs: 'vm',
                    title: "FAQ Question"
                }
            },
            {
                url: "/faq-question-modify/:faqQuestionId",
                config: {
                    templateUrl: "app/views/faq-question/faqQuestionAdd.html",
                    controller: "faqQuestionAddController",
                    controllerAs: "vm",
                    title: "FAQ Question"
                }
            },

            //-----------------------FAQ Answers------------------------------------
            {
                url: '/faq-answers',
                config: {
                    templateUrl: 'app/views/faq-answer/faqAnswers.html',
                    controller: 'faqAnswersController',
                    controllerAs: 'vm',
                    title: "FAQ Answers"
                }
            },
            {
                url: '/faq-answer-create',
                config: {
                    templateUrl: 'app/views/faq-answer/faqAnswerAdd.html',
                    controller: 'faqAnswerAddController',
                    controllerAs: 'vm',
                    title: "FAQ Answers"
                }
            },
            {
                url: "/faq-answer-modify/:faqAnswerId",
                config: {
                    templateUrl: "app/views/faq-answer/faqAnswerAdd.html",
                    controller: "faqAnswerAddController",
                    controllerAs: "vm",
                    title: "FAQ Answers"
                }
            },

            {
                url: '/applicant-eligible-posts-riport',
                config: {
                    templateUrl: 'app/views/active-circular/active-circulars.html',
                    controller: 'activeCircularsController',
                    controllerAs: 'vm',
                    title: "Active Circular List"
                }
            },

            //-------------Notice Group-------
            {
                url: '/notice-groups',
                config: {
                    templateUrl: 'app/views/notice-group/noticeGroups.html',
                    controller: 'noticeGroupsController',
                    controllerAs: 'vm',
                    title: 'NoticeGroup'
                }
            },
            {
                url: '/notice-group-create',
                config: {
                    templateUrl: 'app/views/notice-group/noticeGroupAdd.html',
                    controller: 'noticeGroupAddController',
                    controllerAs: 'vm',
                    title: 'NoticeGroup'
                }
            },
            {
                url: "/notice-group-modify/:noticeGroupId",
                config: {
                    templateUrl: 'app/views/notice-group/noticeGroupAdd.html',
                    controller: 'noticeGroupAddController',
                    controllerAs: 'vm',
                    title: 'NoticeGroup'
                }
            },
            //-------------Notice Sub Group-------
            {
                url: '/notice-sub-groups',
                config: {
                    templateUrl: 'app/views/notice-sub-group/noticeSubGroups.html',
                    controller: 'noticeSubGroupsController',
                    controllerAs: 'vm',
                    title: 'Notice Details'
                }
            },
            {
                url: '/notice-sub-group-create',
                config: {
                    templateUrl: 'app/views/notice-sub-group/noticeSubGroupAdd.html',
                    controller: 'noticeSubGroupAddController',
                    controllerAs: 'vm',
                    title: 'Notice Details'
                }
            },
            {
                url: "/notice-sub-group-modify/:noticeSubGroupId",
                config: {
                    templateUrl: 'app/views/notice-sub-group/noticeSubGroupAdd.html',
                    controller: 'noticeSubGroupAddController',
                    controllerAs: 'vm',
                    title: 'Notice Details'
                }
            },

            //-------------Notice Details-------
            {
                url: '/notice-details/:noticeSubGroupId/:noticeGroupId',
                config: {
                    templateUrl: 'app/views/notice-detail/noticeDetails.html',
                    controller: 'noticeDetailsController',
                    controllerAs: 'vm',
                    title: 'Notice Detail'
                }
            },
            {
                url: '/notice-detail-create/:noticeSubGroupId/:noticeGroupId',
                config: {
                    templateUrl: 'app/views/notice-detail/noticeDetailAdd.html',
                    controller: 'noticeDetailAddController',
                    controllerAs: 'vm',
                    title: 'Notice Detail'
                }
            },
            {
                url: "/notice-detail-modify/:noticeId/:noticeSubGroupId",
                config: {
                    templateUrl: 'app/views/notice-detail/noticeDetailAdd.html',
                    controller: 'noticeDetailAddController',
                    controllerAs: 'vm',
                    title: 'Notice Detail'
                }
            },

            //----------Board Result------------

            {
                url: "/board-results",
                config: {
                    templateUrl: 'app/views/board-result/boardResults.html',
                    controller: 'boardResultsController',
                    controllerAs: 'vm',
                    title: 'Board Result'
                }
            },
            {
                url: '/board-result-create',
                config: {
                    templateUrl: 'app/views/board-result/boardResultAdd.html',
                    controller: 'boardResultAddController',
                    controllerAs: 'vm',
                    title: 'Board Result'
                }
            },
            {
                url: "/board-result-modify/:boardResultId",
                config: {
                    templateUrl: 'app/views/board-result/boardResultAdd.html',
                    controller: 'boardResultAddController',
                    controllerAs: 'vm',
                    title: 'Board Result'
                }
            },
            //---------------------admin feedback--------------
            {
                url: "/user-feed-backs",
                config: {
                    templateUrl: 'app/views/feed-back/feedBacks.html',
                    controller: 'feedBacksController',
                    controllerAs: 'vm',
                    title: 'FeedBack'
                }
            },
            //---------------------Basic Seat Plan-----------------------------

            {
                url: '/basic-seat-plans',
                config: {
                    templateUrl: 'app/views/basic-seat-plan/basicSeatPlans.html',
                    controller: 'basicSeatPlansController',
                    controllerAs: 'vm',
                    title: 'Basic Seat Plan'
                }
            },
            {
                url: '/basic-seat-plan-create',
                config: {
                    templateUrl: 'app/views/basic-seat-plan/basicSeatPlanAdd.html',
                    controller: 'basicSeatPlanAddController',
                    controllerAs: 'vm',
                    title: 'Basic Seat Plan'
                }
            },
            {
                url: "/basic-seat-plan-modify/:basicSeatPlanId",
                config: {
                    templateUrl: 'app/views/basic-seat-plan/basicSeatPlanAdd.html',
                    controller: 'basicSeatPlanAddController',
                    controllerAs: 'vm',
                    title: 'Basic Seat Plan'
                }
            },
            //----------------SeatPlan Detail
            {
                url: "/seat-plan-details/:basicSeatPlanId",
                config: {
                    templateUrl: 'app/views/seat-plan-detail/seatPlanDetails.html',
                    controller: 'seatPlanDetailsController',
                    controllerAs: 'vm',
                    title: 'Seat Plan Details'
                }
            },

            {
                url: '/seat-plan-detail-create/:basicSeatPlanId',
                config: {
                    templateUrl: 'app/views/seat-plan-detail/seatPlanDetailAdd.html',
                    controller: 'seatPlanDetailAddController',
                    controllerAs: 'vm',
                    title: 'Board Result'
                }
            },

            {
                url: "/seat-plan-detail-modify/:seatPlanDetailId/:basicSeatPlanId",
                config: {
                    templateUrl: 'app/views/seat-plan-detail/seatPlanDetailAdd.html',
                    controller: 'seatPlanDetailAddController',
                    controllerAs: 'vm',
                    title: 'Board Result'
                }
            },
            //------------CircularWiseApplicants---------------------

            {
                url: "/circular-wise-applicant-list",
                config: {
                    templateUrl: 'app/views/circular-wise-applicant/circularWiseApplicants.html',
                    controller: 'circularWiseApplicantsController',
                    controllerAs: 'vm',
                    title: 'Circular Wise Applicants'
                }
            },

              {
                url: "/circular-wise-applicantions",
                config: {
                    templateUrl: 'app/views/report/circular-status/circular-wise-application-summary.html',
                    controller: 'circularStatusController',
                    controllerAs: 'vm',
                    title: 'Circular Wise Applicantion Summary'
                }
            },
              {
                  url: "/non-cadre-circular-status",
                  config: {
                      templateUrl: 'app/views/report/circular-status/non-cadre-circular-status.html',
                      controller: 'nonCadreCircularStatusController',
                      controllerAs: 'vm',
                      title: 'Non Cadre circular status'
                  }
              },

                  //-------------ServiceFee-------
            {
                  url: '/service-fees',
                  config: {
                      templateUrl: 'app/views/service-fee/service-fees.html',
                      controller: 'serviceFeesController',
                      controllerAs: 'vm',
                      title: 'Service Fee'
                  }
              }, {
                url: '/service-fee-create',
                  config: {
                      templateUrl: 'app/views/service-fee/service-fee-add.html',
                      controller: 'serviceFeeAddController',
                      controllerAs: 'vm',
                      title: 'Service fee'
                  }
              }, {
                url: "/service-fee-modify/:serviceFeeId",
                  config: {
                      templateUrl: 'app/views/service-fee/service-fee-add.html',
                      controller: 'serviceFeeAddController',
                      controllerAs: 'vm',
                      title: 'Service fee'
                  }
              },
        ];
    }
})();
