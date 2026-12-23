// Frame clock, keyboard and storage for the game; all the rules are in C# (Models/Game.cs).
window.parachute = (() => {
    const sound = window.parachuteSounds;
    const keys = ['ArrowLeft', 'ArrowRight', ' '];
    const gestures = ['pointerdown', 'click', 'keydown'];
    let game = null, stage = null, last = 0, handle = 0;

    function frame(now) {
        if (!game) return;
        const seconds = Math.min((now - last) / 1000, 0.1);   // a hidden tab gets no frames: the game waits
        last = now;
        const [where, volume] = game.invokeMethod('Frame', seconds, stage.clientWidth, stage.clientHeight);
        sound.plane(where, volume);
        handle = requestAnimationFrame(frame);
    }

    function key(e) {
        // Buttons and sliders in the panels keep their normal keys.
        if (!game || !keys.includes(e.key) || e.ctrlKey || e.altKey || e.metaKey) return;
        if (e.target.closest?.('.panel, .hud, a')) return;
        e.preventDefault();
        if (!e.repeat) game.invokeMethodAsync('Key', e.key, e.type === 'keydown');
    }

    // Losing focus while a key is held would otherwise keep steering.
    function release() {
        for (const k of ['ArrowLeft', 'ArrowRight']) game?.invokeMethodAsync('Key', k, false);
    }

    return {
        start(ref, id) {
            game = ref;
            stage = document.getElementById(id);
            last = performance.now();
            addEventListener('keydown', key);
            addEventListener('keyup', key);
            addEventListener('blur', release);
            for (const e of gestures) addEventListener(e, sound.unlock, true);
            document.addEventListener('visibilitychange', sound.visibility);
            handle = requestAnimationFrame(frame);
        },
        stop() {
            game = null;
            cancelAnimationFrame(handle);
            removeEventListener('keydown', key);
            removeEventListener('keyup', key);
            removeEventListener('blur', release);
            for (const e of gestures) removeEventListener(e, sound.unlock, true);
            document.removeEventListener('visibilitychange', sound.visibility);
            sound.close();
        },
        play: name => sound.play(name),
        mute: value => sound.mute(value),
        load(name) { try { return localStorage.getItem('parachute.' + name); } catch { return null; } },
        save(name, json) { try { localStorage.setItem('parachute.' + name, json); } catch { /* private mode: not kept */ } }
    };
})();
