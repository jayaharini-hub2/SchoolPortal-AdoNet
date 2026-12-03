namespace SchoolPortal {
    /** Calls the /api/courses endpoints. Every method returns a promise of the data. */
    export class CourseService {
        static $inject = ['$http', 'API_BASE_URL'];

        private readonly url: string;

        constructor(private readonly $http: angular.IHttpService, apiBaseUrl: string) {
            this.url = `${apiBaseUrl}/courses`;
        }

        getAll(): angular.IPromise<Course[]> {
            return this.$http.get<Course[]>(this.url).then(r => r.data);
        }

        getById(id: number): angular.IPromise<Course> {
            return this.$http.get<Course>(`${this.url}/${id}`).then(r => r.data);
        }

        create(course: CourseForm): angular.IPromise<Course> {
            return this.$http.post<Course>(this.url, course).then(r => r.data);
        }

        update(id: number, course: CourseForm): angular.IPromise<Course> {
            return this.$http.put<Course>(`${this.url}/${id}`, course).then(r => r.data);
        }

        remove(id: number): angular.IPromise<void> {
            return this.$http.delete(`${this.url}/${id}`).then(() => undefined);
        }
    }

    angular.module('schoolApp').service('CourseService', CourseService);
}
