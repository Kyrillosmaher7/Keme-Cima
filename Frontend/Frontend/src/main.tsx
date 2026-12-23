import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import App from './app/App';
import './styles/index.css';
import { logger } from './core/logging/logger';

window.addEventListener('unhandledrejection', (e) => logger.error('Unhandled promise rejection', { reason: String(e.reason) }));
createRoot(document.getElementById('root') as HTMLElement).render(<StrictMode><App /></StrictMode>);
