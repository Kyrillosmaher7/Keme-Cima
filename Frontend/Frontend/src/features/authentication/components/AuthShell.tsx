import { motion } from 'framer-motion';
import { Link } from 'react-router-dom';
import type { ReactNode } from 'react';
import { ROUTES } from '@/core/constants/routes';
import { Logo } from '@/shared/components/Logo';

export function AuthShell({ title, subtitle, children, footer }: { title: string; subtitle?: string; children: ReactNode; footer?: ReactNode }) {
  return (
    <div className="motif flex min-h-[calc(100vh-4rem)] items-center justify-center px-4 py-10">
      <motion.div initial={{ opacity: 0, y: 20 }} animate={{ opacity: 1, y: 0 }} className="w-full max-w-md rounded-[2rem] border border-gold/40 bg-surface/95 p-7 shadow-card backdrop-blur sm:p-9">
        <Link to={ROUTES.HOME} className="mb-6 flex justify-center" aria-label="KEME-CIMA"><Logo /></Link>
        <h1 className="text-center text-2xl font-extrabold">{title}</h1>
        {subtitle && <p className="mt-1 text-center text-sm text-muted">{subtitle}</p>}
        <div className="mt-6">{children}</div>
        {footer && <div className="mt-6 text-center text-sm text-muted">{footer}</div>}
      </motion.div>
    </div>
  );
}
