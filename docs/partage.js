// Partage d'un résultat : image et résumé WhatsApp. Utilisé par le site et par l'application.
// Le message vérifié n'est jamais inclus, et les adresses sont désamorcées.
(function () {
  'use strict';

  const hidden = (host) => host.replaceAll('.', '[.]'); // personne ne peut cliquer dessus par erreur

  /** @param r { score, level, levelName, title, foot } */
  async function image(r) {
    await document.fonts?.load('800 40px Manrope').catch(() => {});
    const canvas = document.createElement('canvas'), c = canvas.getContext('2d');
    canvas.width = canvas.height = 1080;
    const font = (weight, size) => { c.font = `${weight} ${size}px Manrope, "Segoe UI", sans-serif`; };
    c.fillStyle = '#06262A'; c.fillRect(0, 0, 1080, 1080);
    c.strokeStyle = '#1D5155'; c.lineWidth = 3;
    for (const radius of [180, 330, 480]) { c.beginPath(); c.arc(1000, 90, radius, 0, 7); c.stroke(); }
    c.fillStyle = '#8ADBD0'; font(800, 52); c.fillText('Sannara', 80, 140);
    c.fillStyle = { high: '#FF9A91', mid: '#FFB26B', low: '#A9CFCB' }[r.level]; font(800, 300); c.fillText(r.score, 64, 500);
    const width = c.measureText(String(r.score)).width; font(800, 64); c.fillText('/ 100', 90 + width, 500);
    font(800, 48); c.fillText(r.levelName, 80, 600);
    c.fillStyle = '#E3F3F1'; font(800, 68);
    let line = '', y = 710;
    for (const word of r.title.split(' ')) {
      if (line && c.measureText(line + ' ' + word).width > 920) { c.fillText(line, 80, y); y += 84; line = word; } else line = line ? line + ' ' + word : word;
    }
    c.fillText(line, 80, y);
    c.fillStyle = '#A9CFCB'; font(600, 40); c.fillText(r.foot, 80, 1000);
    return new Promise((done) => canvas.toBlob(done));
  }

  /** @param r { score, levelName, title, proofs: [text], hosts, sites: [un, plusieurs], advice } */
  function whatsapp(r) {
    const lines = [`*Sannara : ${r.score}/100, ${r.levelName.toLowerCase()}*`, r.title, '', ...r.proofs.slice(0, 6).map((p) => '• ' + p)];
    if (r.proofs.length) lines.push('');
    const hosts = r.hosts.slice(0, 3).map(hidden);
    if (hosts.length) lines.push(r.sites[hosts.length > 1 ? 1 : 0] + hosts.join(', '), '');
    lines.push(r.advice);
    // WhatsApp rend les adresses cliquables : on les désamorce aussi dans les preuves.
    const text = lines.join('\n').replace(/\b([a-z0-9-]+(?:\.[a-z0-9-]+)+)\b/gi, (m) => (m === 'amendes.justice.gov.ma' ? m : hidden(m)));
    return 'https://wa.me/?text=' + encodeURIComponent(text);
  }

  globalThis.SannaraPartage = { image, whatsapp, hidden };
})();
