describe('CourseService (with AuthInterceptor)', () => {
    const { loginAs } = SchoolPortalSpecs;

    let courseService: SchoolPortal.CourseService;
    let $httpBackend: angular.IHttpBackendService;

    beforeEach(angular.mock.module('schoolApp', 'templates'));

    beforeEach(angular.mock.inject((_CourseService_: SchoolPortal.CourseService, _$httpBackend_: angular.IHttpBackendService) => {
        courseService = _CourseService_;
        $httpBackend = _$httpBackend_;
        localStorage.clear();
    }));

    afterEach(() => {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
        localStorage.clear();
    });

    it('getAll() returns the course list on SUCCESS', () => {
        loginAs('Student');
        $httpBackend.expectGET('/api/courses')
            .respond(200, [{ id: 1, code: 'CS101', title: 'Intro', credits: 3 }]);

        let courses: SchoolPortal.Course[] = [];
        courseService.getAll().then(data => { courses = data; });
        $httpBackend.flush();

        expect(courses.length).toBe(1);
        expect(courses[0].code).toBe('CS101');
    });

    it('getAll() rejects with the server error on FAILURE (500)', () => {
        loginAs('Student');
        $httpBackend.expectGET('/api/courses').respond(500, { message: 'Could not load courses.' });

        let error: angular.IHttpResponse<SchoolPortal.ApiErrorBody> | undefined;
        courseService.getAll().catch(response => { error = response; });
        $httpBackend.flush();

        expect(error!.status).toBe(500);
        expect(error!.data.message).toBe('Could not load courses.');
    });

    it('sends the JWT as a Bearer token (AuthInterceptor)', () => {
        loginAs('Teacher');
        $httpBackend.expectGET('/api/courses', (headers: any) => headers.Authorization === 'Bearer fake-jwt')
            .respond(200, []);

        courseService.getAll();
        $httpBackend.flush();
        // expectGET fails the test automatically if the header check returns false
        expect().nothing();
    });

    it('create() POSTs the new course', () => {
        loginAs('Teacher');
        const newCourse: SchoolPortal.CourseForm = { code: 'CS102', title: 'Data Structures', credits: 4, description: '' };
        $httpBackend.expectPOST('/api/courses', newCourse).respond(201, { id: 2, ...newCourse });

        let created: SchoolPortal.Course | undefined;
        courseService.create(newCourse).then(data => { created = data; });
        $httpBackend.flush();

        expect(created!.id).toBe(2);
    });

    it('update() PUTs to /api/courses/{id} and remove() DELETEs it', () => {
        loginAs('Teacher');
        $httpBackend.expectPUT('/api/courses/2').respond(200, { id: 2, code: 'CS102' });
        $httpBackend.expectDELETE('/api/courses/2').respond(204);

        courseService.update(2, { code: 'CS102', title: 'DS', credits: 4, description: '' });
        courseService.remove(2);
        $httpBackend.flush();
        expect().nothing();
    });

    it('a 401 response logs the user out (token expired on server)', angular.mock.inject(
        (AuthService: SchoolPortal.AuthService, $location: angular.ILocationService) => {
            loginAs('Teacher');
            $httpBackend.expectGET('/api/courses').respond(401);

            courseService.getAll().catch(() => { /* expected */ });
            $httpBackend.flush();

            expect(AuthService.isLoggedIn()).toBe(false);
            expect($location.path()).toBe('/login');
        }));
});
