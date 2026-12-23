import { useState } from 'react';
import { Link } from 'react-router-dom';
import { ThumbsDown, ThumbsUp, Pencil, Trash2, Star } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { RATING, REACTIONS, REVIEW_SORT, type ReviewSort } from '@/core/constants';
import { ROUTES } from '@/core/constants/routes';
import { useAuth } from '@/core/hooks/useAuth';
import { cleanText } from '@/core/utilities/sanitize';
import { formatDate } from '@/core/utilities/format';
import type { Rate } from '@/core/types/api';
import { RatingInput } from '@/shared/ui/RatingInput';
import { EmptyState, ErrorState } from '@/shared/ui/States';
import { Skeleton } from '@/shared/ui/Skeleton';
import { confirmAction } from '@/shared/feedback/confirmStore';
import { sortRates, useContentRates, useReviewMutations } from '../hooks/useReviews';

const schema = z.object({ review: z.string().max(RATING.REVIEW_MAX_LENGTH, 'validation.reviewMax').optional() });
type FormValues = z.infer<typeof schema>;

export function ReviewComposer({ contentId, existing, onDone }: { contentId: string; existing?: Rate; onDone?: () => void }) {
  const { t } = useTranslation();
  const { save } = useReviewMutations(contentId);
  const [value, setValue] = useState(existing?.value ?? 0);
  const [valueError, setValueError] = useState(false);
  const { register, handleSubmit, formState: { errors } } = useForm<FormValues>({ resolver: zodResolver(schema), defaultValues: { review: existing?.review ?? '' } });
  const submit = handleSubmit(({ review }) => {
    if (!value) return setValueError(true);
    save.mutate({ existing, value, review: review ? cleanText(review) : undefined }, { onSuccess: onDone });
  });
  return (
    <form onSubmit={submit} className="space-y-3 rounded-3xl border border-border bg-surface p-4" noValidate>
      <RatingInput value={value} onChange={(v) => { setValue(v); setValueError(false); }} label={t('reviews.yourRating')} />
      {valueError && <p role="alert" className="text-sm text-danger">{t('validation.ratingRequired')}</p>}
      <textarea {...register('review')} rows={3} maxLength={RATING.REVIEW_MAX_LENGTH} className="field" placeholder={t('reviews.placeholder')} aria-label={t('reviews.write')} />
      {errors.review?.message && <p role="alert" className="text-sm text-danger">{t(errors.review.message)}</p>}
      <div className="flex justify-end gap-2">
        {onDone && <button type="button" className="btn-ghost" onClick={onDone}>{t('common.cancel')}</button>}
        <button className="btn-gold" disabled={save.isPending}>{existing ? t('reviews.update') : t('reviews.submit')}</button>
      </div>
    </form>
  );
}

function ReviewItem({ rate, mine, contentId, lang }: { rate: Rate; mine: boolean; contentId: string; lang: string }) {
  const { t } = useTranslation();
  const { remove, react } = useReviewMutations(contentId);
  const [editing, setEditing] = useState(false);
  if (editing) return <ReviewComposer contentId={contentId} existing={rate} onDone={() => setEditing(false)} />;
  return (
    <li className="rounded-3xl border border-border bg-surface p-4">
      <div className="flex items-center justify-between gap-3">
        <div className="flex items-center gap-3">
          <span className="flex h-9 w-9 items-center justify-center rounded-full border border-gold/50 bg-gold/10 font-bold text-gold" aria-hidden>{rate.userName?.[0]?.toUpperCase() ?? '?'}</span>
          <div>
            <p className="text-sm font-bold">{rate.userId ? <Link to={ROUTES.USER_DETAIL(rate.userId)} className="hover:text-gold">{rate.userName}</Link> : rate.userName}</p>
            <p className="text-xs text-muted">{formatDate(rate.date, lang)}</p>
          </div>
        </div>
        <span className="flex items-center gap-1 font-bold text-gold"><Star className="h-4 w-4 fill-gold" />{rate.value}</span>
      </div>
      {rate.review && <p className="mt-3 whitespace-pre-wrap text-sm leading-relaxed">{rate.review}</p>}
      <div className="mt-3 flex items-center gap-2 text-sm text-muted">
        <button className="chip" aria-label={t('reviews.helpful')} onClick={() => react.mutate({ id: rate.id, reaction: REACTIONS.LIKE })}><ThumbsUp className="h-3.5 w-3.5" />{rate.likesCount}</button>
        <button className="chip" aria-label={t('reviews.notHelpful')} onClick={() => react.mutate({ id: rate.id, reaction: REACTIONS.DISLIKE })}><ThumbsDown className="h-3.5 w-3.5" />{rate.dislikesCount}</button>
        <button className="chip" onClick={() => react.mutate({ id: rate.id, reaction: null })}>{t('reviews.clearReaction')}</button>
        {mine && (
          <span className="ms-auto flex gap-2">
            <button className="chip" onClick={() => setEditing(true)}><Pencil className="h-3.5 w-3.5" />{t('common.edit')}</button>
            <button className="chip" onClick={async () => { if (await confirmAction({ titleKey: 'reviews.deleteTitle', messageKey: 'reviews.deleteMessage', confirmKey: 'common.delete', destructive: true })) remove.mutate(rate.id); }}><Trash2 className="h-3.5 w-3.5" />{t('common.delete')}</button>
          </span>
        )}
      </div>
    </li>
  );
}

export function ReviewsSection({ contentId }: { contentId: string }) {
  const { t, i18n } = useTranslation();
  const { isAuthenticated, user } = useAuth();
  const { data, isLoading, isError, error, refetch } = useContentRates(contentId);
  const [sort, setSort] = useState<ReviewSort>(REVIEW_SORT.NEWEST);
  const [composing, setComposing] = useState(false);

  if (!isAuthenticated) {
    return (
      <div className="rounded-3xl border border-dashed border-border p-6 text-center">
        <p className="text-sm text-muted">{t('reviews.loginToSee')}</p>
        <Link to={ROUTES.LOGIN} className="btn-gold mt-3">{t('auth.login')}</Link>
      </div>
    );
  }
  const mine = data?.find((r) => r.userId === user?.id || (!!user?.userName && r.userName === user.userName));
  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <select className="field !w-auto" value={sort} onChange={(e) => setSort(e.target.value as ReviewSort)} aria-label={t('reviews.sortBy')}>
          {Object.values(REVIEW_SORT).map((s) => <option key={s} value={s}>{t(`reviews.sort.${s}`)}</option>)}
        </select>
        {!mine && !composing && <button className="btn-gold" onClick={() => setComposing(true)}>{t('reviews.write')}</button>}
      </div>
      {composing && !mine && <ReviewComposer contentId={contentId} onDone={() => setComposing(false)} />}
      {isLoading ? <Skeleton className="h-28 w-full" /> : isError ? <ErrorState error={error} onRetry={() => void refetch()} />
        : !data?.length ? <EmptyState titleKey="reviews.empty" hintKey="reviews.emptyHint" />
        : <ul className="space-y-3">{sortRates(data, sort).map((r) => <ReviewItem key={r.id} rate={r} mine={r.id === mine?.id} contentId={contentId} lang={i18n.language} />)}</ul>}
    </div>
  );
}
