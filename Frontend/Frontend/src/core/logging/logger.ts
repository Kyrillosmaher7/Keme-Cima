import { ENV } from '../constants';

type Level = 'debug' | 'info' | 'warn' | 'error';
type Context = Record<string, unknown>;
type Sink = (level: Level, message: string, context?: Context) => void;

const SENSITIVE = /(pass(word)?|token|authorization|secret|code|cookie|jwt)/i;

/** Recursively masks sensitive keys so credentials never reach logs. */
export function redact(value: unknown, depth = 0): unknown {
  if (depth > 4 || value == null) return value;
  if (Array.isArray(value)) return value.map((v) => redact(v, depth + 1));
  if (typeof value === 'object') {
    return Object.fromEntries(
      Object.entries(value as Record<string, unknown>).map(([k, v]) => [k, SENSITIVE.test(k) ? '[REDACTED]' : redact(v, depth + 1)]),
    );
  }
  return value;
}

const sinks: Sink[] = [];
/** Hook for Sentry or another monitoring platform. */
export const addLogSink = (sink: Sink) => sinks.push(sink);

function emit(level: Level, message: string, context?: Context) {
  const safe = context ? (redact(context) as Context) : undefined;
  if (ENV.IS_DEV || level === 'warn' || level === 'error') {
    const fn = level === 'debug' ? console.debug : level === 'info' ? console.info : level === 'warn' ? console.warn : console.error;
    if (ENV.IS_DEV || level === 'error') fn(`[keme:${level}] ${message}`, safe ?? '');
  }
  sinks.forEach((s) => s(level, message, safe));
}

export const logger = {
  debug: (m: string, c?: Context) => emit('debug', m, c),
  info: (m: string, c?: Context) => emit('info', m, c),
  warn: (m: string, c?: Context) => emit('warn', m, c),
  error: (m: string, c?: Context) => emit('error', m, c),
};
