/// <reference types="node" />
import { defineConfig, devices } from "@playwright/test";

/**
 * Read environment variables from file.
 * https://github.com/motdotla/dotenv
 */
// require('dotenv').config();

/**
 * See https://playwright.dev/docs/test-configuration.
 */
export default defineConfig({
  testDir: "./tests/e2e",
  /* Run tests in files in parallel */
  testMatch: '**/*.e2e.ts',

  fullyParallel: true,
  /* Fail the build on CI if you accidentally left test.only in the source code. */
  forbidOnly: !!process.env["CI"],
  retries: process.env["CI"] ? 2 : 0,
  workers: process.env["CI"] ? 1 : undefined,


  /* Reporter to use. See https://playwright.dev/docs/test-reporters */
  reporter: process.env['CI']
      ? [['github'], ['list'], ['html', { open: 'never' }]]
      : [['list'], ['html', { open: 'on-failure' }]],
  /* Shared settings for all the projects below. See https://playwright.dev/docs/api/class-testoptions. */
  use: { baseURL: 'http://localhost:4300', trace: 'retain-on-failure' },


  webServer: [
    {
      command: `dotnet run ${process.env['CI'] ? '--no-build -c Release' : ''} --project ../../Servers/UserManagement --urls http://localhost:8060 --no-launch-profile`,
      port: 8060, reuseExistingServer: !process.env['CI'], timeout: 120_000,
      env: {   // CI sets these in ci.yml; the fallbacks are for your local tp-test-db
        ASPNETCORE_ENVIRONMENT: 'Development', Migrate: 'true',
        ConnectionStrings__Npgsql: process.env['ConnectionStrings__Npgsql']
            ?? 'Host=localhost;Port=5436;Database=travelplanertest;Username=api;Password=33333333',
      },
    },
    { command: 'npx ng serve --configuration e2e', port: 4300, reuseExistingServer: !process.env["CI"], timeout: 180_000 },
  ],

  /* Configure projects for major browsers */
  projects: [
    {
      name: "chromium",
      use: { ...devices["Desktop Chrome"] },
    },


    /* Test against mobile viewports. */
    // {
    //   name: 'Mobile Chrome',
    //   use: { ...devices['Pixel 5'] },
    // },
    // {
    //   name: 'Mobile Safari',
    //   use: { ...devices['iPhone 12'] },
    // },

    /* Test against branded browsers. */
    // {
    //   name: 'Microsoft Edge',
    //   use: { ...devices['Desktop Edge'], channel: 'msedge' },
    // },
    // {
    //   name: 'Google Chrome',
    //   use: { ...devices['Desktop Chrome'], channel: 'chrome' },
    // },
  ],
});
