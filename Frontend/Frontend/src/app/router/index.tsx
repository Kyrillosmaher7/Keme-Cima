import { lazy } from 'react';
import { createBrowserRouter, Navigate } from 'react-router-dom';
import { ROUTES } from '@/core/constants/routes';
import { RootLayout } from '../layouts/RootLayout';
import { GuestRoute, ProtectedRoute } from './guards';

const lz = <T extends { default: React.ComponentType }>(f: () => Promise<T>) => lazy(f);
const Home = lz(() => import('@/features/home/components/HomePage'));
const Explore = lz(() => import('@/features/productions/components/ExplorePage'));
const Detail = lz(() => import('@/features/productions/components/ProductionDetailPage'));
const Search = lz(() => import('@/features/search/components/SearchPage'));
const Genres = lz(() => import('@/features/genres/components/GenresPage'));
const GenreDetail = lz(() => import('@/features/genres/components/GenreDetailPage'));
const Celebs = lz(() => import('@/features/celebrities/components/CelebritiesPage'));
const CelebDetail = lz(() => import('@/features/celebrities/components/CelebrityDetailPage'));
const Login = lz(() => import('@/features/authentication/components/LoginPage'));
const Register = lz(() => import('@/features/authentication/components/RegisterPage'));
const Forgot = lz(() => import('@/features/authentication/components/ForgotPasswordPage'));
const Profile = lz(() => import('@/features/profile/components/ProfilePage'));
const Settings = lz(() => import('@/features/profile/components/SettingsPage'));
const Watchlist = lz(() => import('@/features/watchlist/components/WatchlistPage'));
const History = lz(() => import('@/features/watch-history/components/HistoryPage'));
const Tut = lz(() => import('@/features/tut/components/TutPage'));
const Users = lz(() => import('@/features/users/components/UsersPage'));
const UserDetail = lz(() => import('@/features/users/components/UserDetailPage'));
const Favorites = lz(() => import('@/features/favorites/components/FavoritesPage'));
const NotFound = lz(() => import('./NotFoundPage'));

export const router = createBrowserRouter([
  {
    element: <RootLayout />,
    children: [
      { path: ROUTES.HOME, element: <Home /> },
      { path: ROUTES.EXPLORE, element: <Explore /> },
      { path: ROUTES.PRODUCTION_DETAIL(), element: <Detail /> },
      { path: ROUTES.SEARCH, element: <Search /> },
      { path: ROUTES.TUT, element: <Tut /> },
      { path: ROUTES.GENRES, element: <Genres /> },
      { path: ROUTES.GENRE_DETAIL(), element: <GenreDetail /> },
      { path: ROUTES.CELEBRITIES, element: <Celebs /> },
      { path: ROUTES.CELEBRITY_DETAIL(), element: <CelebDetail /> },
      { path: ROUTES.USERS, element: <Users /> },
      { path: ROUTES.USER_DETAIL(), element: <UserDetail /> },
      { element: <GuestRoute />, children: [
        { path: ROUTES.LOGIN, element: <Login /> }, { path: ROUTES.REGISTER, element: <Register /> }, { path: ROUTES.FORGOT_PASSWORD, element: <Forgot /> },
      ] },
      { element: <ProtectedRoute />, children: [
        { path: ROUTES.PROFILE, element: <Profile /> }, { path: ROUTES.SETTINGS, element: <Settings /> },
        { path: ROUTES.WATCHLIST, element: <Watchlist /> }, { path: ROUTES.HISTORY, element: <History /> }, { path: ROUTES.FAVORITES, element: <Favorites /> },
      ] },
      { path: '/home', element: <Navigate to={ROUTES.HOME} replace /> },
      { path: ROUTES.NOT_FOUND, element: <NotFound /> },
    ],
  },
]);
