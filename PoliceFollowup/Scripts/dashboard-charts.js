// Shared chart helpers for لوحة الإحصائيات and إنتاجية المستخدمين (plain HTML/SVG, no library).
// Each chart renders into <div class="card-c" id="..."><div class="viz"></div></div> and adds a table view for the «جدول» button.
(function () {
    var tip = document.getElementById('tip');
    window.showTip = function (e, html) { tip.innerHTML = html; tip.style.opacity = 1; moveTip(e); };
    window.moveTip = function (e) {
        var x = e.clientX - tip.offsetWidth - 12, y = e.clientY - tip.offsetHeight - 10;
        tip.style.left = Math.max(8, x) + 'px'; tip.style.top = Math.max(8, y) + 'px';
    };
    window.hideTip = function () { tip.style.opacity = 0; };
})();

function esc(s) { var d = document.createElement('div'); d.textContent = s == null ? '' : String(s); return d.innerHTML; }
function fmt(n) { return Number(n || 0).toLocaleString('en-US'); }

function tableHtml(items, head) {
    return '<table class="tview"><thead><tr><th>' + esc(head) + '</th><th style="text-align:left">العدد</th></tr></thead><tbody>' +
        items.map(function (i) { return '<tr><td>' + esc(i.label) + '</td><td>' + fmt(i.value) + '</td></tr>'; }).join('') + '</tbody></table>';
}

function hbars(id, items, head) {
    var card = document.getElementById(id), viz = card.querySelector('.viz');
    if (!items || !items.length) { viz.innerHTML = '<div class="empty">لا توجد بيانات</div>'; return; }
    var max = Math.max.apply(null, items.map(function (i) { return i.value; })) || 1;
    var total = items.reduce(function (a, i) { return a + i.value; }, 0) || 1;
    viz.innerHTML = items.map(function (i) {
        var muted = (i.label === 'أخرى' || i.label === 'غير محدد') ? ' muted' : '';
        var pct = Math.round(i.value * 100 / total);
        return '<div class="hb-row" data-tip="' + esc(i.label) + ' — <b>' + fmt(i.value) + '</b> (' + pct + '%)">' +
            '<span class="hb-lbl" title="' + esc(i.label) + '">' + esc(i.label) + '</span>' +
            '<span class="hb-trk"><span class="hb-bar' + muted + '" style="width:' + (i.value * 100 / max) + '%"></span></span>' +
            '<span class="hb-val">' + fmt(i.value) + '</span></div>';
    }).join('');
    card.querySelectorAll('.tview').forEach(function (t) { t.remove(); });
    card.insertAdjacentHTML('beforeend', tableHtml(items, head));
}

function columns(id, items, head, rtl) {
    var card = document.getElementById(id), viz = card.querySelector('.viz');
    if (!items || !items.length) { viz.innerHTML = '<div class="empty">لا توجد بيانات</div>'; return; }
    var max = Math.max.apply(null, items.map(function (i) { return i.value; })) || 1;
    var dir = rtl ? ' style="direction:rtl"' : '';
    viz.innerHTML = '<div class="cols"' + dir + '>' + items.map(function (i) {
        return '<div class="col" data-tip="' + esc(i.label) + ' — <b>' + fmt(i.value) + '</b>">' +
            '<span class="v">' + (i.value ? fmt(i.value) : '') + '</span>' +
            '<span class="bar' + (i.label === 'غير محدد' ? ' muted' : '') + '" style="height:' + (i.value * 100 / max * 0.88) + '%"></span></div>';
    }).join('') + '</div><div class="xlbls"' + dir + '>' + items.map(function (i) { return '<span>' + esc(i.label) + '</span>'; }).join('') + '</div>';
    card.querySelectorAll('.tview').forEach(function (t) { t.remove(); });
    card.insertAdjacentHTML('beforeend', tableHtml(items, head || 'السنة'));
}

