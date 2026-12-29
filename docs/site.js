// Pages du site : affichage, langue, thème, historique. L'analyse est dans moteur.js.
(function () {
  'use strict';

  const $ = (id) => document.getElementById(id);
  const pages = globalThis.SannaraPages;
  const { el, button, focusTitle } = pages;
  const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;

  const EXAMPLES = [
    'https://colis.com-suivi.top/fr',
    'CIH : votre compte sera suspendu aujourd’hui. Confirmez vos informations et votre code : https://cihbank-verification.test/login',
    'Ministère de la Justice : amende routière impayée. Payez aujourd’hui : https://amende-justice.test/paiement',
    'Bonjour papa, mon téléphone est cassé. Écris-moi sur mon nouveau numéro, c’est urgent.',
    'Votre colis arrive demain entre 9 h et 12 h. Aucune action nécessaire.',
  ];
  const DOTS = [[-55, 19, '#FF8A80'], [65, 28, '#FFB26B'], [165, 34, '#FFD98A'], [-140, 38, '#8ADBD0'], [15, 39, '#C9B8FF']];

  // ---------- Petits outils ----------

  // Le stockage peut être interdit par le navigateur : le site marche sans.
  const store = {
    get(key, area = 'localStorage') { try { return window[area].getItem('sannara-' + key); } catch { return null; } },
    set(key, value, area = 'localStorage') { try { window[area].setItem('sannara-' + key, value); } catch { /* tant pis */ } },
    remove(key) { try { localStorage.removeItem('sannara-' + key); } catch { /* tant pis */ } },
  };

  const MAX_HISTORY = 30;
  const isResult = (r) => r && typeof r.text === 'string' && Array.isArray(r.hosts) && Array.isArray(r.signals)
    && r.signals.every((s) => globalThis.SANNARA_TEXTES.fr.proofs[s.rule] && Array.isArray(s.ranges));
  function readHistory() {
    try {
      const list = JSON.parse(store.get('historique') ?? '[]');
      return Array.isArray(list) ? list.filter((h) => Number.isFinite(h.score) && Number.isFinite(h.date)).filter((h) => isResult(h.result)).slice(0, MAX_HISTORY) : []; // sans message gardé, une analyse ne peut pas être revue
    } catch { return []; }
  }

  const state = {
    lang: store.get('langue') ?? (/^fr/i.test(navigator.language) || !/^en/i.test(navigator.language) ? 'fr' : 'en'),
    dark: (store.get('theme') ?? (matchMedia('(prefers-color-scheme: dark)').matches ? 'sombre' : 'clair')) === 'sombre',
    result: null, expert: false, history: readHistory(), image: null, saved: null,
    help: null,
  };
  let t, timers = [];

  const kindName = (key) => t.kinds[key]?.[0];
  const locale = () => (state.lang === 'fr' ? 'fr-FR' : 'en-GB');

  // ---------- Langue, thème, menu ----------

  function drawAll() {
    t = globalThis.SANNARA_TEXTES[state.lang];
    document.documentElement.lang = state.lang;
    document.documentElement.className = state.dark ? 'sombre' : 'clair';
    document.title = t.titre;
    for (const node of document.querySelectorAll('[data-t]')) node.textContent = t[node.dataset.t];
    for (const node of document.querySelectorAll('[data-label]')) node.setAttribute('aria-label', t[node.dataset.label]);
    $('message').placeholder = t.place;
    $('theme').textContent = state.dark ? t.light : t.dark;
    $('langue').lang = state.lang === 'fr' ? 'en' : 'fr';
    setMenu(false);
    pages.radar($('points'), $('piege-nom'), $('piege-texte'), t);
    pages.steps($('etapes'), t);
    pages.scams($('arnaques'), t);
    pages.guide($('p-guide'), t);
    pages.quiz($('p-quiz'), t);
    drawForm(); drawResult(); drawHistory(); drawAbout();
  }

  function setMenu(open) {
    $('nav').classList.toggle('ouvert', open);
    $('menu').setAttribute('aria-expanded', open);
    $('menu').textContent = open ? t.close : t.menuLabel;
  }

  // ---------- Formulaire ----------

  function drawForm() {
    $('exemples').replaceChildren(...t.ex.map((name, i) => button(name, () => {
      $('message').value = EXAMPLES[i];
      help(null);
      $('message').focus();
    })));
    help(state.help);
  }

  function help(key) {
    state.help = key;
    $('aide').textContent = key ? t[key] : '';
    $('message').toggleAttribute('aria-invalid', key === 'empty' || key === 'badUrl');
    $('aide').classList.toggle('doux', key === 'reading');
  }

  async function paste() {
    try {
      $('message').value = await navigator.clipboard.readText();
      help(null);
    } catch { help('noPaste'); }
    $('message').focus();
  }

  function submit(event) {
    event.preventDefault();
    const text = $('message').value;
    if (!text.trim()) { help('empty'); $('message').focus(); return; }

    const result = globalThis.Sannara.analyze(text);
    if (!result) { help('badUrl'); $('message').focus(); return; }
    accept(result);
  }

  async function addFile(file) {
    if (!file) return;
    help('reading');
    try {
      const read = await globalThis.SannaraFichiers.read(file);
      if (read.document) { accept(globalThis.Sannara.analyzeDocument(read.document)); return; }
      $('message').value = read.text; // contenu d'un QR code
      const result = globalThis.Sannara.analyze(read.text);
      if (result) accept(result); else help('badUrl');
    } catch (error) {
      help(t[error?.code] ? error.code : 'fileBroken');
    } finally {
      $('fichier').value = '';
    }
  }

  function accept(result) {
    help(null);
    result.date = Date.now();
    state.result = result;
    state.image = null;
    state.saved = null;
    state.history = [{ date: result.date, score: result.score, type: result.type, kind: result.score >= 30 ? mainKind(result) : null, result }, ...state.history].slice(0, MAX_HISTORY);
    store.set('historique', JSON.stringify(state.history));
    drawResult();
    drawHistory();
    search(result);
  }

  // Le radar tourne un instant et montre les points trouvés.
  function search(result) {
    show('recherche');
    $('zone').scrollIntoView({ block: 'start' });
    const wait = calm ? 0 : 1;
    const dots = result.signals.slice(0, DOTS.length);
    $('trouves').replaceChildren();
    timers = dots.map((signal, i) => setTimeout(() => {
      const [angle, distance, color] = DOTS[i], radian = angle * Math.PI / 180, size = 44 + signal.points;
      $('trouves').append(el('b', {
        class: 'trouve',
        style: { left: 50 + distance * Math.cos(radian) + '%', top: 50 + distance * Math.sin(radian) + '%', width: size + 'px', height: size + 'px', margin: -size / 2 + 'px', background: color },
      }, '+' + signal.points));
    }, wait * (350 + i * 220)));
    timers.push(setTimeout(() => {
      show('resultat');
      $('titre-resultat').focus({ preventScroll: true });
      $('zone').scrollIntoView({ block: 'start' });
    }, wait * (800 + dots.length * 220)));
  }

  function show(part) {
    timers.forEach(clearTimeout);
    for (const id of ['formulaire', 'recherche', 'resultat']) $(id).hidden = id !== part;
    $('suite').hidden = part !== 'formulaire';
  }

  // ---------- Résultat ----------

  function mainKind(result) {
    return globalThis.SANNARA_SCENARIOS[result.signals[0]?.rule] ?? 'link';
  }

  function describe(signal) {
    const [name, why] = t.proofs[signal.rule];
    const fill = (text) => text.replace('{v}', signal.value);
    return { name: fill(name), why: fill(typeof why === 'string' ? why : why[signal.value]) };
  }

  function titleOf(result) {
    if (result.level === 'low') return result.signals.length ? t.weak : t.clean;
    return t.likely[result.level] + kindName(mainKind(result));
  }

  const adviceOf = (result) => (result.level === 'low' ? t.lowWarn : t.kinds[mainKind(result)][1]);

  // Découpe le message : chaque morceau sait quelles preuves le concernent.
  function pieces(result) {
    const text = result.text, owners = Array.from({ length: text.length }, () => []);
    result.signals.forEach((s, i) => s.ranges.forEach(([from, to]) => {
      for (let at = from; at < to; at++) if (!owners[at].includes(i)) owners[at].push(i);
    }));
    const list = [];
    for (let at = 0; at < text.length; at++) {
      const last = list.at(-1);
      if (last && last.owners.join() === owners[at].join()) last.text += text[at];
      else list.push({ text: text[at], owners: owners[at] });
    }
    return list;
  }

  function drawText(result, from = 0, to = result.text.length) {
    const list = pieces({ text: result.text.slice(from, to), signals: result.signals.map((s) => ({ ranges: s.ranges.filter((r) => r[0] >= from && r[1] <= to).map((r) => [r[0] - from, r[1] - from]) })) });
    return list.map((piece, i) => {
      // Le lien est affiché désamorcé : impossible de cliquer dessus par erreur.
      const text = globalThis.Sannara.disarm(piece.text);
      if (!piece.owners.length) return text;
      const ends = piece.owners.filter((o) => !list[i + 1]?.owners.includes(o));
      const mark = el('mark', { 'data-n': piece.owners.join(' '), style: { '--c': color(piece.owners[0]) } }, text);
      if (ends.length) mark.append(el('sup', {}, ends.map((o) => o + 1).join(', ')));
      return mark;
    });
  }

  const color = (i) => `var(--c${i % 5 + 1})`;

  function highlight(n) {
    for (const m of $('resultat').querySelectorAll('mark')) m.classList.toggle('vu', m.dataset.n.split(' ').includes(String(n)));
    [...$('resultat').querySelectorAll('.preuve')].forEach((p, i) => p.classList.toggle('vu', i === n));
  }

  function drawResult() {
    const r = state.result;
    if (!r) return;

    const proofs = r.signals.map((s, i) => {
      const { name, why } = describe(s), on = () => highlight(i), off = () => highlight(-1);
      return el('button', { type: 'button', class: 'preuve', style: { '--c': color(i) }, onclick: on, onmouseenter: on, onfocus: on, onmouseleave: off, onblur: off },
        el('b', {}, i + 1), el('span', {}, el('b', {}, name), el('span', {}, why)), el('b', {}, '+' + s.points));
    });

    const text = el('div', {}, ...drawMessage(r));
    text.addEventListener('mouseover', (e) => { const m = e.target.closest('mark'); highlight(m ? Number(m.dataset.n.split(' ')[0]) : -1); });
    text.addEventListener('mouseleave', () => highlight(-1));

    const mode = (expert) => () => { state.expert = expert; drawResult(); };
    $('resultat').className = r.level;
    $('resultat').replaceChildren(
      el('div', { class: 'r-tete' }, el('p', { class: 'niveau' }, t.levels[r.level]),
        el('div', { class: 'rang' }, button(t.simple, mode(false), { 'aria-pressed': String(!state.expert) }), button(t.expert, mode(true), { 'aria-pressed': String(state.expert) }))),
      el('div', { class: 'r-score' }, el('span', { class: 'chiffre', 'aria-label': r.score + ' / 100' }, r.score), el('h2', { id: 'titre-resultat', tabindex: '-1' }, titleOf(r))),
      el('div', { class: 'r-corps' },
        el('div', {}, text, el('p', { class: 'conseil' }, adviceOf(r)), ...notesOf(r).map((note) => el('p', { class: 'note' }, note))),
        el('div', {}, ...(proofs.length ? proofs : [el('p', { class: 'fort' }, t.noProof)]))),
      state.expert ? el('div', { class: 'cadre' }, el('h3', {}, t.tech), ...[
        [t.tk[0], t.types[r.type]],
        [t.tk[1], r.hosts.map((h) => h.replaceAll('.', '[.]')).join(', ') || t.none],
        [t.tk[2], r.signals.map((s) => s.rule).join(', ') || t.none],
        [t.tk[3], t.th],
      ].map(([a, b]) => el('div', { class: 'ligne' }, el('b', {}, a), el('span', {}, b)))) : '',
      el('div', { class: 'rang actions' }, el('a', { class: 'b1', href: '#guide' }, t.already), button(t.pdf, savePdf), el('a', { class: 'b2', href: whatsappLink(r), target: '_blank', rel: 'noopener noreferrer' }, t.wa), button(t.share, share), button(t.again, restart)),
      el('p', { class: 'note', role: 'status', id: 'etat' }, state.saved ? t[state.saved] : t.waNote),
      el('div', { id: 'image', class: 'image', 'aria-live': 'polite' }));
    drawImage();
  }

  function drawMessage(r) {
    const paragraph = (from, to) => el('p', { class: 'texte' + (r.type === 'Document' || r.text.length > 220 ? ' long' : ''), dir: 'auto' }, ...drawText(r, from, to));
    if (r.type !== 'Document') return [paragraph(0, r.text.length)];
    return [
      el('p', { class: 'doux' }, r.name),
      el('h3', { class: 'sous' }, t.docLinks), r.split ? paragraph(0, r.split - 1) : el('p', {}, t.docNoLink),
      ...(r.text.length > r.split ? [el('h3', { class: 'sous' }, t.docText), paragraph(r.split, r.text.length)] : []),
    ];
  }

  function notesOf(r) {
    if (r.type !== 'Document') return r.cut ? [t.cut] : [];
    return [r.scan && t.docScan, r.cut && t.docCut].filter(Boolean);
  }

  function restart() {
    state.result = null;
    $('message').value = '';
    drawHistory();
    show('formulaire');
    $('message').focus({ preventScroll: true });
    $('zone').scrollIntoView({ block: 'start' });
  }

  // ---------- Image à partager : le score et le type de piège, jamais le message ----------

  async function share() {
    const r = state.result, title = titleOf(r);
    const blob = await globalThis.SannaraPartage.image({ score: r.score, level: r.level, levelName: t.levels[r.level], title, foot: t.shareFoot });
    if (state.image) URL.revokeObjectURL(state.image.url);
    state.image = { blob, url: URL.createObjectURL(blob), lang: state.lang, alt: `${r.score} / 100. ${title}` };
    drawImage();
    $('image')?.scrollIntoView({ block: 'nearest' });
  }

  function drawImage() {
    const image = state.image;
    if (!image || image.lang !== state.lang) { $('image').replaceChildren(); return; }
    const file = new File([image.blob], 'sannara.png', { type: 'image/png' });
    $('image').replaceChildren(el('img', { src: image.url, alt: image.alt, width: 1080, height: 1080, style: { height: 'auto' } }),
      el('div', { class: 'rang' }, button(t.shareSave, () => save(image.blob, 'sannara.png')),
        navigator.canShare?.({ files: [file] }) && button(t.shareSend, () => navigator.share({ files: [file] }).catch(() => {}))),
      el('p', { class: 'doux' }, t.shareNote));
  }

  // ---------- WhatsApp et PDF ----------

  const whatsappLink = (r) => globalThis.SannaraPartage.whatsapp({
    score: r.score, levelName: t.levels[r.level], title: titleOf(r), hosts: r.hosts, sites: [t.waSite, t.waSites], advice: adviceOf(r),
    proofs: r.signals.map((s) => { const { name, why } = describe(s); return `${name}. ${why}`; }),
  });

  const longDate = (date) => new Date(date).toLocaleString(locale(), { dateStyle: 'long', timeStyle: 'short' });

  async function savePdf() {
    const r = state.result, isDocument = r.type === 'Document';
    const steps = r.level === 'low' ? [adviceOf(r)] : [adviceOf(r), ...t.cases[0][1]];
    try {
      const blob = await globalThis.SannaraRapport.build({
        score: r.score, level: r.level, levelName: t.levels[r.level], title: titleOf(r), date: t.from + longDate(r.date), foot: t.repFoot,
        sections: [
          { title: isDocument ? t.repFile : t.repMsg, text: (isDocument ? r.name + '\n' : '') + globalThis.Sannara.disarm(r.text).trim() },
          r.signals.length ? { title: t.repProof, proofs: r.signals.map((s) => ({ ...describe(s), points: s.points })) } : { title: t.repProof, list: [t.noProof] },
          { title: t.repDo, list: steps },
        ],
      });
      state.saved = await save(blob, `sannara-${r.score}-${new Date(r.date).toISOString().slice(0, 10)}.pdf`) ? 'repSaved' : 'repFailed';
    } catch (error) { console.error(error); state.saved = 'repFailed'; }
    if ($('etat')) $('etat').textContent = t[state.saved];
  }

  async function save(blob, name) {
    const url = URL.createObjectURL(blob);
    el('a', { href: url, download: name }).click();
    setTimeout(() => URL.revokeObjectURL(url), 60000);
    return true;
  }

  // ---------- Historique ----------

  function drawHistory() {
    const list = state.history;
    $('historique').hidden = !list.length;
    if (!list.length) return;
    const wipe = () => { state.history = []; store.remove('historique'); drawHistory(); };
    $('historique').replaceChildren(
      el('div', { class: 'r-tete' }, el('h3', {}, t.hist), button(t.wipe, wipe)),
      el('p', { class: 'doux' }, `${t.histStat(list.length, list.filter((h) => h.score >= 30).length)}. ${t.histNote}`),
      ...list.map((h) => {
        const kind = kindName(h.kind) ?? t.levels.low.toLowerCase();
        const start = (h.type === 'Document' ? h.result.name : globalThis.Sannara.disarm(h.result.text)).replace(/\s+/g, ' ').slice(0, 90);
        const label = `${t.types[h.type] ?? ''} : ${kind}`;
        const line = [el('b', {}, h.score), el('span', {}, el('b', {}, label), start && ' ' + start),
          el('time', { datetime: new Date(h.date).toISOString() }, new Date(h.date).toLocaleDateString(locale(), { day: 'numeric', month: 'short' })), el('i', { 'aria-hidden': 'true' }, '›')];
        return el('button', { type: 'button', class: 'h-ligne ' + h.result.level, 'aria-current': h.result === state.result && 'true', onclick: () => reopen(h.result) }, ...line);
      }));
  }

  function reopen(result) {
    state.result = result;
    state.image = null;
    state.saved = null;
    drawResult();
    drawHistory();
    show('resultat');
    $('zone').scrollIntoView({ block: 'start' });
    $('titre-resultat').focus({ preventScroll: true });
  }

  // ---------- À propos ----------

  function drawAbout() {
    $('p-a-propos').replaceChildren(el('h1', { tabindex: '-1' }, t.nAbout), el('p', { class: 'chapeau' }, t.aIntro),
      ...t.ab.map(([a, b]) => el('div', { class: 'a-bloc' }, el('h2', {}, a), el('p', {}, b))),
      el('p', { class: 'a-lien' }, el('a', { href: 'https://github.com/abdellah-elyazghi', target: '_blank', rel: 'noopener noreferrer' }, t.gh)));
  }

  // ---------- Navigation ----------

  function route(first) {
    const name = location.hash.slice(1) || 'accueil';
    if (name === 'contenu') return;
    const page = ['guide', 'quiz', 'a-propos'].includes(name) ? name : 'accueil';
    for (const p of document.querySelectorAll('.page')) p.hidden = p.id !== 'p-' + page;
    for (const a of document.querySelectorAll('nav .nv')) a.toggleAttribute('aria-current', a.hash === '#' + name);
    setMenu(false);
    if (name === 'analyse') $('zone').scrollIntoView({ block: 'start' });
    else if (!first) { scrollTo({ top: 0, behavior: 'instant' }); focusTitle($('p-' + page)); }
  }

  // ---------- Entrée ----------

  const enter = () => pages.entrance($('entree'), $('site'), $('passer'), () => { store.set('entree', '1', 'sessionStorage'); route(true); });

  // ---------- Départ ----------

  drawAll();
  $('formulaire').addEventListener('submit', submit);
  $('message').addEventListener('keydown', (e) => { if (e.key === 'Enter' && (e.ctrlKey || e.metaKey)) $('formulaire').requestSubmit(); });
  $('message').addEventListener('input', () => { if (state.help) help(null); });
  $('coller').hidden = !navigator.clipboard?.readText;
  $('coller').addEventListener('click', paste);
  $('fichier').addEventListener('change', () => addFile($('fichier').files[0]));
  // Un fichier peut aussi être déposé sur le formulaire, ou collé.
  const drop = (on) => (e) => { if (e.dataTransfer?.types.includes('Files')) { e.preventDefault(); $('formulaire').classList.toggle('depot', on); if (e.type === 'drop') addFile(e.dataTransfer.files[0]); } };
  $('formulaire').addEventListener('dragover', drop(true));
  $('formulaire').addEventListener('dragleave', drop(false));
  $('formulaire').addEventListener('drop', drop(false));
  $('message').addEventListener('paste', (e) => { const file = e.clipboardData?.files[0]; if (file) { e.preventDefault(); addFile(file); } });
  $('vider').addEventListener('click', () => { $('message').value = ''; help(null); $('message').focus(); });
  $('menu').addEventListener('click', () => setMenu($('menu').getAttribute('aria-expanded') !== 'true'));
  $('nav').addEventListener('click', (e) => { if (e.target.closest('a')) setMenu(false); });
  $('langue').addEventListener('click', () => { state.lang = state.lang === 'fr' ? 'en' : 'fr'; store.set('langue', state.lang); drawAll(); });
  $('theme').addEventListener('click', () => { state.dark = !state.dark; store.set('theme', state.dark ? 'sombre' : 'clair'); drawAll(); });
  $('revoir').addEventListener('click', () => { location.hash = 'accueil'; enter(); });
  for (const a of document.querySelectorAll('a[href="#analyse"]')) a.addEventListener('click', () => { if (location.hash === '#analyse') route(); });
  pages.follow($('radar'), $('faisceau'));
  addEventListener('hashchange', () => route(false));

  if (calm || location.hash || store.get('entree', 'sessionStorage')) route(true);
  else enter();
})();
