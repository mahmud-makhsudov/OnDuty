import { fireEvent, renderHook } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import { useSwipe } from './useSwipe';

type Point = [x: number, y: number];

function touchAt([clientX, clientY]: Point) {
  return { clientX, clientY };
}

function swipe(from: Point, to: Point) {
  fireEvent.touchStart(document.body, { touches: [touchAt(from)] });
  fireEvent.touchEnd(document.body, { changedTouches: [touchAt(to)] });
}

function renderSwipe() {
  const onSwipe = vi.fn();
  renderHook(() => useSwipe(onSwipe));

  return onSwipe;
}

describe('useSwipe', () => {
  it.each<[string, Point, Point]>([
    ['left', [300, 200], [200, 220]],
    ['right', [200, 200], [300, 180]],
  ])('reports a swipe to the %s', (direction, from, to) => {
    const onSwipe = renderSwipe();

    swipe(from, to);

    expect(onSwipe).toHaveBeenCalledExactlyOnceWith(direction);
  });

  it.each<[string, Point, Point]>([
    ['a tap', [300, 200], [300, 200]],
    ['a short move', [300, 200], [250, 200]],
    ['scrolling at an angle', [300, 200], [200, 300]],
    ['a swipe from the left edge of the screen', [10, 200], [200, 200]],
    ['a swipe from the right edge of the screen', [window.innerWidth - 10, 200], [500, 200]],
  ])('ignores %s', (_, from, to) => {
    const onSwipe = renderSwipe();

    swipe(from, to);

    expect(onSwipe).not.toHaveBeenCalled();
  });

  it('turns off the browser’s own swipe to go back only while it is used', () => {
    const { style } = document.documentElement;
    const { unmount } = renderHook(() => useSwipe(vi.fn()));

    expect(style.overscrollBehaviorX).toBe('none');

    unmount();

    expect(style.overscrollBehaviorX).not.toBe('none');
  });

  it('ignores two fingers', () => {
    const onSwipe = renderSwipe();

    fireEvent.touchStart(document.body, { touches: [touchAt([300, 200]), touchAt([400, 200])] });
    fireEvent.touchEnd(document.body, { changedTouches: [touchAt([100, 200])] });

    expect(onSwipe).not.toHaveBeenCalled();
  });

  it('ignores a touch that the browser turned into scrolling', () => {
    const onSwipe = renderSwipe();

    fireEvent.touchStart(document.body, { touches: [touchAt([300, 200])] });
    fireEvent.touchCancel(document.body);
    fireEvent.touchEnd(document.body, { changedTouches: [touchAt([100, 200])] });

    expect(onSwipe).not.toHaveBeenCalled();
  });
});
