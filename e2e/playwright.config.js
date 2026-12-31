import { defineConfig, devices } from '@playwright/test';

const api = 'http://127.0.0.1:15080';
const web = 'http://127.0.0.1:15173';

const connection = process.env.BARBERSHOP_E2E_CONNECTION;
if (!connection) throw new Error('Use npm test --prefix e2e to start an isolated test database.');

export default defineConfig({
  testDir: './tests',
  workers: 1,
  timeout: 45_000,
  forbidOnly: Boolean(process.env.CI),
  reporter: 'list',
  use: {
    ...devices['Desktop Chrome'],
    baseURL: web,
    timezoneId: 'Europe/Athens',
    trace: 'retain-on-failure',
  },
  webServer: [
    {
      command: 'dotnet run --project ../backend/Barbershop.Api --no-launch-profile -- --urls ' + api,
      env: { ConnectionStrings__Barbershop: connection, ASPNETCORE_ENVIRONMENT: 'Testing' },
      url: api + '/health/db',
      timeout: 120_000,
    },
    {
      command: 'npm run dev --prefix ../frontend -- --mode e2e --port 15173',
      env: { BARBERSHOP_API_URL: api },
      url: web,
    },
  ],
});
