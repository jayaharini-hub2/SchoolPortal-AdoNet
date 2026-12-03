namespace SchoolPortal {
    /**
     * HTTP interceptor:
     *  - request:       attaches "Authorization: Bearer <token>" to every call
     *  - responseError: on 401 (token missing/expired) logs out and goes to the login page
     *
     * AngularJS calls these functions without "this", so we return an object of
     * arrow functions instead of using a class.
     */
    authInterceptor.$inject = ['$q', '$injector'];

    function authInterceptor($q: angular.IQService, $injector: angular.auto.IInjectorService): angular.IHttpInterceptor {
        // $injector.get avoids a circular dependency ($http -> interceptor -> AuthService -> $http)
        const getAuthService = () => $injector.get<AuthService>('AuthService');

        return {
            request: (config: angular.IRequestConfig) => {
                const token = getAuthService().getToken();
                if (token) {
                    config.headers = config.headers || {};
                    config.headers['Authorization'] = `Bearer ${token}`;
                }
                return config;
            },

            responseError: (rejection: angular.IHttpResponse<unknown>) => {
                const url = rejection.config && rejection.config.url;
                const isLoginCall = !!url && url.indexOf('/auth/login') !== -1;

                if (rejection.status === 401 && !isLoginCall) {
                    getAuthService().logout();
                    $injector.get<angular.ILocationService>('$location').path('/login');
                }
                return $q.reject(rejection);
            }
        };
    }

    angular.module('schoolApp').factory('AuthInterceptor', authInterceptor);
}
