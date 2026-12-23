import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it } from 'vitest';
import '@/core/localization/i18n';
import { apiClient } from '@/core/api/apiClient';
import { useTutStore } from '../store/tutStore';
import { TutAvatar } from './TutAvatar';
import TutPage from './TutPage';

beforeEach(() => {
  useTutStore.getState().clear();
  apiClient.defaults.adapter = async (config) => ({
    data: { statusCode: 200, succeeded: true, data: [{ id: 'm1', title: 'Blue Elephant', releaseYear: 2014, rate: 4.4, ratesCount: 10, images: [], genres: [], shortDescription: '' }] },
    status: 200, statusText: '', headers: {}, config,
  });
});

describe('TUT page', () => {
  it('renders the 3D avatar layers', () => {
    const { container } = render(<TutAvatar size={120} />);
    expect(screen.getByRole('img', { name: 'TUT' })).toBeInTheDocument();
    expect(container.querySelectorAll('svg').length).toBeGreaterThanOrEqual(5);
  });
  it('asks a question and shows the result in a grid (no horizontal scroller)', async () => {
    const { container } = render(<QueryClientProvider client={new QueryClient()}><MemoryRouter><TutPage /></MemoryRouter></QueryClientProvider>);
    fireEvent.change(screen.getByRole('textbox'), { target: { value: 'عايز فيلم عن الذكاء الاصطناعي' } });
    fireEvent.submit(screen.getByRole('textbox').closest('form') as HTMLFormElement);
    await waitFor(() => expect(screen.getAllByText('Blue Elephant').length).toBeGreaterThan(0));
    expect(container.querySelector('.overflow-x-auto')).toBeNull();
    expect(container.querySelector('.grid')).not.toBeNull();
  });
});
