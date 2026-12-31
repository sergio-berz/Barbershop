import { test, expect } from '@playwright/test';

test('a visitor sees the shop and all services returned through the Vite proxy', async ({ page }) => {
  const response = page.waitForResponse('/api/catalog');
  await page.goto('/');
  const catalog = await response;
  expect(catalog.status()).toBe(200);

  const { shopName, services } = await catalog.json();
  expect(shopName).toBe('Animal Cuts 2000');
  expect(services).toHaveLength(3);
  await expect(page.getByRole('heading', { level: 1 })).toHaveText(shopName);
  await expect(page.getByRole('listitem')).toHaveText(services);
});
