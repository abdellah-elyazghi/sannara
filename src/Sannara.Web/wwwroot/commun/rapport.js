// Fabrique le rapport PDF dans le navigateur. Chaque page est dessinée puis rangée dans le PDF en image :
// l'arabe s'affiche bien, et aucun lien du rapport n'est cliquable.
(function () {
  'use strict';

  const W = 1240, H = 1754, MARGIN = 110, BOTTOM = H - 80; // A4 à 150 points par pouce
  const COLORS = ['#B4232B', '#8F4A00', '#6F5500', '#0B5D5E', '#5B3FA0'];
  const LEVEL = { high: '#B4232B', mid: '#8F4A00', low: '#456364' };

  /** @param r { score, level, levelName, title, date, sections, foot, name } */
  async function build(r) {
    await document.fonts?.load('800 40px Manrope').catch(() => {});
    const pages = [];
    let c, y;

    const font = (weight, size) => { c.font = `${weight} ${size}px Manrope, "Segoe UI", Tahoma, sans-serif`; };
    const line = (color = '#A9CBC8', height = 2) => { c.fillStyle = color; c.fillRect(MARGIN, y, W - 2 * MARGIN, height); };

    function newPage() {
      const canvas = document.createElement('canvas');
      canvas.width = W;
      canvas.height = H;
      c = canvas.getContext('2d');
      c.fillStyle = '#fff';
      c.fillRect(0, 0, W, H);
      c.textBaseline = 'alphabetic';
      pages.push(canvas);
      y = MARGIN;
      font(800, 40); c.fillStyle = '#0B5D5E'; c.fillText('Sannara', MARGIN, y + 30);
      font(500, 24); c.fillStyle = '#456364'; c.textAlign = 'right'; c.fillText(r.date, W - MARGIN, y + 30); c.textAlign = 'left';
      y += 56; line('#0B5D5E', 5); y += 50;
    }

    const need = (height) => { if (y + height > BOTTOM) newPage(); };

    // Coupe le texte à la largeur, y compris les longues adresses sans espace.
    function wrap(text, width) {
      const lines = [];
      for (const paragraph of text.split('\n')) {
        let current = '';
        for (let word of paragraph.split(/(?<=\s)/)) {
          while (c.measureText(word.trimEnd()).width > width) {
            if (current) { lines.push(current); current = ''; }
            let cut = word.length;
            while (cut > 1 && c.measureText(word.slice(0, cut)).width > width) cut = Math.floor(cut * 0.9);
            lines.push(word.slice(0, cut));
            word = word.slice(cut);
          }
          if (c.measureText((current + word).trimEnd()).width > width) { lines.push(current); current = word; } else current += word;
        }
        lines.push(current);
      }
      return lines;
    }

    function write(text, { x = MARGIN, width = W - 2 * MARGIN, weight = 500, size = 26, color = '#0A2E31', gap = 1.45, max = Infinity } = {}) {
      font(weight, size);
      let lines = wrap(text, width);
      if (lines.length > max) lines = [...lines.slice(0, max), '…'];
      for (const l of lines) {
        need(size * gap);
        font(weight, size);
        c.fillStyle = color;
        const arabic = /[\u0590-\u08FF]/.test(l);
        c.direction = arabic ? 'rtl' : 'ltr';
        c.textAlign = arabic ? 'right' : 'left';
        c.fillText(l.trimEnd(), arabic ? x + width : x, y + size);
        c.direction = 'ltr';
        c.textAlign = 'left';
        y += size * gap;
      }
    }

    newPage();
    font(800, 170); c.fillStyle = LEVEL[r.level]; c.fillText(r.score, MARGIN - 6, y + 135);
    const left = MARGIN + c.measureText(String(r.score)).width + 46, top = y;
    write(r.levelName, { x: left, width: W - MARGIN - left, weight: 800, size: 30, color: LEVEL[r.level] });
    write(r.title, { x: left, width: W - MARGIN - left, weight: 800, size: 42, gap: 1.2 });
    y = Math.max(y, top + 165) + 24;

    for (const section of r.sections) {
      need(130);
      write(section.title, { weight: 800, size: 32 });
      y += 10;
      if (section.text) { line(); y += 14; write(section.text, { max: 45 }); y += 8; line(); y += 14; }
      for (const [i, p] of (section.proofs ?? []).entries()) {
        need(100);
        line(); y += 12;
        const start = y, page = pages.length;
        write(p.name, { x: MARGIN + 50, width: W - 2 * MARGIN - 170, weight: 800 });
        write(p.why, { x: MARGIN + 50, width: W - 2 * MARGIN - 170, color: '#456364' });
        if (pages.length === page) {
          font(800, 28); c.fillStyle = COLORS[i % COLORS.length];
          c.fillText(i + 1, MARGIN, start + 27);
          c.textAlign = 'right'; c.fillText('+' + p.points, W - MARGIN, start + 27); c.textAlign = 'left';
        }
        y += 14;
      }
      for (const item of section.list ?? []) {
        need(40);
        c.fillStyle = '#0B5D5E'; c.beginPath(); c.arc(MARGIN + 10, y + 18, 6, 0, 7); c.fill();
        write(item, { x: MARGIN + 36, width: W - 2 * MARGIN - 36 });
        y += 6;
      }
      y += 24;
    }
    need(64); line(); y += 14;
    write(r.foot, { size: 22, color: '#456364' });

    const images = [];
    for (const canvas of pages) images.push(new Uint8Array(await (await new Promise((done) => canvas.toBlob(done, 'image/jpeg', 0.9))).arrayBuffer()));
    return new Blob(assemble(images, r.title), { type: 'application/pdf' });
  }

  // Un PDF est une suite d'objets numérotés, puis la table de leurs positions.
  function assemble(images, title) {
    const encoder = new TextEncoder(), parts = [], offsets = [];
    let size = 0;
    const push = (data) => { const bytes = typeof data === 'string' ? encoder.encode(data) : data; parts.push(bytes); size += bytes.length; };
    const object = (body, stream) => {
      offsets.push(size);
      push(`${offsets.length} 0 obj\n${body}\n`);
      if (stream) { push('stream\n'); push(stream); push('\nendstream\n'); }
      push('endobj\n');
    };
    const utf16 = '<FEFF' + [...Array(title.length)].map((_, i) => title.charCodeAt(i).toString(16).padStart(4, '0')).join('') + '>';

    push('%PDF-1.4\n');
    object('<< /Type /Catalog /Pages 2 0 R >>');
    object(`<< /Type /Pages /Count ${images.length} /Kids [${images.map((_, i) => `${4 + i * 3} 0 R`).join(' ')}] >>`);
    object(`<< /Title ${utf16} /Producer (Sannara) >>`);
    images.forEach((image, i) => {
      const n = 4 + i * 3, draw = encoder.encode('q 595 0 0 842 0 0 cm /I Do Q');
      object(`<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Contents ${n + 1} 0 R /Resources << /XObject << /I ${n + 2} 0 R >> >> >>`);
      object(`<< /Length ${draw.length} >>`, draw);
      object(`<< /Type /XObject /Subtype /Image /Width ${W} /Height ${H} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length ${image.length} >>`, image);
    });
    const table = size;
    push(`xref\n0 ${offsets.length + 1}\n0000000000 65535 f \n${offsets.map((o) => String(o).padStart(10, '0') + ' 00000 n \n').join('')}`);
    push(`trailer\n<< /Size ${offsets.length + 1} /Root 1 0 R /Info 3 0 R >>\nstartxref\n${table}\n%%EOF\n`);
    return parts;
  }

  globalThis.SannaraRapport = { build };
})();
