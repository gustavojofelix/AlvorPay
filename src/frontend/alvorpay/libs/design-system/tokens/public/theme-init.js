// Runs before the first paint, so that a dark-theme user never sees a white flash.
// A separate file keeps a strict content security policy possible. The key is in storage-keys.ts.
(function () {
  let choice = null;
  try {
    choice = localStorage.getItem('alvorpay.theme');
  } catch {
    // Storage is blocked: follow the system.
  }
  const dark =
    choice === 'dark' || (choice !== 'light' && matchMedia('(prefers-color-scheme: dark)').matches);
  document.documentElement.dataset.theme = dark ? 'dark' : 'light';
})();
