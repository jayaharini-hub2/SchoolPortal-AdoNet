// Small helpers shared by the specs (compiled to .test-build/specs/test-helpers.js).
namespace SchoolPortalSpecs {
    export const STORAGE_KEY = 'schoolPortal.auth';

    export function inOneHour(): string {
        return new Date(Date.now() + 60 * 60 * 1000).toISOString();
    }

    /** Pretends a user is logged in by writing a session to localStorage. */
    export function loginAs(role: SchoolPortal.Role, token = 'fake-jwt'): void {
        localStorage.setItem(STORAGE_KEY, JSON.stringify({
            token,
            role,
            name: `${role} User`,
            email: `${role.toLowerCase()}@test.com`,
            userId: 1,
            expiresAt: inOneHour()
        }));
    }
}
