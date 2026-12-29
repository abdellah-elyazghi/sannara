// Pages du compte : inscription, connexion, abonnements et réglages.
(function () {
  'use strict';

  const { el, button } = globalThis.SannaraPages;
  const FORGOT = 'Mot de passe oublié ?';
  const longDay = (iso) => new Date(iso).toLocaleDateString('fr-FR', { dateStyle: 'long' }).replace(/^1 /, '1er ');
  const title = (text) => el('h1', { tabindex: '-1' }, text);
  const link = (href, text) => el('a', { href }, text);
  const post = (path, body = {}) => app.call('/api/account' + path, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) });

  let app = null;      // { call, account(), refresh(), signedOut(), go() }, donné par application.js
  let email = '';      // gardé d'une page à l'autre pour ne pas le retaper

  // ---------- Formulaires ----------

  function field(label, name, props = {}, help) {
    const input = el('input', { class: 'champ', id: 'c-' + name, name, required: true, 'aria-describedby': help && 'c-' + name + '-aide', ...props });
    const show = props.type === 'password' && button('Afficher', () => {
      const hidden = input.type === 'password';
      input.type = hidden ? 'text' : 'password';
      show.textContent = hidden ? 'Masquer' : 'Afficher';
    }, { class: 'voir', 'aria-label': 'Afficher ou masquer : ' + label });
    return el('div', { class: 'saisie' }, el('label', { for: input.id }, label), el('div', { class: 'saisie-ligne' }, input, show), help && el('p', { class: 'doux', id: input.id + '-aide' }, help));
  }

  const emailField = () => field('Adresse e-mail', 'email', { type: 'email', autocomplete: 'email', maxlength: 254, value: email });
  const passwordField = (label, name = 'password', isNew = false) => field(label, name,
    { type: 'password', autocomplete: isNew ? 'new-password' : 'current-password', maxlength: 128, minlength: isNew ? 10 : undefined },
    isNew && 'Au moins 10 caractères. Trois ou quatre mots sans rapport entre eux, c’est facile à retenir et dur à deviner.');

  /** Un formulaire avec son message d'erreur. `send` reçoit les valeurs saisies. */
  function form(submit, fields, send) {
    const note = el('p', { class: 'c-note', role: 'alert' });
    const go = el('button', { type: 'submit', class: 'b1' }, submit);
    return el('form', { class: 'formulaire', onsubmit: async (event) => {
      event.preventDefault();
      go.disabled = true;
      note.replaceChildren();
      try { await send(Object.fromEntries(new FormData(event.target)), (...text) => note.replaceChildren(...text)); }
      catch (error) { note.replaceChildren(error.message); }
      go.disabled = false;
    } }, ...fields, note, go);
  }

  // Sans serveur d'e-mail (sur l'ordinateur du développeur), le lien est donné ici.
  const CONFIRM = { heading: 'Confirmez votre adresse', action: 'Confirmer mon adresse', missing: 'Cette adresse a déjà un compte. Connectez-vous, ou demandez un nouveau mot de passe.' };
  const RESET = { heading: 'Choisissez un nouveau mot de passe', action: 'Continuer', missing: 'Aucun compte n’utilise cette adresse.' };

  function mailSent(page, answer, text, local) {
    const content = !answer.local ? [title('Vérifiez vos e-mails'), el('p', { class: 'chapeau' }, text)]
      : !answer.link ? [title(local.heading), el('p', { class: 'chapeau' }, local.missing)]
        : [title(local.heading), el('p', { class: 'chapeau' }, 'Sur un site en ligne, vous recevriez un e-mail avec un lien. Ici, cliquez sur ce bouton pour continuer.'),
          el('a', { class: 'b1', href: new URL(answer.link).hash }, local.action),
          el('p', { class: 'doux sous-cta' }, 'En ligne, cette étape prouve que l’adresse e-mail est bien la vôtre.')];
    page.replaceChildren(...content, el('p', { class: 'a-lien' }, link('#connexion', 'Retour à la connexion')));
    page.querySelector('h1').focus();
  }

  // ---------- Entrer ----------

  function signUp(page) {
    page.replaceChildren(title('Créer un compte'), el('p', { class: 'chapeau' }, 'Dix analyses gratuites par mois. Aucune carte bancaire demandée.'),
      form('Créer mon compte', [field('Votre nom', 'name', { autocomplete: 'name', maxlength: 60 }), emailField(), passwordField('Mot de passe', 'password', true)], async (data) => {
        email = data.email;
        mailSent(page, await post('/signup', data), `Un lien part vers ${data.email}. Ouvrez-le pour confirmer votre adresse. Pensez à regarder dans les indésirables.`, CONFIRM);
      }),
      el('p', { class: 'a-lien' }, 'Déjà inscrit ? ', link('#connexion', 'Se connecter')));
  }

  function signIn(page, message) {
    page.replaceChildren(title('Se connecter'), el('p', { class: 'chapeau', role: 'status' }, message ?? 'Connectez-vous pour analyser un message.'),
      form('Se connecter', [emailField(), passwordField('Mot de passe'),
        el('label', { class: 'case' }, el('input', { type: 'checkbox', name: 'remember' }), ' Rester connecté 14 jours')], async (data, say) => {
        email = data.email;
        const remember = data.remember === 'on';
        try {
          if ((await post('/login', { ...data, remember })).needs_code) askCode(page, remember);
          else await app.signedIn();
        } catch (error) {
          if (error.code !== 'unconfirmed') throw error;
          say(error.message, ' ', button('Renvoyer le lien', async () => {
            try { mailSent(page, await post('/resend', { email }), `Un nouveau lien part vers ${email}.`, CONFIRM); } catch (e) { say(e.message); }
          }));
        }
      }),
      el('p', { class: 'a-lien' }, link('#oubli', FORGOT)), el('p', { class: 'a-lien' }, 'Pas encore de compte ? ', link('#inscription', 'Créer un compte gratuit')));
  }

  function askCode(page, remember) {
    page.replaceChildren(title('Entrez votre code'), el('p', { class: 'chapeau' }, 'Ouvrez votre application d’authentification. Sans votre téléphone, utilisez un code de secours.'),
      form('Continuer', [field('Code', 'code', { autocomplete: 'one-time-code', maxlength: 20 })], async ({ code }) => { await post('/login/code', { code, remember }); await app.signedIn(); }),
      el('p', { class: 'a-lien' }, button('Revenir', () => signIn(page))));
    page.querySelector('input').focus();
  }

  function forgot(page) {
    page.replaceChildren(title('Mot de passe oublié'), el('p', { class: 'chapeau' }, 'Indiquez votre adresse pour recevoir un lien.'),
      form('Recevoir le lien', [emailField()], async (data) => {
        email = data.email;
        mailSent(page, await post('/forgot', data), `Si ${data.email} a un compte, un lien vient de partir. Il est valable 24 heures.`, RESET);
      }),
      el('p', { class: 'a-lien' }, link('#connexion', 'Retour à la connexion')));
  }

  // Le lien d'un e-mail contient le numéro du compte et une preuve, séparés par un point.
  const parts = (value) => { const at = value.indexOf('.'); return { id: value.slice(0, at), token: value.slice(at + 1) }; };

  async function confirmEmail(page, value) {
    page.replaceChildren(title('Confirmation de votre adresse'), el('p', { class: 'chapeau', role: 'status' }, 'Un instant.'));
    try {
      ({ email } = await post('/confirm', parts(value)));
      signIn(page, 'Votre adresse est confirmée. Vous pouvez vous connecter.');
    } catch (error) { signIn(page, error.message + ' Connectez-vous pour en recevoir un autre.'); }
    page.querySelector('h1').focus();
  }

  function newPassword(page, value) {
    page.replaceChildren(title('Nouveau mot de passe'), form('Enregistrer', [passwordField('Nouveau mot de passe', 'password', true)], async ({ password }) => {
      await post('/reset', { ...parts(value), password });
      signIn(page, 'Votre mot de passe est changé. Vous pouvez vous connecter.');
      page.querySelector('h1').focus();
    }), el('p', { class: 'a-lien' }, link('#oubli', 'Demander un autre lien')));
  }

  // ---------- Abonnements ----------

  async function plans(page) {
    const { plans: list, trial } = await app.call('/api/plans');
    const me = app.account(), note = el('p', { class: 'c-note', role: 'status' });
    const choose = (plan) => async () => {
      if (plan.price === 0 && !confirm(`Revenir à la formule gratuite, avec ${plan.limit} analyses par mois ?`)) return;
      try { await post('/plan', { plan: plan.id }); await app.refresh(); await plans(page); page.querySelector('.c-note').classList.add('bien'); page.querySelector('.c-note').textContent = `Vous avez maintenant la formule ${plan.name}.`; }
      catch (error) { note.textContent = error.message; }
    };
    const action = (plan) => me?.plan.id === plan.id ? el('p', { class: 'fort' }, 'Votre formule')
      : !me ? el('a', { class: plan.price ? 'b2' : 'b1', href: '#inscription' }, plan.price ? 'Créer un compte d’abord' : 'Créer un compte')
        : plan.price && !trial ? el('p', { class: 'fort' }, 'Bientôt disponible')
          : button(plan.price ? 'Essayer ' + plan.name : 'Revenir au gratuit', choose(plan), { class: plan.price ? 'b1' : 'b2' });
    page.replaceChildren(title('Abonnements'), el('p', { class: 'chapeau' }, 'Les mêmes preuves et le même guide pour tous. Seul le nombre d’analyses change.'),
      el('div', { class: 'formules' }, list.map((plan) => el('section', { class: 'formule' + (me?.plan.id === plan.id ? ' choisie' : '') },
        el('h2', {}, plan.name), el('p', { class: 'prix' }, el('b', {}, plan.price), plan.price ? ' DH par mois' : ' DH'),
        el('p', {}, `${plan.limit.toLocaleString('fr-FR')} analyses par mois`), action(plan)))), note,
      el('p', { class: 'doux' }, trial ? 'Le paiement n’existe pas encore : un essai de 30 jours s’active sans rien payer.' : 'Le paiement n’est pas encore ouvert. Aucune carte n’est demandée.'));
  }

  // ---------- Mon compte ----------

  const block = (heading, ...content) => el('section', { class: 'a-bloc' }, el('h2', {}, heading), ...content);
  const usage = (me) => `${me.used} analyse${me.used > 1 ? 's' : ''} sur ${me.plan.limit.toLocaleString('fr-FR')} ce mois-ci. Le compteur repart à zéro le ${longDay(me.resets_on)}.`;

  function settings(page, said = '') {
    const me = app.account();
    const again = async (text) => { await app.refresh(); settings(page, text); page.querySelector('.c-dit').focus(); };
    page.replaceChildren(title('Mon compte'), el('p', { class: 'c-dit', role: 'status', tabindex: '-1' }, said),
      block('Votre formule', el('p', { class: 'fort' }, me.plan.name + (me.plan_until ? `, jusqu’au ${longDay(me.plan_until)}` : '')), el('p', {}, usage(me)),
        el('progress', { value: me.used, max: me.plan.limit, 'aria-label': 'Analyses utilisées' }), el('p', { class: 'a-lien' }, link('#abonnements', 'Changer de formule'))),
      block('Votre profil', el('p', {}, `${me.email}, inscrit le ${longDay(me.created_at)}`),
        form('Enregistrer le nom', [field('Votre nom', 'name', { autocomplete: 'name', maxlength: 60, value: me.name })], async (data) => { await post('/name', data); await again('Votre nom est enregistré.'); })),
      twoFactor(me, again),
      block('Mot de passe', form('Changer le mot de passe', [passwordField('Mot de passe actuel', 'current'), passwordField('Nouveau mot de passe', 'next', true)],
        async (data) => { await post('/password', data); await again('Votre mot de passe est changé. Vos autres appareils seront déconnectés d’ici une minute.'); })),
      block('Vos appareils', el('p', {}, 'Vous vous êtes connecté sur un ordinateur partagé ?'), el('div', { class: 'rang actions' },
        button('Déconnecter mes autres appareils', async () => { try { await post('/disconnect-others'); await again('Vos autres appareils seront déconnectés d’ici une minute.'); } catch (e) { await again(e.message); } }),
        button('Me déconnecter', async () => { await post('/logout'); app.signedOut(); }))),
      block('Supprimer le compte', el('p', {}, 'Votre compte, vos rapports et votre compteur sont effacés tout de suite. C’est définitif.'),
        form('Supprimer mon compte', [passwordField('Mot de passe actuel', 'delete')], async (data) => {
          if (!confirm('Supprimer votre compte et tous vos rapports ? Ils ne pourront pas être récupérés.')) return;
          await post('/delete', { current: data.delete });
          app.signedOut();
        })));
    page.querySelectorAll('form').item(page.querySelectorAll('form').length - 1).querySelector('.b1').classList.add('danger');
  }

  function twoFactor(me, again) {
    const zone = block('Double vérification');
    const set = (...content) => zone.replaceChildren(zone.firstChild, ...content);
    if (me.two_factor) {
      set(el('p', {}, 'Active. Un code de votre téléphone est demandé à chaque connexion.'),
        form('Désactiver', [passwordField('Mot de passe actuel', 'off')], async (data) => { await post('/two-factor/disable', { current: data.off }); await again('La double vérification est désactivée.'); }));
      return zone;
    }

    const note = el('p', { class: 'c-note', role: 'alert' });
    set(el('p', {}, 'Avec elle, un mot de passe volé ne suffit plus pour entrer dans votre compte. Il faut une application comme Google Authenticator.'), note,
      button('Activer', async () => {
        try {
          const { key, size, path } = await post('/two-factor/start');
          set(el('ol', { class: 'c-etapes' }, el('li', {}, 'Dans votre application, scannez ce code ou tapez la clé.', qr(size, path), el('p', { class: 'c-cle' }, key)),
            el('li', {}, 'Entrez le code à six chiffres qu’elle affiche.',
              form('Vérifier', [field('Code', 'code', { inputmode: 'numeric', autocomplete: 'one-time-code', maxlength: 7 })], async (data) => {
                const { recovery_codes: codes } = await post('/two-factor/enable', data);
                await app.refresh();
                set(el('p', { class: 'fort' }, 'La double vérification est active.'), el('p', {}, 'Notez ces codes de secours hors de votre téléphone. Chacun remplace une fois le code si vous perdez l’appareil. Ils ne seront plus affichés.'),
                  el('ul', { class: 'c-codes' }, codes.map((code) => el('li', {}, code))), button('J’ai noté mes codes', () => again('')));
              }))));
          zone.querySelector('input').focus();
        } catch (error) { note.textContent = error.message; }
      }));
    return zone;
  }

  function qr(size, path) {
    const make = (name, props) => { const node = document.createElementNS('http://www.w3.org/2000/svg', name); for (const [k, v] of Object.entries(props)) node.setAttribute(k, v); return node; };
    const image = make('svg', { viewBox: `-4 -4 ${size + 8} ${size + 8}`, class: 'c-qr', role: 'img', 'aria-label': 'QR code de la double vérification', 'shape-rendering': 'crispEdges' });
    image.append(make('path', { d: path, fill: '#000' }));
    return image;
  }

  globalThis.SannaraCompte = { start(context) { app = context; }, signUp, signIn, forgot, confirmEmail, newPassword, plans, settings };
})();
