import { test, expect } from '@playwright/test'

test('a visitor sees the staff and all services returned by the API', async ({ page }) => {
  const response = page.waitForResponse('/api/catalog')
  await page.goto('/')
  const result = await response
  expect(result.status()).toBe(200)
  const catalog = await result.json()
  expect(catalog.barbers).toHaveLength(4)
  expect(catalog.services.main).toHaveLength(9)
  expect(catalog.services.extra).toHaveLength(5)
  expect(catalog.openingHours).toHaveLength(7)
  await expect(page.getByRole('heading', { level: 1 })).toHaveText('Animal Cuts 2000')
  await expect(page.getByRole('list', { name: 'Barbers' }).getByRole('listitem')).toHaveText([
    'Alex — Master Barber', 'Nick — Senior Stylist', 'John — Beard Specialist',
  ])
  await expect(page.getByText('Any Available Barber')).toHaveCount(0)
  for (const [name, services] of [['Main services', catalog.services.main], ['Extras', catalog.services.extra]]) {
    const rows = page.getByRole('list', { name }).getByRole('listitem')
    await expect(rows).toHaveCount(services.length)
    await expect(rows).toContainText(services.map(service => service.name))
  }
})

test('fixed prices, price ranges, durations and Athens hours are visible', async ({ page }) => {
  await page.goto('/')
  for (const line of [
    'Haircut — €14.00 — 30 min',
    'Grey Hair Coverage - Hair — €5.00 – €10.00 — 20 min',
    'Monday — Closed', 'Tuesday — 09:00 – 20:00', 'Saturday — 09:00 – 18:00', 'Sunday — Closed',
  ]) {
    await expect(page.getByText(line, { exact: true })).toBeVisible()
  }
})

test('a failed catalog request can be retried without reloading', async ({ page }) => {
  await page.route('**/api/catalog', route => route.fulfill({ status: 503 }), { times: 1 })
  await page.goto('/')
  await expect(page.getByRole('alert')).toHaveText('Could not load the catalog.')
  await page.getByRole('button', { name: 'Try again' }).click()
  await expect(page.getByText('Haircut — €14.00 — 30 min', { exact: true })).toBeVisible()
  await expect(page.getByRole('alert')).toHaveCount(0)
})
