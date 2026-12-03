namespace SchoolPortal {
    /**
     * Courses page.
     *   Student -> sees the list only (read-only)
     *   Teacher -> also sees Add / Edit / Delete controls
     * The API enforces the same rules, so hiding buttons is for usability, not security.
     */
    export class CourseController {
        static $inject = ['CourseService', 'AuthService', 'ApiError', '$window'];

        user: CurrentUser | null;
        isTeacher: boolean;

        courses: Course[] = [];
        loading = false;
        saving = false;
        errorMessage = '';
        successMessage = '';

        showForm = false;
        editingId: number | null = null;
        form: CourseForm = CourseController.emptyForm();

        /** Text typed in the search box (filters the list in courses.html). */
        searchText = '';

        /** 1..10, used to draw the credit "pips" in courses.html. */
        readonly creditScale: number[] = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

        constructor(
            private readonly courseService: CourseService,
            authService: AuthService,
            private readonly apiError: ApiErrorService,
            private readonly $window: angular.IWindowService) {

            this.user = authService.getUser();
            this.isTeacher = authService.isTeacher();

            this.loadCourses();
        }

        private static emptyForm(): CourseForm {
            return { code: '', title: '', description: '', credits: 3 };
        }

        private showError(response: angular.IHttpResponse<ApiErrorBody>): void {
            this.successMessage = '';
            this.errorMessage = this.apiError.getMessage(response);
        }

        // ----- READ -----
        loadCourses(): angular.IPromise<void> {
            this.loading = true;
            this.errorMessage = '';

            return this.courseService.getAll()
                .then(courses => {
                    this.courses = courses;
                })
                .catch((response: angular.IHttpResponse<ApiErrorBody>) => {
                    this.courses = [];
                    this.showError(response);
                })
                .finally(() => {
                    this.loading = false;
                });
        }

        /** Sum of credits across all courses (shown in the page header). */
        totalCredits(): number {
            return this.courses.reduce((sum, course) => sum + course.credits, 0);
        }

        // ----- form helpers -----
        startCreate(): void {
            if (!this.isTeacher) { return; }
            this.editingId = null;
            this.form = CourseController.emptyForm();
            this.showForm = true;
            this.successMessage = '';
        }

        startEdit(course: Course): void {
            if (!this.isTeacher) { return; }
            this.editingId = course.id;
            this.form = {
                code: course.code,
                title: course.title,
                description: course.description || '',
                credits: course.credits
            };
            this.showForm = true;
            this.successMessage = '';
        }

        cancel(): void {
            this.showForm = false;
            this.editingId = null;
            this.form = CourseController.emptyForm();
        }

        // ----- CREATE / UPDATE -----
        save(): angular.IPromise<void> | undefined {
            if (!this.isTeacher) { return undefined; }

            const isEdit = this.editingId !== null;
            const request = this.editingId !== null
                ? this.courseService.update(this.editingId, this.form)
                : this.courseService.create(this.form);

            this.saving = true;
            this.errorMessage = '';

            return request
                .then(() => {
                    this.cancel();
                    return this.loadCourses();
                })
                .then(() => {
                    this.successMessage = isEdit ? 'Course updated.' : 'Course added.';
                })
                .catch((response: angular.IHttpResponse<ApiErrorBody>) => this.showError(response))
                .finally(() => {
                    this.saving = false;
                });
        }

        // ----- DELETE -----
        remove(course: Course): angular.IPromise<void> | undefined {
            if (!this.isTeacher) { return undefined; }
            if (!this.$window.confirm(`Delete course ${course.code}?`)) { return undefined; }

            this.errorMessage = '';
            return this.courseService.remove(course.id)
                .then(() => this.loadCourses())
                .then(() => {
                    this.successMessage = 'Course deleted.';
                })
                .catch((response: angular.IHttpResponse<ApiErrorBody>) => this.showError(response));
        }
    }

    angular.module('schoolApp').controller('CourseController', CourseController);
}
