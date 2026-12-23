import { Eye, EyeOff } from 'lucide-react';
import { forwardRef, useId, useState, type InputHTMLAttributes } from 'react';
import { useTranslation } from 'react-i18next';

interface Props extends InputHTMLAttributes<HTMLInputElement> { label: string; error?: string; password?: boolean }

export const FormField = forwardRef<HTMLInputElement, Props>(function FormField({ label, error, password, className = '', ...rest }, ref) {
  const { t } = useTranslation();
  const id = useId();
  const [shown, setShown] = useState(false);
  return (
    <div>
      <label htmlFor={id} className="mb-1 block text-sm font-semibold">{label}</label>
      <div className="relative">
        <input id={id} ref={ref} {...rest} type={password ? (shown ? 'text' : 'password') : rest.type} aria-invalid={!!error} aria-describedby={error ? `${id}-e` : undefined} className={`field ${password ? 'pe-11' : ''} ${error ? '!border-danger' : ''} ${className}`} />
        {password && (
          <button type="button" onClick={() => setShown((s) => !s)} aria-label={shown ? t('auth.hidePassword') : t('auth.showPassword')} className="absolute end-3 top-1/2 -translate-y-1/2 text-muted hover:text-gold">
            {shown ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}
          </button>
        )}
      </div>
      {error && <p id={`${id}-e`} role="alert" className="mt-1 text-xs text-danger">{error}</p>}
    </div>
  );
});
