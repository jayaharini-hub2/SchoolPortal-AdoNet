namespace SchoolPortal {
    /** Top navigation bar: shows the user's name + role and the Logout button. */
    export class NavController {
        static $inject = ['AuthService', '$location'];

        constructor(
            private readonly authService: AuthService,
            private readonly $location: angular.ILocationService) {
        }

        isLoggedIn(): boolean {
            return this.authService.isLoggedIn();
        }

        user(): CurrentUser | null {
            return this.authService.getUser();
        }

        logout(): void {
            this.authService.logout();
            this.$location.path('/login');
        }
    }

    angular.module('schoolApp').controller('NavController', NavController);
}
