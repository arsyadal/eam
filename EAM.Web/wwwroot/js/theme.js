window.eamTheme = {
    init: function () {
        var saved = localStorage.getItem('eam-theme');
        var theme = saved || 'dark';
        this.apply(theme);
    },
    toggle: function () {
        var current = document.documentElement.getAttribute('data-bs-theme') || 'dark';
        var next = current === 'dark' ? 'light' : 'dark';
        this.apply(next);
        localStorage.setItem('eam-theme', next);
    },
    apply: function (theme) {
        document.documentElement.setAttribute('data-bs-theme', theme);
        var icon = document.getElementById('theme-icon');
        if (icon) {
            icon.className = theme === 'dark' ? 'bi bi-moon-stars-fill' : 'bi bi-sun-fill';
        }
    }
};
window.eamTheme.init();

window.drawBarChart = function (canvasId, labels, values) {
    var canvas = document.getElementById(canvasId);
    if (!canvas) return;
    var ctx = canvas.getContext('2d');
    var dpr = window.devicePixelRatio || 1;
    var rect = canvas.parentElement.getBoundingClientRect();
    canvas.width = rect.width * dpr;
    canvas.height = 300 * dpr;
    canvas.style.width = rect.width + 'px';
    canvas.style.height = '300px';
    ctx.scale(dpr, dpr);

    var w = rect.width;
    var h = 300;
    var maxVal = Math.max.apply(null, values) || 1;
    var barWidth = Math.min(80, (w - 60) / labels.length - 10);
    var startX = 70;
    var chartTop = 20;
    var chartBottom = h - 40;
    var chartHeight = chartBottom - chartTop;

    var cs = getComputedStyle(document.documentElement);
    var textCol = cs.getPropertyValue('--text-secondary').trim() || '#999';
    var borderCol = cs.getPropertyValue('--border-color').trim() || '#333';
    var accentCol = cs.getPropertyValue('--accent').trim() || '#4a9eff';

    ctx.clearRect(0, 0, w, h);

    ctx.strokeStyle = borderCol;
    ctx.lineWidth = 1;
    for (var i = 0; i <= 4; i++) {
        var y = chartTop + (chartHeight * i / 4);
        ctx.beginPath();
        ctx.moveTo(startX, y);
        ctx.lineTo(w - 20, y);
        ctx.stroke();
        ctx.fillStyle = textCol;
        ctx.font = '11px sans-serif';
        ctx.textAlign = 'right';
        ctx.fillText(Math.round(maxVal * (1 - i / 4)).toLocaleString(), startX - 8, y + 4);
    }

    for (var j = 0; j < labels.length; j++) {
        var x = startX + j * ((w - startX - 40) / labels.length) + ((w - startX - 40) / labels.length - barWidth) / 2;
        var barH = (values[j] / maxVal) * chartHeight;
        var y = chartBottom - barH;

        ctx.fillStyle = accentCol;
        ctx.fillRect(x, y, barWidth, barH);

        ctx.fillStyle = textCol;
        ctx.font = '11px sans-serif';
        ctx.textAlign = 'center';
        ctx.fillText(labels[j], x + barWidth / 2, chartBottom + 20);

        ctx.textAlign = 'center';
        ctx.fillText(values[j].toLocaleString(), x + barWidth / 2, y - 6);
    }
};

window.downloadCsv = function (filename, csvContent) {
    var BOM = '\uFEFF';
    var blob = new Blob([BOM + csvContent], { type: 'text/csv;charset=utf-8;' });
    var url = URL.createObjectURL(blob);
    var link = document.createElement('a');
    link.setAttribute('href', url);
    link.setAttribute('download', filename);
    link.style.display = 'none';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};