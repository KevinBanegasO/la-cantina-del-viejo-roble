/**
 * ============================================================================
 * 1. MOTOR DE AUDIO SINTETIZADO (WEB AUDIO API - SIN ARCHIVOS EXTERNOS)
 * ============================================================================
 */
class SoundFX {
  constructor() {
    this.ctx = null;
    this.muted = false;
  }

  init() {
    if (!this.ctx) {
      const AudioCtx = window.AudioContext || window.webkitAudioContext;
      this.ctx = new AudioCtx();
      this.out = this.ctx.createGain();
      this.out.connect(this.ctx.destination);
    }
    this.out.gain.value = settings.volume / 100;
    if (this.ctx.state === 'suspended') {
      this.ctx.resume();
    }
  }

  toggleMute() {
    this.muted = !this.muted;
    return this.muted;
  }

  // Sonido cristalino de botella / servir líquido
  playBottle(pitch = 520) {
    showCaption(t('caption.pour'));
    if (this.muted) return;
    this.init();
    const now = this.ctx.currentTime;
    const osc = this.ctx.createOscillator();
    const gain = this.ctx.createGain();
    osc.type = 'sine';
    osc.frequency.setValueAtTime(pitch, now);
    osc.frequency.exponentialRampToValueAtTime(pitch * 1.45, now + 0.09);

    gain.gain.setValueAtTime(0.18, now);
    gain.gain.exponentialRampToValueAtTime(0.001, now + 0.14);

    osc.connect(gain);
    gain.connect(this.out);
    osc.start(now);
    osc.stop(now + 0.14);
  }

  // Sonido metálico de monedas al cobrar
  playCoin() {
    showCaption(t('caption.coins'));
    if (this.muted) return;
    this.init();
    const now = this.ctx.currentTime;
    [987.77, 1318.51].forEach((freq, i) => {
      const osc = this.ctx.createOscillator();
      const gain = this.ctx.createGain();
      osc.type = 'triangle';
      osc.frequency.setValueAtTime(freq, now + i * 0.06);
      gain.gain.setValueAtTime(0.22, now + i * 0.06);
      gain.gain.exponentialRampToValueAtTime(0.001, now + i * 0.06 + 0.28);
      osc.connect(gain);
      gain.connect(this.out);
      osc.start(now + i * 0.06);
      osc.stop(now + i * 0.06 + 0.28);
    });
  }

  // Campana de barra / calma / fin de noche
  playBell(freq = 1180) {
    showCaption(t('caption.bell'));
    if (this.muted) return;
    this.init();
    const now = this.ctx.currentTime;
    [1, 2.02, 2.98].forEach((mult, idx) => {
      const osc = this.ctx.createOscillator();
      const gain = this.ctx.createGain();
      osc.type = 'sine';
      osc.frequency.setValueAtTime(freq * mult, now);
      gain.gain.setValueAtTime(0.22 / (idx + 1), now);
      gain.gain.exponentialRampToValueAtTime(0.0008, now + 0.75);
      osc.connect(gain);
      gain.connect(this.out);
      osc.start(now);
      osc.stop(now + 0.75);
    });
  }

  // Golpe grave de pelea / error
  playBrawl() {
    showCaption(t('caption.brawl'));
    if (this.muted) return;
    this.init();
    const now = this.ctx.currentTime;
    const osc = this.ctx.createOscillator();
    const gain = this.ctx.createGain();
    osc.type = 'sawtooth';
    osc.frequency.setValueAtTime(140, now);
    osc.frequency.exponentialRampToValueAtTime(48, now + 0.35);
    gain.gain.setValueAtTime(0.25, now);
    gain.gain.exponentialRampToValueAtTime(0.001, now + 0.36);
    osc.connect(gain);
    gain.connect(this.out);
    osc.start(now);
    osc.stop(now + 0.36);
  }

  // Voz de cada tipo de cliente (un balbuceo corto)
  playVoice(pitch = 200) {
    if (this.muted) return;
    this.init();
    const now = this.ctx.currentTime;
    [1, 1.25, 1.1].forEach((mult, i) => {
      const osc = this.ctx.createOscillator();
      const gain = this.ctx.createGain();
      osc.type = 'triangle';
      osc.frequency.setValueAtTime(pitch * mult, now + i * 0.07);
      gain.gain.setValueAtTime(0.06, now + i * 0.07);
      gain.gain.exponentialRampToValueAtTime(0.001, now + i * 0.07 + 0.06);
      osc.connect(gain);
      gain.connect(this.out);
      osc.start(now + i * 0.07);
      osc.stop(now + i * 0.07 + 0.07);
    });
  }

