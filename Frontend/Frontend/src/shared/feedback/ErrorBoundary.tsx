import { Component, type ErrorInfo, type ReactNode } from 'react';
import { useTranslation } from 'react-i18next';
import { logger } from '@/core/logging/logger';

function Fallback({ onReset }: { onReset: () => void }) {
  const { t } = useTranslation();
  return (
    <div className="container-page flex min-h-[50vh] flex-col items-center justify-center text-center">
      <h1 className="text-2xl font-bold">{t('errors.renderTitle')}</h1>
      <p className="mt-2 max-w-md text-muted">{t('errors.render')}</p>
      <div className="mt-6 flex gap-3">
        <button className="btn-gold" onClick={onReset}>{t('common.retry')}</button>
        <button className="btn-ghost" onClick={() => window.location.assign('/')}>{t('nav.home')}</button>
      </div>
    </div>
  );
}

export class ErrorBoundary extends Component<{ children: ReactNode }, { failed: boolean }> {
  state = { failed: false };
  static getDerivedStateFromError() { return { failed: true }; }
  componentDidCatch(error: Error, info: ErrorInfo) {
    logger.error('React render error', { message: error.message, componentStack: info.componentStack });
  }
  render() {
    return this.state.failed ? <Fallback onReset={() => this.setState({ failed: false })} /> : this.props.children;
  }
}
