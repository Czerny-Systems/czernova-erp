/**
 * Transient toast message state: show a message, auto-clear after a delay.
 */

import { useCallback, useRef, useState } from 'react';

export function useToastState(timeoutMs = 3400) {
  const [toast, setToast] = useState('');
  const timer = useRef<ReturnType<typeof setTimeout>>();
  const notify = useCallback(
    (message: string) => {
      setToast(message);
      clearTimeout(timer.current);
      timer.current = setTimeout(() => setToast(''), timeoutMs);
    },
    [timeoutMs],
  );
  return { toast, notify };
}
