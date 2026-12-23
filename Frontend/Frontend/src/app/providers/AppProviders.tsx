import { MutationCache, QueryCache, QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { MotionConfig } from 'framer-motion';
import { RouterProvider } from 'react-router-dom';
import { useEffect, useState } from 'react';
import { router } from '../router';
import { handleError } from '@/core/errors/errorHandler';
import { normalizeError } from '@/core/errors/AppError';
import { apiHooks } from '@/core/api/apiClient';
import { ERROR_CODES } from '@/core/constants';
import { ROUTES } from '@/core/constants/routes';
import { notify } from '@/shared/feedback/toastStore';
import { ErrorBoundary } from '@/shared/feedback/ErrorBoundary';
import { ErrorDialog } from '@/shared/dialogs/ErrorDialog';
import { ConfirmDialog } from '@/shared/dialogs/ConfirmDialog';
import { ToastHost } from '@/shared/feedback/ToastHost';
import '@/core/localization/i18n';
import '@/core/theme/themeStore';

function makeClient() {
  return new QueryClient({
    defaultOptions: {
      queries: {
        refetchOnWindowFocus: false,
        staleTime: 60_000,
        retry: (count, error) => { const e = normalizeError(error); return count < 2 && (e.code === ERROR_CODES.NETWORK || e.code === ERROR_CODES.TIMEOUT || e.code === ERROR_CODES.SERVER); },
      },
    },
    // Queries render inline error states; only connectivity failures raise the global dialog (deduplicated).
    queryCache: new QueryCache({
      onError: (error) => { if (normalizeError(error).code === ERROR_CODES.NETWORK) handleError(error); },
    }),
    // Mutations use the global dialog unless the caller handles the error itself (meta.silent).
    mutationCache: new MutationCache({
      onError: (error, _v, _c, mutation) => { if (!mutation.meta?.silent) handleError(error, { retry: undefined }); },
    }),
  });
}

export function AppProviders() {
  const [client] = useState(makeClient);
  useEffect(() => {
    apiHooks.onUnauthorized = () => {
      client.clear();
      notify.warning('errors.sessionExpired');
      void router.navigate(ROUTES.LOGIN);
    };
  }, [client]);
  return (
    <ErrorBoundary>
      <MotionConfig reducedMotion="user">
        <QueryClientProvider client={client}>
          <RouterProvider router={router} />
          <ErrorDialog /><ConfirmDialog /><ToastHost />
        </QueryClientProvider>
      </MotionConfig>
    </ErrorBoundary>
  );
}
