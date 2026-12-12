(function () {
    var btn = document.getElementById('cpr-toggle');
    var pulse = document.getElementById('cpr-pulse');
    var count = document.getElementById('cpr-count');

    if (!btn || !pulse || !count)
        return;

    var BPM = 110,
        timer = null,
        n = 0,
        ctx = null;

    function beep() {
        if (!ctx)
            return;

        var o = ctx.createOscillator(),
            g = ctx.createGain();

        o.frequency.value = 880;
        g.gain.value = 0.15;
        o.connect(g);
        g.connect(ctx.destination);
        o.start();
        o.stop(ctx.currentTime + 0.06);
    }

    function tick() {
        n++;
        count.textContent = n;
        pulse.classList.add('on');
        setTimeout(function () {
            pulse.classList.remove('on');
        }, 120);
        beep();
    }

    btn.addEventListener('click', function () {
        if (timer) {
            clearInterval(timer);
            timer = null;
            btn.textContent = 'Start timer';
            return;
        }

        try {
            ctx = ctx || new (window.AudioContext || window.webkitAudioContext)();
        } catch (e) {
            ctx = null;
        }

        n = 0;
        tick();
        timer = setInterval(tick, 60000 / BPM);
        btn.textContent = 'Stop timer';
    });
})();
