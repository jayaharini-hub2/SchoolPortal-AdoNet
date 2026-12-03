namespace SchoolPortal {
    /** A normal ngRoute route plus our own "requiresAuth" flag. */
    interface AppRoute extends angular.route.IRoute {
        requiresAuth?: boolean;
    }

    angular
        .module('schoolApp', ['ngRoute'])

        // Same origin as the API (both served by IIS Express), so a relative URL works.
        .constant('API_BASE_URL', '/api')

        .config(['$routeProvider', '$httpProvider',
            ($routeProvider: angular.route.IRouteProvider, $httpProvider: angular.IHttpProvider) => {
                const loginRoute: AppRoute = {
                    templateUrl: 'app/views/login.html',
                    controller: 'LoginController',
                    controllerAs: 'vm'
                };
                const registerRoute: AppRoute = {
                    templateUrl: 'app/views/register.html',
                    controller: 'RegisterController',
                    controllerAs: 'vm'
                };
                const coursesRoute: AppRoute = {
                    templateUrl: 'app/views/courses.html',
                    controller: 'CourseController',
                    controllerAs: 'vm',
                    requiresAuth: true
                };

                $routeProvider
                    .when('/login', loginRoute)
                    .when('/register', registerRoute)
                    .when('/courses', coursesRoute)
                    .otherwise({ redirectTo: '/courses' });

                // Adds "Authorization: Bearer <token>" to every request
                $httpProvider.interceptors.push('AuthInterceptor');
            }])

        // Route guard: pages marked requiresAuth need a logged-in user
        .run(['$rootScope', '$location', 'AuthService',
            ($rootScope: angular.IRootScopeService, $location: angular.ILocationService, authService: AuthService) => {
                $rootScope.$on('$routeChangeStart', (event: angular.IAngularEvent, next?: AppRoute) => {
                    if (next && next.requiresAuth && !authService.isLoggedIn()) {
                        event.preventDefault();
                        $location.path('/login');
                    }
                });
            }]);
}
