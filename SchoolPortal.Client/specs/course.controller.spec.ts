describe('CourseController', () => {
    const { loginAs } = SchoolPortalSpecs;

    let $controller: angular.IControllerService;
    let $rootScope: angular.IRootScopeService;
    let $compile: angular.ICompileService;
    let $templateCache: angular.ITemplateCacheService;
    let $httpBackend: angular.IHttpBackendService;
    let $window: angular.IWindowService;

    const sampleCourses: SchoolPortal.Course[] = [
        { id: 1, code: 'CS101', title: 'Intro to Programming', credits: 3, createdByName: 'Tina' },
        { id: 2, code: 'CS102', title: 'Data Structures', credits: 4, createdByName: 'Tina' }
    ];

    /** Creates the controller AND renders the real courses.html view with it. */
    function renderCoursesPage(): { vm: SchoolPortal.CourseController; el: HTMLElement } {
        const scope = $rootScope.$new();
        const vm = $controller<SchoolPortal.CourseController>('CourseController as vm', { $scope: scope });
        const element = $compile('<div>' + $templateCache.get<string>('app/views/courses.html') + '</div>')(scope);
        $httpBackend.flush();       // finish the GET /api/courses made on load
        scope.$digest();
        return { vm, el: element[0] };
    }

    beforeEach(angular.mock.module('schoolApp', 'templates'));

    beforeEach(angular.mock.inject((
        _$controller_: angular.IControllerService,
        _$rootScope_: angular.IRootScopeService,
        _$compile_: angular.ICompileService,
        _$templateCache_: angular.ITemplateCacheService,
        _$httpBackend_: angular.IHttpBackendService,
        _$window_: angular.IWindowService) => {
        $controller = _$controller_;
        $rootScope = _$rootScope_;
        $compile = _$compile_;
        $templateCache = _$templateCache_;
        $httpBackend = _$httpBackend_;
        $window = _$window_;
        localStorage.clear();
    }));

    afterEach(() => {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
        localStorage.clear();
    });

    // ---------- API response handling ----------

    it('loads and shows courses when the API call SUCCEEDS', () => {
        loginAs('Student');
        $httpBackend.expectGET('/api/courses').respond(200, sampleCourses);

        const page = renderCoursesPage();

        expect(page.vm.courses.length).toBe(2);
        expect(page.vm.errorMessage).toBe('');
        expect(page.vm.loading).toBe(false);
        expect(page.el.querySelectorAll('.course-row').length).toBe(2);
    });

    it('shows the error message when the API call FAILS', () => {
        loginAs('Student');
        $httpBackend.expectGET('/api/courses').respond(500, { message: 'Could not load courses.' });

        const page = renderCoursesPage();

        expect(page.vm.courses).toEqual([]);
        expect(page.vm.errorMessage).toBe('Could not load courses.');
        expect(page.el.querySelector('#courseError')!.textContent).toContain('Could not load courses.');
    });

    it('shows a friendly message when the server cannot be reached', () => {
        loginAs('Student');
        $httpBackend.expectGET('/api/courses').respond(-1, '');

        const page = renderCoursesPage();

        expect(page.vm.errorMessage).toContain('Cannot reach the server');
    });

    // ---------- Role-based UI visibility ----------

    it('TEACHER sees Add, Edit and Delete controls', () => {
        loginAs('Teacher');
        $httpBackend.expectGET('/api/courses').respond(200, sampleCourses);

        const page = renderCoursesPage();

        expect(page.vm.isTeacher).toBe(true);
        expect(page.el.querySelector('#addCourseBtn')).not.toBeNull();
        expect(page.el.querySelectorAll('.edit-btn').length).toBe(2);
        expect(page.el.querySelectorAll('.delete-btn').length).toBe(2);
        expect(page.el.querySelector('#readOnlyNotice')).toBeNull();
    });

    it('STUDENT does NOT see Add, Edit or Delete controls (read-only)', () => {
        loginAs('Student');
        $httpBackend.expectGET('/api/courses').respond(200, sampleCourses);

        const page = renderCoursesPage();

        expect(page.vm.isTeacher).toBe(false);
        expect(page.el.querySelector('#addCourseBtn')).toBeNull();
        expect(page.el.querySelectorAll('.edit-btn').length).toBe(0);
        expect(page.el.querySelectorAll('.delete-btn').length).toBe(0);
        expect(page.el.querySelector('#readOnlyNotice')).not.toBeNull();
        // the list itself is still visible
        expect(page.el.querySelectorAll('.course-row').length).toBe(2);
    });

    it('STUDENT calling save() or remove() sends NO request', () => {
        loginAs('Student');
        $httpBackend.expectGET('/api/courses').respond(200, sampleCourses);
        const page = renderCoursesPage();

        page.vm.form = { code: 'X1', title: 'Hack', credits: 1, description: '' };
        page.vm.save();
        page.vm.remove(sampleCourses[0]);

        // afterEach -> verifyNoOutstandingRequest proves nothing was sent
        expect(page.vm.showForm).toBe(false);
    });

    // ---------- Search and totals ----------

    it('shows the total credits and filters rows with the search box', () => {
        loginAs('Student');
        $httpBackend.expectGET('/api/courses').respond(200, sampleCourses);
        const page = renderCoursesPage();

        expect(page.vm.totalCredits()).toBe(7);   // 3 + 4

        page.vm.searchText = 'data';
        $rootScope.$digest();

        const rows = page.el.querySelectorAll('.course-row');
        expect(rows.length).toBe(1);
        expect(rows[0].textContent).toContain('CS102');
    });

    // ---------- Teacher CRUD flows ----------

    it('TEACHER save() creates a course and reloads the list', () => {
        loginAs('Teacher');
        $httpBackend.expectGET('/api/courses').respond(200, []);
        const page = renderCoursesPage();

        page.vm.startCreate();
        page.vm.form = { code: 'CS103', title: 'Algorithms', credits: 4, description: '' };

        $httpBackend.expectPOST('/api/courses', page.vm.form).respond(201, { id: 3, code: 'CS103' });
        $httpBackend.expectGET('/api/courses').respond(200, [{ id: 3, code: 'CS103', title: 'Algorithms', credits: 4 }]);
        page.vm.save();
        $httpBackend.flush();

        expect(page.vm.courses.length).toBe(1);
        expect(page.vm.successMessage).toBe('Course added.');
        expect(page.vm.showForm).toBe(false);
    });

    it('TEACHER sees the API validation error when save FAILS (400)', () => {
        loginAs('Teacher');
        $httpBackend.expectGET('/api/courses').respond(200, []);
        const page = renderCoursesPage();

        page.vm.startCreate();
        page.vm.form = { code: 'CS103', title: 'Algorithms', credits: 99, description: '' };
        $httpBackend.expectPOST('/api/courses').respond(400, { message: 'Credits must be between 1 and 10.' });
        page.vm.save();
        $httpBackend.flush();

        expect(page.vm.errorMessage).toBe('Credits must be between 1 and 10.');
        expect(page.vm.showForm).toBe(true); // form stays open so the teacher can fix it
    });

    it('TEACHER remove() deletes after confirmation', () => {
        loginAs('Teacher');
        spyOn($window, 'confirm').and.returnValue(true);
        $httpBackend.expectGET('/api/courses').respond(200, sampleCourses);
        const page = renderCoursesPage();

        $httpBackend.expectDELETE('/api/courses/1').respond(204);
        $httpBackend.expectGET('/api/courses').respond(200, [sampleCourses[1]]);
        page.vm.remove(sampleCourses[0]);
        $httpBackend.flush();

        expect($window.confirm).toHaveBeenCalled();
        expect(page.vm.courses.length).toBe(1);
        expect(page.vm.successMessage).toBe('Course deleted.');
    });
});
