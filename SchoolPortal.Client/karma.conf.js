// Karma = test runner. "npm test" first compiles the TypeScript (app + specs) into .test-build/,
// then Karma opens headless Chrome, loads the files below, and runs the Jasmine specs.
module.exports = function (config) {
    config.set({
        // Paths below are relative to the repository root (one folder up)
        basePath: '..',

        frameworks: ['jasmine'],

        files: [
            // 1. Libraries
            'SchoolPortal.Client/node_modules/angular/angular.js',
            'SchoolPortal.Client/node_modules/angular-route/angular-route.js',
            'SchoolPortal.Client/node_modules/angular-mocks/angular-mocks.js',

            // 2. The app, compiled from src/*.ts (module file first)
            'SchoolPortal.Client/.test-build/src/app.module.js',
            'SchoolPortal.Client/.test-build/src/services/*.js',
            'SchoolPortal.Client/.test-build/src/controllers/*.js',

            // 3. HTML views -> loaded into $templateCache (module "templates")
            'SchoolPortal.Api/wwwroot/app/views/*.html',

            // 4. The specs, compiled from specs/*.ts (helpers first)
            'SchoolPortal.Client/.test-build/specs/test-helpers.js',
            'SchoolPortal.Client/.test-build/specs/*.spec.js'
        ],

        preprocessors: {
            'SchoolPortal.Api/wwwroot/app/views/*.html': ['ng-html2js']
        },

        ngHtml2JsPreprocessor: {
            // Cache key becomes "app/views/courses.html" (same as templateUrl in app.module.ts)
            stripPrefix: 'SchoolPortal.Api/wwwroot/',
            moduleName: 'templates'
        },

        reporters: ['spec'],

        browsers: ['ChromeHeadless'],

        // Use "--browsers ChromeHeadlessNoSandbox" only on Linux/CI machines that run as root
        customLaunchers: {
            ChromeHeadlessNoSandbox: { base: 'ChromeHeadless', flags: ['--no-sandbox'] }
        },

        singleRun: false
    });
};
