describe('LoginController', () => {
    const { inOneHour } = SchoolPortalSpecs;

    let $controller: angular.IControllerService;
    let $httpBackend: angular.IHttpBackendService;
    let $location: angular.ILocationService;

    beforeEach(angular.mock.module('schoolApp', 'templates'));

    beforeEach(angular.mock.inject((
        _$controller_: angular.IControllerService,
        _$httpBackend_: angular.IHttpBackendService,
        _$location_: angular.ILocationService) => {
        $controller = _$controller_;
        $httpBackend = _$httpBackend_;
        $location = _$location_;
        localStorage.clear();
    }));

    afterEach(() => {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
        localStorage.clear();
    });

    it('goes to /courses after a SUCCESSFUL login', () => {
        const vm = $controller<SchoolPortal.LoginController>('LoginController');
        vm.credentials = { email: 'teacher@test.com', password: 'secret1' };
        $httpBackend.expectPOST('/api/auth/login').respond(200, {
            token: 't', expiresAt: inOneHour(), role: 'Teacher', name: 'Tina'
        });

        vm.login();
        $httpBackend.flush();

        expect($location.path()).toBe('/courses');
        expect(vm.errorMessage).toBe('');
        expect(vm.loading).toBe(false);
    });

    it('shows the error and stays on the page when login FAILS', () => {
        $location.path('/login');
        const vm = $controller<SchoolPortal.LoginController>('LoginController');
        vm.credentials = { email: 'teacher@test.com', password: 'wrong' };
        $httpBackend.expectPOST('/api/auth/login').respond(401, { message: 'Invalid email or password.' });

        vm.login();
        $httpBackend.flush();

        expect(vm.errorMessage).toBe('Invalid email or password.');
        expect($location.path()).toBe('/login');
        expect(vm.loading).toBe(false);
    });

    it('shows model-validation errors from ASP.NET Core (400 with errors object)', () => {
        $location.path('/login');
        const vm = $controller<SchoolPortal.LoginController>('LoginController');
        $httpBackend.expectPOST('/api/auth/login').respond(400, {
            title: 'One or more validation errors occurred.',
            errors: { Email: ['The Email field is not a valid e-mail address.'] }
        });

        vm.login();
        $httpBackend.flush();

        expect(vm.errorMessage).toBe('The Email field is not a valid e-mail address.');
    });
});
