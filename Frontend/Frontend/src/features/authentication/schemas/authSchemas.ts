import { z } from 'zod';

// Messages are i18n keys, translated at render time.
const password = z.string().min(8, 'validation.passwordMin').regex(/[A-Z]/, 'validation.passwordUpper').regex(/[a-z]/, 'validation.passwordLower').regex(/\d/, 'validation.passwordDigit');

export const loginSchema = z.object({
  email: z.string().trim().email('validation.email'),
  password: z.string().min(1, 'validation.required'),
  remember: z.boolean().optional(),
});
export const registerSchema = z.object({
  firstName: z.string().trim().min(1, 'validation.required'),
  lastName: z.string().trim().min(1, 'validation.required'),
  userName: z.string().trim().min(3, 'validation.usernameMin').regex(/^[\w.-]+$/, 'validation.usernameChars'),
  email: z.string().trim().email('validation.email'),
  phoneNumber: z.string().trim().regex(/^\+?\d{10,15}$/, 'validation.phone'),
  age: z.coerce.number({ invalid_type_error: 'validation.age' }).int('validation.age').min(1, 'validation.age').max(120, 'validation.age'),
  nationality: z.coerce.number().int().min(0).max(44),
  password,
  confirmPassword: z.string(),
  terms: z.literal(true, { errorMap: () => ({ message: 'validation.terms' }) }),
}).refine((v) => v.password === v.confirmPassword, { path: ['confirmPassword'], message: 'validation.passwordMatch' });
export const emailSchema = z.object({ email: z.string().trim().email('validation.email') });
export const resetSchema = z.object({ newPassword: password, confirmPassword: z.string() })
  .refine((v) => v.newPassword === v.confirmPassword, { path: ['confirmPassword'], message: 'validation.passwordMatch' });
export const changePasswordSchema = z.object({ email: z.string().trim().email('validation.email'), currentPassword: z.string().min(1, 'validation.required'), newPassword: password, confirmPassword: z.string() })
  .refine((v) => v.newPassword === v.confirmPassword, { path: ['confirmPassword'], message: 'validation.passwordMatch' })
  .refine((v) => v.newPassword !== v.currentPassword, { path: ['newPassword'], message: 'validation.passwordSame' });
export const profileSchema = z.object({
  firstName: z.string().trim().min(1, 'validation.required'),
  lastName: z.string().trim().min(1, 'validation.required'),
  userName: z.string().trim().min(3, 'validation.usernameMin').regex(/^[\w.-]+$/, 'validation.usernameChars'),
  phoneNumber: z.string().trim().regex(/^\+?\d{10,15}$/, 'validation.phone'),
  age: z.coerce.number({ invalid_type_error: 'validation.age' }).int('validation.age').min(1, 'validation.age').max(120, 'validation.age'),
  nationality: z.coerce.number().int().min(0).max(44),
});

export type LoginValues = z.infer<typeof loginSchema>;
export type RegisterValues = z.input<typeof registerSchema>;
export type RegisterOutput = z.output<typeof registerSchema>;
export type ResetValues = z.infer<typeof resetSchema>;
export type ChangePasswordValues = z.infer<typeof changePasswordSchema>;
export type ProfileValues = z.input<typeof profileSchema>;
export type ProfileOutput = z.output<typeof profileSchema>;
