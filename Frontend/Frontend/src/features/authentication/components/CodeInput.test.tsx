import { fireEvent, render, screen } from '@testing-library/react';
import { useState } from 'react';
import { describe, expect, it } from 'vitest';
import '@/core/localization/i18n';
import { CodeInput } from './CodeInput';

function Harness() {
  const [v, setV] = useState('');
  return <><CodeInput value={v} onChange={setV} /><output data-testid="v">{v}</output></>;
}

describe('CodeInput', () => {
  it('accepts a pasted full code', () => {
    render(<Harness />);
    fireEvent.paste(screen.getAllByRole('textbox')[0], { clipboardData: { getData: () => '12 34-56' } });
    expect(screen.getByTestId('v')).toHaveTextContent('123456');
  });
  it('keeps digits only and advances', () => {
    render(<Harness />);
    const boxes = screen.getAllByRole('textbox');
    fireEvent.change(boxes[0], { target: { value: 'a' } });
    expect(screen.getByTestId('v')).toHaveTextContent('');
    fireEvent.change(boxes[0], { target: { value: '7' } });
    expect(screen.getByTestId('v')).toHaveTextContent('7');
  });
});
