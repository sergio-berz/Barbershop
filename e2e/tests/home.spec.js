import { test, expect } from '@playwright/test'

const profiles = [
  ['Alex', 'Otter', 'Clean fades', 'bathroom mirror', 'Silver flip phone'],
  ['Nick', 'Cat', 'Textured layers', 'MySpace', 'A mix CD'],
  ['John', 'Fox', 'Beard shaping', 'hot towels', 'See-through orange MP3 player'],
]

for (const width of [390, 1440]) {
  test('visitors can explore the shop and all profiles at ' + width + 'px', async ({ page }) => {
    await page.setViewportSize({ width, height: 844 })
    await page.goto('/')
    await expect(page.getByRole('heading', { name: 'Meet the barbers' })).toBeVisible()
    await page.evaluate(() => document.fonts.ready)
    await expect(page.getByText(/one secondhand barber chair/)).toBeVisible()
    await expect(page.getByText('12 Ermou Street, Athens')).toBeVisible()
    await expect(page.getByRole('link', { name: '+30 210 000 0000' })).toHaveAttribute('href', 'tel:+302100000000')
    await expect(page.getByRole('contentinfo')).toContainText('Athens, Greece')
    expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBeLessThanOrEqual(width)

    for (const [name, species, specialty, bio, favorite] of profiles) {
      const card = page.getByRole('button', { name: new RegExp(name, 'i') })
      await card.focus()
      await page.keyboard.press('Enter')
      const dialog = page.getByRole('dialog', { name: new RegExp(name) })
      await expect(dialog).toBeVisible()
      for (const detail of [species, specialty, bio, favorite]) {
        await expect(dialog).toContainText(detail)
      }
      await expect(dialog.getByRole('link')).toHaveAttribute('href',
        'https://www.instagram.com/animalcuts2000.' + name.toLowerCase() + '/')
      await expect(dialog.getByRole('button', { name: 'Book with ' + name })).toBeDisabled()
      expect(await dialog.evaluate(el => el.scrollWidth <= el.clientWidth)).toBe(true)
      if (name === 'Nick') await dialog.getByRole('button', { name: 'Close dialog' }).click()
      else await page.keyboard.press('Escape')
      await expect(dialog).toHaveCount(0)
      await expect(card).toBeFocused()
    }
    for (const name of ['Contact', 'Log in', 'Book now']) {
      await expect(page.getByRole('button', { name, exact: true })).toBeDisabled()
    }
    await page.getByRole('link', { name: 'Our services', exact: true }).click()
    await expect(page.getByRole('heading', { name: 'Main services' })).toBeInViewport()
  })
}

test('the homepage follows changed catalog hours instead of hardcoding the week', async ({ page }) => {
  await page.route('**/api/catalog', async route => {
    const response = await route.fetch()
    const catalog = await response.json()
    catalog.openingHours.find(day => day.day === 'Friday').closesAt = '19:00'
    await route.fulfill({ response, json: catalog })
  })
  await page.goto('/')
  const hours = page.getByRole('list', { name: 'Opening hours' })
  await expect(hours).toContainText('Tuesday – Thursday')
  await expect(hours.getByRole('listitem').filter({ hasText: 'Friday' })).toContainText('09:00 – 19:00')
})
