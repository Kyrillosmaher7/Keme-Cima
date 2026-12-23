export const Skeleton = ({ className = '' }: { className?: string }) => <div className={`shimmer rounded-xl ${className}`} aria-hidden />;
export const CardSkeleton = () => (
  <div className="w-40 shrink-0 sm:w-44"><Skeleton className="aspect-[2/3] w-full" /><Skeleton className="mt-3 h-4 w-3/4" /><Skeleton className="mt-2 h-3 w-1/2" /></div>
);
