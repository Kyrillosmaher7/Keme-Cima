import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { get, send } from '@/core/api/apiClient';
import { AppError } from '@/core/errors/AppError';
import { ERROR_CODES } from '@/core/constants';
import type { User } from '@/core/types/api';

/** Contracts from API-DOCUMENTATION.md. `JwtResponse` is not described there, so tokens are located defensively. */
export interface LoginRequest { email: string; password: string }
export interface RegisterRequest { firstName: string; lastName: string; nationality: number; age: number; userName: string; phoneNumber: string; email: string; password: string }
export interface UpdateUserRequest { id: string; firstName: string; lastName: string; nationality: number; age: number; userName: string; phoneNumber: string }

/** The reset/confirm endpoints return `boolean`; `false` means the operation was refused. */
function mustBeTrue(result: unknown, messageKey: string): true {
  if (result === false) throw new AppError({ code: ERROR_CODES.VALIDATION, messageKey, status: 400 });
  return true;
}

export const authApi = {
  login: (b: LoginRequest) => send<unknown>('post', API_ENDPOINTS.AUTH.LOGIN, b, { skipAuth: true, silent: true }),
  register: (b: RegisterRequest) => send<User | null>('post', API_ENDPOINTS.USER.REGISTER, b, { skipAuth: true, silent: true }),
  sendResetCode: async (email: string) => mustBeTrue(await send<boolean>('post', API_ENDPOINTS.AUTH.SEND_RESET_CODE, { email }, { skipAuth: true, silent: true }), 'errors.resetRefused'),
  confirmResetCode: async (email: string, code: string) =>
    mustBeTrue(await send<boolean>('post', API_ENDPOINTS.AUTH.CONFIRM_RESET_CODE, { email, code }, { skipAuth: true, silent: true }), 'errors.invalidCode'),
  resetPassword: async (email: string, code: string, newPassword: string) =>
    mustBeTrue(await send<boolean>('post', API_ENDPOINTS.AUTH.RESET_PASSWORD, { email, code, newPassword }, { skipAuth: true, silent: true }), 'errors.resetRefused'),
  facebookLogin: (accessToken: string) => send<unknown>('post', API_ENDPOINTS.AUTH.FACEBOOK_LOGIN, { accessToken }, { skipAuth: true, silent: true }),
  /** Best effort: the local session is cleared regardless of the outcome. */
  logout: (refreshToken: string) => send<boolean>('post', API_ENDPOINTS.AUTH.LOGOUT, { refreshToken }, { silent: true }),
  changePassword: async (b: { email: string; oldPassword: string; newPassword: string }) =>
    mustBeTrue(await send<boolean>('post', API_ENDPOINTS.AUTH.CHANGE_PASSWORD, b, { silent: true }), 'errors.wrongPassword'),
  updateUser: (b: UpdateUserRequest) => send<User | null>('put', API_ENDPOINTS.USER.UPDATE, b, { silent: true }),
  getUser: (id: string) => get<User | null>(API_ENDPOINTS.USER.BY_ID(id), { silent: true }),
};

export { extractTokens } from '@/core/auth/tokens';
