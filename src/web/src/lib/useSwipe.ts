import { useEffect, useRef } from 'react';

export type SwipeDirection = 'left' | 'right';

type Point = { x: number; y: number };

const minimumDistance = 60;
const browserEdge = 24;

export function useSwipe(onSwipe: (direction: SwipeDirection) => void) {
  const start = useRef<Point | null>(null);

  useEffect(() => {
    const { style } = document.documentElement;
    const previous = style.overscrollBehaviorX;

    style.overscrollBehaviorX = 'none';

    return () => {
      style.overscrollBehaviorX = previous;
    };
  }, []);

  useEffect(() => {
    function handleStart(event: TouchEvent) {
      const touch = event.touches[0];

      start.current =
        touch && event.touches.length === 1 && canStartAt(touch.clientX)
          ? { x: touch.clientX, y: touch.clientY }
          : null;
    }

    function handleEnd(event: TouchEvent) {
      const touch = event.changedTouches[0];
      const direction =
        start.current && touch
          ? directionOf(start.current, { x: touch.clientX, y: touch.clientY })
          : null;

      start.current = null;

      if (direction) {
        onSwipe(direction);
      }
    }

    function handleCancel() {
      start.current = null;
    }

    document.addEventListener('touchstart', handleStart, { passive: true });
    document.addEventListener('touchend', handleEnd);
    document.addEventListener('touchcancel', handleCancel);

    return () => {
      document.removeEventListener('touchstart', handleStart);
      document.removeEventListener('touchend', handleEnd);
      document.removeEventListener('touchcancel', handleCancel);
    };
  }, [onSwipe]);
}

function canStartAt(x: number): boolean {
  const isZoomedIn = (window.visualViewport?.scale ?? 1) > 1;

  return !isZoomedIn && x >= browserEdge && x <= window.innerWidth - browserEdge;
}

function directionOf(from: Point, to: Point): SwipeDirection | null {
  const across = to.x - from.x;
  const down = to.y - from.y;

  if (Math.abs(across) < minimumDistance || Math.abs(across) < Math.abs(down) * 2) {
    return null;
  }

  return across < 0 ? 'left' : 'right';
}
