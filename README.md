# Animal Cuts 2000 · AC-02

This standalone copy extends the AC-01 starter with a PostgreSQL catalog, Athens hours and a retry button. The plain page is intentional. The home redesign and booking flow belong to later issues.

## Run on macOS

Extract the ZIP to a new folder. Open Docker Desktop and wait for its engine to start. Install .NET 10 SDK and Node.js 24 or 26 with npm. Internet access may be needed on the first run. Stop any previous API or Vite instance on ports 5080 or 5173. PostgreSQL uses localhost port 55435.

Open a terminal in the folder containing this README and run

~~~bash
bash shop setup
bash shop api
~~~

Leave the API running. In another terminal in the same folder run

~~~bash
bash shop web
~~~

Open http://127.0.0.1:5173. Compare it with http://127.0.0.1:5080/api/catalog. The page lists Alex, Nick and John, nine main services, five extras and seven days. The API also supplies a virtual any-barber choice. Haircut is €14 for 30 minutes. Grey Hair Coverage - Hair adds €5–€10 and 20 minutes.

The initial EF migration is already included. Setup applies it and creates a per-copy Compose project with its own persistent volume. Keep database/.env private and retain it between runs. To restart after stopping, use bash shop start and the same API and web commands.

On a new database, EF may log a failed read of the missing `__EFMigrationsHistory` table before creating it. Check for the subsequent `Applying migration` and `Setup complete` messages. If setup exits with an error, resolve it before starting the API.

## Check the implementation

With Docker running, use these commands from the same directory.

~~~bash
bash shop check
bash shop test
~~~

The first checks for model changes missing a migration. The second runs ESLint, a production build, unit and API tests and Playwright in Chromium. The integration and browser suites use disposable PostgreSQL 17 containers. Leave ports 15080 and 15173 free for Playwright. The GitHub Actions workflow runs the suites on pull requests and pushes to main.

To check recovery with the API and frontend running, open a third terminal and run

~~~bash
bash shop stop
curl -i http://127.0.0.1:5080/health
curl -i http://127.0.0.1:5080/health/db
~~~

Expect 200 and 503 respectively. Refresh the page to see the catalog error. Run `bash shop start` and click **Try again**. The catalog should return without another page reload.

To inspect the local database, run `bash shop db`, then use the following PostgreSQL commands.

~~~sql
SELECT * FROM "Barbers" ORDER BY "Id";
SELECT "Category", COUNT(*) FROM "Services" GROUP BY "Category";
\q
~~~

Stop the API and web processes with Control+C. Run `bash shop stop` to stop the database and keep its volume. Repeat setup after changing dependencies or applying additional migrations. Use `bash shop migration NameOfChange` only after a new model change.

## Scope and provenance

The catalog entities, seed data, schedule, contracts, repository and service are adapted from the existing Animal Cuts 2000 project. Codex assembled this preview from the AC-01 working copy and implemented the catalog-only context and migration, setup, UI integration and tests. The archive excludes repository history, local credentials, installed dependencies and build results.
