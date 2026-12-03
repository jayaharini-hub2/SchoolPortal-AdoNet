describe('AuthService', () => {
    const { STORAGE_KEY, inOneHour } = SchoolPortalSpecs;

    let authService: SchoolPortal.AuthService;
    let $httpBackend: angular.IHttpBackendService;

    beforeEach(angular.mock.module('schoolApp', 'templates'));

    beforeEach(angular.mock.inject((_AuthService_: SchoolPortal.AuthService, _$httpBackend_: angular.IHttpBackendService) => {
        authService = _AuthService_;
        $httpBackend = _$httpBackend_;
        localStorage.clear();
    }));

    afterEach(() => {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
        localStorage.clear();
    });

    it('stores the token and role after a SUCCESSFUL login', () => {
        // Arrange
        $httpBackend.expectPOST('/api/auth/login', { email: 'teacher@test.com', password: 'secret1' })
            .respond(200, { token: 'abc.def.ghi', expiresAt: inOneHour(), userId: 1, name: 'Tina', email: 'teacher@test.com', role: 'Teacher' });

        // Act
        let result: SchoolPortal.AuthSession | undefined;
        authService.login('teacher@test.com', 'secret1').then(data => { result = data; });
        $httpBackend.flush();

        // Assert
        expect(result!.role).toBe('Teacher');
        expect(authService.isLoggedIn()).toBe(true);
        expect(authService.getToken()).toBe('abc.def.ghi');
        expect(authService.isTeacher()).toBe(true);
        expect(authService.isStudent()).toBe(false);
    });

    it('rejects and stores nothing when login FAILS (401)', () => {
        $httpBackend.expectPOST('/api/auth/login')
            .respond(401, { message: 'Invalid email or password.' });

        let error: angular.IHttpResponse<SchoolPortal.ApiErrorBody> | undefined;
        authService.login('x@test.com', 'wrong').catch(response => { error = response; });
        $httpBackend.flush();

        expect(error!.status).toBe(401);
        expect(error!.data.message).toBe('Invalid email or password.');
        expect(authService.isLoggedIn()).toBe(false);
        expect(localStorage.getItem(STORAGE_KEY)).toBeNull();
    });

    it('reports a Student role correctly', () => {
        localStorage.setItem(STORAGE_KEY, JSON.stringify({ token: 't', expiresAt: inOneHour(), role: 'Student', name: 'Sam' }));

        expect(authService.isStudent()).toBe(true);
        expect(authService.isTeacher()).toBe(false);
        expect(authService.getUser()!.name).toBe('Sam');
    });

    it('treats an EXPIRED token as logged out', () => {
        const past = new Date(Date.now() - 1000).toISOString();
        localStorage.setItem(STORAGE_KEY, JSON.stringify({ token: 'old', expiresAt: past, role: 'Teacher' }));

        expect(authService.isLoggedIn()).toBe(false);
        expect(authService.getRole()).toBeNull();
    });

    it('logout() clears the stored session', () => {
        localStorage.setItem(STORAGE_KEY, JSON.stringify({ token: 't', expiresAt: inOneHour(), role: 'Teacher' }));

        authService.logout();

        expect(authService.isLoggedIn()).toBe(false);
        expect(localStorage.getItem(STORAGE_KEY)).toBeNull();
    });

    it('register() posts the account and returns the created user', () => {
        const account: SchoolPortal.RegisterPayload = {
            name: 'Sam', dateOfBirth: '2004-05-01', designation: 'Student', email: 's@test.com', password: 'secret1'
        };
        $httpBackend.expectPOST('/api/auth/register', account)
            .respond(201, { id: 7, name: 'Sam', email: 's@test.com', designation: 'Student' });

        let created: any;
        authService.register(account).then(data => { created = data; });
        $httpBackend.flush();

        expect(created.id).toBe(7);
        expect(authService.isLoggedIn()).toBe(false); // registering does not log you in
    });
});
