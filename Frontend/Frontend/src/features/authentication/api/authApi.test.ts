import { describe, expect, it } from 'vitest';
import { changePasswordSchema, registerSchema } from '../schemas/authSchemas';

describe('schemas', () => {
  const base = { firstName: 'Amr', lastName: 'Ali', nationality: '0', userName: 'amr_1', email: 'a@b.co', phoneNumber: '+201001234567', age: '30', password: 'Passw0rdx', confirmPassword: 'Passw0rdx', terms: true };
  it('accepts a valid registration and coerces age', () => { const r = registerSchema.safeParse(base); expect(r.success && r.data.age).toBe(30); });
  it('rejects phone numbers the backend would refuse', () => { expect(registerSchema.safeParse({ ...base, phoneNumber: '0100 123' }).success).toBe(false); });
  it('rejects mismatched passwords and missing terms', () => {
    expect(registerSchema.safeParse({ ...base, confirmPassword: 'x' }).success).toBe(false);
    expect(registerSchema.safeParse({ ...base, terms: false }).success).toBe(false);
  });
  it('rejects reusing the current password', () => {
    expect(changePasswordSchema.safeParse({ email: 'a@b.co', currentPassword: 'Passw0rdx', newPassword: 'Passw0rdx', confirmPassword: 'Passw0rdx' }).success).toBe(false);
  });
});