var PAL = ['var(--c1)', 'var(--c2)', 'var(--c3)', 'var(--c4)'];
function isOther(l) { return l === 'أخرى' || l === 'غير محدد'; }
function emptyViz(viz, items) { if (items && items.length) return false; viz.innerHTML = '<div class="empty">لا توجد بيانات</div>'; return true; }
function putTable(card, items, head) {
    card.querySelectorAll('.tview').forEach(function (t) { t.remove(); });
    card.insertAdjacentHTML('beforeend', tableHtml(items, head));
}

// donut / pie: hues in fixed order, gray for «غير محدد / أخرى», 2px gap between segments, legend with values
function donut(id, items, head, centerLabel, kind) {
    var card = document.getElementById(id), viz = card.querySelector('.viz');
    if (emptyViz(viz, items)) return;
    var total = items.reduce(function (a, i) { return a + i.value; }, 0) || 1;
    var pie = kind === 'pie';
    var r = pie ? 40 : 60, C = 2 * Math.PI * r, off = 0, ci = 0, gap = items.length > 1 ? 2 : 0;
    var colors = items.map(function (i) { return isOther(i.label) ? 'var(--c0)' : PAL[ci++ % PAL.length]; });
    var segs = items.map(function (i, n) {
        var len = i.value / total * C, pct = Math.round(i.value * 100 / total);
        var seg = '<circle class="seg" cx="85" cy="85" r="' + r + '" style="stroke:' + colors[n] + (pie ? ';stroke-width:80' : '') + '" stroke-dasharray="' + Math.max(len - gap, 0.5) + ' ' + C +
            '" stroke-dashoffset="' + (-off) + '" data-tip="' + esc(i.label) + ' — <b>' + fmt(i.value) + '</b> (' + pct + '%)"></circle>';
        off += len; return seg;
    }).join('');
    var ctr = pie ? '' : '<text class="ctr-n" x="85" y="88" text-anchor="middle">' + fmt(total) + '</text>' +
        '<text class="ctr-l" x="85" y="106" text-anchor="middle">' + esc(centerLabel || 'الإجمالي') + '</text>';
    viz.innerHTML = '<div class="donut"><svg viewBox="0 0 170 170"><g transform="rotate(-90 85 85)">' + segs + '</g>' + ctr + '</svg>' +
        '<ul class="lgd">' + items.map(function (i, n) {
            return '<li data-tip="' + esc(i.label) + ' — <b>' + fmt(i.value) + '</b>"><span class="sw" style="background:' + colors[n] + '"></span><span>' + esc(i.label) +
                '</span><span class="lv">' + fmt(i.value) + ' · ' + Math.round(i.value * 100 / total) + '%</span></li>';
        }).join('') + '</ul></div>';
    putTable(card, items, head);
}

