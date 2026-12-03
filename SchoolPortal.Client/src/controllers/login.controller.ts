namespace SchoolPortal {
    export class LoginController {
        static $inject = ['AuthService', 'ApiError', '$location'];

        credentials = { email: '', password: '' };
        errorMessage = '';
        infoMessage: string;
        loading = false;

        constructor(
            private readonly authService: AuthService,
            private readonly apiError: ApiErrorService,
            private readonly $location: angular.ILocationService) {

            this.infoMessage = $location.search().registered ? 'Account created. Please log in.' : '';

            // Already logged in? Go straight to the courses page.
            if (authService.isLoggedIn()) {
                $location.path('/courses');
            }
        }

        login(): angular.IPromise<void> {
            this.errorMessage = '';
            this.loading = true;

            return this.authService.login(this.credentials.email, this.credentials.password)
                .then(() => {
                    this.$location.search({});
                    this.$location.path('/courses');
                })
                .catch((response: angular.IHttpResponse<ApiErrorBody>) => {
                    this.errorMessage = this.apiError.getMessage(response);
                })
                .finally(() => {
                    this.loading = false;
                });
        }
    }

    angular.module('schoolApp').controller('LoginController', LoginController);
}
