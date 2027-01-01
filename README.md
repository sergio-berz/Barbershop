# Animal Cuts 2000 · AC-03

This version adds a responsive homepage, three barber profiles and grouped opening hours to the AC-02 catalog. It keeps the original images with a simpler layout. Services jumps to the existing price list. Contact, Log in, Book now and the individual booking buttons are intentionally disabled. The Instagram handles are demo values in `frontend/src/shopDetails.js`.

## Quick preview with an existing AC-02 API

If http://127.0.0.1:5080/api/catalog already returns the AC-02 catalog, leave it running. From this extracted folder, run the following commands with Node.js 24 or 26.

~~~bash
npm ci --prefix frontend
npm run dev --prefix frontend -- --port 5174
~~~

Open http://127.0.0.1:5174. This uses the existing API and database. Stop the preview with Control+C.

## Run the standalone project

Use Docker Desktop, .NET 10 SDK and Node.js 24 or 26 with npm. Allow downloads during setup. Free ports 5080, 5173 and 55435 first. If another copy is running, stop its API and frontend with Control+C and run `bash shop stop` from the folder that started its database. This preserves that copy’s data.

Open a terminal in the extracted folder containing `shop` and run

~~~bash
bash shop setup
bash shop api
~~~

Wait for the API, then open a second terminal in the same folder and run

~~~bash
bash shop web
~~~

Visit http://127.0.0.1:5173. Setup installs dependencies, creates a private `database/.env` and applies the included migration to a separate PostgreSQL 17 volume. Keep that file private and retain it between runs. On a new database the migration may initially report a missing history table. Wait for the migration and “Setup complete” before continuing.

## Check AC-03

1. At desktop width and 390 px, confirm the header, hero, all three portraits, story, address, phone, hours and footer fit without horizontal scrolling.
2. Open Alex, Nick and John by clicking or using Tab and Enter. Check the portrait, role, specialty, bio, 2000s favorite and Instagram target for each. Close with Escape or ×. Focus should return to the same card.
3. Confirm that Any Available Barber is absent from the team. Check Tuesday–Friday 09:00–20:00, Saturday 09:00–18:00 and Monday and Sunday closed.
4. Use Services and Our services. Both lead to nine main services and five extras. Check Haircut (€14, 30 min) and Grey Hair Coverage - Hair (€5–€10, 20 min). Confirm the future buttons are disabled.

After standalone setup, keep Docker running and leave ports 15080 and 15173 free. In another terminal run

~~~bash
bash shop check
bash shop test
~~~

The first checks for pending model changes. The second runs ESLint, a production build, xUnit unit and API integration tests and Playwright in Chromium. The integration and browser suites create disposable databases. To rerun just the homepage tests after setup, use `npm test --prefix e2e -- home.spec.js` with .NET 10 on your PATH.

To check recovery on the standalone copy, run `bash shop stop` with the API and frontend still running. Refresh and confirm the catalog error. Run `bash shop start` and select **Try again**. Staff, services and hours should return without another refresh.

Stop the API and frontend with Control+C and use `bash shop stop` to retain the volume. Next time, run `bash shop start`, then the API and web commands again. Use `bash shop db` to inspect the local database and `bash shop health` to check connectivity.

## Implementation notes

AC-02 provided the ASP.NET Core API, EF Core catalog and migration, Docker setup and test infrastructure. Codex adapted the original Animal Cuts 2000 artwork, barber details, shop story and schedule grouping for AC-03, implemented the simplified React homepage and updated the browser tests. The API supplies staff names, roles, prices, durations and hours. No new migration is needed.
