import { ENV } from '@/core/constants';
import { AppError } from '@/core/errors/AppError';
import { ERROR_CODES } from '@/core/constants';

interface FbResponse { authResponse?: { accessToken: string } | null; status: string }
interface FbSdk {
  init: (o: { appId: string; cookie?: boolean; xfbml?: boolean; version: string }) => void;
  login: (cb: (r: FbResponse) => void, o: { scope: string }) => void;
}
declare global { interface Window { FB?: FbSdk; fbAsyncInit?: () => void } }

export const facebookEnabled = () => !!ENV.FACEBOOK_APP_ID;
let loading: Promise<FbSdk> | null = null;

/** Loads the Facebook JS SDK once. */
function loadSdk(): Promise<FbSdk> {
  if (window.FB) return Promise.resolve(window.FB);
  loading ??= new Promise<FbSdk>((resolve, reject) => {
    window.fbAsyncInit = () => {
      window.FB?.init({ appId: ENV.FACEBOOK_APP_ID, cookie: false, xfbml: false, version: 'v21.0' });
      if (window.FB) resolve(window.FB);
      else reject(new Error('Facebook SDK missing'));
    };
    const s = document.createElement('script');
    s.src = 'https://connect.facebook.net/en_US/sdk.js';
    s.async = true;
    s.onerror = () => { loading = null; reject(new AppError({ code: ERROR_CODES.NETWORK, messageKey: 'errors.facebookBlocked', retryable: true })); };
    document.head.appendChild(s);
  });
  return loading;
}

/** Opens the Facebook consent popup and resolves with a Facebook access token (sent to POST /Authentication/FacebookLogin). */
export async function getFacebookAccessToken(): Promise<string> {
  const fb = await loadSdk();
  return new Promise<string>((resolve, reject) => {
    fb.login((r) => {
      if (r.authResponse?.accessToken) resolve(r.authResponse.accessToken);
      else reject(new AppError({ code: ERROR_CODES.VALIDATION, messageKey: 'errors.facebookCancelled' }));
    }, { scope: 'public_profile,email' });
  });
}
