import { test, expect } from '@playwright/test';

test('client loads', async ({page}) => {
  await page.goto('/');
  await expect(page).toHaveTitle(/Travelplanerclient/);
})
