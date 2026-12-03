namespace SchoolPortal {
    const STORAGE_KEY = 'schoolPortal.auth';

    /**
     * Handles register / login / logout and remembers the logged-in user
     * (token + name + role) in localStorage.
     */
    export class AuthService {
        static $inject = ['$http', '$window', 'API_BASE_URL'];

        constructor(
            private readonly $http: angular.IHttpService,
            private readonly $window: angular.IWindowService,
            private readonly apiBaseUrl: string) {
        }

        register(account: RegisterPayload): angular.IPromise<unknown> {
            return this.$http.post(`${this.apiBaseUrl}/auth/register`, account)
                .then(response => response.data);
        }

        login(email: string, password: string): angular.IPromise<AuthSession> {
            return this.$http.post<AuthSession>(`${this.apiBaseUrl}/auth/login`, { email, password })
                .then(response => {
                    this.$window.localStorage.setItem(STORAGE_KEY, JSON.stringify(response.data));
                    return response.data;
                });
        }

        logout(): void {
            this.$window.localStorage.removeItem(STORAGE_KEY);
        }

        getToken(): string | null {
            const session = this.readSession();
            return session ? session.token : null;
        }

        getUser(): CurrentUser | null {
            const session = this.readSession();
            return session
                ? { id: session.userId, name: session.name, email: session.email, role: session.role }
                : null;
        }

        getRole(): Role | null {
            const session = this.readSession();
            return session ? session.role : null;
        }

        isLoggedIn(): boolean {
            return !!this.getToken();
        }

        isTeacher(): boolean {
            return this.getRole() === 'Teacher';
        }

        isStudent(): boolean {
            return this.getRole() === 'Student';
        }

        private readSession(): AuthSession | null {
            const raw = this.$window.localStorage.getItem(STORAGE_KEY);
            if (!raw) {
                return null;
            }
            try {
                const session = JSON.parse(raw) as AuthSession;
                // Token expired -> treat as logged out
                if (session.expiresAt && new Date(session.expiresAt) <= new Date()) {
                    this.logout();
                    return null;
                }
                return session;
            } catch {
                this.logout();
                return null;
            }
        }
    }

    angular.module('schoolApp').service('AuthService', AuthService);
}
