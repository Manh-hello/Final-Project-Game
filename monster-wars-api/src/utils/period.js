import { config } from '../config.js';

const shifted = (d = new Date()) => new Date(d.getTime() + config.tzOffsetMinutes * 60000);

export function dailyKey(d) {
  return shifted(d).toISOString().slice(0, 10); // 2026-12-15
}

// Tuần ISO: 2026-W51
export function weeklyKey(d) {
  const l = shifted(d);
  const t = new Date(Date.UTC(l.getUTCFullYear(), l.getUTCMonth(), l.getUTCDate()));
  const day = t.getUTCDay() || 7;
  t.setUTCDate(t.getUTCDate() + 4 - day);
  const yearStart = new Date(Date.UTC(t.getUTCFullYear(), 0, 1));
  const week = Math.ceil(((t - yearStart) / 86400000 + 1) / 7);
  return `${t.getUTCFullYear()}-W${String(week).padStart(2, '0')}`;
}

export function periodKey(period, d = new Date()) {
  if (period === 'daily') return dailyKey(d);
  if (period === 'weekly') return weeklyKey(d);
  return 'once';
}
