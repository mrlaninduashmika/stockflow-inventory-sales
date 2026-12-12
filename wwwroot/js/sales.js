'use strict';
const form = document.querySelector('#checkout');
const lines = document.querySelector('#sale-lines');
const template = document.querySelector('#line-template');
const add = document.querySelector('#add-line');
const format = new Intl.NumberFormat('en-LK', {minimumFractionDigits: 2, maximumFractionDigits: 2});
function refresh() {
  let total = 0;
  const rows = [...lines.querySelectorAll('.sale-line')];
  const selected = rows.map(row => row.querySelector('select').value).filter(Boolean);
  rows.forEach((row, index) => {
    const select = row.querySelector('select');
    const qty = row.querySelector('input');
    const option = select.selectedOptions[0];
    row.querySelectorAll('[data-field]').forEach(el => el.name = `Lines[${index}].${el.dataset.field}`);
    const stock = Number(option?.dataset.stock || 1000000);
    qty.max = stock;
    select.setCustomValidity(select.value && selected.filter(id => id === select.value).length > 1 ? 'Choose each product only once.' : '');
    const amount = Number(option?.dataset.price || 0) * Math.max(0, Number(qty.value) || 0);
    row.querySelector('.line-total').textContent = format.format(amount);
    row.querySelector('.remove-line').disabled = rows.length === 1;
    total += amount;
  });
  document.querySelector('#grand-total').textContent = format.format(total);
  add.disabled = rows.length >= 50;
}
add.addEventListener('click', () => { if (lines.children.length < 50) { lines.append(template.content.cloneNode(true)); refresh(); } });
lines.addEventListener('click', e => { const button = e.target.closest('.remove-line'); if (button && lines.children.length > 1) { button.closest('.sale-line').remove(); refresh(); } });
lines.addEventListener('input', refresh);
lines.addEventListener('change', refresh);
form.addEventListener('submit', e => { refresh(); if (!form.checkValidity()) { e.preventDefault(); form.reportValidity(); return; } form.querySelector('button[type=submit]').disabled = true; });
refresh();
