import { motion } from 'framer-motion';
import { Link } from 'react-router-dom';
import { ROUTES } from '@/core/constants/routes';
import { celebrityName, anyImage } from '@/core/utilities/format';
import type { Celebrity } from '@/core/types/api';
import { Poster } from '@/shared/ui/Poster';

export function CelebrityCard({ person }: { person: Celebrity }) {
  const name = celebrityName(person);
  return (
    <motion.div whileHover={{ y: -5 }}>
      <Link to={ROUTES.CELEBRITY_DETAIL(person.id)} className="group block text-center" aria-label={name}>
        <Poster src={anyImage(person)} alt={name} ratio="aspect-[3/4]" className="border border-transparent transition-all group-hover:border-gold/70 group-hover:shadow-gold" />
        <p className="mt-2 line-clamp-1 text-sm font-bold">{name}</p>
      </Link>
    </motion.div>
  );
}
