/** User-generated text is always rendered as text nodes (React escapes it). This strips control characters and trims. */
// eslint-disable-next-line no-control-regex
export const cleanText = (s: string) => s.replace(/[\u0000-\u0008\u000B\u000C\u000E-\u001F]/g, '').trim();
