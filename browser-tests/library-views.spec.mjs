import { test, expect } from "@playwright/test";

test("switches between grouped shelves and compact book lists", async ({ page }) => {
  test.setTimeout(90000);
  await page.goto("/soru-bankalari/", { waitUntil: "domcontentloaded" });
  await page.locator('[data-book-language-section][data-section-id="turkish"] [data-book-language-toggle]').click();
  const turkish = page.locator('[data-book-language-section][data-section-id="turkish"]');
  const shelfCards = turkish.locator(".book-shelf__track .book-card");
  const shelfSlugs = await shelfCards.evaluateAll((cards) => cards.map((card) => card.getAttribute("data-book-slug")));
  const cover = await shelfCards.first().boundingBox();
  expect(cover.width).toBeGreaterThan(113);
  expect(cover.width).toBeLessThan(116);
  await page.locator('[data-book-view="list"]').click();
  await expect(page.locator('[data-book-view="list"]')).toHaveAttribute("aria-pressed", "true");
  await expect(turkish.locator("[data-book-shelf-viewport]").first()).toBeHidden();
  const listLinks = turkish.locator("[data-book-list] .book-list__link");
  expect(await listLinks.evaluateAll((links) => links.map((link) => new URL(link.href).pathname.split("/").filter(Boolean).at(-1)))).toEqual(shelfSlugs);
  await expect(turkish.locator("[data-book-list] .book-card")).toHaveCount(0);
  await page.reload({ waitUntil: "domcontentloaded" });
  await expect(page.locator('[data-book-view="list"]')).toHaveAttribute("aria-pressed", "true");
  await expect(turkish.locator("[data-book-list]").first()).toBeVisible();
  await page.locator('[data-book-view="shelf"]').click();
  await expect(turkish.locator("[data-book-shelf-viewport]").first()).toBeVisible();
});
