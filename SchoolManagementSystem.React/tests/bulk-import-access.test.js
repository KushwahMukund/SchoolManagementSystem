import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import test from 'node:test';

test('App.jsx protects /bulk-import route with adminOnly', () => {
  const appSrc = readFileSync(resolve(import.meta.dirname, '../src/App.jsx'), 'utf8');
  assert.match(
    appSrc,
    /path="\/bulk-import"[\s\S]*?<ProtectedRoute\s+adminOnly>\s*<BulkImportPage\s*\/>/
  );
});

test('Sidebar.jsx exposes Bulk Import only inside adminItems', () => {
  const sidebarSrc = readFileSync(resolve(import.meta.dirname, '../src/components/Sidebar.jsx'), 'utf8');
  const adminStart = sidebarSrc.indexOf('const adminItems');
  const teacherStart = sidebarSrc.indexOf('const teacherItems');
  const bulkIndex = sidebarSrc.indexOf("'/bulk-import'");

  assert.ok(adminStart >= 0 && teacherStart > adminStart);
  assert.ok(bulkIndex > adminStart && bulkIndex < teacherStart, 'Bulk Import link must be inside adminItems only');
  assert.equal(sidebarSrc.indexOf("'/bulk-import'", teacherStart), -1);
});

test('BulkImportPage.jsx imports showToast from toastSlice and targets admin API endpoints', () => {
  const pageSrc = readFileSync(resolve(import.meta.dirname, '../src/pages/BulkImportPage.jsx'), 'utf8');
  assert.match(pageSrc, /import\s+\{\s*showToast\s*\}\s+from\s+'\.\.\/store\/slices\/toastSlice'/);
  assert.match(pageSrc, /\/api\/bulkimport\/entities/);
  assert.match(pageSrc, /\/api\/bulkimport\/template\//);
  assert.match(pageSrc, /accept="\.xlsx,\.csv"/);
});

test('Chatbot floating launcher CSS is a compact 48x48 circle without visible text', () => {
  const css = readFileSync(resolve(import.meta.dirname, '../src/styles/app.css'), 'utf8');
  assert.match(css, /\.sms-chatbot-launcher\s*\{[^}]*width:\s*48px/s);
  assert.match(css, /\.sms-chatbot-launcher\s*\{[^}]*height:\s*48px/s);
  assert.match(css, /\.sms-chatbot-launcher\s*\{[^}]*border-radius:\s*50%/s);
  assert.match(css, /\.sms-chatbot-launcher-text\s*\{[^}]*display:\s*none/s);
});
