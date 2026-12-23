import { describe, expect, it } from 'vitest';
import { imageCandidates, resolveImageUrl } from './format';

describe('image URLs', () => {
  it('strips the web-root folder and uses the API host', () => {
    expect(resolveImageUrl('wwwroot/images/a b.jpg')).toBe('https://localhost:5001/images/a%20b.jpg');
    expect(resolveImageUrl('\\images\\a.jpg')).toBe('https://localhost:5001/images/a.jpg');
  });
  it('upgrades http to https for the API host only', () => {
    expect(resolveImageUrl('http://localhost:5001/x.jpg')).toBe('https://localhost:5001/x.jpg');
    expect(resolveImageUrl('http://other.com/x.jpg')).toBe('http://other.com/x.jpg');
  });
  it('offers a prefixed fallback for relative paths only', () => {
    expect(imageCandidates('images/a.jpg')).toEqual(['https://localhost:5001/images/a.jpg', 'https://localhost:5001/EyeSceneAPI/images/a.jpg']);
    expect(imageCandidates('https://cdn.com/a.jpg')).toEqual(['https://cdn.com/a.jpg']);
    expect(imageCandidates(null)).toEqual([]);
  });
});
