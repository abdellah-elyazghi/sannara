// Pages communes au site et à l'application : radar des pièges, étapes, arnaques récentes, guide et quiz.
(function () {
  'use strict';

  const BLIPS = [[76, -62], [52, 8], [78, 42], [50, 118], [80, 160], [62, -132]]; // distance, angle

  // Le texte n'est jamais lu comme du HTML : un message suspect ne peut pas agir sur la page.
  function el(tag, props = {}, ...children) {
    const node = document.createElement(tag);
    for (const [key, value] of Object.entries(props)) {
      if (value === undefined || value === false) continue;
      if (key.startsWith('on')) node.addEventListener(key.slice(2), value);
      else if (key === 'style') for (const [name, v] of Object.entries(value)) node.style.setProperty(name, v);
      else node.setAttribute(key, value === true ? '' : value);
    }
    node.append(...children.flat().filter((c) => c !== null && c !== undefined && c !== false));
    return node;
  }

  const button = (text, onclick, props = {}) => el('button', { type: 'button', class: 'b2', onclick, ...props }, text);
  const focusTitle = (page) => page.querySelector('h1')?.focus({ preventScroll: true });
  const outside = (href, text) => el('a', { href, target: '_blank', rel: 'noopener noreferrer' }, text);

  // ---------- Radar des pièges ----------

  let picked = -1;
  function radar(points, name, text, t) {
    const show = () => {
      [...points.children].forEach((b, i) => b.setAttribute('aria-pressed', i === picked));
      const [a, b] = t.blips[picked] ?? [t.blip0, t.blip0t];
      name.textContent = a;
      text.textContent = b;
    };
    points.replaceChildren(...t.blips.map(([label], i) => {
      const [distance, angle] = BLIPS[i], radian = angle * Math.PI / 180;
      const pick = () => { if (picked !== i) { picked = i; show(); } };
      return el('button', {
        type: 'button', class: 'point', onclick: pick, onmouseenter: pick, onfocus: pick,
        style: { left: 50 + distance / 2 * Math.cos(radian) + '%', top: 50 + distance / 2 * Math.sin(radian) + '%' },
      }, el('i', { style: { 'animation-delay': (((angle + 450) % 360) / 60).toFixed(2) + 's' } }), el('span', {}, label));
    }));
    show();
  }

  // Le faisceau suit la souris.
  function follow(zone, beam) {
    zone.addEventListener('pointermove', (e) => {
      if (e.pointerType !== 'mouse') return;
      const box = zone.getBoundingClientRect();
      beam.style.animation = 'none';
      beam.style.transform = `rotate(${Math.atan2(e.clientY - box.top - box.height / 2, e.clientX - box.left - box.width / 2) * 180 / Math.PI + 90}deg)`;
    });
    zone.addEventListener('pointerleave', () => beam.removeAttribute('style'));
  }

  // ---------- Étapes et arnaques ----------

  const steps = (list, t) => list.replaceChildren(...t.steps.map(([a, b], i) => el('li', {}, el('b', {}, i + 1), el('p', {}, el('b', {}, a), b))));

  function scams(section, t) {
    // Une arnaque de plus d'un an n'est plus affichée.
    const recent = t.sc.filter((s) => Date.now() - new Date(s[5]).getTime() < 366 * 864e5);
    section.hidden = !recent.length;
    section.replaceChildren(el('h2', {}, t.scams), el('p', { class: 'doux' }, t.scamsNote),
      ...recent.map(([date, a, b, source, url]) => el('div', { class: 'arnaque' }, el('b', {}, date), el('span', {}, el('b', {}, a), b), outside(url, source))));
  }

  // ---------- Guide ----------

  let chosen = 0;
  const checked = new Set();
  function guide(page, t) {
    const list = t.cases[chosen][1], key = (i) => chosen + '-' + i;
    const progress = el('p', { class: 'g-avance', role: 'status' });
    const count = () => { progress.textContent = t.done(list.filter((_, i) => checked.has(key(i))).length, list.length); };
    count();
    const phone = (number, text) => el('p', {}, el('a', { class: 'num', href: 'tel:' + number }, number), ' ' + text);
    page.replaceChildren(el('h1', { tabindex: '-1' }, t.gTitle),
      el('div', { class: 'rang' }, t.cases.map(([name], i) => button(name, () => {
        chosen = i;
        guide(page, t);
        page.querySelectorAll('.rang .b2')[i].focus();
      }, { 'aria-pressed': String(i === chosen) }))),
      el('div', { class: 'g-corps' },
        el('div', {}, progress, list.map((text, i) => {
          const box = el('input', { type: 'checkbox', checked: checked.has(key(i)), onchange: () => { if (box.checked) checked.add(key(i)); else checked.delete(key(i)); count(); } });
          return el('label', { class: 'g-etape' }, box, el('span', {}, text));
        })),
        el('aside', {}, el('h2', {}, t.nums), phone('19', t.police), phone('177', t.gend),
          el('p', {}, el('b', {}, outside('https://www.e-blagh.ma', 'e-blagh.ma')), el('br'), t.eblagh),
          el('p', {}, el('b', {}, t.bank), el('br'), t.bankTxt))));
  }

  // ---------- Quiz : 8 messages tirés au hasard ----------

  let game = null;
  function newGame(t) {
    const order = t.quiz.map((_, i) => i);
    for (let i = order.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [order[i], order[j]] = [order[j], order[i]];
    }
    game = { order: order.slice(0, 8), at: 0, good: 0, answer: null };
  }

  function quiz(page, t) {
    if (!game) newGame(t);
    const again = () => quiz(page, t), title = el('h1', { tabindex: '-1' }, t.qTitle);
    if (game.at >= game.order.length) {
      page.replaceChildren(title, el('p', { class: 'q-score' }, `${game.good} / ${game.order.length}`), el('p', { class: 'fort' }, t.qEnd), el('p', {}, el('br')),
        button(t.retry, () => { newGame(t); again(); focusTitle(page); }, { class: 'b1' }));
      return;
    }
    const [text, trap, why] = t.quiz[game.order[game.at]], done = game.answer !== null;
    const say = (value) => () => { game.answer = value === Boolean(trap); if (game.answer) game.good++; again(); page.querySelector('.b1').focus(); };
    page.replaceChildren(title, el('p', { class: 'q-compte' }, t.qCount(game.at + 1, game.order.length)), el('p', { class: 'bulle' }, text),
      el('div', { class: 'rang q-choix' }, button(t.trap, say(true), { disabled: done }), button(t.honest, say(false), { disabled: done })),
      el('div', { class: 'q-rep', role: 'status' }, done && [el('p', { class: 'fort' }, game.answer ? t.right : t.wrong), el('p', {}, why),
        button(t.next, () => { game.at++; game.answer = null; again(); focusTitle(page); }, { class: 'b1' })]));
  }

  // ---------- Page d'entrée ----------

  /** Affiche l'entrée deux secondes, puis le reste. */
  function entrance(screen, rest, skip, done) {
    let timer;
    const leave = () => { clearTimeout(timer); screen.hidden = true; rest.hidden = false; done(); };
    skip.onclick = leave;
    screen.hidden = false;
    rest.hidden = true;
    timer = setTimeout(leave, 2000);
  }

  globalThis.SannaraPages = { el, button, outside, focusTitle, radar, follow, steps, scams, guide, quiz, entrance };
})();