  playMeow() {
    showCaption(t('caption.meow'));
    if (this.muted) return;
    this.init();
    const now = this.ctx.currentTime;
    const osc = this.ctx.createOscillator();
    const gain = this.ctx.createGain();
    osc.type = 'sine';
    osc.frequency.setValueAtTime(520, now);
    osc.frequency.linearRampToValueAtTime(880, now + 0.18);
    osc.frequency.linearRampToValueAtTime(480, now + 0.5);
    gain.gain.setValueAtTime(0.001, now);
    gain.gain.linearRampToValueAtTime(0.11, now + 0.08);
    gain.gain.exponentialRampToValueAtTime(0.001, now + 0.52);
    osc.connect(gain);
    gain.connect(this.out);
    osc.start(now);
    osc.stop(now + 0.55);
  }

  // Murmullo de la gente, chisporroteo de la chimenea y un laúd suave
  startAmbience() {
    this.init();
    if (this.noise) return;
    const rate = this.ctx.sampleRate;
    this.noise = this.ctx.createBuffer(1, rate * 2, rate);
    const data = this.noise.getChannelData(0);
    for (let i = 0; i < data.length; i++) data[i] = Math.random() * 2 - 1;

    const src = this.ctx.createBufferSource();
    src.buffer = this.noise;
    src.loop = true;
    const filter = this.ctx.createBiquadFilter();
    filter.type = 'bandpass';
    filter.frequency.value = 360;
    filter.Q.value = 0.6;
    this.murmur = this.ctx.createGain();
    this.murmur.gain.value = 0;
    src.connect(filter);
    filter.connect(this.murmur);
    this.murmur.connect(this.out);
    src.start();

    this.nextNote = 0;
    this.step = 0;
    setInterval(() => this.ambienceTick(), 100);
  }

  ambienceTick() {
    if (!this.ctx || this.ctx.state !== 'running') return;
    const now = this.ctx.currentTime;
    const live = state.screen === 'PLAYING' && !modal && !this.muted;

    const crowd = state.customers.filter(c => c.state === 'SEATED').length;
    this.murmur.gain.setTargetAtTime(live && settings.ambience ? 0.02 + crowd * 0.006 : 0, now, 0.4);

    if (live && settings.ambience && Math.random() < 0.3) {
      const burst = this.ctx.createBufferSource();
      burst.buffer = this.noise;
      const hp = this.ctx.createBiquadFilter();
      hp.type = 'highpass';
      hp.frequency.value = 2200;
      const gain = this.ctx.createGain();
      gain.gain.setValueAtTime(0.02 + Math.random() * 0.03, now);
      gain.gain.exponentialRampToValueAtTime(0.001, now + 0.04);
      burst.connect(hp);
      hp.connect(gain);
      gain.connect(this.out);
      burst.start(now, Math.random() * 1.5, 0.05);
    }

    if (!(live && settings.music)) { this.nextNote = now; return; }
    const beat = 60 / Math.min(124, 70 + state.night * 7);
    if (this.nextNote < now) this.nextNote = now + 0.05;
    while (this.nextNote < now + 0.25) {
      this.playLute(this.nextNote);
      this.nextNote += beat / 2;
    }
  }

  playLute(at) {
    const scale = [146.83, 164.81, 174.61, 196, 220, 233.08, 261.63, 293.66, 329.63, 349.23, 392, 440];
    const tunes = [
      [4, 7, 9, 7, 6, 4, 3, 4, 4, 7, 9, 10, 9, 7, 6, 3],
      [7, -1, 9, 7, 6, 7, 4, -1, 3, 4, 6, -1, 7, 6, 4, 3]
    ];
    const tune = tunes[state.night % 2];
    const note = tune[this.step % tune.length];
    const accent = this.step % 8 === 0;
    this.step++;
    if (accent) this.pluck(scale[0], at, 0.07, 0.9);
    if (note < 0) return;
    this.pluck(scale[note], at, 0.05, 0.45);
  }

  pluck(freq, at, vol, len) {
    const osc = this.ctx.createOscillator();
    const gain = this.ctx.createGain();
    const lp = this.ctx.createBiquadFilter();
    osc.type = 'triangle';
    osc.frequency.setValueAtTime(freq, at);
    lp.type = 'lowpass';
    lp.frequency.value = 1800;
    gain.gain.setValueAtTime(vol, at);
    gain.gain.exponentialRampToValueAtTime(0.001, at + len);
    osc.connect(lp);
    lp.connect(gain);
    gain.connect(this.out);
    osc.start(at);
    osc.stop(at + len + 0.05);
  }

  // Descarte en basura
  playTrash() {
    showCaption(t('caption.trash'));
    if (this.muted) return;
    this.init();
    const now = this.ctx.currentTime;
    const osc = this.ctx.createOscillator();
    const gain = this.ctx.createGain();
    osc.type = 'square';
    osc.frequency.setValueAtTime(220, now);
    osc.frequency.exponentialRampToValueAtTime(95, now + 0.14);
    gain.gain.setValueAtTime(0.12, now);
    gain.gain.exponentialRampToValueAtTime(0.001, now + 0.15);
    osc.connect(gain);
    gain.connect(this.out);
    osc.start(now);
    osc.stop(now + 0.15);
  }
}

const sfx = new SoundFX();
