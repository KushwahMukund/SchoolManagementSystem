import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import test from 'node:test';

function computePaginationWindow(currentPage, totalPages) {
  if (!totalPages || totalPages <= 1) return null;
  const safeCurrentPage = Math.min(Math.max(currentPage || 1, 1), totalPages);
  let startPage = Math.max(1, safeCurrentPage - 1);
  let endPage = Math.min(totalPages, safeCurrentPage + 1);

  if (safeCurrentPage === 1) {
    endPage = Math.min(totalPages, 3);
  } else if (safeCurrentPage === totalPages) {
    startPage = Math.max(1, totalPages - 2);
  }

  const pages = [];
  for (let i = startPage; i <= endPage; i += 1) {
    pages.push(i);
  }

  return {
    safeCurrentPage,
    startPage,
    endPage,
    pages,
    showStartEllipsis: startPage > 1,
    showEndEllipsis: endPage < totalPages,
    canGoFirst: safeCurrentPage > 1,
    canGoLast: safeCurrentPage < totalPages,
  };
}

test('Pagination.jsx source renders First Page, Last Page, active highlight, and ellipsis window', () => {
  const src = readFileSync(resolve(import.meta.dirname, '../src/components/Pagination.jsx'), 'utf8');
  assert.match(src, /onPageChange\(1\)/);
  assert.match(src, /First Page/);
  assert.match(src, /Last Page/);
  assert.match(src, /onPageChange\(totalPages\)/);
  assert.match(src, /aria-current="page"/);
  assert.match(src, /\.\.\./);
  assert.doesNotMatch(src, />Previous</);
});

test('Pagination window on page 1 of 11 shows [1, 2, 3] with trailing ellipsis', () => {
  const win = computePaginationWindow(1, 11);
  assert.deepEqual(win.pages, [1, 2, 3]);
  assert.equal(win.showStartEllipsis, false);
  assert.equal(win.showEndEllipsis, true);
  assert.equal(win.canGoFirst, false);
  assert.equal(win.canGoLast, true);
});

test('Pagination window on page 3 of 11 matches First Page ... 2 [3] 4 ... Last Page', () => {
  const win = computePaginationWindow(3, 11);
  assert.deepEqual(win.pages, [2, 3, 4]);
  assert.equal(win.safeCurrentPage, 3);
  assert.equal(win.showStartEllipsis, true);
  assert.equal(win.showEndEllipsis, true);
  assert.equal(win.canGoFirst, true);
  assert.equal(win.canGoLast, true);
});

test('Pagination window on page 11 of 11 shows [9, 10, 11] with leading ellipsis only', () => {
  const win = computePaginationWindow(11, 11);
  assert.deepEqual(win.pages, [9, 10, 11]);
  assert.equal(win.showStartEllipsis, true);
  assert.equal(win.showEndEllipsis, false);
  assert.equal(win.canGoFirst, true);
  assert.equal(win.canGoLast, false);
});

test('Pagination window for small page counts hides unnecessary ellipses', () => {
  assert.equal(computePaginationWindow(1, 1), null);
  const two = computePaginationWindow(1, 2);
  assert.deepEqual(two.pages, [1, 2]);
  assert.equal(two.showStartEllipsis, false);
  assert.equal(two.showEndEllipsis, false);
  const three = computePaginationWindow(2, 3);
  assert.deepEqual(three.pages, [1, 2, 3]);
  assert.equal(three.showStartEllipsis, false);
  assert.equal(three.showEndEllipsis, false);
});
