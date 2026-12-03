namespace SchoolPortal {
    /**
     * Turns an $http error response into a message we can show the user.
     * Handles:
     *   { message: "..." }                 -> from ExceptionHandlingMiddleware
     *   { title: "...", errors: {...} }    -> from [ApiController] model validation
     *   status 0 / -1                      -> server not reachable
     */
    export class ApiErrorService {
        getMessage(response?: angular.IHttpResponse<ApiErrorBody | null> | null): string {
            if (!response) {
                return 'Something went wrong.';
            }
            if (response.status === 0 || response.status === -1) {
                return 'Cannot reach the server. Is the API running?';
            }
            if (response.status === 403) {
                return 'You do not have permission to do that.';
            }

            const data = response.data;
            if (data && data.message) {
                return data.message;
            }
            if (data && data.errors) {
                const firstKey = Object.keys(data.errors)[0];
                if (firstKey && data.errors[firstKey].length) {
                    return data.errors[firstKey][0];
                }
            }
            if (data && data.title) {
                return data.title;
            }
            return `Something went wrong (HTTP ${response.status}).`;
        }
    }

    angular.module('schoolApp').service('ApiError', ApiErrorService);
}
