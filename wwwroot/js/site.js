'use strict';
const toggle = document.querySelector('.menu-toggle');
const sidebar = document.querySelector('.sidebar');
toggle?.addEventListener('click', () => {
  const open = sidebar?.classList.toggle('open') ?? false;
  toggle.setAttribute('aria-expanded', String(open));
});
document.addEventListener('keydown', event => {
  if (event.key === 'Escape') { sidebar?.classList.remove('open'); toggle?.setAttribute('aria-expanded', 'false'); }
});
document.querySelectorAll('form[data-confirm]').forEach(form => form.addEventListener('submit', e => {
  if (!window.confirm(form.dataset.confirm)) e.preventDefault();
}));
document.querySelector('#print-invoice')?.addEventListener('click', () => window.print());