// line chart: two series on one shared count axis, one year range
function lines(id, series, xHead) {
    var card = document.getElementById(id), viz = card.querySelector('.viz');
    var years = {};
    series.forEach(function (s) { (s.items || []).forEach(function (i) { years[i.label] = 1; }); });
    var xs = Object.keys(years).sort();
    if (!xs.length) { viz.innerHTML = '<div class="empty">لا توجد بيانات</div>'; return; }
    series.forEach(function (s) { var m = {}; (s.items || []).forEach(function (i) { m[i.label] = i.value; }); s.vals = xs.map(function (y) { return m[y] || 0; }); });
    var max = Math.max.apply(null, series.map(function (s) { return Math.max.apply(null, s.vals); })) || 1;
    // ~5 gridlines on a 1/2/5 step
    var raw = max / 5, mag = Math.pow(10, Math.floor(Math.log10(raw))), f = raw / mag;
    var step = Math.max(1, (f <= 1 ? 1 : f <= 2 ? 2 : f <= 5 ? 5 : 10) * mag), top = Math.ceil(max / step) * step;
    var W = 900, H = 200, L = 40, R = 20, T = 24, B = 30, pw = W - L - R, ph = H - T - B;
    var X = function (n) { return L + (xs.length === 1 ? pw / 2 : n * pw / (xs.length - 1)); };
    var Y = function (v) { return T + ph - v / top * ph; };
    var g = '';
    for (var v = 0; v <= top; v += step) g += '<line class="grid" x1="' + L + '" x2="' + (W - R) + '" y1="' + Y(v) + '" y2="' + Y(v) + '"/><text class="ax" x="' + (L - 8) + '" y="' + (Y(v) + 4) + '" text-anchor="end">' + v + '</text>';
    xs.forEach(function (y, n) { g += '<text class="ax" x="' + X(n) + '" y="' + (H - 8) + '" text-anchor="middle">' + y + '</text>'; });
    series.forEach(function (s) {
        var pts = s.vals.map(function (v, n) { return X(n) + ',' + Y(v); }).join(' ');
        g += '<polygon class="area" fill="' + s.color + '" points="' + X(0) + ',' + Y(0) + ' ' + pts + ' ' + X(xs.length - 1) + ',' + Y(0) + '"/>';
        g += '<polyline class="ln" stroke="' + s.color + '" points="' + pts + '"/>';
        var pk = s.vals.indexOf(Math.max.apply(null, s.vals));
        g += '<text class="lbl-v" fill="' + s.color + '" x="' + X(pk) + '" y="' + (Y(s.vals[pk]) - 10) + '" text-anchor="middle">' + fmt(s.vals[pk]) + '</text>';
        s.vals.forEach(function (v, n) { g += '<circle class="pt" r="4.5" fill="' + s.color + '" cx="' + X(n) + '" cy="' + Y(v) + '"/>'; });
    });
    // one hover column per x value showing every series
    xs.forEach(function (y, n) {
        var w = xs.length === 1 ? pw : pw / (xs.length - 1);
        var tipTxt = '<b>' + y + '</b><br>' + series.map(function (s) { return esc(s.name) + ': <b>' + fmt(s.vals[n]) + '</b>'; }).join('<br>');
        g += '<rect class="hit" x="' + (X(n) - w / 2) + '" y="' + T + '" width="' + w + '" height="' + ph + '" data-tip="' + tipTxt.replace(/"/g, '&quot;') + '"/>' +
             '<line class="guide" x1="' + X(n) + '" x2="' + X(n) + '" y1="' + T + '" y2="' + (T + ph) + '"/>';
    });
    viz.innerHTML = '<div class="lc"><svg viewBox="0 0 ' + W + ' ' + H + '" style="direction:ltr">' + g + '</svg>' +
        '<div class="lc-lgd">' + series.map(function (s) { return '<span style="--k:' + s.color + '">' + esc(s.name) + '</span>'; }).join('') + '</div></div>';
    card.querySelectorAll('.tview').forEach(function (t) { t.remove(); });
    card.insertAdjacentHTML('beforeend', '<table class="tview"><thead><tr><th>' + esc(xHead || 'السنة') + '</th>' + series.map(function (s) { return '<th style="text-align:left">' + esc(s.name) + '</th>'; }).join('') +
        '</tr></thead><tbody>' + xs.map(function (y, n) { return '<tr><td>' + y + '</td>' + series.map(function (s) { return '<td>' + fmt(s.vals[n]) + '</td>'; }).join('') + '</tr>'; }).join('') + '</tbody></table>');
}

// hover tooltips + table toggle (event delegation)
document.addEventListener('mouseover', function (e) {
    var t = e.target.closest('[data-tip]'); if (t) showTip(e, t.getAttribute('data-tip'));
});
document.addEventListener('mousemove', function (e) { if (e.target.closest('[data-tip]')) moveTip(e); });
document.addEventListener('mouseout', function (e) { if (e.target.closest('[data-tip]')) hideTip(); });
document.addEventListener('click', function (e) {
    var b = e.target.closest('.tbtn'); if (!b) return;
    var card = b.closest('.card-c'); card.classList.toggle('as-table');
    b.textContent = card.classList.contains('as-table') ? 'رسم' : 'جدول';
});
