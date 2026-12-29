// Interface de l'application. L'analyse est faite par le serveur, en C#.
(async function () {
  'use strict';

  const $ = (id) => document.getElementById(id);
  const t = globalThis.SANNARA_TEXTES.fr;
  const pages = globalThis.SannaraPages;
  const compte = globalThis.SannaraCompte;
  const { el, button, focusTitle } = pages;
  const { hidden } = globalThis.SannaraPartage;
  const MAX_SIZE = 10 * 1024 * 1024;

  // Nom simple de chaque règle. L'explication précise vient du serveur.
  const RULES = {
    AUTH_DMARC_FAIL: 'Expéditeur probablement usurpé',
    AUTH_MISSING: 'Expéditeur non vérifié',
    DMARC_ABSENT: 'Domaine facile à usurper',
    SENDER_INVALID: 'Adresse d’expéditeur invalide',
    SENDER_IMPERSONATION: 'Nom d’expéditeur trompeur',
    SENDER_DECORATED: 'Symboles dans le nom d’expéditeur',
    REPLY_PATH_MISMATCH: 'La réponse part ailleurs',
    RECIPIENTS_HIDDEN: 'Destinataires masqués',
    TRUSTED_SENDER: 'Expéditeur habituel et vérifié',
    SUBJECT_PRESSURE: 'Pression dans l’objet',
    SUBJECT_MONEY: 'Somme d’argent dans l’objet',
    TEXT_OBFUSCATION: 'Texte déguisé',
    IMAGE_ONLY: 'Une image à la place du texte',
    ARCHIVE_LOCKED: 'Archive protégée par mot de passe',
    DOMAIN_RECENT_AGE: 'Site créé il y a quelques jours',
    DOMAIN_REPORTED: 'Site déjà signalé',
    DOMAIN_RISKY_TLD: 'Extension à risque',
  };
  // En mode Simple, ces preuves techniques sont dites avec des mots courants.
  const PLAIN = {
    AUTH_DMARC_FAIL: 'Votre messagerie a vérifié : le propriétaire de cette adresse n’a pas envoyé ce message.',
    AUTH_MISSING: 'Rien ne prouve que ce message vient bien de l’adresse affichée.',
    DMARC_ABSENT: 'Le propriétaire de cette adresse n’empêche pas les autres de l’utiliser.',
  };
  const whyOf = (s, expert = state.expert) => {
    const text = disarm((!expert && PLAIN[s.rule]) || s.evidence);
    // Une adresse garde ses minuscules, une phrase commence par une majuscule.
    return /^\S+\.\S/.test(text) ? text : text[0].toUpperCase() + text.slice(1);
  };
  const ruleName = (rule) => RULES[rule] ?? t.proofs[rule]?.[0] ?? rule;

  const NOT_EVALUATED = {
    AUTH_DMARC_FAIL: 'Usurpation de l’expéditeur : votre messagerie n’a laissé aucun résultat de vérification.',
    AUTH_MISSING: 'Identité de l’expéditeur : votre messagerie n’a laissé aucun résultat de vérification.',
    DMARC_ABSENT: 'Protection du domaine : votre messagerie n’a laissé aucun résultat de vérification.',
    SENDER_INVALID: 'Adresse d’expéditeur : absente de ce message Outlook.',
    SENDER_IMPERSONATION: 'Nom d’expéditeur : absent de ce message Outlook.',
    REPLY_PATH_MISMATCH: 'Adresse de réponse : expéditeur illisible.',
    DOMAIN_REPORTED: 'Sites déjà signalés : la liste n’est pas encore téléchargée.',
    DOMAIN_RECENT_AGE: 'Âge d’au moins un site : le registre ne le donne pas, ou n’a pas répondu.',
    DOC_ACTIVE_CONTENT: 'Contenu actif : un document est protégé, abîmé ou de format non lu.',
    TEXT_URGENCY_COERCION: 'Pression dans le texte : document illisible ou protégé.',
    LINK_TEXT_MISMATCH: 'Lien trompeur : document illisible ou protégé.',
  };

  const KINDS = {
    ...t.kinds,
    sender: ['un expéditeur qui se fait passer pour un autre', 'Ne répondez pas. Contactez la personne ou l’entreprise par un moyen que vous connaissez déjà.'],
    mail: ['un e-mail piégé', 'N’ouvrez ni les liens ni les pièces jointes. Vérifiez auprès de l’expéditeur, par un autre moyen.'],
  };
  const LOW_ADVICE = {
    EMAIL: 'Un score bas ne veut pas dire « sans danger » : environ trois e-mails piégés sur dix passent inaperçus. Dans le doute, ne cliquez pas et ne répondez pas.',
    DOCUMENT: 'Un score bas ne veut pas dire « sans danger ». Dans le doute, n’ouvrez pas ce fichier.',
  };
  const TYPES = { EMAIL: 'E-mail', URL: 'Lien', SMS: 'SMS', DOCUMENT: 'Fichier' };
  const LEVELS = { HIGH_RISK: 'high', SUSPICIOUS: 'mid', NO_STRONG_SIGNAL: 'low' };

  const state = { incidents: [], current: null, expert: false, image: null, note: '', search: '', status: null, texts: new Map(), account: null, wanted: 'analyse' };

  // ---------- Petits outils ----------

  const store = {
    get(key) { try { return localStorage.getItem('sannara-' + key); } catch { return null; } },
    set(key, value) { try { localStorage.setItem('sannara-' + key, value); } catch { /* tant pis */ } },
  };

  const disarm = (text) => text.replace(/http(s?):\/\//gi, 'hxxp$1://');
  const longDate = (iso) => new Date(iso).toLocaleString('fr-FR', { dateStyle: 'long', timeStyle: 'short' });
  const levelOf = (i) => LEVELS[i.verdict.level];
  const nameOf = ({ artifact: a }) => (a.type === 'URL' ? disarm(a.name) : a.type === 'EMAIL' ? a.subject || '(sans objet)' : a.name);

  // ---------- Appels au serveur ----------

  async function call(url, options = {}) {
    let response;
    // Cet en-tête prouve au serveur que la demande vient bien de cette page.
    options.headers = { ...options.headers, 'X-Sannara': '1' };
    try { response = await fetch(url, options); } catch { throw new Error('Sannara ne répond pas. Vérifiez votre connexion, puis réessayez.'); }
    if (response.ok) return response.json();
    if (response.status === 404) throw new Error('Cette analyse n’existe plus. Rechargez la page.');
    if (response.status === 413) throw new Error('Ce fichier dépasse 10 Mo.');
    if (response.status === 401) { signedOut('connexion'); throw new Error('Votre session est terminée. Reconnectez-vous.'); }
    const body = await response.json().catch(() => null);
    throw Object.assign(new Error(body?.error ?? `Erreur ${response.status}.`), { code: body?.code });
  }

  function fail(error) {
    $('erreur').replaceChildren(error?.message ?? '', error?.code === 'limit' ? el('a', { href: '#abonnements' }, ' Voir les abonnements') : '');
    $('erreur').hidden = !error;
    if (error) $('erreur').scrollIntoView({ block: 'nearest' });
  }

  function show(part) {
    $('depart').hidden = part !== 'depart';
    $('recherche').hidden = part !== 'recherche';
    $('zone').hidden = part !== 'zone';
  }

  async function run(request, text) {
    if (!state.account) { location.hash = 'inscription'; return; }
    fail(null);
    location.hash = 'analyse';
    show('recherche');
    try {
      const [incident] = await Promise.all([request(), new Promise((done) => setTimeout(done, 600))]);
      state.incidents = [incident, ...state.incidents];
      if (text) state.texts.set(incident.incident_id, text);
      $('message').value = '';
      open(incident);
    } catch (error) {
      show('depart');
      if (state.account) fail(error);
    }
    if (state.account) refresh().catch(() => {});
  }

  function scanFile(file) {
    if (!file) return;
    if (file.size > MAX_SIZE) { fail(new Error('Ce fichier dépasse 10 Mo.')); return; }
    run(() => call('/api/scan/file', {
      method: 'POST',
      headers: { 'Content-Type': 'application/octet-stream', 'X-File-Name': encodeURIComponent(file.name) },
      body: file,
    }));
  }

  function scanText(event) {
    event.preventDefault();
    const text = $('message').value.trim();
    if (!text) { fail(new Error(t.empty)); $('message').focus(); return; }
    run(() => call('/api/scan/text', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ text }) }), text);
  }

  // ---------- Résultat ----------

  function open(incident) {
    state.current = incident;
    state.image = null;
    state.note = '';
    drawResult();
    show('zone');
    if (location.hash !== '#analyse') location.hash = 'analyse';
    scrollTo({ top: 0, behavior: 'instant' });
    $('titre').focus({ preventScroll: true });
  }

  function restart() {
    state.current = null;
    show('depart');
    scrollTo({ top: 0, behavior: 'instant' });
    $('message').focus({ preventScroll: true });
  }

  function mainKind(i) {
    const rules = i.signals.map((s) => s.rule);
    if (rules.includes('SENDER_IMPERSONATION')) return 'sender';
    const known = rules.map((r) => globalThis.SANNARA_SCENARIOS[r]).filter(Boolean);
    if (i.artifact.type === 'EMAIL') return known.includes('brand') ? 'brand' : 'mail';
    if (i.artifact.type === 'DOCUMENT') return known[0] === 'brand' ? 'brand' : 'file';
    return known[0] ?? 'link';
  }

  function titleOf(i) {
    const level = levelOf(i);
    if (level === 'low') return i.signals.some((s) => s.points > 0) ? t.weak : t.clean;
    return t.likely[level] + KINDS[mainKind(i)][0];
  }

  const adviceOf = (i) => (levelOf(i) === 'low' ? LOW_ADVICE[i.artifact.type] ?? t.lowWarn : KINDS[mainKind(i)][1]);
  const points = (n) => (n < 0 ? '−' + -n : '+' + n);

  function drawResult() {
    const i = state.current, a = i.artifact, text = state.texts.get(i.incident_id);
    const mode = (expert) => () => { state.expert = expert; drawResult(); };
    const proofs = i.signals.map((s, n) => el('div', { class: 'preuve', style: { '--c': `var(--c${s.points < 0 ? 4 : n % 5 + 1})` } },
      el('b', {}, n + 1), el('span', {}, el('b', {}, ruleName(s.rule)), el('span', {}, whyOf(s))), el('b', {}, points(s.points))));

    $('resultat').className = 'w ' + levelOf(i);
    $('resultat').replaceChildren(
      el('div', { class: 'r-tete' }, el('p', { class: 'niveau' }, t.levels[levelOf(i)]),
        el('div', { class: 'rang' }, button(t.simple, mode(false), { 'aria-pressed': String(!state.expert) }), button(t.expert, mode(true), { 'aria-pressed': String(state.expert) }))),
      el('div', { class: 'r-score' }, el('span', { class: 'chiffre', 'aria-label': i.verdict.score + ' sur 100' }, i.verdict.score), el('h2', { id: 'titre', tabindex: '-1' }, titleOf(i))),
      el('div', { class: 'r-corps' },
        el('div', {},
          el('p', { class: 'doux' }, `${TYPES[a.type]} analysé le ${longDate(i.received_at)}`),
          el('p', { class: 'r-objet' }, el('b', { dir: 'auto' }, a.type === 'SMS' && text ? disarm(text) : nameOf(i))),
          a.from && el('p', { class: 'r-objet' }, 'De : ' + a.from),
          a.type === 'EMAIL' && el('p', { class: 'doux' }, a.name),
          el('p', { class: 'conseil' }, adviceOf(i))),
        el('div', {}, ...(proofs.length ? proofs : [el('p', { class: 'fort' }, t.noProof)]))),
      el('div', { class: 'rang actions' }, el('a', { class: 'b1', href: '#guide' }, t.already), button(t.pdf, savePdf),
        el('a', { class: 'b2', href: whatsappLink(i), target: '_blank', rel: 'noopener noreferrer' }, t.wa), button(t.share, share), button('Supprimer', () => remove(i)), button(t.again, restart)),
      el('p', { class: 'note', role: 'status', id: 'etat' }, state.note || t.waNote),
      el('div', { id: 'image', class: 'image' }),
      senderBlock(i), agesBlock(i), state.expert ? expertBlock(i) : '');
    drawImage();
  }

  // Trois vérifications faites par votre messagerie, posées comme des questions.
  function senderBlock(i) {
    const auth = i.authentication;
    if (!auth) return '';
    const answer = (value) => (!auth.source ? 'inconnu' : value === 'pass' ? 'oui' : /fail/.test(value) ? 'non' : 'inconnu');
    const checks = [
      ['spf', 'Est-il parti d’un serveur autorisé ?', { oui: 'Le propriétaire de l’adresse autorise ce serveur.', non: 'Ce serveur n’a pas le droit d’écrire pour cette adresse.' }],
      ['dkim', 'Est-il signé et intact ?', { oui: 'La signature est valable : rien n’a été modifié en route.', non: 'La signature est fausse, ou le message a été modifié.' }],
      ['dmarc', 'L’adresse affichée est-elle la vraie ?', { oui: 'Le domaine affiché est bien celui qui a envoyé le message.', non: 'Quelqu’un utilise sans doute cette adresse à la place du vrai propriétaire.' }],
    ];
    const conclusion = !auth.source ? 'Aucune vérification fiable n’accompagne ce message. On ne sait donc pas qui l’a vraiment envoyé.'
      : answer(auth.dmarc) === 'oui' ? 'L’adresse est authentique. Attention : un fraudeur peut aussi avoir une vraie adresse, ou avoir piraté un compte.'
        : answer(auth.dmarc) === 'non' ? 'Ne faites pas confiance à l’adresse affichée.' : 'L’adresse affichée n’a pas pu être confirmée.';
    return el('section', { class: 'r-bloc' }, el('h2', {}, 'Qui a vraiment envoyé ce message ?'), el('p', {}, conclusion),
      el('div', { class: 'qui' }, checks.map(([key, question, texts]) => {
        const a = answer(auth[key]);
        if (auth.source && key === 'dkim' && auth.dkim === 'none')
          return el('div', {}, el('b', {}, question), el('span', { class: 'rep inconnu' }, 'Pas de signature'), el('p', { class: 'doux' }, 'On ne peut pas savoir si le message a été modifié en route.'));
        return el('div', {}, el('b', {}, question), el('span', { class: 'rep ' + a }, { oui: 'Oui', non: 'Non', inconnu: 'On ne sait pas' }[a]), el('p', { class: 'doux' }, texts[a] ?? 'Votre messagerie n’a pas donné de réponse claire.'));
      })));
  }

  function ageText(iso) {
    const days = Math.max(0, Math.floor((Date.now() - new Date(iso)) / 864e5));
    if (days < 1) return 'créé aujourd’hui';
    if (days < 60) return `créé il y a ${days} jour${days > 1 ? 's' : ''}`;
    if (days < 730) return `créé il y a ${Math.floor(days / 30.44)} mois`;
    return `créé il y a ${Math.floor(days / 365.25)} ans`;
  }

  function agesBlock(i) {
    if (!i.iocs.domains.length) return '';
    const ages = i.domain_ages ?? [];
    const lines = ages.map(({ domain, registered_at: date }) => {
      const days = date ? (Date.now() - new Date(date)) / 864e5 : Infinity;
      return el('div', { class: 'age' + (days < 7 ? ' jeune' : '') }, el('b', {}, hidden(domain)),
        el('span', {}, date ? `${ageText(date)}, le ${new Date(date).toLocaleDateString('fr-FR', { dateStyle: 'long' })}${days < 7 ? '. Méfiance.' : days < 90 ? '. C’est récent.' : ''}` : 'âge inconnu'));
    });
    return el('section', { class: 'r-bloc' }, el('h2', {}, 'Âge des sites cités'),
      el('p', { class: 'doux' }, lines.length ? 'Un site créé il y a quelques jours est suspect. Un site ancien peut quand même être piraté.' : 'L’âge n’a pas été demandé pour cette analyse.'), ...lines);
  }

  function expertBlock(i) {
    const found = [
      ...i.iocs.ips.map((v) => ['Adresse IP', v, hidden(v)]),
      ...i.iocs.domains.map((v) => ['Domaine', v, hidden(v)]),
      ...i.iocs.urls.map((v) => ['Lien', v, disarm(v).replaceAll('.', '[.]')]),
      ...i.iocs.attachments.map((f) => ['Pièce jointe', f.sha256, `${f.name}\nSHA-256 : ${f.sha256}`]),
    ];
    const row = (a, b) => el('div', { class: 'ligne' }, el('b', {}, a), el('span', {}, b));
    const auth = i.authentication;
    return el('section', { class: 'cadre' },
      el('h3', {}, t.tech),
      row('Référence', i.incident_id), row('Règles', i.signals.map((s) => s.rule).join(', ') || t.none), row('Seuils', t.th),
      auth && row('En-têtes', auth.source ? `SPF ${auth.spf}, DKIM ${auth.dkim}, DMARC ${auth.dmarc}, donnés par ${auth.source}` : 'Aucun serveur de confiance. Les résultats écrits dans le message sont ignorés, car ils peuvent être falsifiés.'),
      row('Empreinte', 'SHA-256 : ' + i.artifact.sha256),
      el('h3', {}, 'Éléments relevés'), el('p', { class: 'doux' }, 'Ils ne sont pas tous dangereux. « Copier » donne la vraie valeur, sans protection.'),
      ...(found.length ? found.map(([kind, value, shown]) => el('div', { class: 'releve' }, el('b', {}, kind), el('span', {}, shown), copyButton(value))) : [el('p', {}, t.none)]),
      i.coverage.not_evaluated.length > 0 && el('h3', {}, 'Ce qui n’a pas pu être vérifié'),
      i.coverage.not_evaluated.length > 0 && el('ul', {}, i.coverage.not_evaluated.map((r) => el('li', {}, NOT_EVALUATED[r] ?? r))),
      el('div', { class: 'rang actions' }, button('Exporter en JSON', () => save(new Blob([JSON.stringify(i, null, 2)], { type: 'application/json' }), i.incident_id + '.json'))));
  }

  function copyButton(value) {
    const node = button('Copier', async () => {
      try { await navigator.clipboard.writeText(value); node.textContent = 'Copié'; } catch { node.textContent = 'Échec'; }
      setTimeout(() => { node.textContent = 'Copier'; }, 1500);
    });
    return node;
  }

  // ---------- Partage ----------

  function save(blob, name) {
    const url = URL.createObjectURL(blob);
    el('a', { href: url, download: name }).click();
    setTimeout(() => URL.revokeObjectURL(url), 60000);
  }

  const whatsappLink = (i) => globalThis.SannaraPartage.whatsapp({
    score: i.verdict.score, levelName: t.levels[levelOf(i)], title: titleOf(i), hosts: i.iocs.domains, sites: [t.waSite, t.waSites], advice: adviceOf(i),
    proofs: i.signals.filter((s) => s.points > 0).map((s) => ruleName(s.rule)),
  });

  async function savePdf() {
    const i = state.current, a = i.artifact, text = state.texts.get(i.incident_id);
    const described = [a.type === 'SMS' && text ? disarm(text) : nameOf(i), a.from && 'De : ' + a.from, a.type === 'EMAIL' && 'Fichier : ' + a.name].filter(Boolean).join('\n');
    const ages = (i.domain_ages ?? []).map((d) => `${hidden(d.domain)} : ${d.registered_at ? ageText(d.registered_at) : 'âge inconnu'}`);
    try {
      save(await globalThis.SannaraRapport.build({
        score: i.verdict.score, level: levelOf(i), levelName: t.levels[levelOf(i)], title: titleOf(i), date: t.from + longDate(i.received_at),
        foot: `Analyse automatique, sans ouvrir les liens ni les fichiers. Un score bas ne garantit pas que le message est sûr. Référence : ${i.incident_id}.`,
        sections: [
          { title: a.type === 'DOCUMENT' ? t.repFile : t.repMsg, text: described },
          i.signals.length ? { title: t.repProof, proofs: i.signals.map((s) => ({ name: ruleName(s.rule), why: whyOf(s), points: s.points })) } : { title: t.repProof, list: [t.noProof] },
          ...(ages.length ? [{ title: 'Âge des sites cités', list: ages }] : []),
          { title: t.repDo, list: levelOf(i) === 'low' ? [adviceOf(i)] : [adviceOf(i), ...t.cases[0][1]] },
        ],
      }), `sannara-${i.verdict.score}-${i.received_at.slice(0, 10)}.pdf`);
      state.note = t.repSaved;
    } catch (error) { console.error(error); state.note = t.repFailed; }
    if ($('etat')) $('etat').textContent = state.note;
  }

  async function share() {
    const i = state.current, title = titleOf(i);
    const blob = await globalThis.SannaraPartage.image({ score: i.verdict.score, level: levelOf(i), levelName: t.levels[levelOf(i)], title, foot: t.shareFoot });
    if (state.image) URL.revokeObjectURL(state.image.url);
    state.image = { blob, url: URL.createObjectURL(blob), alt: `${i.verdict.score} sur 100. ${title}` };
    drawImage();
    $('image').scrollIntoView({ block: 'nearest' });
  }

  function drawImage() {
    if (!state.image) { $('image').replaceChildren(); return; }
    $('image').replaceChildren(el('img', { src: state.image.url, alt: state.image.alt, width: 1080, height: 1080, style: { height: 'auto' } }),
      el('div', { class: 'rang' }, button(t.shareSave, () => save(state.image.blob, 'sannara.png'))), el('p', { class: 'doux' }, t.shareNote));
  }

  // ---------- Historique ----------

  async function remove(incident) {
    if (!confirm('Supprimer cette analyse ? Elle ne pourra pas être récupérée.')) return;
    try {
      await call('/api/incidents/' + incident.incident_id, { method: 'DELETE' });
      state.incidents = state.incidents.filter((i) => i !== incident);
      fail(null);
      restart();
    } catch (error) { fail(error); }
  }

  async function removeAll() {
    if (!confirm(`Supprimer les ${state.incidents.length} analyses ? Elles ne pourront pas être récupérées.`)) return;
    try {
      await call('/api/incidents', { method: 'DELETE' });
      state.incidents = [];
      state.current = null;
      show('depart');
      drawHistory();
    } catch (error) { location.hash = 'analyse'; fail(error); }
  }

  function drawHistory() {
    const all = state.incidents, page = $('p-historique'), title = el('h1', { tabindex: '-1' }, 'Historique');
    if (!all.length) {
      page.replaceChildren(title, el('div', { class: 'vide' }, el('p', { class: 'fort' }, 'Aucune analyse pour l’instant.'), el('p', {}, el('br')), el('a', { class: 'b1', href: '#analyse' }, 'Vérifier un message')));
      return;
    }
    const count = (level) => all.filter((i) => levelOf(i) === level).length;
    const list = el('div', {});
    const filter = () => {
      const words = state.search.toLowerCase();
      const found = all.filter((i) => [nameOf(i), i.artifact.from, i.artifact.name, TYPES[i.artifact.type], ...i.iocs.domains].join(' ').toLowerCase().includes(words));
      list.replaceChildren(...(found.length ? found.map((i) => el('button', { type: 'button', class: 'h-ligne ' + levelOf(i), onclick: () => open(i) },
        el('b', {}, i.verdict.score), el('span', {}, el('b', {}, `${TYPES[i.artifact.type]} : ${levelOf(i) === 'low' ? t.levels.low.toLowerCase() : KINDS[mainKind(i)][0]}`), i.artifact.type !== 'SMS' && ' ' + nameOf(i)),
        el('time', { datetime: i.received_at }, new Date(i.received_at).toLocaleDateString('fr-FR', { day: 'numeric', month: 'short' })), el('i', { 'aria-hidden': 'true' }, '›')))
        : [el('p', { class: 'vide' }, 'Aucune analyse ne correspond.')]));
    };
    page.replaceChildren(title,
      el('div', { class: 'bilan' }, ...[['high', 'à risque élevé'], ['mid', 'suspectes'], ['low', 'sans signe fort']].map(([level, name]) => el('p', { class: level }, el('b', {}, count(level)), ' ' + name))),
      el('p', { class: 'doux' }, 'Rapports gardés 30 jours, chiffrés. Le texte des messages n’est pas enregistré.'),
      el('div', { class: 'rang h-outils' }, el('input', { type: 'search', placeholder: 'Chercher un site, un expéditeur…', 'aria-label': 'Chercher dans l’historique', value: state.search, oninput: (e) => { state.search = e.target.value; filter(); } }),
        el('a', { class: 'b2', href: 'api/incidents/export', download: true }, 'Tout exporter'), button(t.wipe, removeAll)),
      list);
    filter();
  }

  // ---------- À propos ----------

  function drawAbout() {
    const s = state.status;
    const protection = !s ? 'Vérification en cours.'
      : s.isolation === 'FULL' ? 'Chaque message est lu dans un espace fermé, sans accès aux fichiers du serveur ni à Internet. Sannara vient de le vérifier.'
        : 'Chaque message est lu à part, avec un temps et une mémoire limités. L’espace entièrement fermé n’est pas actif sur ce serveur.' + (s.problem ? ` Raison : ${s.problem}` : '');
    $('p-a-propos').replaceChildren(el('h1', { tabindex: '-1' }, 'À propos'),
      el('p', { class: 'chapeau' }, 'Sannara, « hameçon » en arabe, vous aide à reconnaître un message piégé. Au lieu de répondre seulement « sûr » ou « dangereux », il montre chaque preuve et dit quoi faire.'), ...[
        ['Comment il décide', 'Des règles écrites et vérifiables, sans intelligence artificielle. Chaque preuve ajoute des points, jusqu’à 100. Le lien n’est jamais ouvert, et aucun fichier n’est exécuté.'],
        ['Ce qu’il réussit', 'Sur 10 039 liens piégés de décembre 2026, 83 % ont été repérés. Sur 6 000 sites populaires, 0,5 % ont été signalés à tort. Pour les SMS en français, 68 % des pièges sont repérés, et 74 % pour les e-mails.'],
        ['Ce qu’il ne voit pas', 'Un message sans lien envoyé depuis un compte piraté, ou un site honnête qui a été piraté, passent souvent inaperçus. À l’inverse, un petit site honnête chez un hébergeur gratuit peut être jugé suspect. Un score bas ne veut jamais dire « sans danger ».'],
        ['Vos messages', 'Le serveur lit le message, puis l’oublie. Il garde 30 jours un rapport chiffré, avec l’expéditeur, l’objet, les liens et de courts extraits. Vous pouvez l’effacer à tout moment. Seul le nom des sites cités est envoyé aux registres publics, pour connaître leur âge.'],
        ['Votre compte', 'Il contient votre nom, votre adresse e-mail, votre formule et votre nombre d’analyses. Votre mot de passe est stocké sous une forme illisible. Les cookies servent uniquement à vous connecter : aucune publicité, aucun suivi.'],
        ['Lecture des messages', protection],
        ['Le projet', 'Sannara est un projet étudiant d’Abdellah El Yazghi. Le code est libre, sous licence MIT. Les abonnements sont une démonstration : aucun paiement n’est demandé.'],
      ].map(([a, b]) => el('div', { class: 'a-bloc' }, el('h2', {}, a), el('p', {}, b))),
      el('p', { class: 'a-lien' }, el('a', { href: 'https://github.com/abdellah-elyazghi', target: '_blank', rel: 'noopener noreferrer' }, t.gh)));
  }

  // ---------- Navigation et départ ----------

  function setMenu(on) {
    $('nav').classList.toggle('ouvert', on);
    $('menu').setAttribute('aria-expanded', on);
    $('menu').textContent = on ? t.close : 'Menu';
  }

  // Chaque page, et ce qu'elle doit afficher quand on l'ouvre.
  const PAGES = {
    accueil: null, guide: null, quiz: null, 'a-propos': null, analyse: null, historique: drawHistory,
    abonnements: () => compte.plans($('p-abonnements')), compte: () => compte.settings($('p-compte')),
  };
  const ENTER = { connexion: 'signIn', inscription: 'signUp', oubli: 'forgot', confirmer: 'confirmEmail', nouveau: 'newPassword' };
  const MEMBERS = ['analyse', 'historique', 'compte'];

  function route() {
    const [name, value] = location.hash.slice(1).split('=', 2);
    if (name === 'contenu') return;
    let page = name in PAGES || name in ENTER ? name : 'accueil';

    if (MEMBERS.includes(page) && !state.account) { state.wanted = page; page = page === 'analyse' ? 'inscription' : 'connexion'; history.replaceState(null, '', '#' + page); }
    if (['connexion', 'inscription'].includes(page) && state.account) { page = 'analyse'; history.replaceState(null, '', '#analyse'); }

    const shown = 'p-' + (page in ENTER ? 'entrer' : page);
    for (const p of document.querySelectorAll('.page')) p.hidden = p.id !== shown;
    for (const a of document.querySelectorAll('nav a')) a.toggleAttribute('aria-current', a.hash === '#' + page);
    setMenu(false);
    scrollTo({ top: 0, behavior: 'instant' });

    if (page in ENTER) {
      if (value) history.replaceState(null, '', '#' + (page === 'confirmer' ? 'connexion' : 'oubli')); // la preuve ne reste pas dans l'adresse
      compte[ENTER[page]]($('p-entrer'), value);
    } else Promise.resolve(PAGES[page]?.()).catch(fail);
    if (page !== 'analyse') focusTitle($(shown));
  }

  // ---------- Compte ----------

  async function refresh() {
    const me = await call('/api/account');
    state.account = me.signed_in ? me : null;
    for (const node of document.querySelectorAll('[data-membre]')) node.hidden = !state.account;
    for (const node of document.querySelectorAll('[data-visiteur]')) node.hidden = Boolean(state.account);
    if (!state.account) return;
    const left = Math.max(0, me.plan.limit - me.used);
    $('reste').replaceChildren(left ? `Il vous reste ${left} analyse${left > 1 ? 's' : ''} sur ${me.plan.limit} ce mois-ci.` : 'Vous avez utilisé toutes vos analyses de ce mois. ',
      left ? '' : el('a', { href: '#abonnements' }, 'Voir les abonnements'));
  }

  async function signedIn() {
    await refresh();
    state.incidents = await call('/api/incidents');
    location.hash = state.wanted;
    state.wanted = 'analyse';
  }

  // Rien de ce compte ne doit rester visible pour la personne suivante.
  function signedOut(page = 'accueil') {
    Object.assign(state, { incidents: [], current: null, account: null, image: null, note: '', search: '', texts: new Map() });
    for (const id of ['resultat', 'p-historique', 'p-compte', 'reste']) $(id).replaceChildren();
    $('message').value = '';
    show('depart');
    refresh().catch(() => {});
    if (location.hash === '#' + page) route(); else location.hash = page;
  }

  function setTheme(dark) {
    document.documentElement.className = dark ? 'sombre' : 'clair';
    $('theme').textContent = dark ? t.light : t.dark;
  }

  setTheme((store.get('theme') ?? (matchMedia('(prefers-color-scheme: dark)').matches ? 'sombre' : 'clair')) === 'sombre');
  $('theme').addEventListener('click', () => { const dark = document.documentElement.className === 'clair'; store.set('theme', dark ? 'sombre' : 'clair'); setTheme(dark); });
  $('menu').addEventListener('click', () => setMenu($('menu').getAttribute('aria-expanded') !== 'true'));
  $('nav').addEventListener('click', (e) => { if (e.target.closest('a')) setMenu(false); });
  $('formulaire').addEventListener('submit', scanText);
  $('message').addEventListener('keydown', (e) => { if (e.key === 'Enter' && (e.ctrlKey || e.metaKey)) $('formulaire').requestSubmit(); });
  $('vider').addEventListener('click', () => { $('message').value = ''; fail(null); $('message').focus(); });
  $('fichier').addEventListener('change', () => { scanFile($('fichier').files[0]); $('fichier').value = ''; });
  // « Analyser » dans le menu ouvre toujours un nouveau formulaire.
  for (const a of document.querySelectorAll('header a[href="#analyse"], #p-accueil a[href="#analyse"]')) a.addEventListener('click', () => { fail(null); restart(); });

  // Un fichier lâché n'importe où est analysé, et ne remplace jamais la page.
  addEventListener('dragover', (e) => { e.preventDefault(); $('depot').classList.add('dessus'); });
  addEventListener('dragleave', (e) => { if (!e.relatedTarget) $('depot').classList.remove('dessus'); });
  addEventListener('drop', (e) => { e.preventDefault(); $('depot').classList.remove('dessus'); scanFile(e.dataTransfer.files[0]); });
  addEventListener('hashchange', route);

  for (const node of document.querySelectorAll('[data-t]')) node.textContent = t[node.dataset.t];
  pages.radar($('points'), $('piege-nom'), $('piege-texte'), t);
  pages.follow($('radar'), $('faisceau'));
  pages.scams($('arnaques'), t);
  pages.guide($('p-guide'), t);
  pages.quiz($('p-quiz'), t);
  drawAbout();
  compte.start({ call, account: () => state.account, refresh, signedIn, signedOut });

  // On sait d'abord qui est connecté, puis on montre la page demandée.
  await refresh().catch(fail);
  if (state.account) call('/api/incidents').then((list) => { state.incidents = list; if (location.hash === '#historique') drawHistory(); }).catch(fail);

  // La page d'entrée passe une fois par session.
  const seen = (() => { try { return sessionStorage.getItem('sannara-entree'); } catch { return '1'; } })();
  if (seen || location.hash || matchMedia('(prefers-reduced-motion: reduce)').matches) route();
  else pages.entrance($('entree'), $('site'), $('passer'), () => { try { sessionStorage.setItem('sannara-entree', '1'); } catch { /* tant pis */ } route(); });
  call('/api/status').then((s) => { state.status = s; drawAbout(); }).catch(() => {});
})();
