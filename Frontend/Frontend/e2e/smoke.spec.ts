import { test, expect } from '@playwright/test';

test('guest is redirected from profile to login', async ({ page }) => {
  await page.goto('/profile');
  await expect(page).toHaveURL(/\/login/);
});

test('language switch flips document direction', async ({ page }) => {
  await page.goto('/');
  await page.getByRole('button', { name: /العربية|Arabic/ }).first().click();
  await expect(page.locator('html')).toHaveAttribute('dir', 'rtl');
});
