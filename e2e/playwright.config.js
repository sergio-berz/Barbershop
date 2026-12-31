import { defineConfig, devices } from '@playwright/test';

const api = 'http://127.0.0.1:15080';
const web = 'http://127.0.0.1:15173';

export default defineConfig({
  testDir: './tests',
  workers: 1,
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
      command: 'dotnet run --project ../backend/Barbershop.Api --no-launch-profile --urls ' + api,
      url: api + '/api/catalog',
      timeout: 120_000,
    },
    {
      command: 'npm run dev --prefix ../frontend -- --mode e2e --port 15173',
      env: { BARBERSHOP_API_URL: api },
      url: web,
    },
  ],
});
