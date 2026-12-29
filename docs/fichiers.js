// Lit un PDF ou l'image d'un QR code dans le navigateur. Aucun lien n'est ouvert, aucun code du fichier n'est exécuté.
(function () {
  'use strict';

  const MAX_SIZE = 10 * 1024 * 1024, MAX_PAGES = 50, MAX_DRAWN = 5, MAX_EXPANDED = 30 * 1024 * 1024;

  /** Erreur dont le code désigne un message de textes.js. */
  class FileError extends Error { constructor(code) { super(code); this.code = code; } }

  const loaded = {};
  function load(file) {
    return loaded[file] ??= new Promise((resolve, reject) => {
      const script = document.createElement('script');
      script.src = 'bibliotheques/' + file;
      script.onload = resolve;
      script.onerror = () => { delete loaded[file]; reject(new FileError('fileLoad')); };
      document.head.append(script);
    });
  }

  /** Renvoie { text } pour un QR code, ou { document } pour un PDF. */
  async function read(file) {
    if (file.size > MAX_SIZE) throw new FileError('fileBig');
    const bytes = new Uint8Array(await file.arrayBuffer());
    // Le type vient du contenu : l'extension peut mentir.
    if (latin1(bytes.subarray(0, 1024)).includes('%PDF-')) return { document: await readPdf(bytes, file.name) };

    let image;
    try { image = await createImageBitmap(new Blob([bytes])); } catch { throw new FileError('fileType'); }
    await load('jsqr.js');
    const text = findQr(image);
    image.close();
    if (!text) throw new FileError('fileNoQr');
    return { text };
  }

  // ---------- QR code ----------

  // Essaie plusieurs tailles : un petit code dans une grande photo, ou l'inverse.
  function findQr(image) {
    for (const size of [1000, 600, 1800]) {
      const scale = Math.min(size / Math.max(image.width, image.height), 4);
      const width = Math.max(1, Math.round(image.width * scale)), height = Math.max(1, Math.round(image.height * scale));
      const canvas = document.createElement('canvas');
      canvas.width = width + 40;
      canvas.height = height + 40;
      const context = canvas.getContext('2d', { willReadFrequently: true });
      context.fillStyle = '#fff'; // marge blanche, que les lecteurs attendent autour du code
      context.fillRect(0, 0, canvas.width, canvas.height);
      context.drawImage(image, 20, 20, width, height);
      const pixels = context.getImageData(0, 0, canvas.width, canvas.height);
      const code = globalThis.jsQR(pixels.data, pixels.width, pixels.height, { inversionAttempts: 'attemptBoth' });
      if (code?.data.trim()) return code.data.trim();
    }
    return null;
  }

  // ---------- PDF ----------

  async function readPdf(bytes, name) {
    await Promise.all([load('pdf.js'), load('jsqr.js')]);
    const { links: hidden, active, locked } = await readStructure(bytes);

    const links = [], seen = new Set();
    const add = (target, visible = '', qr = false) => {
      if (!/^https?:\/\//i.test(target) || seen.has(target + visible + qr)) return;
      seen.add(target + visible + qr);
      links.push({ target, visible, qr });
    };

    let text = '', pdf;
    const task = globalThis.pdfjsLib.getDocument({
      data: bytes.slice(), isEvalSupported: false, enableXfa: false, disableFontFace: true, useWasm: false,
      useWorkerFetch: false, stopAtErrors: false, verbosity: 0, maxImageSize: 20_000_000,
    });
    try {
      pdf = await task.promise;
      for (let i = 1; i <= Math.min(pdf.numPages, MAX_PAGES); i++) {
        const page = await pdf.getPage(i);
        const content = await page.getTextContent();
        text += content.items.map((item) => (item.str ?? '') + (item.hasEOL ? '\n' : '')).join('') + '\n';
        for (const note of await page.getAnnotations())
          if (note.subtype === 'Link') add(note.url ?? note.unsafeUrl ?? '', (note.overlaidText ?? '').trim());
        if (i <= MAX_DRAWN) add(await findQrInPage(page) ?? '', '', true);
        page.cleanup();
      }
    } catch (error) {
      if (error?.name === 'PasswordException') throw new FileError('fileLocked');
      if (!pdf && !hidden.length && !active) throw new FileError('fileBroken');
    } finally {
      await task.destroy();
    }

    // Les liens visibles d'abord, puis ceux trouvés seulement dans la structure.
    const known = new Set(links.map((l) => l.target));
    for (const target of hidden) if (!known.has(target)) add(target);
    text = text.trim();
    return { name, text, links, active, locked, scan: !text };
  }

  async function findQrInPage(page) {
    try {
      const base = page.getViewport({ scale: 1 });
      const viewport = page.getViewport({ scale: Math.min(1400 / Math.max(base.width, base.height), 3) });
      const canvas = document.createElement('canvas');
      canvas.width = Math.ceil(viewport.width);
      canvas.height = Math.ceil(viewport.height);
      await page.render({ canvas, viewport, annotationMode: 0 }).promise;
      return findQr(canvas);
    } catch { return null; } // une page impossible à dessiner ne doit pas arrêter l'analyse
  }

  // Même méthode que PdfReader.cs : on lit la structure du fichier, sans l'exécuter.
  const ACTIVE = { JavaScript: 'JavaScript', JS: 'JavaScript', Launch: 'Launch', SubmitForm: 'SubmitForm', ImportData: 'ImportData', RichMedia: 'RichMedia' };

  async function readStructure(bytes) {
    const raw = latin1(bytes), parts = [];
    let at = 0, budget = MAX_EXPANDED;
    for (;;) {
      const start = raw.indexOf('stream', at);
      if (start < 0) break;
      const before = raw.slice(at, start);
      parts.push(before);
      if (!before.trimEnd().endsWith('>>')) { at = start + 6; continue; } // un leurre, pas un vrai flux

      let from = start + 6;
      if (raw[from] === '\r') from++;
      if (raw[from] === '\n') from++;
      const end = raw.indexOf('endstream', from);
      if (end < 0) { at = from; break; }
      if (before.slice(Math.max(0, before.lastIndexOf(' obj'))).includes('ObjStm')) {
        const data = await inflate(bytes.subarray(from, end), budget);
        budget -= data.length;
        parts.push(latin1(data));
      }
      at = end + 9;
    }
    parts.push(raw.slice(at));
    const structure = parts.join('\n');

    // Un nom peut être masqué : /J#61vaScript vaut /JavaScript.
    const names = new Set();
    for (const m of structure.matchAll(/\/([A-Za-z0-9#]{2,60})/g))
      names.add(m[1].replace(/#([0-9A-Fa-f]{2})/g, (_, hex) => String.fromCharCode(parseInt(hex, 16))));

    const links = [];
    for (const m of structure.matchAll(/\/URI\s*(?:\(((?:\\.|[^\\)]){1,4000})\)|<([0-9A-Fa-f\s]{1,8000})>)/gs))
      links.push(m[1] !== undefined ? m[1].replace(/\\(.)/g, '$1') : (m[2].replace(/\s/g, '').match(/..?/g) ?? []).map((h) => String.fromCharCode(parseInt(h.padEnd(2, '0'), 16))).join(''));

    const active = [...new Set(Object.keys(ACTIVE).filter((n) => names.has(n)).map((n) => ACTIVE[n]))].join(', ');
    return { links: [...new Set(links)], active, locked: names.has('Encrypt') };
  }

  async function inflate(data, budget) {
    const chunks = [];
    let size = 0;
    try {
      const reader = new Blob([data]).stream().pipeThrough(new DecompressionStream('deflate')).getReader();
      for (;;) {
        const { done, value } = await reader.read();
        if (done) break;
        size += value.length;
        if (size > budget) { await reader.cancel(); break; }
        chunks.push(value);
      }
    } catch { /* chiffré ou abîmé : on garde ce qui a été lu */ }
    const all = new Uint8Array(chunks.reduce((sum, c) => sum + c.length, 0));
    let at = 0;
    for (const c of chunks) { all.set(c, at); at += c.length; }
    return all;
  }

  // Un octet = un caractère.
  function latin1(bytes) {
    let text = '';
    for (let i = 0; i < bytes.length; i += 8192) text += String.fromCharCode(...bytes.subarray(i, i + 8192));
    return text;
  }

  globalThis.SannaraFichiers = { read };
})();
