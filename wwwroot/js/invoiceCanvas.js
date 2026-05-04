// ─── Helpers Blazor ───────────────────────────────────────────────────────────
window.blazorHelpers = {
    clickElement: function(id) {
        var el = document.getElementById(id);
        if (el) el.click();
    }
};

// ─── Canvas PDF interactif (PDF.js) ──────────────────────────────────────────
window.invoiceCanvas = (function() {
    var canvas, ctx, words = [];
    var pdfW, pdfH, renderW, renderH;
    var activeColor = "#ffffff";
    var _pdfDoc = null;
    var _page = null;
    var _viewport = null;
    var _rendering = false;
    var _lastWord = null;

    // ── Init : charge et rend la page 1 ──
    async function init(canvasId, pdfBase64, pdfWidth, pdfHeight, wordList) {
        canvas = document.getElementById(canvasId);
        if (!canvas) { console.error("[invoiceCanvas] canvas introuvable:", canvasId); return; }
        ctx = canvas.getContext("2d");
        words = wordList || [];
        pdfW = pdfWidth;
        pdfH = pdfHeight;

        try {
            var pdfjsLib = window['pdfjs-dist/build/pdf'];
            if (!pdfjsLib) { console.error("[invoiceCanvas] PDF.js non chargé"); return; }

            pdfjsLib.GlobalWorkerOptions.workerSrc =
                'https://cdnjs.cloudflare.com/ajax/libs/pdf.js/3.11.174/pdf.worker.min.js';

            var binary = atob(pdfBase64);
            var bytes = new Uint8Array(binary.length);
            for (var i = 0; i < binary.length; i++) bytes[i] = binary.charCodeAt(i);

            _pdfDoc = await pdfjsLib.getDocument({ data: bytes }).promise;
            _page = await _pdfDoc.getPage(1);
            _viewport = _page.getViewport({ scale: 1.8 });

            canvas.width = _viewport.width;
            canvas.height = _viewport.height;
            renderW = _viewport.width;
            renderH = _viewport.height;

            await _page.render({ canvasContext: ctx, viewport: _viewport }).promise;
            console.log("[invoiceCanvas] PDF rendu OK", renderW, "x", renderH);
        } catch (e) {
            console.error("[invoiceCanvas] Erreur rendu:", e);
        }
    }

    // ── Re-render la page puis applique le highlight ──
    async function redrawWithHighlight(word) {
        if (!_page || !_viewport || _rendering) return;
        _rendering = true;
        try {
            // Effacer en re-rendant le PDF proprement
            await _page.render({ canvasContext: ctx, viewport: _viewport }).promise;
            if (word) highlight(word);
        } catch (e) {
            // ignore les render task cancelled
        } finally {
            _rendering = false;
        }
    }

    // ── Dessine le highlight d'un mot ──
    function highlight(w) {
        if (!w || !ctx) return;
        var p = toCanvasPx(w);
        ctx.save();
        ctx.globalAlpha = 0.4;
        ctx.fillStyle = activeColor;
        ctx.fillRect(p.x0, p.y0, p.x1 - p.x0, p.y1 - p.y0);
        ctx.globalAlpha = 1;
        ctx.strokeStyle = activeColor;
        ctx.lineWidth = 2;
        ctx.strokeRect(p.x0 - 1, p.y0 - 1, (p.x1 - p.x0) + 2, (p.y1 - p.y0) + 2);
        ctx.restore();
    }

    // ── Conversion coordonnées Azure (pouces) → pixels canvas ──
    function toCanvasPx(w) {
        return {
            x0: w.x0 * (renderW / pdfW),
            y0: w.y0 * (renderH / pdfH),
            x1: w.x1 * (renderW / pdfW),
            y1: w.y1 * (renderH / pdfH)
        };
    }

    // ── Trouve le mot sous le curseur ──
    function findWord(offsetX, offsetY) {
        if (!canvas) return null;
        var rect = canvas.getBoundingClientRect();
        var cssScaleX = canvas.width / rect.width;
        var cssScaleY = canvas.height / rect.height;
        var nx = offsetX * cssScaleX;
        var ny = offsetY * cssScaleY;
        var PAD = 3;
        for (var i = 0; i < words.length; i++) {
            var w = words[i];
            var p = toCanvasPx(w);
            if (nx >= p.x0 - PAD && nx <= p.x1 + PAD &&
                ny >= p.y0 - PAD && ny <= p.y1 + PAD)
                return w;
        }
        return null;
    }

    // ── Événements ──
    function onMouseMove(offsetX, offsetY, color) {
        activeColor = color;
        var word = findWord(offsetX, offsetY);
        if (canvas) canvas.style.cursor = word ? "pointer" : "text";

        // Re-render seulement si le mot change
        var prevText = _lastWord ? _lastWord.text : null;
        var currText = word ? word.text : null;
        if (prevText !== currText) {
            _lastWord = word;
            redrawWithHighlight(word);
        }
    }

    function onMouseLeave() {
        if (canvas) canvas.style.cursor = "default";
        if (_lastWord !== null) {
            _lastWord = null;
            redrawWithHighlight(null); // efface le highlight
        }
    }

    function getWordAt(offsetX, offsetY) {
        var w = findWord(offsetX, offsetY);
        return w ? w.text : null;
    }

    function getLineAt(offsetX, offsetY) {
        var w = findWord(offsetX, offsetY);
        if (!w) return null;
        return words
            .filter(function(x) { return x.page === 0 && Math.abs(x.y0 - w.y0) < 0.05; })
            .sort(function(a, b) { return a.x0 - b.x0; })
            .map(function(x) { return x.text; })
            .join(" ");
    }

    return { init: init, onMouseMove: onMouseMove, onMouseLeave: onMouseLeave, getWordAt: getWordAt, getLineAt: getLineAt };
})();