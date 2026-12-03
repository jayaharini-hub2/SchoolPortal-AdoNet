namespace SchoolPortal {
    interface RegisterForm {
        name: string;
        dateOfBirth: Date | null;   // Date object from <input type="date">
        designation: Role;
        email: string;
        password: string;
        confirmPassword: string;
    }

    export class RegisterController {
        static $inject = ['AuthService', 'ApiError', '$location', '$filter'];

        account: RegisterForm = {
            name: '',
            dateOfBirth: null,
            designation: 'Student',
            email: '',
            password: '',
            confirmPassword: ''
        };
        designations: Role[] = ['Student', 'Teacher'];
        maxDate: string;
        errorMessage = '';
        loading = false;

        constructor(
            private readonly authService: AuthService,
            private readonly apiError: ApiErrorService,
            private readonly $location: angular.ILocationService,
            private readonly $filter: angular.IFilterService) {

            this.maxDate = $filter('date')(new Date(), 'yyyy-MM-dd');
        }

        register(): angular.IPromise<void> | undefined {
            this.errorMessage = '';

            if (this.account.password !== this.account.confirmPassword) {
                this.errorMessage = 'Passwords do not match.';
                return undefined;
            }
            if (!this.account.dateOfBirth) {
                this.errorMessage = 'Date of birth is required.';
                return undefined;
            }

            const payload: RegisterPayload = {
                name: this.account.name,
                dateOfBirth: this.$filter('date')(this.account.dateOfBirth, 'yyyy-MM-dd'),
                designation: this.account.designation,
                email: this.account.email,
                password: this.account.password
            };

            this.loading = true;
            return this.authService.register(payload)
                .then(() => {
                    this.$location.path('/login').search({ registered: 'true' });
                })
                .catch((response: angular.IHttpResponse<ApiErrorBody>) => {
                    this.errorMessage = this.apiError.getMessage(response);
                })
                .finally(() => {
                    this.loading = false;
                });
        }
    }

    angular.module('schoolApp').controller('RegisterController', RegisterController);
}
