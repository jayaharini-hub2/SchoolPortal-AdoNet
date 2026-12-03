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

        /** "Tina Teacher" -> "TT", shown in the round avatar. */
        initials(): string {
            const user = this.authService.getUser();
            if (!user || !user.name) {
                return '';
            }
            return user.name
                .split(' ')
                .filter(part => part.length > 0)
                .slice(0, 2)
                .map(part => part[0].toUpperCase())
                .join('');
        }

        logout(): void {
            this.authService.logout();
            this.$location.path('/login');
        }
    }

    angular.module('schoolApp').controller('NavController', NavController);
}
